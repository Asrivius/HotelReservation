// Mümin Yılmazer — Rezervasyon Modülü

using HotelReservation.Helpers;
using HotelReservation.Interfaces;
using HotelReservation.Models;
using HotelReservation.Repositories;

namespace HotelReservation.Services;

// Rezervasyon iş kuralları: durum geçişleri, kapasite, tarih çakışması, geçmiş tarih, fatura sonrası kilit, oda durumu.
// DI container yok; bağımlılık constructor'dan verilir (11_Interface)
public class ReservationManager
{
    public const string NotFoundMessage = "Rezervasyon bulunamadı."; // public: InvoiceManager ve ServiceManager da aynı metni kullanır
    public const int MaxNights = 30;      // Bir rezervasyonun en fazla gece sayısı
    public const int MaxDaysAhead = 365;  // public: form giriş tarihinin üst sınırını da buradan okur

    private readonly IReservationRepository _reservationRepository;
    private readonly IRoomRepository _roomRepository;

    // Formlar bunu kullanır: gerçek repository'lerle kurulur (constructor overloading — 3_OOP)
    public ReservationManager() : this(new ReservationRepository(), new RoomRepository())
    {
    }

    // Bağımlılıklar dışarıdan interface olarak gelir (11_Interface — gevşek bağlılık)
    public ReservationManager(IReservationRepository reservationRepository, IRoomRepository roomRepository)
    {
        _reservationRepository = reservationRepository;
        _roomRepository = roomRepository;
    }

    // Rezervasyonlar grid'i için ekran satırları; arama metni ve durum filtresi repository'de uygulanır
    public List<ReservationListItem> GetReservationList(string searchText, ReservationStatus status)
        => _reservationRepository.Search(searchText.Trim(), status);

    // Tek rezervasyon, tüm ayrıntılarıyla
    public Reservation? GetReservation(int id) => _reservationRepository.GetWithDetails(id);

    // Şu anki durumdan seçilebilecek durumlar (kendisi dahil); None = yeni kayıt.
    // Kuralın tek kaynağıdır: hem aşağıdaki kontrol hem formdaki durum listesi buradan okur
    public static ReservationStatus[] GetAllowedStatuses(ReservationStatus current) => current switch
    {
        ReservationStatus.None => new[] { ReservationStatus.Pending, ReservationStatus.Confirmed, ReservationStatus.CheckedIn },
        ReservationStatus.Pending => new[] { ReservationStatus.Pending, ReservationStatus.Confirmed, ReservationStatus.CheckedIn, ReservationStatus.Cancelled },
        ReservationStatus.Confirmed => new[] { ReservationStatus.Pending, ReservationStatus.Confirmed, ReservationStatus.CheckedIn, ReservationStatus.Cancelled },
        ReservationStatus.CheckedIn => new[] { ReservationStatus.Confirmed, ReservationStatus.CheckedIn, ReservationStatus.CheckedOut }, // Onaylandı: giriş yanlışlıkla yapıldıysa
        ReservationStatus.CheckedOut => new[] { ReservationStatus.CheckedIn, ReservationStatus.CheckedOut }, // Konaklıyor: çıkış yanlışlıkla yapıldıysa
        ReservationStatus.Cancelled => new[] { ReservationStatus.Pending, ReservationStatus.Confirmed, ReservationStatus.Cancelled },
        _ => new[] { current } // Tanımsız değer: durum değiştirilemez
    };

    // Kuralları kontrol eder, rezervasyonu ekler; misafir hemen giriş yaptıysa odayı Dolu yapar
    public void AddReservation(Reservation reservation)
    {
        ValidateReservation(reservation);
        EnsureStatusChangeAllowed(ReservationStatus.None, reservation.Status);
        EnsureCheckInInRange(reservation);
        EnsureStatusMatchesDates(reservation);
        EnsureCapacity(reservation);
        EnsureRoomIsFree(reservation);
        EnsureRoomReadyForCheckIn(reservation, false); // Yeni kayıtta geri alınacak bir çıkış yok
        _reservationRepository.Add(reservation);
        if (reservation.Status == ReservationStatus.CheckedIn)
        {
            _roomRepository.UpdateStatus(reservation.RoomId, RoomStatus.Occupied);
        }
    }

