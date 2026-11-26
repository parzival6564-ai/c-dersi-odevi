// [DOSYA: PartRepository.cs] [KATMAN: DataAccess]
// [AÇIKLAMA: Parts (yedek parça stok) tablosu için CRUD ve stok sorgularını ADO.NET ile yapan sınıf]

using Microsoft.Data.Sqlite;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.DataAccess
{
    // [BÖLÜM: DataAccess > PartRepository]
    // [AMAÇ: Yedek parça kayıtlarının veritabanı işlemleri (IRepository<Part> uygulaması)]
    // [İÇERİK: CRUD + GetLowStock + Search + PartCodeExists + AdjustStock]
    public class PartRepository : IRepository<Part>
    {
        // [BÖLÜM: PartRepository > Ortak SELECT]
        // [AMAÇ: Tüm okuma metotlarının kullandığı sütun listesi]
        private const string SelectSql =
            "SELECT Id, Name, PartCode, StockQuantity, MinStock, UnitPrice, CreatedAt FROM Parts";

        // [BÖLÜM: PartRepository > GetAll]
        // [AMAÇ: Tüm parçaları ada göre sıralı getirir]
        public List<Part> GetAll()
        {
            try
            {
                return Query(SelectSql + " ORDER BY Name;");
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Parts could not be loaded.", ex);
            }
        }

        // [BÖLÜM: PartRepository > GetById]
        // [AMAÇ: Id'ye göre tek parça getirir; yoksa null]
        public Part? GetById(int id)
        {
            try
            {
                return Query(SelectSql + " WHERE Id = @id;", cmd => cmd.AddParam("@id", id)).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Part #{id} could not be loaded.", ex);
            }
        }

        // [BÖLÜM: PartRepository > GetLowStock]
        // [AMAÇ: Stoğu minimum seviyede veya altında olan parçaları getirir (StockQuantity <= MinStock)]
        public List<Part> GetLowStock()
        {
            try
            {
                return Query(SelectSql + " WHERE StockQuantity <= MinStock ORDER BY StockQuantity, Name;");
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Low stock parts could not be loaded.", ex);
            }
        }

        // [BÖLÜM: PartRepository > Search]
        // [AMAÇ: Ad veya parça koduna göre arama; boş metin = tümü]
        public List<Part> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();
            try
            {
                return Query(SelectSql + " WHERE Name LIKE @term OR PartCode LIKE @term ORDER BY Name;",
                    cmd => cmd.AddParam("@term", $"%{term.Trim()}%"));
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Part search failed.", ex);
            }
        }

        // [BÖLÜM: PartRepository > PartCodeExists]
        // [AMAÇ: Parça kodu benzersizlik kontrolü; güncellemede kendi kaydı excludeId ile hariç tutulur]
        public bool PartCodeExists(string partCode, int excludeId = 0)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM Parts WHERE PartCode = @code COLLATE NOCASE AND Id <> @id;";
                command.AddParam("@code", partCode.Trim());
                command.AddParam("@id", excludeId);
                return Convert.ToInt64(command.ExecuteScalar()) > 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Part code check failed.", ex);
            }
        }

        // [BÖLÜM: PartRepository > Add]
        // [AMAÇ: Yeni parça ekler (CREATE); para birimi REAL olarak saklanır]
        public int Add(Part entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO Parts (Name, PartCode, StockQuantity, MinStock, UnitPrice, CreatedAt)
                                        VALUES (@name, @code, @stock, @minStock, @price, @createdAt);
                                        SELECT last_insert_rowid();";
                command.AddParam("@name", entity.Name);
                command.AddParam("@code", entity.PartCode);
                command.AddParam("@stock", entity.StockQuantity);
                command.AddParam("@minStock", entity.MinStock);
                command.AddParam("@price", DbConnectionHelper.ToDbMoney(entity.UnitPrice));
                command.AddParam("@createdAt", DbConnectionHelper.ToDbDate(entity.CreatedAt));
                entity.Id = Convert.ToInt32(command.ExecuteScalar());
                return entity.Id;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException($"Part code '{entity.PartCode}' already exists or values are invalid.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException("Part could not be added.", ex);
            }
        }

        // [BÖLÜM: PartRepository > Update]
        // [AMAÇ: Parça bilgilerini (stok ve fiyat dahil) günceller]
        public bool Update(Part entity)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"UPDATE Parts SET Name = @name, PartCode = @code, StockQuantity = @stock,
                                               MinStock = @minStock, UnitPrice = @price
                                        WHERE Id = @id;";
                command.AddParam("@name", entity.Name);
                command.AddParam("@code", entity.PartCode);
                command.AddParam("@stock", entity.StockQuantity);
                command.AddParam("@minStock", entity.MinStock);
                command.AddParam("@price", DbConnectionHelper.ToDbMoney(entity.UnitPrice));
                command.AddParam("@id", entity.Id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException($"Part code '{entity.PartCode}' already exists or values are invalid.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Part #{entity.Id} could not be updated.", ex);
            }
        }

        // [BÖLÜM: PartRepository > AdjustStock]
        // [AMAÇ: Stoğa giriş/çıkış yapar (delta pozitif = giriş, negatif = çıkış); stok negatife düşemez]
        // [İÇERİK: WHERE koşulu ile atomik kontrol; yetersiz stokta false döner]
        public bool AdjustStock(int partId, int delta)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = @"UPDATE Parts SET StockQuantity = StockQuantity + @delta
                                        WHERE Id = @id AND StockQuantity + @delta >= 0;";
                command.AddParam("@delta", delta);
                command.AddParam("@id", partId);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Stock of part #{partId} could not be adjusted.", ex);
            }
        }

        // [BÖLÜM: PartRepository > Delete]
        // [AMAÇ: Parçayı siler; bir fişte kullanılmışsa FK RESTRICT nedeniyle anlamlı hata fırlatılır]
        public bool Delete(int id)
        {
            try
            {
                using var connection = DbConnectionHelper.CreateConnection();
                using var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Parts WHERE Id = @id;";
                command.AddParam("@id", id);
                return command.ExecuteNonQuery() > 0;
            }
            catch (Exception ex) when (DbConnectionHelper.IsConstraintViolation(ex))
            {
                throw new DataAccessException("This part has been used in service tickets and cannot be deleted.", ex);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Part #{id} could not be deleted.", ex);
            }
        }

        // [BÖLÜM: PartRepository > Query (yardımcı)]
        // [AMAÇ: SELECT çalıştırıp satırları Part nesnelerine dönüştürür]
        private static List<Part> Query(string sql, Action<SqliteCommand>? addParams = null)
        {
            var list = new List<Part>();
            using var connection = DbConnectionHelper.CreateConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            addParams?.Invoke(command);
            using var reader = command.ExecuteReader();

            // [BÖLÜM: Query > Okuma döngüsü]
            // [AMAÇ: Her satırı Part nesnesine çevirip listeye ekler]
            while (reader.Read())
            {
                list.Add(new Part
                {
                    Id = reader.GetInt("Id"),
                    Name = reader.GetStringOrEmpty("Name"),
                    PartCode = reader.GetStringOrEmpty("PartCode"),
                    StockQuantity = reader.GetInt("StockQuantity"),
                    MinStock = reader.GetInt("MinStock"),
                    UnitPrice = reader.GetMoney("UnitPrice"),
                    CreatedAt = reader.GetDate("CreatedAt")
                });
            }
            return list;
        }
    }
}
