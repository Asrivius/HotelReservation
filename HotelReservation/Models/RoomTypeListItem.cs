// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Models;

// Oda tipleri grid'inin bir satırı (entity değil, tablo değil). Grid'de ilişki nesneleri görünmesin, kategori Türkçe görünsün diye
public class RoomTypeListItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CategoryText { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int MaxGuests { get; set; }
    public string? Description { get; set; }
}
