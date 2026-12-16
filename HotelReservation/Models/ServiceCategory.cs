// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Models;

// Ek hizmetin kategorisi. None = "seçilmedi", servis katmanında reddedilir
public enum ServiceCategory : byte
{
    None = 0,       // Seçilmedi
    Food = 1,       // Yiyecek-içecek
    Spa = 2,        // Spa
    Transport = 3,  // Ulaşım
    Other = 4       // Diğer
}
