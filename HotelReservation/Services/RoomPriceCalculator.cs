// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Models;

namespace HotelReservation.Services;

// Oda kategorisine göre konaklama fiyatı hesaplayan soyut temel sınıf (abstract + static aynı dosyada: 10_Abstract_Static)
public abstract class RoomPriceCalculator
{
    public const string CategoryNotSelectedMessage = "Oda kategorisi seçilmemiş."; // public: DbSeeder da aynı metni kullanır

    // Taban fiyatı alır; sadece alt sınıflar çağırabilir
    protected RoomPriceCalculator(decimal basePrice)
    {
        BasePrice = basePrice;
    }

    protected decimal BasePrice { get; } // Alt sınıflar okur, dışarıdan görünmez (4_Kalıtım — protected)

    // Bir gecenin fiyatı; her kategori kendi kuralıyla yazmak ZORUNDA
    protected abstract decimal CalculateNightlyPrice(DateTime night, int guestCount);

    // Konaklama toplamı: geceler tek tek toplanır. virtual → gerekirse alt sınıf ezer (Suite)
    public virtual decimal CalculateTotal(DateRange stay, int guestCount)
    {
        decimal total = 0m;
        for (var night = stay.Start; night < stay.End; night = night.AddDays(1))
        {
            total += CalculateNightlyPrice(night, guestCount);
        }
        return Math.Round(total, 2); // Kuruş hassasiyeti
    }

    // Overload: formdaki DateTimePicker değerleriyle doğrudan çağrılabilsin (5_ÇokBiçimlilik — statik polimorfizm)
    public decimal CalculateTotal(DateTime checkIn, DateTime checkOut, int guestCount)
        => CalculateTotal(new DateRange(checkIn, checkOut), guestCount);

    // Kategoriye uygun hesaplayıcıyı üretir; çağıran taraf hangi alt sınıf olduğunu bilmez
    public static RoomPriceCalculator Create(RoomCategory category, decimal basePrice) => category switch
    {
        RoomCategory.Standard => new StandardPriceCalculator(basePrice),
        RoomCategory.Deluxe => new DeluxePriceCalculator(basePrice),
        RoomCategory.Suite => new SuitePriceCalculator(basePrice),
        RoomCategory.Family => new FamilyPriceCalculator(basePrice),
        _ => throw new ArgumentException(CategoryNotSelectedMessage, nameof(category))
    };
}
