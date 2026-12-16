// Mümin Yılmazer — Ortak Çekirdek

using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Data;

// Veritabanını oluşturur ve ilk açılışta resimli örnek veriyle doldurur (static sınıf: 9_Sınıf_Türleri)
public static class DbSeeder
{
    private const string ImageFolder = @"Resources\Rooms"; // exe'nin yanındaki klasör; mutlak yol yok

    // Tüm özellik adları (dizi kullanımı); Suit odalar hepsine sahip
    private static readonly string[] AmenityNames =
        { "Klima", "Wi-Fi", "Minibar", "Balkon", "Kasa", "Jakuzi", "Deniz Manzarası", "Çalışma Masası" };

    // Veritabanı yoksa oluşturur; tablolar boşsa örnek veriyle doldurur
    public static void Initialize()
    {
        using var context = new AppDbContext();
        context.Database.EnsureCreated(); // Migration yok: tablolar modelden doğrudan oluşur
        if (!context.RoomTypes.Any())     // Seed yarıda kalmışsa bir sonraki açılışta tekrar dener
        {
            Seed(context);
        }
    }

    // Nesneleri Id yazmadan, birbirine referansla bağlar; FK'leri EF Core doldurur.
    // Tek SaveChanges tek işlemdir: ya hepsi yazılır ya hiçbiri
    private static void Seed(AppDbContext context)
    {
        var roomTypes = CreateRoomTypes();
        var amenities = CreateAmenities();
        var rooms = CreateRooms(roomTypes, amenities);
        var guests = CreateGuests();
        var reservations = CreateReservations(guests, rooms);
        var services = CreateServices();
        AddServiceLines(reservations, services);
        var invoices = CreateInvoices(reservations);

        context.RoomTypes.AddRange(roomTypes); // AddRange: Add'in liste alan hali
        context.Amenities.AddRange(amenities);
        context.Rooms.AddRange(rooms);
        context.Guests.AddRange(guests);
        context.Reservations.AddRange(reservations); // Hizmet satırları rezervasyonun koleksiyonuyla birlikte eklenir
        context.Services.AddRange(services);
        context.Invoices.AddRange(invoices);
        context.SaveChanges();
    }

    // 4 oda tipi; her kategori farklı fiyat kuralını gösterir
    private static List<RoomType> CreateRoomTypes()
    {
        return new List<RoomType>
        {
            new() { Name = "Standart Oda", Category = RoomCategory.Standard, BasePrice = 1500m, MaxGuests = 2, Description = "Şehir manzaralı, çift kişilik oda" },
            new() { Name = "Aile Odası", Category = RoomCategory.Family, BasePrice = 2200m, MaxGuests = 5, Description = "Geniş aileler için ek yataklı oda" },
            new() { Name = "Deluxe Oda", Category = RoomCategory.Deluxe, BasePrice = 2800m, MaxGuests = 3, Description = "Balkonlu, geniş ve konforlu oda" },
            new() { Name = "Suit", Category = RoomCategory.Suite, BasePrice = 5000m, MaxGuests = 4, Description = "Salonlu, jakuzili lüks süit" }
        };
    }

    // 8 özellik; adlar AmenityNames dizisinden gelir
    private static List<Amenity> CreateAmenities()
    {
        var amenities = new List<Amenity>();
        foreach (var name in AmenityNames)
        {
            amenities.Add(new Amenity { Name = name });
        }
        return amenities;
    }

    // 10 oda, hepsi resimli; oda tipi kategoriye göre bulunur
    private static List<Room> CreateRooms(List<RoomType> roomTypes, List<Amenity> amenities)
    {
        var standard = roomTypes.First(roomType => roomType.Category == RoomCategory.Standard);
        var family = roomTypes.First(roomType => roomType.Category == RoomCategory.Family);
        var deluxe = roomTypes.First(roomType => roomType.Category == RoomCategory.Deluxe);
        var suite = roomTypes.First(roomType => roomType.Category == RoomCategory.Suite);
        return new List<Room>
        {
            CreateRoom("101", 1, standard, "room_01_standard.jpg", RoomStatus.Available, amenities),
            CreateRoom("102", 1, standard, "room_02_standard.jpg", RoomStatus.Occupied, amenities),
            CreateRoom("103", 1, standard, "room_03_standard.jpg", RoomStatus.Available, amenities),
            CreateRoom("104", 1, standard, "room_04_standard.jpg", RoomStatus.Cleaning, amenities),
            CreateRoom("201", 2, family, "room_05_family.jpg", RoomStatus.Available, amenities),
            CreateRoom("202", 2, deluxe, "room_06_deluxe.jpg", RoomStatus.Available, amenities),
            CreateRoom("203", 2, deluxe, "room_07_deluxe.jpg", RoomStatus.Available, amenities),
            CreateRoom("204", 2, deluxe, "room_08_deluxe.jpg", RoomStatus.Maintenance, amenities),
            CreateRoom("301", 3, suite, "room_09_suite.jpg", RoomStatus.Occupied, amenities),
            CreateRoom("302", 3, suite, "room_10_suite.jpg", RoomStatus.Available, amenities)
        };
    }

