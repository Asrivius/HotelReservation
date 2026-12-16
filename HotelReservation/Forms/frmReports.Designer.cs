// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Forms;

// Raporlar penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmReports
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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
        this.tabReports = new System.Windows.Forms.TabControl();
        this.tpgRoomRevenue = new System.Windows.Forms.TabPage();
        this.pnlRoomFilter = new System.Windows.Forms.Panel();
        this.lblRoomFrom = new System.Windows.Forms.Label();
        this.dtpRoomFrom = new System.Windows.Forms.DateTimePicker();
        this.lblRoomTo = new System.Windows.Forms.Label();
        this.dtpRoomTo = new System.Windows.Forms.DateTimePicker();
        this.lblRoomType = new System.Windows.Forms.Label();
        this.cmbRoomType = new System.Windows.Forms.ComboBox();
        this.btnShowRoomRevenue = new System.Windows.Forms.Button();
        this.dgvRoomRevenue = new System.Windows.Forms.DataGridView();
        this.colRoomRoomNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoomRoomTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoomReservationCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoomNights = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoomRoomTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoomGrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblRoomSummary = new System.Windows.Forms.Label();
        this.tpgGuestSpending = new System.Windows.Forms.TabPage();
        this.pnlGuestFilter = new System.Windows.Forms.Panel();
        this.lblGuestFrom = new System.Windows.Forms.Label();
        this.dtpGuestFrom = new System.Windows.Forms.DateTimePicker();
        this.lblGuestTo = new System.Windows.Forms.Label();
        this.dtpGuestTo = new System.Windows.Forms.DateTimePicker();
        this.btnShowGuestSpending = new System.Windows.Forms.Button();
        this.dgvGuestSpending = new System.Windows.Forms.DataGridView();
        this.colGuestName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGuestPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGuestInvoiceCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGuestGrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGuestPaidTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGuestUnpaidTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblGuestSummary = new System.Windows.Forms.Label();
        this.tpgServiceSales = new System.Windows.Forms.TabPage();
        this.pnlServiceFilter = new System.Windows.Forms.Panel();
        this.lblServiceFrom = new System.Windows.Forms.Label();
        this.dtpServiceFrom = new System.Windows.Forms.DateTimePicker();
        this.lblServiceTo = new System.Windows.Forms.Label();
        this.dtpServiceTo = new System.Windows.Forms.DateTimePicker();
        this.lblServiceCategory = new System.Windows.Forms.Label();
        this.cmbServiceCategory = new System.Windows.Forms.ComboBox();
        this.btnShowServiceSales = new System.Windows.Forms.Button();
        this.dgvServiceSales = new System.Windows.Forms.DataGridView();
        this.colServiceName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colServiceCategoryText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colServiceActiveText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colServiceQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colServiceRevenue = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblServiceSummary = new System.Windows.Forms.Label();
        this.tpgInvoices = new System.Windows.Forms.TabPage();
        this.pnlInvoiceFilter = new System.Windows.Forms.Panel();
        this.lblInvoiceFrom = new System.Windows.Forms.Label();
        this.dtpInvoiceFrom = new System.Windows.Forms.DateTimePicker();
        this.lblInvoiceTo = new System.Windows.Forms.Label();
        this.dtpInvoiceTo = new System.Windows.Forms.DateTimePicker();
        this.grpPaymentFilter = new System.Windows.Forms.GroupBox();
        this.rdbAll = new System.Windows.Forms.RadioButton();
        this.rdbPaid = new System.Windows.Forms.RadioButton();
        this.rdbUnpaid = new System.Windows.Forms.RadioButton();
        this.btnShowInvoices = new System.Windows.Forms.Button();
        this.dgvInvoices = new System.Windows.Forms.DataGridView();
        this.colInvoiceNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInvoiceIssueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInvoiceGuestName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInvoiceRoomNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInvoiceRoomTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInvoiceServiceTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInvoiceVatAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInvoiceGrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInvoicePaymentText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInvoicePaidText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblInvoiceSummary = new System.Windows.Forms.Label();
        this.tpgOccupancy = new System.Windows.Forms.TabPage();
        this.pnlOccupancyFilter = new System.Windows.Forms.Panel();
        this.lblOccupancyFrom = new System.Windows.Forms.Label();
        this.dtpOccupancyFrom = new System.Windows.Forms.DateTimePicker();
        this.lblOccupancyDays = new System.Windows.Forms.Label();
        this.nudOccupancyDays = new System.Windows.Forms.NumericUpDown();
        this.btnShowOccupancy = new System.Windows.Forms.Button();
        this.dgvOccupancy = new System.Windows.Forms.DataGridView();
        this.colOccupancyDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colOccupancyDayName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colOccupancyOccupiedRooms = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colOccupancyTotalRooms = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colOccupancyRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblOccupancySummary = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.dgvRoomRevenue)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvGuestSpending)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvServiceSales)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvOccupancy)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudOccupancyDays)).BeginInit();
        this.tabReports.SuspendLayout();
        this.tpgRoomRevenue.SuspendLayout();
        this.pnlRoomFilter.SuspendLayout();
        this.tpgGuestSpending.SuspendLayout();
        this.pnlGuestFilter.SuspendLayout();
        this.tpgServiceSales.SuspendLayout();
        this.pnlServiceFilter.SuspendLayout();
        this.tpgInvoices.SuspendLayout();
        this.pnlInvoiceFilter.SuspendLayout();
        this.tpgOccupancy.SuspendLayout();
        this.pnlOccupancyFilter.SuspendLayout();
        this.grpPaymentFilter.SuspendLayout();
        this.SuspendLayout();
        //
        // tabReports
        //
        this.tabReports.Controls.Add(this.tpgRoomRevenue);
        this.tabReports.Controls.Add(this.tpgGuestSpending);
        this.tabReports.Controls.Add(this.tpgServiceSales);
        this.tabReports.Controls.Add(this.tpgInvoices);
        this.tabReports.Controls.Add(this.tpgOccupancy);
        this.tabReports.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tabReports.Location = new System.Drawing.Point(0, 0);
        this.tabReports.Name = "tabReports";
        this.tabReports.SelectedIndex = 0;
        this.tabReports.Size = new System.Drawing.Size(1000, 560);
        this.tabReports.TabIndex = 0;
        this.tabReports.SelectedIndexChanged += this.tabReports_SelectedIndexChanged;
        //
        // tpgRoomRevenue
        //
        this.tpgRoomRevenue.Controls.Add(this.dgvRoomRevenue);
        this.tpgRoomRevenue.Controls.Add(this.lblRoomSummary);
        this.tpgRoomRevenue.Controls.Add(this.pnlRoomFilter);
        this.tpgRoomRevenue.Location = new System.Drawing.Point(4, 24);
        this.tpgRoomRevenue.Name = "tpgRoomRevenue";
        this.tpgRoomRevenue.Padding = new System.Windows.Forms.Padding(3);
        this.tpgRoomRevenue.Size = new System.Drawing.Size(992, 532);
        this.tpgRoomRevenue.TabIndex = 0;
        this.tpgRoomRevenue.Text = "Oda Bazlı Gelir";
        this.tpgRoomRevenue.UseVisualStyleBackColor = true;
        //
        // pnlRoomFilter
        //
        this.pnlRoomFilter.Controls.Add(this.lblRoomFrom);
        this.pnlRoomFilter.Controls.Add(this.dtpRoomFrom);
        this.pnlRoomFilter.Controls.Add(this.lblRoomTo);
        this.pnlRoomFilter.Controls.Add(this.dtpRoomTo);
        this.pnlRoomFilter.Controls.Add(this.lblRoomType);
        this.pnlRoomFilter.Controls.Add(this.cmbRoomType);
        this.pnlRoomFilter.Controls.Add(this.btnShowRoomRevenue);
        this.pnlRoomFilter.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlRoomFilter.Location = new System.Drawing.Point(3, 3);
        this.pnlRoomFilter.Name = "pnlRoomFilter";
        this.pnlRoomFilter.Size = new System.Drawing.Size(986, 58);
        this.pnlRoomFilter.TabIndex = 0;
        //
        // lblRoomFrom
        //
        this.lblRoomFrom.AutoSize = true;
        this.lblRoomFrom.Location = new System.Drawing.Point(8, 21);
        this.lblRoomFrom.Name = "lblRoomFrom";
        this.lblRoomFrom.Size = new System.Drawing.Size(62, 15);
        this.lblRoomFrom.TabIndex = 0;
        this.lblRoomFrom.Text = "Başlangıç:";
        //
        // dtpRoomFrom
        //
        this.dtpRoomFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpRoomFrom.Location = new System.Drawing.Point(78, 18);
        this.dtpRoomFrom.Name = "dtpRoomFrom";
        this.dtpRoomFrom.Size = new System.Drawing.Size(115, 23);
        this.dtpRoomFrom.TabIndex = 1;
        //
        // lblRoomTo
        //
        this.lblRoomTo.AutoSize = true;
        this.lblRoomTo.Location = new System.Drawing.Point(205, 21);
        this.lblRoomTo.Name = "lblRoomTo";
        this.lblRoomTo.Size = new System.Drawing.Size(34, 15);
        this.lblRoomTo.TabIndex = 2;
        this.lblRoomTo.Text = "Bitiş:";
        //
        // dtpRoomTo
        //
        this.dtpRoomTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpRoomTo.Location = new System.Drawing.Point(245, 18);
        this.dtpRoomTo.Name = "dtpRoomTo";
        this.dtpRoomTo.Size = new System.Drawing.Size(115, 23);
        this.dtpRoomTo.TabIndex = 3;
        //
        // lblRoomType
        //
        this.lblRoomType.AutoSize = true;
        this.lblRoomType.Location = new System.Drawing.Point(375, 21);
        this.lblRoomType.Name = "lblRoomType";
        this.lblRoomType.Size = new System.Drawing.Size(52, 15);
        this.lblRoomType.TabIndex = 4;
        this.lblRoomType.Text = "Oda tipi:";
        //
        // cmbRoomType
        //
        this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbRoomType.Location = new System.Drawing.Point(435, 18);
        this.cmbRoomType.Name = "cmbRoomType";
        this.cmbRoomType.Size = new System.Drawing.Size(180, 23);
        this.cmbRoomType.TabIndex = 5;
        //
        // btnShowRoomRevenue
        //
        this.btnShowRoomRevenue.Location = new System.Drawing.Point(635, 13);
        this.btnShowRoomRevenue.Name = "btnShowRoomRevenue";
        this.btnShowRoomRevenue.Size = new System.Drawing.Size(100, 32);
        this.btnShowRoomRevenue.TabIndex = 6;
        this.btnShowRoomRevenue.Text = "Göster";
        this.btnShowRoomRevenue.UseVisualStyleBackColor = false;
        this.btnShowRoomRevenue.Click += this.btnShowRoomRevenue_Click;
        //
        // dgvRoomRevenue
        //
        this.dgvRoomRevenue.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colRoomRoomNumber,
        this.colRoomRoomTypeName,
        this.colRoomReservationCount,
        this.colRoomNights,
        this.colRoomRoomTotal,
        this.colRoomGrandTotal});
        this.dgvRoomRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvRoomRevenue.Location = new System.Drawing.Point(3, 61);
        this.dgvRoomRevenue.Name = "dgvRoomRevenue";
        this.dgvRoomRevenue.Size = new System.Drawing.Size(986, 433);
        this.dgvRoomRevenue.TabIndex = 1;
        //
        // colRoomRoomNumber
        //
        this.colRoomRoomNumber.DataPropertyName = "RoomNumber";
        this.colRoomRoomNumber.FillWeight = 60F;
        this.colRoomRoomNumber.HeaderText = "Oda No";
        this.colRoomRoomNumber.Name = "colRoomRoomNumber";
        //
        // colRoomRoomTypeName
        //
        this.colRoomRoomTypeName.DataPropertyName = "RoomTypeName";
        this.colRoomRoomTypeName.FillWeight = 120F;
        this.colRoomRoomTypeName.HeaderText = "Oda Tipi";
        this.colRoomRoomTypeName.Name = "colRoomRoomTypeName";
        //
        // colRoomReservationCount
        //
        this.colRoomReservationCount.DataPropertyName = "ReservationCount";
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle1.Format = "N0";
        this.colRoomReservationCount.DefaultCellStyle = dataGridViewCellStyle1;
        this.colRoomReservationCount.FillWeight = 70F;
        this.colRoomReservationCount.HeaderText = "Rezervasyon";
        this.colRoomReservationCount.Name = "colRoomReservationCount";
        //
        // colRoomNights
        //
        this.colRoomNights.DataPropertyName = "TotalNights";
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle2.Format = "N0";
        this.colRoomNights.DefaultCellStyle = dataGridViewCellStyle2;
        this.colRoomNights.FillWeight = 60F;
        this.colRoomNights.HeaderText = "Gece";
        this.colRoomNights.Name = "colRoomNights";
        //
        // colRoomRoomTotal
        //
        this.colRoomRoomTotal.DataPropertyName = "RoomTotal";
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle3.Format = "C2";
        this.colRoomRoomTotal.DefaultCellStyle = dataGridViewCellStyle3;
        this.colRoomRoomTotal.FillWeight = 100F;
        this.colRoomRoomTotal.HeaderText = "Oda Tutarı";
        this.colRoomRoomTotal.Name = "colRoomRoomTotal";
        //
        // colRoomGrandTotal
        //
        this.colRoomGrandTotal.DataPropertyName = "GrandTotal";
        dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle4.Format = "C2";
        this.colRoomGrandTotal.DefaultCellStyle = dataGridViewCellStyle4;
        this.colRoomGrandTotal.FillWeight = 100F;
        this.colRoomGrandTotal.HeaderText = "Fatura Toplamı";
        this.colRoomGrandTotal.Name = "colRoomGrandTotal";
        //
        // lblRoomSummary
        //
        this.lblRoomSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblRoomSummary.Location = new System.Drawing.Point(3, 497);
        this.lblRoomSummary.Name = "lblRoomSummary";
        this.lblRoomSummary.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.lblRoomSummary.Size = new System.Drawing.Size(986, 32);
        this.lblRoomSummary.TabIndex = 2;
        this.lblRoomSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // tpgGuestSpending
        //
        this.tpgGuestSpending.Controls.Add(this.dgvGuestSpending);
        this.tpgGuestSpending.Controls.Add(this.lblGuestSummary);
        this.tpgGuestSpending.Controls.Add(this.pnlGuestFilter);
        this.tpgGuestSpending.Location = new System.Drawing.Point(4, 24);
        this.tpgGuestSpending.Name = "tpgGuestSpending";
        this.tpgGuestSpending.Padding = new System.Windows.Forms.Padding(3);
        this.tpgGuestSpending.Size = new System.Drawing.Size(992, 532);
        this.tpgGuestSpending.TabIndex = 1;
        this.tpgGuestSpending.Text = "Misafir Harcamaları";
        this.tpgGuestSpending.UseVisualStyleBackColor = true;
        //
        // pnlGuestFilter
        //
        this.pnlGuestFilter.Controls.Add(this.lblGuestFrom);
        this.pnlGuestFilter.Controls.Add(this.dtpGuestFrom);
        this.pnlGuestFilter.Controls.Add(this.lblGuestTo);
        this.pnlGuestFilter.Controls.Add(this.dtpGuestTo);
        this.pnlGuestFilter.Controls.Add(this.btnShowGuestSpending);
        this.pnlGuestFilter.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlGuestFilter.Location = new System.Drawing.Point(3, 3);
        this.pnlGuestFilter.Name = "pnlGuestFilter";
        this.pnlGuestFilter.Size = new System.Drawing.Size(986, 58);
        this.pnlGuestFilter.TabIndex = 0;
        //
        // lblGuestFrom
        //
        this.lblGuestFrom.AutoSize = true;
        this.lblGuestFrom.Location = new System.Drawing.Point(8, 21);
        this.lblGuestFrom.Name = "lblGuestFrom";
        this.lblGuestFrom.Size = new System.Drawing.Size(62, 15);
        this.lblGuestFrom.TabIndex = 0;
        this.lblGuestFrom.Text = "Başlangıç:";
        //
        // dtpGuestFrom
        //
        this.dtpGuestFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpGuestFrom.Location = new System.Drawing.Point(78, 18);
        this.dtpGuestFrom.Name = "dtpGuestFrom";
        this.dtpGuestFrom.Size = new System.Drawing.Size(115, 23);
        this.dtpGuestFrom.TabIndex = 1;
        //
        // lblGuestTo
        //
        this.lblGuestTo.AutoSize = true;
        this.lblGuestTo.Location = new System.Drawing.Point(205, 21);
        this.lblGuestTo.Name = "lblGuestTo";
        this.lblGuestTo.Size = new System.Drawing.Size(34, 15);
        this.lblGuestTo.TabIndex = 2;
        this.lblGuestTo.Text = "Bitiş:";
        //
        // dtpGuestTo
        //
        this.dtpGuestTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpGuestTo.Location = new System.Drawing.Point(245, 18);
        this.dtpGuestTo.Name = "dtpGuestTo";
        this.dtpGuestTo.Size = new System.Drawing.Size(115, 23);
        this.dtpGuestTo.TabIndex = 3;
        //
        // btnShowGuestSpending
        //
        this.btnShowGuestSpending.Location = new System.Drawing.Point(375, 13);
        this.btnShowGuestSpending.Name = "btnShowGuestSpending";
        this.btnShowGuestSpending.Size = new System.Drawing.Size(100, 32);
        this.btnShowGuestSpending.TabIndex = 6;
        this.btnShowGuestSpending.Text = "Göster";
        this.btnShowGuestSpending.UseVisualStyleBackColor = false;
        this.btnShowGuestSpending.Click += this.btnShowGuestSpending_Click;
        //
        // dgvGuestSpending
        //
        this.dgvGuestSpending.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colGuestName,
        this.colGuestPhone,
        this.colGuestInvoiceCount,
        this.colGuestGrandTotal,
        this.colGuestPaidTotal,
        this.colGuestUnpaidTotal});
        this.dgvGuestSpending.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvGuestSpending.Location = new System.Drawing.Point(3, 61);
        this.dgvGuestSpending.Name = "dgvGuestSpending";
        this.dgvGuestSpending.Size = new System.Drawing.Size(986, 433);
        this.dgvGuestSpending.TabIndex = 1;
        //
        // colGuestName
        //
        this.colGuestName.DataPropertyName = "GuestName";
        this.colGuestName.FillWeight = 130F;
        this.colGuestName.HeaderText = "Misafir";
        this.colGuestName.Name = "colGuestName";
        //
        // colGuestPhone
        //
        this.colGuestPhone.DataPropertyName = "Phone";
        this.colGuestPhone.FillWeight = 100F;
        this.colGuestPhone.HeaderText = "Telefon";
        this.colGuestPhone.Name = "colGuestPhone";
        //
        // colGuestInvoiceCount
        //
        this.colGuestInvoiceCount.DataPropertyName = "InvoiceCount";
        dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle5.Format = "N0";
        this.colGuestInvoiceCount.DefaultCellStyle = dataGridViewCellStyle5;
        this.colGuestInvoiceCount.FillWeight = 60F;
        this.colGuestInvoiceCount.HeaderText = "Fatura";
        this.colGuestInvoiceCount.Name = "colGuestInvoiceCount";
        //
        // colGuestGrandTotal
        //
        this.colGuestGrandTotal.DataPropertyName = "GrandTotal";
        dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle6.Format = "C2";
        this.colGuestGrandTotal.DefaultCellStyle = dataGridViewCellStyle6;
        this.colGuestGrandTotal.FillWeight = 100F;
        this.colGuestGrandTotal.HeaderText = "Toplam";
        this.colGuestGrandTotal.Name = "colGuestGrandTotal";
        //
        // colGuestPaidTotal
        //
        this.colGuestPaidTotal.DataPropertyName = "PaidTotal";
        dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle7.Format = "C2";
        this.colGuestPaidTotal.DefaultCellStyle = dataGridViewCellStyle7;
        this.colGuestPaidTotal.FillWeight = 100F;
        this.colGuestPaidTotal.HeaderText = "Ödenen";
        this.colGuestPaidTotal.Name = "colGuestPaidTotal";
        //
        // colGuestUnpaidTotal
        //
        this.colGuestUnpaidTotal.DataPropertyName = "UnpaidTotal";
        dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle8.Format = "C2";
        this.colGuestUnpaidTotal.DefaultCellStyle = dataGridViewCellStyle8;
        this.colGuestUnpaidTotal.FillWeight = 100F;
        this.colGuestUnpaidTotal.HeaderText = "Ödenmemiş";
        this.colGuestUnpaidTotal.Name = "colGuestUnpaidTotal";
        //
        // lblGuestSummary
        //
        this.lblGuestSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblGuestSummary.Location = new System.Drawing.Point(3, 497);
        this.lblGuestSummary.Name = "lblGuestSummary";
        this.lblGuestSummary.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.lblGuestSummary.Size = new System.Drawing.Size(986, 32);
        this.lblGuestSummary.TabIndex = 2;
        this.lblGuestSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // tpgServiceSales
        //
        this.tpgServiceSales.Controls.Add(this.dgvServiceSales);
        this.tpgServiceSales.Controls.Add(this.lblServiceSummary);
        this.tpgServiceSales.Controls.Add(this.pnlServiceFilter);
        this.tpgServiceSales.Location = new System.Drawing.Point(4, 24);
        this.tpgServiceSales.Name = "tpgServiceSales";
        this.tpgServiceSales.Padding = new System.Windows.Forms.Padding(3);
        this.tpgServiceSales.Size = new System.Drawing.Size(992, 532);
        this.tpgServiceSales.TabIndex = 2;
        this.tpgServiceSales.Text = "Hizmet Satışları";
        this.tpgServiceSales.UseVisualStyleBackColor = true;
        //
        // pnlServiceFilter
        //
        this.pnlServiceFilter.Controls.Add(this.lblServiceFrom);
        this.pnlServiceFilter.Controls.Add(this.dtpServiceFrom);
        this.pnlServiceFilter.Controls.Add(this.lblServiceTo);
        this.pnlServiceFilter.Controls.Add(this.dtpServiceTo);
        this.pnlServiceFilter.Controls.Add(this.lblServiceCategory);
        this.pnlServiceFilter.Controls.Add(this.cmbServiceCategory);
        this.pnlServiceFilter.Controls.Add(this.btnShowServiceSales);
        this.pnlServiceFilter.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlServiceFilter.Location = new System.Drawing.Point(3, 3);
        this.pnlServiceFilter.Name = "pnlServiceFilter";
        this.pnlServiceFilter.Size = new System.Drawing.Size(986, 58);
        this.pnlServiceFilter.TabIndex = 0;
        //
        // lblServiceFrom
        //
        this.lblServiceFrom.AutoSize = true;
        this.lblServiceFrom.Location = new System.Drawing.Point(8, 21);
        this.lblServiceFrom.Name = "lblServiceFrom";
        this.lblServiceFrom.Size = new System.Drawing.Size(62, 15);
        this.lblServiceFrom.TabIndex = 0;
        this.lblServiceFrom.Text = "Başlangıç:";
        //
        // dtpServiceFrom
        //
        this.dtpServiceFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpServiceFrom.Location = new System.Drawing.Point(78, 18);
        this.dtpServiceFrom.Name = "dtpServiceFrom";
        this.dtpServiceFrom.Size = new System.Drawing.Size(115, 23);
        this.dtpServiceFrom.TabIndex = 1;
        //
        // lblServiceTo
        //
        this.lblServiceTo.AutoSize = true;
        this.lblServiceTo.Location = new System.Drawing.Point(205, 21);
        this.lblServiceTo.Name = "lblServiceTo";
        this.lblServiceTo.Size = new System.Drawing.Size(34, 15);
        this.lblServiceTo.TabIndex = 2;
        this.lblServiceTo.Text = "Bitiş:";
        //
        // dtpServiceTo
        //
        this.dtpServiceTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpServiceTo.Location = new System.Drawing.Point(245, 18);
        this.dtpServiceTo.Name = "dtpServiceTo";
        this.dtpServiceTo.Size = new System.Drawing.Size(115, 23);
        this.dtpServiceTo.TabIndex = 3;
        //
        // lblServiceCategory
        //
        this.lblServiceCategory.AutoSize = true;
        this.lblServiceCategory.Location = new System.Drawing.Point(375, 21);
        this.lblServiceCategory.Name = "lblServiceCategory";
        this.lblServiceCategory.Size = new System.Drawing.Size(54, 15);
        this.lblServiceCategory.TabIndex = 4;
        this.lblServiceCategory.Text = "Kategori:";
        //
        // cmbServiceCategory
        //
        this.cmbServiceCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbServiceCategory.Location = new System.Drawing.Point(437, 18);
        this.cmbServiceCategory.Name = "cmbServiceCategory";
        this.cmbServiceCategory.Size = new System.Drawing.Size(150, 23);
        this.cmbServiceCategory.TabIndex = 5;
        //
        // btnShowServiceSales
        //
        this.btnShowServiceSales.Location = new System.Drawing.Point(607, 13);
        this.btnShowServiceSales.Name = "btnShowServiceSales";
        this.btnShowServiceSales.Size = new System.Drawing.Size(100, 32);
        this.btnShowServiceSales.TabIndex = 6;
        this.btnShowServiceSales.Text = "Göster";
        this.btnShowServiceSales.UseVisualStyleBackColor = false;
        this.btnShowServiceSales.Click += this.btnShowServiceSales_Click;
        //
        // dgvServiceSales
        //
        this.dgvServiceSales.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colServiceName,
        this.colServiceCategoryText,
        this.colServiceActiveText,
        this.colServiceQuantity,
        this.colServiceRevenue});
        this.dgvServiceSales.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvServiceSales.Location = new System.Drawing.Point(3, 61);
        this.dgvServiceSales.Name = "dgvServiceSales";
        this.dgvServiceSales.Size = new System.Drawing.Size(986, 433);
        this.dgvServiceSales.TabIndex = 1;
        //
        // colServiceName
        //
        this.colServiceName.DataPropertyName = "ServiceName";
        this.colServiceName.FillWeight = 140F;
        this.colServiceName.HeaderText = "Hizmet";
        this.colServiceName.Name = "colServiceName";
        //
        // colServiceCategoryText
        //
        this.colServiceCategoryText.DataPropertyName = "CategoryText";
        this.colServiceCategoryText.FillWeight = 80F;
        this.colServiceCategoryText.HeaderText = "Kategori";
        this.colServiceCategoryText.Name = "colServiceCategoryText";
        //
        // colServiceActiveText
        //
        this.colServiceActiveText.DataPropertyName = "ActiveText";
        this.colServiceActiveText.FillWeight = 60F;
        this.colServiceActiveText.HeaderText = "Durum";
        this.colServiceActiveText.Name = "colServiceActiveText";
        //
        // colServiceQuantity
        //
        this.colServiceQuantity.DataPropertyName = "Quantity";
        dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle9.Format = "N0";
        this.colServiceQuantity.DefaultCellStyle = dataGridViewCellStyle9;
        this.colServiceQuantity.FillWeight = 60F;
        this.colServiceQuantity.HeaderText = "Adet";
        this.colServiceQuantity.Name = "colServiceQuantity";
        //
        // colServiceRevenue
        //
        this.colServiceRevenue.DataPropertyName = "Revenue";
        dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle10.Format = "C2";
        this.colServiceRevenue.DefaultCellStyle = dataGridViewCellStyle10;
        this.colServiceRevenue.FillWeight = 100F;
        this.colServiceRevenue.HeaderText = "Ciro";
        this.colServiceRevenue.Name = "colServiceRevenue";
        //
        // lblServiceSummary
        //
        this.lblServiceSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblServiceSummary.Location = new System.Drawing.Point(3, 497);
        this.lblServiceSummary.Name = "lblServiceSummary";
        this.lblServiceSummary.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.lblServiceSummary.Size = new System.Drawing.Size(986, 32);
        this.lblServiceSummary.TabIndex = 2;
        this.lblServiceSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // tpgInvoices
        //
        this.tpgInvoices.Controls.Add(this.dgvInvoices);
        this.tpgInvoices.Controls.Add(this.lblInvoiceSummary);
        this.tpgInvoices.Controls.Add(this.pnlInvoiceFilter);
        this.tpgInvoices.Location = new System.Drawing.Point(4, 24);
        this.tpgInvoices.Name = "tpgInvoices";
        this.tpgInvoices.Padding = new System.Windows.Forms.Padding(3);
        this.tpgInvoices.Size = new System.Drawing.Size(992, 532);
        this.tpgInvoices.TabIndex = 3;
        this.tpgInvoices.Text = "Faturalar";
        this.tpgInvoices.UseVisualStyleBackColor = true;
        //
        // pnlInvoiceFilter
        //
        this.pnlInvoiceFilter.Controls.Add(this.lblInvoiceFrom);
        this.pnlInvoiceFilter.Controls.Add(this.dtpInvoiceFrom);
        this.pnlInvoiceFilter.Controls.Add(this.lblInvoiceTo);
        this.pnlInvoiceFilter.Controls.Add(this.dtpInvoiceTo);
        this.pnlInvoiceFilter.Controls.Add(this.grpPaymentFilter);
        this.pnlInvoiceFilter.Controls.Add(this.btnShowInvoices);
        this.pnlInvoiceFilter.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlInvoiceFilter.Location = new System.Drawing.Point(3, 3);
        this.pnlInvoiceFilter.Name = "pnlInvoiceFilter";
        this.pnlInvoiceFilter.Size = new System.Drawing.Size(986, 58);
        this.pnlInvoiceFilter.TabIndex = 0;
        //
        // lblInvoiceFrom
        //
        this.lblInvoiceFrom.AutoSize = true;
        this.lblInvoiceFrom.Location = new System.Drawing.Point(8, 21);
        this.lblInvoiceFrom.Name = "lblInvoiceFrom";
        this.lblInvoiceFrom.Size = new System.Drawing.Size(62, 15);
        this.lblInvoiceFrom.TabIndex = 0;
        this.lblInvoiceFrom.Text = "Başlangıç:";
        //
        // dtpInvoiceFrom
        //
        this.dtpInvoiceFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpInvoiceFrom.Location = new System.Drawing.Point(78, 18);
        this.dtpInvoiceFrom.Name = "dtpInvoiceFrom";
        this.dtpInvoiceFrom.Size = new System.Drawing.Size(115, 23);
        this.dtpInvoiceFrom.TabIndex = 1;
        //
        // lblInvoiceTo
        //
        this.lblInvoiceTo.AutoSize = true;
        this.lblInvoiceTo.Location = new System.Drawing.Point(205, 21);
        this.lblInvoiceTo.Name = "lblInvoiceTo";
        this.lblInvoiceTo.Size = new System.Drawing.Size(34, 15);
        this.lblInvoiceTo.TabIndex = 2;
        this.lblInvoiceTo.Text = "Bitiş:";
        //
        // dtpInvoiceTo
        //
        this.dtpInvoiceTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpInvoiceTo.Location = new System.Drawing.Point(245, 18);
        this.dtpInvoiceTo.Name = "dtpInvoiceTo";
        this.dtpInvoiceTo.Size = new System.Drawing.Size(115, 23);
        this.dtpInvoiceTo.TabIndex = 3;
        //
        // grpPaymentFilter
        //
        this.grpPaymentFilter.Controls.Add(this.rdbAll);
        this.grpPaymentFilter.Controls.Add(this.rdbPaid);
        this.grpPaymentFilter.Controls.Add(this.rdbUnpaid);
        this.grpPaymentFilter.Location = new System.Drawing.Point(375, 4);
        this.grpPaymentFilter.Name = "grpPaymentFilter";
        this.grpPaymentFilter.Size = new System.Drawing.Size(260, 48);
        this.grpPaymentFilter.TabIndex = 4;
        this.grpPaymentFilter.TabStop = false;
        this.grpPaymentFilter.Text = "Ödeme durumu";
        //
        // rdbAll
        //
        this.rdbAll.AutoSize = true;
        this.rdbAll.Checked = true;
        this.rdbAll.Location = new System.Drawing.Point(12, 19);
        this.rdbAll.Name = "rdbAll";
        this.rdbAll.Size = new System.Drawing.Size(70, 19);
        this.rdbAll.TabIndex = 0;
        this.rdbAll.TabStop = true;
        this.rdbAll.Text = "Tümü";
        this.rdbAll.UseVisualStyleBackColor = true;
        //
        // rdbPaid
        //
        this.rdbPaid.AutoSize = true;
        this.rdbPaid.Location = new System.Drawing.Point(82, 19);
        this.rdbPaid.Name = "rdbPaid";
        this.rdbPaid.Size = new System.Drawing.Size(70, 19);
        this.rdbPaid.TabIndex = 1;
        this.rdbPaid.Text = "Ödendi";
        this.rdbPaid.UseVisualStyleBackColor = true;
        //
        // rdbUnpaid
        //
        this.rdbUnpaid.AutoSize = true;
        this.rdbUnpaid.Location = new System.Drawing.Point(160, 19);
        this.rdbUnpaid.Name = "rdbUnpaid";
        this.rdbUnpaid.Size = new System.Drawing.Size(70, 19);
        this.rdbUnpaid.TabIndex = 2;
        this.rdbUnpaid.Text = "Ödenmedi";
        this.rdbUnpaid.UseVisualStyleBackColor = true;
        //
        // btnShowInvoices
        //
        this.btnShowInvoices.Location = new System.Drawing.Point(655, 13);
        this.btnShowInvoices.Name = "btnShowInvoices";
        this.btnShowInvoices.Size = new System.Drawing.Size(100, 32);
        this.btnShowInvoices.TabIndex = 6;
        this.btnShowInvoices.Text = "Göster";
        this.btnShowInvoices.UseVisualStyleBackColor = false;
        this.btnShowInvoices.Click += this.btnShowInvoices_Click;
        //
        // dgvInvoices
        //
        this.dgvInvoices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colInvoiceNumber,
        this.colInvoiceIssueDate,
        this.colInvoiceGuestName,
        this.colInvoiceRoomNumber,
        this.colInvoiceRoomTotal,
        this.colInvoiceServiceTotal,
        this.colInvoiceVatAmount,
        this.colInvoiceGrandTotal,
        this.colInvoicePaymentText,
        this.colInvoicePaidText});
        this.dgvInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvInvoices.Location = new System.Drawing.Point(3, 61);
        this.dgvInvoices.Name = "dgvInvoices";
        this.dgvInvoices.Size = new System.Drawing.Size(986, 433);
        this.dgvInvoices.TabIndex = 1;
        this.dgvInvoices.CellFormatting += this.dgvInvoices_CellFormatting;
        //
        // colInvoiceNumber
        //
        this.colInvoiceNumber.DataPropertyName = "InvoiceNumber";
        this.colInvoiceNumber.FillWeight = 95F;
        this.colInvoiceNumber.HeaderText = "Fatura No";
        this.colInvoiceNumber.Name = "colInvoiceNumber";
        //
        // colInvoiceIssueDate
        //
        this.colInvoiceIssueDate.DataPropertyName = "IssueDate";
        dataGridViewCellStyle11.Format = "dd.MM.yyyy";
        this.colInvoiceIssueDate.DefaultCellStyle = dataGridViewCellStyle11;
        this.colInvoiceIssueDate.FillWeight = 75F;
        this.colInvoiceIssueDate.HeaderText = "Tarih";
        this.colInvoiceIssueDate.Name = "colInvoiceIssueDate";
        //
        // colInvoiceGuestName
        //
        this.colInvoiceGuestName.DataPropertyName = "GuestName";
        this.colInvoiceGuestName.FillWeight = 105F;
        this.colInvoiceGuestName.HeaderText = "Misafir";
        this.colInvoiceGuestName.Name = "colInvoiceGuestName";
        //
        // colInvoiceRoomNumber
        //
        this.colInvoiceRoomNumber.DataPropertyName = "RoomNumber";
        this.colInvoiceRoomNumber.FillWeight = 45F;
        this.colInvoiceRoomNumber.HeaderText = "Oda";
        this.colInvoiceRoomNumber.Name = "colInvoiceRoomNumber";
        //
        // colInvoiceRoomTotal
        //
        this.colInvoiceRoomTotal.DataPropertyName = "RoomTotal";
        dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle12.Format = "C2";
        this.colInvoiceRoomTotal.DefaultCellStyle = dataGridViewCellStyle12;
        this.colInvoiceRoomTotal.FillWeight = 90F;
        this.colInvoiceRoomTotal.HeaderText = "Oda Tutarı";
        this.colInvoiceRoomTotal.Name = "colInvoiceRoomTotal";
        //
        // colInvoiceServiceTotal
        //
        this.colInvoiceServiceTotal.DataPropertyName = "ServiceTotal";
        dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle13.Format = "C2";
        this.colInvoiceServiceTotal.DefaultCellStyle = dataGridViewCellStyle13;
        this.colInvoiceServiceTotal.FillWeight = 85F;
        this.colInvoiceServiceTotal.HeaderText = "Hizmet";
        this.colInvoiceServiceTotal.Name = "colInvoiceServiceTotal";
        //
        // colInvoiceVatAmount
        //
        this.colInvoiceVatAmount.DataPropertyName = "VatAmount";
        dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle14.Format = "C2";
        this.colInvoiceVatAmount.DefaultCellStyle = dataGridViewCellStyle14;
        this.colInvoiceVatAmount.FillWeight = 85F;
        this.colInvoiceVatAmount.HeaderText = "KDV";
        this.colInvoiceVatAmount.Name = "colInvoiceVatAmount";
        //
        // colInvoiceGrandTotal
        //
        this.colInvoiceGrandTotal.DataPropertyName = "GrandTotal";
        dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle15.Format = "C2";
        this.colInvoiceGrandTotal.DefaultCellStyle = dataGridViewCellStyle15;
        this.colInvoiceGrandTotal.FillWeight = 95F;
        this.colInvoiceGrandTotal.HeaderText = "Toplam";
        this.colInvoiceGrandTotal.Name = "colInvoiceGrandTotal";
        //
        // colInvoicePaymentText
        //
        this.colInvoicePaymentText.DataPropertyName = "PaymentText";
        this.colInvoicePaymentText.FillWeight = 80F;
        this.colInvoicePaymentText.HeaderText = "Ödeme";
        this.colInvoicePaymentText.Name = "colInvoicePaymentText";
        //
        // colInvoicePaidText
        //
        this.colInvoicePaidText.DataPropertyName = "PaidText";
        this.colInvoicePaidText.FillWeight = 70F;
        this.colInvoicePaidText.HeaderText = "Durum";
        this.colInvoicePaidText.Name = "colInvoicePaidText";
        //
        // lblInvoiceSummary
        //
        this.lblInvoiceSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblInvoiceSummary.Location = new System.Drawing.Point(3, 497);
        this.lblInvoiceSummary.Name = "lblInvoiceSummary";
        this.lblInvoiceSummary.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.lblInvoiceSummary.Size = new System.Drawing.Size(986, 32);
        this.lblInvoiceSummary.TabIndex = 2;
        this.lblInvoiceSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // tpgOccupancy
        //
        this.tpgOccupancy.Controls.Add(this.dgvOccupancy);
        this.tpgOccupancy.Controls.Add(this.lblOccupancySummary);
        this.tpgOccupancy.Controls.Add(this.pnlOccupancyFilter);
        this.tpgOccupancy.Location = new System.Drawing.Point(4, 24);
        this.tpgOccupancy.Name = "tpgOccupancy";
        this.tpgOccupancy.Padding = new System.Windows.Forms.Padding(3);
        this.tpgOccupancy.Size = new System.Drawing.Size(992, 532);
        this.tpgOccupancy.TabIndex = 4;
        this.tpgOccupancy.Text = "Doluluk";
        this.tpgOccupancy.UseVisualStyleBackColor = true;
        //
        // pnlOccupancyFilter
        //
        this.pnlOccupancyFilter.Controls.Add(this.lblOccupancyFrom);
        this.pnlOccupancyFilter.Controls.Add(this.dtpOccupancyFrom);
        this.pnlOccupancyFilter.Controls.Add(this.lblOccupancyDays);
        this.pnlOccupancyFilter.Controls.Add(this.nudOccupancyDays);
        this.pnlOccupancyFilter.Controls.Add(this.btnShowOccupancy);
        this.pnlOccupancyFilter.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlOccupancyFilter.Location = new System.Drawing.Point(3, 3);
        this.pnlOccupancyFilter.Name = "pnlOccupancyFilter";
        this.pnlOccupancyFilter.Size = new System.Drawing.Size(986, 58);
        this.pnlOccupancyFilter.TabIndex = 0;
        //
        // lblOccupancyFrom
        //
        this.lblOccupancyFrom.AutoSize = true;
        this.lblOccupancyFrom.Location = new System.Drawing.Point(8, 21);
        this.lblOccupancyFrom.Name = "lblOccupancyFrom";
        this.lblOccupancyFrom.Size = new System.Drawing.Size(62, 15);
        this.lblOccupancyFrom.TabIndex = 0;
        this.lblOccupancyFrom.Text = "Başlangıç:";
        //
        // dtpOccupancyFrom
        //
        this.dtpOccupancyFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpOccupancyFrom.Location = new System.Drawing.Point(78, 18);
        this.dtpOccupancyFrom.Name = "dtpOccupancyFrom";
        this.dtpOccupancyFrom.Size = new System.Drawing.Size(115, 23);
        this.dtpOccupancyFrom.TabIndex = 1;
        //
        // lblOccupancyDays
        //
        this.lblOccupancyDays.AutoSize = true;
        this.lblOccupancyDays.Location = new System.Drawing.Point(205, 21);
        this.lblOccupancyDays.Name = "lblOccupancyDays";
        this.lblOccupancyDays.Size = new System.Drawing.Size(66, 15);
        this.lblOccupancyDays.TabIndex = 2;
        this.lblOccupancyDays.Text = "Gün sayısı:";
        //
        // nudOccupancyDays
        //
        this.nudOccupancyDays.Location = new System.Drawing.Point(280, 18);
        this.nudOccupancyDays.Minimum = new decimal(new int[] {
        1,
        0,
        0,
        0});
        this.nudOccupancyDays.Name = "nudOccupancyDays";
        this.nudOccupancyDays.Size = new System.Drawing.Size(60, 23);
        this.nudOccupancyDays.TabIndex = 3;
        this.nudOccupancyDays.Value = new decimal(new int[] {
        14,
        0,
        0,
        0});
        this.nudOccupancyDays.KeyPress += this.nudOccupancyDays_KeyPress;
        //
        // btnShowOccupancy
        //
        this.btnShowOccupancy.Location = new System.Drawing.Point(360, 13);
        this.btnShowOccupancy.Name = "btnShowOccupancy";
        this.btnShowOccupancy.Size = new System.Drawing.Size(100, 32);
        this.btnShowOccupancy.TabIndex = 6;
        this.btnShowOccupancy.Text = "Göster";
        this.btnShowOccupancy.UseVisualStyleBackColor = false;
        this.btnShowOccupancy.Click += this.btnShowOccupancy_Click;
        //
        // dgvOccupancy
        //
        this.dgvOccupancy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colOccupancyDate,
        this.colOccupancyDayName,
        this.colOccupancyOccupiedRooms,
        this.colOccupancyTotalRooms,
        this.colOccupancyRate});
        this.dgvOccupancy.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvOccupancy.Location = new System.Drawing.Point(3, 61);
        this.dgvOccupancy.Name = "dgvOccupancy";
        this.dgvOccupancy.Size = new System.Drawing.Size(986, 433);
        this.dgvOccupancy.TabIndex = 1;
        //
        // colOccupancyDate
        //
        this.colOccupancyDate.DataPropertyName = "Date";
        dataGridViewCellStyle16.Format = "dd.MM.yyyy";
        this.colOccupancyDate.DefaultCellStyle = dataGridViewCellStyle16;
        this.colOccupancyDate.FillWeight = 90F;
        this.colOccupancyDate.HeaderText = "Tarih";
        this.colOccupancyDate.Name = "colOccupancyDate";
        //
        // colOccupancyDayName
        //
        this.colOccupancyDayName.DataPropertyName = "DayName";
        this.colOccupancyDayName.FillWeight = 90F;
        this.colOccupancyDayName.HeaderText = "Gün";
        this.colOccupancyDayName.Name = "colOccupancyDayName";
        //
        // colOccupancyOccupiedRooms
        //
        this.colOccupancyOccupiedRooms.DataPropertyName = "OccupiedRooms";
        dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle17.Format = "N0";
        this.colOccupancyOccupiedRooms.DefaultCellStyle = dataGridViewCellStyle17;
        this.colOccupancyOccupiedRooms.FillWeight = 80F;
        this.colOccupancyOccupiedRooms.HeaderText = "Dolu Oda";
        this.colOccupancyOccupiedRooms.Name = "colOccupancyOccupiedRooms";
        //
        // colOccupancyTotalRooms
        //
        this.colOccupancyTotalRooms.DataPropertyName = "TotalRooms";
        dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle18.Format = "N0";
        this.colOccupancyTotalRooms.DefaultCellStyle = dataGridViewCellStyle18;
        this.colOccupancyTotalRooms.FillWeight = 80F;
        this.colOccupancyTotalRooms.HeaderText = "Toplam Oda";
        this.colOccupancyTotalRooms.Name = "colOccupancyTotalRooms";
        //
        // colOccupancyRate
        //
        this.colOccupancyRate.DataPropertyName = "OccupancyRate";
        dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle19.Format = "P0";
        this.colOccupancyRate.DefaultCellStyle = dataGridViewCellStyle19;
        this.colOccupancyRate.FillWeight = 80F;
        this.colOccupancyRate.HeaderText = "Doluluk";
        this.colOccupancyRate.Name = "colOccupancyRate";
        //
        // lblOccupancySummary
        //
        this.lblOccupancySummary.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblOccupancySummary.Location = new System.Drawing.Point(3, 497);
        this.lblOccupancySummary.Name = "lblOccupancySummary";
        this.lblOccupancySummary.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.lblOccupancySummary.Size = new System.Drawing.Size(986, 32);
        this.lblOccupancySummary.TabIndex = 2;
        this.lblOccupancySummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // frmReports
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1000, 560);
        this.Controls.Add(this.tabReports);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmReports";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Raporlar";
        this.Load += this.frmReports_Load;
        this.Shown += this.frmReports_Shown;
        ((System.ComponentModel.ISupportInitialize)(this.dgvRoomRevenue)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvGuestSpending)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvServiceSales)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvOccupancy)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudOccupancyDays)).EndInit();
        this.tabReports.ResumeLayout(false);
        this.tpgRoomRevenue.ResumeLayout(false);
        this.pnlRoomFilter.ResumeLayout(false);
        this.tpgGuestSpending.ResumeLayout(false);
        this.pnlGuestFilter.ResumeLayout(false);
        this.tpgServiceSales.ResumeLayout(false);
        this.pnlServiceFilter.ResumeLayout(false);
        this.tpgInvoices.ResumeLayout(false);
        this.pnlInvoiceFilter.ResumeLayout(false);
        this.tpgOccupancy.ResumeLayout(false);
        this.pnlOccupancyFilter.ResumeLayout(false);
        this.grpPaymentFilter.ResumeLayout(false);
        this.pnlRoomFilter.PerformLayout();
        this.pnlGuestFilter.PerformLayout();
        this.pnlServiceFilter.PerformLayout();
        this.pnlInvoiceFilter.PerformLayout();
        this.pnlOccupancyFilter.PerformLayout();
        this.grpPaymentFilter.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TabControl tabReports;
    private System.Windows.Forms.TabPage tpgRoomRevenue;
    private System.Windows.Forms.Panel pnlRoomFilter;
    private System.Windows.Forms.Label lblRoomFrom;
    private System.Windows.Forms.DateTimePicker dtpRoomFrom;
    private System.Windows.Forms.Label lblRoomTo;
    private System.Windows.Forms.DateTimePicker dtpRoomTo;
    private System.Windows.Forms.Label lblRoomType;
    private System.Windows.Forms.ComboBox cmbRoomType;
    private System.Windows.Forms.Button btnShowRoomRevenue;
    private System.Windows.Forms.DataGridView dgvRoomRevenue;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomRoomNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomRoomTypeName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomReservationCount;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomNights;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomRoomTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomGrandTotal;
    private System.Windows.Forms.Label lblRoomSummary;
    private System.Windows.Forms.TabPage tpgGuestSpending;
    private System.Windows.Forms.Panel pnlGuestFilter;
    private System.Windows.Forms.Label lblGuestFrom;
    private System.Windows.Forms.DateTimePicker dtpGuestFrom;
    private System.Windows.Forms.Label lblGuestTo;
    private System.Windows.Forms.DateTimePicker dtpGuestTo;
    private System.Windows.Forms.Button btnShowGuestSpending;
    private System.Windows.Forms.DataGridView dgvGuestSpending;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGuestName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGuestPhone;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGuestInvoiceCount;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGuestGrandTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGuestPaidTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGuestUnpaidTotal;
    private System.Windows.Forms.Label lblGuestSummary;
    private System.Windows.Forms.TabPage tpgServiceSales;
    private System.Windows.Forms.Panel pnlServiceFilter;
    private System.Windows.Forms.Label lblServiceFrom;
    private System.Windows.Forms.DateTimePicker dtpServiceFrom;
    private System.Windows.Forms.Label lblServiceTo;
    private System.Windows.Forms.DateTimePicker dtpServiceTo;
    private System.Windows.Forms.Label lblServiceCategory;
    private System.Windows.Forms.ComboBox cmbServiceCategory;
    private System.Windows.Forms.Button btnShowServiceSales;
    private System.Windows.Forms.DataGridView dgvServiceSales;
    private System.Windows.Forms.DataGridViewTextBoxColumn colServiceName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colServiceCategoryText;
    private System.Windows.Forms.DataGridViewTextBoxColumn colServiceActiveText;
    private System.Windows.Forms.DataGridViewTextBoxColumn colServiceQuantity;
    private System.Windows.Forms.DataGridViewTextBoxColumn colServiceRevenue;
    private System.Windows.Forms.Label lblServiceSummary;
    private System.Windows.Forms.TabPage tpgInvoices;
    private System.Windows.Forms.Panel pnlInvoiceFilter;
    private System.Windows.Forms.Label lblInvoiceFrom;
    private System.Windows.Forms.DateTimePicker dtpInvoiceFrom;
    private System.Windows.Forms.Label lblInvoiceTo;
    private System.Windows.Forms.DateTimePicker dtpInvoiceTo;
    private System.Windows.Forms.GroupBox grpPaymentFilter;
    private System.Windows.Forms.RadioButton rdbAll;
    private System.Windows.Forms.RadioButton rdbPaid;
    private System.Windows.Forms.RadioButton rdbUnpaid;
    private System.Windows.Forms.Button btnShowInvoices;
    private System.Windows.Forms.DataGridView dgvInvoices;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceIssueDate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceGuestName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceRoomNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceRoomTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceServiceTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceVatAmount;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceGrandTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoicePaymentText;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoicePaidText;
    private System.Windows.Forms.Label lblInvoiceSummary;
    private System.Windows.Forms.TabPage tpgOccupancy;
    private System.Windows.Forms.Panel pnlOccupancyFilter;
    private System.Windows.Forms.Label lblOccupancyFrom;
    private System.Windows.Forms.DateTimePicker dtpOccupancyFrom;
    private System.Windows.Forms.Label lblOccupancyDays;
    private System.Windows.Forms.NumericUpDown nudOccupancyDays;
    private System.Windows.Forms.Button btnShowOccupancy;
    private System.Windows.Forms.DataGridView dgvOccupancy;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOccupancyDate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOccupancyDayName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOccupancyOccupiedRooms;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOccupancyTotalRooms;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOccupancyRate;
    private System.Windows.Forms.Label lblOccupancySummary;
}
