// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Forms;

// Oda tipi ekleme/düzenleme penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmRoomTypeEdit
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
        this.lblPriceRule = new System.Windows.Forms.Label();
        this.lblBasePrice = new System.Windows.Forms.Label();
        this.nudBasePrice = new System.Windows.Forms.NumericUpDown();
        this.lblMaxGuests = new System.Windows.Forms.Label();
        this.nudMaxGuests = new System.Windows.Forms.NumericUpDown();
        this.lblDescription = new System.Windows.Forms.Label();
        this.txtDescription = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.nudBasePrice)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMaxGuests)).BeginInit();
        this.pnlHeader.SuspendLayout();
        this.SuspendLayout();
        //
        // lblName
        //
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(15, 65);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(25, 15);
        this.lblName.TabIndex = 0;
        this.lblName.Text = "Ad:";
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
        this.lblCategory.Size = new System.Drawing.Size(54, 15);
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
        this.cmbCategory.SelectedIndexChanged += this.cmbCategory_SelectedIndexChanged;
        //
        // lblPriceRule
        //
        this.lblPriceRule.Location = new System.Drawing.Point(135, 128);
        this.lblPriceRule.Name = "lblPriceRule";
        this.lblPriceRule.Size = new System.Drawing.Size(350, 40);
        this.lblPriceRule.TabIndex = 4;
        //
        // lblBasePrice
        //
        this.lblBasePrice.AutoSize = true;
        this.lblBasePrice.Location = new System.Drawing.Point(15, 180);
        this.lblBasePrice.Name = "lblBasePrice";
        this.lblBasePrice.Size = new System.Drawing.Size(78, 15);
        this.lblBasePrice.TabIndex = 5;
        this.lblBasePrice.Text = "Gecelik Fiyat:";
        //
        // nudBasePrice
        //
        this.nudBasePrice.DecimalPlaces = 2;
        this.nudBasePrice.Location = new System.Drawing.Point(135, 177);
        this.nudBasePrice.Maximum = new decimal(new int[] {
        1000000,
        0,
        0,
        0});
        this.nudBasePrice.Name = "nudBasePrice";
        this.nudBasePrice.Size = new System.Drawing.Size(150, 23);
        this.nudBasePrice.TabIndex = 6;
        this.nudBasePrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
        this.nudBasePrice.ThousandsSeparator = true;
        this.nudBasePrice.KeyPress += this.nudBasePrice_KeyPress;
        //
        // lblMaxGuests
        //
        this.lblMaxGuests.AutoSize = true;
        this.lblMaxGuests.Location = new System.Drawing.Point(15, 215);
        this.lblMaxGuests.Name = "lblMaxGuests";
        this.lblMaxGuests.Size = new System.Drawing.Size(56, 15);
        this.lblMaxGuests.TabIndex = 7;
        this.lblMaxGuests.Text = "Kapasite:";
        //
        // nudMaxGuests
        //
        this.nudMaxGuests.Location = new System.Drawing.Point(135, 212);
        this.nudMaxGuests.Name = "nudMaxGuests";
        this.nudMaxGuests.Size = new System.Drawing.Size(80, 23);
        this.nudMaxGuests.TabIndex = 8;
        this.nudMaxGuests.KeyPress += this.nudMaxGuests_KeyPress;
        //
        // lblDescription
        //
        this.lblDescription.AutoSize = true;
        this.lblDescription.Location = new System.Drawing.Point(15, 250);
        this.lblDescription.Name = "lblDescription";
        this.lblDescription.Size = new System.Drawing.Size(58, 15);
        this.lblDescription.TabIndex = 9;
        this.lblDescription.Text = "Açıklama:";
        //
        // txtDescription
        //
        this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtDescription.Location = new System.Drawing.Point(135, 247);
        this.txtDescription.MaxLength = 250;
        this.txtDescription.Multiline = true;
        this.txtDescription.Name = "txtDescription";
        this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDescription.Size = new System.Drawing.Size(350, 90);
        this.txtDescription.TabIndex = 10;
        //
        // btnSave
        //
        this.btnSave.Location = new System.Drawing.Point(275, 354);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(100, 34);
        this.btnSave.TabIndex = 11;
        this.btnSave.Text = "Kaydet";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += this.btnSave_Click;
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(385, 354);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(100, 34);
        this.btnCancel.TabIndex = 12;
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
        this.pnlHeader.TabIndex = 13;
        //
        // lblHeader
        //
        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Location = new System.Drawing.Point(0, 0);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
        this.lblHeader.Size = new System.Drawing.Size(505, 44);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Oda Tipi";
        this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // frmRoomTypeEdit
        //
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(505, 404);
        this.Controls.Add(this.lblName);
        this.Controls.Add(this.txtName);
        this.Controls.Add(this.lblCategory);
        this.Controls.Add(this.cmbCategory);
        this.Controls.Add(this.lblPriceRule);
        this.Controls.Add(this.lblBasePrice);
        this.Controls.Add(this.nudBasePrice);
        this.Controls.Add(this.lblMaxGuests);
        this.Controls.Add(this.nudMaxGuests);
        this.Controls.Add(this.lblDescription);
        this.Controls.Add(this.txtDescription);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "frmRoomTypeEdit";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Oda Tipi";
        this.Load += this.frmRoomTypeEdit_Load;
        ((System.ComponentModel.ISupportInitialize)(this.nudBasePrice)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMaxGuests)).EndInit();
        this.pnlHeader.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.Label lblPriceRule;
    private System.Windows.Forms.Label lblBasePrice;
    private System.Windows.Forms.NumericUpDown nudBasePrice;
    private System.Windows.Forms.Label lblMaxGuests;
    private System.Windows.Forms.NumericUpDown nudMaxGuests;
    private System.Windows.Forms.Label lblDescription;
    private System.Windows.Forms.TextBox txtDescription;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblHeader;
}
