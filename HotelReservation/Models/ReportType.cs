// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Models;

// Rapor ekranında hangi sekmenin açılacağını belirtir
public enum ReportType : byte
{
    None = 0,          // Seçilmedi
    RoomRevenue = 1,   // Oda bazlı gelir
    GuestSpending = 2, // Misafir harcamaları
    ServiceSales = 3,  // Hizmet satışları
    Invoices = 4,      // Faturalar
    Occupancy = 5      // Doluluk
}
