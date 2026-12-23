using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kargo_kalıtım.Class
{
    public class Kargo
    {

        private double _agirlikKG;
        public string aliciAdi {  get; set; }

        public double Agirlik
        {
            get{return _agirlikKG;}
            set
            {
                if (value <= 0)
                    _agirlikKG = 1;
                else
                _agirlikKG = value; 
            }
        }

        public Kargo(string kullaniciAdi, double agirlik)
        {
            aliciAdi = string.IsNullOrWhiteSpace(aliciAdi) ? "Alıcı Belirtilmedi" : aliciAdi.Trim();
                

                Agirlik = agirlik;
        }

        public virtual double UcretHesapla()
        {
            return 25.0 + (Agirlik * 10.0);
        }




    }
}
