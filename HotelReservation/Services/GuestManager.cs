// Mümin Yılmazer — Rezervasyon Modülü

using HotelReservation.Interfaces;
using HotelReservation.Models;
using HotelReservation.Repositories;

namespace HotelReservation.Services;

// Misafir iş kuralları. DI container yok; bağımlılık constructor'dan verilir (11_Interface)
public class GuestManager
{
    public const int MinAdultAge = 18;           // Rezervasyon sahibi reşit olmalı; public: formdaki DateTimePicker sınırı da buradan okunur
    public const int MaxAgeYears = 120;          // Bundan yaşlı doğum tarihi yazım hatası sayılır
    private const int IdentityNumberLength = 11; // T.C. kimlik numarası hane sayısı
    private const int PhoneLength = 11;          // Başında 0 ile: 05321112233
    private const int NameMinLength = 2;         // Ad ve soyadın en az harf sayısı
    private const char LeadingZero = '0';        // Telefon bununla başlar, kimlik numarası bununla başlayamaz

    private readonly IGuestRepository _guestRepository;

    // Formlar bunu kullanır: gerçek repository ile kurulur (constructor overloading — 3_OOP)
    public GuestManager() : this(new GuestRepository())
    {
    }

    // Bağımlılık dışarıdan interface olarak gelir (11_Interface — gevşek bağlılık)
    public GuestManager(IGuestRepository guestRepository)
    {
        _guestRepository = guestRepository;
    }

    // Misafirler grid'i ve rezervasyon formundaki ComboBox için ekran satırları; arama repository'de uygulanır
    public List<GuestListItem> GetGuestList(string searchText) => _guestRepository.Search(searchText.Trim());

    // Tek misafir (düzenleme formu için)
    public Guest? GetGuest(int id) => _guestRepository.GetById(id);

    // Kuralları kontrol eder, misafiri ekler
    public void AddGuest(Guest guest)
    {
        ValidateGuest(guest);
        _guestRepository.Add(guest);
    }

    // Kuralları kontrol eder, misafiri günceller
    public void UpdateGuest(Guest guest)
    {
        ValidateGuest(guest);
        _guestRepository.Update(guest);
    }

    // Rezervasyonu olan misafir silinmez: geçmiş konaklama ve fatura kayıtları misafirsiz kalmasın
    public void DeleteGuest(int id)
    {
        if (_guestRepository.HasReservations(id))
        {
            throw new BusinessRuleException("Bu misafirin rezervasyon kaydı var, silinemez.");
        }
        _guestRepository.Delete(id);
    }

    // Bütün misafir kuralları; her alanın kontrolü kendi metodunda
    private void ValidateGuest(Guest guest)
    {
        ValidateNames(guest);
        ValidatePhone(guest);
        ValidateEmail(guest);
        ValidateBirthDate(guest);
        ValidateIdentityNumber(guest);
    }

    // Ad ve soyad zorunlu; en az 2 harf, sadece harf ve boşluk içerebilir
    private static void ValidateNames(Guest guest)
    {
        if (string.IsNullOrWhiteSpace(guest.FirstName) || string.IsNullOrWhiteSpace(guest.LastName))
        {
            throw new BusinessRuleException("Ad ve soyad boş bırakılamaz.");
        }
        if (!TextRules.IsAllLetters(guest.FirstName) || !TextRules.IsAllLetters(guest.LastName))
        {
            throw new BusinessRuleException("Ad ve soyad sadece harf ve boşluk içerebilir.");
        }
        if (guest.FirstName.Trim().Length < NameMinLength || guest.LastName.Trim().Length < NameMinLength)
        {
            throw new BusinessRuleException($"Ad ve soyad en az {NameMinLength} harf olmalıdır.");
        }
    }

    // Telefon zorunlu; tam 11 hane, sadece rakam ve 0 ile başlar
    private static void ValidatePhone(Guest guest)
    {
        if (string.IsNullOrWhiteSpace(guest.Phone))
        {
            throw new BusinessRuleException("Telefon numarası boş bırakılamaz.");
        }
        if (guest.Phone.Length != PhoneLength || !TextRules.IsAllDigits(guest.Phone) || guest.Phone[0] != LeadingZero)
        {
            throw new BusinessRuleException($"Telefon numarası 0 ile başlamalı ve {PhoneLength} haneli olmalıdır. Örnek: 05321112233");
        }
    }

    // Doğum tarihi opsiyoneldir; girildiyse misafir 18 ile 120 yaş arasında olmalı (bugünden ileri tarih de 18 yaş kuralına takılır)
    private static void ValidateBirthDate(Guest guest)
    {
        if (!guest.BirthDate.HasValue)
        {
            return;
        }
        var birthDate = guest.BirthDate.Value.Date;
        if (birthDate > DateTime.Today.AddYears(-MinAdultAge))
        {
            throw new BusinessRuleException($"Misafir {MinAdultAge} yaşından küçük olamaz.");
        }
        if (birthDate < DateTime.Today.AddYears(-MaxAgeYears))
        {
            throw new BusinessRuleException($"Doğum tarihi geçersiz ({MaxAgeYears} yaşından büyük olamaz).");
        }
    }

    // E-posta opsiyoneldir; yazıldıysa biçimi doğru olmalı
    private static void ValidateEmail(Guest guest)
    {
        if (!string.IsNullOrWhiteSpace(guest.Email) && !IsEmailFormatValid(guest.Email))
        {
            throw new BusinessRuleException("E-posta adresi geçersiz. Örnek: ad.soyad@example.com");
        }
    }

    // Boşluk, virgül ve yan yana iki nokta yok; başta olmayan tek bir @ var, @'den sonra nokta var ve nokta sonda değil
    private static bool IsEmailFormatValid(string email)
    {
        int atIndex = email.IndexOf('@');
        if (email.Contains(' ') || email.Contains(',') || email.Contains(".."))
        {
            return false;
        }
        if (atIndex <= 0 || atIndex != email.LastIndexOf('@')) // İlk ve son @ aynı yerdeyse tek @ vardır
        {
            return false;
        }
        int dotIndex = email.IndexOf('.', atIndex); // Aramaya @'den başlanır; nokta yoksa -1 döner
        return dotIndex > atIndex + 1 && !email.EndsWith('.');
    }

    // Kimlik no zorunlu, tam 11 hane, sadece rakam, 0 ile başlamaz ve benzersiz olmalı (güncellemede misafirin kendisi hariç)
    private void ValidateIdentityNumber(Guest guest)
    {
        if (string.IsNullOrWhiteSpace(guest.IdentityNumber))
        {
            throw new BusinessRuleException("Kimlik numarası boş bırakılamaz.");
        }
        if (guest.IdentityNumber.Length != IdentityNumberLength || !TextRules.IsAllDigits(guest.IdentityNumber)
            || guest.IdentityNumber[0] == LeadingZero)
        {
            throw new BusinessRuleException($"Kimlik numarası {IdentityNumberLength} haneli olmalı, sadece rakam içermeli ve 0 ile başlamamalıdır.");
        }
        if (_guestRepository.IdentityNumberExists(guest.IdentityNumber, guest.Id))
        {
            throw new BusinessRuleException("Bu kimlik numarasıyla kayıtlı başka bir misafir var.");
        }
    }
}
