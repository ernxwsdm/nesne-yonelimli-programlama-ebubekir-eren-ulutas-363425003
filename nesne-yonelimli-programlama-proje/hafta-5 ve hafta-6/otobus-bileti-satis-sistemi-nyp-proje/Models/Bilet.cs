using System;
using System.Collections.Generic;

namespace OtobusBiletSistemi.Models
{
    /// <summary>
    /// Tüm bilet türleri için temel (taban) sınıf. Fiyat hesaplama ve bilet birleştirme davranışlarını tanımlar.
    /// </summary>
    public class Bilet
    {
        public int BiletID { get; set; }
        public int SeferID { get; set; }
        public Yolcu Yolcu { get; set; }
        public int KoltukNo { get; set; }
        public decimal TemelFiyat { get; set; }

        /// <summary>
        /// + operatörü ile birden fazla bilet birleştirildiğinde tüm koltuk numaralarını tutar.
        /// </summary>
        public List<int> BirlesikKoltuklar { get; private set; } = new List<int>();

        /// <summary>
        /// Birleştirilmiş biletlerin toplam tutarını saklar.
        /// </summary>
        public Fiyat BirlesikToplamFiyat { get; private set; }

        public Bilet()
        {
        }

        /// <summary>
        /// Yeni bir bilet oluşturur; verilen dolu koltuk listesinde koltuk varsa özel istisna fırlatır.
        /// </summary>
        /// <param name="yolcu">Biletin kesildiği yolcu nesnesi.</param>
        /// <param name="seferID">İlgili seferin kimlik numarası.</param>
        /// <param name="koltukNo">Seçilen koltuk numarası (1-40).</param>
        /// <param name="temelFiyat">Seferin indirimsiz taban fiyatı.</param>
        /// <param name="doluKoltuklar">Çift satışı engellemek için kontrol edilen dolu koltuk numaraları.</param>
        /// <exception cref="KoltukDoluException">Seçilen koltuk doluysa fırlatılır.</exception>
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

        /// <summary>
        /// Biletin ödenecek tutarını hesaplar. Alt sınıflar bu metodu ezerek (override) indirim uygular.
        /// </summary>
        public virtual decimal FiyatHesapla()
        {
            if (BirlesikToplamFiyat != null)
                return BirlesikToplamFiyat.Tutar;

            return TemelFiyat;
        }

        /// <summary>
        /// Hesaplanan bilet tutarını <see cref="Fiyat"/> nesnesi olarak döndürür.
        /// </summary>
        public Fiyat FiyatGetir()
        {
            return new Fiyat(FiyatHesapla());
        }

        /// <summary>
        /// Aynı yolcuya (T.C. eşleşen) ve aynı sefere ait iki bileti tek bir özet bilette birleştirir.
        /// </summary>
        /// <exception cref="InvalidOperationException">Farklı yolcu veya farklı sefer biletleri toplanmaya çalışılırsa fırlatılır.</exception>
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

        /// <summary>
        /// Biletin yolcu, koltuk ve tutar özetini okunabilir metin olarak döndürür.
        /// </summary>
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
