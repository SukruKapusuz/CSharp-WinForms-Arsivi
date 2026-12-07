using System;
using System.Windows.Forms;

namespace classDenemesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesap_Click(object sender, EventArgs e)
        {
            gen.KisaKenar = Convert.ToInt32(txtKisa.Text);
            gen.UzunKenar = Convert.ToInt32(txtUzun.Text);
            
            
            Dikdortgen gen = new Dikdortgen();

            
            

            
            int alan = gen.AlanHesapla();
            int cevre = gen.CevreHesapla();

            MessageBox.Show();
        }
    }
}
