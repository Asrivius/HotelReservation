// Mümin Yılmazer — Ortak Çekirdek

namespace HotelReservation.Services;

// Manager'ların ortak metin kuralları; aynı döngü her Manager'da tekrar yazılmasın (static sınıf: 9_Sınıf_Türleri)
public static class TextRules
{
    private const char Space = ' ';
    public const int NameMinLength = 2; // Oda tipi ve hizmet adlarının en az uzunluğu
    public const string MeaningfulNameMessage = "Ad en az 2 karakter olmalı ve en az bir harf içermelidir.";

    // Metnin her karakteri 0-9 arası rakam mı? (string bir karakter dizisidir, foreach ile gezilir).
    // char.IsDigit başka alfabelerin rakamlarını da (ör. Arap rakamları) kabul ettiği için IsAsciiDigit kullanılır
    public static bool IsAllDigits(string text)
    {
        foreach (char character in text)
        {
            if (!char.IsAsciiDigit(character))
            {
                return false;
            }
        }
        return true;
    }

    // Metnin her karakteri harf veya boşluk mu? (IsLetter Türkçe harfleri de tanır)
    public static bool IsAllLetters(string text)
    {
        foreach (char character in text)
        {
            if (!char.IsLetter(character) && character != Space)
            {
                return false;
            }
        }
        return true;
    }

    // Metinde en az bir harf var mı? ("!!!" veya "123" gibi anlamsız adlar reddedilsin)
    public static bool ContainsLetter(string text)
    {
        foreach (char character in text)
        {
            if (char.IsLetter(character))
            {
                return true;
            }
        }
        return false;
    }

    // Oda tipi ve hizmet adı kuralı: en az 2 karakter ve en az bir harf (metin Trim edilmiş gelir)
    public static bool IsMeaningfulName(string text) => text.Length >= NameMinLength && ContainsLetter(text);
}
