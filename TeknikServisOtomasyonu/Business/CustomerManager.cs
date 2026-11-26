// [DOSYA: CustomerManager.cs] [KATMAN: Business]
// [AÇIKLAMA: Müşteri kayıtları için iş kuralları: doğrulama, telefon normalizasyonu, silme kısıtı]

using TeknikServisOtomasyonu.DataAccess;
using TeknikServisOtomasyonu.Entities;

namespace TeknikServisOtomasyonu.Business
{
    // [BÖLÜM: Business > CustomerManager]
    // [AMAÇ: Formların müşteri işlemlerini repository'ye doğrudan değil, kurallardan geçirerek yapmasını sağlamak]
    // [İÇERİK: GetAll/GetById/Search/Add/Update/Delete; cihazı olan müşteri silinemez; tüm hatalar BusinessException]
    public class CustomerManager : ManagerBase
    {
        // [BÖLÜM: CustomerManager > Bağımlılıklar]
        // [AMAÇ: Müşteri verisine erişim için repository]
        private readonly CustomerRepository _customerRepository;

        // [BÖLÜM: CustomerManager > Kurucu]
        // [AMAÇ: Varsayılan repository ile veya dışarıdan verilen repository ile oluşturma]
        public CustomerManager() : this(new CustomerRepository())
        {
        }

        // [BÖLÜM: Business > CustomerManager > Kurucu (bağımlılık enjeksiyonu)]
        // [AMAÇ: Dışarıdan verilen CustomerRepository ile yöneticiyi oluşturur]
        // [İÇERİK: Parametresiz kurucu varsayılan repository ile bu kurucuya zincirlenir (: this(...))]
        public CustomerManager(CustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        // [BÖLÜM: CustomerManager > Okuma metotları]
        // [AMAÇ: Müşteri listesi, tek müşteri ve arama; boş arama terimi tüm listeyi döndürür]
        public List<Customer> GetAll()
        {
            return Execute(() => _customerRepository.GetAll());
        }

        // [BÖLÜM: Business > CustomerManager > GetById]
        // [AMAÇ: Id'si verilen müşteriyi getirir]
        // [İÇERİK: Kayıt yoksa '?? throw' ile BusinessException fırlatır; veri hatası Execute ile çevrilir]
        public Customer GetById(int id)
        {
            return Execute(() => _customerRepository.GetById(id)
                                 ?? throw new BusinessException($"Customer #{id} was not found."));
        }

        // [BÖLÜM: Business > CustomerManager > Search]
        // [AMAÇ: Ad/telefon/e-postaya göre müşteri arar]
        // [İÇERİK: Terim boşsa GetAll() döner; değilse kırpılmış terimle repository'de LIKE araması yapılır]
        public List<Customer> Search(string? term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();
            return Execute(() => _customerRepository.Search(term.Trim()));
        }

        // [BÖLÜM: CustomerManager > Add]
        // [AMAÇ: Yeni müşteriyi doğrulayıp kaydeder ve yeni Id'yi döndürür]
        // [İÇERİK: Oturum kontrolü → doğrulama → telefon/e-posta normalizasyonu → INSERT]
        public int Add(Customer customer)
        {
            Session.RequireLogin();
            Prepare(customer);
            return Execute(() => _customerRepository.Add(customer));
        }

        // [BÖLÜM: CustomerManager > Update]
        // [AMAÇ: Mevcut müşteriyi doğrulayıp günceller]
        public void Update(Customer customer)
        {
            Session.RequireLogin();
            Prepare(customer);
            Execute(() =>
            {
                if (!_customerRepository.Update(customer))
                    throw new BusinessException($"Customer #{customer.Id} was not found.");
            });
        }

        // [BÖLÜM: CustomerManager > Delete]
        // [AMAÇ: Müşteriyi siler; kayıtlı cihazı varsa silmeye izin vermez]
        // [İÇERİK: HasDevices iş kuralı kontrolü (veritabanı FK hatasından önce anlaşılır mesaj)]
        public void Delete(int id)
        {
            Session.RequireLogin();
            Execute(() =>
            {
                if (_customerRepository.HasDevices(id))
                    throw new BusinessException(
                        "This customer has registered devices and cannot be deleted. Delete the devices first.");
                if (!_customerRepository.Delete(id))
                    throw new BusinessException($"Customer #{id} was not found.");
            });
        }

        // [BÖLÜM: CustomerManager > Prepare (yardımcı)]
        // [AMAÇ: Kaydetmeden önce doğrulama yapar ve verileri standart biçime getirir]
        // [İÇERİK: Telefon "0XXXXXXXXXX" biçimine çevrilir; boş e-posta/adres null olarak saklanır]
        private static void Prepare(Customer customer)
        {
            if (customer == null)
                throw new BusinessException("Customer information is missing.");

            ValidationHelper.ValidateCustomer(customer).ThrowIfInvalid();

            customer.Phone = ValidationHelper.NormalizePhone(customer.Phone)!;
            customer.Email = string.IsNullOrWhiteSpace(customer.Email) ? null : customer.Email.Trim().ToLowerInvariant();
            customer.Address = string.IsNullOrWhiteSpace(customer.Address) ? null : customer.Address.Trim();
        }
    }
}
