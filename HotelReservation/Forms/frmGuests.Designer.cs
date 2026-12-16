// Mümin Yılmazer — Rezervasyon Modülü

namespace HotelReservation.Forms;

// Misafirler penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmGuests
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
        this.dgvGuests = new System.Windows.Forms.DataGridView();
        this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colIdentityNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colBirthDateText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.cmsGuests = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.mnuEditItem = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
        this.pnlButtons = new System.Windows.Forms.Panel();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.pnlFilter = new System.Windows.Forms.Panel();
        this.lblSearch = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.btnRefresh = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgvGuests)).BeginInit();
        this.pnlButtons.SuspendLayout();
        this.pnlFilter.SuspendLayout();
        this.cmsGuests.SuspendLayout();
        this.SuspendLayout();
        //
        // dgvGuests
        //
        this.dgvGuests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colFullName,
        this.colIdentityNumber,
        this.colPhone,
        this.colEmail,
        this.colBirthDateText});
        this.dgvGuests.ContextMenuStrip = this.cmsGuests;
        this.dgvGuests.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvGuests.Location = new System.Drawing.Point(0, 52);
        this.dgvGuests.Name = "dgvGuests";
        this.dgvGuests.Size = new System.Drawing.Size(900, 453);
        this.dgvGuests.TabIndex = 0;
        this.dgvGuests.CellDoubleClick += this.dgvGuests_CellDoubleClick;
        this.dgvGuests.CellMouseDown += this.dgvGuests_CellMouseDown;
        this.dgvGuests.CurrentCellChanged += this.dgvGuests_CurrentCellChanged;
        //
        // colFullName
        //
        this.colFullName.DataPropertyName = "FullName";
        this.colFullName.FillWeight = 110F;
        this.colFullName.HeaderText = "Ad Soyad";
        this.colFullName.Name = "colFullName";
        //
        // colIdentityNumber
        //
        this.colIdentityNumber.DataPropertyName = "IdentityNumber";
        this.colIdentityNumber.FillWeight = 80F;
        this.colIdentityNumber.HeaderText = "Kimlik No";
        this.colIdentityNumber.Name = "colIdentityNumber";
        //
        // colPhone
        //
        this.colPhone.DataPropertyName = "Phone";
        this.colPhone.FillWeight = 80F;
        this.colPhone.HeaderText = "Telefon";
        this.colPhone.Name = "colPhone";
        //
        // colEmail
        //
        this.colEmail.DataPropertyName = "Email";
        this.colEmail.FillWeight = 130F;
        this.colEmail.HeaderText = "E-posta";
        this.colEmail.Name = "colEmail";
        //
        // colBirthDateText
        //
        this.colBirthDateText.DataPropertyName = "BirthDateText";
        this.colBirthDateText.FillWeight = 75F;
        this.colBirthDateText.HeaderText = "Doğum Tarihi";
        this.colBirthDateText.Name = "colBirthDateText";
        //
        // cmsGuests
        //
        this.cmsGuests.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuEditItem,
        this.mnuDeleteItem});
        this.cmsGuests.Name = "cmsGuests";
        this.cmsGuests.Size = new System.Drawing.Size(120, 48);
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
        this.pnlButtons.Controls.Add(this.btnRefresh);
        this.pnlButtons.Controls.Add(this.btnEdit);
        this.pnlButtons.Controls.Add(this.btnDelete);
        this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlButtons.Location = new System.Drawing.Point(0, 505);
        this.pnlButtons.Name = "pnlButtons";
        this.pnlButtons.Size = new System.Drawing.Size(900, 55);
        this.pnlButtons.TabIndex = 1;
        //
        // btnAdd
        //
        this.btnAdd.Location = new System.Drawing.Point(12, 11);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(150, 34);
        this.btnAdd.TabIndex = 0;
        this.btnAdd.Text = "Yeni Misafir";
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
        // pnlFilter
        //
        this.pnlFilter.Controls.Add(this.lblSearch);
        this.pnlFilter.Controls.Add(this.txtSearch);
        this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlFilter.Location = new System.Drawing.Point(0, 0);
        this.pnlFilter.Name = "pnlFilter";
        this.pnlFilter.Size = new System.Drawing.Size(900, 52);
        this.pnlFilter.TabIndex = 2;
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
        this.txtSearch.PlaceholderText = "Ad, soyad, kimlik no veya telefon";
        this.txtSearch.Size = new System.Drawing.Size(260, 23);
        this.txtSearch.TabIndex = 1;
        this.txtSearch.TextChanged += this.txtSearch_TextChanged;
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
        // frmGuests
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 560);
        this.Controls.Add(this.dgvGuests);
        this.Controls.Add(this.pnlButtons);
        this.Controls.Add(this.pnlFilter);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmGuests";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Misafirler";
        this.Activated += this.frmGuests_Activated;
        this.Load += this.frmGuests_Load;
        ((System.ComponentModel.ISupportInitialize)(this.dgvGuests)).EndInit();
        this.pnlButtons.ResumeLayout(false);
        this.pnlFilter.ResumeLayout(false);
        this.pnlFilter.PerformLayout();
        this.cmsGuests.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.DataGridView dgvGuests;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colIdentityNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBirthDateText;
    private System.Windows.Forms.ContextMenuStrip cmsGuests;
    private System.Windows.Forms.ToolStripMenuItem mnuEditItem;
    private System.Windows.Forms.ToolStripMenuItem mnuDeleteItem;
    private System.Windows.Forms.Panel pnlButtons;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Panel pnlFilter;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Button btnRefresh;
}
