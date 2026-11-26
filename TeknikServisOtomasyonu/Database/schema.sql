-- [DOSYA: schema.sql] [KATMAN: Database]
-- [AÇIKLAMA: Teknik Servis Otomasyonu SQLite veritabanı şeması - 6 ilişkisel tablo, FK + CHECK + UNIQUE kısıtları ve indeksler]
-- [NOT: Tarihler ISO-8601 TEXT ('yyyy-MM-dd HH:mm:ss') olarak saklanır; para alanları REAL saklanır, C# tarafında decimal'e çevrilir]
-- [SİLME KARARLARI: Customers->Devices RESTRICT (cihazı olan müşteri silinemez, servis geçmişi korunur);
--                   Devices->ServiceTickets RESTRICT (fişi olan cihaz silinemez);
--                   Users->ServiceTickets SET NULL (teknisyen silinirse fiş atanmamış kalır);
--                   ServiceTickets->UsedParts CASCADE (fiş silinince kullanılan parça satırları da silinir);
--                   Parts->UsedParts RESTRICT (bir fişte kullanılmış parça silinemez)]

PRAGMA foreign_keys = ON;

-- [BÖLÜM: Tablo > Users]
-- [AMAÇ: Sisteme giriş yapan kullanıcılar (Admin / Technician); şifre PBKDF2 hash + salt olarak tutulur]
CREATE TABLE IF NOT EXISTS Users (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    Username      TEXT    NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash  TEXT    NOT NULL,
    Salt          TEXT    NOT NULL,
    FullName      TEXT    NOT NULL,
    Role          TEXT    NOT NULL CHECK (Role IN ('Admin', 'Technician')),
    IsActive      INTEGER NOT NULL DEFAULT 1 CHECK (IsActive IN (0, 1)),
    CreatedAt     TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'))
);

-- [BÖLÜM: Tablo > Customers]
-- [AMAÇ: Servise cihaz getiren müşteriler]
CREATE TABLE IF NOT EXISTS Customers (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName   TEXT NOT NULL,
    Phone      TEXT NOT NULL,
    Email      TEXT,
    Address    TEXT,
    CreatedAt  TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'))
);

-- [BÖLÜM: Tablo > Devices]
-- [AMAÇ: Müşteri cihazları - Tek Tablo Kalıtımı (TPH): DeviceType sütunu Laptop/Smartphone ayrımını yapar]
-- [İÇERİK: Laptop'a özel Processor/RamGb, Smartphone'a özel Imei sütunları; diğer tipte NULL kalır]
CREATE TABLE IF NOT EXISTS Devices (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerId     INTEGER NOT NULL,
    DeviceType     TEXT    NOT NULL CHECK (DeviceType IN ('Laptop', 'Smartphone')),
    Brand          TEXT    NOT NULL,
    Model          TEXT    NOT NULL,
    SerialNumber   TEXT,
    UnderWarranty  INTEGER NOT NULL DEFAULT 0 CHECK (UnderWarranty IN (0, 1)),
    Processor      TEXT,
    RamGb          INTEGER CHECK (RamGb IS NULL OR RamGb > 0),
    Imei           TEXT,
    OsName         TEXT,
    CreatedAt      TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id) ON DELETE RESTRICT
);

-- [BÖLÜM: Tablo > ServiceTickets]
-- [AMAÇ: Servis/arıza fişleri - cihaz, atanan teknisyen, durum, öncelik, işçilik ücreti ve tarihler]
CREATE TABLE IF NOT EXISTS ServiceTickets (
    Id                  INTEGER PRIMARY KEY AUTOINCREMENT,
    DeviceId            INTEGER NOT NULL,
    TechnicianId        INTEGER,
    ProblemDescription  TEXT    NOT NULL,
    Diagnosis           TEXT,
    Status              TEXT    NOT NULL DEFAULT 'Received'
                        CHECK (Status IN ('Received', 'Diagnosing', 'WaitingForParts', 'InRepair', 'Completed', 'Delivered', 'Cancelled')),
    Priority            TEXT    NOT NULL DEFAULT 'Normal'
                        CHECK (Priority IN ('Low', 'Normal', 'High', 'Urgent')),
    LaborCost           REAL    NOT NULL DEFAULT 0 CHECK (LaborCost >= 0),
    ReceivedDate        TEXT    NOT NULL,
    EstimatedDate       TEXT,
    CompletedDate       TEXT,
    CreatedAt           TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    FOREIGN KEY (DeviceId)     REFERENCES Devices(Id) ON DELETE RESTRICT,
    FOREIGN KEY (TechnicianId) REFERENCES Users(Id)   ON DELETE SET NULL
);

-- [BÖLÜM: Tablo > Parts]
-- [AMAÇ: Yedek parça stok kartları - stok miktarı negatif olamaz, MinStock altı uyarı için kullanılır]
CREATE TABLE IF NOT EXISTS Parts (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    Name           TEXT    NOT NULL,
    PartCode       TEXT    NOT NULL UNIQUE COLLATE NOCASE,
    StockQuantity  INTEGER NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    MinStock       INTEGER NOT NULL DEFAULT 0 CHECK (MinStock >= 0),
    UnitPrice      REAL    NOT NULL DEFAULT 0 CHECK (UnitPrice >= 0),
    CreatedAt      TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime'))
);

-- [BÖLÜM: Tablo > UsedParts]
-- [AMAÇ: Bir servis fişinde kullanılan parçalar (fiş-parça ara tablosu); UnitPrice kullanım anındaki fiyatı saklar]
CREATE TABLE IF NOT EXISTS UsedParts (
    Id         INTEGER PRIMARY KEY AUTOINCREMENT,
    TicketId   INTEGER NOT NULL,
    PartId     INTEGER NOT NULL,
    Quantity   INTEGER NOT NULL CHECK (Quantity > 0),
    UnitPrice  REAL    NOT NULL CHECK (UnitPrice >= 0),
    CreatedAt  TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    FOREIGN KEY (TicketId) REFERENCES ServiceTickets(Id) ON DELETE CASCADE,
    FOREIGN KEY (PartId)   REFERENCES Parts(Id)          ON DELETE RESTRICT
);

-- [BÖLÜM: İndeksler]
-- [AMAÇ: Sık kullanılan arama/join/filtre sütunlarında sorgu performansı]
CREATE INDEX IF NOT EXISTS IX_Customers_FullName       ON Customers(FullName);
CREATE INDEX IF NOT EXISTS IX_Devices_CustomerId       ON Devices(CustomerId);
CREATE INDEX IF NOT EXISTS IX_Devices_SerialNumber     ON Devices(SerialNumber);
CREATE INDEX IF NOT EXISTS IX_Tickets_DeviceId         ON ServiceTickets(DeviceId);
CREATE INDEX IF NOT EXISTS IX_Tickets_TechnicianId     ON ServiceTickets(TechnicianId);
CREATE INDEX IF NOT EXISTS IX_Tickets_Status           ON ServiceTickets(Status);
CREATE INDEX IF NOT EXISTS IX_Tickets_ReceivedDate     ON ServiceTickets(ReceivedDate);
CREATE INDEX IF NOT EXISTS IX_UsedParts_TicketId       ON UsedParts(TicketId);
CREATE INDEX IF NOT EXISTS IX_UsedParts_PartId         ON UsedParts(PartId);
