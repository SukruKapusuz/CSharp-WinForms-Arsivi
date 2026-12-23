using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sinema_class.sınıflar
{
    public class tamClass
    {
        private int _adet;

        public int Adet
        {
            get { return _adet; }
            set
            {
                if (value > 0)
                    _adet = value;
                else
                    _adet = 1;
            }
        }

        public virtual double FiyatHesapla()
        {
            return Adet * 200;
        }
    }
}