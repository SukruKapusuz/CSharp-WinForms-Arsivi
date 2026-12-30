namespace HastaneRandevu.Class
{
    public class Randevu
    {
        private int _adet;

        public string HastaAdi { get; private set; }

        public int Adet
        {
            get
            {
                return _adet;
            }
            private set
            {
                if (value <= 0)
                {
                    _adet = 1;
                }
                else
                {
                    _adet = value;
                }
            }
        }

        public Randevu(string hastaAdi, int adet)
        {
            if (string.IsNullOrWhiteSpace(hastaAdi))
            {
                HastaAdi = "Hasta Girilmedi";
            }
            else
            {
                HastaAdi = hastaAdi.Trim();
            }

            Adet = adet;
        }

        public virtual string RandevuTipiGetir()
        {
            return "Poliklinik Randevu";
        }

        public virtual string EkHizmetBilgisi()
        {
            return "Temel muayene";
        }

        public virtual double UcretHesapla()
        {
            return Adet * 1500.0;
        }
    }
}
