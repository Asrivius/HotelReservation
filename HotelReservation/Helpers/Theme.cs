// Taha Andız — Ortak Çekirdek

using HotelReservation.Models;

namespace HotelReservation.Helpers;

// Uygulamanın renk ve yazı tipleri tek yerden gelir; formlar görünümü buradan alır (static sınıf: 9_Sınıf_Türleri)
public static class Theme
{
    // Color ve Font const olamaz: const sadece derleme anında bilinen basit tiplerde olur (sayı, metin).
    // static readonly → değer çalışma anında bir kez atanır, sonra değiştirilemez
    public static readonly Color Primary = Color.FromArgb(31, 78, 121);            // Lacivert: başlıklar, grid başlığı, ana butonlar
    public static readonly Color PrimaryText = Color.White;                        // Primary üzerindeki yazı
    public static readonly Color Background = Color.FromArgb(230, 235, 241);       // Form zemini: düz beyaz yerine açık gri-mavi
    public static readonly Color PanelBack = Color.FromArgb(214, 223, 233);        // Filtre ve buton şeritleri (zeminden bir ton koyu)
    public static readonly Color CardBack = Color.White;                           // Grid, özet ve detay kutuları beyaz kart gibi öne çıksın
    public static readonly Color MdiBackground = Color.FromArgb(160, 177, 196);    // Ana pencerenin boş alanı
    public static readonly Color GridAlternateRow = Color.FromArgb(235, 241, 247); // Grid'de satır aralama
    public static readonly Color Danger = Color.FromArgb(192, 57, 43);             // Sil butonu
    public static readonly Color DisabledButton = Color.FromArgb(188, 196, 206);   // Pasif buton: şeritten ve form zemininden belirgin koyu gri
    public static readonly Color DisabledBorder = Color.FromArgb(160, 170, 182);   // Pasif ikincil butonun kenarlığı (lacivert kalıp aktif sanılmasın)
    public static readonly Color SecondaryBack = Color.White;                      // İkincil buton zemini

    private const string FontName = "Segoe UI";
    public static readonly Font DefaultFont = new Font(FontName, 10F);                // Tüm formlar
    public static readonly Font TitleFont = new Font(FontName, 12F, FontStyle.Bold);  // Başlık etiketleri

    private const int SecondaryBorderSize = 1; // İkincil buton kenarlığı (piksel)

    // Formun arka plan rengini ve yazı tipini verir; içindeki kontroller yazı tipini formdan devralır
    public static void ApplyToForm(Form form)
    {
        form.BackColor = Background;
        form.Font = DefaultFont;
    }

    // Grid kurallarının hepsi burada: salt okunur, tam satır seçimi, tek seçim, renkli başlık
    public static void ApplyToGrid(DataGridView grid)
    {
        grid.AutoGenerateColumns = false; // Sütunlar Designer'da tanımlı; DataSource verilince EF/model property'leri otomatik sütun olmasın
        grid.ReadOnly = true;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = CardBack;
        grid.EnableHeadersVisualStyles = false; // Açık kalırsa Windows teması başlık rengini ezer, verdiğimiz renk görünmez
        grid.ColumnHeadersDefaultCellStyle.BackColor = Primary;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = PrimaryText;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary; // Seçili hücrenin başlığı renk değiştirmesin
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = PrimaryText;
        grid.AlternatingRowsDefaultCellStyle.BackColor = GridAlternateRow;
    }

    // Filtre ve buton şeritleri zeminden bir ton koyu olur; form katmanlı görünsün
    public static void ApplyToPanel(Panel panel)
    {
        panel.BackColor = PanelBack;
    }

    // Özet ve detay kutuları beyaz kart gibi zeminden ayrılır
    public static void ApplyToCard(Control control)
    {
        control.BackColor = CardBack;
    }

    // Düzenleme pencerelerinin üstündeki lacivert başlık şeridi: beyaz, kalın yazı; metin formun başlığıyla aynı
    public static void ApplyToHeader(Panel panel, Label label, string text)
    {
        panel.BackColor = Primary;
        label.ForeColor = PrimaryText;
        label.Font = TitleFont;
        label.Text = text;
    }

    // Kaydet gibi ana işlem butonlarını lacivert ve düz yapar
    public static void ApplyToPrimaryButton(Button button)
    {
        ApplyFlatStyle(button, Primary, PrimaryText);
    }

    // Sil butonunu kırmızı yapar; kullanıcı tehlikeli işlemi rengiyle ayırt etsin
    public static void ApplyToDangerButton(Button button)
    {
        ApplyFlatStyle(button, Danger, PrimaryText);
    }

    // İkincil işlemler (Düzenle, Yenile, Vazgeç vb.): beyaz zemin, lacivert yazı ve 1 px lacivert kenarlık.
    // Ana işlemden ayırt edilsin ama sönük de durmasın
    public static void ApplyToSecondaryButton(Button button)
    {
        button.FlatAppearance.BorderSize = SecondaryBorderSize; // Kenar rengi UpdateButtonColor'da verilir (pasifken gri)
        ApplyFlatStyle(button, SecondaryBack, Primary);
    }

    // Üç buton metodunun ortak kısmı: düz görünüm, verilen zemin ve yazı rengi (kod tekrarı olmasın)
    private static void ApplyFlatStyle(Button button, Color backColor, Color foreColor)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = backColor;
        button.ForeColor = foreColor; // Pasifken Windows yazıyı kendisi gri çizer
        button.Tag = backColor; // Asıl renk saklanır; buton pasifken gri olsa da geri dönebilsin
        button.EnabledChanged += Button_EnabledChanged;
        UpdateButtonColor(button); // Designer'da pasif başlayan butonlar için (henüz EnabledChanged çalışmadı)
    }

    // Ödenmemiş faturanın satırını kırmızı yazar (CellFormatting olayından çağrılır).
    // Fatura listesi ve fatura raporu aynı görünümü kullanır; kod iki formda tekrar etmesin
    public static void ApplyUnpaidInvoiceStyle(DataGridView grid, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return; // Başlık satırı
        }
        var item = grid.Rows[e.RowIndex].DataBoundItem as InvoiceListItem;
        if (item != null && !item.IsPaid)
        {
            e.CellStyle.ForeColor = Danger;
        }
    }

    // Düz (Flat) buton pasifken renkli kalır ve aktif sanılır; bu yüzden durum değişince rengi biz değiştiririz
    private static void Button_EnabledChanged(object? sender, EventArgs e)
    {
        UpdateButtonColor((Button)sender!);
    }

    // Aktif buton Tag'de saklanan kendi rengini, pasif buton gri rengi alır.
    // İkincil butonda (beyaz zemin) kenar da pasifken gri olur. Yazı rengine dokunulmaz: Windows pasif yazıyı zaten gri çizer
    private static void UpdateButtonColor(Button button)
    {
        button.BackColor = button.Enabled ? (Color)button.Tag! : DisabledButton;
        if ((Color)button.Tag! == SecondaryBack) // BorderSize'a bakılmaz: düz butonda varsayılan kenarlık zaten 1 px
        {
            button.FlatAppearance.BorderColor = button.Enabled ? Primary : DisabledBorder; // Flat butonun kenar rengi FlatAppearance'tan verilir
        }
    }
}
