// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Interfaces;
using HotelReservation.Models;
using HotelReservation.Repositories;

namespace HotelReservation.Services;

// Fatura kesme ve ödeme kuralları. DI container yok; bağımlılık constructor'dan verilir (11_Interface)
public class InvoiceManager
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IReservationRepository _reservationRepository;

    // Formlar bunu kullanır: gerçek repository'lerle kurulur (constructor overloading — 3_OOP)
    public InvoiceManager() : this(new InvoiceRepository(), new ReservationRepository())
    {
    }

    // Bağımlılıklar dışarıdan interface olarak gelir (11_Interface — gevşek bağlılık)
    public InvoiceManager(IInvoiceRepository invoiceRepository, IReservationRepository reservationRepository)
    {
        _invoiceRepository = invoiceRepository;
        _reservationRepository = reservationRepository;
    }

    // Faturalar grid'i için ekran satırları; ödenmemiş filtresi repository'de uygulanır
    public List<InvoiceListItem> GetInvoiceList(bool onlyUnpaid) => _invoiceRepository.Search(onlyUnpaid);

    // Fatura önizlemesi: kurallar ve tutarlar CreateInvoice ile aynı, ama hiçbir şey kaydedilmez
    public Invoice PreviewInvoice(int reservationId) => BuildInvoice(reservationId);

    // Çıkış yapmış rezervasyona fatura keser; tutarlar InvoiceCalculator ile hesaplanır, oluşan fatura döner
    public Invoice CreateInvoice(int reservationId, PaymentMethod paymentMethod)
    {
        if (paymentMethod == PaymentMethod.None)
        {
            throw new BusinessRuleException("Lütfen ödeme yöntemini seçin.");
        }
        var invoice = BuildInvoice(reservationId);
        invoice.InvoiceNumber = GetNextNumber();
        invoice.PaymentMethod = paymentMethod;
        _invoiceRepository.Add(invoice);
        return invoice;
    }

    // Faturayı ödenmiş yapar; aynı fatura iki kez ödenemez
    public void MarkAsPaid(int invoiceId)
    {
        var invoice = _invoiceRepository.GetById(invoiceId);
        if (invoice == null)
        {
            throw new BusinessRuleException("Fatura bulunamadı.");
        }
        if (invoice.IsPaid)
        {
            throw new BusinessRuleException("Bu fatura zaten ödenmiş.");
        }
        invoice.IsPaid = true;
        _invoiceRepository.Update(invoice);
    }

    // Önizleme ve kesmenin ortak kısmı: kuralları kontrol eder, tutarları hesaplanmış ama kaydedilmemiş faturayı kurar
    private Invoice BuildInvoice(int reservationId)
    {
        var reservation = GetInvoicableReservation(reservationId);
        var invoice = new Invoice
        {
            ReservationId = reservation.Id, // Sadece FK atanır; navigation atanırsa EF Core rezervasyonu yeniden eklemeye çalışır
            IssueDate = DateTime.Today,
            IsPaid = false
        };
        InvoiceCalculator.FillTotals(invoice, reservation);
        return invoice;
    }

    // Rezervasyon var, çıkış yapmış ve henüz faturası yoksa ayrıntılarıyla döndürür
    private Reservation GetInvoicableReservation(int reservationId)
    {
        var reservation = _reservationRepository.GetWithDetails(reservationId);
        if (reservation == null)
        {
            throw new BusinessRuleException(ReservationManager.NotFoundMessage);
        }
        if (reservation.Status != ReservationStatus.CheckedOut)
        {
            throw new BusinessRuleException("Fatura sadece çıkış yapmış rezervasyona kesilebilir.");
        }
        if (_invoiceRepository.GetByReservationId(reservationId) != null)
        {
            throw new BusinessRuleException("Bu rezervasyonun faturası zaten kesilmiş.");
        }
        return reservation;
    }

    // Bu yılın son sıra numarasının bir fazlası: "INV-2026-0004"
    private string GetNextNumber()
    {
        int year = DateTime.Today.Year;
        return InvoiceCalculator.FormatNumber(year, _invoiceRepository.GetLastSequence(year) + 1);
    }
}
