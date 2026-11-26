-- [DOSYA: seed.sql] [KATMAN: Database]
-- [AÇIKLAMA: Örnek başlangıç verileri - müşteri, cihaz, parça, servis fişi ve kullanılan parça kayıtları]
-- [NOT: Users tablosu bu dosyada DEĞİL, DatabaseInitializer içinde C# ile (PBKDF2 hash) eklenir.
--       Sıra: 1 = admin (Admin), 2 = tech (Technician), 3 = ayse (Technician). Fişler TechnicianId 2/3'e bağlanır.]
-- [NOT: Tarihler 'now' tabanlı göreli hesaplanır; böylece dashboard grafikleri her zaman son ~6 ayın verisini gösterir]

-- [BÖLÜM: Seed > Customers]
-- [AMAÇ: 5 örnek müşteri]
INSERT INTO Customers (FullName, Phone, Email, Address, CreatedAt) VALUES
('Ahmet Yılmaz',  '05321234567', 'ahmet.yilmaz@example.com', 'Kadıköy, Istanbul',  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-200 days')),
('Elif Demir',    '05339876543', 'elif.demir@example.com',   'Çankaya, Ankara',    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-180 days')),
('Mehmet Kaya',   '05441112233', 'mehmet.kaya@example.com',  'Bornova, Izmir',     strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-150 days')),
('Zeynep Şahin',  '05554445566', 'zeynep.sahin@example.com', 'Nilüfer, Bursa',     strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-90 days')),
('Can Öztürk',    '05067778899', NULL,                       'Muratpaşa, Antalya', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-40 days'));

-- [BÖLÜM: Seed > Devices]
-- [AMAÇ: 7 örnek cihaz (Laptop + Smartphone karışık, TPH yapısı)]
INSERT INTO Devices (CustomerId, DeviceType, Brand, Model, SerialNumber, UnderWarranty, Processor, RamGb, Imei, OsName, CreatedAt) VALUES
(1, 'Laptop',     'Lenovo',  'ThinkPad T14',     'LNV-T14-88231',  1, 'Intel Core i7-1255U', 16,   NULL,              'Windows 11', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-190 days')),
(1, 'Smartphone', 'Apple',   'iPhone 13',        'APL-I13-55120',  0, NULL,                  NULL, '356789104523780', 'iOS 17',     strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-170 days')),
(2, 'Laptop',     'HP',      'Pavilion 15',      'HP-PV15-77310',  0, 'AMD Ryzen 5 5500U',   8,    NULL,              'Windows 10', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-175 days')),
(3, 'Smartphone', 'Samsung', 'Galaxy S22',       'SMS-S22-44019',  1, NULL,                  NULL, '352093118842656', 'Android 14', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-140 days')),
(3, 'Laptop',     'Asus',    'ZenBook 14',       'ASU-ZB14-90021', 1, 'Intel Core i5-1240P', 16,   NULL,              'Windows 11', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-100 days')),
(4, 'Smartphone', 'Xiaomi',  'Redmi Note 12',    'XMI-RN12-31877', 0, NULL,                  NULL, '864512037719241', 'Android 13', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-85 days')),
(5, 'Laptop',     'Dell',    'Inspiron 15 3520', 'DEL-I15-62245',  0, 'Intel Core i3-1215U', 8,    NULL,              'Windows 11', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-35 days'));

-- [BÖLÜM: Seed > Parts]
-- [AMAÇ: 9 yedek parça; RAM-DDR4-8, BAT-IP13 ve KBD-HP15 MinStock altında (düşük stok uyarısı testi)]
INSERT INTO Parts (Name, PartCode, StockQuantity, MinStock, UnitPrice) VALUES
('SSD 512GB NVMe',             'SSD-512-NVME', 12, 3,  1450.00),
('RAM DDR4 8GB',               'RAM-DDR4-8',    2, 5,   750.00),
('iPhone 13 Battery',          'BAT-IP13',      1, 3,   950.00),
('Galaxy S22 Screen Assembly', 'SCR-S22',       4, 2,  3200.00),
('Laptop Cooling Fan',         'FAN-LAP-01',    9, 3,   420.00),
('HP Pavilion 15 Keyboard',    'KBD-HP15',      0, 2,   680.00),
('USB-C Charging Port',        'USBC-PORT',    15, 5,   180.00),
('Thermal Paste 4g',           'THP-4G',       25, 10,   95.00),
('Laptop Adapter 65W',         'ADP-65W',       6, 2,   890.00);

-- [BÖLÜM: Seed > ServiceTickets]
-- [AMAÇ: 10 servis fişi; tüm durumlara dağılmış, son ~6 aya yayılmış (aylık gelir grafiği için)]
-- [İÇERİK: TechnicianId 2 = tech, 3 = ayse; tamamlanan/teslim edilen fişlerde CompletedDate dolu]
INSERT INTO ServiceTickets (DeviceId, TechnicianId, ProblemDescription, Diagnosis, Status, Priority, LaborCost, ReceivedDate, EstimatedDate, CompletedDate, CreatedAt) VALUES
(1, 2, 'Laptop overheats and shuts down under load.',          'Clogged fan, dried thermal paste.',     'Delivered',       'High',   600.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-165 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-160 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-161 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-165 days')),
(3, 3, 'Several keyboard keys not responding.',                'Liquid damage on keyboard membrane.',   'Delivered',       'Normal', 350.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-135 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-128 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-130 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-135 days')),
(2, 2, 'Battery drains very fast, phone turns off at 20%.',    'Battery health 71%, replacement needed.', 'Delivered',     'Normal', 400.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-105 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-100 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-102 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-105 days')),
(4, 3, 'Cracked screen after drop, touch partially working.',  'Screen assembly replacement.',          'Completed',       'Urgent', 750.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-75 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-70 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-71 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-75 days')),
(5, 2, 'System is very slow, disk usage always 100%.',         'Failing HDD, upgrade to SSD + RAM.',    'Delivered',       'Normal', 500.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-45 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-40 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-41 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-45 days')),
(6, 3, 'Phone does not charge with cable.',                    'Corroded USB-C port.',                  'Completed',       'High',   300.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-20 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-17 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-16 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-20 days')),
(7, 2, 'Laptop does not power on.',                            'Faulty power adapter suspected.',       'InRepair',        'High',   450.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-8 days'),   strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '+2 days'),   NULL,                                                           strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-8 days')),
(3, 3, 'Fan makes loud grinding noise.',                       'Fan bearing worn, part ordered.',       'WaitingForParts', 'Normal', 250.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-5 days'),   strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '+5 days'),   NULL,                                                           strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-5 days')),
(1, 2, 'Wi-Fi disconnects frequently.',                        NULL,                                    'Diagnosing',      'Low',      0.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-2 days'),   strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '+4 days'),   NULL,                                                           strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-2 days')),
(2, NULL, 'Face ID not working after software update.',        NULL,                                    'Received',        'Normal',   0.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-1 days'),   NULL,                                                           NULL,                                                           strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-1 days'));

-- [BÖLÜM: Seed > UsedParts]
-- [AMAÇ: Fişlerde kullanılan parçalar; UnitPrice kullanım anındaki fiyattır (seed stokları kullanım sonrası değerlerdir)]
INSERT INTO UsedParts (TicketId, PartId, Quantity, UnitPrice) VALUES
(1, 5, 1,  420.00),   -- Fiş 1: Fan
(1, 8, 1,   95.00),   -- Fiş 1: Termal macun
(2, 6, 1,  680.00),   -- Fiş 2: HP klavye
(3, 3, 1,  950.00),   -- Fiş 3: iPhone 13 batarya
(4, 4, 1, 3200.00),   -- Fiş 4: S22 ekran
(5, 1, 1, 1450.00),   -- Fiş 5: SSD
(5, 2, 1,  750.00),   -- Fiş 5: RAM
(6, 7, 1,  180.00),   -- Fiş 6: USB-C port
(7, 9, 1,  890.00);   -- Fiş 7: Adaptör
