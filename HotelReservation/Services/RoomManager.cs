// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Interfaces;
using HotelReservation.Models;
using HotelReservation.Repositories;

namespace HotelReservation.Services;

// Oda ve oda tipi iş kuralları. DI container yok; bağımlılık constructor'dan verilir (11_Interface)
public class RoomManager
{
    public const int MinFloor = 1;     // public: formdaki NumericUpDown sınırları da buradan okunur
    public const int MaxFloor = 20;
    public const int MaxImageBytes = 2 * 1024 * 1024; // 2 MB — veritabanı şişmesin; form da dosyayı okumadan önce bununla karşılaştırır
    public const int RoomNumberMaxLength = 4;          // public: formdaki TextBox'ın MaxLength'i de buradan okunur
    private const char LeadingZero = '0';              // Oda numarası bununla başlayamaz
    private const string OccupiedManuallyMessage = "Dolu durumu rezervasyonla otomatik verilir; yeni oda Dolu olarak eklenemez.";

    private readonly IRoomRepository _roomRepository;
    private readonly IRoomTypeRepository _roomTypeRepository;
    private readonly IAmenityRepository _amenityRepository;

    // Formlar bunu kullanır: gerçek repository'lerle kurulur (constructor overloading — 3_OOP)
    public RoomManager() : this(new RoomRepository(), new RoomTypeRepository(), new AmenityRepository())
    {
    }

    // Bağımlılıklar dışarıdan interface olarak gelir (11_Interface — gevşek bağlılık)
    public RoomManager(IRoomRepository roomRepository, IRoomTypeRepository roomTypeRepository, IAmenityRepository amenityRepository)
    {
        _roomRepository = roomRepository;
        _roomTypeRepository = roomTypeRepository;
        _amenityRepository = amenityRepository;
    }

    // Odalar grid'i için ekran satırları; arama metni ve durum filtresi repository'de uygulanır
    public List<RoomListItem> GetRoomList(string searchText, RoomStatus status) => _roomRepository.Search(searchText.Trim(), status);

    // Oda tipleri grid'i için ekran satırları
    public List<RoomTypeListItem> GetRoomTypeList() => _roomTypeRepository.GetList();

    // Tek oda, tipi ve özellikleriyle (düzenleme formu için)
    public Room? GetRoom(int id) => _roomRepository.GetWithDetails(id);

    // Oda tipleri (ComboBox için)
    public List<RoomType> GetRoomTypes() => _roomTypeRepository.GetAll();

    // Tek oda tipi (düzenleme formu için)
    public RoomType? GetRoomType(int id) => _roomTypeRepository.GetById(id);

    // Tüm özellikler (CheckedListBox için)
    public List<Amenity> GetAmenities() => _amenityRepository.GetAll();

    // Kuralları kontrol eder, odayı seçili özellikleriyle ekler. Dolu durumu sadece rezervasyon girişiyle verilir
    public void AddRoom(Room room, List<int> amenityIds)
    {
        ValidateRoom(room);
        if (room.Status == RoomStatus.Occupied)
        {
            throw new BusinessRuleException(OccupiedManuallyMessage);
        }
        _roomRepository.AddWithAmenities(room, amenityIds);
    }

    // Kuralları kontrol eder, odayı ve özellik listesini günceller
    public void UpdateRoom(Room room, List<int> amenityIds)
    {
        ValidateRoom(room);
        var existing = GetRoomOrThrow(room.Id);
        EnsureStatusChangeAllowed(existing, room);
        if (existing.RoomTypeId != room.RoomTypeId)
        {
            EnsureNewTypeFitsReservations(room);
        }
        _roomRepository.UpdateWithAmenities(room, amenityIds);
    }

    // Rezervasyon geçmişi olan oda silinmez; geçmiş faturalar bozulmasın diye bakıma alınması önerilir
    public void DeleteRoom(int id)
    {
        if (_roomRepository.HasReservations(id))
        {
            throw new BusinessRuleException("Bu odanın rezervasyon geçmişi var. Silmek yerine durumunu 'Bakımda' yapabilirsiniz.");
        }
        _roomRepository.Delete(id);
    }

    // Kuralları kontrol eder, oda tipini ekler
    public void AddRoomType(RoomType roomType)
    {
        ValidateRoomType(roomType);
        _roomTypeRepository.Add(roomType);
    }

    // Kuralları kontrol eder, oda tipini günceller. Kapasite, bu tipteki aktif rezervasyonların kişi sayısının altına inemez
    public void UpdateRoomType(RoomType roomType)
    {
        ValidateRoomType(roomType);
        int maxActiveGuests = _roomTypeRepository.GetMaxActiveGuestCount(roomType.Id);
        if (roomType.MaxGuests < maxActiveGuests)
        {
            throw new BusinessRuleException($"Bu tipteki odalarda {maxActiveGuests} kişilik aktif rezervasyon var; kapasite {maxActiveGuests}'den az olamaz.");
        }
        _roomTypeRepository.Update(roomType);
    }

    // Bağlı odası olan tip silinmez; aksi halde odalar tipsiz kalırdı
    public void DeleteRoomType(int id)
    {
        if (_roomTypeRepository.HasRooms(id))
        {
            throw new BusinessRuleException("Bu oda tipine bağlı odalar var. Önce bu odaları başka bir tipe taşıyın veya silin.");
        }
        _roomTypeRepository.Delete(id);
    }

