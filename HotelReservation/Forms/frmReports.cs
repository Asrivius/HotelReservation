// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Helpers;
using HotelReservation.Models;
using HotelReservation.Services;

namespace HotelReservation.Forms;

// Raporlar (MDI alt pencere): her sekme bir JOIN raporu, salt okunur.
// Form sadece kontrolleri doldurur/okur; sorgular ReportRepository'de, kurallar ReportManager'da.
// Raporlar async çalışır: sorgu sürerken pencere donmaz (14 Aralık dersi). Olay metotları async void, çünkü olay imzası void olmak zorunda
public partial class frmReports : Form
{
    private const string AllItemsText = "Tümü";                 // Filtre ComboBox'larının "filtre yok" seçeneği
    private const string NoRecordText = "Kayıt bulunamadı.";
    private const int DefaultPeriodDays = 30;                   // Raporlar açılışta son 30 günü gösterir
    private const string RoomRevenueSourceNote = " · Giriş tarihine göre; tutarlar kesilen faturalardan alınır"; // Oda bazlı gelir özetinin sonuna eklenir
    // Durum çubuğunda sonucun önüne yazılan rapor adları
    private const string RoomRevenueName = "Oda bazlı gelir";
    private const string GuestSpendingName = "Misafir harcamaları";
    private const string ServiceSalesName = "Hizmet satışları";
    private const string InvoicesName = "Faturalar";
    private const string OccupancyName = "Doluluk";

    private readonly ReportManager _reportManager = new ReportManager();
    private readonly RoomManager _roomManager = new RoomManager();
    private bool _isFirstReportShown; // Pencere açılırken sekme değişirse rapor iki kez çalışmasın

    // Tasarımcı kontrolleri yüklendikten sonra tema uygulanır; veri Load olayında yüklenir
    public frmReports()
    {
        InitializeComponent();
        ApplyTheme();
        nudOccupancyDays.Maximum = ReportManager.MaxOccupancyDays;
    }

    // Formun, beş grid'in ve beş "Göster" butonunun görünümünü ayarlar
    private void ApplyTheme()
    {
        Theme.ApplyToForm(this);
        Theme.ApplyToPanel(pnlRoomFilter);
        Theme.ApplyToPanel(pnlGuestFilter);
        Theme.ApplyToPanel(pnlServiceFilter);
        Theme.ApplyToPanel(pnlInvoiceFilter);
        Theme.ApplyToPanel(pnlOccupancyFilter);
        Theme.ApplyToGrid(dgvRoomRevenue);
        Theme.ApplyToGrid(dgvGuestSpending);
        Theme.ApplyToGrid(dgvServiceSales);
        Theme.ApplyToGrid(dgvInvoices);
        Theme.ApplyToGrid(dgvOccupancy);
        Theme.ApplyToPrimaryButton(btnShowRoomRevenue);
        Theme.ApplyToPrimaryButton(btnShowGuestSpending);
        Theme.ApplyToPrimaryButton(btnShowServiceSales);
        Theme.ApplyToPrimaryButton(btnShowInvoices);
        Theme.ApplyToPrimaryButton(btnShowOccupancy);
    }

    // Pencere görünmeden önce filtreler doldurulur; rapor burada çalışmaz, çünkü menüden istenen sekme henüz seçilmemiştir
    private void frmReports_Load(object sender, EventArgs e)
    {
        FillRoomTypes();
        FillServiceCategories();
        SetDefaultDates();
    }

    // Pencere açılınca (Load ve ShowReport bittikten sonra) sadece seçili sekmenin raporu çalışır
    private async void frmReports_Shown(object sender, EventArgs e)
    {
        _isFirstReportShown = true;
        await ShowSelectedReportAsync();
    }

