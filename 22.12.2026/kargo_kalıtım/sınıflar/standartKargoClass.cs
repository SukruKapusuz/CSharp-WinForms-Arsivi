using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kargo_kalıtım.Class
{
    public class standartKargoClass(string aliciAdi, double agirlikKg) : Kargo(aliciAdi,agirlikKg)
    {
        public override double UcretHesapla()
        {
            return base.UcretHesapla() + 15.0;
        }

    }
}
