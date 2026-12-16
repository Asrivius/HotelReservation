// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Hizmetler listesi (MDI alt pencere): ekle/düzenle/sil. Satılmış hizmet silinmez, pasife alınır.
// Form sadece kontrolleri doldurur/okur; veri ve kurallar ServiceManager'dan gelir
public partial class frmServices : Form
{
    private readonly ServiceManager _serviceManager = new ServiceManager();
    private bool _isFirstActivation = true; // İlk Activated, Load'dan hemen sonra gelir; liste iki kez yüklenmesin

    // Tasarımcı kontrolleri yüklendikten sonra tema uygulanır; veri Load olayında yüklenir
    public frmServices()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPanel(pnlButtons);
        Theme.ApplyToGrid(dgvServices);
        Theme.ApplyToPrimaryButton(btnAdd);
        Theme.ApplyToDangerButton(btnDelete);
        Theme.ApplyToSecondaryButton(btnEdit);
        Theme.ApplyToSecondaryButton(btnRefresh);
    }

    // Pencere açılınca bütün hizmetler (pasifler dahil) listelenir
    private void frmServices_Load(object sender, EventArgs e)
    {
        LoadServices();
    }

    // Hizmetleri Manager'dan alıp grid'e bağlar (11_CRUD Read → DataSource)
    private void LoadServices()
    {
        try
        {
            var services = _serviceManager.GetServiceList();
            dgvServices.DataSource = services;
            SetStatus($"{services.Count} hizmet listelendi");
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
        UpdateButtonStates(); // Liste boş kaldıysa butonlar pasif olsun
    }

    // Listeyi yeniden yükler, seçili kaydı tekrar seçer
    private void ReloadKeepingSelection()
    {
        var serviceId = GetSelectedServiceId();
        LoadServices();
        SelectRow(serviceId); // Kayıt bu arada silindiyse ilk satır seçili kalır
    }

    // Grid'de seçili satırın verisi; seçim yoksa null. Id grid'de sütun olarak durmaz, satırın nesnesinden okunur
    private ServiceListItem? GetSelectedItem()
    {
        return dgvServices.CurrentRow?.DataBoundItem as ServiceListItem;
    }

    // Seçili kaydın Id'si; seçim yoksa 0
    private int GetSelectedServiceId()
    {
        var item = GetSelectedItem();
        return item == null ? 0 : item.Id;
    }

    // Seçim yokken Düzenle ve Sil (buton + sağ tık menüsü) pasif olur
    private void UpdateButtonStates()
    {
        var hasSelection = GetSelectedServiceId() != 0;
        btnEdit.Enabled = hasSelection;
        btnDelete.Enabled = hasSelection;
        mnuEditItem.Enabled = hasSelection;
        mnuDeleteItem.Enabled = hasSelection;
    }

    // Ekle ve Düzenle'nin ortak akışı: dialog OK dönerse mesaj → listeyi yenile → kaydedilen satırı seç
    private void OpenEditForm(frmServiceEdit form, string message)
    {
        if (form.ShowDialog() != DialogResult.OK)
        {
            return; // Vazgeç'e basıldı, hiçbir şey değişmedi
        }
        MessageHelper.ShowInfo(message);
        LoadServices();
        SelectRow(form.SavedServiceId);
        SetStatus($"{form.SavedServiceName} kaydedildi");
    }

    // Verilen Id'li satırı grid'de bulup seçili yapar
    private void SelectRow(int serviceId)
    {
        foreach (DataGridViewRow row in dgvServices.Rows)
        {
            var item = row.DataBoundItem as ServiceListItem;
            if (item != null && item.Id == serviceId)
            {
                dgvServices.CurrentCell = row.Cells[colName.Index]; // Satırı seçmek için o satırın bir hücresi CurrentCell yapılır
                return;
            }
        }
    }

    // Yeni hizmet: parametresiz constructor → boş form
    private void AddService()
    {
        try
        {
            using var form = new frmServiceEdit();
            OpenEditForm(form, MessageHelper.RecordAdded);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Seçili kaydı düzenler: Id constructor ile verilir (4_Wnd Yöntem 1)
    private void EditSelectedService()
    {
        var serviceId = GetSelectedServiceId();
        if (serviceId == 0)
        {
            return;
        }
        try
        {
            using var form = new frmServiceEdit(serviceId);
            OpenEditForm(form, MessageHelper.RecordUpdated);
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Onay alındıktan sonra seçili hizmeti siler (11_CRUD Delete). Manager false dönerse hizmet silinmemiş, pasife alınmıştır
    private void DeleteSelectedService()
    {
        var item = GetSelectedItem();
        if (item == null || !MessageHelper.Confirm($"{item.Name} silinsin mi? Satılmış bir hizmetse silinmez, pasife alınır."))
        {
            return;
        }
        try
        {
            var isDeleted = _serviceManager.DeleteService(item.Id);
            MessageHelper.ShowInfo(isDeleted ? "Hizmet silindi." : "Hizmet daha önce satıldığı için silinmedi, pasife alındı.");
            ReloadKeepingSelection(); // Pasife alınan hizmet seçili kalsın
            SetStatus(isDeleted ? $"{item.Name} silindi" : $"{item.Name} pasife alındı");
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

    // Pencere öne gelince liste yenilenir: başka pencerede eklenen veya değişen kayıtlar burada da görünsün
    private void frmServices_Activated(object sender, EventArgs e)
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
        LoadServices();
    }

    // Seçili satır değişince butonlar güncellenir.
    // SelectionChanged kullanılmadı: kodla satır seçilirken o olay CurrentRow hâlâ ESKİ satırdayken çalışır
    private void dgvServices_CurrentCellChanged(object sender, EventArgs e)
    {
        UpdateButtonStates();
    }

    // Satıra çift tıklamak Düzenle'yi açar (başlık satırı hariç: RowIndex -1)
    private void dgvServices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            EditSelectedService();
        }
    }

    // Sağ tıklanan satır seçilir; böylece sağ tık menüsü doğru kayıt için çalışır
    private void dgvServices_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
        {
            dgvServices.CurrentCell = dgvServices.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }
    }

    // Yeni Hizmet butonu
    private void btnAdd_Click(object sender, EventArgs e)
    {
        AddService();
    }

    // Düzenle butonu
    private void btnEdit_Click(object sender, EventArgs e)
    {
        EditSelectedService();
    }

    // Sil butonu
    private void btnDelete_Click(object sender, EventArgs e)
    {
        DeleteSelectedService();
    }

    // Sağ tık → Düzenle: butonla aynı metot
    private void mnuEditItem_Click(object sender, EventArgs e)
    {
        EditSelectedService();
    }

    // Sağ tık → Sil: butonla aynı metot
    private void mnuDeleteItem_Click(object sender, EventArgs e)
    {
        DeleteSelectedService();
    }
}
