// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Interfaces;
using HotelReservation.Models;
using HotelReservation.Repositories;

namespace HotelReservation.Services;

// Raporların kuralları ve toplamları. DI container yok; bağımlılık constructor'dan verilir (11_Interface).
// Veritabanına giden beş metot async: formu bekletmeden sonucu await ile iletir. Toplam metotları bellekteki listeyle çalıştığı için senkron
public class ReportManager
{
    public const int MaxOccupancyDays = 31; // public: formdaki NumericUpDown sınırı da buradan okunur

    private readonly IReportRepository _reportRepository;

    // Formlar bunu kullanır: gerçek repository ile kurulur (constructor overloading — 3_OOP)
    public ReportManager() : this(new ReportRepository())
    {
    }

    // Bağımlılık dışarıdan interface olarak gelir (11_Interface — gevşek bağlılık)
    public ReportManager(IReportRepository reportRepository)
    {
        _reportRepository = reportRepository;
    }

    // Oda bazlı gelir; roomTypeId 0 ise tüm oda tipleri
    public async Task<List<RoomRevenueReportItem>> GetRoomRevenueAsync(DateTime start, DateTime end, int roomTypeId)
    {
        ValidatePeriod(start, end);
        return await _reportRepository.GetRoomRevenueAsync(start, end, roomTypeId);
    }

    // Misafir harcamaları; faturası olmayan misafir listede yer almaz
    public async Task<List<GuestSpendingReportItem>> GetGuestSpendingAsync(DateTime start, DateTime end)
    {
        ValidatePeriod(start, end);
        return await _reportRepository.GetGuestSpendingAsync(start, end);
    }

    // Hizmet satışları; category None ise tüm kategoriler
    public async Task<List<ServiceSalesReportItem>> GetServiceSalesAsync(DateTime start, DateTime end, ServiceCategory category)
    {
        ValidatePeriod(start, end);
        return await _reportRepository.GetServiceSalesAsync(start, end, category);
    }

    // Faturalar; isPaid null ise ödeme durumuna bakılmaz
    public async Task<List<InvoiceListItem>> GetInvoicesAsync(DateTime start, DateTime end, bool? isPaid)
    {
        ValidatePeriod(start, end);
        return await _reportRepository.GetInvoicesAsync(start, end, isPaid);
    }

    // Gün gün doluluk; gün sayısı sınırlıdır (rapor okunabilir kalsın)
    public async Task<List<OccupancyReportItem>> GetOccupancyAsync(DateTime start, int dayCount)
    {
        if (dayCount < 1 || dayCount > MaxOccupancyDays)
        {
            throw new BusinessRuleException($"Gün sayısı 1 ile {MaxOccupancyDays} arasında olmalıdır.");
        }
        return await _reportRepository.GetOccupancyAsync(start, dayCount);
    }

    // Rapor satırlarının alt toplamı; dört rapor bu tek metodu kullanır.
    // where T : IPriceCalculable → T'nin CalculateTotal() metodu olduğu garanti (6_Jenerik kısıt + 11_Interface)
    public decimal SumTotals<T>(List<T> rows) where T : IPriceCalculable
    {
        decimal total = 0m;
        foreach (var row in rows)
        {
            total += row.CalculateTotal();
        }
        return total;
    }

    // Günlerin ortalama doluluk oranı (0–1 arası); liste boşsa 0
    public decimal GetAverageOccupancy(List<OccupancyReportItem> rows)
    {
        if (rows.Count == 0)
        {
            return 0m; // Boş listede Average hata verir
        }
        return rows.Average(row => row.OccupancyRate);
    }

    // Tarih aralığı kontrolü; aynı gün seçilebilir
    private static void ValidatePeriod(DateTime start, DateTime end)
    {
        if (start.Date > end.Date)
        {
            throw new BusinessRuleException("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
        }
    }
}
