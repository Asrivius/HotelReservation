// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Oda tipleri listesi (MDI alt pencere): ekle/düzenle/sil. Kayıt az olduğu için filtre yok
public partial class frmRoomTypes : Form
{
    private readonly RoomManager _roomManager = new RoomManager();
    private bool _isFirstActivation = true; // İlk Activated, Load'dan hemen sonra gelir; liste iki kez yüklenmesin

    // Tasarımcı kontrolleri yüklendikten sonra tema uygulanır; veri Load olayında yüklenir
    public frmRoomTypes()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPanel(pnlButtons);
        Theme.ApplyToGrid(dgvRoomTypes);
        Theme.ApplyToPrimaryButton(btnAdd);
        Theme.ApplyToDangerButton(btnDelete);
        Theme.ApplyToSecondaryButton(btnEdit);
        Theme.ApplyToSecondaryButton(btnRefresh);
    }

    // Pencere açılınca liste yüklenir
    private void frmRoomTypes_Load(object sender, EventArgs e)
    {
        LoadRoomTypes();
    }

    // Oda tiplerini Manager'dan alıp grid'e bağlar (11_CRUD Read → DataSource)
    private void LoadRoomTypes()
    {
        try
        {
            var roomTypes = _roomManager.GetRoomTypeList();
            dgvRoomTypes.DataSource = roomTypes;
            SetStatus($"{roomTypes.Count} oda tipi listelendi");
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
        UpdateButtonStates();
    }

    // Listeyi mevcut arama/filtreyle yeniden yükler, seçili kaydı tekrar seçer
    private void ReloadKeepingSelection()
    {
        var roomTypeId = GetSelectedRoomTypeId();
        LoadRoomTypes();
        SelectRow(roomTypeId); // Kayıt bu arada silindiyse ilk satır seçili kalır
    }

    // Grid'de seçili satırın verisi; seçim yoksa null. Id grid'de sütun olarak durmaz, satırın nesnesinden okunur
    private RoomTypeListItem? GetSelectedItem()
    {
        return dgvRoomTypes.CurrentRow?.DataBoundItem as RoomTypeListItem;
    }

    // Seçili oda tipinin Id'si; seçim yoksa 0
    private int GetSelectedRoomTypeId()
    {
        var item = GetSelectedItem();
        return item == null ? 0 : item.Id;
    }

    // Seçim yokken Düzenle ve Sil (buton + sağ tık menüsü) pasif olur
    private void UpdateButtonStates()
    {
        var hasSelection = GetSelectedRoomTypeId() != 0;
        btnEdit.Enabled = hasSelection;
        btnDelete.Enabled = hasSelection;
        mnuEditItem.Enabled = hasSelection;
        mnuDeleteItem.Enabled = hasSelection;
    }

    // Ekle ve Düzenle'nin ortak akışı: dialog OK dönerse mesaj → listeyi yenile → kaydedilen satırı seç
    private void OpenEditForm(frmRoomTypeEdit form, string message)
    {
        if (form.ShowDialog() != DialogResult.OK)
        {
            return; // Vazgeç'e basıldı, hiçbir şey değişmedi
        }
        MessageHelper.ShowInfo(message);
        LoadRoomTypes();
        SelectRow(form.SavedRoomTypeId);
        SetStatus($"{form.SavedRoomTypeName} kaydedildi");
    }

    // Verilen Id'li oda tipini grid'de bulup seçili yapar
    private void SelectRow(int roomTypeId)
    {
        foreach (DataGridViewRow row in dgvRoomTypes.Rows)
        {
            var item = row.DataBoundItem as RoomTypeListItem;
            if (item != null && item.Id == roomTypeId)
            {
                dgvRoomTypes.CurrentCell = row.Cells[colName.Index]; // Satırı seçmek için o satırın bir hücresi CurrentCell yapılır
                return;
            }
        }
    }

    // Yeni oda tipi: parametresiz constructor → boş form
    private void AddRoomType()
    {
        try
        {
            using var form = new frmRoomTypeEdit();
            OpenEditForm(form, MessageHelper.RecordAdded);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Seçili oda tipini düzenler: Id constructor ile verilir (4_Wnd Yöntem 1)
    private void EditSelectedRoomType()
    {
        var roomTypeId = GetSelectedRoomTypeId();
        if (roomTypeId == 0)
        {
            return;
        }
        try
        {
            using var form = new frmRoomTypeEdit(roomTypeId);
            OpenEditForm(form, MessageHelper.RecordUpdated);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Onay alındıktan sonra seçili oda tipini siler. Bağlı oda varsa Manager uyarı fırlatır
    private void DeleteSelectedRoomType()
    {
        var item = GetSelectedItem();
        if (item == null || !MessageHelper.Confirm($"\"{item.Name}\" oda tipi silinsin mi?"))
        {
            return;
        }
        try
        {
            _roomManager.DeleteRoomType(item.Id);
            MessageHelper.ShowInfo(MessageHelper.RecordDeleted);
            LoadRoomTypes();
            SetStatus($"{item.Name} silindi");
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

    // Seçim değişince butonlar güncellenir.
    // SelectionChanged kullanılmadı: kodla satır seçilirken o olay CurrentRow hâlâ ESKİ satırdayken çalışır
    private void dgvRoomTypes_CurrentCellChanged(object sender, EventArgs e)
    {
        UpdateButtonStates();
    }

    // Satıra çift tıklamak Düzenle'yi açar (başlık satırı hariç: RowIndex -1)
    private void dgvRoomTypes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            EditSelectedRoomType();
        }
    }

    // Sağ tıklanan satır seçilir; böylece sağ tık menüsü doğru kayıt için çalışır
    private void dgvRoomTypes_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
        {
            dgvRoomTypes.CurrentCell = dgvRoomTypes.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }
    }

    // Yeni Oda Tipi butonu
    private void btnAdd_Click(object sender, EventArgs e)
    {
        AddRoomType();
    }

    // Düzenle butonu
    private void btnEdit_Click(object sender, EventArgs e)
    {
        EditSelectedRoomType();
    }

    // Sil butonu
    private void btnDelete_Click(object sender, EventArgs e)
    {
        DeleteSelectedRoomType();
    }

    // Pencere öne gelince liste yenilenir: başka pencerede eklenen veya değişen kayıtlar burada da görünsün
    private void frmRoomTypes_Activated(object sender, EventArgs e)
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
        LoadRoomTypes();
    }

    // Sağ tık → Düzenle: butonla aynı metot
    private void mnuEditItem_Click(object sender, EventArgs e)
    {
        EditSelectedRoomType();
    }

    // Sağ tık → Sil: butonla aynı metot
    private void mnuDeleteItem_Click(object sender, EventArgs e)
    {
        DeleteSelectedRoomType();
    }
}
