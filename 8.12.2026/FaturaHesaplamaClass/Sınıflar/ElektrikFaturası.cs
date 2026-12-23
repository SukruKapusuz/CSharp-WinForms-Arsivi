using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FaturaHesaplamaClass.Sınıflar
{
    internal class ElektrikFaturası
    {




        private double ilkE;

        public double İLkE
        {
            get { return ilkE; }
            set { ilkE = value; }
        }

        private double sonE;
        public double SonE
        {
            get { return sonE; }
            set { sonE = value; }
        }


        private double birim;
        public double Birim
        {
            get { return birim; }
            set { birim = value; }
        }
        double arası;


        public double TuketimHesapla()
        {
            arası = (SonE - İLkE);

            return arası;
        }


        public double FaturaTutarıHesapla()
        {
            arası = arası * Birim;

            return arası;
        }












    }
}