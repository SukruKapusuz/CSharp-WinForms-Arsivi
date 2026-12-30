using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace otelRezervasyon.Sınıflar
{
    public class Deluxe:Rezervasyon
    {


        public override double HesapTutari(double gun)
        {
            return 2000 * gun * 1.35;
        }
    }
}
