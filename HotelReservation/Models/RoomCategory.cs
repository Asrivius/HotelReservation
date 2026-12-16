// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Models;

// Oda kategorisi; fiyat hesaplayıcısını belirler. None = "seçilmedi", servis katmanında reddedilir
public enum RoomCategory : byte
{
    None = 0,      // Seçilmedi
    Standard = 1,  // Standart
    Deluxe = 2,    // Deluxe
    Suite = 3,     // Suit
    Family = 4     // Aile
}
