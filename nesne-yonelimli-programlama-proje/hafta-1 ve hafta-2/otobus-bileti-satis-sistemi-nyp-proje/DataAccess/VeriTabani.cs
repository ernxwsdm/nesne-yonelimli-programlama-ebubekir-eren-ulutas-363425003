using System;
using System.Data;
using System.Data.SqlClient;

namespace OtobusBiletSistemi.DataAccess
{
    public class VeriTabani
    {
        private static readonly string masterConnStr =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;";

        private static readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=OtobusBiletDB;Integrated Security=True;";

        // Program ilk açıldığında veritabanı yoksa otomatik kurar
        public static void VeritabaniHazirla()
        {
            using (SqlConnection conn = new SqlConnection(masterConnStr))
            {
                conn.Open();
                string dbKontrol = "IF DB_ID('OtobusBiletDB') IS NULL CREATE DATABASE OtobusBiletDB;";
                using (SqlCommand cmd = new SqlCommand(dbKontrol, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            using (SqlConnection conn = BaglantiGetir())
            {
                conn.Open();
                string tabloKontrol = @"
                IF OBJECT_ID('Otobusler', 'U') IS NULL
                BEGIN
                    CREATE TABLE Otobusler (
                        OtobusID INT PRIMARY KEY IDENTITY(1,1),
                        Plaka NVARCHAR(20) NOT NULL,
                        Model NVARCHAR(50) NOT NULL,
                        KoltukSayisi INT NOT NULL DEFAULT 40,
                        DuzenTipi NVARCHAR(10) NOT NULL DEFAULT '2+1'
                    );

                    CREATE TABLE Seferler (
                        SeferID INT PRIMARY KEY IDENTITY(1,1),
                        OtobusID INT FOREIGN KEY REFERENCES Otobusler(OtobusID),
                        KalkisYeri NVARCHAR(50) NOT NULL,
                        VarisYeri NVARCHAR(50) NOT NULL,
                        TarihSaat DATETIME NOT NULL,
                        TabanFiyat DECIMAL(10,2) NOT NULL
                    );

                    CREATE TABLE Koltuklar (
                        KoltukID INT PRIMARY KEY IDENTITY(1,1),
                        SeferID INT FOREIGN KEY REFERENCES Seferler(SeferID),
                        KoltukNo INT NOT NULL,
                        DoluMu BIT NOT NULL DEFAULT 0
                    );

                    CREATE TABLE Yolcular (
                        YolcuID INT PRIMARY KEY IDENTITY(1,1),
                        AdSoyad NVARCHAR(100) NOT NULL,
                        TC CHAR(11) NOT NULL,
                        Telefon NVARCHAR(15) NULL,
                        YolcuTuru NVARCHAR(20) NOT NULL DEFAULT 'Tam'
                    );

                    CREATE TABLE Biletler (
                        BiletID INT PRIMARY KEY IDENTITY(1,1),
                        SeferID INT FOREIGN KEY REFERENCES Seferler(SeferID),
                        YolcuID INT FOREIGN KEY REFERENCES Yolcular(YolcuID),
                        KoltukID INT FOREIGN KEY REFERENCES Koltuklar(KoltukID),
                        BiletTuru NVARCHAR(20) NOT NULL,
                        OdenenTutar DECIMAL(10,2) NOT NULL,
                        SatisTarihi DATETIME NOT NULL DEFAULT GETDATE(),
                        IptalMi BIT NOT NULL DEFAULT 0
                    );

                    INSERT INTO Otobusler (Plaka, Model, KoltukSayisi, DuzenTipi) VALUES
                    ('34 IST 101', 'Mercedes Travego', 40, '2+1'),
                    ('06 ANK 202', 'Setra S 516 HD', 40, '2+1');

                    INSERT INTO Seferler (OtobusID, KalkisYeri, VarisYeri, TarihSaat, TabanFiyat) VALUES
                    (1, 'İstanbul', 'Ankara', DATEADD(HOUR, 5, GETDATE()), 650.00),
                    (2, 'Ankara', 'İzmir', DATEADD(DAY, 1, GETDATE()), 750.00),
                    (1, 'İstanbul', 'Bursa', DATEADD(DAY, 1, DATEADD(HOUR, 3, GETDATE())), 350.00),
                    (2, 'İzmir', 'Antalya', DATEADD(DAY, 2, GETDATE()), 600.00),
                    (1, 'Ankara', 'İstanbul', DATEADD(DAY, 2, DATEADD(HOUR, 6, GETDATE())), 650.00);

                    DECLARE @SeferIdSayac INT = 1;
                    DECLARE @KoltukSayac INT;
                    WHILE @SeferIdSayac <= 5
                    BEGIN
                        SET @KoltukSayac = 1;
                        WHILE @KoltukSayac <= 40
                        BEGIN
                            INSERT INTO Koltuklar (SeferID, KoltukNo, DoluMu)
                            VALUES (@SeferIdSayac, @KoltukSayac, 0);
                            SET @KoltukSayac = @KoltukSayac + 1;
                        END
                        SET @SeferIdSayac = @SeferIdSayac + 1;
                    END

                    UPDATE Koltuklar SET DoluMu = 1 WHERE SeferID = 1 AND KoltukNo IN (3, 7, 14, 22);

                    INSERT INTO Yolcular (AdSoyad, TC, Telefon, YolcuTuru) VALUES
                    ('Ahmet Yılmaz', '12345678901', '05321112233', 'Tam'),
                    ('Zeynep Kaya', '23456789012', '05422223344', 'Ogrenci'),
                    ('Mehmet Demir', '34567890123', '05553334455', 'Yasli');
                END";

                using (SqlCommand cmd = new SqlCommand(tabloKontrol, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static SqlConnection BaglantiGetir()
        {
            return new SqlConnection(connectionString);
        }

        public static DataTable VeriGetir(string sorgu, params SqlParameter[] parametreler)
        {
            using (SqlConnection conn = BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                if (parametreler != null && parametreler.Length > 0)
                    cmd.Parameters.AddRange(parametreler);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static int SorguCalistir(string sorgu, params SqlParameter[] parametreler)
        {
            using (SqlConnection conn = BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                if (parametreler != null && parametreler.Length > 0)
                    cmd.Parameters.AddRange(parametreler);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object TekDegerGetir(string sorgu, params SqlParameter[] parametreler)
        {
            using (SqlConnection conn = BaglantiGetir())
            using (SqlCommand cmd = new SqlCommand(sorgu, conn))
            {
                if (parametreler != null && parametreler.Length > 0)
                    cmd.Parameters.AddRange(parametreler);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