    // Sekme değişince o sekmenin raporu, ekrandaki filtrelerle çalışır (3_Wnd)
    private async void tabReports_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_isFirstReportShown)
        {
            return; // Pencere daha açılıyor: ilk raporu Shown olayı çalıştırır
        }
        await ShowSelectedReportAsync();
    }

    // Menüden seçilen raporun sekmesini açar; frmMain çağırır. Raporu kendisi çalıştırmaz, sekme olayı çalıştırır
    public void ShowReport(ReportType reportType)
    {
        tabReports.SelectedTab = reportType switch
        {
            ReportType.GuestSpending => tpgGuestSpending,
            ReportType.ServiceSales => tpgServiceSales,
            ReportType.Invoices => tpgInvoices,
            ReportType.Occupancy => tpgOccupancy,
            _ => tpgRoomRevenue // RoomRevenue ve None: ilk sekme
        };
    }

    // Oda tipi filtresi: "Tümü" (0) + veritabanındaki oda tipleri
    private void FillRoomTypes()
    {
        cmbRoomType.Items.Add(new ComboItem<int>(0, AllItemsText));
        cmbRoomType.SelectedIndex = 0;
        try
        {
            foreach (var roomType in _roomManager.GetRoomTypes())
            {
                cmbRoomType.Items.Add(new ComboItem<int>(roomType.Id, roomType.Name));
            }
        }
        catch (Exception ex)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Hizmet kategorisi filtresi: "Tümü" (None) + enum değerleri
    private void FillServiceCategories()
    {
        cmbServiceCategory.Items.Add(new ComboItem<ServiceCategory>(ServiceCategory.None, AllItemsText)); // Burada None = "filtre yok"
        foreach (var item in EnumItems.ServiceCategories())
        {
            cmbServiceCategory.Items.Add(item);
        }
        cmbServiceCategory.SelectedIndex = 0;
    }

    // Varsayılan aralık: son 30 gün. Doluluk raporu ileriye baktığı için bugünden başlar
    private void SetDefaultDates()
    {
        var today = DateTime.Today;
        var periodStart = today.AddDays(-DefaultPeriodDays);
        dtpRoomFrom.Value = periodStart;
        dtpRoomTo.Value = today;
        dtpGuestFrom.Value = periodStart;
        dtpGuestTo.Value = today;
        dtpServiceFrom.Value = periodStart;
        dtpServiceTo.Value = today;
        dtpInvoiceFrom.Value = periodStart;
        dtpInvoiceTo.Value = today;
        dtpOccupancyFrom.Value = today;
    }

    // Hangi sekmenin hangi raporu çalıştırdığı sadece burada yazar; sonuç durum çubuğunda gösterilir
    private async Task ShowSelectedReportAsync()
    {
        if (tabReports.SelectedTab == tpgRoomRevenue)
        {
            ShowReportStatus(RoomRevenueName, await ShowRoomRevenueAsync());
        }
        else if (tabReports.SelectedTab == tpgGuestSpending)
        {
            ShowReportStatus(GuestSpendingName, await ShowGuestSpendingAsync());
        }
        else if (tabReports.SelectedTab == tpgServiceSales)
        {
            ShowReportStatus(ServiceSalesName, await ShowServiceSalesAsync());
        }
        else if (tabReports.SelectedTab == tpgInvoices)
        {
            ShowReportStatus(InvoicesName, await ShowInvoicesAsync());
        }
        else
        {
            ShowReportStatus(OccupancyName, await ShowOccupancyAsync());
        }
    }

    // Oda Bazlı Gelir raporunu çalıştırır. Beş Show metodu aynı düzendedir: buton pasif → sorgu beklenir → sonuç yazılır → buton açılır.
    // Satır sayısını döndürür; hata olursa veya pencere kapandıysa null
    private async Task<int?> ShowRoomRevenueAsync()
    {
        if (!btnShowRoomRevenue.Enabled)
        {
            return null; // Bu rapor zaten çalışıyor
        }
        btnShowRoomRevenue.Enabled = false;
        try
        {
            var roomTypeId = ((ComboItem<int>)cmbRoomType.SelectedItem!).Value;
            var rows = await _reportManager.GetRoomRevenueAsync(dtpRoomFrom.Value, dtpRoomTo.Value, roomTypeId);
            return ShowResult(dgvRoomRevenue, lblRoomSummary, rows, $"{rows.Count} oda · Toplam: {_reportManager.SumTotals(rows).ToCurrency()}{RoomRevenueSourceNote}");
        }
        catch (Exception ex)
        {
            ShowReportError(ex);
            return null; // Durum çubuğuna sonuç yazılmaz
        }
        finally
        {
            EnableButton(btnShowRoomRevenue); // Rapor bitti veya hata verdi: buton her durumda açılır
        }
    }

    // Misafir Harcamaları raporunu çalıştırır
    private async Task<int?> ShowGuestSpendingAsync()
    {
        if (!btnShowGuestSpending.Enabled)
        {
            return null; // Bu rapor zaten çalışıyor
        }
        btnShowGuestSpending.Enabled = false;
        try
        {
            var rows = await _reportManager.GetGuestSpendingAsync(dtpGuestFrom.Value, dtpGuestTo.Value);
            return ShowResult(dgvGuestSpending, lblGuestSummary, rows, $"{rows.Count} misafir · Toplam: {_reportManager.SumTotals(rows).ToCurrency()}");
        }
        catch (Exception ex)
        {
            ShowReportError(ex);
            return null; // Durum çubuğuna sonuç yazılmaz
        }
        finally
        {
            EnableButton(btnShowGuestSpending); // Rapor bitti veya hata verdi: buton her durumda açılır
        }
    }

    // Hizmet Satışları raporunu çalıştırır
    private async Task<int?> ShowServiceSalesAsync()
    {
        if (!btnShowServiceSales.Enabled)
        {
            return null; // Bu rapor zaten çalışıyor
        }
        btnShowServiceSales.Enabled = false;
        try
        {
            var category = ((ComboItem<ServiceCategory>)cmbServiceCategory.SelectedItem!).Value;
            var rows = await _reportManager.GetServiceSalesAsync(dtpServiceFrom.Value, dtpServiceTo.Value, category);
            return ShowResult(dgvServiceSales, lblServiceSummary, rows, $"{rows.Count} hizmet · Toplam ciro: {_reportManager.SumTotals(rows).ToCurrency()}");
        }
        catch (Exception ex)
        {
            ShowReportError(ex);
            return null; // Durum çubuğuna sonuç yazılmaz
        }
        finally
        {
            EnableButton(btnShowServiceSales); // Rapor bitti veya hata verdi: buton her durumda açılır
        }
    }

    // Faturalar raporunu çalıştırır
    private async Task<int?> ShowInvoicesAsync()
    {
        if (!btnShowInvoices.Enabled)
        {
            return null; // Bu rapor zaten çalışıyor
        }
        btnShowInvoices.Enabled = false;
        try
        {
            var rows = await _reportManager.GetInvoicesAsync(dtpInvoiceFrom.Value, dtpInvoiceTo.Value, GetPaymentFilter());
            return ShowResult(dgvInvoices, lblInvoiceSummary, rows, $"{rows.Count} fatura · Toplam: {_reportManager.SumTotals(rows).ToCurrency()}");
        }
        catch (Exception ex)
        {
            ShowReportError(ex);
            return null; // Durum çubuğuna sonuç yazılmaz
        }
        finally
        {
            EnableButton(btnShowInvoices); // Rapor bitti veya hata verdi: buton her durumda açılır
        }
    }

    // Doluluk raporunu çalıştırır
    private async Task<int?> ShowOccupancyAsync()
    {
        if (!btnShowOccupancy.Enabled)
        {
            return null; // Bu rapor zaten çalışıyor
        }
        btnShowOccupancy.Enabled = false;
        try
        {
            var rows = await _reportManager.GetOccupancyAsync(dtpOccupancyFrom.Value, (int)nudOccupancyDays.Value);
            return ShowResult(dgvOccupancy, lblOccupancySummary, rows, $"Ortalama doluluk: {_reportManager.GetAverageOccupancy(rows):P0}");
        }
        catch (Exception ex)
        {
            ShowReportError(ex);
            return null; // Durum çubuğuna sonuç yazılmaz
        }
        finally
        {
            EnableButton(btnShowOccupancy); // Rapor bitti veya hata verdi: buton her durumda açılır
        }
    }

    // RadioButton seçimini filtreye çevirir: Ödendi = true, Ödenmedi = false, Tümü = null (bool? — filtre yok)
    private bool? GetPaymentFilter()
    {
        if (rdbPaid.Checked)
        {
            return true;
        }
        if (rdbUnpaid.Checked)
        {
            return false;
        }
        return null;
    }

    // Sonucu grid'e ve altındaki özet satırına yazar; sonuç boşsa mesaj kutusu yerine özet satırında bilgi verilir.
    // await sürerken kullanıcı pencereyi kapatmış olabilir: kapanan pencerenin kontrollerine yazılmaz
    // T: raporun satır sınıfı; beş rapor bu tek metodu kullanır (6_Jenerik)
    private int? ShowResult<T>(DataGridView grid, Label label, List<T> rows, string summary)
    {
        if (IsDisposed)
        {
            return null;
        }
        grid.DataSource = rows;
        label.Text = rows.Count == 0 ? NoRecordText : summary;
        return rows.Count;
    }

    // Rapor hatasını gösterir; pencere kapandıysa kullanıcı sonucu beklemiyordur, mesaj kutusu çıkmaz
    private void ShowReportError(Exception ex)
    {
        if (!IsDisposed)
        {
            MessageHelper.ShowException(ex);
        }
    }

    // Göster butonunu yeniden açar; pencere kapandıysa butona dokunulmaz
    private void EnableButton(Button button)
    {
        if (!IsDisposed)
        {
            button.Enabled = true;
        }
    }

    // Çalışan raporun sonucunu durum çubuğuna yazar (ör. "Oda bazlı gelir: 10 kayıt").
    // null: hata oldu (mesaj kutusu gösterildi), pencere kapandı veya rapor zaten çalışıyor; durum değişmez
    private void ShowReportStatus(string reportName, int? rowCount)
    {
        if (rowCount == null)
        {
            return;
        }
        SetStatus(rowCount == 0 ? $"{reportName}: kayıt bulunamadı" : $"{reportName}: {rowCount} kayıt");
    }

    // İşlem sonucunu ana pencerenin durum çubuğuna yazar (alt pencere değilse bir şey yapmaz)
    private void SetStatus(string message)
    {
        (MdiParent as frmMain)?.SetStatus(message);
    }

    // Oda Bazlı Gelir → Göster. Buton açık sekmede durduğu için beş buton da seçili sekmenin raporunu çalıştırır
    private async void btnShowRoomRevenue_Click(object sender, EventArgs e)
    {
        await ShowSelectedReportAsync();
    }

    // Misafir Harcamaları → Göster
    private async void btnShowGuestSpending_Click(object sender, EventArgs e)
    {
        await ShowSelectedReportAsync();
    }

    // Hizmet Satışları → Göster
    private async void btnShowServiceSales_Click(object sender, EventArgs e)
    {
        await ShowSelectedReportAsync();
    }

    // Faturalar → Göster
    private async void btnShowInvoices_Click(object sender, EventArgs e)
    {
        await ShowSelectedReportAsync();
    }

    // Doluluk → Göster
    private async void btnShowOccupancy_Click(object sender, EventArgs e)
    {
        await ShowSelectedReportAsync();
    }

    // Gün sayısına sadece rakam yazılır
    private void nudOccupancyDays_KeyPress(object sender, KeyPressEventArgs e)
    {
        InputFilter.AllowDigits(e);
    }

    // Hücre çizilmeden önce çalışır: ödenmemiş fatura kırmızı yazılır (frmInvoices ile aynı görünüm)
    private void dgvInvoices_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        Theme.ApplyUnpaidInvoiceStyle(dgvInvoices, e);
    }
}
