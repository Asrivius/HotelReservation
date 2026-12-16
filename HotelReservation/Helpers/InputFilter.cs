// Taha Andız — Ortak Çekirdek

// [DERS DIŞI] CultureInfo — Neden: ondalık ayırıcıyı (tr-TR'de virgül) kültürden okumak
using System.Globalization;

namespace HotelReservation.Helpers;

// Metin kutularının tuş filtreleri; formlardaki KeyPress olayları çağırır (static sınıf: 9_Sınıf_Türleri).
// Sadece ilk süzgeçtir: yapıştırılan metin buradan geçmez, asıl kontrol Manager'dadır
public static class InputFilter
{
    private const char Space = ' ';
    private const char Dot = '.';

    // Sadece 0-9 yazdırır (telefon, kimlik no, oda no). IsAsciiDigit: başka alfabelerin rakamları kabul edilmez (TextRules ile aynı);
    // IsControl: geri silme tuşu çalışsın
    public static void AllowDigits(KeyPressEventArgs e)
    {
        if (!char.IsAsciiDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
        {
            e.Handled = true; // Tuş "işlendi" sayılır, kutuya yazılmaz
        }
    }

    // Fiyat kutuları: rakam ve ondalık ayırıcı yazdırır. Türkçe kültürde nokta binlik ayırıcıdır ("1500.50" → 150.050),
    // bu yüzden nokta tuşu virgüle çevrilir
    public static void AllowDecimal(KeyPressEventArgs e)
    {
        string separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator; // tr-TR'de ","; CultureInfo: ders dışı kayıt #1 (Program.cs)
        if (e.KeyChar == Dot)
        {
            e.KeyChar = separator[0];
        }
        if (!char.IsAsciiDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != separator[0])
        {
            e.Handled = true;
        }
    }

    // Sadece harf ve boşluk yazdırır (ad, soyad). IsLetter Türkçe harfleri de tanır
    public static void AllowLetters(KeyPressEventArgs e)
    {
        if (!char.IsLetter(e.KeyChar) && e.KeyChar != Space && !char.IsControl(e.KeyChar))
        {
            e.Handled = true;
        }
    }
}
