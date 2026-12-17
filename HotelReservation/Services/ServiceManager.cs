// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Interfaces;
using HotelReservation.Models;
using HotelReservation.Repositories;

namespace HotelReservation.Services;

// Ek hizmet ve rezervasyona hizmet ekleme kuralları.
// DI container yok; bağımlılık constructor'dan verilir (11_Interface)
public class ServiceManager
{
    public const string CancelledReservationMessage = "İptal edilen rezervasyona hizmet eklenemez."; // public: form kilit etiketinde de gösterir
    public const int MaxQuantity = 99; // Bir rezervasyonda bir hizmetin en fazla adedi; public: formdaki NumericUpDown sınırı da buradan okunur

    private readonly IServiceRepository _serviceRepository;
    private readonly IReservationRepository _reservationRepository;

    // Formlar bunu kullanır: gerçek repository'lerle kurulur (constructor overloading — 3_OOP)
    public ServiceManager() : this(new ServiceRepository(), new ReservationRepository())
    {
    }

    // Bağımlılıklar dışarıdan interface olarak gelir (11_Interface — gevşek bağlılık)
    public ServiceManager(IServiceRepository serviceRepository, IReservationRepository reservationRepository)
    {
        _serviceRepository = serviceRepository;
        _reservationRepository = reservationRepository;
    }

    // Hizmetler grid'i için ekran satırları (pasifler dahil; ada göre sıralama repository'de)
    public List<ServiceListItem> GetServiceList() => _serviceRepository.GetList();

    // Sadece aktif hizmetler (rezervasyona eklenebilenler)
    public List<Service> GetActiveServices() => _serviceRepository.GetActive();

    // Tek hizmet (düzenleme formu için)
    public Service? GetService(int id) => _serviceRepository.GetById(id);

    // Kuralları kontrol eder, hizmeti ekler
    public void AddService(Service service)
    {
        ValidateService(service);
        _serviceRepository.Add(service);
    }

    // Kuralları kontrol eder, hizmeti günceller
    public void UpdateService(Service service)
    {
        ValidateService(service);
        _serviceRepository.Update(service);
    }

    // Satılmış hizmet silinmez, pasife alınır (eski faturalar bozulmasın) ve false döner; satılmamışsa silinir, true döner
    public bool DeleteService(int id)
    {
        if (!_serviceRepository.IsSold(id))
        {
            _serviceRepository.Delete(id);
            return true;
        }
        var service = GetServiceOrThrow(id);
        service.IsActive = false;
        _serviceRepository.Update(service);
        return false;
    }

    // Ek Hizmetler grid'i için ekran satırları
    public List<ServiceLineListItem> GetServiceLineList(int reservationId) => _reservationRepository.GetServiceLineList(reservationId);

    // Rezervasyonun hizmet toplamı: satır tutarlarının toplamı
    public decimal GetServiceTotal(int reservationId) => GetServiceLineList(reservationId).Sum(line => line.LineTotal);

    // Aktif hizmeti, faturası kesilmemiş ve iptal edilmemiş rezervasyona ekler.
    // Birleşik anahtar (ReservationId + ServiceId) aynı satıra iki kayıt izin vermez; hizmet zaten varsa adet artırılır
    public void AddServiceToReservation(int reservationId, int serviceId, int quantity)
    {
        if (quantity < 1)
        {
            throw new BusinessRuleException("Adet en az 1 olmalıdır.");
        }
        var service = GetServiceOrThrow(serviceId);
        if (!service.IsActive)
        {
            throw new BusinessRuleException($"'{service.Name}' hizmeti pasif; rezervasyona eklenemez.");
        }
        var reservation = GetReservationOrThrow(reservationId); // Bir kez okunur, iki kural da bu nesneden kontrol edilir
        EnsureNotInvoiced(reservation);
        EnsureNotCancelled(reservation);
        AddOrIncreaseLine(reservationId, service, quantity);
    }

    // Faturası kesilmemiş rezervasyondan hizmet satırını çıkarır.
    // İptal edilen rezervasyonda da serbesttir: iptalden önce eklenen satırlar temizlenebilsin
    public void RemoveServiceFromReservation(int reservationId, int serviceId)
    {
        EnsureNotInvoiced(GetReservationOrThrow(reservationId));
        _reservationRepository.RemoveServiceLine(reservationId, serviceId);
    }

