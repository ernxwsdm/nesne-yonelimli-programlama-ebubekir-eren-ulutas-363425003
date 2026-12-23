using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using TeknikServisTakip.Models;

namespace TeknikServisTakip.DataAccess
{
    public static class Veritabani
    {
        private static readonly string DbDosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "teknikservis.db");
        private static readonly string ConnectionString = $"Data Source={DbDosyaYolu};Version=3;";

        public static void Baslat()
        {
            if (!File.Exists(DbDosyaYolu))
                SQLiteConnection.CreateFile(DbDosyaYolu);

            using (var baglanti = new SQLiteConnection(ConnectionString))
            {
                baglanti.Open();
                string sql = @"
                    PRAGMA foreign_keys = ON;

                    CREATE TABLE IF NOT EXISTS Musteriler (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AdSoyad TEXT NOT NULL,
                        Telefon TEXT NOT NULL,
                        Eposta TEXT,
                        Adres TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Personeller (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AdSoyad TEXT NOT NULL,
                        Telefon TEXT NOT NULL,
                        PersonelNo TEXT NOT NULL UNIQUE,
                        Uzmanlik TEXT
                    );

                    CREATE TABLE IF NOT EXISTS Cihazlar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        MusteriId INTEGER NOT NULL,
                        CihazTuru TEXT NOT NULL,
                        Marka TEXT NOT NULL,
                        Model TEXT NOT NULL,
                        SeriNo TEXT NOT NULL UNIQUE,
                        EkBilgi TEXT,
                        FOREIGN KEY (MusteriId) REFERENCES Musteriler(Id)
                    );

                    CREATE TABLE IF NOT EXISTS IsEmirleri (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        CihazId INTEGER NOT NULL,
                        PersonelId INTEGER NOT NULL,
                        ArizaAciklamasi TEXT NOT NULL,
                        Durum TEXT NOT NULL,
                        TeslimTarihi TEXT NOT NULL,
                        TahminiUcret REAL NOT NULL,
                        YapilanIslem TEXT,
                        FOREIGN KEY (CihazId) REFERENCES Cihazlar(Id),
                        FOREIGN KEY (PersonelId) REFERENCES Personeller(Id)
                    );

                    INSERT OR IGNORE INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik)
                    VALUES ('Ahmet Yılmaz', '05321112233', 'P001', 'Bilgisayar & Donanım');
                    INSERT OR IGNORE INTO Personeller (AdSoyad, Telefon, PersonelNo, Uzmanlik)
                    VALUES ('Ayşe Demir', '05442223344', 'P002', 'Telefon & Yazılım');
                ";

                using (var komut = new SQLiteCommand(sql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }

        public static void MusteriEkle(Musteri m)
        {
            using (var baglanti = new SQLiteConnection(ConnectionString))
            {
                baglanti.Open();
                string sql = "INSERT INTO Musteriler (AdSoyad, Telefon, Eposta, Adres) VALUES (@ad, @tel, @eposta, @adres)";
                using (var cmd = new SQLiteCommand(sql, baglanti))
                {
                    cmd.Parameters.AddWithValue("@ad", m.AdSoyad);
                    cmd.Parameters.AddWithValue("@tel", m.Telefon);
                    cmd.Parameters.AddWithValue("@eposta", m.Eposta);
                    cmd.Parameters.AddWithValue("@adres", m.Adres);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable MusterileriGetirTable()
        {
            using (var baglanti = new SQLiteConnection(ConnectionString))
            {
                var dt = new DataTable();
                using (var da = new SQLiteDataAdapter("SELECT Id, AdSoyad, Telefon, Eposta, Adres FROM Musteriler ORDER BY Id DESC", baglanti))
                {
                    da.Fill(dt);
                }
                return dt;
            }
        }

        public static List<Musteri> MusteriListesiGetir()
        {
            var liste = new List<Musteri>();
            using (var baglanti = new SQLiteConnection(ConnectionString))
            {
                baglanti.Open();
                using (var cmd = new SQLiteCommand("SELECT Id, AdSoyad, Telefon, Eposta, Adres FROM Musteriler", baglanti))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new Musteri
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            AdSoyad = dr["AdSoyad"].ToString(),
                            Telefon = dr["Telefon"].ToString(),
                            Eposta = dr["Eposta"].ToString(),
                            Adres = dr["Adres"].ToString()
                        });
                    }
                }
            }
            return liste;
        }

        public static List<Personel> PersonelListesiGetir()
        {
            var liste = new List<Personel>();
            using (var baglanti = new SQLiteConnection(ConnectionString))
            {
                baglanti.Open();
                using (var cmd = new SQLiteCommand("SELECT Id, AdSoyad, Telefon, PersonelNo, Uzmanlik FROM Personeller", baglanti))
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        liste.Add(new Personel
                        {
                            Id = Convert.ToInt32(dr["Id"]),
                            AdSoyad = dr["AdSoyad"].ToString(),
                            Telefon = dr["Telefon"].ToString(),
                            PersonelNo = dr["PersonelNo"].ToString(),
                            Uzmanlik = dr["Uzmanlik"].ToString()
                        });
                    }
                }
            }
            return liste;
        }

        public static bool SeriNoVarMi(string seriNo)
        {
            using (var baglanti = new SQLiteConnection(ConnectionString))
            {
                baglanti.Open();
                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Cihazlar WHERE UPPER(SeriNo) = UPPER(@seri)", baglanti))
                {
                    cmd.Parameters.AddWithValue("@seri", seriNo.Trim());
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public static void IsEmriEkle(IsEmri emir)
        {
            if (SeriNoVarMi(emir.Cihaz.SeriNo))
                throw new InvalidOperationException("Bu Seri Numarası ile sistemde zaten bir cihaz kayıtlıdır!");

            using (var baglanti = new SQLiteConnection(ConnectionString))
            {
                baglanti.Open();
                using (var tr = baglanti.BeginTransaction())
                {
                    try
                    {
                        string tur = emir.Cihaz is Bilgisayar ? "Bilgisayar" : "Telefon";
                        string ekBilgi = emir.Cihaz is Bilgisayar pc
                            ? $"RAM: {pc.Ram}, CPU: {pc.Islemci}"
                            : $"OS: {((Telefon)emir.Cihaz).IsletimSistemi}";

                        string sqlCihaz = @"INSERT INTO Cihazlar (MusteriId, CihazTuru, Marka, Model, SeriNo, EkBilgi)
                                            VALUES (@mid, @tur, @marka, @model, @seri, @ek);
                                            SELECT last_insert_rowid();";
                        int cihazId;
                        using (var cmd = new SQLiteCommand(sqlCihaz, baglanti, tr))
                        {
                            cmd.Parameters.AddWithValue("@mid", emir.Musteri.Id);
                            cmd.Parameters.AddWithValue("@tur", tur);
                            cmd.Parameters.AddWithValue("@marka", emir.Cihaz.Marka);
                            cmd.Parameters.AddWithValue("@model", emir.Cihaz.Model);
                            cmd.Parameters.AddWithValue("@seri", emir.Cihaz.SeriNo);
                            cmd.Parameters.AddWithValue("@ek", ekBilgi);
                            cihazId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        string sqlEmir = @"INSERT INTO IsEmirleri (CihazId, PersonelId, ArizaAciklamasi, Durum, TeslimTarihi, TahminiUcret, YapilanIslem)
                                           VALUES (@cid, @pid, @ariza, @durum, @tarih, @ucret, @islem)";
                        using (var cmd = new SQLiteCommand(sqlEmir, baglanti, tr))
                        {
                            cmd.Parameters.AddWithValue("@cid", cihazId);
                            cmd.Parameters.AddWithValue("@pid", emir.Personel.Id);
                            cmd.Parameters.AddWithValue("@ariza", emir.ArizaAciklamasi);
                            cmd.Parameters.AddWithValue("@durum", emir.Durum.ToString());
                            cmd.Parameters.AddWithValue("@tarih", emir.TeslimTarihi.ToString("yyyy-MM-dd HH:mm"));
                            cmd.Parameters.AddWithValue("@ucret", emir.TahminiUcret);
                            cmd.Parameters.AddWithValue("@islem", emir.YapilanIslem ?? "");
                            cmd.ExecuteNonQuery();
                        }

                        tr.Commit();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
        }

        public static DataTable IsEmirleriniGetir(string durumFiltre = "Tümü", string arama = "")
        {
            using (var baglanti = new SQLiteConnection(ConnectionString))
            {
                string sql = @"
                    SELECT
                        ie.Id,
                        m.AdSoyad AS Musteri,
                        c.CihazTuru,
                        c.Marka || ' ' || c.Model AS Cihaz,
                        c.SeriNo,
                        p.AdSoyad AS Personel,
                        ie.ArizaAciklamasi,
                        ie.Durum,
                        ie.TahminiUcret,
                        ie.TeslimTarihi,
                        ie.YapilanIslem
                    FROM IsEmirleri ie
                    INNER JOIN Cihazlar c ON ie.CihazId = c.Id
                    INNER JOIN Musteriler m ON c.MusteriId = m.Id
                    INNER JOIN Personeller p ON ie.PersonelId = p.Id
                    WHERE 1=1";

                if (!string.IsNullOrEmpty(durumFiltre) && durumFiltre != "Tümü")
                    sql += " AND ie.Durum = @durum";

                if (!string.IsNullOrWhiteSpace(arama))
                    sql += " AND (m.AdSoyad LIKE @arama OR c.SeriNo LIKE @arama)";

                sql += " ORDER BY ie.Id DESC";

                using (var cmd = new SQLiteCommand(sql, baglanti))
                {
                    if (!string.IsNullOrEmpty(durumFiltre) && durumFiltre != "Tümü")
                        cmd.Parameters.AddWithValue("@durum", durumFiltre);

                    if (!string.IsNullOrWhiteSpace(arama))
                        cmd.Parameters.AddWithValue("@arama", $"%{arama.Trim()}%");

                    var dt = new DataTable();
                    using (var da = new SQLiteDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                    return dt;
                }
            }
        }

        public static void IsEmriGuncelle(int id, string mevcutDurum, string yeniDurum, string yapilanIslem)
        {
            // Zorlaştırıcı iş kuralları
            if (mevcutDurum == IsEmriDurumu.Tamamlandi.ToString() && yeniDurum == IsEmriDurumu.Bekliyor.ToString())
                throw new InvalidOperationException("Tamamlandı durumundaki bir iş emri tekrar Bekliyor durumuna alınamaz!");

            if (yeniDurum == IsEmriDurumu.Tamamlandi.ToString() && string.IsNullOrWhiteSpace(yapilanIslem))
                throw new InvalidOperationException("İş emri tamamlandığında 'Yapılan İşlem' alanı boş bırakılamaz!");

            using (var baglanti = new SQLiteConnection(ConnectionString))
            {
                baglanti.Open();
                string sql = "UPDATE IsEmirleri SET Durum = @durum, YapilanIslem = @islem WHERE Id = @id";
                using (var cmd = new SQLiteCommand(sql, baglanti))
                {
                    cmd.Parameters.AddWithValue("@durum", yeniDurum);
                    cmd.Parameters.AddWithValue("@islem", yapilanIslem ?? "");
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
