// Mümin Yılmazer — Rezervasyon Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Rezervasyonlar listesi (MDI alt pencere): arama ve durum filtresi, konaklama özeti, ekle/düzenle/sil, ek hizmetler, fatura kesme.
// Form sadece kontrolleri doldurur/okur; veri ve kurallar ReservationManager'dan gelir
public partial class frmReservations : Form
{
    private const string AllStatusesText = "Tümü"; // Durum filtresinin "filtre yok" seçeneği

    private readonly ReservationManager _reservationManager = new ReservationManager();
    private readonly ServiceManager _serviceManager = new ServiceManager();
    private bool _isFirstActivation = true; // İlk Activated, Load'dan hemen sonra gelir; liste iki kez yüklenmesin

    // Tasarımcı kontrolleri yüklendikten sonra tema uygulanır; veri Load olayında yüklenir
    public frmReservations()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPanel(pnlFilter);
        Theme.ApplyToPanel(pnlButtons);
        Theme.ApplyToCard(grpSummary);
        Theme.ApplyToGrid(dgvReservations);
        Theme.ApplyToPrimaryButton(btnAdd);
        Theme.ApplyToDangerButton(btnDelete);
        Theme.ApplyToSecondaryButton(btnEdit);
        Theme.ApplyToSecondaryButton(btnServices);
        Theme.ApplyToSecondaryButton(btnCreateInvoice);
        Theme.ApplyToSecondaryButton(btnRefresh);
    }

    // Durum filtresini doldurur. SelectedIndex = 0 atanınca SelectedIndexChanged olayı çalışır ve liste orada yüklenir
    private void frmReservations_Load(object sender, EventArgs e)
    {
        cmbStatusFilter.Items.Add(new ComboItem<ReservationStatus>(ReservationStatus.None, AllStatusesText)); // Burada None = "filtre yok"
        foreach (var item in EnumItems.ReservationStatuses())
        {
            cmbStatusFilter.Items.Add(item);
        }
        cmbStatusFilter.SelectedIndex = 0;
    }

    // Arama metni ve seçili duruma göre rezervasyonları Manager'dan alıp grid'e bağlar (11_CRUD Read → DataSource)
    private void LoadReservations()
    {
        try
        {
            var status = ((ComboItem<ReservationStatus>)cmbStatusFilter.SelectedItem!).Value;
            var reservations = _reservationManager.GetReservationList(txtSearch.Text, status);
            dgvReservations.DataSource = reservations;
            SetStatus($"{reservations.Count} rezervasyon listelendi");
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
        UpdateButtonStates(); // Liste boş kaldıysa butonlar pasif olsun
    }

    // Listeyi mevcut arama/filtreyle yeniden yükler, seçili kaydı tekrar seçer
    private void ReloadKeepingSelection()
    {
        var reservationId = GetSelectedReservationId();
        LoadReservations();
        SelectRow(reservationId); // Kayıt bu arada silindiyse ilk satır seçili kalır
    }

    // Grid'de seçili satırın verisi; seçim yoksa null. Id grid'de sütun olarak durmaz, satırın nesnesinden okunur
    private ReservationListItem? GetSelectedItem()
    {
        return dgvReservations.CurrentRow?.DataBoundItem as ReservationListItem;
    }

    // Seçili kaydın Id'si; seçim yoksa 0
    private int GetSelectedReservationId()
    {
        var item = GetSelectedItem();
        return item == null ? 0 : item.Id;
    }

    // Seçim yokken butonlar ve sağ tık menüsü pasif olur; Fatura Kes ayrıca kesilebilir bir rezervasyon ister
    private void UpdateButtonStates()
    {
        var item = GetSelectedItem();
        var hasSelection = item != null;
        var canInvoice = item != null && item.CanInvoice; // CanInvoice sorguda hesaplanır, form sadece okur; asıl kontrol fatura kesilirken InvoiceManager'da
        btnEdit.Enabled = hasSelection;
        btnDelete.Enabled = hasSelection;
        mnuEditItem.Enabled = hasSelection;
        mnuDeleteItem.Enabled = hasSelection;
        btnServices.Enabled = hasSelection;
        mnuServicesItem.Enabled = hasSelection;
        btnCreateInvoice.Enabled = canInvoice;
        mnuInvoiceItem.Enabled = canInvoice;
    }

    // Sağ paneldeki konaklama özetini seçili rezervasyona göre doldurur
    private void ShowSummary(int reservationId)
    {
        ClearSummary(); // Seçim yoksa veya hata olursa önceki rezervasyonun bilgisi kalmasın
        if (reservationId == 0)
        {
            return;
        }
        try
        {
            var reservation = _reservationManager.GetReservation(reservationId);
            if (reservation != null)
            {
                FillSummary(reservation);
            }
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Özet etiketlerini yazar. Tutar faturalıda faturadan, faturasızda odanın kategorisine göre seçilen hesaplayıcıdan gelir
    private void FillSummary(Reservation reservation)
    {
        var total = _reservationManager.GetStayTotal(reservation);
        string totalCaption = reservation.Invoice == null ? "Konaklama tutarı:" : "Konaklama tutarı (fatura):";
        lblStay.Text = $"Tarih aralığı:\n{reservation.Stay}"; // DateRange.ToString() çağrılır
        lblRoomTotal.Text = $"{totalCaption}\n{total.ToCurrency()}";
        lblServiceTotal.Text = $"Ek hizmetler:\n{_serviceManager.GetServiceTotal(reservation.Id).ToCurrency()}";
        lblPriceRule.Text = $"Fiyat kuralı:\n{reservation.Room.RoomType.Category.ToPriceRuleText()}";
        lblNote.Text = reservation.Note == null ? string.Empty : $"Not:\n{reservation.Note}";
    }

    // Özet etiketlerini boşaltır
    private void ClearSummary()
    {
        lblStay.Text = string.Empty;
        lblRoomTotal.Text = string.Empty;
        lblServiceTotal.Text = string.Empty;
        lblPriceRule.Text = string.Empty;
        lblNote.Text = string.Empty;
    }

    // Ekle ve Düzenle'nin ortak akışı: dialog OK dönerse mesaj → listeyi yenile → kaydedilen satırı seç
    private void OpenEditForm(frmReservationEdit form, string message)
    {
        if (form.ShowDialog() != DialogResult.OK)
        {
            return; // Vazgeç'e basıldı, hiçbir şey değişmedi
        }
        MessageHelper.ShowInfo(message);
        LoadReservations();
        SelectRow(form.SavedReservationId);
        SetStatus("Rezervasyon kaydedildi");
    }

    // Verilen Id'li satırı grid'de bulup seçili yapar (filtre yüzünden listede yoksa seçim değişmez)
    private void SelectRow(int reservationId)
    {
        foreach (DataGridViewRow row in dgvReservations.Rows)
        {
            var item = row.DataBoundItem as ReservationListItem;
            if (item != null && item.Id == reservationId)
            {
                dgvReservations.CurrentCell = row.Cells[colGuestName.Index]; // Satırı seçmek için o satırın bir hücresi CurrentCell yapılır
                return;
            }
        }
    }

    // Yeni rezervasyon: parametresiz constructor → boş form
    private void AddReservation()
    {
        try
        {
            using var form = new frmReservationEdit();
            OpenEditForm(form, MessageHelper.RecordAdded);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Seçili kaydı düzenler: Id constructor ile verilir (4_Wnd Yöntem 1)
    private void EditSelectedReservation()
    {
        var reservationId = GetSelectedReservationId();
        if (reservationId == 0)
        {
            return;
        }
        try
        {
            using var form = new frmReservationEdit(reservationId);
            OpenEditForm(form, MessageHelper.RecordUpdated);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Onay alındıktan sonra seçili kaydı siler (11_CRUD Delete). Faturası varsa veya konaklaması başlamışsa Manager uyarı fırlatır
    private void DeleteSelectedReservation()
    {
        var item = GetSelectedItem();
        if (item == null || !MessageHelper.Confirm($"{item.GuestName} — {item.RoomNumber} rezervasyonu silinsin mi? Hizmet satırları da silinecek."))
        {
            return;
        }
        try
        {
            _reservationManager.DeleteReservation(item.Id);
            MessageHelper.ShowInfo(MessageHelper.RecordDeleted);
            LoadReservations();
            SetStatus($"{item.GuestName} — {item.RoomNumber} rezervasyonu silindi");
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Seçili rezervasyonun ek hizmetlerini açar. Pencere X ile kapatılsa bile satırlar değişmiş olabilir; liste her durumda yenilenir
    private void OpenServicesForm()
    {
        var reservationId = GetSelectedReservationId();
        if (reservationId == 0)
        {
            return;
        }
        try
        {
            using var form = new frmReservationServices(reservationId);
            form.ShowDialog();
            ReloadKeepingSelection();
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Seçili rezervasyona fatura kesme penceresini açar; fatura kesilirse liste yenilenir
    private void CreateInvoiceForSelected()
    {
        var item = GetSelectedItem();
        if (item == null || !item.CanInvoice)
        {
            return;
        }
        try
        {
            using var form = new frmInvoiceCreate(item.Id);
            if (form.ShowDialog() == DialogResult.OK)
            {
                ReloadKeepingSelection();
                SetStatus($"{item.GuestName} — {item.RoomNumber} faturası kesildi");
            }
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

    // Arama kutusuna her yazışta liste anında süzülür
    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        LoadReservations();
    }

    // Durum seçimi değişince liste süzülür
    private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadReservations();
    }

    // Pencere öne gelince liste yenilenir: başka pencerede eklenen veya değişen kayıtlar burada da görünsün
    private void frmReservations_Activated(object sender, EventArgs e)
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
        LoadReservations();
    }

    // Seçili satır değişince butonlar ve konaklama özeti güncellenir.
    // SelectionChanged kullanılmadı: kodla satır seçilirken o olay CurrentRow hâlâ ESKİ satırdayken çalışır
    private void dgvReservations_CurrentCellChanged(object sender, EventArgs e)
    {
        UpdateButtonStates();
        ShowSummary(GetSelectedReservationId());
    }

    // Satıra çift tıklamak Düzenle'yi açar (başlık satırı hariç: RowIndex -1)
    private void dgvReservations_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            EditSelectedReservation();
        }
    }

    // Sağ tıklanan satır seçilir; böylece sağ tık menüsü doğru kayıt için çalışır
    private void dgvReservations_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
        {
            dgvReservations.CurrentCell = dgvReservations.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }
    }

    // Yeni Rezervasyon butonu
    private void btnAdd_Click(object sender, EventArgs e)
    {
        AddReservation();
    }

    // Düzenle butonu
    private void btnEdit_Click(object sender, EventArgs e)
    {
        EditSelectedReservation();
    }

    // Sil butonu
    private void btnDelete_Click(object sender, EventArgs e)
    {
        DeleteSelectedReservation();
    }

    // Sağ tık → Düzenle: butonla aynı metot
    private void mnuEditItem_Click(object sender, EventArgs e)
    {
        EditSelectedReservation();
    }

    // Sağ tık → Sil: butonla aynı metot
    private void mnuDeleteItem_Click(object sender, EventArgs e)
    {
        DeleteSelectedReservation();
    }

    // Ek Hizmetler butonu
    private void btnServices_Click(object sender, EventArgs e)
    {
        OpenServicesForm();
    }

    // Fatura Kes butonu
    private void btnCreateInvoice_Click(object sender, EventArgs e)
    {
        CreateInvoiceForSelected();
    }

    // Sağ tık → Ek Hizmetler: butonla aynı metot
    private void mnuServicesItem_Click(object sender, EventArgs e)
    {
        OpenServicesForm();
    }

    // Sağ tık → Fatura Kes: butonla aynı metot
    private void mnuInvoiceItem_Click(object sender, EventArgs e)
    {
        CreateInvoiceForSelected();
    }
}
