using classİleOgrenci.sınıflar;

namespace classİleOgrenci
{
    public partial class Kaydet : Form
    {
        public Kaydet()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtPer1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnOrt_Click(object sender, EventArgs e)
        {
            string ad = Convert.ToString(txtAd.Text);
            string soyad = Convert.ToString(txtSoyAd.Text);
            string tc = Convert.ToString(txtTC.Text);
            string okul = Convert.ToString(txtO_No.Text);

            double s_1 = Convert.ToDouble(txtSınav1.Text);
            double s_2 = Convert.ToDouble(txtSınav2.Text);
            double p_1 = Convert.ToDouble(txtPer1.Text);
            double p_2 = Convert.ToDouble(txtPer2.Text);

            Ogrenci ogrenci = new Ogrenci();
            ogrenci.S_not1 = s_1;
            ogrenci.S_not2 = s_2;
            ogrenci.P_not1 = p_1;
            ogrenci.P_not2 = p_2;
            lblOrt.Text = ogrenci.NotHesap().ToString();


        }
        private void btnKayıt_Click(object sender, EventArgs e)
        {
            string ad = Convert.ToString(txtAd.Text);
            string soyad = Convert.ToString(txtSoyAd.Text);
            string tc = Convert.ToString(txtTC.Text);
            string okul = Convert.ToString(txtO_No.Text);

            double s_1 = Convert.ToDouble(txtSınav1.Text);
            double s_2 = Convert.ToDouble(txtSınav2.Text);
            double p_1 = Convert.ToDouble(txtPer1.Text);
            double p_2 = Convert.ToDouble(txtPer2.Text);



        }

        private void txtPer2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnKayıt_Click_1(object sender, EventArgs e)
        {
            string ad = Convert.ToString(txtAd.Text);
            string soyad = Convert.ToString(txtSoyAd.Text);
            string tc = Convert.ToString(txtTC.Text);
            string okul = Convert.ToString(txtO_No.Text);

            double s_1 = Convert.ToDouble(txtSınav1.Text);
            double s_2 = Convert.ToDouble(txtSınav2.Text);
            double p_1 = Convert.ToDouble(txtPer1.Text);
            double p_2 = Convert.ToDouble(txtPer2.Text);


        }

        private void btnGit_Click(object sender, EventArgs e)
        {
            OgrenciForm kaydet = new OgrenciForm();
            kaydet.Show();
            this.Hide();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            txtAd.Clear();
            txtSoyAd.Clear();
            txt



        }
    }
}
