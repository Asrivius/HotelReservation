// Arda Çağdaş Elmalı — Oda Modülü

using System.ComponentModel.DataAnnotations; // [DERS DIŞI] [MaxLength] — Neden: metin sütunlarına uzunluk sınırı (yoksa nvarchar(max) açılır)

namespace HotelReservation.Models;

// Oda özelliği (klima, jakuzi, balkon...)
public class Amenity : BaseEntity
{
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Room> Rooms { get; set; } = new List<Room>(); // N:M skip navigation (10_Nav_Props Student–Course)
}
