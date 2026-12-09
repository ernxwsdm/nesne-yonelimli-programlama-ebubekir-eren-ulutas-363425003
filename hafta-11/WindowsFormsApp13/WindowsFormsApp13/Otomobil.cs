using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp13
{
    internal class Otomobil : Arac
    {
        public int KapiSayisi { get; set; }
        public string YakitTuru { get; set; }
        public string VitesTuru { get; set; }

        public Otomobil(
            string marka,
            string model,
            string renk,
            int uretimYili,
            decimal gunlukUcret,
            int kapiSayisi,
            string yakitTuru,
            string vitesTuru)
            : base(marka, model, renk, uretimYili, gunlukUcret)
        {
            this.KapiSayisi = kapiSayisi;
            this.YakitTuru = yakitTuru;
            this.VitesTuru = vitesTuru;
        }

        public decimal KiralamaUcretiHesapla(int gun)
        {
            if (gun <= 0)
                throw new ArgumentException("Kiralama gün sayısı 1 veya daha büyük olmalıdır.");

            decimal tutar = this.GunlukUcret * gun;

            // Ekstra özellikler: Elektrikli araçta %5, 7 gün ve üzeri kiralamada %10 indirim
            if (string.Equals(this.YakitTuru, "Elektrik", StringComparison.OrdinalIgnoreCase))
            {
                tutar *= 0.95m;
            }

            if (gun >= 7)
            {
                tutar *= 0.90m;
            }

            return Math.Round(tutar, 2);
        }

        public override string AracBilgiGetir()
        {
            return $"{base.AracBilgiGetir()} | {this.KapiSayisi} Kapı | {this.YakitTuru} | {this.VitesTuru}";
        }
    }
}
