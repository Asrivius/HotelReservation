// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Services;

// Standart oda: her gece taban fiyat. sealed → kalıtım zinciri burada biter (9_Sınıf_Türleri)
public sealed class StandardPriceCalculator : RoomPriceCalculator
{
    // Taban fiyatı üst sınıfa iletir
    public StandardPriceCalculator(decimal basePrice) : base(basePrice) { }

    // Gece fiyatı gün ve kişi sayısından bağımsızdır
    protected override decimal CalculateNightlyPrice(DateTime night, int guestCount) => BasePrice;
}
