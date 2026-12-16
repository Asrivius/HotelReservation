// Taha Andız — Ortak Çekirdek

using System.Globalization;
using HotelReservation.Data;
using HotelReservation.Forms;
using HotelReservation.Helpers;

namespace HotelReservation;

// Uygulamanın giriş noktası
static class Program
{
    private const string CultureName = "tr-TR"; // Para ₺, tarih gg.aa.yyyy

    // Kültürü Türkçeye sabitler ve ana formu açar
    [STAThread]
    static void Main()
    {
        // [DERS DIŞI] CultureInfo — Neden: Windows dili İngilizce olsa bile para ₺, tarih gg.aa.yyyy görünsün
        CultureInfo.CurrentCulture = new CultureInfo(CultureName);
        CultureInfo.CurrentUICulture = new CultureInfo(CultureName);

        ApplicationConfiguration.Initialize(); // Yüksek DPI ve varsayılan yazı tipi ayarları
        if (!TryInitializeDatabase())
        {
            return; // Veritabanı yoksa ana formu açmanın anlamı yok
        }
        Application.Run(new frmMain());
    }

    // Veritabanını oluşturur ve örnek veriyi yükler; başarısızsa nedenini gösterir.
    // Açılış kodu olduğu için Data katmanını ve Forms'u doğrudan çağırır. Formlar sorgu için Data'yı çağırmaz;
    // sadece frmConnection ve frmMain sunucu adı için ConnectionSettings'i okur
    private static bool TryInitializeDatabase()
    {
        try
        {
            DbSeeder.Initialize();
            return true;
        }
        catch (Exception ex)
        {
            if (ConnectionSettings.ServerName.Length == 0) // Sunucu adı boş → hiçbir sunucu bulunamadı
            {
                // Kullanıcı sunucu seçerse bir kez daha denenir; bu kez ServerName dolu olduğu için tekrar sorulmaz
                return AskForServer() && TryInitializeDatabase();
            }
            MessageHelper.ShowError($"Veritabanı hazırlanamadı.\n\n{ex.Message}");
            return false;
        }
    }

    // Sunucu adını bağlantı penceresinden ister (ShowDialog + DialogResult); Bağlan → true, Vazgeç → false (uygulama kapanır)
    private static bool AskForServer()
    {
        using var form = new frmConnection(ConnectionSettings.CandidateServerList);
        return form.ShowDialog() == DialogResult.OK;
    }
}
