using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OkulOgrenci.Sınıflar
{
    public class LoginHesap :Login
    {
        public string KulAd { get; set; }
        public string KulSoyad { get; set; }
        public string KulTC { get; set; }
        public string KulMail { get; set; }
        public string KulCinsiyet { get; set; }
        public string Sinif { get; set; }



        public enum Ad {admin,Admin}
        public enum Parola {admin1234,admin }
        public enum Cinsiyet {Erkek,Kız}








    }
}
