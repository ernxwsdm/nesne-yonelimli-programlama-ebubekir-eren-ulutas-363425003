using System;
using System.Collections.Generic;

namespace OtobusBiletSistemi.Models
{
    /// <summary>
    /// İndirim uygulanmayan standart bilet türü.
    /// </summary>
    public class TamBilet : Bilet
    {
        public TamBilet()
        {
        }

        public TamBilet(Yolcu yolcu, int seferID, int koltukNo, decimal temelFiyat, ICollection<int> doluKoltuklar = null)
            : base(yolcu, seferID, koltukNo, temelFiyat, doluKoltuklar)
        {
        }

        public override decimal FiyatHesapla()
        {
            return TemelFiyat;
        }

        public override string BiletBilgisiYaz()
        {
            return $"[Tam Bilet] {base.BiletBilgisiYaz()}";
        }
    }

    /// <summary>
    /// Taban fiyat üzerinden %20 indirim uygulayan öğrenci bileti.
    /// </summary>
    public class OgrenciBileti : Bilet
    {
        public OgrenciBileti()
        {
        }

        public OgrenciBileti(Yolcu yolcu, int seferID, int koltukNo, decimal temelFiyat, ICollection<int> doluKoltuklar = null)
            : base(yolcu, seferID, koltukNo, temelFiyat, doluKoltuklar)
        {
        }

        public override decimal FiyatHesapla()
        {
            return Math.Round(TemelFiyat * 0.80m, 2);
        }

        public override string BiletBilgisiYaz()
        {
            return $"[Öğrenci %20] {base.BiletBilgisiYaz()}";
        }
    }

    /// <summary>
    /// Taban fiyat üzerinden %30 indirim uygulayan yaşlı bileti.
    /// </summary>
    public class YasliBileti : Bilet
    {
        public YasliBileti()
        {
        }

        public YasliBileti(Yolcu yolcu, int seferID, int koltukNo, decimal temelFiyat, ICollection<int> doluKoltuklar = null)
            : base(yolcu, seferID, koltukNo, temelFiyat, doluKoltuklar)
        {
        }

        public override decimal FiyatHesapla()
        {
            return Math.Round(TemelFiyat * 0.70m, 2);
        }

        public override string BiletBilgisiYaz()
        {
            return $"[Yaşlı %30] {base.BiletBilgisiYaz()}";
        }
    }
}
