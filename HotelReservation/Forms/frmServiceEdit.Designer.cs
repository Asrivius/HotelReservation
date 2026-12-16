// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Forms;

// Hizmet ekleme/düzenleme penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmServiceEdit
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
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblHeader = new System.Windows.Forms.Label();
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lblCategory = new System.Windows.Forms.Label();
        this.cmbCategory = new System.Windows.Forms.ComboBox();
        this.lblUnitPrice = new System.Windows.Forms.Label();
        this.nudUnitPrice = new System.Windows.Forms.NumericUpDown();
        this.chkIsActive = new System.Windows.Forms.CheckBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.nudUnitPrice)).BeginInit();
        this.pnlHeader.SuspendLayout();
        this.SuspendLayout();
        //
        // lblName
        //
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(15, 65);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(60, 15);
        this.lblName.TabIndex = 0;
        this.lblName.Text = "Hizmet Adı:";
        //
        // txtName
        //
        this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtName.Location = new System.Drawing.Point(135, 62);
        this.txtName.MaxLength = 50;
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(350, 23);
        this.txtName.TabIndex = 1;
        //
        // lblCategory
        //
        this.lblCategory.AutoSize = true;
        this.lblCategory.Location = new System.Drawing.Point(15, 100);
        this.lblCategory.Name = "lblCategory";
        this.lblCategory.Size = new System.Drawing.Size(60, 15);
        this.lblCategory.TabIndex = 2;
        this.lblCategory.Text = "Kategori:";
        //
        // cmbCategory
        //
        this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCategory.Location = new System.Drawing.Point(135, 97);
        this.cmbCategory.Name = "cmbCategory";
        this.cmbCategory.Size = new System.Drawing.Size(200, 23);
        this.cmbCategory.TabIndex = 3;
        //
        // lblUnitPrice
        //
        this.lblUnitPrice.AutoSize = true;
        this.lblUnitPrice.Location = new System.Drawing.Point(15, 135);
        this.lblUnitPrice.Name = "lblUnitPrice";
        this.lblUnitPrice.Size = new System.Drawing.Size(60, 15);
        this.lblUnitPrice.TabIndex = 4;
        this.lblUnitPrice.Text = "Birim Fiyat:";
        //
        // nudUnitPrice
        //
        this.nudUnitPrice.DecimalPlaces = 2;
        this.nudUnitPrice.Location = new System.Drawing.Point(135, 132);
        this.nudUnitPrice.Maximum = new decimal(new int[] {
        100000,
        0,
        0,
        0});
        this.nudUnitPrice.Name = "nudUnitPrice";
        this.nudUnitPrice.Size = new System.Drawing.Size(150, 23);
        this.nudUnitPrice.TabIndex = 5;
        this.nudUnitPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.nudUnitPrice.ThousandsSeparator = true;
        this.nudUnitPrice.KeyPress += this.nudUnitPrice_KeyPress;
        //
        // chkIsActive
        //
        this.chkIsActive.AutoSize = true;
        this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkIsActive.Checked = true;
        this.chkIsActive.Location = new System.Drawing.Point(135, 168);
        this.chkIsActive.Name = "chkIsActive";
        this.chkIsActive.Size = new System.Drawing.Size(140, 19);
        this.chkIsActive.TabIndex = 6;
        this.chkIsActive.Text = "Aktif (satışta)";
        this.chkIsActive.UseVisualStyleBackColor = true;
        //
        // btnSave
        //
        this.btnSave.Location = new System.Drawing.Point(275, 212);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(100, 34);
        this.btnSave.TabIndex = 7;
        this.btnSave.Text = "Kaydet";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += this.btnSave_Click;
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(385, 212);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(100, 34);
        this.btnCancel.TabIndex = 8;
        this.btnCancel.Text = "Vazgeç";
        this.btnCancel.UseVisualStyleBackColor = false;
        //
        // pnlHeader
        //
        this.pnlHeader.Controls.Add(this.lblHeader);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(505, 44);
        this.pnlHeader.TabIndex = 9;
        //
        // lblHeader
        //
        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Location = new System.Drawing.Point(0, 0);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
        this.lblHeader.Size = new System.Drawing.Size(505, 44);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Hizmet";
        this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // frmServiceEdit
        //
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(505, 264);
        this.Controls.Add(this.lblName);
        this.Controls.Add(this.txtName);
        this.Controls.Add(this.lblCategory);
        this.Controls.Add(this.cmbCategory);
        this.Controls.Add(this.lblUnitPrice);
        this.Controls.Add(this.nudUnitPrice);
        this.Controls.Add(this.chkIsActive);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "frmServiceEdit";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Hizmet";
        this.Load += this.frmServiceEdit_Load;
        ((System.ComponentModel.ISupportInitialize)(this.nudUnitPrice)).EndInit();
        this.pnlHeader.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.Label lblUnitPrice;
    private System.Windows.Forms.NumericUpDown nudUnitPrice;
    private System.Windows.Forms.CheckBox chkIsActive;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblHeader;
}
