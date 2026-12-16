// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Forms;

// Oda tipleri penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmRoomTypes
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
        this.dgvRoomTypes = new System.Windows.Forms.DataGridView();
        this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCategoryText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colBasePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colMaxGuests = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.cmsRoomTypes = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.mnuEditItem = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
        this.pnlButtons = new System.Windows.Forms.Panel();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.btnRefresh = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgvRoomTypes)).BeginInit();
        this.cmsRoomTypes.SuspendLayout();
        this.pnlButtons.SuspendLayout();
        this.SuspendLayout();
        //
        // dgvRoomTypes
        //
        this.dgvRoomTypes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colName,
        this.colCategoryText,
        this.colBasePrice,
        this.colMaxGuests,
        this.colDescription});
        this.dgvRoomTypes.ContextMenuStrip = this.cmsRoomTypes;
        this.dgvRoomTypes.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvRoomTypes.Location = new System.Drawing.Point(0, 0);
        this.dgvRoomTypes.Name = "dgvRoomTypes";
        this.dgvRoomTypes.Size = new System.Drawing.Size(900, 395);
        this.dgvRoomTypes.TabIndex = 0;
        this.dgvRoomTypes.CellDoubleClick += this.dgvRoomTypes_CellDoubleClick;
        this.dgvRoomTypes.CellMouseDown += this.dgvRoomTypes_CellMouseDown;
        this.dgvRoomTypes.CurrentCellChanged += this.dgvRoomTypes_CurrentCellChanged;
        //
        // colName
        //
        this.colName.DataPropertyName = "Name";
        this.colName.FillWeight = 90F;
        this.colName.HeaderText = "Ad";
        this.colName.Name = "colName";
        //
        // colCategoryText
        //
        this.colCategoryText.DataPropertyName = "CategoryText";
        this.colCategoryText.FillWeight = 60F;
        this.colCategoryText.HeaderText = "Kategori";
        this.colCategoryText.Name = "colCategoryText";
        //
        // colBasePrice
        //
        this.colBasePrice.DataPropertyName = "BasePrice";
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle1.Format = "C2";
        this.colBasePrice.DefaultCellStyle = dataGridViewCellStyle1;
        this.colBasePrice.FillWeight = 70F;
        this.colBasePrice.HeaderText = "Gecelik Fiyat";
        this.colBasePrice.Name = "colBasePrice";
        //
        // colMaxGuests
        //
        this.colMaxGuests.DataPropertyName = "MaxGuests";
        this.colMaxGuests.FillWeight = 50F;
        this.colMaxGuests.HeaderText = "Kapasite";
        this.colMaxGuests.Name = "colMaxGuests";
        //
        // colDescription
        //
        this.colDescription.DataPropertyName = "Description";
        this.colDescription.FillWeight = 180F;
        this.colDescription.HeaderText = "Açıklama";
        this.colDescription.Name = "colDescription";
        //
        // cmsRoomTypes
        //
        this.cmsRoomTypes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuEditItem,
        this.mnuDeleteItem});
        this.cmsRoomTypes.Name = "cmsRoomTypes";
        this.cmsRoomTypes.Size = new System.Drawing.Size(120, 48);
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
        // pnlButtons
        //
        this.pnlButtons.Controls.Add(this.btnAdd);
        this.pnlButtons.Controls.Add(this.btnEdit);
        this.pnlButtons.Controls.Add(this.btnDelete);
        this.pnlButtons.Controls.Add(this.btnRefresh);
        this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlButtons.Location = new System.Drawing.Point(0, 395);
        this.pnlButtons.Name = "pnlButtons";
        this.pnlButtons.Size = new System.Drawing.Size(900, 55);
        this.pnlButtons.TabIndex = 1;
        //
        // btnAdd
        //
        this.btnAdd.Location = new System.Drawing.Point(12, 11);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(140, 34);
        this.btnAdd.TabIndex = 0;
        this.btnAdd.Text = "Yeni Oda Tipi";
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.Click += this.btnAdd_Click;
        //
        // btnEdit
        //
        this.btnEdit.Enabled = false;
        this.btnEdit.Location = new System.Drawing.Point(162, 11);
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
        this.btnDelete.Location = new System.Drawing.Point(292, 11);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(120, 34);
        this.btnDelete.TabIndex = 2;
        this.btnDelete.Text = "Sil";
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Click += this.btnDelete_Click;
        //
        // btnRefresh
        //
        this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnRefresh.Location = new System.Drawing.Point(768, 11);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(120, 34);
        this.btnRefresh.TabIndex = 3;
        this.btnRefresh.Text = "Yenile";
        this.btnRefresh.UseVisualStyleBackColor = false;
        this.btnRefresh.Click += this.btnRefresh_Click;
        //
        // frmRoomTypes
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 450);
        this.Controls.Add(this.dgvRoomTypes);
        this.Controls.Add(this.pnlButtons);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmRoomTypes";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Oda Tipleri";
        this.Activated += this.frmRoomTypes_Activated;
        this.Load += this.frmRoomTypes_Load;
        ((System.ComponentModel.ISupportInitialize)(this.dgvRoomTypes)).EndInit();
        this.cmsRoomTypes.ResumeLayout(false);
        this.pnlButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.DataGridView dgvRoomTypes;
    private System.Windows.Forms.DataGridViewTextBoxColumn colName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryText;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBasePrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMaxGuests;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
    private System.Windows.Forms.ContextMenuStrip cmsRoomTypes;
    private System.Windows.Forms.ToolStripMenuItem mnuEditItem;
    private System.Windows.Forms.ToolStripMenuItem mnuDeleteItem;
    private System.Windows.Forms.Panel pnlButtons;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnRefresh;
}
