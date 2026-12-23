using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sinema_class.sınıflar
{
    public class vip :tamClass
    {

        public class VipBilet
        {
            public override double FiyatHesapla()
            {
                return Adet * 100;
            }


        }
    }
}