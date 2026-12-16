// Taha Andız — Hizmet-Fatura-Rapor Modülü

using System.ComponentModel.DataAnnotations.Schema; // [DERS DIŞI] [NotMapped] — Neden: hesaplanan property tabloya sütun olarak yazılmasın
using HotelReservation.Interfaces;
using Microsoft.EntityFrameworkCore;                // [DERS DIŞI] [Precision] / [PrimaryKey] — Neden: para alanı decimal(18,2) / ara tabloda birleşik anahtar

namespace HotelReservation.Models;

// N:M ara tablo; ek bilgi (adet, fiyat) taşıdığı için ayrı sınıf olarak yazıldı (6_Veritabanı — birleşik anahtar)
[PrimaryKey(nameof(ReservationId), nameof(ServiceId))]
public class ReservationService : IPriceCalculable
{
    public int ReservationId { get; set; }                  // Birleşik PK + FK (zorunlu)
    public Reservation Reservation { get; set; } = null!;   // Reference navigation

    public int ServiceId { get; set; }                      // Birleşik PK + FK (zorunlu)
    public Service Service { get; set; } = null!;           // Reference navigation

    public int Quantity { get; set; }                       // En az 1 (serviste kontrol)

    [Precision(18, 2)]
    public decimal UnitPrice { get; set; } // Satış anındaki fiyat — hizmet fiyatı sonradan değişse de eski faturalar bozulmaz

    public DateTime ServiceDate { get; set; }

    // Satır tutarı = adet × birim fiyat (IPriceCalculable sözleşmesi)
    public decimal CalculateTotal() => Quantity * UnitPrice;

    // DataGridView metotları gösteremez, property ister; bu yüzden metodu property olarak da sunuyoruz
    [NotMapped]
    public decimal LineTotal => CalculateTotal();
}