    // Bütün oda kuralları: numara, tip, durum, kat ve resim
    private void ValidateRoom(Room room)
    {
        ValidateRoomNumber(room);
        if (room.RoomTypeId <= 0)
        {
            throw new BusinessRuleException("Lütfen bir oda tipi seçin.");
        }
        if (room.Status == RoomStatus.None)
        {
            throw new BusinessRuleException("Lütfen oda durumunu seçin.");
        }
        ValidateFloorAndImage(room);
    }

    // Numara zorunlu, sadece rakam, 0 ile başlamaz, en fazla 4 hane ve benzersiz olmalı (güncellemede odanın kendisi hariç)
    private void ValidateRoomNumber(Room room)
    {
        if (string.IsNullOrWhiteSpace(room.RoomNumber))
        {
            throw new BusinessRuleException("Oda numarası boş bırakılamaz.");
        }
        room.RoomNumber = room.RoomNumber.Trim(); // " 101" ile "101" aynı oda sayılsın
        if (!TextRules.IsAllDigits(room.RoomNumber))
        {
            throw new BusinessRuleException("Oda numarası sadece rakam içermelidir.");
        }
        if (room.RoomNumber[0] == LeadingZero || room.RoomNumber.Length > RoomNumberMaxLength)
        {
            throw new BusinessRuleException($"Oda numarası 0 ile başlamamalı ve en fazla {RoomNumberMaxLength} haneli olmalıdır. Örnek: 101");
        }
        if (_roomRepository.RoomNumberExists(room.RoomNumber, room.Id))
        {
            throw new BusinessRuleException($"{room.RoomNumber} numaralı oda zaten var.");
        }
    }

    // Elle durum değişikliği kuralları: Dolu elle verilmez; konaklayan misafir varken durum rezervasyondan değişir.
    // Müsait ↔ Temizlikte ↔ Bakımda geçişleri serbesttir
    private void EnsureStatusChangeAllowed(Room existing, Room room)
    {
        if (existing.Status == room.Status)
        {
            return; // Durum değişmediyse kural yok
        }
        if (_roomRepository.HasCheckedInReservation(room.Id, 0)) // 0 = hiçbir rezervasyon hariç tutulmaz
        {
            throw new BusinessRuleException("Bu odada konaklayan misafir var; oda durumu rezervasyondan değişir.");
        }
        if (room.Status == RoomStatus.Occupied)
        {
            throw new BusinessRuleException(OccupiedManuallyMessage);
        }
    }

    // Oda başka tipe geçerken yeni tipin kapasitesi, odanın aktif rezervasyonlarındaki kişi sayısını karşılamalı
    private void EnsureNewTypeFitsReservations(Room room)
    {
        var newType = _roomTypeRepository.GetById(room.RoomTypeId);
        if (newType == null)
        {
            throw new BusinessRuleException("Oda tipi bulunamadı. Silinmiş olabilir; listeyi yenileyin.");
        }
        int maxActiveGuests = _roomRepository.GetMaxActiveGuestCount(room.Id);
        if (newType.MaxGuests < maxActiveGuests)
        {
            throw new BusinessRuleException($"Bu odada {maxActiveGuests} kişilik aktif rezervasyon var; daha küçük kapasiteli bir tipe geçirilemez.");
        }
    }

    // Odanın veritabanındaki hali; bu arada silinmişse kullanıcıya anlaşılır hata verir
    private Room GetRoomOrThrow(int roomId)
    {
        var room = _roomRepository.GetById(roomId);
        if (room == null)
        {
            throw new BusinessRuleException("Oda bulunamadı. Silinmiş olabilir; listeyi yenileyin.");
        }
        return room;
    }

    // Kat aralığı ve resim boyutu kontrolü
    private static void ValidateFloorAndImage(Room room)
    {
        if (room.Floor < MinFloor || room.Floor > MaxFloor)
        {
            throw new BusinessRuleException($"Kat {MinFloor} ile {MaxFloor} arasında olmalıdır.");
        }
        if (room.Image != null && room.Image.Length > MaxImageBytes)
        {
            throw new BusinessRuleException("Resim en fazla 2 MB olabilir. Lütfen daha küçük bir resim seçin.");
        }
    }

    // Oda tipi kontrolleri; kapasiteyi MaxGuests setter'ı zaten denetliyor
    private void ValidateRoomType(RoomType roomType)
    {
        ValidateRoomTypeName(roomType);
        if (roomType.Category == RoomCategory.None)
        {
            throw new BusinessRuleException("Lütfen bir kategori seçin.");
        }
        if (roomType.BasePrice <= 0m)
        {
            throw new BusinessRuleException("Gecelik fiyat sıfırdan büyük olmalıdır.");
        }
    }

    // Ad zorunlu, en az 2 karakter, en az bir harf ve benzersiz olmalı (güncellemede tipin kendisi hariç)
    private void ValidateRoomTypeName(RoomType roomType)
    {
        if (string.IsNullOrWhiteSpace(roomType.Name))
        {
            throw new BusinessRuleException("Oda tipi adı boş bırakılamaz.");
        }
        roomType.Name = roomType.Name.Trim(); // " Suit" ile "Suit" aynı tip sayılsın
        if (!TextRules.IsMeaningfulName(roomType.Name))
        {
            throw new BusinessRuleException(TextRules.MeaningfulNameMessage);
        }
        if (_roomTypeRepository.NameExists(roomType.Name, roomType.Id))
        {
            throw new BusinessRuleException($"'{roomType.Name}' adlı oda tipi zaten var.");
        }
    }
}
