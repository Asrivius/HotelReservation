// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Fatura kesme penceresi: tutarları önizler, ödeme yöntemini alır; ShowDialog ile açılır, fatura kesilirse DialogResult.OK döner.
// İki çok biçimlilik burada birlikte görünür: oda tutarı kategoriye göre seçilen fiyat hesaplayıcısından (override),
// hizmet satırları ve genel toplam IPriceCalculable.CalculateTotal()'dan (arayüz) gelir
public partial class frmInvoiceCreate : Form
{
    private readonly InvoiceManager _invoiceManager = new InvoiceManager();
    private readonly ReservationManager _reservationManager = new ReservationManager();
    private readonly int _reservationId;
    private bool _isEarlyCheckOut; // Misafir planlanandan erken mi çıktı? Pencere açılırken belirlenir

    // Rezervasyonun Id'si constructor ile gelir (4_Wnd Yöntem 1)
    public frmInvoiceCreate(int reservationId)
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPrimaryButton(btnCreate);
        Theme.ApplyToSecondaryButton(btnCancel);
        lblGrandTotal.Font = Theme.TitleFont;
        _reservationId = reservationId;
    }

    // Önizleme yüklenir. Fatura kesilemiyorsa (çıkış yapılmamış, faturası var) Manager'ın uyarısı gösterilir ve pencere kapanır
    private void frmInvoiceCreate_Load(object sender, EventArgs e)
    {
        try
        {
            ShowTotals(_invoiceManager.PreviewInvoice(_reservationId));
            ShowReservation();
            cmbPaymentMethod.DataSource = EnumItems.PaymentMethods(); // DataSource verilince ilk yöntem seçili gelir
            Theme.ApplyToHeader(pnlHeader, lblHeader, Text); // Başlık şeridi: Text ayarlandıktan sonra, aynı metin
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
            Close();
        }
    }

    // Misafir, oda ve konaklama tarihlerini yazar
    private void ShowReservation()
    {
        var reservation = _reservationManager.GetReservation(_reservationId);
        if (reservation == null)
        {
            throw new BusinessRuleException(MessageHelper.ReservationNotFound);
        }
        lblGuest.Text = $"Misafir: {reservation.Guest.FullName}";
        lblRoom.Text = $"Oda: {reservation.Room.RoomNumber} — {reservation.Room.RoomType.Name}";
        lblStay.Text = $"Konaklama: {reservation.Stay} ({reservation.Stay.Nights} gece)"; // DateRange.ToString() çağrılır
        _isEarlyCheckOut = ReservationManager.IsEarlyCheckOut(reservation);
    }

    // Önizleme faturasının tutarlarını yazar
    private void ShowTotals(Invoice invoice)
    {
        lblRoomTotal.Text = invoice.RoomTotal.ToCurrency();       // Çok biçimli oda fiyatı (RoomPriceCalculator alt sınıfı)
        lblServiceTotal.Text = invoice.ServiceTotal.ToCurrency(); // Satırların IPriceCalculable tutarları toplamı
        lblVatCaption.Text = $"KDV ({Invoice.VatRate:P0}):";      // Oran modeldeki sabitten gelir; P0 → "%20"
        lblVat.Text = invoice.VatAmount.ToCurrency();
        lblGrandTotal.Text = invoice.GrandTotal.ToCurrency();     // Invoice.CalculateTotal() sonucu (IPriceCalculable)
    }

    // Misafir erken çıktıysa fatura planlanan bütün geceleri kapsar ve geri alınamaz; bu yüzden önce sorulur
    private bool ConfirmEarlyCheckOut()
    {
        if (!_isEarlyCheckOut)
        {
            return true;
        }
        return MessageHelper.Confirm("Misafir planlanan çıkış tarihinden önce ayrıldı, ama fatura planlanan gecelerin tamamını kapsıyor. Böyle kesilsin mi?\n\n"
            + "Sadece kalınan geceler faturalanacaksa Hayır deyip önce rezervasyonun çıkış tarihini düzeltin.");
    }

    // Faturayı seçilen ödeme yöntemiyle keser; hata olursa pencere açık kalır
    private void btnCreate_Click(object sender, EventArgs e)
    {
        if (!ConfirmEarlyCheckOut())
        {
            return;
        }
        try
        {
            var paymentMethod = ((ComboItem<PaymentMethod>)cmbPaymentMethod.SelectedItem!).Value;
            var invoice = _invoiceManager.CreateInvoice(_reservationId, paymentMethod);
            MessageHelper.ShowInfo($"{invoice.InvoiceNumber} numaralı fatura kesildi.");
            DialogResult = DialogResult.OK; // Modal pencere kendiliğinden kapanır
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }
}
