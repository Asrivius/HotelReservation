// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Data;
using HotelReservation.Helpers;
using HotelReservation.Interfaces;
using HotelReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Repositories;

// Rapor sorguları (8_JOIN). Bir rapor birden çok tabloyu birleştirdiği için Repository<T>'den türemez.
// JOIN'ler Include ile değil, slayttaki SQL'e benzeyen sorgu sözdizimiyle (from ... join ... on ... equals) yazılır.
// async neden sadece burada: en uzun sürebilecek sorgular raporlardır; ToListAsync beklenirken pencere donmaz (çok gözlü ocak örneği)
public class ReportRepository : IReportRepository
{
    // R1 — LEFT JOIN: rezervasyonu olmayan oda da 0 ile listelenir. SQL karşılığı:
    // SELECT o.RoomNumber, t.Name, COUNT(r.Id) AS ReservationCount,
    //        ISNULL(SUM(DATEDIFF(DAY, r.CheckInDate, r.CheckOutDate)), 0) AS TotalNights,
    //        ISNULL(SUM(f.RoomTotal), 0) AS RoomTotal, ISNULL(SUM(f.GrandTotal), 0) AS GrandTotal
    // FROM Rooms AS o
    // INNER JOIN RoomTypes AS t ON o.RoomTypeId = t.Id
    // LEFT JOIN Reservations AS r ON o.Id = r.RoomId AND r.Status <> 5
    //      AND r.CheckInDate >= @start AND r.CheckInDate < DATEADD(DAY, 1, @end)
    // LEFT JOIN Invoices AS f ON r.Id = f.ReservationId
    // WHERE @roomTypeId = 0 OR o.RoomTypeId = @roomTypeId
    // GROUP BY o.RoomNumber, t.Name
    // ORDER BY LEN(o.RoomNumber), o.RoomNumber;
    public async Task<List<RoomRevenueReportItem>> GetRoomRevenueAsync(DateTime start, DateTime end, int roomTypeId)
    {
        using var context = new AppDbContext();
        var rows = await QueryRoomRevenueRowsAsync(context, start, end, roomTypeId);
        return (from row in rows // Gece hesabı SQL'e çevrilemediği için gruplama bellekte
                group row by new { row.RoomNumber, row.RoomTypeName } into roomGroup
                select new RoomRevenueReportItem
                {
                    RoomNumber = roomGroup.Key.RoomNumber,
                    RoomTypeName = roomGroup.Key.RoomTypeName,
                    ReservationCount = roomGroup.Count(row => row.ReservationId != null), // Eşleşmeyen satır sayılmaz
                    TotalNights = roomGroup.Sum(row => GetNights(row.CheckIn, row.CheckOut)),
                    RoomTotal = roomGroup.Sum(row => row.RoomTotal ?? 0m),
                    GrandTotal = roomGroup.Sum(row => row.GrandTotal ?? 0m)
                }).ToList();
    }

    // R1'in JOIN kısmı: oda + oda tipi + rezervasyon + fatura, gruplanmamış satırlar olarak gelir.
    // Anonim tip metottan dışarı çıkamadığı için ara sonuç RoomRevenueRow sınıfına yazılır
    private static async Task<List<RoomRevenueRow>> QueryRoomRevenueRowsAsync(AppDbContext context, DateTime start, DateTime end, int roomTypeId)
    {
        var reservations = FilterReservations(context, start, end); // Süzme JOIN'den önce (nedeni FilterReservations üstünde)
        return await (from room in FilterRooms(context, roomTypeId)
                      join roomType in context.RoomTypes on room.RoomTypeId equals roomType.Id // INNER JOIN
                      join reservation in reservations on room.Id equals reservation.RoomId into reservationMatches
                      from reservation in reservationMatches.DefaultIfEmpty()                  // LEFT JOIN: eşleşme yoksa null
                      join invoice in context.Invoices on reservation!.Id equals invoice.ReservationId into invoiceMatches
                      from invoice in invoiceMatches.DefaultIfEmpty()                          // LEFT JOIN
                      orderby room.RoomNumber.Length, room.RoomNumber // Odalar listesiyle aynı sıra: önce uzunluk, sonra numara
                      select new RoomRevenueRow
                      {
                          RoomNumber = room.RoomNumber,
                          RoomTypeName = roomType.Name,
                          ReservationId = (int?)reservation!.Id, // Eşleşmeyen tarafın alanları null gelir
                          CheckIn = (DateTime?)reservation.CheckInDate,
                          CheckOut = (DateTime?)reservation.CheckOutDate,
                          RoomTotal = (decimal?)invoice!.RoomTotal,
                          GrandTotal = (decimal?)invoice.GrandTotal
                      }).ToListAsync();
    }

