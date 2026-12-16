// Mümin Yılmazer — Rezervasyon Modülü

namespace HotelReservation.Forms;

// Rezervasyonlar penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmReservations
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
        this.components = new System.ComponentModel.Container();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        this.dgvReservations = new System.Windows.Forms.DataGridView();
        this.colGuestName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoomNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoomTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCheckInDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCheckOutDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colNights = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGuestCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatusText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInvoiceText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.cmsReservations = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.mnuEditItem = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuServicesItem = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuInvoiceItem = new System.Windows.Forms.ToolStripMenuItem();
        this.grpSummary = new System.Windows.Forms.GroupBox();
        this.lblStay = new System.Windows.Forms.Label();
        this.lblRoomTotal = new System.Windows.Forms.Label();
        this.lblServiceTotal = new System.Windows.Forms.Label();
        this.lblPriceRule = new System.Windows.Forms.Label();
        this.lblNote = new System.Windows.Forms.Label();
        this.pnlButtons = new System.Windows.Forms.Panel();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.btnServices = new System.Windows.Forms.Button();
        this.btnCreateInvoice = new System.Windows.Forms.Button();
        this.pnlFilter = new System.Windows.Forms.Panel();
        this.lblSearch = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.lblStatusFilter = new System.Windows.Forms.Label();
        this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
        this.btnRefresh = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).BeginInit();
        this.grpSummary.SuspendLayout();
        this.pnlButtons.SuspendLayout();
        this.pnlFilter.SuspendLayout();
        this.cmsReservations.SuspendLayout();
        this.SuspendLayout();
        //
        // dgvReservations
        //
        this.dgvReservations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colGuestName,
        this.colRoomNumber,
        this.colRoomTypeName,
        this.colCheckInDate,
        this.colCheckOutDate,
        this.colNights,
        this.colGuestCount,
        this.colStatusText,
        this.colInvoiceText});
        this.dgvReservations.ContextMenuStrip = this.cmsReservations;
        this.dgvReservations.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvReservations.Location = new System.Drawing.Point(0, 52);
        this.dgvReservations.Name = "dgvReservations";
        this.dgvReservations.Size = new System.Drawing.Size(830, 533);
        this.dgvReservations.TabIndex = 0;
        this.dgvReservations.CellDoubleClick += this.dgvReservations_CellDoubleClick;
        this.dgvReservations.CellMouseDown += this.dgvReservations_CellMouseDown;
        this.dgvReservations.CurrentCellChanged += this.dgvReservations_CurrentCellChanged;
        //
        // colGuestName
        //
        this.colGuestName.DataPropertyName = "GuestName";
        this.colGuestName.FillWeight = 110F;
        this.colGuestName.HeaderText = "Misafir";
        this.colGuestName.Name = "colGuestName";
        //
        // colRoomNumber
        //
        this.colRoomNumber.DataPropertyName = "RoomNumber";
        this.colRoomNumber.FillWeight = 45F;
        this.colRoomNumber.HeaderText = "Oda";
        this.colRoomNumber.Name = "colRoomNumber";
        //
        // colRoomTypeName
        //
        this.colRoomTypeName.DataPropertyName = "RoomTypeName";
        this.colRoomTypeName.FillWeight = 125F;
        this.colRoomTypeName.HeaderText = "Oda Tipi";
        this.colRoomTypeName.Name = "colRoomTypeName";
        //
        // colCheckInDate
        //
        this.colCheckInDate.DataPropertyName = "CheckInDate";
        dataGridViewCellStyle1.Format = "dd.MM.yyyy";
        this.colCheckInDate.DefaultCellStyle = dataGridViewCellStyle1;
        this.colCheckInDate.FillWeight = 85F;
        this.colCheckInDate.HeaderText = "Giriş";
        this.colCheckInDate.Name = "colCheckInDate";
        //
        // colCheckOutDate
        //
        this.colCheckOutDate.DataPropertyName = "CheckOutDate";
        dataGridViewCellStyle2.Format = "dd.MM.yyyy";
        this.colCheckOutDate.DefaultCellStyle = dataGridViewCellStyle2;
        this.colCheckOutDate.FillWeight = 85F;
        this.colCheckOutDate.HeaderText = "Çıkış";
        this.colCheckOutDate.Name = "colCheckOutDate";
        //
        // colNights
        //
        this.colNights.DataPropertyName = "Nights";
        this.colNights.FillWeight = 48F;
        this.colNights.HeaderText = "Gece";
        this.colNights.Name = "colNights";
        //
        // colGuestCount
        //
        this.colGuestCount.DataPropertyName = "GuestCount";
        this.colGuestCount.FillWeight = 42F;
        this.colGuestCount.HeaderText = "Kişi";
        this.colGuestCount.Name = "colGuestCount";
        //
        // colStatusText
        //
        this.colStatusText.DataPropertyName = "StatusText";
        this.colStatusText.FillWeight = 88F;
        this.colStatusText.HeaderText = "Durum";
        this.colStatusText.Name = "colStatusText";
        //
        // colInvoiceText
        //
        this.colInvoiceText.DataPropertyName = "InvoiceText";
        this.colInvoiceText.FillWeight = 78F;
        this.colInvoiceText.HeaderText = "Fatura";
        this.colInvoiceText.Name = "colInvoiceText";
        //
        // cmsReservations
        //
        this.cmsReservations.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuEditItem,
        this.mnuDeleteItem,
        this.mnuServicesItem,
        this.mnuInvoiceItem});
        this.cmsReservations.Name = "cmsReservations";
        this.cmsReservations.Size = new System.Drawing.Size(150, 92);
        //
        // mnuEditItem
        //
        this.mnuEditItem.Enabled = false;
        this.mnuEditItem.Name = "mnuEditItem";
        this.mnuEditItem.Size = new System.Drawing.Size(119, 22);
        this.mnuEditItem.Text = "Düzenle";
        this.mnuEditItem.Click += this.mnuEditItem_Click;
        //
        // mnuDeleteItem
        //
        this.mnuDeleteItem.Enabled = false;
        this.mnuDeleteItem.Name = "mnuDeleteItem";
        this.mnuDeleteItem.Size = new System.Drawing.Size(119, 22);
        this.mnuDeleteItem.Text = "Sil";
        this.mnuDeleteItem.Click += this.mnuDeleteItem_Click;
        //
        // mnuServicesItem
        //
        this.mnuServicesItem.Enabled = false;
        this.mnuServicesItem.Name = "mnuServicesItem";
        this.mnuServicesItem.Size = new System.Drawing.Size(149, 22);
        this.mnuServicesItem.Text = "Ek Hizmetler…";
        this.mnuServicesItem.Click += this.mnuServicesItem_Click;
        //
        // mnuInvoiceItem
        //
        this.mnuInvoiceItem.Enabled = false;
        this.mnuInvoiceItem.Name = "mnuInvoiceItem";
        this.mnuInvoiceItem.Size = new System.Drawing.Size(149, 22);
        this.mnuInvoiceItem.Text = "Fatura Kes…";
        this.mnuInvoiceItem.Click += this.mnuInvoiceItem_Click;
        //
        // grpSummary
        //
        this.grpSummary.Controls.Add(this.lblStay);
        this.grpSummary.Controls.Add(this.lblRoomTotal);
        this.grpSummary.Controls.Add(this.lblServiceTotal);
        this.grpSummary.Controls.Add(this.lblPriceRule);
        this.grpSummary.Controls.Add(this.lblNote);
        this.grpSummary.Dock = System.Windows.Forms.DockStyle.Right;
        this.grpSummary.Location = new System.Drawing.Point(830, 52);
        this.grpSummary.Name = "grpSummary";
        this.grpSummary.Size = new System.Drawing.Size(270, 533);
        this.grpSummary.TabIndex = 1;
        this.grpSummary.TabStop = false;
        this.grpSummary.Text = "Konaklama Özeti";
        //
        // lblStay
        //
        this.lblStay.Location = new System.Drawing.Point(12, 28);
        this.lblStay.Name = "lblStay";
        this.lblStay.Size = new System.Drawing.Size(246, 44);
        this.lblStay.TabIndex = 0;
        //
        // lblRoomTotal
        //
        this.lblRoomTotal.Location = new System.Drawing.Point(12, 82);
        this.lblRoomTotal.Name = "lblRoomTotal";
        this.lblRoomTotal.Size = new System.Drawing.Size(246, 44);
        this.lblRoomTotal.TabIndex = 1;
        //
        // lblServiceTotal
        //
        this.lblServiceTotal.Location = new System.Drawing.Point(12, 136);
        this.lblServiceTotal.Name = "lblServiceTotal";
        this.lblServiceTotal.Size = new System.Drawing.Size(246, 44);
        this.lblServiceTotal.TabIndex = 2;
        //
        // lblPriceRule
        //
        this.lblPriceRule.Location = new System.Drawing.Point(12, 190);
        this.lblPriceRule.Name = "lblPriceRule";
        this.lblPriceRule.Size = new System.Drawing.Size(246, 84);
        this.lblPriceRule.TabIndex = 3;
        //
        // lblNote
        //
        this.lblNote.Location = new System.Drawing.Point(12, 284);
        this.lblNote.Name = "lblNote";
        this.lblNote.Size = new System.Drawing.Size(246, 226);
        this.lblNote.TabIndex = 4;
        //
        // pnlButtons
        //
        this.pnlButtons.Controls.Add(this.btnAdd);
        this.pnlButtons.Controls.Add(this.btnRefresh);
        this.pnlButtons.Controls.Add(this.btnEdit);
        this.pnlButtons.Controls.Add(this.btnDelete);
        this.pnlButtons.Controls.Add(this.btnServices);
        this.pnlButtons.Controls.Add(this.btnCreateInvoice);
        this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlButtons.Location = new System.Drawing.Point(0, 585);
        this.pnlButtons.Name = "pnlButtons";
        this.pnlButtons.Size = new System.Drawing.Size(1100, 55);
        this.pnlButtons.TabIndex = 2;
        //
        // btnAdd
        //
        this.btnAdd.Location = new System.Drawing.Point(12, 11);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(150, 34);
        this.btnAdd.TabIndex = 0;
        this.btnAdd.Text = "Yeni Rezervasyon";
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.Click += this.btnAdd_Click;
        //
        // btnEdit
        //
        this.btnEdit.Enabled = false;
        this.btnEdit.Location = new System.Drawing.Point(172, 11);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(120, 34);
        this.btnEdit.TabIndex = 1;
        this.btnEdit.Text = "Düzenle";
        this.btnEdit.UseVisualStyleBackColor = false;
        this.btnEdit.Click += this.btnEdit_Click;
        //
        // btnDelete
        //
        this.btnDelete.Enabled = false;
        this.btnDelete.Location = new System.Drawing.Point(302, 11);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(120, 34);
        this.btnDelete.TabIndex = 2;
        this.btnDelete.Text = "Sil";
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Click += this.btnDelete_Click;
        //
        // btnServices
        //
        this.btnServices.Enabled = false;
        this.btnServices.Location = new System.Drawing.Point(432, 11);
        this.btnServices.Name = "btnServices";
        this.btnServices.Size = new System.Drawing.Size(140, 34);
        this.btnServices.TabIndex = 3;
        this.btnServices.Text = "Ek Hizmetler…";
        this.btnServices.UseVisualStyleBackColor = false;
        this.btnServices.Click += this.btnServices_Click;
        //
        // btnCreateInvoice
        //
        this.btnCreateInvoice.Enabled = false;
        this.btnCreateInvoice.Location = new System.Drawing.Point(582, 11);
        this.btnCreateInvoice.Name = "btnCreateInvoice";
        this.btnCreateInvoice.Size = new System.Drawing.Size(140, 34);
        this.btnCreateInvoice.TabIndex = 4;
        this.btnCreateInvoice.Text = "Fatura Kes…";
        this.btnCreateInvoice.UseVisualStyleBackColor = false;
        this.btnCreateInvoice.Click += this.btnCreateInvoice_Click;
        //
        // pnlFilter
        //
        this.pnlFilter.Controls.Add(this.lblSearch);
        this.pnlFilter.Controls.Add(this.txtSearch);
        this.pnlFilter.Controls.Add(this.lblStatusFilter);
        this.pnlFilter.Controls.Add(this.cmbStatusFilter);
        this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlFilter.Location = new System.Drawing.Point(0, 0);
        this.pnlFilter.Name = "pnlFilter";
        this.pnlFilter.Size = new System.Drawing.Size(1100, 52);
        this.pnlFilter.TabIndex = 3;
        //
        // lblSearch
        //
        this.lblSearch.AutoSize = true;
        this.lblSearch.Location = new System.Drawing.Point(12, 17);
        this.lblSearch.Name = "lblSearch";
        this.lblSearch.Size = new System.Drawing.Size(30, 15);
        this.lblSearch.TabIndex = 0;
        this.lblSearch.Text = "Ara:";
        //
        // txtSearch
        //
        this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtSearch.Location = new System.Drawing.Point(55, 14);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Misafir adı veya oda no";
        this.txtSearch.Size = new System.Drawing.Size(260, 23);
        this.txtSearch.TabIndex = 1;
        this.txtSearch.TextChanged += this.txtSearch_TextChanged;
        //
        // lblStatusFilter
        //
        this.lblStatusFilter.AutoSize = true;
        this.lblStatusFilter.Location = new System.Drawing.Point(335, 17);
        this.lblStatusFilter.Name = "lblStatusFilter";
        this.lblStatusFilter.Size = new System.Drawing.Size(44, 15);
        this.lblStatusFilter.TabIndex = 2;
        this.lblStatusFilter.Text = "Durum:";
        //
        // cmbStatusFilter
        //
        this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatusFilter.Location = new System.Drawing.Point(395, 13);
        this.cmbStatusFilter.Name = "cmbStatusFilter";
        this.cmbStatusFilter.Size = new System.Drawing.Size(160, 23);
        this.cmbStatusFilter.TabIndex = 3;
        this.cmbStatusFilter.SelectedIndexChanged += this.cmbStatusFilter_SelectedIndexChanged;
        //
        // btnRefresh
        //
        this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnRefresh.Location = new System.Drawing.Point(968, 11);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(120, 34);
        this.btnRefresh.TabIndex = 5;
        this.btnRefresh.Text = "Yenile";
        this.btnRefresh.UseVisualStyleBackColor = false;
        this.btnRefresh.Click += this.btnRefresh_Click;
        //
        // frmReservations
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1100, 640);
        this.Controls.Add(this.dgvReservations);
        this.Controls.Add(this.grpSummary);
        this.Controls.Add(this.pnlButtons);
        this.Controls.Add(this.pnlFilter);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmReservations";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Rezervasyonlar";
        this.Activated += this.frmReservations_Activated;
        this.Load += this.frmReservations_Load;
        ((System.ComponentModel.ISupportInitialize)(this.dgvReservations)).EndInit();
        this.grpSummary.ResumeLayout(false);
        this.pnlButtons.ResumeLayout(false);
        this.pnlFilter.ResumeLayout(false);
        this.pnlFilter.PerformLayout();
        this.cmsReservations.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.DataGridView dgvReservations;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGuestName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomTypeName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCheckInDate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCheckOutDate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNights;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGuestCount;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatusText;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceText;
    private System.Windows.Forms.ContextMenuStrip cmsReservations;
    private System.Windows.Forms.ToolStripMenuItem mnuEditItem;
    private System.Windows.Forms.ToolStripMenuItem mnuDeleteItem;
    private System.Windows.Forms.ToolStripMenuItem mnuServicesItem;
    private System.Windows.Forms.ToolStripMenuItem mnuInvoiceItem;
    private System.Windows.Forms.GroupBox grpSummary;
    private System.Windows.Forms.Label lblStay;
    private System.Windows.Forms.Label lblRoomTotal;
    private System.Windows.Forms.Label lblServiceTotal;
    private System.Windows.Forms.Label lblPriceRule;
    private System.Windows.Forms.Label lblNote;
    private System.Windows.Forms.Panel pnlButtons;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnServices;
    private System.Windows.Forms.Button btnCreateInvoice;
    private System.Windows.Forms.Panel pnlFilter;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Label lblStatusFilter;
    private System.Windows.Forms.ComboBox cmbStatusFilter;
    private System.Windows.Forms.Button btnRefresh;
}
