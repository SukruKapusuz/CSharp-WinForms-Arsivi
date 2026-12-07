using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace classİleOgrenci.sınıflar
{
    internal class Ogrenci
    {
        double orta = 0;
        
        private string ad;
        private string soyad;
        private string tc;
        private string okulu;
        private string sinif;
        private string no;
        private double s_not1, s_not2;
        private double p_not1, p_not2;





        public string Ad
        {
            get { return ad; }
            set { ad = value; }
        }
        public string Soyad
        {
            get { return soyad; }
            set { soyad = value; }
        }
        public string Tc
        {
            get { return tc; }
            set { tc = value; }
        }
        public string Okulu
        {
            get { return okulu; }
            set { okulu = value; }
        }
        public string No
        {
            get { return no; }
            set { no = value; }
        }
        public string Sinif
        {
            get { return sinif; }
            set { sinif = value; }
        }



        public double S_not1
        {
            get { return s_not1; }
            set { s_not1 = value; }
        }
        public double S_not2
        {
            get { return s_not2; }
            set { s_not2 = value; }
        }

        public double P_not1
        {
            get { return p_not1; }
            set { p_not1 = value; }
        }
        public double P_not2
        {
            get { return p_not2; }
            set { p_not2 = value; }
        }
        public  double NotHesap()
        {
            orta = (s_not1+s_not2+p_not1+p_not2)/4;
            return orta;
        }
    }
}
