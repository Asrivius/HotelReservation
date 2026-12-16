// Mümin Yılmazer — Rezervasyon Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Rezervasyon ekleme/düzenleme penceresi; ShowDialog ile açılır, kayıt başarılıysa DialogResult.OK döner (4_Wnd).
// İki constructor (overloading): parametresiz → yeni rezervasyon, (int reservationId) → var olanı düzenleme
public partial class frmReservationEdit : Form
{
    private const string SelectRoomText = "Fiyatı görmek için oda seçin."; // Oda seçilmemişken fiyat önizlemesinin yerine

    private readonly ReservationManager _reservationManager = new ReservationManager();
    private readonly GuestManager _guestManager = new GuestManager();
    private readonly RoomManager _roomManager = new RoomManager();
    private readonly int _reservationId;    // 0 = yeni rezervasyon
    private DateTime _createdDate;          // Düzenlemede kaydın ilk oluşturulma tarihi korunur
    private bool _isLoading = true;         // Form dolarken değişim olayları yarım değerlerle fiyat hesaplamasın

    // Liste formu kaydedilen rezervasyonu seçebilsin diye
    public int SavedReservationId { get; private set; }

    // Yeni rezervasyon: ortak hazırlık burada yapılır
    public frmReservationEdit()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPrimaryButton(btnSave);
        Theme.ApplyToSecondaryButton(btnNewGuest);
        Theme.ApplyToSecondaryButton(btnCancel);
        lblTotal.Font = Theme.TitleFont;
        lblInvoiceLock.ForeColor = Theme.Danger;
        Text = "Yeni Rezervasyon";
    }

    // Düzenleme: Id constructor ile gelir (4_Wnd Yöntem 1); : this() ortak hazırlığı tekrar yazmadan çalıştırır
    public frmReservationEdit(int reservationId) : this()
    {
        _reservationId = reservationId;
        Text = "Rezervasyon Düzenle";
    }

    // Sıra önemli: önce listeler, sonra kayıt, en son fiyat önizlemesi. Yüklenemezse pencere kapanır
    private void frmReservationEdit_Load(object sender, EventArgs e)
    {
        try
        {
            FillLists();
            if (_reservationId == 0)
            {
                SetDefaults();
            }
            else
            {
                FillForm(GetReservationToEdit());
            }
            _isLoading = false; // Artık bütün kontroller dolu; değişim olayları çalışabilir
            ShowPriceRule();
            UpdatePricePreview();
            Theme.ApplyToHeader(pnlHeader, lblHeader, Text); // Başlık şeridi: Text ayarlandıktan sonra, aynı metin
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
            Close(); // Veri gelmediyse boş formla devam edilmez
        }
    }

    // Misafir ve oda listelerini doldurur; durum listesi kaydın durumuna bağlı olduğu için FillStatuses'ta dolar
    private void FillLists()
    {
        FillGuests();

        cmbRoom.DisplayMember = "DisplayText"; // Ekranda görünen property
        cmbRoom.ValueMember = "Id";            // SelectedValue'nun döndüreceği property
        cmbRoom.DataSource = _roomManager.GetRoomList(string.Empty, RoomStatus.None); // None = bütün odalar
    }

    // Sadece şu anki durumdan geçilebilecek durumları listeler; tablo Manager'dan okunur, formda tekrar yazılmaz
    private void FillStatuses(ReservationStatus current)
    {
        var allowed = ReservationManager.GetAllowedStatuses(current);
        cmbStatus.DataSource = EnumItems.ReservationStatuses(allowed); // DisplayMember yok: ComboItem.ToString() Türkçe metni verir
    }

    // Misafir listesini doldurur; "Yeni…" ile misafir eklenince tekrar çağrılır
    private void FillGuests()
    {
        cmbGuest.DisplayMember = "DisplayText";
        cmbGuest.ValueMember = "Id";
        cmbGuest.DataSource = _guestManager.GetGuestList(string.Empty);
    }

    // Yeni kaydın başlangıç değerleri: misafir ve oda boş (kullanıcı bilerek seçsin), bugün giriş, yarın çıkış, durum Onaylandı
    private void SetDefaults()
    {
        dtpCheckIn.MinDate = DateTime.Today; // Yönlendirme; asıl kontrol Manager'da. Düzenlemede konmaz, geçmiş kayıtlar açılabilsin
        dtpCheckIn.MaxDate = DateTime.Today.AddDays(ReservationManager.MaxDaysAhead);
        dtpCheckIn.Value = DateTime.Today;
        dtpCheckOut.Value = DateTime.Today.AddDays(1);
        FillStatuses(ReservationStatus.None); // None = yeni kayıt
        ComboHelper.SelectComboItem(cmbStatus, ReservationStatus.Confirmed);
        cmbGuest.SelectedIndex = -1;
        cmbRoom.SelectedIndex = -1;
    }

    // Düzenlenecek rezervasyon; bu arada silinmişse kullanıcıya anlaşılır bir uyarı verilir
    private Reservation GetReservationToEdit()
    {
        var reservation = _reservationManager.GetReservation(_reservationId);
        if (reservation == null)
        {
            throw new BusinessRuleException(MessageHelper.ReservationNotFound);
        }
        return reservation;
    }

    // Rezervasyonun bilgilerini kontrollere yazar
    private void FillForm(Reservation reservation)
    {
        Text = $"Rezervasyon Düzenle — {reservation.Guest.FullName}";
        cmbGuest.SelectedValue = reservation.GuestId;
        cmbRoom.SelectedValue = reservation.RoomId;
        dtpCheckIn.Value = reservation.CheckInDate;
        dtpCheckOut.Value = reservation.CheckOutDate;
        UpdateGuestLimit(); // Önce odanın sınırı, sonra kişi sayısı: sınırdan büyük değer NumericUpDown'da hata verir
        nudGuestCount.Maximum = Math.Max(nudGuestCount.Maximum, reservation.GuestCount); // Kapasite sonradan düştüyse kayıttaki sayı kırpılmasın
        nudGuestCount.Value = reservation.GuestCount;
        FillStatuses(reservation.Status);
        ComboHelper.SelectComboItem(cmbStatus, reservation.Status);
        txtNote.Text = reservation.Note;
        _createdDate = reservation.CreatedDate;
        if (reservation.Invoice != null)
        {
            LockInvoicedFields();
        }
    }

    // Faturası kesilmiş rezervasyonda nottan başka her alan kapatılır (Manager'daki kural ekranda da görünsün)
    private void LockInvoicedFields()
    {
        lblInvoiceLock.Visible = true;
        cmbGuest.Enabled = false;
        btnNewGuest.Enabled = false;
        cmbStatus.Enabled = false;
        cmbRoom.Enabled = false;
        dtpCheckIn.Enabled = false;
        dtpCheckOut.Enabled = false;
        nudGuestCount.Enabled = false;
    }

    // Kişi sayısının üst sınırı seçili odanın kapasitesidir; değer büyükse NumericUpDown onu kendisi sınıra çeker
    private void UpdateGuestLimit()
    {
        var room = cmbRoom.SelectedItem as RoomListItem;
        if (room != null)
        {
            nudGuestCount.Maximum = room.MaxGuests;
        }
    }

    // Seçili odanın kategorisine ait fiyat kuralını yazar; hata olursa etiket boş kalır
    private void ShowPriceRule()
    {
        lblPriceRule.Text = string.Empty;
        try
        {
            var room = _roomManager.GetRoom(GetSelectedId(cmbRoom));
            if (room != null)
            {
                lblPriceRule.Text = $"Fiyat kuralı: {room.RoomType.Category.ToPriceRuleText()}";
            }
        }
        catch (Exception)
        {
            lblPriceRule.Text = string.Empty; // Önizleme sessizce temizlenir; asıl uyarı kaydederken verilir
        }
    }

    // Anlık fiyat önizlemesi: oda, tarih veya kişi sayısı her değiştiğinde çalışır
    private void UpdatePricePreview()
    {
        if (GetSelectedId(cmbRoom) == 0)
        {
            ShowPreviewMessage(SelectRoomText, ForeColor); // Yeni kayıtta oda boş başlar
            return;
        }
        var stay = new DateRange(dtpCheckIn.Value, dtpCheckOut.Value); // Tarih kontrolü ve gece sayısı struct'tan gelir
        var warning = GetStayWarning(stay);
        if (warning != null)
        {
            ShowPreviewMessage(warning, Theme.Danger);
            return;
        }
        lblTotal.ForeColor = ForeColor; // Uyarı kırmızısı kalmasın
        lblNights.Text = $"Konaklama: {stay}";
        try
        {
            var total = _reservationManager.CalculateRoomTotal(GetSelectedId(cmbRoom), stay.Start, stay.End, (int)nudGuestCount.Value);
            lblTotal.Text = $"{stay.Nights} gece — {total.ToCurrency()}";
        }
        catch (Exception)
        {
            lblTotal.Text = string.Empty; // Önizleme sessizce temizlenir; asıl uyarı kaydederken verilir
        }
    }

    // Fiyat yerine bilgi veya uyarı metni gösterir; gece sayısı etiketi boşalır
    private void ShowPreviewMessage(string text, Color color)
    {
        lblNights.Text = string.Empty;
        lblTotal.ForeColor = color;
        lblTotal.Text = text;
    }

    // Tarih aralığı fiyat gösterilemeyecek durumdaysa uyarı metni, sorun yoksa null döner.
    // Önizleme kullanıcıyı erkenden uyarır; kaydetme kuralı yine Manager'dadır
    private static string? GetStayWarning(DateRange stay)
    {
        if (!stay.IsValid)
        {
            return "Çıkış tarihi girişten sonra olmalıdır.";
        }
        if (stay.Nights > ReservationManager.MaxNights)
        {
            return $"En fazla {ReservationManager.MaxNights} gece seçilebilir.";
        }
        return null;
    }

    // ComboBox'ta seçili kaydın Id'si; liste boşsa 0 (Manager "seçin" uyarısı verir)
    private static int GetSelectedId(ComboBox comboBox)
    {
        if (comboBox.SelectedValue == null)
        {
            return 0;
        }
        return (int)comboBox.SelectedValue;
    }

    // Kontrollerdeki değerlerden YENİ bir rezervasyon nesnesi kurar.
    // GetReservation'dan gelen ilişkili nesne gönderilmez: EF Core misafiri ve odayı da güncellemeye çalışırdı (Repository kuralı)
    private Reservation ReadReservation()
    {
        var reservation = new Reservation
        {
            Id = _reservationId,
            GuestId = GetSelectedId(cmbGuest),
            RoomId = GetSelectedId(cmbRoom),
            CheckInDate = dtpCheckIn.Value.Date,
            CheckOutDate = dtpCheckOut.Value.Date,
            GuestCount = (int)nudGuestCount.Value,
            Status = ((ComboItem<ReservationStatus>)cmbStatus.SelectedItem!).Value,
            Note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim() // Boş not NULL saklanır
        };
        if (_reservationId != 0)
        {
            reservation.CreatedDate = _createdDate; // Yeni nesnenin constructor'ı bugünü yazar; düzenlemede eski tarih korunmalı
        }
        return reservation;
    }

    // Yeni misafir: dialog içinden ikinci dialog açılır; kaydedilirse liste yenilenir ve yeni misafir seçilir
    private void btnNewGuest_Click(object sender, EventArgs e)
    {
        try
        {
            using var form = new frmGuestEdit();
            if (form.ShowDialog() == DialogResult.OK)
            {
                FillGuests();
                cmbGuest.SelectedValue = form.SavedGuestId;
            }
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Oda değişince kişi sınırı, fiyat kuralı ve tutar yenilenir
    private void cmbRoom_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }
        UpdateGuestLimit();
        ShowPriceRule();
        UpdatePricePreview();
    }

    // Kişi sayısına sadece rakam yazılır ("1.5" yazılıp 15 olmasın)
    private void nudGuestCount_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowDigits(e);
    }

    // Tarihler veya kişi sayısı değişince tutar yenilenir (dtpCheckIn, dtpCheckOut ve nudGuestCount aynı olayı kullanır)
    private void StayControl_ValueChanged(object sender, EventArgs e)
    {
        if (!_isLoading)
        {
            UpdatePricePreview();
        }
    }

    // Kontrolleri okur, Manager ile ekler veya günceller (11_CRUD Create/Update).
    // Çakışma, kapasite ve fatura uyarıları Manager'dan gelir; hata olursa pencere açık kalır
    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            var reservation = ReadReservation();
            if (_reservationId == 0)
            {
                _reservationManager.AddReservation(reservation);
            }
            else
            {
                _reservationManager.UpdateReservation(reservation);
            }
            SavedReservationId = reservation.Id; // Yeni kayıtta Id'yi EF Core SaveChanges sonrası doldurur
            DialogResult = DialogResult.OK;      // Modal pencere kendiliğinden kapanır
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }
}
