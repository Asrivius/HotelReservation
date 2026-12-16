// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Forms;

// Odalar penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmRooms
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
        this.pnlFilter = new System.Windows.Forms.Panel();
        this.lblSearch = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.lblStatusFilter = new System.Windows.Forms.Label();
        this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
        this.btnRefresh = new System.Windows.Forms.Button();
        this.dgvRooms = new System.Windows.Forms.DataGridView();
        this.colRoomNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colFloor = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoomTypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCategoryText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatusText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colBasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colAmenitiesText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.cmsRooms = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.mnuEditItem = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
        this.grpDetail = new System.Windows.Forms.GroupBox();
        this.picRoom = new System.Windows.Forms.PictureBox();
        this.lblNoImage = new System.Windows.Forms.Label();
        this.lblAmenities = new System.Windows.Forms.Label();
        this.pnlButtons = new System.Windows.Forms.Panel();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.pnlFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
        this.cmsRooms.SuspendLayout();
        this.grpDetail.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picRoom)).BeginInit();
        this.pnlButtons.SuspendLayout();
        this.SuspendLayout();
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
        this.pnlFilter.Size = new System.Drawing.Size(1000, 52);
        this.pnlFilter.TabIndex = 0;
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
        this.txtSearch.PlaceholderText = "Oda no veya oda tipi";
        this.txtSearch.Size = new System.Drawing.Size(220, 23);
        this.txtSearch.TabIndex = 1;
        this.txtSearch.TextChanged += this.txtSearch_TextChanged;
        //
        // lblStatusFilter
        //
        this.lblStatusFilter.AutoSize = true;
        this.lblStatusFilter.Location = new System.Drawing.Point(295, 17);
        this.lblStatusFilter.Name = "lblStatusFilter";
        this.lblStatusFilter.Size = new System.Drawing.Size(44, 15);
        this.lblStatusFilter.TabIndex = 2;
        this.lblStatusFilter.Text = "Durum:";
        //
        // cmbStatusFilter
        //
        this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatusFilter.Location = new System.Drawing.Point(355, 13);
        this.cmbStatusFilter.Name = "cmbStatusFilter";
        this.cmbStatusFilter.Size = new System.Drawing.Size(160, 23);
        this.cmbStatusFilter.TabIndex = 3;
        this.cmbStatusFilter.SelectedIndexChanged += this.cmbStatusFilter_SelectedIndexChanged;
        //
        // btnRefresh
        //
        this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnRefresh.Location = new System.Drawing.Point(868, 11);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(120, 34);
        this.btnRefresh.TabIndex = 3;
        this.btnRefresh.Text = "Yenile";
        this.btnRefresh.UseVisualStyleBackColor = false;
        this.btnRefresh.Click += this.btnRefresh_Click;
        //
        // dgvRooms
        //
        this.dgvRooms.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colRoomNumber,
        this.colFloor,
        this.colRoomTypeName,
        this.colCategoryText,
        this.colStatusText,
        this.colBasePrice,
        this.colAmenitiesText});
        this.dgvRooms.ContextMenuStrip = this.cmsRooms;
        this.dgvRooms.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvRooms.Location = new System.Drawing.Point(0, 52);
        this.dgvRooms.Name = "dgvRooms";
        this.dgvRooms.Size = new System.Drawing.Size(680, 513);
        this.dgvRooms.TabIndex = 1;
        this.dgvRooms.CellDoubleClick += this.dgvRooms_CellDoubleClick;
        this.dgvRooms.CellMouseDown += this.dgvRooms_CellMouseDown;
        this.dgvRooms.CurrentCellChanged += this.dgvRooms_CurrentCellChanged;
        //
        // colRoomNumber
        //
        this.colRoomNumber.DataPropertyName = "RoomNumber";
        this.colRoomNumber.FillWeight = 60F;
        this.colRoomNumber.HeaderText = "Oda No";
        this.colRoomNumber.Name = "colRoomNumber";
        //
        // colFloor
        //
        this.colFloor.DataPropertyName = "Floor";
        this.colFloor.FillWeight = 35F;
        this.colFloor.HeaderText = "Kat";
        this.colFloor.Name = "colFloor";
        //
        // colRoomTypeName
        //
        this.colRoomTypeName.DataPropertyName = "RoomTypeName";
        this.colRoomTypeName.FillWeight = 100F;
        this.colRoomTypeName.HeaderText = "Oda Tipi";
        this.colRoomTypeName.Name = "colRoomTypeName";
        //
        // colCategoryText
        //
        this.colCategoryText.DataPropertyName = "CategoryText";
        this.colCategoryText.FillWeight = 65F;
        this.colCategoryText.HeaderText = "Kategori";
        this.colCategoryText.Name = "colCategoryText";
        //
        // colStatusText
        //
        this.colStatusText.DataPropertyName = "StatusText";
        this.colStatusText.FillWeight = 70F;
        this.colStatusText.HeaderText = "Durum";
        this.colStatusText.Name = "colStatusText";
        //
        // colBasePrice
        //
        this.colBasePrice.DataPropertyName = "BasePrice";
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle1.Format = "C2";
        this.colBasePrice.DefaultCellStyle = dataGridViewCellStyle1;
        this.colBasePrice.FillWeight = 85F;
        this.colBasePrice.HeaderText = "Gecelik Fiyat";
        this.colBasePrice.Name = "colBasePrice";
        //
        // colAmenitiesText
        //
        this.colAmenitiesText.DataPropertyName = "AmenitiesText";
        this.colAmenitiesText.FillWeight = 220F;
        this.colAmenitiesText.HeaderText = "Özellikler";
        this.colAmenitiesText.Name = "colAmenitiesText";
        //
        // cmsRooms
        //
        this.cmsRooms.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuEditItem,
        this.mnuDeleteItem});
        this.cmsRooms.Name = "cmsRooms";
        this.cmsRooms.Size = new System.Drawing.Size(120, 48);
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
        // grpDetail
        //
        this.grpDetail.Controls.Add(this.picRoom);
        this.grpDetail.Controls.Add(this.lblNoImage);
        this.grpDetail.Controls.Add(this.lblAmenities);
        this.grpDetail.Dock = System.Windows.Forms.DockStyle.Right;
        this.grpDetail.Location = new System.Drawing.Point(680, 52);
        this.grpDetail.Name = "grpDetail";
        this.grpDetail.Padding = new System.Windows.Forms.Padding(8);
        this.grpDetail.Size = new System.Drawing.Size(320, 513);
        this.grpDetail.TabIndex = 2;
        this.grpDetail.TabStop = false;
        this.grpDetail.Text = "Oda Detayı";
        //
        // picRoom
        //
        this.picRoom.Dock = System.Windows.Forms.DockStyle.Fill;
        this.picRoom.Location = new System.Drawing.Point(8, 24);
        this.picRoom.Name = "picRoom";
        this.picRoom.Size = new System.Drawing.Size(304, 371);
        this.picRoom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picRoom.TabIndex = 0;
        this.picRoom.TabStop = false;
        //
        // lblNoImage
        //
        this.lblNoImage.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblNoImage.Location = new System.Drawing.Point(8, 24);
        this.lblNoImage.Name = "lblNoImage";
        this.lblNoImage.Size = new System.Drawing.Size(304, 371);
        this.lblNoImage.TabIndex = 1;
        this.lblNoImage.Text = "Fotoğraf yok";
        this.lblNoImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblNoImage.Visible = false;
        //
        // lblAmenities
        //
        this.lblAmenities.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.lblAmenities.Location = new System.Drawing.Point(8, 395);
        this.lblAmenities.Name = "lblAmenities";
        this.lblAmenities.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        this.lblAmenities.Size = new System.Drawing.Size(304, 110);
        this.lblAmenities.TabIndex = 2;
        //
        // pnlButtons
        //
        this.pnlButtons.Controls.Add(this.btnAdd);
        this.pnlButtons.Controls.Add(this.btnRefresh);
        this.pnlButtons.Controls.Add(this.btnEdit);
        this.pnlButtons.Controls.Add(this.btnDelete);
        this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlButtons.Location = new System.Drawing.Point(0, 565);
        this.pnlButtons.Name = "pnlButtons";
        this.pnlButtons.Size = new System.Drawing.Size(1000, 55);
        this.pnlButtons.TabIndex = 3;
        //
        // btnAdd
        //
        this.btnAdd.Location = new System.Drawing.Point(12, 11);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(120, 34);
        this.btnAdd.TabIndex = 0;
        this.btnAdd.Text = "Yeni Oda";
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.Click += this.btnAdd_Click;
        //
        // btnEdit
        //
        this.btnEdit.Enabled = false;
        this.btnEdit.Location = new System.Drawing.Point(142, 11);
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
        this.btnDelete.Location = new System.Drawing.Point(272, 11);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(120, 34);
        this.btnDelete.TabIndex = 2;
        this.btnDelete.Text = "Sil";
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Click += this.btnDelete_Click;
        //
        // frmRooms
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1000, 620);
        this.Controls.Add(this.dgvRooms);
        this.Controls.Add(this.grpDetail);
        this.Controls.Add(this.pnlButtons);
        this.Controls.Add(this.pnlFilter);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmRooms";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Odalar";
        this.Activated += this.frmRooms_Activated;
        this.Load += this.frmRooms_Load;
        this.pnlFilter.ResumeLayout(false);
        this.pnlFilter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
        this.cmsRooms.ResumeLayout(false);
        this.grpDetail.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picRoom)).EndInit();
        this.pnlButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlFilter;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Label lblStatusFilter;
    private System.Windows.Forms.ComboBox cmbStatusFilter;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.DataGridView dgvRooms;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFloor;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomTypeName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryText;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatusText;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBasePrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAmenitiesText;
    private System.Windows.Forms.ContextMenuStrip cmsRooms;
    private System.Windows.Forms.ToolStripMenuItem mnuEditItem;
    private System.Windows.Forms.ToolStripMenuItem mnuDeleteItem;
    private System.Windows.Forms.GroupBox grpDetail;
    private System.Windows.Forms.PictureBox picRoom;
    private System.Windows.Forms.Label lblNoImage;
    private System.Windows.Forms.Label lblAmenities;
    private System.Windows.Forms.Panel pnlButtons;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
}
