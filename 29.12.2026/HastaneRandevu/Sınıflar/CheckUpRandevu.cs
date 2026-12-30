namespace HastaneRandevu.Class
{
    public class CheckUpRandevu : Randevu
    {
        public CheckUpRandevu(string hastaAdi, int adet)
            : base(hastaAdi, adet)
        {
        }

        public override string RandevuTipiGetir()
        {
            return "Check-Up Randevu";
        }

        public override string EkHizmetBilgisi()
        {
            return "Kan tahlili + EKG + Doktor değerlendirmesi";
        }

        public override double UcretHesapla()
        {
            return (base.UcretHesapla() * 1.75) + 2500.0;
        }
    }
}
