using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OtobusBiletSistemi.DataAccess;
using OtobusBiletSistemi.Models;

namespace otobus_bileti_satis_sistemi_nyp_proje.Forms
{
    public partial class KoltukSecimForm : Form
    {
        private readonly Sefer _seciliSefer;
        private readonly HashSet<int> _doluKoltuklar = new HashSet<int>();
        private readonly List<Bilet> _kesilenBiletler = new List<Bilet>();
        private int? _secilenKoltukNo = null;
        private Button _secilenButon = null;

        private Panel pnlKoltuklar;
        private Label lblBaslik;
        private Label lblDoluluk;
        private Label lblSeciliKoltuk;
        private TextBox txtAdSoyad;
        private TextBox txtTC;
        private TextBox txtTelefon;
        private ComboBox cmbBiletTuru;
        private Label lblTutar;
        private Label lblOturumToplam;
        private Button btnBiletKes;

        public KoltukSecimForm(Sefer sefer)
        {
            InitializeComponent();
            _seciliSefer = sefer;

            FormArayuzunuKur();
            DoluKoltuklariGetir();
            KoltuklariCiz();
            DolulukOraniniGuncelle();
        }

        private void FormArayuzunuKur()
        {
            this.Text = "Koltuk Seçimi ve Bilet Satış";
            this.Size = new Size(760, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            lblBaslik = new Label
            {
                Text = $"{_seciliSefer.KalkisYeri} → {_seciliSefer.VarisYeri}  |  {_seciliSefer.TarihSaat:dd.MM.yyyy HH:mm}  |  Taban: {_seciliSefer.TabanFiyat:0.00} ₺",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(20, 33, 61),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Dock = DockStyle.Top,
                Height = 45
            };
            this.Controls.Add(lblBaslik);

            pnlKoltuklar = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(315, 550),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = false
            };
            this.Controls.Add(pnlKoltuklar);

            GroupBox grpYolcu = new GroupBox
            {
                Text = "Yolcu ve Bilet Bilgileri",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(355, 60),
                Size = new Size(370, 460),
                BackColor = Color.White
            };
            this.Controls.Add(grpYolcu);

            lblDoluluk = new Label
            {
                Text = "Sefer Doluluk Oranı: %0,0 (0/40)",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.DarkOrange,
                Location = new Point(20, 30),
                AutoSize = true
            };
            grpYolcu.Controls.Add(lblDoluluk);

            lblSeciliKoltuk = new Label
            {
                Text = "Seçili Koltuk: Henüz seçilmedi",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 33, 61),
                Location = new Point(20, 58),
                AutoSize = true
            };
            grpYolcu.Controls.Add(lblSeciliKoltuk);

            grpYolcu.Controls.Add(new Label { Text = "Ad Soyad:", Font = new Font("Segoe UI", 9.5f), Location = new Point(20, 92), AutoSize = true });
            txtAdSoyad = new TextBox { Font = new Font("Segoe UI", 10f), Location = new Point(20, 114), Width = 325 };
            grpYolcu.Controls.Add(txtAdSoyad);

            grpYolcu.Controls.Add(new Label { Text = "T.C. Kimlik No:", Font = new Font("Segoe UI", 9.5f), Location = new Point(20, 150), AutoSize = true });
            txtTC = new TextBox { Font = new Font("Segoe UI", 10f), Location = new Point(20, 172), Width = 325, MaxLength = 11 };
            grpYolcu.Controls.Add(txtTC);

            grpYolcu.Controls.Add(new Label { Text = "Telefon:", Font = new Font("Segoe UI", 9.5f), Location = new Point(20, 208), AutoSize = true });
            txtTelefon = new TextBox { Font = new Font("Segoe UI", 10f), Location = new Point(20, 230), Width = 325 };
            grpYolcu.Controls.Add(txtTelefon);

            grpYolcu.Controls.Add(new Label { Text = "Bilet Türü:", Font = new Font("Segoe UI", 9.5f), Location = new Point(20, 266), AutoSize = true });
            cmbBiletTuru = new ComboBox
            {
                Font = new Font("Segoe UI", 10f),
                Location = new Point(20, 288),
                Width = 325,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBiletTuru.Items.AddRange(new object[] { "Tam", "Ogrenci", "Yasli" });
            cmbBiletTuru.SelectedIndex = 0;
            cmbBiletTuru.SelectedIndexChanged += (s, e) => TutarGuncelle();
            grpYolcu.Controls.Add(cmbBiletTuru);

            lblTutar = new Label
            {
                Text = $"Ödenecek Tutar: {_seciliSefer.TabanFiyat:0.00} ₺",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 34),
                Location = new Point(20, 332),
                AutoSize = true
            };
            grpYolcu.Controls.Add(lblTutar);

            btnBiletKes = new Button
            {
                Text = "Bileti Kes",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, 368),
                Size = new Size(325, 42),
                Cursor = Cursors.Hand
            };
            btnBiletKes.FlatAppearance.BorderSize = 0;
            btnBiletKes.Click += btnBiletKes_Click;
            grpYolcu.Controls.Add(btnBiletKes);

