// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Forms;

// Hakkında penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmAbout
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
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblCourse = new System.Windows.Forms.Label();
        this.lblInstructor = new System.Windows.Forms.Label();
        this.grpTeam = new System.Windows.Forms.GroupBox();
        this.lblTeam = new System.Windows.Forms.Label();
        this.lblTechnology = new System.Windows.Forms.Label();
        this.btnOk = new System.Windows.Forms.Button();
        this.grpTeam.SuspendLayout();
        this.SuspendLayout();
        //
        // lblTitle
        //
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(15, 15);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(200, 21);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Otel Rezervasyon Sistemi";
        //
        // lblCourse
        //
        this.lblCourse.Location = new System.Drawing.Point(15, 48);
        this.lblCourse.Name = "lblCourse";
        this.lblCourse.Size = new System.Drawing.Size(390, 40);
        this.lblCourse.TabIndex = 1;
        this.lblCourse.Text = "Nesneye Yönelik Programlama II · Görsel Programlama II — Final Projesi";
        //
        // lblInstructor
        //
        this.lblInstructor.AutoSize = true;
        this.lblInstructor.Location = new System.Drawing.Point(15, 92);
        this.lblInstructor.Name = "lblInstructor";
        this.lblInstructor.Size = new System.Drawing.Size(140, 19);
        this.lblInstructor.TabIndex = 2;
        this.lblInstructor.Text = "Öğr. Gör. Yılmaz USLU";
        //
        // grpTeam
        //
        this.grpTeam.Controls.Add(this.lblTeam);
        this.grpTeam.Location = new System.Drawing.Point(15, 122);
        this.grpTeam.Name = "grpTeam";
        this.grpTeam.Size = new System.Drawing.Size(390, 95);
        this.grpTeam.TabIndex = 3;
        this.grpTeam.TabStop = false;
        this.grpTeam.Text = "Ekip";
        //
        // lblTeam
        //
        this.lblTeam.AutoSize = true;
        this.lblTeam.Location = new System.Drawing.Point(12, 25);
        this.lblTeam.Name = "lblTeam";
        this.lblTeam.Size = new System.Drawing.Size(230, 57);
        this.lblTeam.TabIndex = 0;
        this.lblTeam.Text = "Arda — Oda Modülü\r\nMümin — Rezervasyon Modülü\r\nTaha — Hizmet-Fatura-Rapor Modülü";
        //
        // lblTechnology
        //
        this.lblTechnology.AutoSize = true;
        this.lblTechnology.Location = new System.Drawing.Point(15, 230);
        this.lblTechnology.Name = "lblTechnology";
        this.lblTechnology.Size = new System.Drawing.Size(270, 19);
        this.lblTechnology.TabIndex = 4;
        this.lblTechnology.Text = "C# · Windows Forms · EF Core · SQL Server";
        //
        // btnOk
        //
        this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
        this.btnOk.Location = new System.Drawing.Point(310, 265);
        this.btnOk.Name = "btnOk";
        this.btnOk.Size = new System.Drawing.Size(95, 32);
        this.btnOk.TabIndex = 5;
        this.btnOk.Text = "Tamam";
        this.btnOk.UseVisualStyleBackColor = false;
        //
        // frmAbout
        //
        this.AcceptButton = this.btnOk;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnOk;
        this.ClientSize = new System.Drawing.Size(420, 312);
        this.Controls.Add(this.btnOk);
        this.Controls.Add(this.lblTechnology);
        this.Controls.Add(this.grpTeam);
        this.Controls.Add(this.lblInstructor);
        this.Controls.Add(this.lblCourse);
        this.Controls.Add(this.lblTitle);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "frmAbout";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Hakkında";
        this.grpTeam.ResumeLayout(false);
        this.grpTeam.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblCourse;
    private System.Windows.Forms.Label lblInstructor;
    private System.Windows.Forms.GroupBox grpTeam;
    private System.Windows.Forms.Label lblTeam;
    private System.Windows.Forms.Label lblTechnology;
    private System.Windows.Forms.Button btnOk;
}
