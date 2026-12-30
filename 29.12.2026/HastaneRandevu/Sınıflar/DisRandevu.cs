namespace HastaneRandevu.Class
{
    public class DisRandevu : Randevu
    {
        public DisRandevu(string hastaAdi, int adet) : base(hastaAdi, adet)
        {
        }

        public override string RandevuTipiGetir()
        {
            return "Diş Randevu";
        }

        public override string EkHizmetBilgisi()
        {
            return base.EkHizmetBilgisi() + " + Panoramik röntgen";
        }

        public override double UcretHesapla()
        {
            return base.UcretHesapla() * 1.40;
        }
    }
}
