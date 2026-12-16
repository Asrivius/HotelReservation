// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Forms;

// Fatura kesme penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmInvoiceCreate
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
        this.lblRoom = new System.Windows.Forms.Label();
        this.lblStay = new System.Windows.Forms.Label();
        this.grpTotals = new System.Windows.Forms.GroupBox();
        this.lblRoomTotalCaption = new System.Windows.Forms.Label();
        this.lblRoomTotal = new System.Windows.Forms.Label();
        this.lblServiceTotalCaption = new System.Windows.Forms.Label();
        this.lblServiceTotal = new System.Windows.Forms.Label();
        this.lblVatCaption = new System.Windows.Forms.Label();
        this.lblVat = new System.Windows.Forms.Label();
        this.lblGrandTotalCaption = new System.Windows.Forms.Label();
        this.lblGrandTotal = new System.Windows.Forms.Label();
        this.lblPaymentMethod = new System.Windows.Forms.Label();
        this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
        this.btnCreate = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.grpTotals.SuspendLayout();
        this.pnlHeader.SuspendLayout();
        this.SuspendLayout();
        //
        // lblGuest
        //
        this.lblGuest.Location = new System.Drawing.Point(15, 62);
        this.lblGuest.Name = "lblGuest";
        this.lblGuest.Size = new System.Drawing.Size(410, 23);
        this.lblGuest.TabIndex = 0;
        //
        // lblRoom
        //
        this.lblRoom.Location = new System.Drawing.Point(15, 88);
        this.lblRoom.Name = "lblRoom";
        this.lblRoom.Size = new System.Drawing.Size(410, 23);
        this.lblRoom.TabIndex = 1;
        //
        // lblStay
        //
        this.lblStay.Location = new System.Drawing.Point(15, 114);
        this.lblStay.Name = "lblStay";
        this.lblStay.Size = new System.Drawing.Size(410, 23);
        this.lblStay.TabIndex = 2;
        //
        // grpTotals
        //
        this.grpTotals.Controls.Add(this.lblRoomTotalCaption);
        this.grpTotals.Controls.Add(this.lblRoomTotal);
        this.grpTotals.Controls.Add(this.lblServiceTotalCaption);
        this.grpTotals.Controls.Add(this.lblServiceTotal);
        this.grpTotals.Controls.Add(this.lblVatCaption);
        this.grpTotals.Controls.Add(this.lblVat);
        this.grpTotals.Controls.Add(this.lblGrandTotalCaption);
        this.grpTotals.Controls.Add(this.lblGrandTotal);
        this.grpTotals.Location = new System.Drawing.Point(15, 146);
        this.grpTotals.Name = "grpTotals";
        this.grpTotals.Size = new System.Drawing.Size(410, 155);
        this.grpTotals.TabIndex = 3;
        this.grpTotals.TabStop = false;
        this.grpTotals.Text = "Tutarlar";
        //
        // lblRoomTotalCaption
        //
        this.lblRoomTotalCaption.AutoSize = true;
        this.lblRoomTotalCaption.Location = new System.Drawing.Point(15, 30);
        this.lblRoomTotalCaption.Name = "lblRoomTotalCaption";
        this.lblRoomTotalCaption.Size = new System.Drawing.Size(60, 15);
        this.lblRoomTotalCaption.TabIndex = 0;
        this.lblRoomTotalCaption.Text = "Konaklama:";
        //
        // lblRoomTotal
        //
        this.lblRoomTotal.Location = new System.Drawing.Point(200, 26);
        this.lblRoomTotal.Name = "lblRoomTotal";
        this.lblRoomTotal.Size = new System.Drawing.Size(195, 23);
        this.lblRoomTotal.TabIndex = 1;
        this.lblRoomTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblServiceTotalCaption
        //
        this.lblServiceTotalCaption.AutoSize = true;
        this.lblServiceTotalCaption.Location = new System.Drawing.Point(15, 58);
        this.lblServiceTotalCaption.Name = "lblServiceTotalCaption";
        this.lblServiceTotalCaption.Size = new System.Drawing.Size(60, 15);
        this.lblServiceTotalCaption.TabIndex = 2;
        this.lblServiceTotalCaption.Text = "Ek hizmetler:";
        //
        // lblServiceTotal
        //
        this.lblServiceTotal.Location = new System.Drawing.Point(200, 54);
        this.lblServiceTotal.Name = "lblServiceTotal";
        this.lblServiceTotal.Size = new System.Drawing.Size(195, 23);
        this.lblServiceTotal.TabIndex = 3;
        this.lblServiceTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblVatCaption
        //
        this.lblVatCaption.AutoSize = true;
        this.lblVatCaption.Location = new System.Drawing.Point(15, 86);
        this.lblVatCaption.Name = "lblVatCaption";
        this.lblVatCaption.Size = new System.Drawing.Size(60, 15);
        this.lblVatCaption.TabIndex = 4;
        this.lblVatCaption.Text = "KDV:";
        //
        // lblVat
        //
        this.lblVat.Location = new System.Drawing.Point(200, 82);
        this.lblVat.Name = "lblVat";
        this.lblVat.Size = new System.Drawing.Size(195, 23);
        this.lblVat.TabIndex = 5;
        this.lblVat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblGrandTotalCaption
        //
        this.lblGrandTotalCaption.AutoSize = true;
        this.lblGrandTotalCaption.Location = new System.Drawing.Point(15, 120);
        this.lblGrandTotalCaption.Name = "lblGrandTotalCaption";
        this.lblGrandTotalCaption.Size = new System.Drawing.Size(60, 15);
        this.lblGrandTotalCaption.TabIndex = 6;
        this.lblGrandTotalCaption.Text = "Genel toplam:";
        //
        // lblGrandTotal
        //
        this.lblGrandTotal.Location = new System.Drawing.Point(200, 114);
        this.lblGrandTotal.Name = "lblGrandTotal";
        this.lblGrandTotal.Size = new System.Drawing.Size(195, 28);
        this.lblGrandTotal.TabIndex = 7;
        this.lblGrandTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblPaymentMethod
        //
        this.lblPaymentMethod.AutoSize = true;
        this.lblPaymentMethod.Location = new System.Drawing.Point(15, 322);
        this.lblPaymentMethod.Name = "lblPaymentMethod";
        this.lblPaymentMethod.Size = new System.Drawing.Size(60, 15);
        this.lblPaymentMethod.TabIndex = 4;
        this.lblPaymentMethod.Text = "Ödeme yöntemi:";
        //
        // cmbPaymentMethod
        //
        this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbPaymentMethod.Location = new System.Drawing.Point(215, 319);
        this.cmbPaymentMethod.Name = "cmbPaymentMethod";
        this.cmbPaymentMethod.Size = new System.Drawing.Size(210, 23);
        this.cmbPaymentMethod.TabIndex = 5;
        //
        // btnCreate
        //
        this.btnCreate.Location = new System.Drawing.Point(175, 366);
        this.btnCreate.Name = "btnCreate";
        this.btnCreate.Size = new System.Drawing.Size(140, 34);
        this.btnCreate.TabIndex = 6;
        this.btnCreate.Text = "Faturayı Kes";
        this.btnCreate.UseVisualStyleBackColor = false;
        this.btnCreate.Click += this.btnCreate_Click;
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(325, 366);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(100, 34);
        this.btnCancel.TabIndex = 7;
        this.btnCancel.Text = "Vazgeç";
        this.btnCancel.UseVisualStyleBackColor = false;
        //
        // pnlHeader
        //
        this.pnlHeader.Controls.Add(this.lblHeader);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(440, 44);
        this.pnlHeader.TabIndex = 8;
        //
        // lblHeader
        //
        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Location = new System.Drawing.Point(0, 0);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
        this.lblHeader.Size = new System.Drawing.Size(440, 44);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Fatura Kes";
        this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // frmInvoiceCreate
        //
        this.AcceptButton = this.btnCreate;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(440, 419);
        this.Controls.Add(this.lblGuest);
        this.Controls.Add(this.lblRoom);
        this.Controls.Add(this.lblStay);
        this.Controls.Add(this.grpTotals);
        this.Controls.Add(this.lblPaymentMethod);
        this.Controls.Add(this.cmbPaymentMethod);
        this.Controls.Add(this.btnCreate);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "frmInvoiceCreate";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Fatura Kes";
        this.Load += this.frmInvoiceCreate_Load;
        this.grpTotals.ResumeLayout(false);
        this.grpTotals.PerformLayout();
        this.pnlHeader.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblGuest;
    private System.Windows.Forms.Label lblRoom;
    private System.Windows.Forms.Label lblStay;
    private System.Windows.Forms.GroupBox grpTotals;
    private System.Windows.Forms.Label lblRoomTotalCaption;
    private System.Windows.Forms.Label lblRoomTotal;
    private System.Windows.Forms.Label lblServiceTotalCaption;
    private System.Windows.Forms.Label lblServiceTotal;
    private System.Windows.Forms.Label lblVatCaption;
    private System.Windows.Forms.Label lblVat;
    private System.Windows.Forms.Label lblGrandTotalCaption;
    private System.Windows.Forms.Label lblGrandTotal;
    private System.Windows.Forms.Label lblPaymentMethod;
    private System.Windows.Forms.ComboBox cmbPaymentMethod;
    private System.Windows.Forms.Button btnCreate;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblHeader;
}
