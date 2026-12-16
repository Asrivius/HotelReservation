// Taha Andız — Hizmet-Fatura-Rapor Modülü

using System.ComponentModel.DataAnnotations; // [DERS DIŞI] [MaxLength] — Neden: metin sütunlarına uzunluk sınırı (yoksa nvarchar(max) açılır)
using Microsoft.EntityFrameworkCore;         // [DERS DIŞI] [Precision] — Neden: para alanı decimal(18,2)

namespace HotelReservation.Models;

// Ek hizmet (kahvaltı, spa, transfer...)
public class Service : BaseEntity
{
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public ServiceCategory Category { get; set; }

    [Precision(18, 2)]
    public decimal UnitPrice { get; set; }

    public bool IsActive { get; set; } = true; // Yeni hizmet aktif başlar; pasif hizmet yeni rezervasyona eklenemez

    public ICollection<ReservationService> ReservationServices { get; set; } = new List<ReservationService>(); // 1:N
}
