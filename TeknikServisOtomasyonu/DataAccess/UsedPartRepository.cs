// [DOSYA: UsedPartRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Servis fişinde kullanılan parçalar (UsedParts) için CRUD; stok düşümü/iadesi TEK TRANSACTION içinde]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > UsedPartRepository]
    // [AMAÇ: Fiş-parça satırlarının veritabanı işlemleri (IRepository<UsedPart> uygulaması)]
    // [İÇERİK: GetByTicket, AddWithStockDecrease, DeleteWithStockRestore; IRepository Add/Update/Delete de stok
    //          tutarlılığını korumak için transaction'lı stok işlemi yapar (stok hiçbir zaman senkron dışı kalmaz)]
    public class UsedPartRepository : IRepository<UsedPart>
    {
        // [BÖLÜM: UsedPartRepository > Ortak SELECT]
        // [AMAÇ: Kullanılan parça + parça adı/kodu (JOIN)]
        private const string SelectSql = @"SELECT up.Id, up.TicketId, up.PartId, up.Quantity, up.UnitPrice, up.CreatedAt,
                                                  p.Name AS PartName, p.PartCode
                                           FROM UsedParts up
                                           INNER JOIN Parts p ON p.Id = up.PartId";

        // [BÖLÜM: UsedPartRepository > GetAll]
        // [AMAÇ: Tüm kullanılan parça satırlarını getirir]
        public List<UsedPart> GetAll()
        {
            try
            {
                return Query(SelectSql + " ORDER BY up.TicketId, up.Id;");
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Used parts could not be loaded.", ex);
            }
        }

        // [BÖLÜM: UsedPartRepository > GetById]
        // [AMAÇ: Id'ye göre tek satır getirir; yoksa null]
        public UsedPart? GetById(int id)
        {
            try
            {
                return Query(SelectSql + " WHERE up.Id = @id;", cmd => cmd.AddParam("@id", id)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Used part #{id} could not be loaded.", ex);
            }
        }

        // [BÖLÜM: UsedPartRepository > GetByTicket]
        // [AMAÇ: Bir servis fişinde kullanılan parçaları getirir (fiş detayı alt grid'i ve PDF fiş için)]
        public List<UsedPart> GetByTicket(int ticketId)
        {
            try
            {
                return Query(SelectSql + " WHERE up.TicketId = @ticketId ORDER BY up.Id;",
                    cmd => cmd.AddParam("@ticketId", ticketId));
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Parts of ticket #{ticketId} could not be loaded.", ex);
            }
        }

        // [BÖLÜM: UsedPartRepository > Add (IRepository)]
        // [AMAÇ: Arayüz metodu; stok tutarlılığı için AddWithStockDecrease'e yönlendirir]
        public int Add(UsedPart entity) => AddWithStockDecrease(entity);

        // [BÖLÜM: UsedPartRepository > AddWithStockDecrease]
        // [AMAÇ: Fişe parça ekler ve stoktan düşer - ikisi TEK TRANSACTION içinde (ya hep ya hiç)]
        // [İÇERİK: Stok kontrolü → yetersizse InvalidOperationException; UnitPrice <= 0 ise parçanın güncel fiyatı
        //          kullanılır; hata olursa Rollback; başarılıysa yeni Id döndürülür]
        public int AddWithStockDecrease(UsedPart usedPart)
        {
            using var connection = DbConnectionHelper.CreateConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                // [BÖLÜM: AddWithStockDecrease > Stok kontrolü]
                // [AMAÇ: Parçanın mevcut stok ve fiyatını transaction içinde okur]
                var (stock, price, name) = ReadPartStock(connection, transaction, usedPart.PartId);
                if (stock < usedPart.Quantity)
                    throw new InvalidOperationException(
                        $"Insufficient stock for '{name}'. Available: {stock}, requested: {usedPart.Quantity}.");

                if (usedPart.UnitPrice <= 0)
                    usedPart.UnitPrice = price;

                // [BÖLÜM: AddWithStockDecrease > Stok düşümü]
                // [AMAÇ: Stoğu adet kadar azaltır; WHERE koşulu eşzamanlı negatif stoğu engeller]
                using (var update = connection.CreateCommand())
                {
                    update.Transaction = transaction;
                    update.CommandText = @"UPDATE Parts SET StockQuantity = StockQuantity - @qty
                                           WHERE Id = @partId AND StockQuantity >= @qty;";
                    update.AddParam("@qty", usedPart.Quantity);
                    update.AddParam("@partId", usedPart.PartId);
                    if (update.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException($"Insufficient stock for '{name}'.");
                }

                // [BÖLÜM: AddWithStockDecrease > Satır ekleme]
                // [AMAÇ: UsedParts tablosuna parametreli INSERT, yeni Id'yi alır]
                using (var insert = connection.CreateCommand())
                {
                    insert.Transaction = transaction;
                    insert.CommandText = @"INSERT INTO UsedParts (TicketId, PartId, Quantity, UnitPrice, CreatedAt)
                                           VALUES (@ticketId, @partId, @qty, @price, @createdAt);
                                           SELECT last_insert_rowid();";
                    insert.AddParam("@ticketId", usedPart.TicketId);
                    insert.AddParam("@partId", usedPart.PartId);
                    insert.AddParam("@qty", usedPart.Quantity);
                    insert.AddParam("@price", DbConnectionHelper.ToDbMoney(usedPart.UnitPrice));
                    insert.AddParam("@createdAt", DbConnectionHelper.ToDbDate(usedPart.CreatedAt));
                    usedPart.Id = Convert.ToInt32(insert.ExecuteScalar());
                }

                transaction.Commit();
                usedPart.PartName = name;
                return usedPart.Id;
            }
            catch (InvalidOperationException)
            {
                // [BÖLÜM: AddWithStockDecrease > İş kuralı hatası]
                // [AMAÇ: Yetersiz stok / parça yok → geri al, mesajı olduğu gibi üst katmana ilet]
                transaction.Rollback();
                throw;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                if (DbConnectionHelper.IsConstraintViolation(ex))
                    throw new DataAccessException("Part could not be added: ticket or part does not exist.", ex);
                throw new DataAccessException("Part could not be added to the ticket.", ex);
            }
        }

        // [BÖLÜM: UsedPartRepository > Update (IRepository)]
        // [AMAÇ: Kullanılan adedi/fiyatı günceller; adet farkı kadar stok düşülür veya iade edilir (TEK TRANSACTION)]
        // [İÇERİK: Aynı parça kalır (PartId değişikliği için sil + yeniden ekle kullanılmalı); yetersiz stokta InvalidOperationException]
        public bool Update(UsedPart entity)
        {
            using var connection = DbConnectionHelper.CreateConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                var existing = ReadUsedPart(connection, transaction, entity.Id);
                if (existing == null)
                {
                    transaction.Rollback();
                    return false;
                }
                if (existing.Value.PartId != entity.PartId)
                    throw new InvalidOperationException("Changing the part of a used part line is not allowed. Delete and add again.");

                // [BÖLÜM: Update > Stok farkı]
                // [AMAÇ: Pozitif fark = ek stok çıkışı, negatif fark = stoğa iade]
                int delta = entity.Quantity - existing.Value.Quantity;
                if (delta != 0)
                {
                    using var stock = connection.CreateCommand();
                    stock.Transaction = transaction;
                    stock.CommandText = @"UPDATE Parts SET StockQuantity = StockQuantity - @delta
                                          WHERE Id = @partId AND StockQuantity - @delta >= 0;";
                    stock.AddParam("@delta", delta);
                    stock.AddParam("@partId", entity.PartId);
                    if (stock.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Insufficient stock for the requested quantity.");
                }

                // [BÖLÜM: Update > Satır güncelleme]
                // [AMAÇ: Adet ve birim fiyatı parametreli UPDATE ile yazar]
                using (var update = connection.CreateCommand())
                {
                    update.Transaction = transaction;
                    update.CommandText = "UPDATE UsedParts SET Quantity = @qty, UnitPrice = @price WHERE Id = @id;";
                    update.AddParam("@qty", entity.Quantity);
                    update.AddParam("@price", DbConnectionHelper.ToDbMoney(entity.UnitPrice));
                    update.AddParam("@id", entity.Id);
                    update.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch (InvalidOperationException)
            {
                transaction.Rollback();
                throw;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new DataAccessException($"Used part #{entity.Id} could not be updated.", ex);
            }
        }

        // [BÖLÜM: UsedPartRepository > Delete (IRepository)]
        // [AMAÇ: Arayüz metodu; stok iadesi için DeleteWithStockRestore'a yönlendirir]
        public bool Delete(int id) => DeleteWithStockRestore(id);

        // [BÖLÜM: UsedPartRepository > DeleteWithStockRestore]
        // [AMAÇ: Fişten parçayı çıkarır ve adedi stoğa geri ekler - TEK TRANSACTION içinde]
        // [İÇERİK: Satır yoksa false; hata olursa Rollback ve DataAccessException]
        public bool DeleteWithStockRestore(int id)
        {
            using var connection = DbConnectionHelper.CreateConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                var existing = ReadUsedPart(connection, transaction, id);
                if (existing == null)
                {
                    transaction.Rollback();
                    return false;
                }

                // [BÖLÜM: DeleteWithStockRestore > Stok iadesi]
                // [AMAÇ: Kullanılan adedi parçanın stoğuna geri ekler]
                using (var restore = connection.CreateCommand())
                {
                    restore.Transaction = transaction;
                    restore.CommandText = "UPDATE Parts SET StockQuantity = StockQuantity + @qty WHERE Id = @partId;";
                    restore.AddParam("@qty", existing.Value.Quantity);
                    restore.AddParam("@partId", existing.Value.PartId);
                    restore.ExecuteNonQuery();
                }

                // [BÖLÜM: DeleteWithStockRestore > Satır silme]
                // [AMAÇ: UsedParts satırını siler]
                using (var delete = connection.CreateCommand())
                {
                    delete.Transaction = transaction;
                    delete.CommandText = "DELETE FROM UsedParts WHERE Id = @id;";
                    delete.AddParam("@id", id);
                    delete.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                throw new DataAccessException($"Used part #{id} could not be removed.", ex);
            }
        }

        // [BÖLÜM: UsedPartRepository > ReadPartStock (yardımcı)]
        // [AMAÇ: Transaction içinde parçanın stok, fiyat ve adını okur; parça yoksa InvalidOperationException]
        private static (int Stock, decimal Price, string Name) ReadPartStock(
            SqliteConnection connection, SqliteTransaction transaction, int partId)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "SELECT StockQuantity, UnitPrice, Name FROM Parts WHERE Id = @id;";
            command.AddParam("@id", partId);
            using var reader = command.ExecuteReader();
            if (!reader.Read())
                throw new InvalidOperationException($"Part #{partId} was not found.");
            return (reader.GetInt("StockQuantity"), reader.GetMoney("UnitPrice"), reader.GetStringOrEmpty("Name"));
        }

        // [BÖLÜM: UsedPartRepository > ReadUsedPart (yardımcı)]
        // [AMAÇ: Transaction içinde mevcut satırın parça Id ve adedini okur; yoksa null]
        private static (int PartId, int Quantity)? ReadUsedPart(
            SqliteConnection connection, SqliteTransaction transaction, int id)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "SELECT PartId, Quantity FROM UsedParts WHERE Id = @id;";
            command.AddParam("@id", id);
            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return null;
            return (reader.GetInt("PartId"), reader.GetInt("Quantity"));
        }

        // [BÖLÜM: UsedPartRepository > Query (yardımcı)]
        // [AMAÇ: SELECT çalıştırıp satırları UsedPart nesnelerine dönüştürür]
        private static List<UsedPart> Query(string sql, Action<SqliteCommand>? addParams = null)
        {
            var list = new List<UsedPart>();
            using var connection = DbConnectionHelper.CreateConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            addParams?.Invoke(command);
            using var reader = command.ExecuteReader();

            // [BÖLÜM: Query > Okuma döngüsü]
            // [AMAÇ: Her satırı UsedPart nesnesine çevirip listeye ekler]
            while (reader.Read())
            {
                list.Add(new UsedPart
                {
                    Id = reader.GetInt("Id"),
                    TicketId = reader.GetInt("TicketId"),
                    PartId = reader.GetInt("PartId"),
                    Quantity = reader.GetInt("Quantity"),
                    UnitPrice = reader.GetMoney("UnitPrice"),
                    CreatedAt = reader.GetDate("CreatedAt"),
                    PartName = reader.GetStringOrEmpty("PartName"),
                    PartCode = reader.GetStringOrEmpty("PartCode")
                });
            }
            return list;
        }
    }
}
