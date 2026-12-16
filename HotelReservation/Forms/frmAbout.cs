// Taha Andız — Hizmet-Fatura-Rapor Modülü

using HotelReservation.Helpers;

namespace HotelReservation.Forms;

// Proje, ders ve ekip bilgisini gösteren Hakkında penceresi; frmMain'den ShowDialog ile açılır.
// Metinler Designer'da sabit: veri yükleme, Manager ve veritabanı yok
public partial class frmAbout : Form
{
    // Pencereyi oluşturur ve temayı uygular. Tamam butonu için olay metodu yok:
    // Designer'da btnOk.DialogResult = OK verildi, butona basılınca modal pencere kendiliğinden kapanır (4_Wnd)
    public frmAbout()
    {
        InitializeComponent();
        Theme.ApplyToForm(this);
        lblTitle.Font = Theme.TitleFont;
        lblTitle.ForeColor = Theme.Primary;
        Theme.ApplyToPrimaryButton(btnOk);
    }
}
