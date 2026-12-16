// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Hizmet ekleme/düzenleme penceresi; ShowDialog ile açılır, kayıt başarılıysa DialogResult.OK döner (4_Wnd).
// İki constructor (overloading): parametresiz → yeni hizmet, (int serviceId) → var olan hizmeti düzenleme
public partial class frmServiceEdit : Form
{
    private readonly ServiceManager _serviceManager = new ServiceManager();
    private readonly int _serviceId;  // 0 = yeni hizmet
    private DateTime _createdDate;    // Düzenlemede kaydın ilk oluşturulma tarihi korunur

    // Liste formu kaydedilen hizmeti seçip durum çubuğuna yazabilsin diye
    public int SavedServiceId { get; private set; }
    public string SavedServiceName { get; private set; } = string.Empty;

    // Yeni hizmet: ortak hazırlık burada yapılır
    public frmServiceEdit()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPrimaryButton(btnSave);
        Theme.ApplyToSecondaryButton(btnCancel);
        Text = "Yeni Hizmet";
    }

    // Düzenleme: Id constructor ile gelir (4_Wnd Yöntem 1); : this() ortak hazırlığı tekrar yazmadan çalıştırır
    public frmServiceEdit(int serviceId) : this()
    {
        _serviceId = serviceId;
        Text = "Hizmet Düzenle";
    }

    // Kategori listesini doldurur; düzenlemede kaydın bilgilerini kontrollere yazar. Yüklenemezse pencere kapanır
    private void frmServiceEdit_Load(object sender, EventArgs e)
    {
        try
        {
            cmbCategory.DataSource = EnumItems.ServiceCategories(); // DataSource verilince ilk kategori seçili gelir
            if (_serviceId != 0)
            {
                FillForm(GetServiceToEdit());
            }
            Theme.ApplyToHeader(pnlHeader, lblHeader, Text); // Başlık şeridi: Text ayarlandıktan sonra, aynı metin
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
            Close(); // Veri gelmediyse boş formla devam edilmez
        }
    }

    // Düzenlenecek hizmet; bu arada silinmişse kullanıcıya anlaşılır bir uyarı verilir
    private Service GetServiceToEdit()
    {
        var service = _serviceManager.GetService(_serviceId);
        if (service == null)
        {
            throw new BusinessRuleException("Hizmet bulunamadı. Silinmiş olabilir; listeyi yenileyin.");
        }
        return service;
    }

    // Hizmetin bilgilerini kontrollere yazar
    private void FillForm(Service service)
    {
        Text = $"Hizmet Düzenle — {service.Name}";
        txtName.Text = service.Name;
        ComboHelper.SelectComboItem(cmbCategory, service.Category);
        nudUnitPrice.Value = service.UnitPrice;
        chkIsActive.Checked = service.IsActive;
        _createdDate = service.CreatedDate;
    }

    // Kontrollerdeki değerlerden YENİ bir hizmet nesnesi kurar
    private Service ReadService()
    {
        var service = new Service
        {
            Id = _serviceId,
            Name = txtName.Text.Trim(),
            Category = ((ComboItem<ServiceCategory>)cmbCategory.SelectedItem!).Value,
            UnitPrice = nudUnitPrice.Value, // 0 girilirse Manager reddeder
            IsActive = chkIsActive.Checked
        };
        if (_serviceId != 0)
        {
            service.CreatedDate = _createdDate; // Yeni nesnenin constructor'ı bugünü yazar; düzenlemede eski tarih korunmalı
        }
        return service;
    }

    // Fiyata rakam ve virgül yazılır; nokta virgüle çevrilir ("250.50" binlik sayılıp 25.050 olmasın)
    private void nudUnitPrice_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowDecimal(e);
    }

    // Kontrolleri okur, Manager ile ekler veya günceller (11_CRUD Create/Update). Hata olursa pencere açık kalır
    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            var service = ReadService();
            if (_serviceId == 0)
            {
                _serviceManager.AddService(service);
            }
            else
            {
                _serviceManager.UpdateService(service);
            }
            SavedServiceId = service.Id; // Yeni kayıtta Id'yi EF Core SaveChanges sonrası doldurur
            SavedServiceName = service.Name;
            DialogResult = DialogResult.OK; // Modal pencere kendiliğinden kapanır
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }
}
