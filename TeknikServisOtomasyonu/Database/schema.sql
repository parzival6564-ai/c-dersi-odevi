-- [DOSYA: schema.sql] [KATMAN: Database]
-- [AÇIKLAMA: Teknik Servis Otomasyonu SQLite veritabanı şeması - 4 ilişkisel tablo, FK + CHECK + UNIQUE kısıtları ve indeksler]
-- [NOT: Tarihler ISO-8601 TEXT ('yyyy-MM-dd HH:mm:ss') olarak saklanır; para alanları REAL saklanır, C# tarafında decimal'e çevrilir]
-- [SİLME KARARLARI: Customers->Devices RESTRICT (cihazı olan müşteri silinemez, servis geçmişi korunur);
--                   Devices->ServiceTickets RESTRICT (fişi olan cihaz silinemez);
--                   Users->ServiceTickets SET NULL (teknisyen silinirse fiş atanmamış kalır)]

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
-- [AMAÇ: Müşteri cihazları; DeviceType düz metin sütunudur ('Laptop' veya 'Smartphone'), CHECK kısıtı ile korunur]
CREATE TABLE IF NOT EXISTS Devices (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerId     INTEGER NOT NULL,
    DeviceType     TEXT    NOT NULL CHECK (DeviceType IN ('Laptop', 'Smartphone')),
    Brand          TEXT    NOT NULL,
    Model          TEXT    NOT NULL,
    SerialNumber   TEXT,
    UnderWarranty  INTEGER NOT NULL DEFAULT 0 CHECK (UnderWarranty IN (0, 1)),
    CreatedAt      TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    FOREIGN KEY (CustomerId) REFERENCES Customers(Id) ON DELETE RESTRICT
);

-- [BÖLÜM: Tablo > ServiceTickets]
-- [AMAÇ: Servis/arıza fişleri - cihaz, atanan teknisyen, arıza açıklaması, durum (4 adım), ücret ve tarihler]
CREATE TABLE IF NOT EXISTS ServiceTickets (
    Id                  INTEGER PRIMARY KEY AUTOINCREMENT,
    DeviceId            INTEGER NOT NULL,
    TechnicianId        INTEGER,
    ProblemDescription  TEXT    NOT NULL,
    Status              TEXT    NOT NULL DEFAULT 'Received'
                        CHECK (Status IN ('Received', 'InRepair', 'Completed', 'Delivered')),
    LaborCost           REAL    NOT NULL DEFAULT 0 CHECK (LaborCost >= 0),
    ReceivedDate        TEXT    NOT NULL,
    CompletedDate       TEXT,
    CreatedAt           TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime')),
    FOREIGN KEY (DeviceId)     REFERENCES Devices(Id) ON DELETE RESTRICT,
    FOREIGN KEY (TechnicianId) REFERENCES Users(Id)   ON DELETE SET NULL
);

-- [BÖLÜM: İndeksler]
-- [AMAÇ: Sık kullanılan arama/join/filtre sütunlarında sorgu performansı]
CREATE INDEX IF NOT EXISTS IX_Customers_FullName       ON Customers(FullName);
CREATE INDEX IF NOT EXISTS IX_Devices_CustomerId       ON Devices(CustomerId);
CREATE INDEX IF NOT EXISTS IX_Tickets_DeviceId         ON ServiceTickets(DeviceId);
CREATE INDEX IF NOT EXISTS IX_Tickets_TechnicianId     ON ServiceTickets(TechnicianId);
CREATE INDEX IF NOT EXISTS IX_Tickets_Status           ON ServiceTickets(Status);
CREATE INDEX IF NOT EXISTS IX_Tickets_ReceivedDate     ON ServiceTickets(ReceivedDate);
