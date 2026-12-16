// Taha Andız — Ortak Çekirdek

using HotelReservation.Models;

namespace HotelReservation.Helpers;

// ComboBox doldurmak için enum değerlerini Türkçe metinleriyle liste olarak verir (static sınıf: 9_Sınıf_Türleri).
// None ("seçilmedi") kullanıcıya seçenek olarak sunulmaz.
public static class EnumItems
{
    // Oda kategorileri (Standart, Deluxe, Suit, Aile)
    public static List<ComboItem<RoomCategory>> RoomCategories()
    {
        var items = new List<ComboItem<RoomCategory>>();
        foreach (var value in Enum.GetValues<RoomCategory>())
        {
            if (value != RoomCategory.None)
            {
                items.Add(new ComboItem<RoomCategory>(value, value.ToDisplayText()));
            }
        }
        return items;
    }

    // Oda durumları (Müsait, Dolu, Temizlikte, Bakımda); Odalar filtresi hepsini kullanır
    public static List<ComboItem<RoomStatus>> RoomStatuses()
    {
        return RoomStatuses(true);
    }

    // Overload (3_OOP): includeOccupied false ise Dolu listelenmez. Oda elle Dolu yapılamaz,
    // bu yüzden düzenleme penceresi kullanıcıya bu seçeneği sunmaz
    public static List<ComboItem<RoomStatus>> RoomStatuses(bool includeOccupied)
    {
        var items = new List<ComboItem<RoomStatus>>();
        foreach (var value in Enum.GetValues<RoomStatus>())
        {
            if (value != RoomStatus.None && (includeOccupied || value != RoomStatus.Occupied))
            {
                items.Add(new ComboItem<RoomStatus>(value, value.ToDisplayText()));
            }
        }
        return items;
    }

    // Rezervasyon durumları (Beklemede, Onaylandı, Konaklıyor, Çıkış Yaptı, İptal); Rezervasyonlar filtresi hepsini kullanır
    public static List<ComboItem<ReservationStatus>> ReservationStatuses()
    {
        return ReservationStatuses(Enum.GetValues<ReservationStatus>());
    }

    // Overload (3_OOP): sadece verilen durumlar listelenir. Düzenleme penceresi, kaydın durumundan
    // geçilebilecek durumları (ReservationManager.GetAllowedStatuses) verir
    public static List<ComboItem<ReservationStatus>> ReservationStatuses(ReservationStatus[] allowed)
    {
        var items = new List<ComboItem<ReservationStatus>>();
        foreach (var value in allowed)
        {
            if (value != ReservationStatus.None)
            {
                items.Add(new ComboItem<ReservationStatus>(value, value.ToDisplayText()));
            }
        }
        return items;
    }

    // Hizmet kategorileri (Yiyecek, Spa, Ulaşım, Diğer)
    public static List<ComboItem<ServiceCategory>> ServiceCategories()
    {
        var items = new List<ComboItem<ServiceCategory>>();
        foreach (var value in Enum.GetValues<ServiceCategory>())
        {
            if (value != ServiceCategory.None)
            {
                items.Add(new ComboItem<ServiceCategory>(value, value.ToDisplayText()));
            }
        }
        return items;
    }

    // Ödeme yöntemleri (Nakit, Kredi Kartı, Havale/EFT)
    public static List<ComboItem<PaymentMethod>> PaymentMethods()
    {
        var items = new List<ComboItem<PaymentMethod>>();
        foreach (var value in Enum.GetValues<PaymentMethod>())
        {
            if (value != PaymentMethod.None)
            {
                items.Add(new ComboItem<PaymentMethod>(value, value.ToDisplayText()));
            }
        }
        return items;
    }
}
