// [DOSYA: DeviceManager.cs] [KATMAN: Business]
// [AÇIKLAMA: Cihaz kayıtları için iş kuralları, müşteri varlık kontrolü ve silme kısıtı]

using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > DeviceManager]
    // [AMAÇ: Cihaz ekleme/güncelleme/silme işlemlerini doğrulama ve ilişki kontrolleriyle yapmak]
    // [İÇERİK: Tür (Laptop/Smartphone) metin doğrulaması, müşteri varlık kontrolü, servis fişi olan cihaz silinemez]
    public class DeviceManager : ManagerBase
    {
        // [BÖLÜM: Business > DeviceManager > Bağımlılıklar]
        // [AMAÇ: Cihaz verisi ve müşteri varlık kontrolü için repository'ler]
        // [İÇERİK: Kurucu ile verilir (bağımlılık enjeksiyonu)]
        private readonly DeviceRepository _deviceRepository;
        private readonly CustomerRepository _customerRepository;

        // [BÖLÜM: Business > DeviceManager > Kurucu]
        // [AMAÇ: Varsayılan repository'lerle oluşturma]
        // [İÇERİK: Aşağıdaki bağımlılık enjeksiyonlu kurucuya yönlendirir]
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

        // [BÖLÜM: Business > DeviceManager > GetAll]
        // [AMAÇ: Tüm cihazları listeler]
        // [İÇERİK: Execute ile DataAccessException → BusinessException dönüşümü]
        public List<Device> GetAll()
        {
            return Execute(() => _deviceRepository.GetAll());
        }

        // [BÖLÜM: Business > DeviceManager > GetById]
        // [AMAÇ: Id'si verilen cihazı getirir]
        // [İÇERİK: Kayıt yoksa BusinessException]
        public Device GetById(int id)
        {
            return Execute(() => _deviceRepository.GetById(id)
                                 ?? throw new BusinessException($"Device #{id} was not found."));
        }

        // [BÖLÜM: Business > DeviceManager > GetByCustomer]
        // [AMAÇ: Bir müşteriye ait tüm cihazları listeler]
        // [İÇERİK: Fiş formunda müşteri seçilince cihaz ComboBox'ını doldurmak için kullanılır]
        public List<Device> GetByCustomer(int customerId)
        {
            return Execute(() => _deviceRepository.GetByCustomer(customerId));
        }

        // [BÖLÜM: Business > DeviceManager > Search]
        // [AMAÇ: Tür/marka/model/seri no/müşteri adına göre cihaz arar]
        // [İÇERİK: Terim boşsa GetAll()]
        public List<Device> Search(string? term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();
            return Execute(() => _deviceRepository.Search(term.Trim()));
        }

        // [BÖLÜM: Business > DeviceManager > Add]
        // [AMAÇ: Yeni cihazı doğrulayıp kaydeder ve yeni Id'yi döndürür]
        // [İÇERİK: Oturum zorunlu; Prepare ile doğrulama]
        public int Add(Device device)
        {
            Session.RequireLogin();
            return Execute(() =>
            {
                Prepare(device);
                return _deviceRepository.Add(device);
            });
        }

        // [BÖLÜM: Business > DeviceManager > Update]
        // [AMAÇ: Mevcut cihazı doğrulayıp günceller]
        // [İÇERİK: Kayıt bulunamazsa BusinessException]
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

        // [BÖLÜM: Business > DeviceManager > Delete]
        // [AMAÇ: Cihazı siler; servis fişi varsa silmeye izin vermez (geçmiş kayıtlar korunur)]
        // [İÇERİK: HasTickets ön kontrolü + repository silme]
        public void Delete(int id)
        {
            Session.RequireLogin();
            Execute(() =>
            {
                if (_deviceRepository.HasTickets(id))
                    throw new BusinessException("This device has service tickets and cannot be deleted.");
                if (!_deviceRepository.Delete(id))
                    throw new BusinessException($"Device #{id} was not found.");
            });
        }

        // [BÖLÜM: Business > DeviceManager > Prepare (yardımcı)]
        // [AMAÇ: Doğrulama + müşteri varlık kontrolü + boş seri no'yu null yapma]
        // [İÇERİK: Müşteri yoksa anlaşılır mesaj verilir]
        private void Prepare(Device device)
        {
            if (device == null)
                throw new BusinessException("Device information is missing.");

            ValidationHelper.ValidateDevice(device).ThrowIfInvalid();

            if (_customerRepository.GetById(device.CustomerId) == null)
                throw new BusinessException("The selected customer does not exist.");

            device.SerialNumber = string.IsNullOrWhiteSpace(device.SerialNumber) ? null : device.SerialNumber.Trim();
        }
    }
}
