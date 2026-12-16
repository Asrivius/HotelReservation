// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Interfaces;

namespace HotelReservation.Models;

// Hizmet Satışları raporunun bir satırı (entity değil, tablo değil).
// IPriceCalculable uygular; böylece bütün raporların alt toplamı tek metotla hesaplanır (ReportManager.SumTotals)
public class ServiceSalesReportItem : IPriceCalculable
{
    public string ServiceName { get; set; } = string.Empty;
    public string CategoryText { get; set; } = string.Empty;  // Kategorinin Türkçe adı
    public string ActiveText { get; set; } = string.Empty;    // Aktif / Pasif
    public int Quantity { get; set; }
    public decimal Revenue { get; set; }                      // Satış anındaki fiyatlarla ciro

    // Satırın ana tutarı: hizmetin cirosu
    public decimal CalculateTotal() => Revenue;
}
