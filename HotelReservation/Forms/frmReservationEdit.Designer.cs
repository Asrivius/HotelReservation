// Mümin Yılmazer — Rezervasyon Modülü

namespace HotelReservation.Forms;

// Rezervasyon ekleme/düzenleme penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmReservationEdit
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
        this.lblGuest = new System.Windows.Forms.Label();
        this.cmbGuest = new System.Windows.Forms.ComboBox();
        this.btnNewGuest = new System.Windows.Forms.Button();
        this.lblRoom = new System.Windows.Forms.Label();
        this.cmbRoom = new System.Windows.Forms.ComboBox();
        this.lblCheckIn = new System.Windows.Forms.Label();
        this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
        this.lblCheckOut = new System.Windows.Forms.Label();
        this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
        this.lblGuestCount = new System.Windows.Forms.Label();
        this.nudGuestCount = new System.Windows.Forms.NumericUpDown();
        this.lblStatus = new System.Windows.Forms.Label();
        this.cmbStatus = new System.Windows.Forms.ComboBox();
        this.lblNote = new System.Windows.Forms.Label();
        this.txtNote = new System.Windows.Forms.TextBox();
        this.grpPrice = new System.Windows.Forms.GroupBox();
        this.lblNights = new System.Windows.Forms.Label();
        this.lblTotal = new System.Windows.Forms.Label();
        this.lblPriceRule = new System.Windows.Forms.Label();
        this.lblInvoiceLock = new System.Windows.Forms.Label();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.nudGuestCount)).BeginInit();
        this.grpPrice.SuspendLayout();
        this.pnlHeader.SuspendLayout();
        this.SuspendLayout();
        //
        // lblGuest
        //
        this.lblGuest.AutoSize = true;
        this.lblGuest.Location = new System.Drawing.Point(15, 65);
        this.lblGuest.Name = "lblGuest";
        this.lblGuest.Size = new System.Drawing.Size(60, 15);
        this.lblGuest.TabIndex = 0;
        this.lblGuest.Text = "Misafir:";
        //
        // cmbGuest
        //
        this.cmbGuest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbGuest.Location = new System.Drawing.Point(120, 62);
        this.cmbGuest.Name = "cmbGuest";
        this.cmbGuest.Size = new System.Drawing.Size(300, 23);
        this.cmbGuest.TabIndex = 1;
        //
        // btnNewGuest
        //
        this.btnNewGuest.Location = new System.Drawing.Point(430, 60);
        this.btnNewGuest.Name = "btnNewGuest";
        this.btnNewGuest.Size = new System.Drawing.Size(110, 28);
        this.btnNewGuest.TabIndex = 2;
        this.btnNewGuest.Text = "Yeni…";
        this.btnNewGuest.UseVisualStyleBackColor = false;
        this.btnNewGuest.Click += this.btnNewGuest_Click;
        //
        // lblRoom
        //
        this.lblRoom.AutoSize = true;
        this.lblRoom.Location = new System.Drawing.Point(15, 100);
        this.lblRoom.Name = "lblRoom";
        this.lblRoom.Size = new System.Drawing.Size(60, 15);
        this.lblRoom.TabIndex = 3;
        this.lblRoom.Text = "Oda:";
        //
        // cmbRoom
        //
        this.cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbRoom.Location = new System.Drawing.Point(120, 97);
        this.cmbRoom.Name = "cmbRoom";
        this.cmbRoom.Size = new System.Drawing.Size(420, 23);
        this.cmbRoom.TabIndex = 4;
        this.cmbRoom.SelectedIndexChanged += this.cmbRoom_SelectedIndexChanged;
        //
        // lblCheckIn
        //
        this.lblCheckIn.AutoSize = true;
        this.lblCheckIn.Location = new System.Drawing.Point(15, 135);
        this.lblCheckIn.Name = "lblCheckIn";
        this.lblCheckIn.Size = new System.Drawing.Size(60, 15);
        this.lblCheckIn.TabIndex = 5;
        this.lblCheckIn.Text = "Giriş:";
        //
        // dtpCheckIn
        //
        this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpCheckIn.Location = new System.Drawing.Point(120, 132);
        this.dtpCheckIn.Name = "dtpCheckIn";
        this.dtpCheckIn.Size = new System.Drawing.Size(150, 23);
        this.dtpCheckIn.TabIndex = 6;
        this.dtpCheckIn.ValueChanged += this.StayControl_ValueChanged;
        //
        // lblCheckOut
        //
        this.lblCheckOut.AutoSize = true;
        this.lblCheckOut.Location = new System.Drawing.Point(300, 135);
        this.lblCheckOut.Name = "lblCheckOut";
        this.lblCheckOut.Size = new System.Drawing.Size(60, 15);
        this.lblCheckOut.TabIndex = 7;
        this.lblCheckOut.Text = "Çıkış:";
        //
        // dtpCheckOut
        //
        this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpCheckOut.Location = new System.Drawing.Point(390, 132);
        this.dtpCheckOut.Name = "dtpCheckOut";
        this.dtpCheckOut.Size = new System.Drawing.Size(150, 23);
        this.dtpCheckOut.TabIndex = 8;
        this.dtpCheckOut.ValueChanged += this.StayControl_ValueChanged;
        //
        // lblGuestCount
        //
        this.lblGuestCount.AutoSize = true;
        this.lblGuestCount.Location = new System.Drawing.Point(15, 170);
        this.lblGuestCount.Name = "lblGuestCount";
        this.lblGuestCount.Size = new System.Drawing.Size(60, 15);
        this.lblGuestCount.TabIndex = 9;
        this.lblGuestCount.Text = "Kişi Sayısı:";
        //
        // nudGuestCount
        //
        this.nudGuestCount.Location = new System.Drawing.Point(120, 167);
        this.nudGuestCount.Minimum = new decimal(new int[] {
        1,
        0,
        0,
        0});
        this.nudGuestCount.Name = "nudGuestCount";
        this.nudGuestCount.Size = new System.Drawing.Size(80, 23);
        this.nudGuestCount.TabIndex = 10;
        this.nudGuestCount.Value = new decimal(new int[] {
        1,
        0,
        0,
        0});
        this.nudGuestCount.ValueChanged += this.StayControl_ValueChanged;
        this.nudGuestCount.KeyPress += this.nudGuestCount_KeyPress;
        //
        // lblStatus
        //
        this.lblStatus.AutoSize = true;
        this.lblStatus.Location = new System.Drawing.Point(300, 170);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(60, 15);
        this.lblStatus.TabIndex = 11;
        this.lblStatus.Text = "Durum:";
        //
        // cmbStatus
        //
        this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatus.Location = new System.Drawing.Point(390, 167);
        this.cmbStatus.Name = "cmbStatus";
        this.cmbStatus.Size = new System.Drawing.Size(150, 23);
        this.cmbStatus.TabIndex = 12;
        //
        // lblNote
        //
        this.lblNote.AutoSize = true;
        this.lblNote.Location = new System.Drawing.Point(15, 205);
        this.lblNote.Name = "lblNote";
        this.lblNote.Size = new System.Drawing.Size(60, 15);
        this.lblNote.TabIndex = 13;
        this.lblNote.Text = "Not:";
        //
        // txtNote
        //
        this.txtNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtNote.Location = new System.Drawing.Point(120, 202);
        this.txtNote.MaxLength = 250;
        this.txtNote.Multiline = true;
        this.txtNote.Name = "txtNote";
        this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtNote.Size = new System.Drawing.Size(420, 70);
        this.txtNote.TabIndex = 14;
        //
        // grpPrice
        //
        this.grpPrice.Controls.Add(this.lblNights);
        this.grpPrice.Controls.Add(this.lblTotal);
        this.grpPrice.Controls.Add(this.lblPriceRule);
        this.grpPrice.Location = new System.Drawing.Point(15, 284);
        this.grpPrice.Name = "grpPrice";
        this.grpPrice.Size = new System.Drawing.Size(525, 140);
        this.grpPrice.TabIndex = 15;
        this.grpPrice.TabStop = false;
        this.grpPrice.Text = "Fiyat Önizleme";
        //
        // lblNights
        //
        this.lblNights.Location = new System.Drawing.Point(12, 26);
        this.lblNights.Name = "lblNights";
        this.lblNights.Size = new System.Drawing.Size(500, 22);
        this.lblNights.TabIndex = 0;
        //
        // lblTotal
        //
        this.lblTotal.Location = new System.Drawing.Point(12, 52);
        this.lblTotal.Name = "lblTotal";
        this.lblTotal.Size = new System.Drawing.Size(500, 28);
        this.lblTotal.TabIndex = 1;
        //
        // lblPriceRule
        //
        this.lblPriceRule.Location = new System.Drawing.Point(12, 86);
        this.lblPriceRule.Name = "lblPriceRule";
        this.lblPriceRule.Size = new System.Drawing.Size(500, 44);
        this.lblPriceRule.TabIndex = 2;
        //
        // lblInvoiceLock
        //
        this.lblInvoiceLock.Location = new System.Drawing.Point(15, 434);
        this.lblInvoiceLock.Name = "lblInvoiceLock";
        this.lblInvoiceLock.Size = new System.Drawing.Size(525, 44);
        this.lblInvoiceLock.TabIndex = 16;
        this.lblInvoiceLock.Text = "Faturası kesildiği için sadece not değiştirilebilir.";
        this.lblInvoiceLock.Visible = false;
        //
        // btnSave
        //
        this.btnSave.Location = new System.Drawing.Point(330, 488);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(100, 34);
        this.btnSave.TabIndex = 17;
        this.btnSave.Text = "Kaydet";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += this.btnSave_Click;
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(440, 488);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(100, 34);
        this.btnCancel.TabIndex = 18;
        this.btnCancel.Text = "Vazgeç";
        this.btnCancel.UseVisualStyleBackColor = false;
        //
        // pnlHeader
        //
        this.pnlHeader.Controls.Add(this.lblHeader);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(560, 44);
        this.pnlHeader.TabIndex = 19;
        //
        // lblHeader
        //
        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Location = new System.Drawing.Point(0, 0);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
        this.lblHeader.Size = new System.Drawing.Size(560, 44);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Rezervasyon";
        this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // frmReservationEdit
        //
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(560, 538);
        this.Controls.Add(this.lblGuest);
        this.Controls.Add(this.cmbGuest);
        this.Controls.Add(this.btnNewGuest);
        this.Controls.Add(this.lblRoom);
        this.Controls.Add(this.cmbRoom);
        this.Controls.Add(this.lblCheckIn);
        this.Controls.Add(this.dtpCheckIn);
        this.Controls.Add(this.lblCheckOut);
        this.Controls.Add(this.dtpCheckOut);
        this.Controls.Add(this.lblGuestCount);
        this.Controls.Add(this.nudGuestCount);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.cmbStatus);
        this.Controls.Add(this.lblNote);
        this.Controls.Add(this.txtNote);
        this.Controls.Add(this.grpPrice);
        this.Controls.Add(this.lblInvoiceLock);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "frmReservationEdit";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Rezervasyon";
        this.Load += this.frmReservationEdit_Load;
        ((System.ComponentModel.ISupportInitialize)(this.nudGuestCount)).EndInit();
        this.grpPrice.ResumeLayout(false);
        this.pnlHeader.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblGuest;
    private System.Windows.Forms.ComboBox cmbGuest;
    private System.Windows.Forms.Button btnNewGuest;
    private System.Windows.Forms.Label lblRoom;
    private System.Windows.Forms.ComboBox cmbRoom;
    private System.Windows.Forms.Label lblCheckIn;
    private System.Windows.Forms.DateTimePicker dtpCheckIn;
    private System.Windows.Forms.Label lblCheckOut;
    private System.Windows.Forms.DateTimePicker dtpCheckOut;
    private System.Windows.Forms.Label lblGuestCount;
    private System.Windows.Forms.NumericUpDown nudGuestCount;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.Label lblNote;
    private System.Windows.Forms.TextBox txtNote;
    private System.Windows.Forms.GroupBox grpPrice;
    private System.Windows.Forms.Label lblNights;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.Label lblPriceRule;
    private System.Windows.Forms.Label lblInvoiceLock;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblHeader;
}
