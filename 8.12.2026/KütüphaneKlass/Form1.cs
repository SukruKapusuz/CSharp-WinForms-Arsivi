using KütüphaneKlass.sınıflar;

namespace KütüphaneKlass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtKitapAdi_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {

            string ad = Convert.ToString(txtKitapAdi);
            int gun = Convert.ToInt16(txtGecikmeGunu);
            int ceza = Convert.ToInt16(txtGunlukCeza);

            OduncKitap oduncKitap = new OduncKitap(ad, gun, ceza);




        }
    }
}
