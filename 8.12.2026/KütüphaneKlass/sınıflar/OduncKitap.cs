using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KütüphaneKlass.sınıflar
{
    public class OduncKitap(string Kitapadı, int gecikmeGunu, int gunlukCeza)
    {
        
        private int gecikmeGunu;
        public int GecikmeGunu
        {
            get { return gecikmeGunu; }
            set { gecikmeGunu = value; }
        }


        private int gunlukCeza;
        public int GunlukCeza
        {
            get { return gunlukCeza; }
            set { gunlukCeza = value; }
        }

        public bool GecikmeVarMi()
        {
            if (GecikmeGunu > 0)
            {
                return true;
            }
            else
            {
                return  false;
            }

        }


        public int CezaTutariHesapla()
        {
            return gecikmeGunu * gunlukCeza;

        }







    }
}


