// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Models;

namespace HotelReservation.Interfaces;

// Fatura tablosuna özel sorgular; ortak CRUD IRepository<Invoice>'tan gelir (arayüz kalıtımı — 11_Interface)
public interface IInvoiceRepository : IRepository<Invoice>
{
    // Grid satırları: faturalar, en yeni üstte; onlyUnpaid true ise sadece ödenmemişler
    List<InvoiceListItem> Search(bool onlyUnpaid);

    // Rezervasyonun faturası; kesilmemişse null
    Invoice? GetByReservationId(int reservationId);

    // Verilen yılın en büyük fatura sıra numarası; o yıl hiç fatura yoksa 0
    int GetLastSequence(int year);
}
