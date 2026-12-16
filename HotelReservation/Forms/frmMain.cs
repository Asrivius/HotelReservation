// Taha Andız — Ortak Çekirdek

using HotelReservation.Data;
using HotelReservation.Helpers;
using HotelReservation.Models;

namespace HotelReservation.Forms;

// Uygulamanın ana penceresi; diğer formlar bunun içinde MDI alt pencere olarak açılır
// MDI özelliği: Designer'daki mnuMain.MdiWindowListItem = mnuWindow → açık alt pencereler Pencere menüsünde otomatik listelenir
public partial class frmMain : Form
{
    private const string DateFormat = "dd MMMM yyyy dddd"; // Ör. 10 Aralık 2026 Perşembe

    // Ana formu oluşturur; tasarımcı kontrolleri yüklendikten sonra tema ve durum çubuğu ayarlanır
    public frmMain()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        ApplyMdiBackground();
        tslServer.Text = $"Sunucu: {ConnectionSettings.ServerDisplayName}";
        tslDate.Text = DateTime.Today.ToString(DateFormat);
    }

    // IsMdiContainer true olunca form içinde bir MdiClient kontrolü oluşur; alt pencereler onun üstünde durur.
    // Rengi ona verilmezse boş alan gri kalır, bu yüzden kontroller arasında MdiClient olanı buluruz
    private void ApplyMdiBackground()
    {
        foreach (Control control in Controls)
        {
            if (control is MdiClient) // is ile tür kontrolü: bu kontrol MdiClient mi?
            {
                control.BackColor = Theme.MdiBackground;
            }
        }
    }

    // Alt pencereler işlem sonucunu buraya yazar: (MdiParent as frmMain)?.SetStatus(...)
    public void SetStatus(string message)
    {
        tslStatus.Text = message;
    }

    // T tipinde bir alt pencere zaten açıksa öne getirir, değilse yenisini açar (aynı pencere iki kez açılmasın).
    // Formu döndürür; çağıran isterse üzerinde işlem yapar (ör. rapor sekmesini seçer)
    // where T : Form, new() → T bir form olmalı ve parametresiz constructor'ı olmalı (6_Jenerik)
    private T OpenChild<T>() where T : Form, new()
    {
        foreach (Form child in MdiChildren)
        {
            if (child is T openForm)
            {
                openForm.Activate(); // Zaten açık: yenisini açma, öne getir
                return openForm;
            }
        }
        var form = new T { MdiParent = this };
        form.Show();
        FitToMdiArea(form);
        return form;
    }

    // Yeni pencere MDI alanından büyükse (ör. 1366×768 ekran) o alana küçültülür; yoksa alttaki butonlar görünmez.
    // Grid Dock = Fill, buton şeridi Dock = Bottom olduğu için içerik yeni boyuta uyar. Sığan pencere değişmez
    private static void FitToMdiArea(Form child)
    {
        var area = child.Parent!.ClientSize; // Alt pencerenin Parent'ı, ana formun içindeki MdiClient alanıdır
        if (child.Width <= area.Width && child.Height <= area.Height)
        {
            return;
        }
        child.Size = new Size(Math.Min(child.Width, area.Width), Math.Min(child.Height, area.Height));
        child.Location = new Point(0, 0); // Sol üst köşe: pencerenin tamamı görünür
    }

    // Oda → Odalar (araç çubuğundaki Odalar butonu da bu olayı kullanır)
    private void mnuRooms_Click(object sender, EventArgs e)
    {
        OpenChild<frmRooms>();
    }

    // Oda → Oda Tipleri
    private void mnuRoomTypes_Click(object sender, EventArgs e)
    {
        OpenChild<frmRoomTypes>();
    }

    // Rezervasyon → Rezervasyonlar (araç çubuğundaki Rezervasyonlar butonu da bu olayı kullanır)
    private void mnuReservations_Click(object sender, EventArgs e)
    {
        OpenChild<frmReservations>();
    }

    // Rezervasyon → Misafirler (araç çubuğundaki Misafirler butonu da bu olayı kullanır)
    private void mnuGuests_Click(object sender, EventArgs e)
    {
        OpenChild<frmGuests>();
    }

    // Hizmet & Fatura → Hizmetler
    private void mnuServices_Click(object sender, EventArgs e)
    {
        OpenChild<frmServices>();
    }

    // Hizmet & Fatura → Faturalar (araç çubuğundaki Faturalar butonu da bu olayı kullanır)
    private void mnuInvoices_Click(object sender, EventArgs e)
    {
        OpenChild<frmInvoices>();
    }

    // Raporlar → Oda Bazlı Gelir (araç çubuğundaki Raporlar butonu da bu olayı kullanır)
    // Form zaten açıksa da doğru sekmeye geçer: OpenChild açık formu döndürür, ShowReport sekmeyi seçer
    private void mnuReportRoomRevenue_Click(object sender, EventArgs e)
    {
        OpenChild<frmReports>().ShowReport(ReportType.RoomRevenue);
    }

    // Raporlar → Misafir Harcamaları
    private void mnuReportGuestSpending_Click(object sender, EventArgs e)
    {
        OpenChild<frmReports>().ShowReport(ReportType.GuestSpending);
    }

    // Raporlar → Hizmet Satışları
    private void mnuReportServiceSales_Click(object sender, EventArgs e)
    {
        OpenChild<frmReports>().ShowReport(ReportType.ServiceSales);
    }

    // Raporlar → Faturalar
    private void mnuReportInvoices_Click(object sender, EventArgs e)
    {
        OpenChild<frmReports>().ShowReport(ReportType.Invoices);
    }

    // Raporlar → Doluluk
    private void mnuReportOccupancy_Click(object sender, EventArgs e)
    {
        OpenChild<frmReports>().ShowReport(ReportType.Occupancy);
    }

    // Yardım → Hakkında: MDI alt pencere değil, modal pencere olarak açılır (OpenChild kullanılmaz).
    // using → pencere kapanınca Dispose çağrılır ve bellekten atılır (3_OOP IDisposable)
    private void mnuAbout_Click(object sender, EventArgs e)
    {
        using var about = new frmAbout();
        about.ShowDialog(this); // this → pencere ana formun ortasında açılır (CenterParent)
    }

    // Dosya → Çıkış: ana form kapanınca uygulama da kapanır
    private void mnuExit_Click(object sender, EventArgs e)
    {
        Close();
    }

    // Pencere → Yatay Döşe: alt pencereleri üst üste sıralar
    private void mnuTileHorizontal_Click(object sender, EventArgs e)
    {
        LayoutMdi(MdiLayout.TileHorizontal);
    }

    // Pencere → Dikey Döşe: alt pencereleri yan yana sıralar
    private void mnuTileVertical_Click(object sender, EventArgs e)
    {
        LayoutMdi(MdiLayout.TileVertical);
    }

    // Pencere → Basamakla: alt pencereleri kademeli dizer
    private void mnuCascade_Click(object sender, EventArgs e)
    {
        LayoutMdi(MdiLayout.Cascade);
    }

    // Pencere → Tümünü Kapat: açık bütün alt pencereleri kapatır
    private void mnuCloseAll_Click(object sender, EventArgs e)
    {
        foreach (Form child in MdiChildren) // MdiChildren bir dizi kopyası döndürür; kapatırken liste bozulmaz
        {
            child.Close();
        }
    }
}
