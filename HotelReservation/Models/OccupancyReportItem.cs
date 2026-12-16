// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Models;

// Doluluk raporunun bir satırı: bir gün (entity değil, tablo değil). Tutar taşımadığı için IPriceCalculable uygulamaz
public class OccupancyReportItem
{
    public DateTime Date { get; set; }
    public string DayName { get; set; } = string.Empty;  // Ör. "Cuma"
    public int OccupiedRooms { get; set; }
    public int TotalRooms { get; set; }                  // Bakımdaki odalar dahil
    public decimal OccupancyRate { get; set; }           // 0–1 arası; grid'de yüzde olarak görünür
}
