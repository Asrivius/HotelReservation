// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Interfaces;

namespace HotelReservation.Models;

// Misafir Harcamaları raporunun bir satırı (entity değil, tablo değil).
// IPriceCalculable uygular; böylece bütün raporların alt toplamı tek metotla hesaplanır (ReportManager.SumTotals)
public class GuestSpendingReportItem : IPriceCalculable
{
    public string GuestName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int InvoiceCount { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal PaidTotal { get; set; }
    public decimal UnpaidTotal { get; set; }

    // Satırın ana tutarı: misafirin toplam harcaması
    public decimal CalculateTotal() => GrandTotal;
}
