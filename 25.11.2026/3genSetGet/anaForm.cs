using _3genSetGet.Sýnýflar;

namespace _3genSetGet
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

        private void btnHesap_Click(object sender, EventArgs e)
        {
            int k1, k2, k3;
            k1 = Convert.ToInt16(txtKenar1.Text);
            k2 = Convert.ToInt16(txtKenar2.Text); 
            k3 = Convert.ToInt16(txtKenar3.Text);


            Ucgen ucgen = new Ucgen();

            lblCevre.Text = ucgen.CevreHesap(k1, k2, k3).ToString();

        }
    }
}
