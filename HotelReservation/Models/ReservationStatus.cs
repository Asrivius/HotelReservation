// Mümin Yılmazer — Rezervasyon Modülü

namespace HotelReservation.Models;

// Rezervasyonun durumu. None = "seçilmedi", servis katmanında reddedilir
public enum ReservationStatus : byte
{
    None = 0,        // Seçilmedi
    Pending = 1,     // Beklemede
    Confirmed = 2,   // Onaylandı
    CheckedIn = 3,   // Giriş yapıldı
    CheckedOut = 4,  // Çıkış yapıldı
    Cancelled = 5    // İptal edildi
}
