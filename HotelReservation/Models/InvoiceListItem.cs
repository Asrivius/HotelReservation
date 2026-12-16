// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Interfaces;

namespace HotelReservation.Models;

// Faturalar grid'inin bir satırı (entity değil, tablo değil). Misafir ve oda bilgisi ilişkilerden düz metne çevrilir.
// Fatura raporu da bu sınıfı kullanır; IPriceCalculable uygular, böylece raporların alt toplamı tek metotla hesaplanır (ReportManager.SumTotals)
public class InvoiceListItem : IPriceCalculable
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string GuestName { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public decimal RoomTotal { get; set; }
    public decimal ServiceTotal { get; set; }
    public decimal VatAmount { get; set; }
    public decimal GrandTotal { get; set; }
    public string PaymentText { get; set; } = string.Empty;  // Nakit / Kredi Kartı / Havale/EFT
    public bool IsPaid { get; set; }                         // Form buton durumu ve satır rengi için okur; grid'de gösterilmez
    public string PaidText { get; set; } = string.Empty;     // Ödendi / Ödenmedi

    // Satırın ana tutarı: fatura toplamı
    public decimal CalculateTotal() => GrandTotal;
}
