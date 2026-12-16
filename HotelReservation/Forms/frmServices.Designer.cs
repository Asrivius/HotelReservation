// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Forms;

// Hizmetler penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmServices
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
        this.dgvServices = new System.Windows.Forms.DataGridView();
        this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colCategoryText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colActiveText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.cmsServices = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.mnuEditItem = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
        this.pnlButtons = new System.Windows.Forms.Panel();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.btnRefresh = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
        this.pnlButtons.SuspendLayout();
        this.cmsServices.SuspendLayout();
        this.SuspendLayout();
        //
        // dgvServices
        //
        this.dgvServices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colName,
        this.colCategoryText,
        this.colUnitPrice,
        this.colActiveText});
        this.dgvServices.ContextMenuStrip = this.cmsServices;
        this.dgvServices.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvServices.Location = new System.Drawing.Point(0, 0);
        this.dgvServices.Name = "dgvServices";
        this.dgvServices.Size = new System.Drawing.Size(800, 445);
        this.dgvServices.TabIndex = 0;
        this.dgvServices.CellDoubleClick += this.dgvServices_CellDoubleClick;
        this.dgvServices.CellMouseDown += this.dgvServices_CellMouseDown;
        this.dgvServices.CurrentCellChanged += this.dgvServices_CurrentCellChanged;
        //
        // colName
        //
        this.colName.DataPropertyName = "Name";
        this.colName.FillWeight = 150F;
        this.colName.HeaderText = "Hizmet";
        this.colName.Name = "colName";
        //
        // colCategoryText
        //
        this.colCategoryText.DataPropertyName = "CategoryText";
        this.colCategoryText.FillWeight = 80F;
        this.colCategoryText.HeaderText = "Kategori";
        this.colCategoryText.Name = "colCategoryText";
        //
        // colUnitPrice
        //
        this.colUnitPrice.DataPropertyName = "UnitPrice";
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle1.Format = "C2";
        this.colUnitPrice.DefaultCellStyle = dataGridViewCellStyle1;
        this.colUnitPrice.FillWeight = 80F;
        this.colUnitPrice.HeaderText = "Birim Fiyat";
        this.colUnitPrice.Name = "colUnitPrice";
        //
        // colActiveText
        //
        this.colActiveText.DataPropertyName = "ActiveText";
        this.colActiveText.FillWeight = 50F;
        this.colActiveText.HeaderText = "Aktif";
        this.colActiveText.Name = "colActiveText";
        //
        // cmsServices
        //
        this.cmsServices.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuEditItem,
        this.mnuDeleteItem});
        this.cmsServices.Name = "cmsServices";
        this.cmsServices.Size = new System.Drawing.Size(220, 48);
        //
        // mnuEditItem
        //
        this.mnuEditItem.Enabled = false;
        this.mnuEditItem.Name = "mnuEditItem";
        this.mnuEditItem.Size = new System.Drawing.Size(219, 22);
        this.mnuEditItem.Text = "Düzenle";
        this.mnuEditItem.Click += this.mnuEditItem_Click;
        //
        // mnuDeleteItem
        //
        this.mnuDeleteItem.Enabled = false;
        this.mnuDeleteItem.Name = "mnuDeleteItem";
        this.mnuDeleteItem.Size = new System.Drawing.Size(219, 22);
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
        this.pnlButtons.Location = new System.Drawing.Point(0, 445);
        this.pnlButtons.Name = "pnlButtons";
        this.pnlButtons.Size = new System.Drawing.Size(800, 55);
        this.pnlButtons.TabIndex = 1;
        //
        // btnAdd
        //
        this.btnAdd.Location = new System.Drawing.Point(12, 11);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(150, 34);
        this.btnAdd.TabIndex = 0;
        this.btnAdd.Text = "Yeni Hizmet";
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
        // btnRefresh
        //
        this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnRefresh.Location = new System.Drawing.Point(668, 11);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(120, 34);
        this.btnRefresh.TabIndex = 3;
        this.btnRefresh.Text = "Yenile";
        this.btnRefresh.UseVisualStyleBackColor = false;
        this.btnRefresh.Click += this.btnRefresh_Click;
        //
        // frmServices
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 500);
        this.Controls.Add(this.dgvServices);
        this.Controls.Add(this.pnlButtons);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmServices";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Hizmetler";
        this.Activated += this.frmServices_Activated;
        this.Load += this.frmServices_Load;
        ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
        this.pnlButtons.ResumeLayout(false);
        this.pnlButtons.PerformLayout();
        this.cmsServices.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.DataGridView dgvServices;
    private System.Windows.Forms.DataGridViewTextBoxColumn colName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colCategoryText;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colActiveText;
    private System.Windows.Forms.ContextMenuStrip cmsServices;
    private System.Windows.Forms.ToolStripMenuItem mnuEditItem;
    private System.Windows.Forms.ToolStripMenuItem mnuDeleteItem;
    private System.Windows.Forms.Panel pnlButtons;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnRefresh;
}
