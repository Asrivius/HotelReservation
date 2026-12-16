// Arda Çağdaş Elmalı — Oda Modülü

using System.ComponentModel.DataAnnotations; // [DERS DIŞI] [MaxLength] — Neden: metin sütunlarına uzunluk sınırı (yoksa nvarchar(max) açılır)
using Microsoft.EntityFrameworkCore;         // [DERS DIŞI] [Precision] — Neden: para alanı decimal(18,2)

namespace HotelReservation.Models;

// Oda tipi: kategori, gecelik taban fiyat ve kapasite bilgisi
public class RoomType : BaseEntity
{
    public const int MinCapacity = 1;   // Formdaki NumericUpDown sınırları da buradan okunacak
    public const int MaxCapacity = 10;

    private int _maxGuests;  // EF Core bu alanı isim kuralıyla bulur; veritabanından okurken setter'ı atlar

    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public RoomCategory Category { get; set; }   // Fiyat hesaplayıcısını belirler (çok biçimlilik)

    [Precision(18, 2)]
    public decimal BasePrice { get; set; }        // Gecelik taban fiyat

    // Kapasite 1–10 dışındaysa hata fırlatır; hatalı veri modele hiç girmesin diye
    public int MaxGuests
    {
        get { return _maxGuests; }
        set
        {
            if (value < MinCapacity || value > MaxCapacity) // Kontrol mekanizması
            {
                throw new ArgumentOutOfRangeException(nameof(MaxGuests), $"Kapasite {MinCapacity} ile {MaxCapacity} arasında olmalıdır.");
            }
            _maxGuests = value;
        }
    }

    [MaxLength(250)]
    public string? Description { get; set; }

    public ICollection<Room> Rooms { get; set; } = new List<Room>(); // 1:N
}
