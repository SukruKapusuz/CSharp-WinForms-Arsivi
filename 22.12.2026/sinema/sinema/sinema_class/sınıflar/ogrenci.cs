using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace sinema_class.sınıflar
{
    public class ogrenci : tamClass
    {
        public override double FiyatHesapla()
        {
            return Adet * 100;
        }
    }
}

