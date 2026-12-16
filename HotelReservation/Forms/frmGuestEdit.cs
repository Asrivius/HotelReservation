// Mümin Yılmazer — Rezervasyon Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Misafir ekleme/düzenleme penceresi; ShowDialog ile açılır, kayıt başarılıysa DialogResult.OK döner (4_Wnd).
// İki constructor (overloading): parametresiz → yeni misafir, (int guestId) → var olan misafiri düzenleme
public partial class frmGuestEdit : Form
{
    private readonly GuestManager _guestManager = new GuestManager();
    private readonly int _guestId;  // 0 = yeni misafir
    private DateTime _createdDate;  // Düzenlemede kaydın ilk oluşturulma tarihi korunur

    // Çağıran form kaydedilen misafiri seçip durum çubuğuna yazabilsin diye
    public int SavedGuestId { get; private set; }
    public string SavedGuestName { get; private set; } = string.Empty;

    // Yeni misafir: ortak hazırlık burada yapılır
    public frmGuestEdit()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPrimaryButton(btnSave);
        Theme.ApplyToSecondaryButton(btnCancel);
        dtpBirthDate.MaxDate = DateTime.Today.AddYears(-GuestManager.MinAdultAge); // 18 yaşından küçük seçilemesin (sınır Manager'dan)
        dtpBirthDate.MinDate = DateTime.Today.AddYears(-GuestManager.MaxAgeYears);
        dtpBirthDate.Checked = false; // Sınırlardan sonra: değer sınır dışındaysa DateTimePicker onu kendisi sınıra çeker
        Text = "Yeni Misafir";
    }

    // Düzenleme: Id constructor ile gelir (4_Wnd Yöntem 1); : this() ortak hazırlığı tekrar yazmadan çalıştırır
    public frmGuestEdit(int guestId) : this()
    {
        _guestId = guestId;
        Text = "Misafir Düzenle";
    }

    // Düzenlemede misafirin bilgilerini kontrollere yazar. Yüklenemezse pencere kapanır
    private void frmGuestEdit_Load(object sender, EventArgs e)
    {
        try
        {
            if (_guestId != 0)
            {
                FillForm(GetGuestToEdit());
            }
            Theme.ApplyToHeader(pnlHeader, lblHeader, Text); // Başlık şeridi: Text ayarlandıktan sonra, aynı metin
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
            Close(); // Veri gelmediyse boş formla devam edilmez
        }
    }

    // Düzenlenecek misafir; bu arada silinmişse kullanıcıya anlaşılır bir uyarı verilir
    private Guest GetGuestToEdit()
    {
        var guest = _guestManager.GetGuest(_guestId);
        if (guest == null)
        {
            throw new BusinessRuleException("Misafir bulunamadı. Silinmiş olabilir; listeyi yenileyin.");
        }
        return guest;
    }

    // Misafirin bilgilerini kontrollere yazar
    private void FillForm(Guest guest)
    {
        Text = $"Misafir Düzenle — {guest.FullName}";
        txtFirstName.Text = guest.FirstName;
        txtLastName.Text = guest.LastName;
        txtIdentityNumber.Text = guest.IdentityNumber;
        txtPhone.Text = guest.Phone;
        txtEmail.Text = guest.Email;
        if (guest.BirthDate.HasValue) // DateTime? (nullable): doğum tarihi girilmemiş olabilir
        {
            dtpBirthDate.Value = guest.BirthDate.Value;
            dtpBirthDate.Checked = true;
        }
        _createdDate = guest.CreatedDate;
    }

    // Kontrollerdeki değerlerden YENİ bir misafir nesnesi kurar
    private Guest ReadGuest()
    {
        var guest = new Guest
        {
            Id = _guestId,
            FirstName = txtFirstName.Text.Trim(),
            LastName = txtLastName.Text.Trim(),
            IdentityNumber = txtIdentityNumber.Text.Trim(),
            Phone = txtPhone.Text.Trim(),
            Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(), // Boş e-posta NULL saklanır
            BirthDate = dtpBirthDate.Checked ? dtpBirthDate.Value.Date : null               // İşaretsizse doğum tarihi yok
        };
        if (_guestId != 0)
        {
            guest.CreatedDate = _createdDate; // Yeni nesnenin constructor'ı bugünü yazar; düzenlemede eski tarih korunmalı
        }
        return guest;
    }

    // Ad ve soyada sadece harf ve boşluk yazılır. Arayüzde ilk süzgeç; asıl kontrol Manager'da
    private void txtFirstName_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowLetters(e);
    }

    // Ad ile aynı kural
    private void txtLastName_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowLetters(e);
    }

    // Kimlik numarasına sadece rakam yazılır
    private void txtIdentityNumber_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowDigits(e);
    }

    // Telefona sadece rakam yazılır
    private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowDigits(e);
    }

    // Kontrolleri okur, Manager ile ekler veya günceller (11_CRUD Create/Update). Hata olursa pencere açık kalır
    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            var guest = ReadGuest();
            if (_guestId == 0)
            {
                _guestManager.AddGuest(guest);
            }
            else
            {
                _guestManager.UpdateGuest(guest);
            }
            SavedGuestId = guest.Id; // Yeni kayıtta Id'yi EF Core SaveChanges sonrası doldurur
            SavedGuestName = guest.FullName;
            DialogResult = DialogResult.OK; // Modal pencere kendiliğinden kapanır
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }
}
