// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Models;

namespace HotelReservation.Interfaces;

// Rapor sorgularının sözleşmesi. Raporlar tek bir tabloya ait olmadığı için IRepository<T>'den türemez.
// Metotlar Task döndürür: sonuç hemen değil, sorgu bitince gelir; çağıran taraf await ile bekler (14 Aralık dersi)
public interface IReportRepository
{
    // Oda başına gelir (LEFT JOIN); roomTypeId 0 ise tüm oda tipleri
    Task<List<RoomRevenueReportItem>> GetRoomRevenueAsync(DateTime start, DateTime end, int roomTypeId);

    // Misafir başına harcama (INNER JOIN)
    Task<List<GuestSpendingReportItem>> GetGuestSpendingAsync(DateTime start, DateTime end);

    // Hizmet başına satış (LEFT JOIN); category None ise tüm kategoriler
    Task<List<ServiceSalesReportItem>> GetServiceSalesAsync(DateTime start, DateTime end, ServiceCategory category);

    // Faturalar (INNER JOIN, 4 tablo); isPaid null ise ödeme durumuna bakılmaz
    Task<List<InvoiceListItem>> GetInvoicesAsync(DateTime start, DateTime end, bool? isPaid);

    // Gün gün doluluk (CROSS JOIN)
    Task<List<OccupancyReportItem>> GetOccupancyAsync(DateTime start, int dayCount);
}
