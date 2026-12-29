using System;

namespace OtobusBiletSistemi.Models
{
    /// <summary>
    /// Bilet iptal uygunluğu, kesinti ve iade tutarı hesaplama sonucunu taşır.
    /// </summary>
    public class IptalHesapSonucu
    {
        public bool IptalEdilebilirMi { get; set; }
        public bool KesintiUygulandiMi { get; set; }
        public TimeSpan KalanSure { get; set; }
        public Fiyat OdenenFiyat { get; set; }
        public Fiyat KesintiFiyat { get; set; }
        public Fiyat IadeFiyat { get; set; }
        public string Mesaj { get; set; }
    }

    /// <summary>
    /// T.C. Kimlik Numarası doğrulama ve iptal kesinti kurallarını tek merkezde toplar.
    /// </summary>
    public static class Dogrulama
    {
        /// <summary>Kesinti uygulanan son iptal eşiği (dakika).</summary>
        public const int YakinSeferDakikaSiniri = 60;

        /// <summary>Kalkışa 1 saatten az kala uygulanan kesinti oranı (%25).</summary>
        public const decimal YakinSeferKesintiOrani = 0.25m;

        /// <summary>
        /// T.C. Kimlik Numarasını uzunluk, rakam, başlangıç hanesi ve 10./11. kontrol hanesi kurallarına göre doğrular.
        /// </summary>
        public static bool TcKimlikGecerliMi(string tc, out string hataMesaji)
        {
            if (string.IsNullOrWhiteSpace(tc))
            {
                hataMesaji = "T.C. Kimlik Numarası boş bırakılamaz.";
                return false;
            }

            tc = tc.Trim();

            if (tc.Length != 11)
            {
                hataMesaji = "T.C. Kimlik Numarası tam olarak 11 haneli olmalıdır.";
                return false;
            }

            int[] rakamlar = new int[11];
            for (int i = 0; i < 11; i++)
            {
                char c = tc[i];
                if (c < '0' || c > '9')
                {
                    hataMesaji = "T.C. Kimlik Numarası yalnızca rakamlardan oluşmalıdır.";
                    return false;
                }
                rakamlar[i] = c - '0';
            }

            if (rakamlar[0] == 0)
            {
                hataMesaji = "T.C. Kimlik Numarası 0 ile başlayamaz.";
                return false;
            }

            // Resmi 10. ve 11. hane doğrulama algoritması
            int tekToplam = rakamlar[0] + rakamlar[2] + rakamlar[4] + rakamlar[6] + rakamlar[8];
            int ciftToplam = rakamlar[1] + rakamlar[3] + rakamlar[5] + rakamlar[7];

            int onuncuHane = ((tekToplam * 7 - ciftToplam) % 10 + 10) % 10;
            if (rakamlar[9] != onuncuHane)
            {
                hataMesaji = "Geçersiz T.C. Kimlik Numarası (10. hane doğrulama kuralına uymuyor).";
                return false;
            }

            int ilkOnToplam = 0;
            for (int i = 0; i < 10; i++)
            {
                ilkOnToplam += rakamlar[i];
            }

            if (rakamlar[10] != ilkOnToplam % 10)
            {
                hataMesaji = "Geçersiz T.C. Kimlik Numarası (11. hane doğrulama kuralına uymuyor).";
                return false;
            }

            hataMesaji = string.Empty;
            return true;
        }

        /// <summary>
        /// Sefer kalkış zamanına göre iptal uygunluğunu, kesintiyi ve iade tutarını hesaplar.
        /// Geçmiş sefer iptal edilemez; 60 dakikadan az kalan seferde %25 kesinti uygulanır.
        /// </summary>
        public static IptalHesapSonucu IptalTutariHesapla(decimal odenenTutar, DateTime seferTarihSaat, DateTime islemZamani)
        {
            TimeSpan kalanSure = seferTarihSaat - islemZamani;
            Fiyat odenenFiyat = new Fiyat(odenenTutar);

            if (kalanSure.TotalSeconds <= 0)
            {
                return new IptalHesapSonucu
                {
                    IptalEdilebilirMi = false,
                    KesintiUygulandiMi = false,
                    KalanSure = kalanSure,
                    OdenenFiyat = odenenFiyat,
                    KesintiFiyat = new Fiyat(0),
                    IadeFiyat = new Fiyat(0),
                    Mesaj = $"Bu seferin kalkış zamanı geçmiş ({seferTarihSaat:dd.MM.yyyy HH:mm}). Geçmiş seferin bileti iptal edilemez."
                };
            }

            if (kalanSure.TotalMinutes < YakinSeferDakikaSiniri)
            {
                // Hafta 4'teki Fiyat operatörleri (* ve -) ile kesinti ve iade hesabı
                Fiyat kesintiFiyat = odenenFiyat * YakinSeferKesintiOrani;
                Fiyat iadeFiyat = odenenFiyat - kesintiFiyat;

                return new IptalHesapSonucu
                {
                    IptalEdilebilirMi = true,
                    KesintiUygulandiMi = true,
                    KalanSure = kalanSure,
                    OdenenFiyat = odenenFiyat,
                    KesintiFiyat = kesintiFiyat,
                    IadeFiyat = iadeFiyat,
                    Mesaj = $"Kalkışa 1 saatten az ({Math.Ceiling(kalanSure.TotalMinutes)} dk) kaldığı için %{(int)(YakinSeferKesintiOrani * 100)} kesinti uygulanır."
                };
            }

            return new IptalHesapSonucu
            {
                IptalEdilebilirMi = true,
                KesintiUygulandiMi = false,
                KalanSure = kalanSure,
                OdenenFiyat = odenenFiyat,
                KesintiFiyat = new Fiyat(0),
                IadeFiyat = odenenFiyat,
                Mesaj = "Kalkışa 1 saatten fazla süre bulunduğu için kesintisiz tam iade yapılır."
            };
        }
    }
}
