// Taha Andız — Ortak Çekirdek

namespace HotelReservation.Helpers;

// ComboBox'ta gösterilen metin ile arka plandaki değeri birlikte taşır (ör. "Müsait" ↔ RoomStatus.Available). Jenerik sınıf: 6_Jenerik
public class ComboItem<T>
{
    // Değer ve ekran metni nesne oluşturulurken verilir, sonra değişmez (sadece get)
    public ComboItem(T value, string text)
    {
        Value = value;
        Text = text;
    }

    public T Value { get; }
    public string Text { get; }

    // ComboBox ekranda ToString() sonucunu gösterir; Text dönünce kullanıcı Türkçe metni görür (override: 5_Çok Biçimlilik)
    public override string ToString() => Text;
}
