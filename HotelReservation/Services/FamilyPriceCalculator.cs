// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Services;

// Aile odası: taban fiyat 2 kişiyi kapsar, her ek kişi gecelik %25 ekler. sealed → kalıtım zinciri burada biter (9_Sınıf_Türleri)
public sealed class FamilyPriceCalculator : RoomPriceCalculator
{
    private const int IncludedGuests = 2;           // Taban fiyata dahil kişi sayısı
    private const decimal ExtraGuestRate = 0.25m;   // Ek kişi başına gecelik artış (%25)

    // Taban fiyatı üst sınıfa iletir
    public FamilyPriceCalculator(decimal basePrice) : base(basePrice) { }

    // Ek kişi sayısı kadar artış eklenir; 2 ve altı kişide taban fiyat
    protected override decimal CalculateNightlyPrice(DateTime night, int guestCount)
    {
        int extraGuests = Math.Max(0, guestCount - IncludedGuests); // Negatif olmasın
        return BasePrice + BasePrice * ExtraGuestRate * extraGuests;
    }
}
