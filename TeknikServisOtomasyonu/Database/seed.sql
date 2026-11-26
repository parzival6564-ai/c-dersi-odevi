-- [DOSYA: seed.sql] [KATMAN: Database]
-- [AÇIKLAMA: Örnek başlangıç verileri - müşteri, cihaz ve servis fişi kayıtları]
-- [NOT: Users tablosu bu dosyada DEĞİL, DatabaseInitializer içinde C# ile (PBKDF2 hash) eklenir.
--       Sıra: 1 = admin (Admin), 2 = tech (Technician), 3 = ayse (Technician). Fişler TechnicianId 2/3'e bağlanır.]
-- [NOT: Tarihler 'now' tabanlı göreli hesaplanır; böylece dashboard ve raporlar her zaman son ~6 ayın verisini gösterir]

-- [BÖLÜM: Seed > Customers]
-- [AMAÇ: 5 örnek müşteri]
INSERT INTO Customers (FullName, Phone, Email, Address, CreatedAt) VALUES
('Ahmet Yılmaz',  '05321234567', 'ahmet.yilmaz@example.com', 'Kadıköy, Istanbul',  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-200 days')),
('Elif Demir',    '05339876543', 'elif.demir@example.com',   'Çankaya, Ankara',    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-180 days')),
('Mehmet Kaya',   '05441112233', 'mehmet.kaya@example.com',  'Bornova, Izmir',     strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-150 days')),
('Zeynep Şahin',  '05554445566', 'zeynep.sahin@example.com', 'Nilüfer, Bursa',     strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-90 days')),
('Can Öztürk',    '05067778899', NULL,                       'Muratpaşa, Antalya', strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-40 days'));

-- [BÖLÜM: Seed > Devices]
-- [AMAÇ: 7 örnek cihaz (DeviceType metin sütunu: 'Laptop' / 'Smartphone')]
INSERT INTO Devices (CustomerId, DeviceType, Brand, Model, SerialNumber, UnderWarranty, CreatedAt) VALUES
(1, 'Laptop',     'Lenovo',  'ThinkPad T14',     'LNV-T14-88231',  1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-190 days')),
(1, 'Smartphone', 'Apple',   'iPhone 13',        'APL-I13-55120',  0, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-170 days')),
(2, 'Laptop',     'HP',      'Pavilion 15',      'HP-PV15-77310',  0, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-175 days')),
(3, 'Smartphone', 'Samsung', 'Galaxy S22',       'SMS-S22-44019',  1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-140 days')),
(3, 'Laptop',     'Asus',    'ZenBook 14',       NULL,             1, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-100 days')),
(4, 'Smartphone', 'Xiaomi',  'Redmi Note 12',    'XMI-RN12-31877', 0, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-85 days')),
(5, 'Laptop',     'Dell',    'Inspiron 15 3520', 'DEL-I15-62245',  0, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-35 days'));

-- [BÖLÜM: Seed > ServiceTickets]
-- [AMAÇ: 10 servis fişi; 4 duruma dağılmış, son ~6 aya yayılmış (aylık gelir raporu için)]
-- [İÇERİK: TechnicianId 2 = tech, 3 = ayse; LaborCost = fiyat; tamamlanan/teslim edilen fişlerde CompletedDate dolu]
INSERT INTO ServiceTickets (DeviceId, TechnicianId, ProblemDescription, Status, LaborCost, ReceivedDate, CompletedDate, CreatedAt) VALUES
(1, 2, 'Laptop overheats and shuts down under load.',         'Delivered', 1150.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-165 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-161 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-165 days')),
(3, 3, 'Several keyboard keys not responding.',               'Delivered', 1300.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-135 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-130 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-135 days')),
(2, 2, 'Battery drains very fast, phone turns off at 20%.',   'Delivered', 1450.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-105 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-102 days'), strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-105 days')),
(4, 3, 'Cracked screen after drop, touch partially working.', 'Delivered', 3900.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-75 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-71 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-75 days')),
(5, 2, 'System is very slow, disk usage always 100%.',        'Delivered', 2700.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-45 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-41 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-45 days')),
(6, 3, 'Phone does not charge with cable.',                   'Completed',  550.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-20 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-16 days'),  strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-20 days')),
(1, 2, 'Wi-Fi card replacement requested.',                   'Completed',  850.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-6 days'),   strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-1 days'),   strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-6 days')),
(7, 2, 'Laptop does not power on.',                           'InRepair',  1200.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-8 days'),   NULL, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-8 days')),
(3, 3, 'Fan makes loud grinding noise.',                      'InRepair',   650.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-5 days'),   NULL, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-5 days')),
(2, 3, 'Face ID not working after software update.',          'Received',     0.00,
    strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-1 days'),   NULL, strftime('%Y-%m-%d %H:%M:%S', 'now', 'localtime', '-1 days'));
