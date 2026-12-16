// Mümin Yılmazer — Ortak Çekirdek

using HotelReservation.Data;
using HotelReservation.Helpers;

namespace HotelReservation.Forms;

// SQL Server otomatik bulunamazsa sunucu adını kullanıcıdan alan pencere; ShowDialog ile açılır, sonucu DialogResult ile döner (4_Wnd).
// Açılış altyapısının parçasıdır: sorgu veya AppDbContext içermez, sadece ConnectionSettings'i çağırır
public partial class frmConnection : Form
{
    // Denenen sunucular constructor ile gelir ve açıklamaya yazılır (formlar arası veri aktarımı: 4_Wnd Yöntem 1)
    public frmConnection(string triedServers)
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        Theme.ApplyToPrimaryButton(btnConnect);
        Theme.ApplyToSecondaryButton(btnCancel);
        lblInfo.Text = "SQL Server otomatik bulunamadı.\n" +
                       $"Denenen sunucular: {triedServers}\n\n" +
                       "Sunucu adını SQL Server Management Studio'nun bağlan ekranında görebilirsiniz.";
    }

    // Girilen sunucuya bağlanmayı dener; başarılıysa pencere OK sonucuyla kapanır, değilse açık kalır
    private void btnConnect_Click(object sender, EventArgs e)
    {
        var server = txtServer.Text.Trim();
        if (server.Length == 0) // Kontrol mekanizması: boş ad denenmez
        {
            MessageHelper.ShowWarning("Lütfen sunucu adını girin.");
            txtServer.Focus();
            return;
        }

        Cursor = Cursors.WaitCursor; // Bağlanma denemesi birkaç saniye sürebilir
        var connected = ConnectionSettings.TryUseServer(server);
        Cursor = Cursors.Default;

        if (connected)
        {
            DialogResult = DialogResult.OK; // DialogResult atanınca modal pencere kendiliğinden kapanır
        }
        else
        {
            MessageHelper.ShowWarning("Bu sunucuya bağlanılamadı. Adı kontrol edip tekrar deneyin.");
        }
    }
}
