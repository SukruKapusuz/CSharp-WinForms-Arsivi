using System;
using System.Collections.Generic;
using System.Windows.Forms;
using otelRezervasyon.Sýnýflar;

namespace otelRezervasyon
{
    public partial class Form1 : Form
    {
        List<string> kayitlar = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnRezervasyonEkle_Click(object sender, EventArgs e)
        {
            string ad = txtMisafirAdi.Text;
            double geceSay = Convert.ToDouble(txtGeceSayisi.Text);
            string odatip = cmbOdaTipi.SelectedItem.ToString();
            double toplamTutar = 0;

            if (odatip == "Standart Oda")
            {
                Rezervasyon rezervasyon = new Rezervasyon();
                toplamTutar = rezervasyon.HesapTutari(geceSay);
            }
            else if (odatip == "Deluxe Oda")
            {
                Deluxe deluxe = new Deluxe();
                toplamTutar = deluxe.HesapTutari(geceSay);
            }
            else if (odatip == "Süit Oda")
            {
                suitclass suitclass = new suitclass();
                toplamTutar = suitclass.HesapTutari(geceSay);
            }

            lblSonuc.Text = toplamTutar.ToString() + " TL";

            string yeniKayit = $"{ad} - {odatip} ({geceSay} Gece) : {toplamTutar} TL";


            kayitlar.Add(yeniKayit);

            lblSonuc.Text = (yeniKayit.ToString());


            lstRezervasyonlar.Items.Add(yeniKayit);







        }
    }
}