    // R2 — INNER JOIN (3 tablo): sadece faturası olan misafirler gelir. SQL karşılığı:
    // SELECT g.FirstName + ' ' + g.LastName AS GuestName, g.Phone, COUNT(*) AS InvoiceCount, SUM(f.GrandTotal) AS GrandTotal,
    //        SUM(CASE WHEN f.IsPaid = 1 THEN f.GrandTotal ELSE 0 END) AS PaidTotal,
    //        SUM(CASE WHEN f.IsPaid = 0 THEN f.GrandTotal ELSE 0 END) AS UnpaidTotal
    // FROM Invoices AS f
    // INNER JOIN Reservations AS r ON f.ReservationId = r.Id
    // INNER JOIN Guests AS g ON r.GuestId = g.Id
    // WHERE f.IssueDate >= @start AND f.IssueDate < DATEADD(DAY, 1, @end)
    // GROUP BY g.Id, g.FirstName, g.LastName, g.Phone
    // ORDER BY SUM(f.GrandTotal) DESC;
    public async Task<List<GuestSpendingReportItem>> GetGuestSpendingAsync(DateTime start, DateTime end)
    {
        using var context = new AppDbContext();
        var query = from invoice in FilterInvoices(context, start, end, null)
                    join reservation in context.Reservations on invoice.ReservationId equals reservation.Id
                    join guest in context.Guests on reservation.GuestId equals guest.Id
                    group invoice by new { guest.Id, guest.FirstName, guest.LastName, guest.Phone } into guestGroup // Adaş misafirler karışmasın diye Id de var
                    orderby guestGroup.Sum(invoice => invoice.GrandTotal) descending
                    select new GuestSpendingReportItem
                    {
                        GuestName = guestGroup.Key.FirstName + " " + guestGroup.Key.LastName,
                        Phone = guestGroup.Key.Phone,
                        InvoiceCount = guestGroup.Count(),
                        GrandTotal = guestGroup.Sum(invoice => invoice.GrandTotal),
                        PaidTotal = guestGroup.Sum(invoice => invoice.IsPaid ? invoice.GrandTotal : 0m),
                        UnpaidTotal = guestGroup.Sum(invoice => invoice.IsPaid ? 0m : invoice.GrandTotal)
                    };
        return await query.ToListAsync(); // Gruplama da veritabanında yapılır
    }

