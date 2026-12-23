using kargo_kalıtım.Class;

namespace kargo_kalıtım
{
    public partial class kargo : Form
    {
        public kargo(string aliciAdi, double agirlikKg)
        {
            InitializeComponent();
        }

        public kargo()
        {
        }

        private void rdyBtnNormal_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            try
            {
                string alici = txtAd.Text;
                double agirlik = Convert.ToDouble(txtKg.Text);

                Kargo kargo;
                string kargoTuru;

                if (rdyBtnHiz.Checked)
                {
                    kargo = new Hizli(alici, agirlik);
                    kargoTuru = "Hızlı Kargo";
                }
                else
                {
                    kargo = new standartKargoClass(alici, agirlik);
                    kargoTuru = "Standart Kargo";
                }

                double toplamUcret = kargo.UcretHesapla();

                lblSonuc.Text =
                    $"Alıcı: {kargo.aliciAdi} | Tür: {kargoTuru}\n" +
                    $"Ağırlık: {kargo.Agirlik:0.##} kg\n" +
                    $"Toplam Ücret: {toplamUcret.ToString("C2")}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen ağırlık alanına geçerli bir sayı giriniz.",
                    "Giriş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
    }
}

