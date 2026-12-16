// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Interfaces;

// Toplam tutarı hesaplanabilen nesnelerin sözleşmesi (küçük ve tek görevli arayüz — ISP)
public interface IPriceCalculable
{
    // Nesnenin toplam tutarını döndürür
    decimal CalculateTotal();
}
