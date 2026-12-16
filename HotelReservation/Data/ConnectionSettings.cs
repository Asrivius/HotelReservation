// Mümin Yılmazer — Ortak Çekirdek

namespace HotelReservation.Data;

// Bağlantı cümlesinin tek kaynağı; farklı SQL Server kurulumlarını sırayla dener (static sınıf: 9_Sınıf_Türleri)
public static class ConnectionSettings
{
    public const string DatabaseName = "HotelReservationDb";
    private const string MasterDatabase = "master";   // Sunucu denemesi için her kurulumda var olan veritabanı
    private const int ConnectTimeoutSeconds = 10;     // LocalDB ilk açılışta birkaç saniye geç cevap verebilir
    private const string ServerFileName = "server.txt"; // Elle girilen sunucu adı; exe'nin yanında, tek satır

    // Denenecek sunucular (dizi kullanımı). Sıra: Developer/Standard → Express → LocalDB
    private static readonly string[] CandidateServers = { ".", @".\SQLEXPRESS", @"(localdb)\MSSQLLocalDB" };
    private const string LocalServer = ".";                              // Varsayılan yerel örnek; kullanıcıya tek nokta anlamsız görünür
    private const string LocalServerDisplayName = "Yerel SQL Server (.)";

    private static string? _connectionString; // İlk kullanımda bulunur, sonra tekrar aranmaz

    public static string ServerName { get; private set; } = string.Empty; // Bağlanılan sunucu (ana pencerenin durum çubuğunda gösterilir)

    // Durum çubuğunda gösterilecek sunucu adı: "." yerine anlaşılır bir metin
    public static string ServerDisplayName => ServerName == LocalServer ? LocalServerDisplayName : ServerName;

    // Aday sunucuların virgüllü listesi; hata mesajında ve bağlantı penceresinde gösterilir
    public static string CandidateServerList => string.Join(", ", CandidateServers);

    // Kaydedilen sunucu dosyasının tam yolu; mutlak yol yazılmaz, exe'nin klasörü kullanılır
    // [DERS DIŞI] Path.Combine / AppContext.BaseDirectory — Neden: proje her bilgisayarda çalışsın; dosya exe'nin klasöründen bulunur, mutlak yol yazılmaz
    private static string ServerFilePath => Path.Combine(AppContext.BaseDirectory, ServerFileName);

    // Uygulamanın kullandığı bağlantı cümlesi; ilk çağrıda sunucu aranır
    public static string ConnectionString
    {
        get
        {
            if (_connectionString == null)
            {
                ServerName = FindServer();
                _connectionString = Build(ServerName, DatabaseName);
            }
            return _connectionString;
        }
    }

    // Kullanıcının elle girdiği sunucuyu dener; bağlanırsa onu kullanır ve bir sonraki açılış için dosyaya yazar
    public static bool TryUseServer(string server)
    {
        if (string.IsNullOrWhiteSpace(server) || !CanConnectTo(server))
        {
            return false;
        }
        ServerName = server;
        _connectionString = Build(server, DatabaseName);
        SaveServer(server);
        return true;
    }

    // Sunucu adını server.txt'ye yazar; yazılamazsa (ör. klasör yazmaya kapalı) bağlantı yine çalışır, sadece hatırlanmaz
    private static void SaveServer(string server)
    {
        try
        {
            // [DERS DIŞI] File.ReadAllText/WriteAllText — Neden: elle girilen sunucu adı bir sonraki açılışta tekrar sorulmasın
            File.WriteAllText(ServerFilePath, server);
        }
        catch (Exception)
        {
            // Dosya yazılamadı: bir sonraki açılışta ad tekrar sorulur, uygulama çökmez
        }
    }

    // Önce kaydedilen sunucuyu, sonra aday sunucuları sırayla dener; hiçbiri yoksa nedenini açıklayan hata fırlatır
    private static string FindServer()
    {
        var savedServer = ReadSavedServer();
        if (savedServer != null && CanConnectTo(savedServer))
        {
            return savedServer; // Elle girilen ad, aday listeden önce denenir
        }
        foreach (var server in CandidateServers)
        {
            if (CanConnectTo(server))
            {
                return server;
            }
        }
        throw new InvalidOperationException(
            $"SQL Server'a bağlanılamadı.\nDenenen sunucular: {CandidateServerList}\nSQL Server'ın kurulu ve çalışır durumda olduğundan emin olun.");
    }

    // server.txt varsa içindeki sunucu adını döndürür; dosya yoksa, boşsa veya okunamazsa null
    private static string? ReadSavedServer()
    {
        try
        {
            // [DERS DIŞI] File.ReadAllText/WriteAllText — Neden: elle girilen sunucu adı bir sonraki açılışta tekrar sorulmasın
            if (!File.Exists(ServerFilePath))
            {
                return null;
            }
            var server = File.ReadAllText(ServerFilePath).Trim();
            return server.Length > 0 ? server : null;
        }
        catch (Exception)
        {
            return null; // Dosya okunamazsa yok say, aday listeye geç
        }
    }

    // Verilen sunucunun master veritabanına bağlanmayı dener; FindServer ve TryUseServer ortak kullanır (kod tekrarı yok)
    private static bool CanConnectTo(string server)
    {
        try
        {
            using var context = new AppDbContext(Build(server, MasterDatabase));
            return context.Database.CanConnect(); // [DERS DIŞI] Database.CanConnect() — Neden: uygulamanın açılacağı bilgisayardaki SQL Server kurulumu bilinmiyor; doğru sunucuyu bulmak için
        }
        catch (Exception)
        {
            return false; // Sunucu yoksa veya ad hatalıysa bağlanılamadı say
        }
    }

    // Bağlantı cümlesini üretir. Trusted_Connection: Windows kullanıcısıyla giriş (şifre yok);
    // TrustServerCertificate: yerel sunucunun sertifikası doğrulanamadığında bağlantı reddedilmesin
    private static string Build(string server, string database)
        => $"Server={server};Database={database};Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout={ConnectTimeoutSeconds}";
}