            lblOturumToplam = new Label
            {
                Text = "Oturum Toplam Satış: 0,00 ₺ (0 Bilet)",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 33, 61),
                Location = new Point(20, 422),
                AutoSize = true
            };
            grpYolcu.Controls.Add(lblOturumToplam);

            Label lblLejant = new Label
            {
                Text = "■ Yeşil: Boş   ■ Kırmızı: Dolu   ■ Mavi: Seçili",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(355, 535),
                AutoSize = true
            };
            this.Controls.Add(lblLejant);
        }

        private void DoluKoltuklariGetir()
        {
            _doluKoltuklar.Clear();
            DataTable dt = VeriTabani.VeriGetir(
                "SELECT KoltukNo FROM Koltuklar WHERE SeferID = @seferId AND DoluMu = 1",
                new SqlParameter("@seferId", _seciliSefer.SeferID)
            );

            foreach (DataRow row in dt.Rows)
            {
                _doluKoltuklar.Add(Convert.ToInt32(row["KoltukNo"]));
            }
        }

        private void DolulukOraniniGuncelle()
        {
            const int toplamKoltuk = 40;
            int doluSayisi = _doluKoltuklar.Count;
            double dolulukYuzde = (doluSayisi * 100.0) / toplamKoltuk;
            lblDoluluk.Text = $"Sefer Doluluk Oranı: %{dolulukYuzde:0.0} ({doluSayisi}/{toplamKoltuk})";
        }

        private void KoltuklariCiz()
        {
            pnlKoltuklar.Controls.Clear();

            Label lblSofor = new Label
            {
                Text = "ŞOFÖR",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                BackColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(22, 10),
                Size = new Size(70, 24)
            };
            pnlKoltuklar.Controls.Add(lblSofor);

            int koltukNo = 1;
            int baslangicY = 42;
            int btnGenislik = 56;
            int btnYukseklik = 30;
            int dikeyBosluk = 35;

            for (int satir = 0; satir < 14 && koltukNo <= 40; satir++)
            {
                int y = baslangicY + (satir * dikeyBosluk);

                if (koltukNo <= 40)
                    pnlKoltuklar.Controls.Add(KoltukButonuOlustur(koltukNo++, 22, y, btnGenislik, btnYukseklik));

                if (koltukNo <= 40)
                    pnlKoltuklar.Controls.Add(KoltukButonuOlustur(koltukNo++, 165, y, btnGenislik, btnYukseklik));

                if (koltukNo <= 40)
                    pnlKoltuklar.Controls.Add(KoltukButonuOlustur(koltukNo++, 228, y, btnGenislik, btnYukseklik));
            }
        }

        private Button KoltukButonuOlustur(int koltukNo, int x, int y, int genislik, int yukseklik)
        {
            bool doluMu = _doluKoltuklar.Contains(koltukNo);

            Button btn = new Button
            {
                Text = koltukNo.ToString(),
                Tag = koltukNo,
                Location = new Point(x, y),
                Size = new Size(genislik, yukseklik),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = doluMu ? Color.Crimson : Color.SeaGreen,
                Cursor = doluMu ? Cursors.No : Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += KoltukButonu_Click;
            return btn;
        }

        private void KoltukButonu_Click(object sender, EventArgs e)
        {
            Button tiklanan = (Button)sender;
            int koltukNo = (int)tiklanan.Tag;

            if (_doluKoltuklar.Contains(koltukNo))
            {
                MessageBox.Show($"{koltukNo} numaralı koltuk dolu!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_secilenButon != null)
            {
                _secilenButon.BackColor = Color.SeaGreen;
            }

            _secilenButon = tiklanan;
            _secilenButon.BackColor = Color.RoyalBlue;
            _secilenKoltukNo = koltukNo;
            lblSeciliKoltuk.Text = $"Seçili Koltuk: {koltukNo}";
        }

        private void TutarGuncelle()
        {
            Yolcu geciciYolcu = new Yolcu("Önizleme", "00000000000");
            Bilet bilet = BiletOlustur(geciciYolcu, _secilenKoltukNo ?? 1);
            lblTutar.Text = $"Ödenecek Tutar: {bilet.FiyatHesapla():0.00} ₺";
        }

        private Bilet BiletOlustur(Yolcu yolcu, int koltukNo, ICollection<int> doluKoltuklar = null)
        {
            string tur = cmbBiletTuru.SelectedItem?.ToString() ?? "Tam";
            switch (tur)
            {
                case "Ogrenci":
                    return new OgrenciBileti(yolcu, _seciliSefer.SeferID, koltukNo, _seciliSefer.TabanFiyat, doluKoltuklar);
                case "Yasli":
                    return new YasliBileti(yolcu, _seciliSefer.SeferID, koltukNo, _seciliSefer.TabanFiyat, doluKoltuklar);
                default:
                    return new TamBilet(yolcu, _seciliSefer.SeferID, koltukNo, _seciliSefer.TabanFiyat, doluKoltuklar);
            }
        }

        private void btnBiletKes_Click(object sender, EventArgs e)
        {
            if (!_secilenKoltukNo.HasValue)
            {
                MessageBox.Show("Lütfen önce boş bir koltuk seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string adSoyad = txtAdSoyad.Text.Trim();
            string tc = txtTC.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string biletTuru = cmbBiletTuru.SelectedItem?.ToString() ?? "Tam";

            if (string.IsNullOrWhiteSpace(adSoyad))
            {
                MessageBox.Show("Lütfen yolcunun Ad Soyad bilgisini girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdSoyad.Focus();
                return;
            }

            if (!Dogrulama.TcKimlikGecerliMi(tc, out string tcHata))
            {
                MessageBox.Show(tcHata, "Geçersiz T.C. Kimlik No", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTC.Focus();
                txtTC.SelectAll();
                return;
            }

            try
            {
                DoluKoltuklariGetir();
                Yolcu yolcu = new Yolcu(adSoyad, tc, telefon, biletTuru);
                Bilet yeniBilet = BiletOlustur(yolcu, _secilenKoltukNo.Value, _doluKoltuklar);
                decimal odenenTutar = yeniBilet.FiyatHesapla();

                object yolcuIdObj = VeriTabani.TekDegerGetir(
                    @"INSERT INTO Yolcular (AdSoyad, TC, Telefon, YolcuTuru)
                      VALUES (@adSoyad, @tc, @telefon, @yolcuTuru);
                      SELECT SCOPE_IDENTITY();",
                    new SqlParameter("@adSoyad", yolcu.AdSoyad),
                    new SqlParameter("@tc", yolcu.TC),
                    new SqlParameter("@telefon", string.IsNullOrWhiteSpace(yolcu.Telefon) ? (object)DBNull.Value : yolcu.Telefon),
                    new SqlParameter("@yolcuTuru", yolcu.YolcuTuru)
                );
                int yolcuId = Convert.ToInt32(yolcuIdObj);

                object koltukIdObj = VeriTabani.TekDegerGetir(
                    "SELECT KoltukID FROM Koltuklar WHERE SeferID = @seferId AND KoltukNo = @koltukNo",
                    new SqlParameter("@seferId", _seciliSefer.SeferID),
                    new SqlParameter("@koltukNo", yeniBilet.KoltukNo)
                );
                int koltukId = Convert.ToInt32(koltukIdObj);

                VeriTabani.SorguCalistir(
                    "UPDATE Koltuklar SET DoluMu = 1 WHERE KoltukID = @koltukId",
                    new SqlParameter("@koltukId", koltukId)
                );

                VeriTabani.SorguCalistir(
                    @"INSERT INTO Biletler (SeferID, YolcuID, KoltukID, BiletTuru, OdenenTutar, IptalMi)
                      VALUES (@seferId, @yolcuId, @koltukId, @biletTuru, @odenenTutar, 0)",
                    new SqlParameter("@seferId", _seciliSefer.SeferID),
                    new SqlParameter("@yolcuId", yolcuId),
                    new SqlParameter("@koltukId", koltukId),
                    new SqlParameter("@biletTuru", biletTuru),
                    new SqlParameter("@odenenTutar", odenenTutar)
                );

                Bilet oncekiAyniYolcuBileti = _kesilenBiletler.LastOrDefault(b => b.Yolcu != null && b.Yolcu.TC == tc);
                _kesilenBiletler.Add(yeniBilet);

                Fiyat oturumToplami = Fiyat.TopluTopla(_kesilenBiletler.Select(b => b.FiyatGetir()));
                lblOturumToplam.Text = $"Oturum Toplam Satış: {oturumToplami} ({_kesilenBiletler.Count} Bilet)";

                _secilenKoltukNo = null;
                _secilenButon = null;
                lblSeciliKoltuk.Text = "Seçili Koltuk: Henüz seçilmedi";
                DoluKoltuklariGetir();
                KoltuklariCiz();
                DolulukOraniniGuncelle();

                string mesaj = $"Bilet başarıyla kesildi!\n\n{yeniBilet.BiletBilgisiYaz()}";
                if (oncekiAyniYolcuBileti != null)
                {
                    Bilet birlesikBilet = oncekiAyniYolcuBileti + yeniBilet;
                    mesaj += $"\n\n[Aynı Yolcu Birleşik Bilet Özeti]\n{birlesikBilet.BiletBilgisiYaz()}";
                }

                MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (KoltukDoluException ex)
            {
                MessageBox.Show(ex.Message, "Koltuk Dolu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DoluKoltuklariGetir();
                KoltuklariCiz();
                DolulukOraniniGuncelle();
            }
            catch (Exception ex)
            {
                HataYoneticisi.HataGoster(ex, "Bilet kesme işlemi", this);
            }
        }
    }
}
