// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Odalar listesi (MDI alt pencere): arama ve durum filtresi, seçili odanın fotoğrafı, ekle/düzenle/sil.
// Form sadece kontrolleri doldurur/okur; veri ve kurallar RoomManager'dan gelir
public partial class frmRooms : Form
{
    private const string AllStatusesText = "Tümü";               // Durum filtresinin "filtre yok" seçeneği
    private const string AmenitiesTitle = "Özellikler:";

    private readonly RoomManager _roomManager = new RoomManager();
    private bool _isFirstActivation = true; // İlk Activated, Load'dan hemen sonra gelir; liste iki kez yüklenmesin

    // Tasarımcı kontrolleri yüklendikten sonra tema uygulanır; veri Load olayında yüklenir
    public frmRooms()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPanel(pnlFilter);
        Theme.ApplyToPanel(pnlButtons);
        Theme.ApplyToCard(grpDetail);
        Theme.ApplyToGrid(dgvRooms);
        Theme.ApplyToPrimaryButton(btnAdd);
        Theme.ApplyToDangerButton(btnDelete);
        Theme.ApplyToSecondaryButton(btnEdit);
        Theme.ApplyToSecondaryButton(btnRefresh);
    }

    // Durum filtresini doldurur. SelectedIndex = 0 atanınca SelectedIndexChanged olayı çalışır ve liste orada yüklenir
    private void frmRooms_Load(object sender, EventArgs e)
    {
        cmbStatusFilter.Items.Add(new ComboItem<RoomStatus>(RoomStatus.None, AllStatusesText)); // Burada None = "filtre yok"
        foreach (var item in EnumItems.RoomStatuses())
        {
            cmbStatusFilter.Items.Add(item);
        }
        cmbStatusFilter.SelectedIndex = 0;
    }

    // Arama metni ve seçili duruma göre odaları Manager'dan alıp grid'e bağlar (11_CRUD Read → DataSource)
    private void LoadRooms()
    {
        try
        {
            var status = ((ComboItem<RoomStatus>)cmbStatusFilter.SelectedItem!).Value;
            var rooms = _roomManager.GetRoomList(txtSearch.Text, status);
            dgvRooms.DataSource = rooms;
            SetStatus($"{rooms.Count} oda listelendi");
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
        var roomId = GetSelectedRoomId();
        LoadRooms();
        SelectRow(roomId); // Kayıt bu arada silindiyse ilk satır seçili kalır
    }

    // Grid'de seçili satırın verisi; seçim yoksa null. Id grid'de sütun olarak durmaz, satırın nesnesinden okunur
    private RoomListItem? GetSelectedItem()
    {
        return dgvRooms.CurrentRow?.DataBoundItem as RoomListItem;
    }

    // Seçili odanın Id'si; seçim yoksa 0
    private int GetSelectedRoomId()
    {
        var item = GetSelectedItem();
        return item == null ? 0 : item.Id;
    }

    // Seçim yokken Düzenle ve Sil (buton + sağ tık menüsü) pasif olur
    private void UpdateButtonStates()
    {
        var hasSelection = GetSelectedRoomId() != 0;
        btnEdit.Enabled = hasSelection;
        btnDelete.Enabled = hasSelection;
        mnuEditItem.Enabled = hasSelection;
        mnuDeleteItem.Enabled = hasSelection;
    }

    // Sağ paneldeki fotoğrafı ve özellik listesini seçili odaya göre doldurur
    private void ShowRoomDetail(int roomId)
    {
        if (roomId == 0)
        {
            ShowImage(null);
            lblAmenities.Text = string.Empty;
            return;
        }
        try
        {
            var room = _roomManager.GetRoom(roomId); // Grid satırında resim yok; resim tek odada, gerektiğinde okunur
            ShowImage(ImageHelper.ToImage(room?.Image));
            lblAmenities.Text = $"{AmenitiesTitle}\n{GetSelectedItem()?.AmenitiesText}";
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Resmi gösterir; resim yoksa "Fotoğraf yok" etiketi görünür
    private void ShowImage(Image? image)
    {
        picRoom.Image?.Dispose(); // Önceki resim bellekte kalmasın
        picRoom.Image = image;
        picRoom.Visible = image != null;
        lblNoImage.Visible = image == null;
    }

    // Ekle ve Düzenle'nin ortak akışı: dialog OK dönerse mesaj → listeyi yenile → kaydedilen satırı seç
    private void OpenEditForm(frmRoomEdit form, string message)
    {
        if (form.ShowDialog() != DialogResult.OK)
        {
            return; // Vazgeç'e basıldı, hiçbir şey değişmedi
        }
        MessageHelper.ShowInfo(message);
        LoadRooms();
        SelectRow(form.SavedRoomId);
        SetStatus($"{form.SavedRoomNumber} numaralı oda kaydedildi");
    }

    // Verilen Id'li odayı grid'de bulup seçili yapar (filtre yüzünden listede yoksa seçim değişmez)
    private void SelectRow(int roomId)
    {
        foreach (DataGridViewRow row in dgvRooms.Rows)
        {
            var item = row.DataBoundItem as RoomListItem;
            if (item != null && item.Id == roomId)
            {
                dgvRooms.CurrentCell = row.Cells[colRoomNumber.Index]; // Satırı seçmek için o satırın bir hücresi CurrentCell yapılır
                return;
            }
        }
    }

    // Yeni oda: parametresiz constructor → boş form
    private void AddRoom()
    {
        try
        {
            using var form = new frmRoomEdit();
            OpenEditForm(form, MessageHelper.RecordAdded);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Seçili odayı düzenler: Id constructor ile verilir (4_Wnd Yöntem 1)
    private void EditSelectedRoom()
    {
        var roomId = GetSelectedRoomId();
        if (roomId == 0)
        {
            return;
        }
        try
        {
            using var form = new frmRoomEdit(roomId);
            OpenEditForm(form, MessageHelper.RecordUpdated);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Onay alındıktan sonra seçili odayı siler (11_CRUD Delete). Rezervasyonu olan odada Manager uyarı fırlatır
    private void DeleteSelectedRoom()
    {
        var item = GetSelectedItem();
        if (item == null || !MessageHelper.Confirm($"{item.RoomNumber} numaralı oda silinsin mi?"))
        {
            return;
        }
        try
        {
            _roomManager.DeleteRoom(item.Id);
            MessageHelper.ShowInfo(MessageHelper.RecordDeleted);
            LoadRooms();
            SetStatus($"{item.RoomNumber} numaralı oda silindi");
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
        LoadRooms();
    }

    // Durum seçimi değişince liste süzülür
    private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadRooms();
    }

    // Pencere öne gelince liste yenilenir: başka pencerede eklenen veya değişen kayıtlar burada da görünsün
    private void frmRooms_Activated(object sender, EventArgs e)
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
        LoadRooms();
    }

    // Seçili satır değişince butonlar ve sağ panel güncellenir.
    // SelectionChanged kullanılmadı: kodla satır seçilirken o olay CurrentRow hâlâ ESKİ satırdayken çalışır, panel eski odayı gösterir
    private void dgvRooms_CurrentCellChanged(object sender, EventArgs e)
    {
        UpdateButtonStates();
        ShowRoomDetail(GetSelectedRoomId());
    }

    // Satıra çift tıklamak Düzenle'yi açar (başlık satırı hariç: RowIndex -1)
    private void dgvRooms_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            EditSelectedRoom();
        }
    }

    // Sağ tıklanan satır seçilir; böylece sağ tık menüsü doğru oda için çalışır
    private void dgvRooms_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
        {
            dgvRooms.CurrentCell = dgvRooms.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }
    }

    // Yeni Oda butonu
    private void btnAdd_Click(object sender, EventArgs e)
    {
        AddRoom();
    }

    // Düzenle butonu
    private void btnEdit_Click(object sender, EventArgs e)
    {
        EditSelectedRoom();
    }

    // Sil butonu
    private void btnDelete_Click(object sender, EventArgs e)
    {
        DeleteSelectedRoom();
    }

    // Sağ tık → Düzenle: butonla aynı metot
    private void mnuEditItem_Click(object sender, EventArgs e)
    {
        EditSelectedRoom();
    }

    // Sağ tık → Sil: butonla aynı metot
    private void mnuDeleteItem_Click(object sender, EventArgs e)
    {
        DeleteSelectedRoom();
    }
}
