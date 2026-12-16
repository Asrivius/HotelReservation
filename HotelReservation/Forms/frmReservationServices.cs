// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Bir rezervasyonun ek hizmetleri (N:M ara tablonun ekranı); Rezervasyonlar listesinden ShowDialog ile açılır.
// Faturası kesilmişse sadece görüntülenir; iptal edilmişse sadece satır çıkarılabilir
public partial class frmReservationServices : Form
{
    private readonly ServiceManager _serviceManager = new ServiceManager();
    private readonly ReservationManager _reservationManager = new ReservationManager();
    private readonly int _reservationId;
    private bool _isInvoiced; // Faturası kesilmişse true: Çıkar da kapalı

    // Rezervasyonun Id'si constructor ile gelir (4_Wnd Yöntem 1)
    public frmReservationServices(int reservationId)
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPanel(pnlAdd);
        Theme.ApplyToPanel(pnlButtons);
        Theme.ApplyToGrid(dgvLines);
        Theme.ApplyToPrimaryButton(btnAddLine);
        Theme.ApplyToDangerButton(btnRemoveLine);
        Theme.ApplyToSecondaryButton(btnClose);
        lblServiceTotal.Font = Theme.TitleFont;
        lblLock.ForeColor = Theme.Danger;
        nudQuantity.Maximum = ServiceManager.MaxQuantity; // Sınır formda tekrar yazılmaz, Manager'ın sabitinden gelir
        _reservationId = reservationId;
    }

    // Hizmet listesi, başlık ve satırlar yüklenir. Yüklenemezse pencere kapanır
    private void frmReservationServices_Load(object sender, EventArgs e)
    {
        try
        {
            FillServices();
            ShowReservation();
            LoadLines();
            Theme.ApplyToHeader(pnlHeader, lblHeader, Text); // Başlık şeridi: Text ayarlandıktan sonra, aynı metin
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
            Close(); // Veri gelmediyse boş formla devam edilmez
        }
    }

    // Satıştaki hizmetleri "Ad — fiyat" metniyle listeler; pasif hizmet listeye girmez
    private void FillServices()
    {
        var items = new List<ComboItem<int>>();
        foreach (var service in _serviceManager.GetActiveServices())
        {
            items.Add(new ComboItem<int>(service.Id, $"{service.Name} — {service.UnitPrice.ToCurrency()}"));
        }
        cmbService.DataSource = items;
    }

    // Başlığa misafir ve odayı yazar; fatura kesilmişse veya rezervasyon iptalse eklemeyi kilitler
    private void ShowReservation()
    {
        var reservation = _reservationManager.GetReservation(_reservationId);
        if (reservation == null)
        {
            throw new BusinessRuleException(MessageHelper.ReservationNotFound);
        }
        Text = $"Ek Hizmetler — {reservation.Guest.FullName}, Oda {reservation.Room.RoomNumber}";
        _isInvoiced = reservation.Invoice != null; // 1:1 ilişki: fatura varsa tutar kesinleşmiştir
        if (_isInvoiced)
        {
            LockAdding("Faturası kesildiği için hizmet eklenemez veya çıkarılamaz.");
        }
        else if (reservation.Status == ReservationStatus.Cancelled)
        {
            LockAdding(ServiceManager.CancelledReservationMessage);
        }
    }

    // Ekleme alanlarını kapatır ve nedenini yazar (Manager'daki kural ekranda da görünsün)
    private void LockAdding(string message)
    {
        lblLock.Text = message;
        lblLock.Visible = true;
        cmbService.Enabled = false;
        nudQuantity.Enabled = false;
        btnAddLine.Enabled = false;
    }

    // Hizmet satırlarını ve toplamı yeniden yükler
    private void LoadLines()
    {
        dgvLines.DataSource = _serviceManager.GetServiceLineList(_reservationId);
        lblServiceTotal.Text = $"Hizmet toplamı: {_serviceManager.GetServiceTotal(_reservationId).ToCurrency()}";
        UpdateButtonStates(); // Liste boş kaldıysa Çıkar pasif olsun
    }

    // Grid'de seçili hizmet satırı; seçim yoksa null. ServiceId grid'de sütun olarak durmaz, satırın nesnesinden okunur
    private ServiceLineListItem? GetSelectedLine()
    {
        return dgvLines.CurrentRow?.DataBoundItem as ServiceLineListItem;
    }

    // Seçim yokken veya fatura kesilmişken Çıkar butonu pasif olur
    private void UpdateButtonStates()
    {
        btnRemoveLine.Enabled = !_isInvoiced && GetSelectedLine() != null;
    }

    // Seçilen hizmeti rezervasyona ekler; aynı hizmet zaten varsa Manager adedini artırır
    private void AddLine()
    {
        var service = cmbService.SelectedItem as ComboItem<int>;
        if (service == null)
        {
            MessageHelper.ShowWarning("Lütfen bir hizmet seçin.");
            return;
        }
        try
        {
            _serviceManager.AddServiceToReservation(_reservationId, service.Value, (int)nudQuantity.Value);
            nudQuantity.Value = nudQuantity.Minimum; // Sonraki ekleme 1 adetten başlasın
            LoadLines();
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Onay alındıktan sonra seçili hizmeti rezervasyondan çıkarır
    private void RemoveSelectedLine()
    {
        var line = GetSelectedLine();
        if (line == null || !MessageHelper.Confirm($"{line.ServiceName} hizmeti bu rezervasyondan çıkarılsın mı?"))
        {
            return;
        }
        try
        {
            _serviceManager.RemoveServiceFromReservation(_reservationId, line.ServiceId);
            LoadLines();
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Adede sadece rakam yazılır
    private void nudQuantity_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowDigits(e);
    }

    // Seçili satır değişince Çıkar butonu güncellenir
    private void dgvLines_CurrentCellChanged(object sender, EventArgs e)
    {
        UpdateButtonStates();
    }

    // Ekle butonu
    private void btnAddLine_Click(object sender, EventArgs e)
    {
        AddLine();
    }

    // Çıkar butonu
    private void btnRemoveLine_Click(object sender, EventArgs e)
    {
        RemoveSelectedLine();
    }
}
