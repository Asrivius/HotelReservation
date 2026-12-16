// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Models;

namespace HotelReservation.Interfaces;

// Oda tablosuna özel sorgular; ortak CRUD IRepository<Room>'dan gelir (arayüz kalıtımı — 11_Interface)
public interface IRoomRepository : IRepository<Room>
{
    // Odayı tipi ve özellikleriyle birlikte getirir; bulamazsa null
    Room? GetWithDetails(int id);

    // Grid satırları: oda numarası veya tip adında text geçen, istenen durumdaki odalar (boş text / None = filtre yok)
    List<RoomListItem> Search(string text, RoomStatus status);

    // Aynı numaralı başka oda var mı? (güncellemede odanın kendisi hariç tutulur)
    bool RoomNumberExists(string roomNumber, int excludeRoomId);

    // Odanın herhangi bir rezervasyonu var mı? (silme kuralı için)
    bool HasReservations(int roomId);

    // Odada şu an konaklayan (durumu Konaklıyor olan) başka rezervasyon var mı? (giriş ve oda durumu kuralları için; 0 = hiçbiri hariç tutulmaz)
    bool HasCheckedInReservation(int roomId, int excludeReservationId);

    // Odanın aktif (Beklemede/Onaylandı/Konaklıyor) rezervasyonlarındaki en büyük kişi sayısı; yoksa 0
    int GetMaxActiveGuestCount(int roomId);

    // Odayı seçilen özellikleriyle birlikte ekler (N:M)
    void AddWithAmenities(Room room, List<int> amenityIds);

    // Odayı ve özellik listesini günceller (N:M)
    void UpdateWithAmenities(Room room, List<int> amenityIds);

    // Odanın sadece durumunu değiştirir (giriş/çıkış işlemlerinde)
    void UpdateStatus(int roomId, RoomStatus status);
}
