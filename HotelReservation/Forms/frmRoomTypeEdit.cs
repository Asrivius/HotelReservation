// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Oda tipi ekleme/düzenleme penceresi; ShowDialog ile açılır, kayıt başarılıysa DialogResult.OK döner (4_Wnd).
// İki constructor (overloading): parametresiz → yeni tip, (int roomTypeId) → var olan tipi düzenleme
public partial class frmRoomTypeEdit : Form
{
    private readonly RoomManager _roomManager = new RoomManager();
    private readonly int _roomTypeId;  // 0 = yeni oda tipi
    private DateTime _createdDate;     // Düzenlemede kaydın ilk oluşturulma tarihi korunur

    // Liste formu kaydedilen tipi seçip durum çubuğuna yazabilsin diye
    public int SavedRoomTypeId { get; private set; }
    public string SavedRoomTypeName { get; private set; } = string.Empty;

    // Yeni oda tipi: ortak hazırlık burada yapılır
    public frmRoomTypeEdit()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPrimaryButton(btnSave);
        Theme.ApplyToSecondaryButton(btnCancel);
        nudMaxGuests.Minimum = RoomType.MinCapacity; // Sınırlar formda tekrar yazılmaz, modelin sabitinden gelir
        nudMaxGuests.Maximum = RoomType.MaxCapacity;
        Text = "Yeni Oda Tipi";
    }

    // Düzenleme: Id constructor ile gelir (4_Wnd Yöntem 1); : this() ortak hazırlığı tekrar yazmadan çalıştırır
    public frmRoomTypeEdit(int roomTypeId) : this()
    {
        _roomTypeId = roomTypeId;
        Text = "Oda Tipi Düzenle";
    }

    // Kategori listesini doldurur; düzenlemede kaydın bilgilerini kontrollere yazar. Yüklenemezse pencere kapanır
    private void frmRoomTypeEdit_Load(object sender, EventArgs e)
    {
        try
        {
            cmbCategory.DataSource = EnumItems.RoomCategories(); // DataSource verilince ilk kategori seçili gelir
            if (_roomTypeId != 0)
            {
                FillForm(GetRoomTypeToEdit());
            }
            Theme.ApplyToHeader(pnlHeader, lblHeader, Text); // Başlık şeridi: Text ayarlandıktan sonra, aynı metin
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
            Close(); // Veri gelmediyse boş formla devam edilmez
        }
    }

    // Düzenlenecek oda tipi; bu arada silinmişse kullanıcıya anlaşılır bir uyarı verilir
    private RoomType GetRoomTypeToEdit()
    {
        var roomType = _roomManager.GetRoomType(_roomTypeId);
        if (roomType == null)
        {
            throw new BusinessRuleException("Oda tipi bulunamadı. Silinmiş olabilir; listeyi yenileyin.");
        }
        return roomType;
    }

    // Oda tipinin bilgilerini kontrollere yazar
    private void FillForm(RoomType roomType)
    {
        Text = $"Oda Tipi Düzenle — {roomType.Name}";
        txtName.Text = roomType.Name;
        ComboHelper.SelectComboItem(cmbCategory, roomType.Category);
        nudBasePrice.Value = roomType.BasePrice;
        nudMaxGuests.Value = roomType.MaxGuests;
        txtDescription.Text = roomType.Description;
        _createdDate = roomType.CreatedDate;
    }

    // Kontrollerdeki değerlerden YENİ bir oda tipi nesnesi kurar
    private RoomType ReadRoomType()
    {
        var roomType = new RoomType
        {
            Id = _roomTypeId,
            Name = txtName.Text.Trim(),
            Category = ((ComboItem<RoomCategory>)cmbCategory.SelectedItem!).Value,
            BasePrice = nudBasePrice.Value,
            MaxGuests = (int)nudMaxGuests.Value,
            Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim() // Boş açıklama NULL saklanır
        };
        if (_roomTypeId != 0)
        {
            roomType.CreatedDate = _createdDate; // Yeni nesnenin constructor'ı bugünü yazar; düzenlemede eski tarih korunmalı
        }
        return roomType;
    }

    // Fiyata rakam ve virgül yazılır; nokta virgüle çevrilir ("1500.50" binlik sayılıp 150.050 olmasın)
    private void nudBasePrice_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowDecimal(e);
    }

    // Kapasiteye sadece rakam yazılır
    private void nudMaxGuests_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowDigits(e);
    }

    // Kategori değişince fiyat kuralı etiketi güncellenir
    private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbCategory.SelectedItem == null)
        {
            return; // Liste doldurulurken kısa bir an seçim olmayabilir
        }
        var category = ((ComboItem<RoomCategory>)cmbCategory.SelectedItem).Value;
        lblPriceRule.Text = $"Fiyat kuralı: {category.ToPriceRuleText()}";
    }

    // Kontrolleri okur, Manager ile ekler veya günceller (11_CRUD Create/Update). Hata olursa pencere açık kalır
    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            var roomType = ReadRoomType();
            if (_roomTypeId == 0)
            {
                _roomManager.AddRoomType(roomType);
            }
            else
            {
                _roomManager.UpdateRoomType(roomType);
            }
            SavedRoomTypeId = roomType.Id; // Yeni kayıtta Id'yi EF Core SaveChanges sonrası doldurur
            SavedRoomTypeName = roomType.Name;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }
}
