// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Models;

// Oda Bazlı Gelir raporunun gruplanmamış ara satırı: bir oda + (varsa) bir rezervasyon + (varsa) faturası.
// Sadece ReportRepository kullanır; JOIN sorgusu bunu döndürür, gruplama bellekte RoomRevenueReportItem'a çevirir
public class RoomRevenueRow
{
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public int? ReservationId { get; set; }   // LEFT JOIN'de eşleşme yoksa null
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public decimal? RoomTotal { get; set; }   // Faturası yoksa null
    public decimal? GrandTotal { get; set; }
}
