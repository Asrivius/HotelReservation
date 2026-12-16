// Mümin Yılmazer — Rezervasyon Modülü

using HotelReservation.Models;

namespace HotelReservation.Interfaces;

// Rezervasyon tablosuna özel sorgular ve hizmet satırı işlemleri (arayüz kalıtımı — 11_Interface)
// ReservationService BaseEntity olmadığı için IRepository<T>'ye giremez; satırları rezervasyon üzerinden yönetilir
public interface IReservationRepository : IRepository<Reservation>
{
    // Grid satırları: misafir adı veya oda numarasında metin geçen, verilen durumdaki rezervasyonlar (boş metin / None = filtre yok)
    List<ReservationListItem> Search(string text, ReservationStatus status);

    // Rezervasyonu misafir, oda tipi, hizmet satırları ve faturasıyla getirir; bulamazsa null
    Reservation? GetWithDetails(int id);

    // Odayı tutan (iptal edilmemiş ve çıkışı yapılmamış) diğer rezervasyonlar (çakışma kontrolü için)
    List<Reservation> GetActiveByRoom(int roomId, int excludeReservationId);

    // Ek Hizmetler grid'inin satırları (hizmet adı ve satır tutarıyla)
    List<ServiceLineListItem> GetServiceLineList(int reservationId);

    // Birleşik anahtarla tek hizmet satırı; yoksa null
    ReservationService? GetServiceLine(int reservationId, int serviceId);

    // Yeni hizmet satırı ekler
    void AddServiceLine(ReservationService line);

    // Hizmet satırını günceller (adet değişimi)
    void UpdateServiceLine(ReservationService line);

    // Hizmet satırını siler
    void RemoveServiceLine(int reservationId, int serviceId);
}
