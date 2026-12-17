// Mümin Yılmazer — Rezervasyon Modülü

using System.ComponentModel.DataAnnotations;        // [DERS DIŞI] [MaxLength] — Neden: metin sütunlarına uzunluk sınırı (yoksa nvarchar(max) açılır)
using System.ComponentModel.DataAnnotations.Schema; // [DERS DIŞI] [NotMapped] — Neden: hesaplanan property tabloya sütun olarak yazılmasın

namespace HotelReservation.Models;

// Bir misafirin bir odadaki konaklama kaydı
public class Reservation : BaseEntity
{
    public int GuestId { get; set; }               // FK (zorunlu)
    public Guest Guest { get; set; } = null!;      // Reference navigation

    public int RoomId { get; set; }                // FK (zorunlu)
    public Room Room { get; set; } = null!;        // Reference navigation

    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }     // Girişten sonra olmalı (serviste kontrol)
    public int GuestCount { get; set; }            // Oda tipinin kapasitesini aşamaz (serviste kontrol)
    public ReservationStatus Status { get; set; }

    [MaxLength(250)]
    public string? Note { get; set; }

    [NotMapped]
    public DateRange Stay => new(CheckInDate, CheckOutDate); // Tarih hesapları için struct

    // Çıkış tarihi geçtiği hâlde misafir hâlâ içeride mi? Çakışma kontrolü ve doluluk raporu aynı tanımı kullanır
    [NotMapped]
    public bool IsOverdue => Status == ReservationStatus.CheckedIn && CheckOutDate.Date < DateTime.Today;

    public ICollection<ReservationService> ReservationServices { get; set; } = new List<ReservationService>(); // 1:N

    public Invoice? Invoice { get; set; } // 1:1 (opsiyonel) — fatura henüz kesilmemiş olabilir; FK Invoice tarafında
}
