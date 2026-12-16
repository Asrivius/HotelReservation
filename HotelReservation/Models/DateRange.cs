// Mümin Yılmazer — Rezervasyon Modülü

namespace HotelReservation.Models;

// readonly struct: 2 DateTime = 16 byte, değişmez, veritabanına yazılmaz (8_Struct_Enum kuralları)
public readonly struct DateRange
{
    // Saat kısmı atılır; konaklama gün bazlı hesaplanır
    public DateRange(DateTime start, DateTime end)
    {
        Start = start.Date;
        End = end.Date;
    }

    public DateTime Start { get; }
    public DateTime End { get; }

    public int Nights => (End - Start).Days;     // Konaklama gece sayısı
    public bool IsValid => End > Start;           // Çıkış, girişten sonra mı?

    // İki aralık çakışıyor mu? Çıkış günü başka rezervasyonun giriş günü olabilir
    public bool Overlaps(DateRange other) => Start < other.End && other.Start < End;

    // Ekranda "gg.aa.yyyy - gg.aa.yyyy" biçiminde gösterir
    public override string ToString() => $"{Start:dd.MM.yyyy} - {End:dd.MM.yyyy}";
}
