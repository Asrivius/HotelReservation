// Mümin Yılmazer — Ortak Çekirdek

namespace HotelReservation.Forms;

// Bağlantı penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmConnection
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
        this.lblInfo = new System.Windows.Forms.Label();
        this.lblServer = new System.Windows.Forms.Label();
        this.txtServer = new System.Windows.Forms.TextBox();
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.SuspendLayout();
        //
        // lblInfo
        //
        this.lblInfo.Location = new System.Drawing.Point(15, 15);
        this.lblInfo.Name = "lblInfo";
        this.lblInfo.Size = new System.Drawing.Size(430, 100);
        this.lblInfo.TabIndex = 0;
        this.lblInfo.Text = "SQL Server otomatik bulunamadı.";
        //
        // lblServer
        //
        this.lblServer.AutoSize = true;
        this.lblServer.Location = new System.Drawing.Point(15, 128);
        this.lblServer.Name = "lblServer";
        this.lblServer.Size = new System.Drawing.Size(73, 19);
        this.lblServer.TabIndex = 1;
        this.lblServer.Text = "Sunucu adı:";
        //
        // txtServer
        //
        this.txtServer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtServer.Location = new System.Drawing.Point(110, 125);
        this.txtServer.Name = "txtServer";
        this.txtServer.Size = new System.Drawing.Size(335, 25);
        this.txtServer.TabIndex = 2;
        //
        // btnConnect
        //
        this.btnConnect.Location = new System.Drawing.Point(245, 170);
        this.btnConnect.Name = "btnConnect";
        this.btnConnect.Size = new System.Drawing.Size(95, 32);
        this.btnConnect.TabIndex = 3;
        this.btnConnect.Text = "Bağlan";
        this.btnConnect.UseVisualStyleBackColor = false;
        this.btnConnect.Click += this.btnConnect_Click;
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(350, 170);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(95, 32);
        this.btnCancel.TabIndex = 4;
        this.btnCancel.Text = "Vazgeç";
        this.btnCancel.UseVisualStyleBackColor = false;
        //
        // frmConnection
        //
        this.AcceptButton = this.btnConnect;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(460, 217);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnConnect);
        this.Controls.Add(this.txtServer);
        this.Controls.Add(this.lblServer);
        this.Controls.Add(this.lblInfo);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "frmConnection";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Veritabanı Bağlantısı";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.Label lblServer;
    private System.Windows.Forms.TextBox txtServer;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnCancel;
}
