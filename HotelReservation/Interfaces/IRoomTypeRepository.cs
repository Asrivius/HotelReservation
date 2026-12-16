// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Models;

namespace HotelReservation.Interfaces;

// Oda tipi tablosuna özel sorgular; ortak CRUD IRepository<RoomType>'dan gelir (arayüz kalıtımı — 11_Interface)
public interface IRoomTypeRepository : IRepository<RoomType>
{
    // Oda tipleri grid'inin satırları, ada göre sıralı
    List<RoomTypeListItem> GetList();

    // Bu oda tipine bağlı oda var mı? (silme kuralı için)
    bool HasRooms(int roomTypeId);

    // Aynı adlı başka oda tipi var mı? (güncellemede tipin kendisi hariç tutulur)
    bool NameExists(string name, int excludeRoomTypeId);

    // Bu tipteki odaların aktif (Beklemede/Onaylandı/Konaklıyor) rezervasyonlarındaki en büyük kişi sayısı; yoksa 0
    int GetMaxActiveGuestCount(int roomTypeId);
}
