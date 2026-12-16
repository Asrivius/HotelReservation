// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Models;

// Odanın anlık durumu. None = "seçilmedi", servis katmanında reddedilir
public enum RoomStatus : byte
{
    None = 0,         // Seçilmedi
    Available = 1,    // Müsait
    Occupied = 2,     // Dolu
    Cleaning = 3,     // Temizlikte
    Maintenance = 4   // Bakımda
}
