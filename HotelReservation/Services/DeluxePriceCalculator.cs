// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Services;

// Deluxe oda: Cuma ve Cumartesi geceleri %20 pahalı. sealed → kalıtım zinciri burada biter (9_Sınıf_Türleri)
public sealed class DeluxePriceCalculator : RoomPriceCalculator
{
    private const decimal WeekendRate = 1.20m; // Hafta sonu çarpanı (+%20)

    private static readonly DayOfWeek[] WeekendNights = { DayOfWeek.Friday, DayOfWeek.Saturday }; // Dizi kullanımı — hafta sonu geceleri

    // Taban fiyatı üst sınıfa iletir
    public DeluxePriceCalculator(decimal basePrice) : base(basePrice) { }

    // Hafta sonu gecesiyse artırılmış fiyat, değilse taban fiyat
    protected override decimal CalculateNightlyPrice(DateTime night, int guestCount)
    {
        if (WeekendNights.Contains(night.DayOfWeek))
        {
            return BasePrice * WeekendRate;
        }
        return BasePrice;
    }
}
