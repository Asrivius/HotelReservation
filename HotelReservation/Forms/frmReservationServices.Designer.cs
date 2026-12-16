// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Forms;

// Ek Hizmetler penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmReservationServices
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
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblHeader = new System.Windows.Forms.Label();
        this.dgvLines = new System.Windows.Forms.DataGridView();
        this.colServiceName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colLineTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colServiceDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.pnlButtons = new System.Windows.Forms.Panel();
        this.btnRemoveLine = new System.Windows.Forms.Button();
        this.lblServiceTotal = new System.Windows.Forms.Label();
        this.btnClose = new System.Windows.Forms.Button();
        this.pnlAdd = new System.Windows.Forms.Panel();
        this.lblService = new System.Windows.Forms.Label();
        this.cmbService = new System.Windows.Forms.ComboBox();
        this.lblQuantity = new System.Windows.Forms.Label();
        this.nudQuantity = new System.Windows.Forms.NumericUpDown();
        this.btnAddLine = new System.Windows.Forms.Button();
        this.lblLock = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
        this.pnlButtons.SuspendLayout();
        this.pnlAdd.SuspendLayout();
        this.pnlHeader.SuspendLayout();
        this.SuspendLayout();
        //
        // dgvLines
        //
        this.dgvLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colServiceName,
        this.colQuantity,
        this.colUnitPrice,
        this.colLineTotal,
        this.colServiceDate});
        this.dgvLines.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvLines.Location = new System.Drawing.Point(0, 129);
        this.dgvLines.Name = "dgvLines";
        this.dgvLines.Size = new System.Drawing.Size(760, 340);
        this.dgvLines.TabIndex = 0;
        this.dgvLines.CurrentCellChanged += this.dgvLines_CurrentCellChanged;
        //
        // colServiceName
        //
        this.colServiceName.DataPropertyName = "ServiceName";
        this.colServiceName.FillWeight = 140F;
        this.colServiceName.HeaderText = "Hizmet";
        this.colServiceName.Name = "colServiceName";
        //
        // colQuantity
        //
        this.colQuantity.DataPropertyName = "Quantity";
        this.colQuantity.FillWeight = 45F;
        this.colQuantity.HeaderText = "Adet";
        this.colQuantity.Name = "colQuantity";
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
        // colLineTotal
        //
        this.colLineTotal.DataPropertyName = "LineTotal";
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle2.Format = "C2";
        this.colLineTotal.DefaultCellStyle = dataGridViewCellStyle2;
        this.colLineTotal.FillWeight = 80F;
        this.colLineTotal.HeaderText = "Tutar";
        this.colLineTotal.Name = "colLineTotal";
        //
        // colServiceDate
        //
        this.colServiceDate.DataPropertyName = "ServiceDate";
        dataGridViewCellStyle3.Format = "dd.MM.yyyy";
        this.colServiceDate.DefaultCellStyle = dataGridViewCellStyle3;
        this.colServiceDate.FillWeight = 75F;
        this.colServiceDate.HeaderText = "Tarih";
        this.colServiceDate.Name = "colServiceDate";
        //
        // pnlButtons
        //
        this.pnlButtons.Controls.Add(this.btnRemoveLine);
        this.pnlButtons.Controls.Add(this.lblServiceTotal);
        this.pnlButtons.Controls.Add(this.btnClose);
        this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlButtons.Location = new System.Drawing.Point(0, 469);
        this.pnlButtons.Name = "pnlButtons";
        this.pnlButtons.Size = new System.Drawing.Size(760, 55);
        this.pnlButtons.TabIndex = 1;
        //
        // btnRemoveLine
        //
        this.btnRemoveLine.Enabled = false;
        this.btnRemoveLine.Location = new System.Drawing.Point(12, 11);
        this.btnRemoveLine.Name = "btnRemoveLine";
        this.btnRemoveLine.Size = new System.Drawing.Size(120, 34);
        this.btnRemoveLine.TabIndex = 0;
        this.btnRemoveLine.Text = "Çıkar";
        this.btnRemoveLine.UseVisualStyleBackColor = false;
        this.btnRemoveLine.Click += this.btnRemoveLine_Click;
        //
        // lblServiceTotal
        //
        this.lblServiceTotal.Location = new System.Drawing.Point(150, 11);
        this.lblServiceTotal.Name = "lblServiceTotal";
        this.lblServiceTotal.Size = new System.Drawing.Size(460, 34);
        this.lblServiceTotal.TabIndex = 1;
        this.lblServiceTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // btnClose
        //
        this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
        this.btnClose.Location = new System.Drawing.Point(628, 11);
        this.btnClose.Name = "btnClose";
        this.btnClose.Size = new System.Drawing.Size(120, 34);
        this.btnClose.TabIndex = 2;
        this.btnClose.Text = "Kapat";
        this.btnClose.UseVisualStyleBackColor = false;
        //
        // pnlAdd
        //
        this.pnlAdd.Controls.Add(this.lblService);
        this.pnlAdd.Controls.Add(this.cmbService);
        this.pnlAdd.Controls.Add(this.lblQuantity);
        this.pnlAdd.Controls.Add(this.nudQuantity);
        this.pnlAdd.Controls.Add(this.btnAddLine);
        this.pnlAdd.Controls.Add(this.lblLock);
        this.pnlAdd.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlAdd.Location = new System.Drawing.Point(0, 44);
        this.pnlAdd.Name = "pnlAdd";
        this.pnlAdd.Size = new System.Drawing.Size(760, 85);
        this.pnlAdd.TabIndex = 2;
        //
        // lblService
        //
        this.lblService.AutoSize = true;
        this.lblService.Location = new System.Drawing.Point(12, 17);
        this.lblService.Name = "lblService";
        this.lblService.Size = new System.Drawing.Size(60, 15);
        this.lblService.TabIndex = 0;
        this.lblService.Text = "Hizmet:";
        //
        // cmbService
        //
        this.cmbService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbService.Location = new System.Drawing.Point(75, 14);
        this.cmbService.Name = "cmbService";
        this.cmbService.Size = new System.Drawing.Size(330, 23);
        this.cmbService.TabIndex = 1;
        //
        // lblQuantity
        //
        this.lblQuantity.AutoSize = true;
        this.lblQuantity.Location = new System.Drawing.Point(425, 17);
        this.lblQuantity.Name = "lblQuantity";
        this.lblQuantity.Size = new System.Drawing.Size(60, 15);
        this.lblQuantity.TabIndex = 2;
        this.lblQuantity.Text = "Adet:";
        //
        // nudQuantity
        //
        this.nudQuantity.Location = new System.Drawing.Point(475, 14);
        this.nudQuantity.Maximum = new decimal(new int[] {
        99,
        0,
        0,
        0});
        this.nudQuantity.Minimum = new decimal(new int[] {
        1,
        0,
        0,
        0});
        this.nudQuantity.Name = "nudQuantity";
        this.nudQuantity.Size = new System.Drawing.Size(70, 23);
        this.nudQuantity.TabIndex = 3;
        this.nudQuantity.Value = new decimal(new int[] {
        1,
        0,
        0,
        0});
        this.nudQuantity.KeyPress += this.nudQuantity_KeyPress;
        //
        // btnAddLine
        //
        this.btnAddLine.Location = new System.Drawing.Point(565, 10);
        this.btnAddLine.Name = "btnAddLine";
        this.btnAddLine.Size = new System.Drawing.Size(120, 32);
        this.btnAddLine.TabIndex = 4;
        this.btnAddLine.Text = "Ekle";
        this.btnAddLine.UseVisualStyleBackColor = false;
        this.btnAddLine.Click += this.btnAddLine_Click;
        //
        // lblLock
        //
        this.lblLock.Location = new System.Drawing.Point(12, 52);
        this.lblLock.Name = "lblLock";
        this.lblLock.Size = new System.Drawing.Size(730, 23);
        this.lblLock.TabIndex = 5;
        this.lblLock.Text = "Faturası kesildiği için hizmet eklenemez veya çıkarılamaz.";
        this.lblLock.Visible = false;
        //
        // pnlHeader
        //
        this.pnlHeader.Controls.Add(this.lblHeader);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(760, 44);
        this.pnlHeader.TabIndex = 3;
        //
        // lblHeader
        //
        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Location = new System.Drawing.Point(0, 0);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
        this.lblHeader.Size = new System.Drawing.Size(760, 44);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Ek Hizmetler";
        this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // frmReservationServices
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnClose;
        this.ClientSize = new System.Drawing.Size(760, 524);
        this.Controls.Add(this.dgvLines);
        this.Controls.Add(this.pnlButtons);
        this.Controls.Add(this.pnlAdd);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "frmReservationServices";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Ek Hizmetler";
        this.Load += this.frmReservationServices_Load;
        ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
        this.pnlButtons.ResumeLayout(false);
        this.pnlButtons.PerformLayout();
        this.pnlAdd.ResumeLayout(false);
        this.pnlAdd.PerformLayout();
        this.pnlHeader.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.DataGridView dgvLines;
    private System.Windows.Forms.DataGridViewTextBoxColumn colServiceName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLineTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colServiceDate;
    private System.Windows.Forms.Panel pnlButtons;
    private System.Windows.Forms.Button btnRemoveLine;
    private System.Windows.Forms.Label lblServiceTotal;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Panel pnlAdd;
    private System.Windows.Forms.Label lblService;
    private System.Windows.Forms.ComboBox cmbService;
    private System.Windows.Forms.Label lblQuantity;
    private System.Windows.Forms.NumericUpDown nudQuantity;
    private System.Windows.Forms.Button btnAddLine;
    private System.Windows.Forms.Label lblLock;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblHeader;
}
