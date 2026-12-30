using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HastaneRandevu.Class;

namespace HastaneRandevu
{
    public partial class AnaForm : Form
    {
        List<Randevu> randevuListesi = new List<Randevu>();

        public AnaForm()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string hastaAdi = textBox1.Text;

            int adet = 0;
            bool sayiGecerliMi = int.TryParse(textBox2.Text.Trim(), out adet);

            if (!sayiGecerliMi)
            {
                MessageBox.Show("Lütfen geçerli bir seans/adet sayýsý giriniz.");
                return;
            }

            if (comboBox1.SelectedIndex <= 0)
            {
                MessageBox.Show("Lütfen bir randevu tipi seçiniz.");
                return;
            }

            string randevuTipi = comboBox1.SelectedItem.ToString();
            Randevu randevu;

            if (randevuTipi == "Poliklinik Randevu")
            {
                randevu = new Randevu(hastaAdi, adet);
            }
            else if (randevuTipi == "Diþ Randevu")
            {
                randevu = new DisRandevu(hastaAdi, adet);
            }
            else
            {
                randevu = new CheckUpRandevu(hastaAdi, adet);
            }

            randevuListesi.Add(randevu);

            double ucret = randevu.UcretHesapla();

            string satir = randevu.HastaAdi + " - "
                         + randevu.RandevuTipiGetir() + " - "
                         + randevu.Adet + " adet - "
                         + ucret.ToString("N2") + " TL - "
                         + randevu.EkHizmetBilgisi();

            listBox1.Items.Add(satir);

            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = 0;
            textBox1.Focus();

            ToplamGelir();
        }

        private void ToplamGelir()
        {
            double toplam = 0;

            foreach (Randevu r in randevuListesi)
            {
                toplam = toplam + r.UcretHesapla();
            }

            label5.Text = "Toplam Gelir: " + toplam.ToString("N2") + " TL";
        }
    }
}
