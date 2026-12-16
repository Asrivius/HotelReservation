// Taha Andız — Ortak Çekirdek

namespace HotelReservation.Helpers;

// ComboBox işlemlerinin ortak yardımcısı (static sınıf: 9_Sınıf_Türleri)
public static class ComboHelper
{
    // ComboBox'ta değeri verilen ComboItem<T>'yi seçili yapar (her enum için ayrı metot yazmamak için jenerik: 6_Jenerik)
    public static void SelectComboItem<T>(ComboBox comboBox, T value)
    {
        foreach (ComboItem<T> item in comboBox.Items)
        {
            if (Equals(item.Value, value)) // object.Equals: iki değeri karşılaştırır; enum ve int için de doğru çalışır
            {
                comboBox.SelectedItem = item;
                return;
            }
        }
    }
}
