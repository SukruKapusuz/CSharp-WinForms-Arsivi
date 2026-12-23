using OtoparkUcretliClass.Sýnýflar;

namespace otoparkSistemiClass
{
    public partial class Otopark : Form
    {
        public Otopark()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            int ucret, sure;
            string plaka;

            ucret = Convert.ToInt32(txtSaatlikUcret.Text);
            sure = Convert.ToInt32(txtSaat.Text);
            plaka = txtPlaka.Text;

            OtoparkUcret otoparkUcret = new OtoparkUcret(plaka, sure, ucret);

            if (sure <= 1)
            {
                otoparkUcret.IlkSaatUcretiniGetir();
                lblSonuc.Text = ("Plaka : " + plaka + " " + "Ücret : " + otoparkUcret.UcretHesapla() + " TL");
            }
            else
            {
                lblSonuc.Text =("Plaka : " + plaka + " " + "Ücret : " + otoparkUcret.UcretHesapla() + " TL");
            }
        }
    }
}