    // Tek oda: fotoğrafı yükler, özelliklerini kategoriye göre bağlar (N:M)
    private static Room CreateRoom(string roomNumber, int floor, RoomType roomType, string imageFileName, RoomStatus status, List<Amenity> amenities)
    {
        return new Room
        {
            RoomNumber = roomNumber,
            Floor = floor,
            Status = status,
            RoomType = roomType,
            Image = LoadImage(imageFileName),
            Amenities = GetAmenitiesFor(roomType.Category, amenities)
        };
    }

    // Kategoriye göre özellik adlarını seçer, sonra o adlara sahip nesneleri döndürür
    private static List<Amenity> GetAmenitiesFor(RoomCategory category, List<Amenity> amenities)
    {
        string[] names = category switch
        {
            RoomCategory.Standard => new[] { "Klima", "Wi-Fi", "Çalışma Masası" },
            RoomCategory.Family => new[] { "Klima", "Wi-Fi", "Minibar", "Balkon" },
            RoomCategory.Deluxe => new[] { "Klima", "Wi-Fi", "Minibar", "Balkon", "Kasa" },
            RoomCategory.Suite => AmenityNames, // Hepsi
            _ => throw new ArgumentException(RoomPriceCalculator.CategoryNotSelectedMessage, nameof(category))
        };
        return amenities.Where(amenity => names.Contains(amenity.Name)).ToList();
    }

    // Fotoğrafı exe'nin yanındaki klasörden okur; dosya yoksa null döner (oda resimsiz eklenir, uygulama çökmez)
    private static byte[]? LoadImage(string fileName)
    {
        // [DERS DIŞI] Path.Combine / AppContext.BaseDirectory — Neden: proje her bilgisayarda çalışsın; fotoğraflar exe'nin klasöründen bulunur, mutlak yol yazılmaz
        string path = Path.Combine(AppContext.BaseDirectory, ImageFolder, fileName);
        if (!File.Exists(path))
        {
            return null;
        }
        return File.ReadAllBytes(path); // [DERS DIŞI] File.ReadAllBytes — Neden: resim şartı; fotoğraf veritabanına byte[] olarak yazılır
    }

    // 6 misafir; kimlik numaraları uydurmadır. E-posta ve doğum tarihi opsiyonel olduğu için bazıları boş
    private static List<Guest> CreateGuests()
    {
        return new List<Guest>
        {
            new() { FirstName = "Ayşe", LastName = "Yılmaz", IdentityNumber = "10000000001", Phone = "05321112233",
                    Email = "ayse.yilmaz@example.com", BirthDate = new DateTime(1990, 4, 12) },
            new() { FirstName = "Mehmet", LastName = "Kaya", IdentityNumber = "10000000002", Phone = "05332223344",
                    Email = "mehmet.kaya@example.com", BirthDate = new DateTime(1985, 9, 3) },
            new() { FirstName = "Zeynep", LastName = "Demir", IdentityNumber = "10000000003", Phone = "05343334455",
                    Email = "zeynep.demir@example.com", BirthDate = new DateTime(1993, 1, 27) },
            new() { FirstName = "Can", LastName = "Öztürk", IdentityNumber = "10000000004", Phone = "05354445566",
                    BirthDate = new DateTime(1978, 11, 15) },
            new() { FirstName = "Elif", LastName = "Şahin", IdentityNumber = "10000000005", Phone = "05365556677",
                    Email = "elif.sahin@example.com" },
            new() { FirstName = "Burak", LastName = "Arslan", IdentityNumber = "10000000006", Phone = "05376667788" }
        };
    }

    // 8 rezervasyon; tarihler bugüne göre verilir, böylece geçmiş/bugün/gelecek durumları her zaman anlamlı görünür
    private static List<Reservation> CreateReservations(List<Guest> guests, List<Room> rooms)
    {
        return new List<Reservation>
        {
            CreateReservation(guests[0], FindRoom(rooms, "101"), -20, 3, 2, ReservationStatus.CheckedOut), // 1: Ayşe
            CreateReservation(guests[1], FindRoom(rooms, "202"), -12, 4, 2, ReservationStatus.CheckedOut), // 2: Mehmet
            CreateReservation(guests[2], FindRoom(rooms, "201"), -6, 3, 4, ReservationStatus.CheckedOut),  // 3: Zeynep
            CreateReservation(guests[3], FindRoom(rooms, "301"), -2, 4, 2, ReservationStatus.CheckedIn),   // 4: Can
            CreateReservation(guests[4], FindRoom(rooms, "102"), -1, 4, 1, ReservationStatus.CheckedIn),   // 5: Elif
            CreateReservation(guests[0], FindRoom(rooms, "302"), 5, 7, 2, ReservationStatus.Confirmed),    // 6: Ayşe (7 gece → Suit indirimi)
            CreateReservation(guests[5], FindRoom(rooms, "203"), 10, 3, 3, ReservationStatus.Pending),     // 7: Burak
            CreateReservation(guests[1], FindRoom(rooms, "103"), 3, 2, 2, ReservationStatus.Cancelled)     // 8: Mehmet
        };
    }

