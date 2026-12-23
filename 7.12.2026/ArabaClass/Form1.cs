using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ArabaClass
{
    public partial class Form1 : Form
    {
        List<Arac> kiralamalar = new List<Arac>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            Arac yeniArac = new Arac();
            yeniArac.MusteriAd = txtMusteri.Text;
            yeniArac.Plaka = txtPlaka.Text;
            yeniArac.MarkaModel = txtMarkaModel.Text;
            yeniArac.GunSayisi = Convert.ToInt32(numGun.Value);
            yeniArac.GunlukUcret = Convert.ToDouble(txtGunlukUcret.Text);

            double toplam = yeniArac.KiralamaHesapla();

            kiralamalar.Add(yeniArac);
            lblSonuc.Text = "Toplam Tutar: " + toplam + " TL";
            lstKiralamalar.Items.Add(
                yeniArac.MusteriAd + " - " + yeniArac.MarkaModel + " (" + yeniArac.Plaka + ") - " + toplam + " TL"
            );
        }
    }
}