    // Kuralları kontrol eder, rezervasyonu ve gerekiyorsa odanın durumunu günceller.
    // Eski kayıt bir kez okunur: fatura kilidi, eski durum ve eski oda aynı nesneden kontrol edilir
    public void UpdateReservation(Reservation reservation)
    {
        ValidateReservation(reservation);
        var existing = GetReservationOrThrow(reservation.Id);
        EnsureInvoicedReservationUnchanged(existing, reservation);
        EnsureStatusChangeAllowed(existing.Status, reservation.Status);
        EnsureStatusMatchesDates(reservation);
        EnsureChangesAllowed(existing, reservation);
        EnsureRoomAvailableForChanges(existing, reservation);
        _reservationRepository.Update(reservation);
        UpdateRoomStatus(existing, reservation); // İki ayrı SaveChanges; transaction ders dışı olduğu için kullanılmadı
    }

    // Faturası olan (ödenmiş ya da ödenmemiş) rezervasyon silinmez: fatura silinirse sıra numarası tekrar kullanılabilir
    // hale gelirdi; fatura silme/iptal kapsam dışı. İptal edilemeyen konaklama silinerek de yok edilemez.
    // Diğerleri hizmet satırlarıyla (cascade) silinir
    public void DeleteReservation(int id)
    {
        var reservation = GetReservationOrThrow(id);
        if (reservation.Invoice != null)
        {
            throw new BusinessRuleException("Bu rezervasyonun faturası var, silinemez.");
        }
        if (reservation.Status == ReservationStatus.CheckedIn || reservation.Status == ReservationStatus.CheckedOut)
        {
            throw new BusinessRuleException("Konaklaması başlamış rezervasyon silinemez. Giriş yanlışlıkla yapıldıysa önce durumu 'Onaylandı' yapın.");
        }
        _reservationRepository.Delete(id);
    }

    // Form önizlemesi: odanın tipine göre hesaplayıcı seçilir, DateTimePicker değerleriyle overload çağrılır
    public decimal CalculateRoomTotal(int roomId, DateTime checkIn, DateTime checkOut, int guestCount)
    {
        var roomType = GetRoomOrThrow(roomId).RoomType;
        var calculator = RoomPriceCalculator.Create(roomType.Category, roomType.BasePrice);
        return calculator.CalculateTotal(checkIn, checkOut, guestCount); // Overload: (DateTime, DateTime, int)
    }

    // Özet ekranındaki konaklama tutarı: fatura kesildiyse faturadaki tutar (fiyat sonra değişse de fatura esas), yoksa güncel hesap
    public decimal GetStayTotal(Reservation reservation)
    {
        if (reservation.Invoice != null)
        {
            return reservation.Invoice.RoomTotal;
        }
        return CalculateRoomTotal(reservation.RoomId, reservation.CheckInDate, reservation.CheckOutDate, reservation.GuestCount);
    }

    // Çıkış yapan misafir planlanandan erken mi ayrıldı? Tek gecelik kayıt daha kısaltılamaz, o yüzden erken sayılmaz.
    // Fatura planlanan gecelerin tamamını kapsar; fatura ekranı kesmeden önce bunu sorar
    public static bool IsEarlyCheckOut(Reservation reservation)
        => reservation.Stay.Nights > 1 && reservation.CheckOutDate.Date > DateTime.Today;

    // Seçim alanları, tarih aralığı ve gece sınırı kontrolü
    private static void ValidateReservation(Reservation reservation)
    {
        if (reservation.GuestId <= 0)
        {
            throw new BusinessRuleException("Lütfen bir misafir seçin.");
        }
        if (reservation.RoomId <= 0)
        {
            throw new BusinessRuleException("Lütfen bir oda seçin.");
        }
        if (reservation.Status == ReservationStatus.None)
        {
            throw new BusinessRuleException("Lütfen rezervasyon durumunu seçin.");
        }
        if (!reservation.Stay.IsValid)
        {
            throw new BusinessRuleException("Çıkış tarihi giriş tarihinden sonra olmalıdır.");
        }
        if (reservation.Stay.Nights > MaxNights)
        {
            throw new BusinessRuleException($"Bir rezervasyon en fazla {MaxNights} gece olabilir.");
        }
    }

