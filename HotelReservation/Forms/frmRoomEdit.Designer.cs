// Arda Çağdaş Elmalı — Oda Modülü

namespace HotelReservation.Forms;

// Oda ekleme/düzenleme penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmRoomEdit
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
        this.lblRoomNumber = new System.Windows.Forms.Label();
        this.txtRoomNumber = new System.Windows.Forms.TextBox();
        this.lblFloor = new System.Windows.Forms.Label();
        this.nudFloor = new System.Windows.Forms.NumericUpDown();
        this.lblRoomType = new System.Windows.Forms.Label();
        this.cmbRoomType = new System.Windows.Forms.ComboBox();
        this.lblStatus = new System.Windows.Forms.Label();
        this.cmbStatus = new System.Windows.Forms.ComboBox();
        this.lblAmenities = new System.Windows.Forms.Label();
        this.clbAmenities = new System.Windows.Forms.CheckedListBox();
        this.grpImage = new System.Windows.Forms.GroupBox();
        this.picImage = new System.Windows.Forms.PictureBox();
        this.btnSelectImage = new System.Windows.Forms.Button();
        this.btnClearImage = new System.Windows.Forms.Button();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.nudFloor)).BeginInit();
        this.grpImage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picImage)).BeginInit();
        this.pnlHeader.SuspendLayout();
        this.SuspendLayout();
        //
        // lblRoomNumber
        //
        this.lblRoomNumber.AutoSize = true;
        this.lblRoomNumber.Location = new System.Drawing.Point(15, 65);
        this.lblRoomNumber.Name = "lblRoomNumber";
        this.lblRoomNumber.Size = new System.Drawing.Size(50, 15);
        this.lblRoomNumber.TabIndex = 0;
        this.lblRoomNumber.Text = "Oda No:";
        //
        // txtRoomNumber
        //
        this.txtRoomNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtRoomNumber.Location = new System.Drawing.Point(120, 62);
        this.txtRoomNumber.MaxLength = 4;
        this.txtRoomNumber.Name = "txtRoomNumber";
        this.txtRoomNumber.Size = new System.Drawing.Size(230, 23);
        this.txtRoomNumber.TabIndex = 1;
        this.txtRoomNumber.KeyPress += this.txtRoomNumber_KeyPress;
        //
        // lblFloor
        //
        this.lblFloor.AutoSize = true;
        this.lblFloor.Location = new System.Drawing.Point(15, 100);
        this.lblFloor.Name = "lblFloor";
        this.lblFloor.Size = new System.Drawing.Size(27, 15);
        this.lblFloor.TabIndex = 2;
        this.lblFloor.Text = "Kat:";
        //
        // nudFloor
        //
        this.nudFloor.Location = new System.Drawing.Point(120, 97);
        this.nudFloor.Name = "nudFloor";
        this.nudFloor.Size = new System.Drawing.Size(80, 23);
        this.nudFloor.TabIndex = 3;
        this.nudFloor.KeyPress += this.nudFloor_KeyPress;
        //
        // lblRoomType
        //
        this.lblRoomType.AutoSize = true;
        this.lblRoomType.Location = new System.Drawing.Point(15, 135);
        this.lblRoomType.Name = "lblRoomType";
        this.lblRoomType.Size = new System.Drawing.Size(54, 15);
        this.lblRoomType.TabIndex = 4;
        this.lblRoomType.Text = "Oda Tipi:";
        //
        // cmbRoomType
        //
        this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbRoomType.Location = new System.Drawing.Point(120, 132);
        this.cmbRoomType.Name = "cmbRoomType";
        this.cmbRoomType.Size = new System.Drawing.Size(230, 23);
        this.cmbRoomType.TabIndex = 5;
        //
        // lblStatus
        //
        this.lblStatus.AutoSize = true;
        this.lblStatus.Location = new System.Drawing.Point(15, 170);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(44, 15);
        this.lblStatus.TabIndex = 6;
        this.lblStatus.Text = "Durum:";
        //
        // cmbStatus
        //
        this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatus.Location = new System.Drawing.Point(120, 167);
        this.cmbStatus.Name = "cmbStatus";
        this.cmbStatus.Size = new System.Drawing.Size(230, 23);
        this.cmbStatus.TabIndex = 7;
        //
        // lblAmenities
        //
        this.lblAmenities.AutoSize = true;
        this.lblAmenities.Location = new System.Drawing.Point(15, 205);
        this.lblAmenities.Name = "lblAmenities";
        this.lblAmenities.Size = new System.Drawing.Size(63, 15);
        this.lblAmenities.TabIndex = 8;
        this.lblAmenities.Text = "Özellikler:";
        //
        // clbAmenities
        //
        this.clbAmenities.CheckOnClick = true;
        this.clbAmenities.Location = new System.Drawing.Point(120, 202);
        this.clbAmenities.Name = "clbAmenities";
        this.clbAmenities.Size = new System.Drawing.Size(230, 166);
        this.clbAmenities.TabIndex = 9;
        //
        // grpImage
        //
        this.grpImage.Controls.Add(this.picImage);
        this.grpImage.Controls.Add(this.btnSelectImage);
        this.grpImage.Controls.Add(this.btnClearImage);
        this.grpImage.Location = new System.Drawing.Point(370, 56);
        this.grpImage.Name = "grpImage";
        this.grpImage.Size = new System.Drawing.Size(270, 312);
        this.grpImage.TabIndex = 10;
        this.grpImage.TabStop = false;
        this.grpImage.Text = "Fotoğraf";
        //
        // picImage
        //
        this.picImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picImage.Location = new System.Drawing.Point(12, 25);
        this.picImage.Name = "picImage";
        this.picImage.Size = new System.Drawing.Size(246, 230);
        this.picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picImage.TabIndex = 0;
        this.picImage.TabStop = false;
        //
        // btnSelectImage
        //
        this.btnSelectImage.Location = new System.Drawing.Point(12, 266);
        this.btnSelectImage.Name = "btnSelectImage";
        this.btnSelectImage.Size = new System.Drawing.Size(140, 32);
        this.btnSelectImage.TabIndex = 1;
        this.btnSelectImage.Text = "Fotoğraf Seç…";
        this.btnSelectImage.UseVisualStyleBackColor = false;
        this.btnSelectImage.Click += this.btnSelectImage_Click;
        //
        // btnClearImage
        //
        this.btnClearImage.Enabled = false;
        this.btnClearImage.Location = new System.Drawing.Point(162, 266);
        this.btnClearImage.Name = "btnClearImage";
        this.btnClearImage.Size = new System.Drawing.Size(96, 32);
        this.btnClearImage.TabIndex = 2;
        this.btnClearImage.Text = "Kaldır";
        this.btnClearImage.UseVisualStyleBackColor = false;
        this.btnClearImage.Click += this.btnClearImage_Click;
        //
        // btnSave
        //
        this.btnSave.Location = new System.Drawing.Point(430, 384);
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
        this.btnCancel.Location = new System.Drawing.Point(540, 384);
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
        this.pnlHeader.Size = new System.Drawing.Size(655, 44);
        this.pnlHeader.TabIndex = 13;
        //
        // lblHeader
        //
        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Location = new System.Drawing.Point(0, 0);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
        this.lblHeader.Size = new System.Drawing.Size(655, 44);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Oda";
        this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // frmRoomEdit
        //
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(655, 434);
        this.Controls.Add(this.lblRoomNumber);
        this.Controls.Add(this.txtRoomNumber);
        this.Controls.Add(this.lblFloor);
        this.Controls.Add(this.nudFloor);
        this.Controls.Add(this.lblRoomType);
        this.Controls.Add(this.cmbRoomType);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.cmbStatus);
        this.Controls.Add(this.lblAmenities);
        this.Controls.Add(this.clbAmenities);
        this.Controls.Add(this.grpImage);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "frmRoomEdit";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Oda";
        this.Load += this.frmRoomEdit_Load;
        ((System.ComponentModel.ISupportInitialize)(this.nudFloor)).EndInit();
        this.grpImage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picImage)).EndInit();
        this.pnlHeader.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblRoomNumber;
    private System.Windows.Forms.TextBox txtRoomNumber;
    private System.Windows.Forms.Label lblFloor;
    private System.Windows.Forms.NumericUpDown nudFloor;
    private System.Windows.Forms.Label lblRoomType;
    private System.Windows.Forms.ComboBox cmbRoomType;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.Label lblAmenities;
    private System.Windows.Forms.CheckedListBox clbAmenities;
    private System.Windows.Forms.GroupBox grpImage;
    private System.Windows.Forms.PictureBox picImage;
    private System.Windows.Forms.Button btnSelectImage;
    private System.Windows.Forms.Button btnClearImage;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblHeader;
}
