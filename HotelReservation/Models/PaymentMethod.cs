// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Models;

// Faturanın ödeme yöntemi. None = "seçilmedi", servis katmanında reddedilir
public enum PaymentMethod : byte
{
    None = 0,          // Seçilmedi
    Cash = 1,          // Nakit
    CreditCard = 2,    // Kredi kartı
    BankTransfer = 3   // Havale/EFT
}
