// Taha Andız — Hizmet-Fatura-Rapor Modülü

using System.ComponentModel.DataAnnotations; // [DERS DIŞI] [MaxLength] — Neden: metin sütunlarına uzunluk sınırı (yoksa nvarchar(max) açılır)
using HotelReservation.Interfaces;
using Microsoft.EntityFrameworkCore;         // [DERS DIŞI] [Precision] — Neden: para alanı decimal(18,2)

namespace HotelReservation.Models;

// Rezervasyona kesilen fatura (her rezervasyona en fazla bir fatura)
// Kalıtım + arayüz birlikte: BaseEntity'den türer, IPriceCalculable'ı uygular (11_Interface)
public class Invoice : BaseEntity, IPriceCalculable
{
    public const decimal VatRate = 0.20m;      // %20 KDV — fatura hesabının tek kaynağı
    public const string NumberPrefix = "INV"; // Fatura numarasının öneki ("INV-2026-0001")

    public int ReservationId { get; set; } // Unique FK → 1:1 (10_Nav_Props User–UserProfile yöntemi); EF Core bu FK'ye otomatik benzersiz index koyar
    public Reservation Reservation { get; set; } = null!; // Reference navigation

    [MaxLength(20)]
    public string InvoiceNumber { get; set; } = string.Empty; // Örn: "INV-2026-0001"

    public DateTime IssueDate { get; set; }

    [Precision(18, 2)]
    public decimal RoomTotal { get; set; }      // Konaklama tutarı

    [Precision(18, 2)]
    public decimal ServiceTotal { get; set; }   // Ek hizmetler tutarı

    [Precision(18, 2)]
    public decimal VatAmount { get; set; }      // KDV tutarı

    [Precision(18, 2)]
    public decimal GrandTotal { get; set; }     // Genel toplam

    public PaymentMethod PaymentMethod { get; set; }
    public bool IsPaid { get; set; }

    // Genel toplam = oda + hizmet + KDV (IPriceCalculable sözleşmesi)
    public decimal CalculateTotal() => RoomTotal + ServiceTotal + VatAmount;
}
