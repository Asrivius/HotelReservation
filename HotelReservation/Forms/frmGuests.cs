// Mümin Yılmazer — Rezervasyon Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Misafirler listesi (MDI alt pencere): anlık arama, ekle/düzenle/sil.
// Form sadece kontrolleri doldurur/okur; veri ve kurallar GuestManager'dan gelir
public partial class frmGuests : Form
{
    private readonly GuestManager _guestManager = new GuestManager();
    private bool _isFirstActivation = true; // İlk Activated, Load'dan hemen sonra gelir; liste iki kez yüklenmesin

    // Tasarımcı kontrolleri yüklendikten sonra tema uygulanır; veri Load olayında yüklenir
    public frmGuests()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPanel(pnlFilter);
        Theme.ApplyToPanel(pnlButtons);
        Theme.ApplyToGrid(dgvGuests);
        Theme.ApplyToPrimaryButton(btnAdd);
        Theme.ApplyToDangerButton(btnDelete);
        Theme.ApplyToSecondaryButton(btnEdit);
        Theme.ApplyToSecondaryButton(btnRefresh);
    }

    // Pencere açılınca bütün misafirler listelenir
    private void frmGuests_Load(object sender, EventArgs e)
    {
        LoadGuests();
    }

    // Arama metnine göre misafirleri Manager'dan alıp grid'e bağlar (11_CRUD Read → DataSource)
    private void LoadGuests()
    {
        try
        {
            var guests = _guestManager.GetGuestList(txtSearch.Text);
            dgvGuests.DataSource = guests;
            SetStatus($"{guests.Count} misafir listelendi");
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
        var guestId = GetSelectedGuestId();
        LoadGuests();
        SelectRow(guestId); // Kayıt bu arada silindiyse ilk satır seçili kalır
    }

    // Grid'de seçili satırın verisi; seçim yoksa null. Id grid'de sütun olarak durmaz, satırın nesnesinden okunur
    private GuestListItem? GetSelectedItem()
    {
        return dgvGuests.CurrentRow?.DataBoundItem as GuestListItem;
    }

    // Seçili kaydın Id'si; seçim yoksa 0
    private int GetSelectedGuestId()
    {
        var item = GetSelectedItem();
        return item == null ? 0 : item.Id;
    }

    // Seçim yokken Düzenle ve Sil (buton + sağ tık menüsü) pasif olur
    private void UpdateButtonStates()
    {
        var hasSelection = GetSelectedGuestId() != 0;
        btnEdit.Enabled = hasSelection;
        btnDelete.Enabled = hasSelection;
        mnuEditItem.Enabled = hasSelection;
        mnuDeleteItem.Enabled = hasSelection;
    }

    // Ekle ve Düzenle'nin ortak akışı: dialog OK dönerse mesaj → listeyi yenile → kaydedilen satırı seç
    private void OpenEditForm(frmGuestEdit form, string message)
    {
        if (form.ShowDialog() != DialogResult.OK)
        {
            return; // Vazgeç'e basıldı, hiçbir şey değişmedi
        }
        MessageHelper.ShowInfo(message);
        LoadGuests();
        SelectRow(form.SavedGuestId);
        SetStatus($"{form.SavedGuestName} kaydedildi");
    }

    // Verilen Id'li satırı grid'de bulup seçili yapar (filtre yüzünden listede yoksa seçim değişmez)
    private void SelectRow(int guestId)
    {
        foreach (DataGridViewRow row in dgvGuests.Rows)
        {
            var item = row.DataBoundItem as GuestListItem;
            if (item != null && item.Id == guestId)
            {
                dgvGuests.CurrentCell = row.Cells[colFullName.Index]; // Satırı seçmek için o satırın bir hücresi CurrentCell yapılır
                return;
            }
        }
    }

    // Yeni misafir: parametresiz constructor → boş form
    private void AddGuest()
    {
        try
        {
            using var form = new frmGuestEdit();
            OpenEditForm(form, MessageHelper.RecordAdded);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Seçili kaydı düzenler: Id constructor ile verilir (4_Wnd Yöntem 1)
    private void EditSelectedGuest()
    {
        var guestId = GetSelectedGuestId();
        if (guestId == 0)
        {
            return;
        }
        try
        {
            using var form = new frmGuestEdit(guestId);
            OpenEditForm(form, MessageHelper.RecordUpdated);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Onay alındıktan sonra seçili kaydı siler (11_CRUD Delete). Rezervasyonu olan misafirde Manager uyarı fırlatır
    private void DeleteSelectedGuest()
    {
        var item = GetSelectedItem();
        if (item == null || !MessageHelper.Confirm($"{item.FullName} silinsin mi?"))
        {
            return;
        }
        try
        {
            _guestManager.DeleteGuest(item.Id);
            MessageHelper.ShowInfo(MessageHelper.RecordDeleted);
            LoadGuests();
            SetStatus($"{item.FullName} silindi");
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
        LoadGuests();
    }

    // Pencere öne gelince liste yenilenir: başka pencerede eklenen veya değişen kayıtlar burada da görünsün
    private void frmGuests_Activated(object sender, EventArgs e)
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
        LoadGuests();
    }

    // Seçili satır değişince butonlar güncellenir.
    // SelectionChanged kullanılmadı: kodla satır seçilirken o olay CurrentRow hâlâ ESKİ satırdayken çalışır
    private void dgvGuests_CurrentCellChanged(object sender, EventArgs e)
    {
        UpdateButtonStates();
    }

    // Satıra çift tıklamak Düzenle'yi açar (başlık satırı hariç: RowIndex -1)
    private void dgvGuests_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            EditSelectedGuest();
        }
    }

    // Sağ tıklanan satır seçilir; böylece sağ tık menüsü doğru kayıt için çalışır
    private void dgvGuests_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
        {
            dgvGuests.CurrentCell = dgvGuests.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }
    }

    // Yeni Misafir butonu
    private void btnAdd_Click(object sender, EventArgs e)
    {
        AddGuest();
    }

    // Düzenle butonu
    private void btnEdit_Click(object sender, EventArgs e)
    {
        EditSelectedGuest();
    }

    // Sil butonu
    private void btnDelete_Click(object sender, EventArgs e)
    {
        DeleteSelectedGuest();
    }

    // Sağ tık → Düzenle: butonla aynı metot
    private void mnuEditItem_Click(object sender, EventArgs e)
    {
        EditSelectedGuest();
    }

    // Sağ tık → Sil: butonla aynı metot
    private void mnuDeleteItem_Click(object sender, EventArgs e)
    {
        DeleteSelectedGuest();
    }
}
