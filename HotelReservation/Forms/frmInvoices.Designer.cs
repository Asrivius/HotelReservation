// Taha Andız — Hizmet-Fatura-Rapor Modülü

namespace HotelReservation.Forms;

// Faturalar penceresinin tasarımcı tarafından yönetilen kısmı
partial class frmInvoices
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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
        this.dgvInvoices = new System.Windows.Forms.DataGridView();
        this.colInvoiceNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGuestName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoomNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colIssueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRoomTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colServiceTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colVatAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPaymentText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPaidText = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.cmsInvoices = new System.Windows.Forms.ContextMenuStrip(this.components);
        this.mnuMarkPaidItem = new System.Windows.Forms.ToolStripMenuItem();
        this.pnlButtons = new System.Windows.Forms.Panel();
        this.btnMarkPaid = new System.Windows.Forms.Button();
        this.pnlFilter = new System.Windows.Forms.Panel();
        this.chkOnlyUnpaid = new System.Windows.Forms.CheckBox();
        this.btnRefresh = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).BeginInit();
        this.pnlButtons.SuspendLayout();
        this.pnlFilter.SuspendLayout();
        this.cmsInvoices.SuspendLayout();
        this.SuspendLayout();
        //
        // dgvInvoices
        //
        this.dgvInvoices.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
        this.colInvoiceNumber,
        this.colGuestName,
        this.colRoomNumber,
        this.colIssueDate,
        this.colRoomTotal,
        this.colServiceTotal,
        this.colVatAmount,
        this.colGrandTotal,
        this.colPaymentText,
        this.colPaidText});
        this.dgvInvoices.ContextMenuStrip = this.cmsInvoices;
        this.dgvInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvInvoices.Location = new System.Drawing.Point(0, 52);
        this.dgvInvoices.Name = "dgvInvoices";
        this.dgvInvoices.Size = new System.Drawing.Size(1100, 453);
        this.dgvInvoices.TabIndex = 0;
        this.dgvInvoices.CellFormatting += this.dgvInvoices_CellFormatting;
        this.dgvInvoices.CellMouseDown += this.dgvInvoices_CellMouseDown;
        this.dgvInvoices.CurrentCellChanged += this.dgvInvoices_CurrentCellChanged;
        //
        // colInvoiceNumber
        //
        this.colInvoiceNumber.DataPropertyName = "InvoiceNumber";
        this.colInvoiceNumber.FillWeight = 95F;
        this.colInvoiceNumber.HeaderText = "Fatura No";
        this.colInvoiceNumber.Name = "colInvoiceNumber";
        //
        // colGuestName
        //
        this.colGuestName.DataPropertyName = "GuestName";
        this.colGuestName.FillWeight = 105F;
        this.colGuestName.HeaderText = "Misafir";
        this.colGuestName.Name = "colGuestName";
        //
        // colRoomNumber
        //
        this.colRoomNumber.DataPropertyName = "RoomNumber";
        this.colRoomNumber.FillWeight = 45F;
        this.colRoomNumber.HeaderText = "Oda";
        this.colRoomNumber.Name = "colRoomNumber";
        //
        // colIssueDate
        //
        this.colIssueDate.DataPropertyName = "IssueDate";
        dataGridViewCellStyle1.Format = "dd.MM.yyyy";
        this.colIssueDate.DefaultCellStyle = dataGridViewCellStyle1;
        this.colIssueDate.FillWeight = 75F;
        this.colIssueDate.HeaderText = "Tarih";
        this.colIssueDate.Name = "colIssueDate";
        //
        // colRoomTotal
        //
        this.colRoomTotal.DataPropertyName = "RoomTotal";
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle2.Format = "C2";
        this.colRoomTotal.DefaultCellStyle = dataGridViewCellStyle2;
        this.colRoomTotal.FillWeight = 85F;
        this.colRoomTotal.HeaderText = "Oda Tutarı";
        this.colRoomTotal.Name = "colRoomTotal";
        //
        // colServiceTotal
        //
        this.colServiceTotal.DataPropertyName = "ServiceTotal";
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle3.Format = "C2";
        this.colServiceTotal.DefaultCellStyle = dataGridViewCellStyle3;
        this.colServiceTotal.FillWeight = 80F;
        this.colServiceTotal.HeaderText = "Hizmet";
        this.colServiceTotal.Name = "colServiceTotal";
        //
        // colVatAmount
        //
        this.colVatAmount.DataPropertyName = "VatAmount";
        dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle4.Format = "C2";
        this.colVatAmount.DefaultCellStyle = dataGridViewCellStyle4;
        this.colVatAmount.FillWeight = 80F;
        this.colVatAmount.HeaderText = "KDV";
        this.colVatAmount.Name = "colVatAmount";
        //
        // colGrandTotal
        //
        this.colGrandTotal.DataPropertyName = "GrandTotal";
        dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle5.Format = "C2";
        this.colGrandTotal.DefaultCellStyle = dataGridViewCellStyle5;
        this.colGrandTotal.FillWeight = 90F;
        this.colGrandTotal.HeaderText = "Toplam";
        this.colGrandTotal.Name = "colGrandTotal";
        //
        // colPaymentText
        //
        this.colPaymentText.DataPropertyName = "PaymentText";
        this.colPaymentText.FillWeight = 80F;
        this.colPaymentText.HeaderText = "Ödeme";
        this.colPaymentText.Name = "colPaymentText";
        //
        // colPaidText
        //
        this.colPaidText.DataPropertyName = "PaidText";
        this.colPaidText.FillWeight = 70F;
        this.colPaidText.HeaderText = "Durum";
        this.colPaidText.Name = "colPaidText";
        //
        // cmsInvoices
        //
        this.cmsInvoices.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.mnuMarkPaidItem});
        this.cmsInvoices.Name = "cmsInvoices";
        this.cmsInvoices.Size = new System.Drawing.Size(220, 26);
        //
        // mnuMarkPaidItem
        //
        this.mnuMarkPaidItem.Enabled = false;
        this.mnuMarkPaidItem.Name = "mnuMarkPaidItem";
        this.mnuMarkPaidItem.Size = new System.Drawing.Size(219, 22);
        this.mnuMarkPaidItem.Text = "Ödendi Olarak İşaretle";
        this.mnuMarkPaidItem.Click += this.mnuMarkPaidItem_Click;
        //
        // pnlButtons
        //
        this.pnlButtons.Controls.Add(this.btnMarkPaid);
        this.pnlButtons.Controls.Add(this.btnRefresh);
        this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlButtons.Location = new System.Drawing.Point(0, 505);
        this.pnlButtons.Name = "pnlButtons";
        this.pnlButtons.Size = new System.Drawing.Size(1100, 55);
        this.pnlButtons.TabIndex = 1;
        //
        // btnMarkPaid
        //
        this.btnMarkPaid.Enabled = false;
        this.btnMarkPaid.Location = new System.Drawing.Point(12, 11);
        this.btnMarkPaid.Name = "btnMarkPaid";
        this.btnMarkPaid.Size = new System.Drawing.Size(210, 34);
        this.btnMarkPaid.TabIndex = 0;
        this.btnMarkPaid.Text = "Ödendi Olarak İşaretle";
        this.btnMarkPaid.UseVisualStyleBackColor = false;
        this.btnMarkPaid.Click += this.btnMarkPaid_Click;
        //
        // pnlFilter
        //
        this.pnlFilter.Controls.Add(this.chkOnlyUnpaid);
        this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlFilter.Location = new System.Drawing.Point(0, 0);
        this.pnlFilter.Name = "pnlFilter";
        this.pnlFilter.Size = new System.Drawing.Size(1100, 52);
        this.pnlFilter.TabIndex = 2;
        //
        // chkOnlyUnpaid
        //
        this.chkOnlyUnpaid.AutoSize = true;
        this.chkOnlyUnpaid.Location = new System.Drawing.Point(12, 16);
        this.chkOnlyUnpaid.Name = "chkOnlyUnpaid";
        this.chkOnlyUnpaid.Size = new System.Drawing.Size(150, 19);
        this.chkOnlyUnpaid.TabIndex = 0;
        this.chkOnlyUnpaid.Text = "Sadece ödenmemişler";
        this.chkOnlyUnpaid.UseVisualStyleBackColor = true;
        this.chkOnlyUnpaid.CheckedChanged += this.chkOnlyUnpaid_CheckedChanged;
        //
        // btnRefresh
        //
        this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.btnRefresh.Location = new System.Drawing.Point(968, 11);
        this.btnRefresh.Name = "btnRefresh";
        this.btnRefresh.Size = new System.Drawing.Size(120, 34);
        this.btnRefresh.TabIndex = 1;
        this.btnRefresh.Text = "Yenile";
        this.btnRefresh.UseVisualStyleBackColor = false;
        this.btnRefresh.Click += this.btnRefresh_Click;
        //
        // frmInvoices
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1100, 560);
        this.Controls.Add(this.dgvInvoices);
        this.Controls.Add(this.pnlButtons);
        this.Controls.Add(this.pnlFilter);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "frmInvoices";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Faturalar";
        this.Activated += this.frmInvoices_Activated;
        this.Load += this.frmInvoices_Load;
        ((System.ComponentModel.ISupportInitialize)(this.dgvInvoices)).EndInit();
        this.pnlButtons.ResumeLayout(false);
        this.pnlButtons.PerformLayout();
        this.pnlFilter.ResumeLayout(false);
        this.pnlFilter.PerformLayout();
        this.cmsInvoices.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.DataGridView dgvInvoices;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGuestName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn colIssueDate;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoomTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colServiceTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colVatAmount;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGrandTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPaymentText;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPaidText;
    private System.Windows.Forms.ContextMenuStrip cmsInvoices;
    private System.Windows.Forms.ToolStripMenuItem mnuMarkPaidItem;
    private System.Windows.Forms.Panel pnlButtons;
    private System.Windows.Forms.Button btnMarkPaid;
    private System.Windows.Forms.Panel pnlFilter;
    private System.Windows.Forms.CheckBox chkOnlyUnpaid;
    private System.Windows.Forms.Button btnRefresh;
}
