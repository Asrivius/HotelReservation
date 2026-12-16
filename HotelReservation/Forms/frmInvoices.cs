// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Faturalar listesi (MDI alt pencere): ödenmemiş filtresi, ödendi olarak işaretleme.
// Form sadece kontrolleri doldurur/okur; veri ve kurallar InvoiceManager'dan gelir
public partial class frmInvoices : Form
{
    private readonly InvoiceManager _invoiceManager = new InvoiceManager();
    private bool _isFirstActivation = true; // İlk Activated, Load'dan hemen sonra gelir; liste iki kez yüklenmesin

    // Tasarımcı kontrolleri yüklendikten sonra tema uygulanır; veri Load olayında yüklenir
    public frmInvoices()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPanel(pnlFilter);
        Theme.ApplyToPanel(pnlButtons);
        Theme.ApplyToGrid(dgvInvoices);
        Theme.ApplyToPrimaryButton(btnMarkPaid);
        Theme.ApplyToSecondaryButton(btnRefresh);
    }

    // Pencere açılınca bütün faturalar listelenir
    private void frmInvoices_Load(object sender, EventArgs e)
    {
        LoadInvoices();
    }

    // CheckBox'a göre faturaları Manager'dan alıp grid'e bağlar (11_CRUD Read → DataSource)
    private void LoadInvoices()
    {
        try
        {
            var invoices = _invoiceManager.GetInvoiceList(chkOnlyUnpaid.Checked);
            dgvInvoices.DataSource = invoices;
            SetStatus($"{invoices.Count} fatura listelendi");
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
        UpdateButtonStates(); // Liste boş kaldıysa buton pasif olsun
    }

    // Listeyi mevcut filtreyle yeniden yükler, seçili kaydı tekrar seçer
    private void ReloadKeepingSelection()
    {
        var invoiceId = GetSelectedInvoiceId();
        LoadInvoices();
        SelectRow(invoiceId); // Kayıt filtre yüzünden listeden çıktıysa ilk satır seçili kalır
    }

    // Grid'de seçili satırın verisi; seçim yoksa null. Id grid'de sütun olarak durmaz, satırın nesnesinden okunur
    private InvoiceListItem? GetSelectedItem()
    {
        return dgvInvoices.CurrentRow?.DataBoundItem as InvoiceListItem;
    }

    // Seçili kaydın Id'si; seçim yoksa 0
    private int GetSelectedInvoiceId()
    {
        var item = GetSelectedItem();
        return item == null ? 0 : item.Id;
    }

    // Sadece ödenmemiş bir fatura seçiliyken "Ödendi Olarak İşaretle" (buton + sağ tık menüsü) aktif olur
    private void UpdateButtonStates()
    {
        var item = GetSelectedItem();
        var canMarkPaid = item != null && !item.IsPaid;
        btnMarkPaid.Enabled = canMarkPaid;
        mnuMarkPaidItem.Enabled = canMarkPaid;
    }

    // Verilen Id'li satırı grid'de bulup seçili yapar (filtre yüzünden listede yoksa seçim değişmez)
    private void SelectRow(int invoiceId)
    {
        foreach (DataGridViewRow row in dgvInvoices.Rows)
        {
            var item = row.DataBoundItem as InvoiceListItem;
            if (item != null && item.Id == invoiceId)
            {
                dgvInvoices.CurrentCell = row.Cells[colInvoiceNumber.Index]; // Satırı seçmek için o satırın bir hücresi CurrentCell yapılır
                return;
            }
        }
    }

    // Onay alındıktan sonra seçili faturayı ödenmiş yapar (geri alınamaz)
    private void MarkSelectedAsPaid()
    {
        var item = GetSelectedItem();
        if (item == null || !MessageHelper.Confirm($"{item.InvoiceNumber} numaralı fatura ödendi olarak işaretlensin mi? Bu işlem geri alınamaz."))
        {
            return;
        }
        try
        {
            _invoiceManager.MarkAsPaid(item.Id);
            MessageHelper.ShowInfo("Fatura ödendi olarak işaretlendi.");
            ReloadKeepingSelection();
            SetStatus($"{item.InvoiceNumber} ödendi");
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // İşlem sonucunu ana pencerenin durum çubuğuna yazar (alt pencere değilse bir şey yapmaz)
    private void SetStatus(string message)
    {
        (MdiParent as frmMain)?.SetStatus(message);
    }

    // "Sadece ödenmemişler" işaretlenince veya kaldırılınca liste süzülür
    private void chkOnlyUnpaid_CheckedChanged(object sender, EventArgs e)
    {
        LoadInvoices();
    }

    // Pencere öne gelince liste yenilenir: rezervasyon penceresinde kesilen fatura burada da görünsün
    private void frmInvoices_Activated(object sender, EventArgs e)
    {
        if (_isFirstActivation)
        {
            _isFirstActivation = false;
            return;
        }
        ReloadKeepingSelection();
    }

    // Listeyi veritabanından yeniden okur
    private void btnRefresh_Click(object sender, EventArgs e)
    {
        LoadInvoices();
    }

    // Seçili satır değişince buton güncellenir.
    // SelectionChanged kullanılmadı: kodla satır seçilirken o olay CurrentRow hâlâ ESKİ satırdayken çalışır
    private void dgvInvoices_CurrentCellChanged(object sender, EventArgs e)
    {
        UpdateButtonStates();
    }

    // Hücre çizilmeden önce çalışır: ödenmemiş faturanın satırı kırmızı yazılır; renk formda değil Theme'de tanımlı
    private void dgvInvoices_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        Theme.ApplyUnpaidInvoiceStyle(dgvInvoices, e);
    }

    // Sağ tıklanan satır seçilir; böylece sağ tık menüsü doğru kayıt için çalışır
    private void dgvInvoices_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
        {
            dgvInvoices.CurrentCell = dgvInvoices.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }
    }

    // Ödendi Olarak İşaretle butonu
    private void btnMarkPaid_Click(object sender, EventArgs e)
    {
        MarkSelectedAsPaid();
    }

    // Sağ tık → Ödendi Olarak İşaretle: butonla aynı metot
    private void mnuMarkPaidItem_Click(object sender, EventArgs e)
    {
        MarkSelectedAsPaid();
    }
}
