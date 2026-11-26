// [DOSYA: DeviceManager.cs] [KATMAN: Business]
// [AÇIKLAMA: Cihaz (Laptop/Smartphone) kayıtları için iş kuralları, türe göre nesne üretimi ve silme kısıtı]

using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > DeviceManager]
    // [AMAÇ: Cihaz ekleme/güncelleme/silme işlemlerini doğrulama ve ilişki kontrolleriyle yapmak]
    // [İÇERİK: CreateDevice fabrika metodu (polimorfizm), müşteri varlık kontrolü, IMEI Luhn kontrolü,
    //          servis fişi olan cihaz silinemez]
    public class DeviceManager : ManagerBase
    {
        // [BÖLÜM: DeviceManager > Cihaz türleri]
        // [AMAÇ: ComboBox'larda gösterilecek desteklenen cihaz türleri (GetDeviceType() değerleriyle aynı)]
        public const string LaptopType = "Laptop";
        public const string SmartphoneType = "Smartphone";

        // [BÖLÜM: Business > DeviceManager > DeviceTypes]
        // [AMAÇ: Arayüzdeki cihaz türü ComboBox'ının veri kaynağı]
        // [İÇERİK: Salt okunur liste: LaptopType ve SmartphoneType sabitleri (Device.GetDeviceType() ile aynı metinler)]
        public static IReadOnlyList<string> DeviceTypes { get; } = new[] { LaptopType, SmartphoneType };

        // [BÖLÜM: DeviceManager > Bağımlılıklar]
        // [AMAÇ: Cihaz verisi ve müşteri varlık kontrolü için repository'ler]
        private readonly DeviceRepository _deviceRepository;
        private readonly CustomerRepository _customerRepository;

        // [BÖLÜM: DeviceManager > Kurucu]
        // [AMAÇ: Varsayılan repository'lerle veya dışarıdan verilenlerle oluşturma]
        public DeviceManager() : this(new DeviceRepository(), new CustomerRepository())
        {
        }

        // [BÖLÜM: Business > DeviceManager > Kurucu (bağımlılık enjeksiyonu)]
        // [AMAÇ: Cihaz ve müşteri repository'leri dışarıdan verilerek yöneticiyi oluşturur]
        // [İÇERİK: CustomerRepository, cihaz eklenirken müşterinin var olduğunu doğrulamak için tutulur]
        public DeviceManager(DeviceRepository deviceRepository, CustomerRepository customerRepository)
        {
            _deviceRepository = deviceRepository;
            _customerRepository = customerRepository;
        }

        // [BÖLÜM: DeviceManager > CreateDevice (fabrika)]
        // [AMAÇ: Seçilen tür adına göre doğru alt sınıf nesnesini üretir (Device abstract olduğu için)]
        public static Device CreateDevice(string deviceType)
        {
            return deviceType switch
            {
                LaptopType => new Laptop(),
                SmartphoneType => new Smartphone(),
                _ => throw new BusinessException($"Unknown device type: '{deviceType}'.")
            };
        }

        // [BÖLÜM: DeviceManager > Okuma metotları]
        // [AMAÇ: Tüm cihazlar, tek cihaz, müşteriye ait cihazlar ve arama]
        public List<Device> GetAll()
        {
            return Execute(() => _deviceRepository.GetAll());
        }

        // [BÖLÜM: Business > DeviceManager > GetById]
        // [AMAÇ: Id'si verilen cihazı somut tipiyle (Laptop/Smartphone) getirir]
        // [İÇERİK: Kayıt yoksa BusinessException; dönen nesne repository'nin DeviceType'a göre ürettiği alt sınıftır]
        public Device GetById(int id)
        {
            return Execute(() => _deviceRepository.GetById(id)
                                 ?? throw new BusinessException($"Device #{id} was not found."));
        }

        // [BÖLÜM: Business > DeviceManager > GetByCustomer]
        // [AMAÇ: Bir müşteriye ait tüm cihazları listeler]
        // [İÇERİK: Servis fişi oluştururken müşteri seçilince cihaz ComboBox'ını doldurmak için kullanılır]
        public List<Device> GetByCustomer(int customerId)
        {
            return Execute(() => _deviceRepository.GetByCustomer(customerId));
        }

        // [BÖLÜM: Business > DeviceManager > Search]
        // [AMAÇ: Marka/model/seri no/müşteri adına göre cihaz arar]
        // [İÇERİK: Terim boşsa GetAll(); değilse kırpılmış terimle repository araması (Execute ile sarılı)]
        public List<Device> Search(string? term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();
            return Execute(() => _deviceRepository.Search(term.Trim()));
        }

        // [BÖLÜM: DeviceManager > Add]
        // [AMAÇ: Yeni cihazı doğrulayıp kaydeder ve yeni Id'yi döndürür]
        public int Add(Device device)
        {
            Session.RequireLogin();
            return Execute(() =>
            {
                Prepare(device);
                return _deviceRepository.Add(device);
            });
        }

        // [BÖLÜM: DeviceManager > Update]
        // [AMAÇ: Mevcut cihazı doğrulayıp günceller]
        public void Update(Device device)
        {
            Session.RequireLogin();
            Execute(() =>
            {
                Prepare(device);
                if (!_deviceRepository.Update(device))
                    throw new BusinessException($"Device #{device.Id} was not found.");
            });
        }

        // [BÖLÜM: DeviceManager > Delete]
        // [AMAÇ: Cihazı siler; servis fişi varsa silmeye izin vermez (geçmiş kayıtlar korunur)]
        public void Delete(int id)
        {
            Session.RequireLogin();
            Execute(() =>
            {
                if (_deviceRepository.HasTickets(id))
                    throw new BusinessException(
                        "This device has service tickets and cannot be deleted.");
                if (!_deviceRepository.Delete(id))
                    throw new BusinessException($"Device #{id} was not found.");
            });
        }

        // [BÖLÜM: DeviceManager > Prepare (yardımcı)]
        // [AMAÇ: Doğrulama + müşteri varlık kontrolü + boş isteğe bağlı alanları null yapma]
        // [İÇERİK: Repository/Execute içinde çağrılır; müşteri yoksa anlaşılır mesaj verilir]
        private void Prepare(Device device)
        {
            if (device == null)
                throw new BusinessException("Device information is missing.");

            ValidationHelper.ValidateDevice(device).ThrowIfInvalid();

            if (_customerRepository.GetById(device.CustomerId) == null)
                throw new BusinessException("The selected customer does not exist.");

            device.SerialNumber = NullIfEmpty(device.SerialNumber);
            device.OsName = NullIfEmpty(device.OsName);
            if (device is Smartphone phone)
                phone.Imei = NullIfEmpty(phone.Imei);
            else if (device is Laptop laptop)
                laptop.Processor = NullIfEmpty(laptop.Processor);
        }

        // [BÖLÜM: DeviceManager > NullIfEmpty (yardımcı)]
        // [AMAÇ: Boş/boşluklu metni null'a, dolu metni kırpılmış hale çevirir]
        private static string? NullIfEmpty(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
