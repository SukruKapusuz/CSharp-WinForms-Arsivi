using sinema_class.sýnýflar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace sinema_class
{
    public partial class SinemaForm : Form
    {
        public SinemaForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSatisEkle_Click(object sender, EventArgs e)
        {

            string Ad = Convert.ToString(cmbFilm.SelectedItem);
            string bTur = Convert.ToString(cmbBiletTuru.SelectedItem);
            double blt = Convert.ToDouble(cmbBltAd.SelectedItem);

            
            

            if (cmbBiletTuru.SelectedItem == "Tam")
            {
                tamClass tam = new tamClass();
                lstEkran.Items.Add(tam.FiyatHesapla());
            }
            else if (cmbBiletTuru.SelectedItem == "Öðrenci")
            {

                ogrenci o_grenci = new ogrenci();

                lstEkran.Items.Add(o_grenci.FiyatHesapla());

            }
            else if (cmbBiletTuru.SelectedItem == "Vip")
            {

                vip v_ip = new vip();
                lstEkran.Items.Add(v_ip.FiyatHesapla());

            }
            else
            {
                MessageBox.Show("Lütfen Tür Giriniz", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }
    }
}
