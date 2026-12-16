// Taha Andız — Ortak Çekirdek

using HotelReservation.Models;

namespace HotelReservation.Helpers;

// Değerleri ekranda Türkçe ve biçimli göstermek için extension metotlar (9_Sınıf_Türleri: static sınıf + this parametresi)
public static class DisplayExtensions
{
    private const string NotSelectedText = "Seçilmedi"; // Her enum'daki None değerinin ekran metni

    // Tutarı para biçiminde yazar (ör. 1.250,00 ₺); ₺ işareti Program.cs'deki tr-TR kültüründen gelir
    public static string ToCurrency(this decimal value) => value.ToString("C2");

    // Aşağıdaki ToDisplayText metotları overload'dur: aynı ad, farklı parametre tipi (3_OOP).
    // Her switch'te "_" kolu, ileride eklenen bir enum değerinde uygulamanın çökmesini önler

    // Oda kategorisinin Türkçe adı
    public static string ToDisplayText(this RoomCategory value) => value switch
    {
        RoomCategory.None => NotSelectedText,
        RoomCategory.Standard => "Standart",
        RoomCategory.Deluxe => "Deluxe",
        RoomCategory.Suite => "Suit",
        RoomCategory.Family => "Aile",
        _ => value.ToString()
    };

    // Oda durumunun Türkçe adı
    public static string ToDisplayText(this RoomStatus value) => value switch
    {
        RoomStatus.None => NotSelectedText,
        RoomStatus.Available => "Müsait",
        RoomStatus.Occupied => "Dolu",
        RoomStatus.Cleaning => "Temizlikte",
        RoomStatus.Maintenance => "Bakımda",
        _ => value.ToString()
    };

    // Rezervasyon durumunun Türkçe adı
    public static string ToDisplayText(this ReservationStatus value) => value switch
    {
        ReservationStatus.None => NotSelectedText,
        ReservationStatus.Pending => "Beklemede",
        ReservationStatus.Confirmed => "Onaylandı",
        ReservationStatus.CheckedIn => "Konaklıyor",
        ReservationStatus.CheckedOut => "Çıkış Yaptı",
        ReservationStatus.Cancelled => "İptal",
        _ => value.ToString()
    };

    // Hizmet kategorisinin Türkçe adı
    public static string ToDisplayText(this ServiceCategory value) => value switch
    {
        ServiceCategory.None => NotSelectedText,
        ServiceCategory.Food => "Yiyecek",
        ServiceCategory.Spa => "Spa",
        ServiceCategory.Transport => "Ulaşım",
        ServiceCategory.Other => "Diğer",
        _ => value.ToString()
    };

    // Ödeme yönteminin Türkçe adı
    public static string ToDisplayText(this PaymentMethod value) => value switch
    {
        PaymentMethod.None => NotSelectedText,
        PaymentMethod.Cash => "Nakit",
        PaymentMethod.CreditCard => "Kredi Kartı",
        PaymentMethod.BankTransfer => "Havale/EFT",
        _ => value.ToString()
    };

    // Kategorinin fiyat kuralını kullanıcıya anlatan metin (oda tipi ve rezervasyon formları ortak kullanır);
    // kuralları Services'teki fiyat hesaplayıcıları uygular (çok biçimlilik)
    public static string ToPriceRuleText(this RoomCategory value) => value switch
    {
        RoomCategory.Standard => "Her gece taban fiyat uygulanır.",
        RoomCategory.Deluxe => "Cuma ve Cumartesi geceleri taban fiyatın %20 fazlası alınır.",
        RoomCategory.Suite => "7 gece ve üzeri konaklamada toplamdan %10 indirim yapılır.",
        RoomCategory.Family => "Taban fiyat 2 kişiyi kapsar; her ek kişi için gecelik %25 eklenir.",
        _ => string.Empty
    };

    // Evet/Hayır alanlarını (ör. hizmet aktif mi) Türkçe gösterir
    public static string ToDisplayText(this bool value) => value ? "Evet" : "Hayır";

    // Faturanın ödeme durumu. Parametresi yine bool olduğu için ToDisplayText ile overload edilemez, adı farklı
    public static string ToPaymentStatusText(this bool isPaid) => isPaid ? "Ödendi" : "Ödenmedi";

    // Hizmetin durumu (rapor ekranı); parametresi bool olduğu için bunun da adı farklı
    public static string ToActiveText(this bool isActive) => isActive ? "Aktif" : "Pasif";
}