    // R3 — LEFT JOIN: hiç satılmamış hizmet de 0 ile listelenir. SQL karşılığı:
    // SELECT h.Name, h.Category, h.IsActive, ISNULL(SUM(s.Quantity), 0) AS Quantity,
    //        ISNULL(SUM(s.Quantity * s.UnitPrice), 0) AS Revenue
    // FROM Services AS h
    // LEFT JOIN (SELECT rs.ServiceId, rs.Quantity, rs.UnitPrice
    //            FROM ReservationServices AS rs
    //            INNER JOIN Reservations AS r ON rs.ReservationId = r.Id
    //            WHERE r.Status <> 5 AND rs.ServiceDate >= @start AND rs.ServiceDate < DATEADD(DAY, 1, @end)) AS s
    //      ON h.Id = s.ServiceId
    // WHERE @category = 0 OR h.Category = @category
    // GROUP BY h.Id, h.Name, h.Category, h.IsActive
    // ORDER BY Revenue DESC;
    public async Task<List<ServiceSalesReportItem>> GetServiceSalesAsync(DateTime start, DateTime end, ServiceCategory category)
    {
        using var context = new AppDbContext();
        var soldLines = FilterServiceLines(context, start, end); // Süzme JOIN'den önce (nedeni FilterReservations üstünde)
        var rows = await (from service in FilterServices(context, category)
                          join line in soldLines on service.Id equals line.ServiceId into lineMatches
                          from line in lineMatches.DefaultIfEmpty() // LEFT JOIN: hizmet hiç satılmadıysa line null olur
                          select new // Anonim tip: satılmayan hizmette adet ve tutar null gelir
                          {
                              Service = service,
                              Quantity = (int?)line!.Quantity,
                              LineTotal = (decimal?)(line.Quantity * line.UnitPrice) // Satış anındaki fiyat
                          }).ToListAsync();
        var items = from row in rows
                    group row by new { row.Service.Id, row.Service.Name, row.Service.Category, row.Service.IsActive } into serviceGroup
                    select new ServiceSalesReportItem
                    {
                        ServiceName = serviceGroup.Key.Name,
                        CategoryText = serviceGroup.Key.Category.ToDisplayText(),
                        ActiveText = serviceGroup.Key.IsActive.ToActiveText(),
                        Quantity = serviceGroup.Sum(row => row.Quantity ?? 0),
                        Revenue = serviceGroup.Sum(row => row.LineTotal ?? 0m)
                    };
        return items.OrderByDescending(item => item.Revenue).ToList();
    }

    // R4 — INNER JOIN (4 tablo): faturanın misafiri ve odası rezervasyon üzerinden bulunur. SQL karşılığı:
    // SELECT f.InvoiceNumber, f.IssueDate, g.FirstName + ' ' + g.LastName AS GuestName, o.RoomNumber,
    //        f.RoomTotal, f.ServiceTotal, f.VatAmount, f.GrandTotal, f.PaymentMethod, f.IsPaid
    // FROM Invoices AS f
    // INNER JOIN Reservations AS r ON f.ReservationId = r.Id
    // INNER JOIN Guests AS g ON r.GuestId = g.Id
    // INNER JOIN Rooms AS o ON r.RoomId = o.Id
    // WHERE f.IssueDate >= @start AND f.IssueDate < DATEADD(DAY, 1, @end)
    //   AND (@isPaid IS NULL OR f.IsPaid = @isPaid)
    // ORDER BY f.IssueDate DESC, f.InvoiceNumber DESC;
    public async Task<List<InvoiceListItem>> GetInvoicesAsync(DateTime start, DateTime end, bool? isPaid)
    {
        using var context = new AppDbContext();
        var query = from invoice in FilterInvoices(context, start, end, isPaid)
                    join reservation in context.Reservations on invoice.ReservationId equals reservation.Id
                    join guest in context.Guests on reservation.GuestId equals guest.Id
                    join room in context.Rooms on reservation.RoomId equals room.Id
                    orderby invoice.IssueDate descending, invoice.InvoiceNumber descending // Aynı gün kesilenlerde son numara üstte
                    select new InvoiceListItem
                    {
                        Id = invoice.Id,
                        InvoiceNumber = invoice.InvoiceNumber,
                        GuestName = guest.FirstName + " " + guest.LastName, // FullName [NotMapped] olduğu için SQL'e çevrilemez
                        RoomNumber = room.RoomNumber,
                        IssueDate = invoice.IssueDate,
                        RoomTotal = invoice.RoomTotal,
                        ServiceTotal = invoice.ServiceTotal,
                        VatAmount = invoice.VatAmount,
                        GrandTotal = invoice.GrandTotal,
                        PaymentText = invoice.PaymentMethod.ToDisplayText(), // Satırlar geldikten sonra bellekte çalışır
                        IsPaid = invoice.IsPaid,
                        PaidText = invoice.IsPaid.ToPaymentStatusText()
                    };
        return await query.ToListAsync();
    }

