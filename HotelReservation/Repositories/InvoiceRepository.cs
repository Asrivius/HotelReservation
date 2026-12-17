// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Data;
using HotelReservation.Helpers;
using HotelReservation.Interfaces;
using HotelReservation.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Repositories;

// Fatura tablosu: ortak CRUD Repository<Invoice>'tan, özel sorgular kendi arayüzünden
public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
{
    // Faturalar grid'inin satırları, en yeni fatura üstte. Select sadece gereken sütunları çeker (oda fotoğrafı okunmaz);
    // misafir ve odaya 1:1 ilişkideki rezervasyondan ulaşılır. Entity dönmediği için Include ve AsNoTracking gerekmez
    public List<InvoiceListItem> Search(bool onlyUnpaid)
    {
        using var context = new AppDbContext();
        return FilterInvoices(context, onlyUnpaid)
            .OrderByDescending(invoice => invoice.IssueDate)
            .ThenByDescending(invoice => invoice.InvoiceNumber) // Aynı gün kesilenlerde son numara üstte
            .Select(invoice => new InvoiceListItem
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                GuestName = invoice.Reservation.Guest.FirstName + " " + invoice.Reservation.Guest.LastName,
                RoomNumber = invoice.Reservation.Room.RoomNumber,
                IssueDate = invoice.IssueDate,
                RoomTotal = invoice.RoomTotal,
                ServiceTotal = invoice.ServiceTotal,
                VatAmount = invoice.VatAmount,
                GrandTotal = invoice.GrandTotal,
                PaymentText = invoice.PaymentMethod.ToDisplayText(), // Satırlar geldikten sonra bellekte çalışır
                IsPaid = invoice.IsPaid,
                PaidText = invoice.IsPaid.ToPaymentStatusText()
            })
            .ToList(); // Sorgu burada çalışır
    }

    // Ödenmemiş filtresi sorguya sonradan eklenir; IQueryable olduğu için ToList'e kadar veritabanına gitmez
    private static IQueryable<Invoice> FilterInvoices(AppDbContext context, bool onlyUnpaid)
    {
        IQueryable<Invoice> query = context.Invoices;
        if (onlyUnpaid)
        {
            query = query.Where(invoice => !invoice.IsPaid);
        }
        return query;
    }

    // Rezervasyonun faturası (1:1); kesilmemişse null
    public Invoice? GetByReservationId(int reservationId)
    {
        using var context = new AppDbContext();
        return context.Invoices
            .AsNoTracking()
            .FirstOrDefault(invoice => invoice.ReservationId == reservationId);
    }

    // "INV-2026-0003" gibi numaralar sıfırla doldurulduğu için metin sıralaması sayı sıralamasıyla aynıdır
    public int GetLastSequence(int year)
    {
        using var context = new AppDbContext();
        string prefix = $"{Invoice.NumberPrefix}-{year}-";
        string? lastNumber = context.Invoices
            .Where(invoice => invoice.InvoiceNumber.StartsWith(prefix))
            .OrderByDescending(invoice => invoice.InvoiceNumber)
            .Select(invoice => invoice.InvoiceNumber)
            .FirstOrDefault();
        if (lastNumber == null)
        {
            return 0; // O yıl henüz fatura kesilmemiş
        }
        return int.Parse(lastNumber.Substring(prefix.Length)); // Önekten sonraki kısım sıra numarasıdır
    }
}
