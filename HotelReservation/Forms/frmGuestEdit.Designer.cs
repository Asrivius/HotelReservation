// Mümin Yılmazer — Rezervasyon Modülü

namespace HotelReservation.Forms;

// Misafir ekleme/düzenleme penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmGuestEdit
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
        this.lblFirstName = new System.Windows.Forms.Label();
        this.txtFirstName = new System.Windows.Forms.TextBox();
        this.lblLastName = new System.Windows.Forms.Label();
        this.txtLastName = new System.Windows.Forms.TextBox();
        this.lblIdentityNumber = new System.Windows.Forms.Label();
        this.txtIdentityNumber = new System.Windows.Forms.TextBox();
        this.lblPhone = new System.Windows.Forms.Label();
        this.txtPhone = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblBirthDate = new System.Windows.Forms.Label();
        this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.pnlHeader.SuspendLayout();
        this.SuspendLayout();
        //
        // lblFirstName
        //
        this.lblFirstName.AutoSize = true;
        this.lblFirstName.Location = new System.Drawing.Point(15, 65);
        this.lblFirstName.Name = "lblFirstName";
        this.lblFirstName.Size = new System.Drawing.Size(60, 15);
        this.lblFirstName.TabIndex = 0;
        this.lblFirstName.Text = "Ad:";
        //
        // txtFirstName
        //
        this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtFirstName.Location = new System.Drawing.Point(130, 62);
        this.txtFirstName.MaxLength = 50;
        this.txtFirstName.Name = "txtFirstName";
        this.txtFirstName.Size = new System.Drawing.Size(270, 23);
        this.txtFirstName.TabIndex = 1;
        this.txtFirstName.KeyPress += this.txtFirstName_KeyPress;
        //
        // lblLastName
        //
        this.lblLastName.AutoSize = true;
        this.lblLastName.Location = new System.Drawing.Point(15, 100);
        this.lblLastName.Name = "lblLastName";
        this.lblLastName.Size = new System.Drawing.Size(60, 15);
        this.lblLastName.TabIndex = 2;
        this.lblLastName.Text = "Soyad:";
        //
        // txtLastName
        //
        this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtLastName.Location = new System.Drawing.Point(130, 97);
        this.txtLastName.MaxLength = 50;
        this.txtLastName.Name = "txtLastName";
        this.txtLastName.Size = new System.Drawing.Size(270, 23);
        this.txtLastName.TabIndex = 3;
        this.txtLastName.KeyPress += this.txtLastName_KeyPress;
        //
        // lblIdentityNumber
        //
        this.lblIdentityNumber.AutoSize = true;
        this.lblIdentityNumber.Location = new System.Drawing.Point(15, 135);
        this.lblIdentityNumber.Name = "lblIdentityNumber";
        this.lblIdentityNumber.Size = new System.Drawing.Size(60, 15);
        this.lblIdentityNumber.TabIndex = 4;
        this.lblIdentityNumber.Text = "Kimlik No:";
        //
        // txtIdentityNumber
        //
        this.txtIdentityNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtIdentityNumber.Location = new System.Drawing.Point(130, 132);
        this.txtIdentityNumber.MaxLength = 11;
        this.txtIdentityNumber.Name = "txtIdentityNumber";
        this.txtIdentityNumber.Size = new System.Drawing.Size(270, 23);
        this.txtIdentityNumber.TabIndex = 5;
        this.txtIdentityNumber.KeyPress += this.txtIdentityNumber_KeyPress;
        //
        // lblPhone
        //
        this.lblPhone.AutoSize = true;
        this.lblPhone.Location = new System.Drawing.Point(15, 170);
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Size = new System.Drawing.Size(60, 15);
        this.lblPhone.TabIndex = 6;
        this.lblPhone.Text = "Telefon:";
        //
        // txtPhone
        //
        this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPhone.Location = new System.Drawing.Point(130, 167);
        this.txtPhone.MaxLength = 11;
        this.txtPhone.Name = "txtPhone";
        this.txtPhone.Size = new System.Drawing.Size(270, 23);
        this.txtPhone.TabIndex = 7;
        this.txtPhone.KeyPress += this.txtPhone_KeyPress;
        //
        // lblEmail
        //
        this.lblEmail.AutoSize = true;
        this.lblEmail.Location = new System.Drawing.Point(15, 205);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(60, 15);
        this.lblEmail.TabIndex = 8;
        this.lblEmail.Text = "E-posta:";
        //
        // txtEmail
        //
        this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtEmail.Location = new System.Drawing.Point(130, 202);
        this.txtEmail.MaxLength = 100;
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Size = new System.Drawing.Size(270, 23);
        this.txtEmail.TabIndex = 9;
        //
        // lblBirthDate
        //
        this.lblBirthDate.AutoSize = true;
        this.lblBirthDate.Location = new System.Drawing.Point(15, 240);
        this.lblBirthDate.Name = "lblBirthDate";
        this.lblBirthDate.Size = new System.Drawing.Size(80, 15);
        this.lblBirthDate.TabIndex = 10;
        this.lblBirthDate.Text = "Doğum Tarihi:";
        //
        // dtpBirthDate
        //
        this.dtpBirthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpBirthDate.Location = new System.Drawing.Point(130, 237);
        this.dtpBirthDate.Name = "dtpBirthDate";
        this.dtpBirthDate.ShowCheckBox = true;
        this.dtpBirthDate.Size = new System.Drawing.Size(270, 23);
        this.dtpBirthDate.TabIndex = 11;
        //
        // btnSave
        //
        this.btnSave.Location = new System.Drawing.Point(190, 284);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(100, 34);
        this.btnSave.TabIndex = 12;
        this.btnSave.Text = "Kaydet";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += this.btnSave_Click;
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(300, 284);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(100, 34);
        this.btnCancel.TabIndex = 13;
        this.btnCancel.Text = "Vazgeç";
        this.btnCancel.UseVisualStyleBackColor = false;
        //
        // pnlHeader
        //
        this.pnlHeader.Controls.Add(this.lblHeader);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(420, 44);
        this.pnlHeader.TabIndex = 14;
        //
        // lblHeader
        //
        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Location = new System.Drawing.Point(0, 0);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
        this.lblHeader.Size = new System.Drawing.Size(420, 44);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Misafir";
        this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // frmGuestEdit
        //
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(420, 334);
        this.Controls.Add(this.lblFirstName);
        this.Controls.Add(this.txtFirstName);
        this.Controls.Add(this.lblLastName);
        this.Controls.Add(this.txtLastName);
        this.Controls.Add(this.lblIdentityNumber);
        this.Controls.Add(this.txtIdentityNumber);
        this.Controls.Add(this.lblPhone);
        this.Controls.Add(this.txtPhone);
        this.Controls.Add(this.lblEmail);
        this.Controls.Add(this.txtEmail);
        this.Controls.Add(this.lblBirthDate);
        this.Controls.Add(this.dtpBirthDate);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.pnlHeader);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "frmGuestEdit";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Misafir";
        this.Load += this.frmGuestEdit_Load;
        this.pnlHeader.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblFirstName;
    private System.Windows.Forms.TextBox txtFirstName;
    private System.Windows.Forms.Label lblLastName;
    private System.Windows.Forms.TextBox txtLastName;
    private System.Windows.Forms.Label lblIdentityNumber;
    private System.Windows.Forms.TextBox txtIdentityNumber;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblBirthDate;
    private System.Windows.Forms.DateTimePicker dtpBirthDate;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblHeader;
}
