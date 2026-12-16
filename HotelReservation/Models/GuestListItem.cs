// Mümin Yılmazer — Rezervasyon Modülü

namespace HotelReservation.Models;

// Misafirler grid'inin bir satırı (entity değil, tablo değil). Grid'de ilişki sütunu görünmesin, boş alanlar "-" görünsün diye
public class GuestListItem
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;       // Grid'deki Ad Soyad sütunu; silme onayında da gösterilir
    public string IdentityNumber { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;          // Boşsa "-"
    public string BirthDateText { get; set; } = string.Empty;  // gg.aa.yyyy; boşsa "-"
    public string DisplayText => $"{FullName} — {Phone}";      // ComboBox'ta görünen metin; adaş misafirler telefondan ayırt edilsin
}
