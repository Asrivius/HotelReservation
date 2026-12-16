// Mümin Yılmazer — Rezervasyon Modülü

using System.ComponentModel.DataAnnotations;        // [DERS DIŞI] [MaxLength] — Neden: metin sütunlarına uzunluk sınırı (yoksa nvarchar(max) açılır)
using System.ComponentModel.DataAnnotations.Schema; // [DERS DIŞI] [NotMapped] — Neden: hesaplanan property tabloya sütun olarak yazılmasın

namespace HotelReservation.Models;

// Otel misafiri; kimlik numarası kontrolleri serviste yapılır
public class Guest : BaseEntity
{
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(11)]
    public string IdentityNumber { get; set; } = string.Empty; // Benzersizlik ve 11 hane kontrolü serviste

    [MaxLength(15)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Email { get; set; }

    public DateTime? BirthDate { get; set; } // Opsiyonel

    [NotMapped]
    public string FullName => $"{FirstName} {LastName}"; // Pencere başlıkları ve mesajlarda gösterim için

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>(); // 1:N
}
