using System;
using System.Collections.Generic;

namespace OtobusBiletSistemi.Models
{
    public class Fiyat : IEquatable<Fiyat>
    {
        public decimal Tutar { get; set; }
        public string ParaBirimi { get; set; }

        public Fiyat(decimal tutar, string paraBirimi = "₺")
        {
            Tutar = tutar < 0 ? 0 : tutar;
            ParaBirimi = paraBirimi;
        }

        // Toplu bilet satışlarını + operatörü kullanarak toplar
        public static Fiyat TopluTopla(IEnumerable<Fiyat> fiyatlar)
        {
            Fiyat toplam = new Fiyat(0);
            if (fiyatlar == null) return toplam;

            foreach (var f in fiyatlar)
            {
                if (f != null)
                    toplam = toplam + f;
            }
            return toplam;
        }

        // + Operatörü: İki fiyatı toplar
        public static Fiyat operator +(Fiyat f1, Fiyat f2)
        {
            decimal t1 = f1?.Tutar ?? 0;
            decimal t2 = f2?.Tutar ?? 0;
            return new Fiyat(t1 + t2, f1?.ParaBirimi ?? "₺");
        }

        // - Operatörü: İki fiyat arasındaki farkı alır (negatife düşmez)
        public static Fiyat operator -(Fiyat f1, Fiyat f2)
        {
            decimal t1 = f1?.Tutar ?? 0;
            decimal t2 = f2?.Tutar ?? 0;
            decimal sonuc = t1 - t2;
            return new Fiyat(sonuc < 0 ? 0 : sonuc, f1?.ParaBirimi ?? "₺");
        }

        // * Operatörü: Fiyatı belirli bir katsayı / adet / indirim oranıyla çarpar
        public static Fiyat operator *(Fiyat f, decimal carpan)
        {
            if (f == null) return new Fiyat(0);
            return new Fiyat(Math.Round(f.Tutar * carpan, 2), f.ParaBirimi);
        }

        public static Fiyat operator *(decimal carpan, Fiyat f)
        {
            return f * carpan;
        }

        // < Operatörü
        public static bool operator <(Fiyat f1, Fiyat f2)
        {
            if (ReferenceEquals(f1, null)) return !ReferenceEquals(f2, null);
            if (ReferenceEquals(f2, null)) return false;
            return f1.Tutar < f2.Tutar;
        }

        // > Operatörü
        public static bool operator >(Fiyat f1, Fiyat f2)
        {
            if (ReferenceEquals(f1, null)) return false;
            if (ReferenceEquals(f2, null)) return true;
            return f1.Tutar > f2.Tutar;
        }

        // == Operatörü
        public static bool operator ==(Fiyat f1, Fiyat f2)
        {
            if (ReferenceEquals(f1, f2)) return true;
            if (ReferenceEquals(f1, null) || ReferenceEquals(f2, null)) return false;
            return f1.Tutar == f2.Tutar && f1.ParaBirimi == f2.ParaBirimi;
        }

        // != Operatörü
        public static bool operator !=(Fiyat f1, Fiyat f2)
        {
            return !(f1 == f2);
        }

        public bool Equals(Fiyat other)
        {
            if (ReferenceEquals(other, null)) return false;
            return Tutar == other.Tutar && ParaBirimi == other.ParaBirimi;
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as Fiyat);
        }

        public override int GetHashCode()
        {
            return Tutar.GetHashCode() ^ (ParaBirimi?.GetHashCode() ?? 0);
        }

        public override string ToString()
        {
            return $"{Tutar:0.00} {ParaBirimi}";
        }
    }
}
