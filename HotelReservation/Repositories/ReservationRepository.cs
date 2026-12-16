// Mümin Yılmazer — Rezervasyon Modülü

using HotelReservation.Data;
using HotelReservation.Helpers;
using HotelReservation.Interfaces;
using HotelReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Repositories;

// Rezervasyon tablosu ve hizmet satırları.
// ReservationService BaseEntity değil → Repository<T>'ye giremez; satır işlemleri burada, rezervasyon üzerinden yapılır
public class ReservationRepository : Repository<Reservation>, IReservationRepository
{
    private const string NoInvoiceText = "Yok"; // Faturası kesilmemiş rezervasyonda grid'de görünen metin

    // Rezervasyonlar grid'inin satırları, en geç girişli üstte. Select sadece gereken sütunları çeker (oda fotoğrafı okunmaz);
    // misafir, oda ve fatura JOIN'lerini EF Core kurar. Entity dönmediği için Include ve AsNoTracking gerekmez
    public List<ReservationListItem> Search(string text, ReservationStatus status)
    {
        using var context = new AppDbContext();
        return FilterReservations(context, text, status)
            .OrderByDescending(reservation => reservation.CheckInDate)
            .Select(reservation => new ReservationListItem
            {
                Id = reservation.Id,
                GuestName = reservation.Guest.FirstName + " " + reservation.Guest.LastName,
                RoomNumber = reservation.Room.RoomNumber,
                RoomTypeName = reservation.Room.RoomType.Name,
                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate,
                Nights = new DateRange(reservation.CheckInDate, reservation.CheckOutDate).Nights, // Struct, satır geldikten sonra bellekte hesaplar
                GuestCount = reservation.GuestCount,
                StatusText = reservation.Status.ToDisplayText(),
                InvoiceText = reservation.Invoice == null ? NoInvoiceText : reservation.Invoice.IsPaid.ToPaymentStatusText(), // 1:1 opsiyonel
                CanInvoice = reservation.Status == ReservationStatus.CheckedOut && reservation.Invoice == null
            })
            .ToList(); // Sorgu burada çalışır
    }

    // Filtre koşulları sorguya adım adım eklenir; IQueryable olduğu için ToList'e kadar veritabanına gitmez
    private static IQueryable<Reservation> FilterReservations(AppDbContext context, string text, ReservationStatus status)
    {
        IQueryable<Reservation> query = context.Reservations;
        if (text.Length > 0)
        {
            query = query.Where(reservation =>
                (reservation.Guest.FirstName + " " + reservation.Guest.LastName).Contains(text)
                || reservation.Room.RoomNumber.Contains(text));
        }
        if (status != ReservationStatus.None)
        {
            query = query.Where(reservation => reservation.Status == status);
        }
        return query;
    }

    // Tek rezervasyon, tüm ayrıntılarıyla (fatura hesabı ve kural kontrolleri için)
    public Reservation? GetWithDetails(int id)
    {
        using var context = new AppDbContext();
        return context.Reservations
            .Include(reservation => reservation.Guest)
            .Include(reservation => reservation.Room)
                .ThenInclude(room => room.RoomType)
            .Include(reservation => reservation.ReservationServices)
                .ThenInclude(line => line.Service)
            .Include(reservation => reservation.Invoice)
            .AsNoTracking()
            .FirstOrDefault(reservation => reservation.Id == id);
    }

    // Odayı tutan diğer rezervasyonlar; güncellenen rezervasyonun kendisi hariç tutulur.
    // İptal ve Çıkış Yaptı odayı tutmaz: misafir erken çıkınca kalan günler yeniden satılabilsin
    public List<Reservation> GetActiveByRoom(int roomId, int excludeReservationId)
    {
        using var context = new AppDbContext();
        return context.Reservations
            .Where(reservation => reservation.RoomId == roomId
                && reservation.Id != excludeReservationId
                && reservation.Status != ReservationStatus.Cancelled
                && reservation.Status != ReservationStatus.CheckedOut)
            .AsNoTracking()
            .ToList();
    }

    // Ek Hizmetler grid'inin satırları; hizmet adı ilişkiden, satır tutarı (adet × birim fiyat) sorgudan gelir
    public List<ServiceLineListItem> GetServiceLineList(int reservationId)
    {
        using var context = new AppDbContext();
        return context.ReservationServices
            .Where(line => line.ReservationId == reservationId)
            .Select(line => new ServiceLineListItem
            {
                ServiceId = line.ServiceId,
                ServiceName = line.Service.Name,
                Quantity = line.Quantity,
                UnitPrice = line.UnitPrice,
                LineTotal = line.Quantity * line.UnitPrice,
                ServiceDate = line.ServiceDate
            })
            .ToList();
    }

    // Find birleşik anahtarda da çalışır: değerler anahtar sırasıyla verilir
    public ReservationService? GetServiceLine(int reservationId, int serviceId)
    {
        using var context = new AppDbContext();
        return context.ReservationServices.Find(reservationId, serviceId);
    }

    // Yeni hizmet satırı ekler
    public void AddServiceLine(ReservationService line)
    {
        using var context = new AppDbContext();
        context.ReservationServices.Add(line);
        context.SaveChanges();
    }

    // Hizmet satırını günceller (satır GetServiceLine ile alınmış olmalı)
    public void UpdateServiceLine(ReservationService line)
    {
        using var context = new AppDbContext();
        context.ReservationServices.Update(line);
        context.SaveChanges();
    }

    // Hizmet satırını bulursa siler
    public void RemoveServiceLine(int reservationId, int serviceId)
    {
        using var context = new AppDbContext();
        var line = context.ReservationServices.Find(reservationId, serviceId);
        if (line != null)
        {
            context.ReservationServices.Remove(line);
            context.SaveChanges();
        }
    }
}