    // Oda numarasına göre odayı bulur
    private static Room FindRoom(List<Room> rooms, string roomNumber)
        => rooms.First(room => room.RoomNumber == roomNumber);

    // Tek rezervasyon: giriş bugünden startOffset gün sonra, çıkış giriş + gece sayısı
    private static Reservation CreateReservation(Guest guest, Room room, int startOffset, int nights, int guestCount, ReservationStatus status)
    {
        var checkInDate = DateTime.Today.AddDays(startOffset);
        return new Reservation
        {
            Guest = guest,
            Room = room,
            CheckInDate = checkInDate,
            CheckOutDate = checkInDate.AddDays(nights),
            GuestCount = guestCount,
            Status = status
        };
    }

    // 6 hizmet; Şehir Turu pasif hizmet örneğidir
    private static List<Service> CreateServices()
    {
        return new List<Service>
        {
            new() { Name = "Açık Büfe Kahvaltı", Category = ServiceCategory.Food, UnitPrice = 350m },
            new() { Name = "Akşam Yemeği", Category = ServiceCategory.Food, UnitPrice = 650m },
            new() { Name = "Spa Masajı", Category = ServiceCategory.Spa, UnitPrice = 1200m },
            new() { Name = "Havalimanı Transferi", Category = ServiceCategory.Transport, UnitPrice = 900m },
            new() { Name = "Çamaşırhane", Category = ServiceCategory.Other, UnitPrice = 250m },
            new() { Name = "Şehir Turu", Category = ServiceCategory.Other, UnitPrice = 750m, IsActive = false }
        };
    }

    // İlk 5 rezervasyona toplam 12 hizmet satırı ekler (sıra CreateServices ile aynı)
    private static void AddServiceLines(List<Reservation> reservations, List<Service> services)
    {
        var breakfast = services[0];
        var dinner = services[1];
        var spa = services[2];
        var transfer = services[3];
        var laundry = services[4];

        AddServiceLine(reservations[0], breakfast, 4);
        AddServiceLine(reservations[0], transfer, 1);
        AddServiceLine(reservations[1], breakfast, 8);
        AddServiceLine(reservations[1], spa, 2);
        AddServiceLine(reservations[1], dinner, 2);
        AddServiceLine(reservations[2], breakfast, 12);
        AddServiceLine(reservations[2], dinner, 4);
        AddServiceLine(reservations[2], laundry, 1);
        AddServiceLine(reservations[3], spa, 2);
        AddServiceLine(reservations[3], transfer, 1);
        AddServiceLine(reservations[3], dinner, 2);
        AddServiceLine(reservations[4], breakfast, 2);
    }

    // Tek hizmet satırı; birim fiyat satış anındaki fiyattır
    private static void AddServiceLine(Reservation reservation, Service service, int quantity)
    {
        reservation.ReservationServices.Add(new ReservationService
        {
            Reservation = reservation,
            Service = service,
            Quantity = quantity,
            UnitPrice = service.UnitPrice,
            ServiceDate = reservation.CheckInDate
        });
    }

    // Çıkış yapmış 3 rezervasyonun faturası; üçüncüsü ödenmemiş örneğidir
    private static List<Invoice> CreateInvoices(List<Reservation> reservations)
    {
        return new List<Invoice>
        {
            CreateInvoice(reservations[0], 1, PaymentMethod.Cash, true),
            CreateInvoice(reservations[1], 2, PaymentMethod.CreditCard, true),
            CreateInvoice(reservations[2], 3, PaymentMethod.BankTransfer, false)
        };
    }

    // Tek fatura; tutarlar elle yazılmaz, InvoiceCalculator ile hesaplanır (InvoiceManager da aynı hesabı kullanır).
    // Seed, Services katmanını kullanır; katman kuralının bilinçli istisnası — elle yazılmış tutar kural değişince yanlış kalırdı
    private static Invoice CreateInvoice(Reservation reservation, int sequence, PaymentMethod paymentMethod, bool isPaid)
    {
        var issueDate = reservation.CheckOutDate;
        var invoice = new Invoice
        {
            Reservation = reservation,
            InvoiceNumber = InvoiceCalculator.FormatNumber(issueDate.Year, sequence),
            IssueDate = issueDate,
            PaymentMethod = paymentMethod,
            IsPaid = isPaid
        };
        InvoiceCalculator.FillTotals(invoice, reservation); // Oda, hizmet, KDV, genel toplam
        return invoice;
    }
}
