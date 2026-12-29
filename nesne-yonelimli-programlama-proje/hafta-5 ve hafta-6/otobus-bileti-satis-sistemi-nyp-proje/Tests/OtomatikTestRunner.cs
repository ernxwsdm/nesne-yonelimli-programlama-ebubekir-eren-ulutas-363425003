using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using OtobusBiletSistemi.DataAccess;
using OtobusBiletSistemi.Models;

namespace otobus_bileti_satis_sistemi_nyp_proje.Tests
{
    public class TestSonuc
    {
        public string Kod { get; set; }
        public string Kategori { get; set; }
        public string TestAdi { get; set; }
        public bool GectiMi { get; set; }
        public long SureMs { get; set; }
        public string Detay { get; set; }
    }

    public static class OtomatikTestRunner
    {
        public static string RaporDosyaYolu
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "test_sonuclari.txt"); }
        }

        public static List<TestSonuc> TumTestleriCalistir()
        {
            List<TestSonuc> sonuclar = new List<TestSonuc>();
            List<int> testSeferIds = new List<int>();
            List<int> testYolcuIds = new List<int>();

            int testSeferId = 0;
            int testYolcuId = 0;
            int testKoltukId = 0;
            int testBiletId = 0;
            DateTime testSeferTarihi = DateTime.Now.Date.AddDays(3).AddHours(14).AddMinutes(30);
            string testKalkis = "TEST_KALKIS_OTO";
            string testVaris = "TEST_VARIS_OTO";
            const string gecerliTc1 = "10000000146";
            const string gecerliTc2 = "12345678950";

            try
            {
                // T01 - Açılış ve DB bağlantısı
                sonuclar.Add(TestCalistir("T01", "Açılış / DB", "Veritabanı hazırlama ve temel tabloların okunması", () =>
                {
                    VeriTabani.VeritabaniHazirla();
                    int otobusSayisi = Convert.ToInt32(VeriTabani.TekDegerGetir("SELECT COUNT(*) FROM Otobusler"));
                    int seferSayisi = Convert.ToInt32(VeriTabani.TekDegerGetir("SELECT COUNT(*) FROM Seferler"));
                    AssertDogru(otobusSayisi >= 1, "Otobusler tablosunda en az 1 kayıt olmalı.");
                    return $"Bağlantı OK (Otobüs: {otobusSayisi}, Sefer: {seferSayisi})";
                }));

                // T02 - Sefer ekleme + 40 boş koltuk
                sonuclar.Add(TestCalistir("T02", "Sefer CRUD", "Yeni test seferi ekleme ve 40 boş koltuk oluşturma", () =>
                {
                    object otobusObj = VeriTabani.TekDegerGetir("SELECT TOP 1 OtobusID FROM Otobusler ORDER BY OtobusID ASC");
                    AssertDogru(otobusObj != null && otobusObj != DBNull.Value, "Test için otobüs kaydı bulunamadı.");
                    int otobusId = Convert.ToInt32(otobusObj);

                    object seferObj = VeriTabani.TekDegerGetir(
                        @"INSERT INTO Seferler (OtobusID, KalkisYeri, VarisYeri, TarihSaat, TabanFiyat)
                          VALUES (@otobusId, @kalkis, @varis, @tarih, @fiyat);
                          SELECT SCOPE_IDENTITY();",
                        new SqlParameter("@otobusId", otobusId),
                        new SqlParameter("@kalkis", testKalkis),
                        new SqlParameter("@varis", testVaris),
                        new SqlParameter("@tarih", testSeferTarihi),
                        new SqlParameter("@fiyat", 500m)
                    );
                    testSeferId = Convert.ToInt32(seferObj);
                    testSeferIds.Add(testSeferId);

                    VeriTabani.SorguCalistir(
                        @"DECLARE @i INT = 1;
                          WHILE @i <= 40
                          BEGIN
                              INSERT INTO Koltuklar (SeferID, KoltukNo, DoluMu) VALUES (@seferId, @i, 0);
                              SET @i = @i + 1;
                          END",
                        new SqlParameter("@seferId", testSeferId)
                    );

                    int bosSayisi = Convert.ToInt32(VeriTabani.TekDegerGetir(
                        "SELECT COUNT(*) FROM Koltuklar WHERE SeferID = @seferId AND DoluMu = 0",
                        new SqlParameter("@seferId", testSeferId)));
                    AssertEsit(40, bosSayisi, "Boş koltuk sayısı");
                    return $"SeferID={testSeferId} oluşturuldu (40/40 boş koltuk)";
                }));

                // T03 - Sefer güncelleme
                sonuclar.Add(TestCalistir("T03", "Sefer CRUD", "Sefer taban fiyatını güncelleme (500 → 650 ₺)", () =>
                {
                    TestSeferiHazirMi(testSeferId);
                    VeriTabani.SorguCalistir(
                        "UPDATE Seferler SET TabanFiyat = @fiyat WHERE SeferID = @seferId",
                        new SqlParameter("@fiyat", 650m),
                        new SqlParameter("@seferId", testSeferId)
                    );
                    decimal guncelFiyat = Convert.ToDecimal(VeriTabani.TekDegerGetir(
                        "SELECT TabanFiyat FROM Seferler WHERE SeferID = @seferId",
                        new SqlParameter("@seferId", testSeferId)));
                    AssertEsit(650m, guncelFiyat, "Güncellenen fiyat");
                    return $"Taban fiyat {guncelFiyat:0.00} ₺ olarak doğrulandı";
                }));

                // T04 - Güzergâh ve tarih filtreleme
                sonuclar.Add(TestCalistir("T04", "Arama / Filtre", "Parametreli güzergâh ve tarih filtresi (eşleşen + boş)", () =>
                {
                    TestSeferiHazirMi(testSeferId);
                    DataTable dtEslesen = VeriTabani.VeriGetir(
                        @"SELECT SeferID FROM Seferler
                          WHERE KalkisYeri LIKE '%' + @kalkis + '%'
                            AND VarisYeri LIKE '%' + @varis + '%'
                            AND CAST(TarihSaat AS DATE) = @tarih",
                        new SqlParameter("@kalkis", testKalkis),
                        new SqlParameter("@varis", testVaris),
                        new SqlParameter("@tarih", SqlDbType.Date) { Value = testSeferTarihi.Date }
                    );
                    AssertEsit(1, dtEslesen.Rows.Count, "Eşleşen sefer sayısı");

                    DataTable dtBos = VeriTabani.VeriGetir(
                        "SELECT SeferID FROM Seferler WHERE KalkisYeri LIKE '%' + @kalkis + '%'",
                        new SqlParameter("@kalkis", "OLMAYAN_SEHIR_XYZ_999")
                    );
                    AssertEsit(0, dtBos.Rows.Count, "Olmayan şehir sonucu");
                    return "Eşleşen: 1 satır, olmayan şehir: 0 satır";
                }));

                // T05 - Polimorfik bilet fiyat hesabı
                sonuclar.Add(TestCalistir("T05", "İndirimli Bilet", "Tam, Öğrenci (%20) ve Yaşlı (%30) FiyatHesapla()", () =>
                {
                    Yolcu y = new Yolcu("Test Yolcu", gecerliTc1, "5550000000", "Tam");
                    Bilet tam = new TamBilet(y, 1, 1, 650m);
                    Bilet ogrenci = new OgrenciBileti(y, 1, 2, 650m);
                    Bilet yasli = new YasliBileti(y, 1, 3, 650m);

                    AssertEsit(650m, tam.FiyatHesapla(), "TamBilet");
                    AssertEsit(520m, ogrenci.FiyatHesapla(), "OgrenciBileti");
                    AssertEsit(455m, yasli.FiyatHesapla(), "YasliBileti");
                    AssertDogru(ogrenci.BiletBilgisiYaz().Contains("%20"), "BiletBilgisiYaz öğrenci etiketi");
                    AssertDogru(yasli.BiletBilgisiYaz().Contains("%30"), "BiletBilgisiYaz yaşlı etiketi");
                    return "Tam: 650,00 ₺ | Öğrenci: 520,00 ₺ | Yaşlı: 455,00 ₺";
                }));

                // T06 - KoltukDoluException fırlatma
                sonuclar.Add(TestCalistir("T06", "Dolu Koltuk", "Bilet kurucusunda KoltukDoluException fırlatma", () =>
                {
                    Yolcu y = new Yolcu("Test Yolcu", gecerliTc1);
                    HashSet<int> dolu = new HashSet<int> { 15 };
                    AssertFirlatir<KoltukDoluException>(() =>
                    {
                        new TamBilet(y, 1, 15, 650m, dolu);
                    }, "Dolu 15 nolu koltukta KoltukDoluException bekleniyordu");
                    return "KoltukDoluException beklendiği gibi fırlatıldı";
                }));

                // T07 - Geçersiz TC (eksik hane / harf)
                sonuclar.Add(TestCalistir("T07", "Doğrulama / TC", "Eksik hane ve harf içeren T.C. reddi", () =>
                {
                    string hata1, hata2;
                    AssertDogru(!Dogrulama.TcKimlikGecerliMi("12345", out hata1), "12345 reddedilmeli");
                    AssertDogru(!Dogrulama.TcKimlikGecerliMi("12345A78950", out hata2), "12345A78950 reddedilmeli");
                    return $"Reddedildi ({hata1} / {hata2})";
                }));

                // T08 - Geçersiz TC (0 ile başlama / kontrol hanesi / boş)
                sonuclar.Add(TestCalistir("T08", "Doğrulama / TC", "Boş, 0 ile başlayan ve hatalı algoritmalı T.C. reddi", () =>
                {
                    string h1, h2, h3;
                    AssertDogru(!Dogrulama.TcKimlikGecerliMi("", out h1), "Boş T.C. reddedilmeli");
                    AssertDogru(!Dogrulama.TcKimlikGecerliMi("01234567890", out h2), "0 ile başlayan T.C. reddedilmeli");
                    AssertDogru(!Dogrulama.TcKimlikGecerliMi("11111111111", out h3), "11111111111 reddedilmeli");
                    return "3 geçersiz girdi de reddedildi";
                }));

                // T09 - Geçerli TC doğrulaması
                sonuclar.Add(TestCalistir("T09", "Doğrulama / TC", "Algoritmaya uyan geçerli T.C. kabulü", () =>
                {
                    string h1, h2;
                    AssertDogru(Dogrulama.TcKimlikGecerliMi(gecerliTc1, out h1), gecerliTc1 + " kabul edilmeli");
                    AssertDogru(Dogrulama.TcKimlikGecerliMi(gecerliTc2, out h2), gecerliTc2 + " kabul edilmeli");
                    return $"{gecerliTc1} ve {gecerliTc2} doğrulandı";
                }));

                // T10 - Bilet satışı ve canlı doluluk artışı
                sonuclar.Add(TestCalistir("T10", "Satış & Doluluk", "Öğrenci bileti satışı ve Doluluk (%) = 2,5 hesabı", () =>
                {
                    TestSeferiHazirMi(testSeferId);
                    Yolcu y = new Yolcu("TEST_YOLCU_OTO", gecerliTc1, "5551112233", "Ogrenci");
                    Bilet b = new OgrenciBileti(y, testSeferId, 10, 650m);
                    decimal tutar = b.FiyatHesapla();

                    testYolcuId = Convert.ToInt32(VeriTabani.TekDegerGetir(
                        @"INSERT INTO Yolcular (AdSoyad, TC, Telefon, YolcuTuru)
                          VALUES (@adSoyad, @tc, @telefon, @yolcuTuru);
                          SELECT SCOPE_IDENTITY();",
                        new SqlParameter("@adSoyad", y.AdSoyad),
                        new SqlParameter("@tc", y.TC),
                        new SqlParameter("@telefon", y.Telefon),
                        new SqlParameter("@yolcuTuru", y.YolcuTuru)
                    ));
                    testYolcuIds.Add(testYolcuId);

                    testKoltukId = Convert.ToInt32(VeriTabani.TekDegerGetir(
                        "SELECT KoltukID FROM Koltuklar WHERE SeferID = @seferId AND KoltukNo = @koltukNo",
                        new SqlParameter("@seferId", testSeferId),
                        new SqlParameter("@koltukNo", 10)
                    ));

                    VeriTabani.SorguCalistir(
                        "UPDATE Koltuklar SET DoluMu = 1 WHERE KoltukID = @koltukId",
                        new SqlParameter("@koltukId", testKoltukId)
                    );

                    testBiletId = Convert.ToInt32(VeriTabani.TekDegerGetir(
                        @"INSERT INTO Biletler (SeferID, YolcuID, KoltukID, BiletTuru, OdenenTutar, IptalMi)
                          VALUES (@seferId, @yolcuId, @koltukId, @biletTuru, @odenenTutar, 0);
                          SELECT SCOPE_IDENTITY();",
                        new SqlParameter("@seferId", testSeferId),
                        new SqlParameter("@yolcuId", testYolcuId),
                        new SqlParameter("@koltukId", testKoltukId),
                        new SqlParameter("@biletTuru", "Ogrenci"),
                        new SqlParameter("@odenenTutar", tutar)
                    ));

                    decimal doluluk = Convert.ToDecimal(VeriTabani.TekDegerGetir(
                        @"SELECT CAST(
                            (SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = @seferId AND k.DoluMu = 1) * 100.0 /
                            NULLIF((SELECT COUNT(*) FROM Koltuklar k WHERE k.SeferID = @seferId), 0)
                          AS DECIMAL(5,1))",
                        new SqlParameter("@seferId", testSeferId)
                    ));

                    AssertEsit(2.5m, doluluk, "Satış sonrası Doluluk (%)");
                    return $"Koltuk 10 satıldı ({tutar:0.00} ₺), Doluluk: %{doluluk:0.0}";
                }));

                // T11 - DB dolu koltuk listesiyle çift satış engeli
                sonuclar.Add(TestCalistir("T11", "Dolu Koltuk", "DB üzerinden aynı koltuğa ikinci bilet satışının engellenmesi", () =>
                {
                    TestSeferiHazirMi(testSeferId);
                    AssertDogru(testBiletId > 0, "Ön koşul başarısız: T10 bileti oluşturulmadı.");

                    DataTable dt = VeriTabani.VeriGetir(
                        "SELECT KoltukNo FROM Koltuklar WHERE SeferID = @seferId AND DoluMu = 1",
                        new SqlParameter("@seferId", testSeferId)
                    );
                    HashSet<int> dolu = new HashSet<int>();
                    foreach (DataRow row in dt.Rows)
                        dolu.Add(Convert.ToInt32(row["KoltukNo"]));

                    Yolcu y2 = new Yolcu("TEST_IKINCI", gecerliTc2);
                    AssertFirlatir<KoltukDoluException>(() =>
                    {
                        new TamBilet(y2, testSeferId, 10, 650m, dolu);
                    }, "Satılan 10 nolu koltukta KoltukDoluException bekleniyordu");
                    return "DB dolu listesi {10} ile çift satış engellendi";
                }));

                // T12 - Fiyat operatörleri
                sonuclar.Add(TestCalistir("T12", "Operatörler", "Fiyat +, -, * operatörleri ve TopluTopla()", () =>
                {
                    Fiyat top = new Fiyat(520m) + new Fiyat(520m);
                    Fiyat kesinti = new Fiyat(500m) * 0.25m;
                    Fiyat iade = new Fiyat(500m) - kesinti;
                    Fiyat toplu = Fiyat.TopluTopla(new List<Fiyat> { new Fiyat(650m), new Fiyat(520m), new Fiyat(455m) });

                    AssertEsit(1040m, top.Tutar, "Fiyat + Fiyat");
                    AssertEsit(125m, kesinti.Tutar, "Fiyat * oran");
                    AssertEsit(375m, iade.Tutar, "Fiyat - Fiyat");
                    AssertEsit(1625m, toplu.Tutar, "Fiyat.TopluTopla");
                    return "520+520=1040 | 500*0.25=125 | 500-125=375 | Toplu=1625";
                }));

                // T13 - Bilet + Bilet birleştirme
                sonuclar.Add(TestCalistir("T13", "Operatörler", "Bilet + Bilet (aynı yolcu ve aynı sefer birleştirme)", () =>
                {
                    Yolcu y = new Yolcu("Aynı Yolcu", gecerliTc1);
                    Bilet b1 = new OgrenciBileti(y, 7, 10, 650m);
                    Bilet b2 = new OgrenciBileti(y, 7, 11, 650m);
                    Bilet birlesik = b1 + b2;

                    AssertEsit(1040m, birlesik.FiyatHesapla(), "Birleşik toplam tutar");
                    AssertEsit(2, birlesik.BirlesikKoltuklar.Count, "Birleşik koltuk sayısı");
                    AssertDogru(birlesik.BirlesikKoltuklar.Contains(10) && birlesik.BirlesikKoltuklar.Contains(11), "Koltuk 10 ve 11 listede olmalı");
                    return birlesik.BiletBilgisiYaz();
                }));

                // T14 - Bilet + Bilet kural ihlali
                sonuclar.Add(TestCalistir("T14", "Operatörler", "Bilet + Bilet farklı TC ve farklı sefer reddi", () =>
                {
                    Yolcu y1 = new Yolcu("Yolcu 1", gecerliTc1);
                    Yolcu y2 = new Yolcu("Yolcu 2", gecerliTc2);

                    AssertFirlatir<InvalidOperationException>(() =>
                    {
                        Bilet x = new TamBilet(y1, 7, 1, 500m) + new TamBilet(y2, 7, 2, 500m);
                    }, "Farklı T.C. biletleri toplanamamalı");

                    AssertFirlatir<InvalidOperationException>(() =>
                    {
                        Bilet x = new TamBilet(y1, 7, 1, 500m) + new TamBilet(y1, 8, 2, 500m);
                    }, "Farklı sefer biletleri toplanamamalı");
                    return "Her iki geçersiz birleştirme de InvalidOperationException fırlattı";
                }));

                // T15 - İptal hesabı (> 1 saat, kesintisiz)
                sonuclar.Add(TestCalistir("T15", "Bilet İptal", "Kalkışa 1 saatten fazla kalan bilette tam iade", () =>
                {
                    DateTime simdi = DateTime.Now;
                    IptalHesapSonucu sonuc = Dogrulama.IptalTutariHesapla(520m, simdi.AddDays(2), simdi);
                    AssertDogru(sonuc.IptalEdilebilirMi, "İptal edilebilir olmalı");
                    AssertDogru(!sonuc.KesintiUygulandiMi, "Kesinti olmamalı");
                    AssertEsit(0m, sonuc.KesintiFiyat.Tutar, "Kesinti tutarı");
                    AssertEsit(520m, sonuc.IadeFiyat.Tutar, "İade tutarı");
                    return $"Kesinti: {sonuc.KesintiFiyat} | İade: {sonuc.IadeFiyat}";
                }));

                // T16 - İptal hesabı (< 1 saat, %25 kesinti)
                sonuclar.Add(TestCalistir("T16", "Bilet İptal", "Kalkışa 1 saatten az kalan bilette %25 kesinti", () =>
                {
                    DateTime simdi = DateTime.Now;
                    IptalHesapSonucu sonuc = Dogrulama.IptalTutariHesapla(500m, simdi.AddMinutes(30), simdi);
                    AssertDogru(sonuc.IptalEdilebilirMi, "İptal edilebilir olmalı");
                    AssertDogru(sonuc.KesintiUygulandiMi, "Kesinti uygulanmalı");
                    AssertEsit(125m, sonuc.KesintiFiyat.Tutar, "Kesinti tutarı");
                    AssertEsit(375m, sonuc.IadeFiyat.Tutar, "İade tutarı");
                    return $"Ödenen: 500,00 ₺ | Kesinti: {sonuc.KesintiFiyat} | İade: {sonuc.IadeFiyat}";
                }));

                // T17 - Geçmiş sefer iptal engeli
                sonuclar.Add(TestCalistir("T17", "Bilet İptal", "Geçmiş tarihli seferin bilet iptalinin engellenmesi", () =>
                {
                    DateTime simdi = DateTime.Now;
                    IptalHesapSonucu sonuc = Dogrulama.IptalTutariHesapla(500m, simdi.AddMinutes(-10), simdi);
                    AssertDogru(!sonuc.IptalEdilebilirMi, "Geçmiş sefer iptal edilememeli");
                    AssertEsit(0m, sonuc.IadeFiyat.Tutar, "İade tutarı 0 olmalı");
                    return "Geçmiş sefer iptali reddedildi";
                }));

                // T18 - SQL Transaction ile iptal ve koltuk boşaltma
                sonuclar.Add(TestCalistir("T18", "Transaction / İptal", "Transaction ile bilet iptali ve doluluğun %0,0'a dönmesi", () =>
                {
                    TestSeferiHazirMi(testSeferId);
                    AssertDogru(testBiletId > 0 && testKoltukId > 0, "Ön koşul başarısız: T10 bileti yok.");

                    string iptalSorgusu = @"
                        BEGIN TRY
                            BEGIN TRANSACTION;
                            UPDATE Biletler SET IptalMi = 1 WHERE BiletID = @biletId AND IptalMi = 0;
                            UPDATE Koltuklar SET DoluMu = 0 WHERE KoltukID = @koltukId;
                            COMMIT TRANSACTION;
                        END TRY
                        BEGIN CATCH
                            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                            THROW;
                        END CATCH";

                    VeriTabani.SorguCalistir(
                        iptalSorgusu,
                        new SqlParameter("@biletId", testBiletId),
                        new SqlParameter("@koltukId", testKoltukId)
                    );

                    bool iptalMi = Convert.ToBoolean(VeriTabani.TekDegerGetir(
                        "SELECT IptalMi FROM Biletler WHERE BiletID = @biletId",
                        new SqlParameter("@biletId", testBiletId)));
                    bool doluMu = Convert.ToBoolean(VeriTabani.TekDegerGetir(
                        "SELECT DoluMu FROM Koltuklar WHERE KoltukID = @koltukId",
                        new SqlParameter("@koltukId", testKoltukId)));

                    AssertDogru(iptalMi, "Bilet IptalMi = 1 olmalı");
                    AssertDogru(!doluMu, "Koltuk DoluMu = 0 olmalı");
                    return $"BiletID={testBiletId} iptal, Koltuk 10 tekrar boş (%0,0)";
                }));

                // T19 - IDisposable logger testi (dosya yedeklenir ve geri yüklenir)
                sonuclar.Add(TestCalistir("T19", "IDisposable / Log", "BiletIptalLogger yazma ve Dispose sonrası koruma", () =>
                {
                    string logYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "iptal_loglari.txt");
                    bool dosyaVardi = File.Exists(logYolu);
                    byte[] eskiBaytlar = dosyaVardi ? File.ReadAllBytes(logYolu) : null;

                    try
                    {
                        string belirtec = "OTO_TEST_" + Guid.NewGuid().ToString("N").Substring(0, 8);
                        BiletIptalLogger loggerRef;
                        using (loggerRef = new BiletIptalLogger())
                        {
                            logYolu = loggerRef.LogDosyaYolu;
                            loggerRef.IptalLoguYaz(99999, belirtec, gecerliTc1, "Test → Test", 10, 500m, 125m, "Otomatik test");
                        }

                        string icerik = File.ReadAllText(logYolu, Encoding.UTF8);
                        AssertDogru(icerik.Contains(belirtec), "Log dosyasında test satırı bulunamadı");
                        AssertDogru(icerik.Contains("Kesinti: 125,00"), "Log satırında kesinti tutarı bulunamadı");

                        AssertFirlatir<ObjectDisposedException>(() =>
                        {
                            loggerRef.IptalLoguYaz(99999, belirtec, gecerliTc1, "Test → Test", 10, 500m);
                        }, "Dispose sonrası ObjectDisposedException bekleniyordu");

                        return "Dosyaya yazıldı, Dispose sonrası ObjectDisposedException yakalandı (dosya geri yüklendi)";
                    }
                    finally
                    {
                        if (dosyaVardi && eskiBaytlar != null)
                            File.WriteAllBytes(logYolu, eskiBaytlar);
                        else if (!dosyaVardi && File.Exists(logYolu))
                            File.Delete(logYolu);
                    }
                }));

                // T20 - Rapor sorgusu ve SqlException yakalama
                sonuclar.Add(TestCalistir("T20", "Rapor & Hata", "Sefer net gelir raporu (iptal hariç) ve SqlException testi", () =>
                {
                    TestSeferiHazirMi(testSeferId);

                    // 1 aktif TamBilet (650 ₺) ekle -> T18'den 1 iptal (520 ₺) zaten var
                    int ikinciKoltukId = Convert.ToInt32(VeriTabani.TekDegerGetir(
                        "SELECT KoltukID FROM Koltuklar WHERE SeferID = @seferId AND KoltukNo = 11",
                        new SqlParameter("@seferId", testSeferId)));

                    VeriTabani.SorguCalistir(
                        "UPDATE Koltuklar SET DoluMu = 1 WHERE KoltukID = @koltukId",
                        new SqlParameter("@koltukId", ikinciKoltukId));

                    VeriTabani.SorguCalistir(
                        @"INSERT INTO Biletler (SeferID, YolcuID, KoltukID, BiletTuru, OdenenTutar, IptalMi)
                          VALUES (@seferId, @yolcuId, @koltukId, 'Tam', 650, 0)",
                        new SqlParameter("@seferId", testSeferId),
                        new SqlParameter("@yolcuId", testYolcuId),
                        new SqlParameter("@koltukId", ikinciKoltukId));

                    DataTable dtRapor = VeriTabani.VeriGetir(
                        @"SELECT
                            (SELECT COUNT(*) FROM Biletler b WHERE b.SeferID = s.SeferID AND b.IptalMi = 0) AS Aktif,
                            (SELECT COUNT(*) FROM Biletler b WHERE b.SeferID = s.SeferID AND b.IptalMi = 1) AS Iptal,
                            ISNULL((SELECT SUM(b.OdenenTutar) FROM Biletler b WHERE b.SeferID = s.SeferID AND b.IptalMi = 0), 0) AS NetGelir
                          FROM Seferler s
                          WHERE s.SeferID = @seferId",
                        new SqlParameter("@seferId", testSeferId));

                    AssertEsit(1, dtRapor.Rows.Count, "Rapor satır sayısı");
                    AssertEsit(1, Convert.ToInt32(dtRapor.Rows[0]["Aktif"]), "Aktif bilet");
                    AssertEsit(1, Convert.ToInt32(dtRapor.Rows[0]["Iptal"]), "İptal bilet");
                    AssertEsit(650m, Convert.ToDecimal(dtRapor.Rows[0]["NetGelir"]), "Net gelir (iptal hariç)");

                    AssertFirlatir<SqlException>(() =>
                    {
                        VeriTabani.VeriGetir("SELECT * FROM OLMAYAN_TABLO_OTO_TEST_999");
                    }, "Olmayan tabloda SqlException bekleniyordu");

                    AssertDogru(HataYoneticisi.HataLogDosyaYolu.EndsWith("hata_loglari.txt"), "Hata log yolu geçerli olmalı");
                    return "Aktif: 1, İptal: 1, Net Gelir: 650,00 ₺ | SqlException yakalandı";
                }));
            }
            finally
            {
                // Tüm geçici test verilerini yabancı anahtar sırasına göre temizle
                foreach (int sid in testSeferIds)
                {
                    try
                    {
                        VeriTabani.SorguCalistir("DELETE FROM Biletler WHERE SeferID = @id", new SqlParameter("@id", sid));
                        VeriTabani.SorguCalistir("DELETE FROM Koltuklar WHERE SeferID = @id", new SqlParameter("@id", sid));
                        VeriTabani.SorguCalistir("DELETE FROM Seferler WHERE SeferID = @id", new SqlParameter("@id", sid));
                    }
                    catch { }
                }

                foreach (int yid in testYolcuIds)
                {
                    try
                    {
                        VeriTabani.SorguCalistir("DELETE FROM Yolcular WHERE YolcuID = @id", new SqlParameter("@id", yid));
                    }
                    catch { }
                }
            }

            RaporuDosyayaYaz(sonuclar);
            return sonuclar;
        }

        public static void TestPenceresiniAc(IWin32Window sahip = null)
        {
            using (Form frm = new Form())
            {
                frm.Text = "Otomatik Test Senaryosu (20 Test)";
                frm.ClientSize = new Size(1120, 580);
                frm.MinimumSize = new Size(920, 440);
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.BackColor = Color.White;
                frm.Font = new Font("Segoe UI", 9.5F);

                Panel pnlUst = new Panel
                {
                    BackColor = Color.FromArgb(30, 41, 59),
                    Dock = DockStyle.Top,
                    Height = 62
                };

                Label lblBaslik = new Label
                {
                    Text = "Otomatik Test Çalıştırıcı (T01 – T20)",
                    Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                    ForeColor = Color.White,
                    AutoSize = true,
                    Location = new Point(18, 9)
                };

                Label lblAlt = new Label
                {
                    Text = "Test verileri işlem sonunda otomatik temizlenir; sonuçlar test_sonuclari.txt dosyasına kaydedilir.",
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(203, 213, 225),
                    AutoSize = true,
                    Location = new Point(18, 36)
                };

                pnlUst.Controls.Add(lblBaslik);
                pnlUst.Controls.Add(lblAlt);

                Panel pnlAlt = new Panel
                {
                    BackColor = Color.FromArgb(241, 245, 249),
                    Dock = DockStyle.Bottom,
                    Height = 82
                };

                Label lblOzet = new Label
                {
                    Text = "Testler çalıştırılıyor...",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    AutoSize = true,
                    Location = new Point(18, 10)
                };

                Button btnTekrar = new Button
                {
                    Text = "Tekrar Çalıştır",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    BackColor = Color.FromArgb(15, 118, 110),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(18, 40),
                    Size = new Size(165, 34),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                    Cursor = Cursors.Hand
                };
                btnTekrar.FlatAppearance.BorderSize = 0;

                Button btnRaporAc = new Button
                {
                    Text = "Raporu Aç (.txt)",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    BackColor = Color.FromArgb(71, 85, 105),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(193, 40),
                    Size = new Size(175, 34),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                    Cursor = Cursors.Hand
                };
                btnRaporAc.FlatAppearance.BorderSize = 0;

                Button btnKapat = new Button
                {
                    Text = "Kapat",
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    BackColor = Color.FromArgb(30, 41, 59),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Location = new Point(962, 40),
                    Size = new Size(140, 34),
                    Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                    Cursor = Cursors.Hand
                };
                btnKapat.FlatAppearance.BorderSize = 0;
                btnKapat.Click += (s, e) => frm.Close();

                pnlAlt.Controls.Add(lblOzet);
                pnlAlt.Controls.Add(btnTekrar);
                pnlAlt.Controls.Add(btnRaporAc);
                pnlAlt.Controls.Add(btnKapat);

                DataGridView dgv = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    ReadOnly = true,
                    RowHeadersVisible = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                    GridColor = Color.FromArgb(226, 232, 240),
                    EnableHeadersVisualStyles = false,
                    ColumnHeadersHeight = 36,
                    ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                    Font = new Font("Segoe UI", 9F)
                };
                dgv.RowTemplate.Height = 28;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(51, 65, 85);
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(59, 130, 246);
                dgv.DefaultCellStyle.SelectionForeColor = Color.White;

                dgv.DataBindingComplete += (s, e) =>
                {
                    if (dgv.Columns["No"] != null)
                    {
                        dgv.Columns["No"].FillWeight = 48;
                        dgv.Columns["No"].SortMode = DataGridViewColumnSortMode.NotSortable;
                        dgv.Columns["No"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgv.Columns["No"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (dgv.Columns["Kategori"] != null)
                        dgv.Columns["Kategori"].FillWeight = 115;
                    if (dgv.Columns["Test Adı"] != null)
                        dgv.Columns["Test Adı"].FillWeight = 260;
                    if (dgv.Columns["Durum"] != null)
                    {
                        dgv.Columns["Durum"].FillWeight = 72;
                        dgv.Columns["Durum"].SortMode = DataGridViewColumnSortMode.NotSortable;
                        dgv.Columns["Durum"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgv.Columns["Durum"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (dgv.Columns["Süre (ms)"] != null)
                    {
                        dgv.Columns["Süre (ms)"].FillWeight = 72;
                        dgv.Columns["Süre (ms)"].SortMode = DataGridViewColumnSortMode.NotSortable;
                        dgv.Columns["Süre (ms)"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgv.Columns["Süre (ms)"].DefaultCellStyle.Padding = new Padding(0, 0, 12, 0);
                        dgv.Columns["Süre (ms)"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dgv.Columns["Süre (ms)"].HeaderCell.Style.Padding = new Padding(0, 0, 12, 0);
                    }
                    if (dgv.Columns["Detay"] != null)
                    {
                        dgv.Columns["Detay"].FillWeight = 280;
                        dgv.Columns["Detay"].DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
                        dgv.Columns["Detay"].HeaderCell.Style.Padding = new Padding(8, 0, 0, 0);
                    }

                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        string durum = Convert.ToString(row.Cells["Durum"].Value);
                        if (durum == "GEÇTİ")
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244);
                            row.Cells["Durum"].Style.ForeColor = Color.FromArgb(21, 128, 61);
                            row.Cells["Durum"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        }
                        else
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                            row.Cells["Durum"].Style.ForeColor = Color.FromArgb(185, 28, 28);
                            row.Cells["Durum"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                        }
                    }
                };

                Action calistirVeGoster = () =>
                {
                    Cursor.Current = Cursors.WaitCursor;
                    try
                    {
                        List<TestSonuc> sonuclar = TumTestleriCalistir();
                        DataTable dt = new DataTable();
                        dt.Columns.Add("No", typeof(string));
                        dt.Columns.Add("Kategori", typeof(string));
                        dt.Columns.Add("Test Adı", typeof(string));
                        dt.Columns.Add("Durum", typeof(string));
                        dt.Columns.Add("Süre (ms)", typeof(long));
                        dt.Columns.Add("Detay", typeof(string));

                        int gecti = 0;
                        long toplamMs = 0;
                        foreach (TestSonuc s in sonuclar)
                        {
                            if (s.GectiMi) gecti++;
                            toplamMs += s.SureMs;
                            dt.Rows.Add(s.Kod, s.Kategori, s.TestAdi, s.GectiMi ? "GEÇTİ" : "KALDI", s.SureMs, s.Detay);
                        }

                        dgv.DataSource = dt;
                        int kaldi = sonuclar.Count - gecti;
                        lblOzet.Text = $"Sonuç: {gecti}/{sonuclar.Count} GEÇTİ   |   Kalan: {kaldi}   |   Toplam Süre: {toplamMs} ms   |   Rapor: test_sonuclari.txt";
                        lblOzet.ForeColor = kaldi == 0 ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28);
                    }
                    finally
                    {
                        Cursor.Current = Cursors.Default;
                    }
                };

                btnTekrar.Click += (s, e) => calistirVeGoster();
                btnRaporAc.Click += (s, e) =>
                {
                    try
                    {
                        if (File.Exists(RaporDosyaYolu))
                            Process.Start(new ProcessStartInfo("notepad.exe", $"\"{RaporDosyaYolu}\"") { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        HataYoneticisi.HataGoster(ex, "Test raporunu açma", frm);
                    }
                };

                frm.Controls.Add(dgv);
                frm.Controls.Add(pnlAlt);
                frm.Controls.Add(pnlUst);
                frm.Shown += (s, e) => calistirVeGoster();

                if (sahip != null)
                    frm.ShowDialog(sahip);
                else
                    frm.ShowDialog();
            }
        }

        private static TestSonuc TestCalistir(string kod, string kategori, string ad, Func<string> testMetodu)
        {
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                string detay = testMetodu();
                sw.Stop();
                return new TestSonuc
                {
                    Kod = kod,
                    Kategori = kategori,
                    TestAdi = ad,
                    GectiMi = true,
                    SureMs = sw.ElapsedMilliseconds,
                    Detay = detay
                };
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new TestSonuc
                {
                    Kod = kod,
                    Kategori = kategori,
                    TestAdi = ad,
                    GectiMi = false,
                    SureMs = sw.ElapsedMilliseconds,
                    Detay = $"HATA ({ex.GetType().Name}): {ex.Message}"
                };
            }
        }

        private static void RaporuDosyayaYaz(List<TestSonuc> sonuclar)
        {
            try
            {
                int gecti = 0;
                long toplamMs = 0;
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("============================================================");
                sb.AppendLine("OTOBÜS BİLETİ SATIŞ SİSTEMİ - OTOMATİK TEST RAPORU");
                sb.AppendLine($"Çalıştırma Zamanı: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                sb.AppendLine("============================================================");
                sb.AppendLine();

                foreach (TestSonuc s in sonuclar)
                {
                    if (s.GectiMi) gecti++;
                    toplamMs += s.SureMs;
                    string durum = s.GectiMi ? "GEÇTİ" : "KALDI";
                    sb.AppendLine($"[{s.Kod}] [{durum}] ({s.SureMs} ms) {s.Kategori} - {s.TestAdi}");
                    sb.AppendLine($"      Detay: {s.Detay}");
                }

                sb.AppendLine();
                sb.AppendLine($"ÖZET: {gecti}/{sonuclar.Count} GEÇTİ | {sonuclar.Count - gecti} KALDI | Toplam Süre: {toplamMs} ms");
                File.WriteAllText(RaporDosyaYolu, sb.ToString(), Encoding.UTF8);
            }
            catch
            {
                // Dosya yazma hatası test sonuçlarının gösterimini engellemesin
            }
        }

        private static void TestSeferiHazirMi(int seferId)
        {
            if (seferId <= 0)
                throw new Exception("Ön koşul başarısız: T02 test seferi oluşturulamadı.");
        }

        private static void AssertDogru(bool kosul, string mesaj)
        {
            if (!kosul)
                throw new Exception(mesaj);
        }

        private static void AssertEsit<T>(T beklenen, T gercek, string alan)
        {
            if (!EqualityComparer<T>.Default.Equals(beklenen, gercek))
                throw new Exception($"{alan} uyuşmuyor. Beklenen: {beklenen}, Gerçek: {gercek}");
        }

        private static void AssertFirlatir<TException>(Action islem, string mesaj) where TException : Exception
        {
            try
            {
                islem();
            }
            catch (TException)
            {
                return;
            }
            catch (Exception ex)
            {
                throw new Exception($"{mesaj} (Beklenen: {typeof(TException).Name}, Gelen: {ex.GetType().Name})");
            }
            throw new Exception(mesaj);
        }
    }
}
