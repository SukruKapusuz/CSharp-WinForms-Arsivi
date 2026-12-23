using FaturaHesaplamaClass.Sýnýflar;

namespace FaturaHesaplamaClass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       

        private void btnHesapla_Click(object sender, EventArgs e)
        {

            double gelenÝlk = Convert.ToDouble(txtÝlkFatura.Text);
            double gelenSon = Convert.ToDouble(txtÝkinciFatura.Text);
            double gelenBirim = Convert.ToDouble(txtBirimFiyatý.Text);


            if (gelenÝlk > gelenSon)
            {
                MessageBox.Show("Ýlk Deðer Son deðerden Büyük Olamaz","Hata Kodu (Þükrüye sor)",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }
            else
            {

                ElektrikFaturasý elektrikFaturasý = new ElektrikFaturasý();


                elektrikFaturasý.ÝLkE = gelenÝlk ;
                elektrikFaturasý.SonE = gelenSon ;
                elektrikFaturasý.Birim = gelenBirim;

                elektrikFaturasý.TuketimHesapla();
                lblSonuc.Text = (elektrikFaturasý.FaturaTutarýHesapla().ToString());


            }




        }
    }
}
