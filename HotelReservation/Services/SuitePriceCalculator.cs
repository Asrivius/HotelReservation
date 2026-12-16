// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Models;

namespace HotelReservation.Services;

// Suit oda: 7 gece ve üzeri konaklamada toplamdan %10 indirim. sealed → kalıtım zinciri burada biter (9_Sınıf_Türleri)
public sealed class SuitePriceCalculator : RoomPriceCalculator
{
    private const int LongStayNights = 7;            // Uzun konaklama eşiği (gece)
    private const decimal LongStayDiscount = 0.10m;  // Uzun konaklama indirimi (%10)

    // Taban fiyatı üst sınıfa iletir
    public SuitePriceCalculator(decimal basePrice) : base(basePrice) { }

    // Her gece taban fiyat; indirim toplam üzerinden uygulanır
    protected override decimal CalculateNightlyPrice(DateTime night, int guestCount) => BasePrice;

    // Önce base ile normal toplamı alır, uzun konaklamaysa indirimi düşer (virtual → override + base. çağrısı)
    public override decimal CalculateTotal(DateRange stay, int guestCount)
    {
        decimal total = base.CalculateTotal(stay, guestCount);
        if (stay.Nights >= LongStayNights)
        {
            total -= total * LongStayDiscount;
        }
        return Math.Round(total, 2); // Kuruş hassasiyeti
    }
}
