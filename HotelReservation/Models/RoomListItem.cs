// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Models;

// Odalar grid'inin bir satırı (entity değil, tablo değil). Grid'de ilişki nesneleri ve resim sütunu görünmesin, enum'lar Türkçe görünsün diye
public class RoomListItem
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int Floor { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public string CategoryText { get; set; } = string.Empty;
    public string StatusText { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }                       // Oda tipinin gecelik taban fiyatı
    public string AmenitiesText { get; set; } = string.Empty;    // Özellik adları, virgülle ayrılmış
    public int MaxGuests { get; set; }                           // Rezervasyon formundaki kişi sayısının üst sınırı
    public string DisplayText => $"{RoomNumber} — {RoomTypeName}"; // ComboBox'ta görünen metin (hesaplanan property)
}
