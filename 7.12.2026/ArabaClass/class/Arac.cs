using System;

namespace ArabaClass
{
    public class Arac
    {
        private double tutar = 0;

        private string musteriAd;
        private string plaka;
        private string markaModel;
        private int gunSayisi;
        private double gunlukUcret;

        public string MusteriAd
        {
            get { return musteriAd; }
            set { musteriAd = value; }
        }

        public string Plaka
        {
            get { return plaka; }
            set { plaka = value; }
        }

        public string MarkaModel
        {
            get { return markaModel; }
            set { markaModel = value; }
        }

        public int GunSayisi
        {
            get { return gunSayisi; }
            set { gunSayisi = value; }
        }

        public double GunlukUcret
        {
            get { return gunlukUcret; }
            set { gunlukUcret = value; }
        }

        public double KiralamaHesapla()
        {
            tutar = gunSayisi * gunlukUcret;
            return tutar;
        }
    }
}