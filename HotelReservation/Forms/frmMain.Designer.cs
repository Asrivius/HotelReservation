// Taha Andız — Ortak Çekirdek

namespace HotelReservation.Forms;

// Ana formun tasarımcı tarafından yönetilen kısmı
partial class frmMain
{
    // Formun kullandığı bileşenleri tutar
    private System.ComponentModel.IContainer components = null;

    // Form kapanırken bileşenlerin kaynaklarını serbest bırakır
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    // Formun görünüm ayarlarını yapar; Visual Studio tasarımcısı bu metodu düzenler
    private void InitializeComponent()
    {
        this.mnuMain = new System.Windows.Forms.MenuStrip();
        this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuRoom = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuRooms = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuRoomTypes = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuReservation = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuReservations = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuGuests = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuBilling = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuServices = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuInvoices = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuReportRoomRevenue = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuReportGuestSpending = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuReportServiceSales = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuReportInvoices = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuReportOccupancy = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuWindow = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuTileHorizontal = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuTileVertical = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuCascade = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuCloseAll = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuHelp = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
        this.tlsMain = new System.Windows.Forms.ToolStrip();
        this.tsbRooms = new System.Windows.Forms.ToolStripButton();
        this.tssRooms = new System.Windows.Forms.ToolStripSeparator();
        this.tsbReservations = new System.Windows.Forms.ToolStripButton();
        this.tssReservations = new System.Windows.Forms.ToolStripSeparator();
        this.tsbGuests = new System.Windows.Forms.ToolStripButton();
        this.tssGuests = new System.Windows.Forms.ToolStripSeparator();
        this.tsbInvoices = new System.Windows.Forms.ToolStripButton();
        this.tssInvoices = new System.Windows.Forms.ToolStripSeparator();
        this.tsbReports = new System.Windows.Forms.ToolStripButton();
        this.ssrMain = new System.Windows.Forms.StatusStrip();
        this.tslStatus = new System.Windows.Forms.ToolStripStatusLabel();
        this.tslServer = new System.Windows.Forms.ToolStripStatusLabel();
        this.tslDate = new System.Windows.Forms.ToolStripStatusLabel();
        this.mnuMain.SuspendLayout();
        this.tlsMain.SuspendLayout();
        this.ssrMain.SuspendLayout();
        this.SuspendLayout();
        //
        // mnuMain
        //
        this.mnuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuFile,
        this.mnuRoom,
        this.mnuReservation,
        this.mnuBilling,
        this.mnuReports,
        this.mnuWindow,
        this.mnuHelp});
        this.mnuMain.Location = new System.Drawing.Point(0, 0);
        this.mnuMain.MdiWindowListItem = this.mnuWindow;
        this.mnuMain.Name = "mnuMain";
        this.mnuMain.Size = new System.Drawing.Size(1024, 24);
        this.mnuMain.TabIndex = 0;
        this.mnuMain.Text = "Ana menü";
        //
        // mnuFile
        //
        this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuExit});
        this.mnuFile.Name = "mnuFile";
        this.mnuFile.Size = new System.Drawing.Size(51, 20);
        this.mnuFile.Text = "&Dosya";
        //
        // mnuExit
        //
        this.mnuExit.Name = "mnuExit";
        this.mnuExit.Size = new System.Drawing.Size(180, 22);
        this.mnuExit.Text = "Çı&kış";
        this.mnuExit.Click += this.mnuExit_Click;
        //
        // mnuRoom
        //
        this.mnuRoom.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuRooms,
        this.mnuRoomTypes});
        this.mnuRoom.Name = "mnuRoom";
        this.mnuRoom.Size = new System.Drawing.Size(40, 20);
        this.mnuRoom.Text = "&Oda";
        //
        // mnuRooms
        //
        this.mnuRooms.Name = "mnuRooms";
        this.mnuRooms.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
        this.mnuRooms.Size = new System.Drawing.Size(180, 22);
        this.mnuRooms.Text = "&Odalar";
        this.mnuRooms.Click += this.mnuRooms_Click;
        //
        // mnuRoomTypes
        //
        this.mnuRoomTypes.Name = "mnuRoomTypes";
        this.mnuRoomTypes.Size = new System.Drawing.Size(180, 22);
        this.mnuRoomTypes.Text = "Oda &Tipleri";
        this.mnuRoomTypes.Click += this.mnuRoomTypes_Click;
        //
        // mnuReservation
        //
        this.mnuReservation.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuReservations,
        this.mnuGuests});
        this.mnuReservation.Name = "mnuReservation";
        this.mnuReservation.Size = new System.Drawing.Size(82, 20);
        this.mnuReservation.Text = "&Rezervasyon";
        //
        // mnuReservations
        //
        this.mnuReservations.Name = "mnuReservations";
        this.mnuReservations.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
        this.mnuReservations.Size = new System.Drawing.Size(180, 22);
        this.mnuReservations.Text = "&Rezervasyonlar";
        this.mnuReservations.Click += this.mnuReservations_Click;
        //
        // mnuGuests
        //
        this.mnuGuests.Name = "mnuGuests";
        this.mnuGuests.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.M)));
        this.mnuGuests.Size = new System.Drawing.Size(180, 22);
        this.mnuGuests.Text = "&Misafirler";
        this.mnuGuests.Click += this.mnuGuests_Click;
        //
        // mnuBilling
        //
        this.mnuBilling.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuServices,
        this.mnuInvoices});
        this.mnuBilling.Name = "mnuBilling";
        this.mnuBilling.Size = new System.Drawing.Size(105, 20);
        this.mnuBilling.Text = "&Hizmet && Fatura";
        //
        // mnuServices
        //
        this.mnuServices.Name = "mnuServices";
        this.mnuServices.Size = new System.Drawing.Size(180, 22);
        this.mnuServices.Text = "&Hizmetler";
        this.mnuServices.Click += this.mnuServices_Click;
        //
        // mnuInvoices
        //
        this.mnuInvoices.Name = "mnuInvoices";
        this.mnuInvoices.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
        this.mnuInvoices.Size = new System.Drawing.Size(180, 22);
        this.mnuInvoices.Text = "&Faturalar";
        this.mnuInvoices.Click += this.mnuInvoices_Click;
        //
        // mnuReports
        //
        this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuReportRoomRevenue,
        this.mnuReportGuestSpending,
        this.mnuReportServiceSales,
        this.mnuReportInvoices,
        this.mnuReportOccupancy});
        this.mnuReports.Name = "mnuReports";
        this.mnuReports.Size = new System.Drawing.Size(65, 20);
        this.mnuReports.Text = "R&aporlar";
        //
        // mnuReportRoomRevenue
        //
        this.mnuReportRoomRevenue.Name = "mnuReportRoomRevenue";
        this.mnuReportRoomRevenue.Size = new System.Drawing.Size(180, 22);
        this.mnuReportRoomRevenue.Text = "&Oda Bazlı Gelir";
        this.mnuReportRoomRevenue.Click += this.mnuReportRoomRevenue_Click;
        //
        // mnuReportGuestSpending
        //
        this.mnuReportGuestSpending.Name = "mnuReportGuestSpending";
        this.mnuReportGuestSpending.Size = new System.Drawing.Size(180, 22);
        this.mnuReportGuestSpending.Text = "&Misafir Harcamaları";
        this.mnuReportGuestSpending.Click += this.mnuReportGuestSpending_Click;
        //
        // mnuReportServiceSales
        //
        this.mnuReportServiceSales.Name = "mnuReportServiceSales";
        this.mnuReportServiceSales.Size = new System.Drawing.Size(180, 22);
        this.mnuReportServiceSales.Text = "&Hizmet Satışları";
        this.mnuReportServiceSales.Click += this.mnuReportServiceSales_Click;
        //
        // mnuReportInvoices
        //
        this.mnuReportInvoices.Name = "mnuReportInvoices";
        this.mnuReportInvoices.Size = new System.Drawing.Size(180, 22);
        this.mnuReportInvoices.Text = "&Faturalar";
        this.mnuReportInvoices.Click += this.mnuReportInvoices_Click;
        //
        // mnuReportOccupancy
        //
        this.mnuReportOccupancy.Name = "mnuReportOccupancy";
        this.mnuReportOccupancy.Size = new System.Drawing.Size(180, 22);
        this.mnuReportOccupancy.Text = "&Doluluk";
        this.mnuReportOccupancy.Click += this.mnuReportOccupancy_Click;
        //
        // mnuWindow
        //
        this.mnuWindow.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuTileHorizontal,
        this.mnuTileVertical,
        this.mnuCascade,
        this.mnuCloseAll});
        this.mnuWindow.Name = "mnuWindow";
        this.mnuWindow.Size = new System.Drawing.Size(58, 20);
        this.mnuWindow.Text = "&Pencere";
        //
        // mnuTileHorizontal
        //
        this.mnuTileHorizontal.Name = "mnuTileHorizontal";
        this.mnuTileHorizontal.Size = new System.Drawing.Size(180, 22);
        this.mnuTileHorizontal.Text = "&Yatay Döşe";
        this.mnuTileHorizontal.Click += this.mnuTileHorizontal_Click;
        //
        // mnuTileVertical
        //
        this.mnuTileVertical.Name = "mnuTileVertical";
        this.mnuTileVertical.Size = new System.Drawing.Size(180, 22);
        this.mnuTileVertical.Text = "&Dikey Döşe";
        this.mnuTileVertical.Click += this.mnuTileVertical_Click;
        //
        // mnuCascade
        //
        this.mnuCascade.Name = "mnuCascade";
        this.mnuCascade.Size = new System.Drawing.Size(180, 22);
        this.mnuCascade.Text = "&Basamakla";
        this.mnuCascade.Click += this.mnuCascade_Click;
        //
        // mnuCloseAll
        //
        this.mnuCloseAll.Name = "mnuCloseAll";
        this.mnuCloseAll.Size = new System.Drawing.Size(180, 22);
        this.mnuCloseAll.Text = "Tümünü &Kapat";
        this.mnuCloseAll.Click += this.mnuCloseAll_Click;
        //
        // mnuHelp
        //
        this.mnuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuAbout});
        this.mnuHelp.Name = "mnuHelp";
        this.mnuHelp.Size = new System.Drawing.Size(56, 20);
        this.mnuHelp.Text = "&Yardım";
        //
        // mnuAbout
        //
        this.mnuAbout.Name = "mnuAbout";
        this.mnuAbout.Size = new System.Drawing.Size(180, 22);
        this.mnuAbout.Text = "&Hakkında";
        this.mnuAbout.Click += this.mnuAbout_Click;
        //
        // tlsMain
        //
        this.tlsMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.tsbRooms,
        this.tssRooms,
        this.tsbReservations,
        this.tssReservations,
        this.tsbGuests,
        this.tssGuests,
        this.tsbInvoices,
        this.tssInvoices,
        this.tsbReports});
        this.tlsMain.Location = new System.Drawing.Point(0, 24);
        this.tlsMain.Name = "tlsMain";
        this.tlsMain.Size = new System.Drawing.Size(1024, 25);
        this.tlsMain.TabIndex = 1;
        this.tlsMain.Text = "Araç çubuğu";
        //
        // tsbRooms
        //
        this.tsbRooms.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbRooms.Name = "tsbRooms";
        this.tsbRooms.Size = new System.Drawing.Size(48, 22);
        this.tsbRooms.Text = "Odalar";
        this.tsbRooms.Click += this.mnuRooms_Click;
        //
        // tssRooms
        //
        this.tssRooms.Name = "tssRooms";
        this.tssRooms.Size = new System.Drawing.Size(6, 25);
        //
        // tsbReservations
        //
        this.tsbReservations.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbReservations.Name = "tsbReservations";
        this.tsbReservations.Size = new System.Drawing.Size(92, 22);
        this.tsbReservations.Text = "Rezervasyonlar";
        this.tsbReservations.Click += this.mnuReservations_Click;
        //
        // tssReservations
        //
        this.tssReservations.Name = "tssReservations";
        this.tssReservations.Size = new System.Drawing.Size(6, 25);
        //
        // tsbGuests
        //
        this.tsbGuests.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbGuests.Name = "tsbGuests";
        this.tsbGuests.Size = new System.Drawing.Size(64, 22);
        this.tsbGuests.Text = "Misafirler";
        this.tsbGuests.Click += this.mnuGuests_Click;
        //
        // tssGuests
        //
        this.tssGuests.Name = "tssGuests";
        this.tssGuests.Size = new System.Drawing.Size(6, 25);
        //
        // tsbInvoices
        //
        this.tsbInvoices.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbInvoices.Name = "tsbInvoices";
        this.tsbInvoices.Size = new System.Drawing.Size(62, 22);
        this.tsbInvoices.Text = "Faturalar";
        this.tsbInvoices.Click += this.mnuInvoices_Click;
        //
        // tssInvoices
        //
        this.tssInvoices.Name = "tssInvoices";
        this.tssInvoices.Size = new System.Drawing.Size(6, 25);
        //
        // tsbReports
        //
        this.tsbReports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.tsbReports.Name = "tsbReports";
        this.tsbReports.Size = new System.Drawing.Size(60, 22);
        this.tsbReports.Text = "Raporlar";
        this.tsbReports.Click += this.mnuReportRoomRevenue_Click;
        //
        // ssrMain
        //
        this.ssrMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.tslStatus,
        this.tslServer,
        this.tslDate});
        this.ssrMain.Location = new System.Drawing.Point(0, 678);
        this.ssrMain.Name = "ssrMain";
        this.ssrMain.Size = new System.Drawing.Size(1024, 22);
        this.ssrMain.TabIndex = 2;
        this.ssrMain.Text = "Durum çubuğu";
        //
        // tslStatus
        //
        this.tslStatus.Name = "tslStatus";
        this.tslStatus.Size = new System.Drawing.Size(800, 17);
        this.tslStatus.Spring = true;
        this.tslStatus.Text = "Hazır";
        this.tslStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // tslServer
        //
        this.tslServer.Name = "tslServer";
        this.tslServer.Size = new System.Drawing.Size(60, 17);
        this.tslServer.Text = "Sunucu:";
        //
        // tslDate
        //
        this.tslDate.Name = "tslDate";
        this.tslDate.Size = new System.Drawing.Size(40, 17);
        this.tslDate.Text = "Tarih";
        //
        // frmMain
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1024, 700);
        this.Controls.Add(this.ssrMain);
        this.Controls.Add(this.tlsMain);
        this.Controls.Add(this.mnuMain);
        this.IsMdiContainer = true;
        this.MainMenuStrip = this.mnuMain;
        this.MinimumSize = new System.Drawing.Size(1024, 700);
        this.Name = "frmMain";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Otel Rezervasyon Sistemi";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.mnuMain.ResumeLayout(false);
        this.mnuMain.PerformLayout();
        this.tlsMain.ResumeLayout(false);
        this.tlsMain.PerformLayout();
        this.ssrMain.ResumeLayout(false);
        this.ssrMain.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip mnuMain;
    private System.Windows.Forms.ToolStripMenuItem mnuFile;
    private System.Windows.Forms.ToolStripMenuItem mnuExit;
    private System.Windows.Forms.ToolStripMenuItem mnuRoom;
    private System.Windows.Forms.ToolStripMenuItem mnuRooms;
    private System.Windows.Forms.ToolStripMenuItem mnuRoomTypes;
    private System.Windows.Forms.ToolStripMenuItem mnuReservation;
    private System.Windows.Forms.ToolStripMenuItem mnuReservations;
    private System.Windows.Forms.ToolStripMenuItem mnuGuests;
    private System.Windows.Forms.ToolStripMenuItem mnuBilling;
    private System.Windows.Forms.ToolStripMenuItem mnuServices;
    private System.Windows.Forms.ToolStripMenuItem mnuInvoices;
    private System.Windows.Forms.ToolStripMenuItem mnuReports;
    private System.Windows.Forms.ToolStripMenuItem mnuReportRoomRevenue;
    private System.Windows.Forms.ToolStripMenuItem mnuReportGuestSpending;
    private System.Windows.Forms.ToolStripMenuItem mnuReportServiceSales;
    private System.Windows.Forms.ToolStripMenuItem mnuReportInvoices;
    private System.Windows.Forms.ToolStripMenuItem mnuReportOccupancy;
    private System.Windows.Forms.ToolStripMenuItem mnuWindow;
    private System.Windows.Forms.ToolStripMenuItem mnuTileHorizontal;
    private System.Windows.Forms.ToolStripMenuItem mnuTileVertical;
    private System.Windows.Forms.ToolStripMenuItem mnuCascade;
    private System.Windows.Forms.ToolStripMenuItem mnuCloseAll;
    private System.Windows.Forms.ToolStripMenuItem mnuHelp;
    private System.Windows.Forms.ToolStripMenuItem mnuAbout;
    private System.Windows.Forms.ToolStrip tlsMain;
    private System.Windows.Forms.ToolStripButton tsbRooms;
    private System.Windows.Forms.ToolStripSeparator tssRooms;
    private System.Windows.Forms.ToolStripButton tsbReservations;
    private System.Windows.Forms.ToolStripSeparator tssReservations;
    private System.Windows.Forms.ToolStripButton tsbGuests;
    private System.Windows.Forms.ToolStripSeparator tssGuests;
    private System.Windows.Forms.ToolStripButton tsbInvoices;
    private System.Windows.Forms.ToolStripSeparator tssInvoices;
    private System.Windows.Forms.ToolStripButton tsbReports;
    private System.Windows.Forms.StatusStrip ssrMain;
    private System.Windows.Forms.ToolStripStatusLabel tslStatus;
    private System.Windows.Forms.ToolStripStatusLabel tslServer;
    private System.Windows.Forms.ToolStripStatusLabel tslDate;
}