    // Durum sadece GetAllowedStatuses tablosundaki geçişlerle değişir: çıkış yapmadan fatura kesilemesin,
    // konaklamış misafirin kaydı iptal edilemesin. Yeni kayıtta oldStatus = None
    private static void EnsureStatusChangeAllowed(ReservationStatus oldStatus, ReservationStatus newStatus)
    {
        if (GetAllowedStatuses(oldStatus).Contains(newStatus))
        {
            return;
        }
        if (oldStatus == ReservationStatus.None)
        {
            throw new BusinessRuleException($"Yeni rezervasyon '{newStatus.ToDisplayText()}' durumuyla açılamaz.");
        }
        throw new BusinessRuleException($"'{oldStatus.ToDisplayText()}' durumundaki rezervasyon '{newStatus.ToDisplayText()}' yapılamaz.");
    }

    // Güncellemede sadece DEĞİŞEN bilginin kuralı çalışır; böylece geçmiş veya oda kapasitesi sonradan düşürülmüş
    // bir kaydın notu her zaman düzeltilebilir. Kayıt yeniden aktif oluyorsa (iptali açma, çıkışı geri alma)
    // kişi sayısı değişmese de kapasite kontrol edilir: kayıt kapalıyken oda tipinin kapasitesi düşürülmüş olabilir
    private void EnsureChangesAllowed(Reservation existing, Reservation reservation)
    {
        bool statusChanged = existing.Status != reservation.Status;
        bool isCancelUndone = statusChanged && existing.Status == ReservationStatus.Cancelled;
        bool isCheckOutUndone = statusChanged && existing.Status == ReservationStatus.CheckedOut;
        if (existing.CheckInDate.Date != reservation.CheckInDate.Date || isCancelUndone) // Yeniden açılan iptalin tarihi hâlâ geçerli olmalı
        {
            EnsureCheckInInRange(reservation);
        }
        if (existing.RoomId != reservation.RoomId || existing.GuestCount != reservation.GuestCount || isCancelUndone || isCheckOutUndone)
        {
            EnsureCapacity(reservation);
        }
    }

    // Oda, tarih veya durum değiştiyse odanın uygunluğunu kontrol eder. Sadece not değiştiyse çalışmaz:
    // erken çıkılan oda yeniden satılınca eski kaydın notu "oda dolu" hatasına takılırdı
    private void EnsureRoomAvailableForChanges(Reservation existing, Reservation reservation)
    {
        bool roomChanged = existing.RoomId != reservation.RoomId;
        if (roomChanged && reservation.Status == ReservationStatus.CheckedOut) // Hiç kalınmayan oda Temizlikte olur, kalınan oda atlanırdı
        {
            throw new BusinessRuleException("Çıkış yapan misafirin odası değiştirilemez. Önce durum 'Konaklıyor' iken odayı değiştirip kaydedin.");
        }
        bool statusChanged = existing.Status != reservation.Status;
        bool datesChanged = existing.CheckInDate.Date != reservation.CheckInDate.Date
            || existing.CheckOutDate.Date != reservation.CheckOutDate.Date;
        if (roomChanged || statusChanged || datesChanged)
        {
            EnsureRoomIsFree(reservation);
        }
        if (roomChanged || statusChanged) // Durum ve oda aynıysa yeni bir giriş yok
        {
            EnsureRoomReadyForCheckIn(reservation, !roomChanged && existing.Status == ReservationStatus.CheckedOut);
        }
    }

