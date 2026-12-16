// Taha Andız — Ortak Çekirdek

namespace HotelReservation.Helpers;

// Veritabanındaki byte[] resim ile ekrandaki Image arasında çeviri ve dosya okuma işleri tek yerde (static sınıf: 9_Sınıf_Türleri)
public static class ImageHelper
{
    // byte[] → Image; resim yoksa null döner (PictureBox boş kalır)
    public static Image? ToImage(byte[]? bytes)
    {
        if (bytes == null || bytes.Length == 0)
        {
            return null;
        }
        using var stream = new MemoryStream(bytes); // [DERS DIŞI] MemoryStream — Neden: veritabanındaki byte[] resmi PictureBox'ta göstermek için
        using var image = Image.FromStream(stream);
        return new Bitmap(image); // Stream kapanınca resim bozulmasın diye kopyası alınır
    }

    // Seçilen resim dosyasını veritabanına yazılacak byte[] olarak okur
    public static byte[] ReadFile(string path)
    {
        return File.ReadAllBytes(path); // [DERS DIŞI] File.ReadAllBytes — Neden: resmin kendisini veritabanında saklamak için
    }

    // Dosyanın boyutu (bayt); büyük dosya okunmadan önce uyarı vermek için
    public static long GetFileSize(string path)
    {
        return new FileInfo(path).Length; // [DERS DIŞI] FileInfo — Neden: dosyayı belleğe okumadan boyutunu öğrenmek için
    }
}
