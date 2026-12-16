// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Models;

namespace HotelReservation.Services;

// Fatura tutarlarının tek hesap yeri (seed ve InvoiceManager aynı kodu kullanır).
// static sınıf: girdi alıp çıktı üreten, durum tutmayan yardımcı (10_Abstract_Static)
public static class InvoiceCalculator
{
    private const int MoneyDecimals = 2; // Kuruş hassasiyeti

    // Oda, hizmet, KDV ve genel toplamı faturaya yazar.
    // Ön koşul: reservation.Room.RoomType ve reservation.ReservationServices yüklü olmalı
    public static void FillTotals(Invoice invoice, Reservation reservation)
    {
        var roomType = reservation.Room.RoomType;
        var calculator = RoomPriceCalculator.Create(roomType.Category, roomType.BasePrice); // Kategoriye göre doğru alt sınıf (çok biçimlilik)

        invoice.RoomTotal = calculator.CalculateTotal(reservation.Stay, reservation.GuestCount);
        invoice.ServiceTotal = reservation.ReservationServices.Sum(line => line.LineTotal);
        invoice.VatAmount = Math.Round((invoice.RoomTotal + invoice.ServiceTotal) * Invoice.VatRate, MoneyDecimals);
        invoice.GrandTotal = invoice.CalculateTotal(); // IPriceCalculable sözleşmesi
    }

    // Fatura numarası: "INV-2026-0001" (sıra no 4 haneye sıfırla tamamlanır)
    public static string FormatNumber(int year, int sequence) => $"{Invoice.NumberPrefix}-{year}-{sequence:D4}";
}