    // Giriş tarihi bugün ile 1 yıl sonrası arasında olmalı. Eklemede her zaman, güncellemede tarih değiştiyse
    // veya iptal kaydı yeniden açılıyorsa çağrılır; yoksa geçmiş rezervasyonların notu ve durumu değiştirilemezdi
    private static void EnsureCheckInInRange(Reservation reservation)
    {
        if (reservation.CheckInDate.Date < DateTime.Today)
        {
            throw new BusinessRuleException("Giriş tarihi bugünden önce olamaz.");
        }
        if (reservation.CheckInDate.Date > DateTime.Today.AddDays(MaxDaysAhead))
        {
            throw new BusinessRuleException("Rezervasyon en fazla 1 yıl sonrası için açılabilir.");
        }
    }

    // Giriş tarihi gelmemiş misafir konaklıyor ya da çıkış yapmış olamaz (oda durumu da yanlış değişirdi)
    private static void EnsureStatusMatchesDates(Reservation reservation)
    {
        bool hasArrived = reservation.Status == ReservationStatus.CheckedIn || reservation.Status == ReservationStatus.CheckedOut;
        if (hasArrived && reservation.CheckInDate.Date > DateTime.Today)
        {
            throw new BusinessRuleException("Giriş tarihi gelmemiş bir rezervasyon 'Konaklıyor' veya 'Çıkış Yaptı' olamaz.");
        }
    }

    // Giriş yapılacak oda boş ve hazır olmalı: içeride çıkışı yapılmamış misafir yok, oda bakımda veya temizlikte değil.
    // isCheckOutUndone: aynı odada çıkış geri alınıyorsa Temizlikte engel değildir, odayı o çıkış Temizlikte yapmıştır
    private void EnsureRoomReadyForCheckIn(Reservation reservation, bool isCheckOutUndone)
    {
        if (reservation.Status != ReservationStatus.CheckedIn)
        {
            return;
        }
        if (_roomRepository.HasCheckedInReservation(reservation.RoomId, reservation.Id))
        {
            throw new BusinessRuleException("Bu odada konaklayan başka bir misafir var. Önce onun çıkışını yapın.");
        }
        var roomStatus = GetRoomOrThrow(reservation.RoomId).Status;
        if (roomStatus == RoomStatus.Maintenance)
        {
            throw new BusinessRuleException("Bu oda bakımda olduğu için giriş yapılamaz.");
        }
        if (roomStatus == RoomStatus.Cleaning && !isCheckOutUndone)
        {
            throw new BusinessRuleException("Bu oda temizlikte. Önce oda durumunu 'Müsait' yapın.");
        }
    }

    // Rezervasyon durumunun odaya yansıması: Konaklıyor → Dolu, Çıkış Yaptı → Temizlikte, diğerleri null (oda değişmez)
    private static RoomStatus? GetRoomStatusFor(ReservationStatus status) => status switch
    {
        ReservationStatus.CheckedIn => RoomStatus.Occupied,
        ReservationStatus.CheckedOut => RoomStatus.Cleaning,
        _ => null
    };

    // Güncellemeden sonra oda durumunu ayarlar. Durum ve oda değişmediyse hiçbir şey yapmaz:
    // temizlenip Müsait yapılmış oda, sadece not düzeltildi diye yeniden Temizlikte olmasın
    private void UpdateRoomStatus(Reservation existing, Reservation reservation)
    {
        bool statusChanged = existing.Status != reservation.Status;
        bool roomChanged = existing.RoomId != reservation.RoomId;
        bool wasStaying = existing.Status == ReservationStatus.CheckedIn;
        var newRoomStatus = GetRoomStatusFor(reservation.Status);

        // Giriş geri alındı → oda hiç kullanılmadı, Müsait. Misafir başka odaya taşındı → kalınan oda Temizlikte
        if (wasStaying && (roomChanged || newRoomStatus == null))
        {
            ReleaseRoomIfOccupied(existing.RoomId, newRoomStatus == null ? RoomStatus.Available : RoomStatus.Cleaning);
        }
        // Yeni giriş, çıkış veya konaklarken oda değişimi → güncel oda yeni durumunu alır
        if (newRoomStatus.HasValue && (statusChanged || (wasStaying && roomChanged)))
        {
            _roomRepository.UpdateStatus(reservation.RoomId, newRoomStatus.Value);
        }
    }

