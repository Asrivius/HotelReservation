// Arda Çağdaş Elmalı — Oda Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Oda ekleme/düzenleme penceresi; ShowDialog ile açılır, kayıt başarılıysa DialogResult.OK döner (4_Wnd).
// İki constructor (overloading): parametresiz → yeni oda, (int roomId) → var olan odayı düzenleme
public partial class frmRoomEdit : Form
{
    private const string ImageFilter = "Resimler|*.jpg;*.jpeg;*.png";
    private const string ImageDialogTitle = "Oda fotoğrafı seç";
    private const int BytesPerMegabyte = 1024 * 1024;

    private readonly RoomManager _roomManager = new RoomManager();
    private readonly int _roomId; // 0 = yeni oda
    private byte[]? _imageBytes;  // Seçilen fotoğraf; Kaydet'te odaya atanır

    // Liste formu kaydedilen odayı seçip durum çubuğuna yazabilsin diye
    public int SavedRoomId { get; private set; }
    public string SavedRoomNumber { get; private set; } = string.Empty;

    // Yeni oda: ortak hazırlık burada yapılır
    public frmRoomEdit()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPrimaryButton(btnSave);
        Theme.ApplyToSecondaryButton(btnSelectImage);
        Theme.ApplyToSecondaryButton(btnClearImage);
        Theme.ApplyToSecondaryButton(btnCancel);
        nudFloor.Minimum = RoomManager.MinFloor; // Sınırlar formda tekrar yazılmaz, Manager'ın sabitinden gelir
        nudFloor.Maximum = RoomManager.MaxFloor;
        txtRoomNumber.MaxLength = RoomManager.RoomNumberMaxLength;
        Text = "Yeni Oda";
    }

    // Düzenleme: odanın Id'si constructor ile gelir (4_Wnd Yöntem 1); : this() ortak hazırlığı tekrar yazmadan çalıştırır
    public frmRoomEdit(int roomId) : this()
    {
        _roomId = roomId;
        Text = "Oda Düzenle";
    }

    // Listeleri doldurur; düzenlemede odanın bilgilerini kontrollere yazar. Yüklenemezse pencere kapanır
    private void frmRoomEdit_Load(object sender, EventArgs e)
    {
        try
        {
            FillLists();
            if (_roomId == 0)
            {
                ComboHelper.SelectComboItem(cmbStatus, RoomStatus.Available); // Yeni oda varsayılan olarak Müsait
            }
            else
            {
                FillForm(GetRoomToEdit());
            }
            Theme.ApplyToHeader(pnlHeader, lblHeader, Text); // Başlık şeridi: Text ayarlandıktan sonra, aynı metin
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
            Close(); // Veri gelmediyse boş formla devam edilmez
        }
    }

    // Oda tipi, durum ve özellik listelerini Manager'dan doldurur
    private void FillLists()
    {
        cmbRoomType.DisplayMember = "Name"; // Ekranda görünen property
        cmbRoomType.ValueMember = "Id";     // SelectedValue'nun döndüreceği property
        cmbRoomType.DataSource = _roomManager.GetRoomTypes();

        cmbStatus.DataSource = EnumItems.RoomStatuses(false); // Dolu yok: oda elle Dolu yapılamaz. DisplayMember yok: ComboItem.ToString() Türkçe metni verir

        clbAmenities.DisplayMember = "Name";
        foreach (var amenity in _roomManager.GetAmenities())
        {
            clbAmenities.Items.Add(amenity);
        }
    }

    // Düzenlenecek oda; bu arada silinmişse kullanıcıya anlaşılır bir uyarı verilir
    private Room GetRoomToEdit()
    {
        var room = _roomManager.GetRoom(_roomId);
        if (room == null)
        {
            throw new BusinessRuleException("Oda bulunamadı. Silinmiş olabilir; listeyi yenileyin.");
        }
        return room;
    }

    // Odanın bilgilerini kontrollere yazar
    private void FillForm(Room room)
    {
        Text = $"Oda Düzenle — {room.RoomNumber}";
        txtRoomNumber.Text = room.RoomNumber;
        nudFloor.Value = room.Floor;
        cmbRoomType.SelectedValue = room.RoomTypeId;
        ShowStatus(room.Status);
        CheckAmenities(room);
        ShowImage(room.Image);
        _imageBytes = room.Image;
    }

    // Odanın durumunu seçer. Dolu odada liste Dolu'yu da içerecek şekilde yeniden dolar ve kilitlenir:
    // konaklayan misafir varken durum rezervasyondan değişir, elle değiştirilmez (Manager kuralı ekranda da görünsün)
    private void ShowStatus(RoomStatus status)
    {
        if (status == RoomStatus.Occupied)
        {
            cmbStatus.DataSource = EnumItems.RoomStatuses(true);
            cmbStatus.Enabled = false;
        }
        ComboHelper.SelectComboItem(cmbStatus, status);
    }

    // Odanın sahip olduğu özellikleri listede işaretler
    private void CheckAmenities(Room room)
    {
        for (int i = 0; i < clbAmenities.Items.Count; i++)
        {
            var amenity = (Amenity)clbAmenities.Items[i];
            clbAmenities.SetItemChecked(i, HasAmenity(room, amenity.Id));
        }
    }

    // Oda bu özelliğe sahip mi? (Id ile karşılaştırılır; nesneler farklı sorgulardan geldiği için aynı örnek değildir)
    private static bool HasAmenity(Room room, int amenityId)
    {
        foreach (var amenity in room.Amenities)
        {
            if (amenity.Id == amenityId)
            {
                return true;
            }
        }
        return false;
    }

    // Fotoğrafı PictureBox'ta gösterir; resim yoksa kutu boş kalır ve Kaldır pasif olur
    private void ShowImage(byte[]? bytes)
    {
        var image = ImageHelper.ToImage(bytes); // Geçersiz dosyada hata burada çıkar, ekrandaki resim bozulmaz
        picImage.Image?.Dispose();              // Önceki resim bellekte kalmasın
        picImage.Image = image;
        btnClearImage.Enabled = bytes != null;
    }

    // Dosyayı okumadan önce boyutunu kontrol eder, sonra fotoğrafı gösterir ve saklar
    private void LoadImageFile(string path)
    {
        if (ImageHelper.GetFileSize(path) > RoomManager.MaxImageBytes)
        {
            MessageHelper.ShowWarning($"Seçilen dosya çok büyük. Fotoğraf en fazla {RoomManager.MaxImageBytes / BytesPerMegabyte} MB olabilir.");
            return;
        }
        var bytes = ImageHelper.ReadFile(path);
        ShowImage(bytes);
        _imageBytes = bytes; // Resim geçerliyse saklanır (ShowImage hata verirse buraya gelinmez)
    }

    // Kontrollerdeki değerlerden YENİ bir oda nesnesi kurar (GetRoom'dan gelen ilişkili nesne Manager'a gönderilmez)
    private Room ReadRoom()
    {
        return new Room
        {
            Id = _roomId,
            RoomNumber = txtRoomNumber.Text,
            Floor = (int)nudFloor.Value,
            RoomTypeId = GetSelectedRoomTypeId(),
            Status = ((ComboItem<RoomStatus>)cmbStatus.SelectedItem!).Value,
            Image = _imageBytes
        };
    }

    // Seçili oda tipinin Id'si; liste boşsa 0 (Manager "oda tipi seçin" uyarısı verir)
    private int GetSelectedRoomTypeId()
    {
        if (cmbRoomType.SelectedValue == null)
        {
            return 0;
        }
        return (int)cmbRoomType.SelectedValue;
    }

    // İşaretli özelliklerin Id listesi (N:M ara tabloya yazılacak)
    private List<int> GetCheckedAmenityIds()
    {
        var amenityIds = new List<int>();
        foreach (Amenity amenity in clbAmenities.CheckedItems)
        {
            amenityIds.Add(amenity.Id);
        }
        return amenityIds;
    }

    // Oda numarasına sadece rakam yazılır. Arayüzde ilk süzgeç; asıl kontrol Manager'da
    private void txtRoomNumber_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowDigits(e);
    }

    // Kata sadece rakam yazılır ("1.5" yazılıp 15 olmasın)
    private void nudFloor_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowDigits(e);
    }

    // OpenFileDialog ile fotoğraf seçtirir (2-3-4_Wnd diyaloglar)
    private void btnSelectImage_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog();
        dialog.Filter = ImageFilter;
        dialog.Title = ImageDialogTitle;
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }
        try
        {
            LoadImageFile(dialog.FileName);
        }
        catch (ArgumentException) // Image.FromStream resim olmayan dosyada bu hatayı verir
        {
            MessageHelper.ShowWarning("Seçilen dosya geçerli bir resim değil.");
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Fotoğrafı kaldırır; kaydedilince odanın resmi silinir
    private void btnClearImage_Click(object sender, EventArgs e)
    {
        _imageBytes = null;
        ShowImage(null);
    }

    // Kontrolleri okur, Manager ile ekler veya günceller (11_CRUD Create/Update). Hata olursa pencere açık kalır
    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            var room = ReadRoom();
            if (_roomId == 0)
            {
                _roomManager.AddRoom(room, GetCheckedAmenityIds());
            }
            else
            {
                _roomManager.UpdateRoom(room, GetCheckedAmenityIds());
            }
            SavedRoomId = room.Id; // Yeni odada Id'yi EF Core SaveChanges sonrası doldurur
            SavedRoomNumber = room.RoomNumber;
            DialogResult = DialogResult.OK; // Modal pencere kendiliğinden kapanır
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }
}