    // R5 — CROSS JOIN: her gün × her oda. Slayttaki "CROSS JOIN takvim/matris oluşturmada kullanılır" cümlesinin uygulaması.
    // Günler tablo olmadığı için JOIN bellekte yapılır; SQL'de günler VALUES listesiyle verilebilir. SQL karşılığı:
    // SELECT d.DayDate, COUNT(DISTINCT r.RoomId) AS OccupiedRooms, COUNT(DISTINCT o.Id) AS TotalRooms
    // FROM (VALUES (CAST(@start AS DATE)), (DATEADD(DAY, 1, CAST(@start AS DATE)))) AS d(DayDate)
    // CROSS JOIN Rooms AS o
    // LEFT JOIN Reservations AS r ON o.Id = r.RoomId AND r.Status <> 5
    //      AND r.CheckInDate <= d.DayDate
    //      AND (d.DayDate < r.CheckOutDate
    //           OR (r.Status = 3 AND r.CheckOutDate < CAST(GETDATE() AS DATE) AND d.DayDate <= CAST(GETDATE() AS DATE)))
    //      AND (r.Status <> 4 OR d.DayDate < CAST(GETDATE() AS DATE))
    // GROUP BY d.DayDate
    // ORDER BY d.DayDate;
    // DISTINCT: erken çıkılan oda aynı güne yeniden satıldıysa o gün iki rezervasyon eşleşir, oda yine bir kez sayılır.
    // İki sorgu sırayla beklenir: aynı context aynı anda iki sorgu çalıştıramaz
    public async Task<List<OccupancyReportItem>> GetOccupancyAsync(DateTime start, int dayCount)
    {
        using var context = new AppDbContext();
        var days = CreateDays(start, dayCount);
        var roomIds = await context.Rooms.Select(room => room.Id).ToListAsync(); // Sadece Id: oda fotoğrafları boşuna okunmasın
        var reservations = await GetActiveReservationsAsync(context, start, dayCount);
        var rows = from day in days
                   from roomId in roomIds // İki from art arda = CROSS JOIN
                   select new { Day = day, IsOccupied = IsRoomOccupied(reservations, roomId, day) };
        return (from row in rows
                group row by row.Day into dayGroup
                let occupiedRooms = dayGroup.Count(row => row.IsOccupied)
                let totalRooms = dayGroup.Count() // Bakımdaki odalar da toplam odaya dahildir
                select new OccupancyReportItem
                {
                    Date = dayGroup.Key,
                    DayName = dayGroup.Key.ToString("dddd"), // Ör. "Cuma" (tr-TR kültürü)
                    OccupiedRooms = occupiedRooms,
                    TotalRooms = totalRooms,
                    OccupancyRate = (decimal)occupiedRooms / totalRooms // decimal dönüşümü olmazsa tam sayı bölmesi 0 verir
                }).ToList();
    }

    // Girişi aralıkta olan, iptal edilmemiş rezervasyonların sorgusu (henüz çalışmaz, LEFT JOIN'e verilir).
    // Koşul JOIN'den sonra where ile yazılsaydı rezervasyonu olmayan odalar düşer, LEFT JOIN INNER JOIN gibi davranırdı
    // (SQL'deki "koşul ON'a mı WHERE'e mi yazılmalı" farkı)
    private static IQueryable<Reservation> FilterReservations(AppDbContext context, DateTime start, DateTime end)
    {
        var firstDay = start.Date;
        var dayAfterEnd = end.Date.AddDays(1); // Bitiş günü dahil: ertesi günün başlangıcından küçük olanlar
        return context.Reservations
            .AsNoTracking()
            .Where(reservation => reservation.Status != ReservationStatus.Cancelled
                && reservation.CheckInDate >= firstDay && reservation.CheckInDate < dayAfterEnd);
    }

    // Odaların sorgusu; roomTypeId 0 ise tüm tipler
    private static IQueryable<Room> FilterRooms(AppDbContext context, int roomTypeId)
    {
        IQueryable<Room> query = context.Rooms.AsNoTracking();
        if (roomTypeId != 0)
        {
            query = query.Where(room => room.RoomTypeId == roomTypeId);
        }
        return query;
    }

