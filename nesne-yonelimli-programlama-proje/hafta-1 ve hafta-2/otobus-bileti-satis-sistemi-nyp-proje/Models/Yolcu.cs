namespace OtobusBiletSistemi.Models
{
    public class Yolcu
    {
        public int YolcuID { get; set; }
        public string AdSoyad { get; set; }
        public string TC { get; set; }
        public string Telefon { get; set; }
        public string YolcuTuru { get; set; } // "Tam", "Ogrenci", "Yasli"

        // 1. Kurucu: Sadece Ad ve TC ile hızlı kayıt
        public Yolcu(string adSoyad, string tc)
        {
            AdSoyad = adSoyad;
            TC = tc;
            Telefon = "";
            YolcuTuru = "Tam";
        }

        // 2. Kurucu: Tüm bilgiler ile detaylı kayıt
        public Yolcu(string adSoyad, string tc, string telefon, string yolcuTuru)
        {
            AdSoyad = adSoyad;
            TC = tc;
            Telefon = telefon;
            YolcuTuru = yolcuTuru;
        }
    }
}
