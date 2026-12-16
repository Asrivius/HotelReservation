// Arda Çağdaş Elmalı — Oda Modülü

using System.ComponentModel.DataAnnotations; // [DERS DIŞI] [MaxLength] — Neden: metin sütunlarına uzunluk sınırı (yoksa nvarchar(max) açılır)

namespace HotelReservation.Models;

// Otel odası: numara, kat, durum ve fotoğraf
public class Room : BaseEntity
{
    [MaxLength(10)]
    public string RoomNumber { get; set; } = string.Empty; // Benzersizliği serviste kontrol edilir

    public int Floor { get; set; }
    public RoomStatus Status { get; set; }

    public byte[]? Image { get; set; } // Resim şartı — dosya yolu değil, resmin kendisi saklanır (varbinary(max))

    public int RoomTypeId { get; set; }               // FK (zorunlu)
    public RoomType RoomType { get; set; } = null!;   // Reference navigation

    public ICollection<Amenity> Amenities { get; set; } = new List<Amenity>();             // N:M skip navigation (ara tabloyu EF Core kurar)
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>(); // 1:N
}