    // Boşalan odaya yeni durumunu verir, ama sadece oda hâlâ Dolu ise.
    // Oda elle Bakımda/Temizlikte yapıldıysa o karar korunur
    private void ReleaseRoomIfOccupied(int roomId, RoomStatus newStatus)
    {
        if (GetRoomOrThrow(roomId).Status == RoomStatus.Occupied)
        {
            _roomRepository.UpdateStatus(roomId, newStatus);
        }
    }

    // Kişi sayısı 1 ile odanın tipinin kapasitesi arasında olmalı
    private void EnsureCapacity(Reservation reservation)
    {
        if (reservation.GuestCount < 1)
        {
            throw new BusinessRuleException("Kişi sayısı en az 1 olmalıdır.");
        }
        int maxGuests = GetRoomOrThrow(reservation.RoomId).RoomType.MaxGuests;
        if (reservation.GuestCount > maxGuests)
        {
            throw new BusinessRuleException($"Bu odanın kapasitesi en fazla {maxGuests} kişidir.");
        }
    }

    // Çakışma kontrolü — DateRange struct'ının asıl kullanıldığı yer.
    // İptal edilen rezervasyon odayı tutmaz; bu yüzden onun için kontrol yapılmaz
    private void EnsureRoomIsFree(Reservation reservation)
    {
        if (reservation.Status == ReservationStatus.Cancelled)
        {
            return;
        }
        foreach (var other in _reservationRepository.GetActiveByRoom(reservation.RoomId, reservation.Id))
        {
            if (IsOverdue(other) && reservation.Stay.Overlaps(new DateRange(DateTime.Today, DateTime.Today.AddDays(1))))
            {
                throw new BusinessRuleException("Bu odada çıkış tarihi geçmiş ama çıkışı yapılmamış bir misafir var. Önce onun çıkışını yapın.");
            }
            if (reservation.Stay.Overlaps(other.Stay))
            {
                throw new BusinessRuleException($"Bu oda {other.Stay} tarihlerinde dolu.");
            }
        }
    }

    // Çıkış tarihi geçtiği hâlde misafir hâlâ içeride mi? Öyleyse oda kâğıt üzerinde boş görünse de bugün doludur
    private static bool IsOverdue(Reservation reservation)
        => reservation.Status == ReservationStatus.CheckedIn && reservation.CheckOutDate.Date < DateTime.Today;

    // Faturası kesilmiş rezervasyonda sadece not değişebilir: misafir, oda, tarih, kişi sayısı veya durum değişirse
    // fatura gerçeği yansıtmazdı
    private static void EnsureInvoicedReservationUnchanged(Reservation existing, Reservation reservation)
    {
        bool changed = existing.GuestId != reservation.GuestId
            || existing.RoomId != reservation.RoomId
            || existing.CheckInDate.Date != reservation.CheckInDate.Date
            || existing.CheckOutDate.Date != reservation.CheckOutDate.Date
            || existing.GuestCount != reservation.GuestCount
            || existing.Status != reservation.Status;
        if (existing.Invoice != null && changed)
        {
            throw new BusinessRuleException("Faturası kesilmiş rezervasyonda sadece not değiştirilebilir.");
        }
    }

    // Rezervasyonu ayrıntılarıyla getirir; yoksa kullanıcıya anlaşılır hata verir
    private Reservation GetReservationOrThrow(int id)
    {
        var reservation = _reservationRepository.GetWithDetails(id);
        if (reservation == null)
        {
            throw new BusinessRuleException(NotFoundMessage);
        }
        return reservation;
    }

    // Odayı tipiyle getirir; yoksa kullanıcıya anlaşılır hata verir
    private Room GetRoomOrThrow(int roomId)
    {
        var room = _roomRepository.GetWithDetails(roomId);
        if (room == null)
        {
            throw new BusinessRuleException("Seçilen oda bulunamadı.");
        }
        return room;
    }
}
