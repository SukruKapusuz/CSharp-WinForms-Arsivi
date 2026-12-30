using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace otelRezervasyon.Sınıflar
{
    public class Rezervasyon
    {

        string odaTipi;
        int geceSayisi;

        public string OdaTipi { get => odaTipi; set => odaTipi = value; }
        public int GeceSayisi { get => geceSayisi; set => geceSayisi = value; }



        public virtual double HesapTutari(double gun)
        {
            return 2000 * gun;
        }










    }
}
