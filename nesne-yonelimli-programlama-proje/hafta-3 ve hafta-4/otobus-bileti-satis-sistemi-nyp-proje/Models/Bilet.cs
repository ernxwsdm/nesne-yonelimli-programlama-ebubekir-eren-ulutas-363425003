using System;
using System.Collections.Generic;

namespace OtobusBiletSistemi.Models
{
    public class Bilet
    {
        public int BiletID { get; set; }
        public int SeferID { get; set; }
        public Yolcu Yolcu { get; set; }
        public int KoltukNo { get; set; }
        public decimal TemelFiyat { get; set; }

        // Birden fazla bilet (+) operatörü ile birleştirildiğinde kullanılır
        public List<int> BirlesikKoltuklar { get; private set; } = new List<int>();
        public Fiyat BirlesikToplamFiyat { get; private set; }

        public Bilet()
        {
        }

        public Bilet(Yolcu yolcu, int seferID, int koltukNo, decimal temelFiyat, ICollection<int> doluKoltuklar = null)
        {
            if (doluKoltuklar != null && doluKoltuklar.Contains(koltukNo))
            {
                throw new KoltukDoluException(koltukNo);
            }

            Yolcu = yolcu;
            SeferID = seferID;
            KoltukNo = koltukNo;
            TemelFiyat = temelFiyat;
            BirlesikKoltuklar.Add(koltukNo);
        }

        public virtual decimal FiyatHesapla()
        {
            if (BirlesikToplamFiyat != null)
                return BirlesikToplamFiyat.Tutar;

            return TemelFiyat;
        }

        public Fiyat FiyatGetir()
        {
            return new Fiyat(FiyatHesapla());
        }

        // Aynı yolcunun birden fazla biletini birleştiren + operatörü
        public static Bilet operator +(Bilet b1, Bilet b2)
        {
            if (b1 == null) return b2;
            if (b2 == null) return b1;

            if (b1.Yolcu == null || b2.Yolcu == null || b1.Yolcu.TC != b2.Yolcu.TC)
            {
                throw new InvalidOperationException("Yalnızca aynı T.C. Kimlik Numarasına sahip yolcunun biletleri birleştirilebilir.");
            }

            if (b1.SeferID != b2.SeferID)
            {
                throw new InvalidOperationException("Yalnızca aynı sefere ait biletler birleştirilebilir.");
            }

            // Fiyat sınıfındaki + operatörünü kullanarak toplam tutarı hesapla
            Fiyat toplam = b1.FiyatGetir() + b2.FiyatGetir();

            Bilet birlesikBilet = new Bilet
            {
                Yolcu = b1.Yolcu,
                SeferID = b1.SeferID,
                KoltukNo = b1.KoltukNo,
                TemelFiyat = toplam.Tutar,
                BirlesikToplamFiyat = toplam
            };

            birlesikBilet.BirlesikKoltuklar.Clear();
            if (b1.BirlesikKoltuklar.Count > 0)
                birlesikBilet.BirlesikKoltuklar.AddRange(b1.BirlesikKoltuklar);
            else
                birlesikBilet.BirlesikKoltuklar.Add(b1.KoltukNo);

            if (b2.BirlesikKoltuklar.Count > 0)
                birlesikBilet.BirlesikKoltuklar.AddRange(b2.BirlesikKoltuklar);
            else
                birlesikBilet.BirlesikKoltuklar.Add(b2.KoltukNo);

            return birlesikBilet;
        }

        public virtual string BiletBilgisiYaz()
        {
            string yolcuAd = Yolcu != null ? Yolcu.AdSoyad : "Bilinmiyor";
            string koltukBilgisi = BirlesikKoltuklar.Count > 1
                ? string.Join(", ", BirlesikKoltuklar)
                : KoltukNo.ToString();

            return $"Yolcu: {yolcuAd} | Koltuk: {koltukBilgisi} | Tutar: {FiyatHesapla():0.00} ₺";
        }
    }
}
