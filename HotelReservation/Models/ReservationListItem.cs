// Mümin Yılmazer — Rezervasyon Modülü

namespace HotelReservation.Models;

// Rezervasyonlar grid'inin bir satırı (entity değil, tablo değil). Misafir, oda ve fatura bilgisi tek satırda düz metin olarak görünsün diye
public class ReservationListItem
{
    public int Id { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public DateTime CheckInDate { get; set; }                  // Tarih biçimi (gg.aa.yyyy) grid sütununda ayarlı
    public DateTime CheckOutDate { get; set; }
    public int Nights { get; set; }
    public int GuestCount { get; set; }
    public string StatusText { get; set; } = string.Empty;
    public string InvoiceText { get; set; } = string.Empty;    // Yok / Ödendi / Ödenmedi
    public bool CanInvoice { get; set; }                       // Fatura kesilebilir mi? Repository sorguda doldurur; "Fatura Kes" butonu buna bakar
}
