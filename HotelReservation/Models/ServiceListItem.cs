// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Models;

// Hizmetler grid'inin bir satırı (entity değil, tablo değil). Kategori ve aktiflik Türkçe metin olarak görünsün diye
public class ServiceListItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CategoryText { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }                    // Para biçimi (C2) grid sütununda ayarlı
    public string ActiveText { get; set; } = string.Empty;    // Evet / Hayır
}
