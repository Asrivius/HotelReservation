// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Models;

// Ek Hizmetler grid'inin bir satırı: rezervasyona satılan hizmet (N:M ara tablonun ekran karşılığı; entity değil)
public class ServiceLineListItem
{
    public int ServiceId { get; set; }                       // Satırı çıkarırken kullanılır
    public string ServiceName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }                   // Satış anındaki fiyat
    public decimal LineTotal { get; set; }                   // Satır tutarı: adet × birim fiyat (sorguda hesaplanır)
    public DateTime ServiceDate { get; set; }
}
