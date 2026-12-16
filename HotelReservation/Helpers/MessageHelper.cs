// Taha Andız — Ortak Çekirdek

using HotelReservation.Services;

namespace HotelReservation.Helpers;

// Bütün mesaj kutuları aynı başlık ve düzende görünsün diye tek yerden açılır (static sınıf: 9_Sınıf_Türleri)
public static class MessageHelper
{
    private const string Caption = "Otel Rezervasyon Sistemi"; // Tüm mesaj kutularının başlığı

    // Birden çok formda aynı olan mesajlar tek yerde (metin değişirse her form birlikte değişsin)
    public const string RecordAdded = "Kayıt eklendi.";
    public const string RecordUpdated = "Kayıt güncellendi.";
    public const string RecordDeleted = "Kayıt silindi.";
    public const string ReservationNotFound = "Rezervasyon bulunamadı. Silinmiş olabilir; listeyi yenileyin.";

    // Bilgi mesajı (ör. "Kayıt eklendi")
    public static void ShowInfo(string message)
    {
        MessageBox.Show(message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // Uyarı mesajı: kullanıcının düzeltebileceği durumlar (boş alan, iş kuralı ihlali)
    public static void ShowWarning(string message)
    {
        MessageBox.Show(message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // Hata mesajı: kullanıcının düzeltemeyeceği, beklenmeyen durumlar
    public static void ShowError(string message)
    {
        MessageBox.Show(message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    // Evet/Hayır onayı sorar (silmeden önce her zaman); Evet'e basılırsa true döner.
    // Varsayılan buton Hayır: Enter'a yanlışlıkla basınca kayıt silinmesin
    public static bool Confirm(string message)
    {
        var result = MessageBox.Show(message, Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        return result == DialogResult.Yes;
    }

    // Formlar her catch bloğunda sadece bunu çağırır: iş kuralı hatası uyarı olarak, diğerleri hata olarak gösterilir
    public static void ShowException(Exception ex)
    {
        if (ex is BusinessRuleException) // Tür kontrolü: mesajı zaten kullanıcıya göre yazılmış Türkçe bir açıklama
        {
            ShowWarning(ex.Message);
        }
        else
        {
            ShowError($"Beklenmeyen bir hata oluştu.\n\n{ex.Message}");
        }
    }
}
