// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Interfaces;

namespace HotelReservation.Models;

// Oda Bazlı Gelir raporunun bir satırı (entity değil, tablo değil).
// IPriceCalculable uygular; böylece bütün raporların alt toplamı tek metotla hesaplanır (ReportManager.SumTotals)
public class RoomRevenueReportItem : IPriceCalculable
{
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public int ReservationCount { get; set; }
    public int TotalNights { get; set; }
    public decimal RoomTotal { get; set; }   // Faturalanan konaklama tutarı
    public decimal GrandTotal { get; set; }  // Fatura toplamı (hizmet ve KDV dahil)

    // Satırın ana tutarı: fatura toplamı
    public decimal CalculateTotal() => GrandTotal;
}