    // Kesildiği tarih aralıkta olan faturaların sorgusu; isPaid null değilse ödeme durumuna göre de süzer
    private static IQueryable<Invoice> FilterInvoices(AppDbContext context, DateTime start, DateTime end, bool? isPaid)
    {
        var firstDay = start.Date;
        var dayAfterEnd = end.Date.AddDays(1); // Bitiş günü dahil
        var query = context.Invoices
            .AsNoTracking()
            .Where(invoice => invoice.IssueDate >= firstDay && invoice.IssueDate < dayAfterEnd);
        if (isPaid != null)
        {
            query = query.Where(invoice => invoice.IsPaid == isPaid);
        }
        return query;
    }

    // Hizmetlerin sorgusu (pasifler dahil); category None ise tüm kategoriler
    private static IQueryable<Service> FilterServices(AppDbContext context, ServiceCategory category)
    {
        IQueryable<Service> query = context.Services.AsNoTracking();
        if (category != ServiceCategory.None)
        {
            query = query.Where(service => service.Category == category);
        }
        return query;
    }

    // Aralıkta satılan hizmet satırlarının sorgusu; iptal edilen rezervasyonların satırları INNER JOIN ile elenir
    private static IQueryable<ReservationService> FilterServiceLines(AppDbContext context, DateTime start, DateTime end)
    {
        var firstDay = start.Date;
        var dayAfterEnd = end.Date.AddDays(1); // Bitiş günü dahil
        return from line in context.ReservationServices.AsNoTracking()
               join reservation in context.Reservations on line.ReservationId equals reservation.Id
               where reservation.Status != ReservationStatus.Cancelled
                   && line.ServiceDate >= firstDay && line.ServiceDate < dayAfterEnd
               select line;
    }

    // Doluluk raporunun günleri: başlangıçtan itibaren dayCount gün
    private static List<DateTime> CreateDays(DateTime start, int dayCount)
    {
        var days = new List<DateTime>();
        for (int i = 0; i < dayCount; i++)
        {
            days.Add(start.Date.AddDays(i));
        }
        return days;
    }

    // Rapor günlerinden en az birine değen, iptal edilmemiş rezervasyonlar.
    // Konaklıyor olanlar çıkış tarihi geçse de gelir: misafir hâlâ odada
    private static async Task<List<Reservation>> GetActiveReservationsAsync(AppDbContext context, DateTime start, int dayCount)
    {
        var firstDay = start.Date;
        var dayAfterEnd = firstDay.AddDays(dayCount);
        return await context.Reservations
            .AsNoTracking()
            .Where(reservation => reservation.Status != ReservationStatus.Cancelled
                && reservation.CheckInDate < dayAfterEnd
                && (reservation.CheckOutDate > firstDay || reservation.Status == ReservationStatus.CheckedIn))
            .ToListAsync();
    }

    // Oda o gün dolu mu? Çıkış günü dolu sayılmaz (DateRange.Overlaps ile aynı mantık).
    // Çıkış yapmış misafir bugün ve sonrası için odayı tutmaz (erken çıkış); geçmiş günler dolu kalır.
    // Çıkış tarihi geçtiği hâlde Konaklıyor olan misafir (IsOverdue) odayı bugün dahil doldurur
    private static bool IsRoomOccupied(List<Reservation> reservations, int roomId, DateTime day)
    {
        return reservations.Any(reservation => reservation.RoomId == roomId
            && reservation.CheckInDate <= day
            && (day < reservation.CheckOutDate || (reservation.IsOverdue && day <= DateTime.Today))
            && (reservation.Status != ReservationStatus.CheckedOut || day < DateTime.Today));
    }

    // Gece sayısı; LEFT JOIN'de rezervasyon eşleşmediyse tarihler null gelir ve 0 sayılır
    private static int GetNights(DateTime? checkIn, DateTime? checkOut)
    {
        if (checkIn == null || checkOut == null)
        {
            return 0;
        }
        return new DateRange(checkIn.Value, checkOut.Value).Nights;
    }
}
