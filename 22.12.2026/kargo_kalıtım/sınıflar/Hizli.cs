using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kargo_kalıtım.Class
{
    public class Hizli : Kargo
    {
        public Hizli(string kullaniciAdi, double agirlik) : base(kullaniciAdi, agirlik)
        {



        }
        public override double UcretHesapla()
        {
            return base.UcretHesapla() + 45.0;
        }


    }
}