    // Ad, kategori ve fiyat kontrolü
    private void ValidateService(Service service)
    {
        ValidateServiceName(service);
        if (service.Category == ServiceCategory.None)
        {
            throw new BusinessRuleException("Lütfen bir hizmet kategorisi seçin.");
        }
        if (service.UnitPrice <= 0m)
        {
            throw new BusinessRuleException("Birim fiyat sıfırdan büyük olmalıdır.");
        }
    }

    // Ad zorunlu, en az 2 karakter, en az bir harf ve benzersiz olmalı (güncellemede hizmetin kendisi hariç)
    private void ValidateServiceName(Service service)
    {
        if (string.IsNullOrWhiteSpace(service.Name))
        {
            throw new BusinessRuleException("Hizmet adı boş bırakılamaz.");
        }
        service.Name = service.Name.Trim(); // " Spa" ile "Spa" aynı hizmet sayılsın
        if (!TextRules.IsMeaningfulName(service.Name))
        {
            throw new BusinessRuleException(TextRules.MeaningfulNameMessage);
        }
        if (_serviceRepository.NameExists(service.Name, service.Id))
        {
            throw new BusinessRuleException($"'{service.Name}' adlı hizmet zaten var.");
        }
    }

    // Hizmet satırda varsa adedini artırır, yoksa satış anındaki fiyatla yeni satır açar.
    // Toplam adet (mevcut + yeni) MaxQuantity'yi geçemez.
    // Hizmetin fiyatı arada değişse de satırın fiyatı değişmez: aynı konaklamada ilk satış fiyatı geçerlidir
    private void AddOrIncreaseLine(int reservationId, Service service, int quantity)
    {
        var existingLine = _reservationRepository.GetServiceLine(reservationId, service.Id);
        int currentQuantity = existingLine == null ? 0 : existingLine.Quantity;
        if (currentQuantity + quantity > MaxQuantity)
        {
            throw new BusinessRuleException($"Bir hizmetten en fazla {MaxQuantity} adet eklenebilir. Bu rezervasyonda şu an {currentQuantity} adet var.");
        }
        if (existingLine != null)
        {
            existingLine.Quantity += quantity;
            _reservationRepository.UpdateServiceLine(existingLine);
            return;
        }
        _reservationRepository.AddServiceLine(new ReservationService
        {
            ReservationId = reservationId,
            ServiceId = service.Id,
            Quantity = quantity,
            UnitPrice = service.UnitPrice, // Satış anındaki fiyat saklanır; hizmet fiyatı sonra değişse de satır bozulmaz
            ServiceDate = DateTime.Today
        });
    }

    // Faturası kesilmiş rezervasyonun hizmetleri değişirse fatura tutarı yanlış kalırdı
    private static void EnsureNotInvoiced(Reservation reservation)
    {
        if (reservation.Invoice != null)
        {
            throw new BusinessRuleException("Bu rezervasyonun faturası kesilmiş; hizmet eklenemez veya çıkarılamaz.");
        }
    }

    // İptal edilen rezervasyona yeni hizmet satılamaz
    private static void EnsureNotCancelled(Reservation reservation)
    {
        if (reservation.Status == ReservationStatus.Cancelled)
        {
            throw new BusinessRuleException(CancelledReservationMessage);
        }
    }

    // Rezervasyonu faturasıyla getirir; yoksa kullanıcıya anlaşılır hata verir
    private Reservation GetReservationOrThrow(int reservationId)
    {
        var reservation = _reservationRepository.GetWithDetails(reservationId);
        if (reservation == null)
        {
            throw new BusinessRuleException(ReservationManager.NotFoundMessage);
        }
        return reservation;
    }

    // Hizmeti getirir; yoksa kullanıcıya anlaşılır hata verir
    private Service GetServiceOrThrow(int serviceId)
    {
        var service = _serviceRepository.GetById(serviceId);
        if (service == null)
        {
            throw new BusinessRuleException("Hizmet bulunamadı.");
        }
        return service;
    }
}
