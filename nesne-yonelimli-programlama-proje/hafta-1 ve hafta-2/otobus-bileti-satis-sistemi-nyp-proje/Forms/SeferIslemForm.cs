using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OtobusBiletSistemi.DataAccess;
using OtobusBiletSistemi.Models;

namespace otobus_bileti_satis_sistemi_nyp_proje.Forms
{
    public partial class SeferIslemForm : Form
    {
        private readonly Sefer _guncellenecekSefer;

        public SeferIslemForm()
        {
            InitializeComponent();
            OtobusleriYukle();
            this.Text = "Yeni Sefer Ekle";
        }

        public SeferIslemForm(Sefer sefer) : this()
        {
            _guncellenecekSefer = sefer;
            this.Text = "Sefer Güncelle";

            txtKalkis.Text = sefer.KalkisYeri;
            txtVaris.Text = sefer.VarisYeri;
            dtpTarihSaat.Value = sefer.TarihSaat;
            txtFiyat.Text = sefer.TabanFiyat.ToString("0.00");

            foreach (Otobus item in cmbOtobus.Items)
            {
                if (item.OtobusID == sefer.OtobusID)
                {
                    cmbOtobus.SelectedItem = item;
                    break;
                }
            }
        }

        private void OtobusleriYukle()
        {
            DataTable dt = VeriTabani.VeriGetir("SELECT * FROM Otobusler");
            cmbOtobus.Items.Clear();

            foreach (DataRow row in dt.Rows)
            {
                cmbOtobus.Items.Add(new Otobus
                {
                    OtobusID = Convert.ToInt32(row["OtobusID"]),
                    Plaka = row["Plaka"].ToString(),
                    Model = row["Model"].ToString(),
                    KoltukSayisi = Convert.ToInt32(row["KoltukSayisi"]),
                    DuzenTipi = row["DuzenTipi"].ToString()
                });
            }

            if (cmbOtobus.Items.Count > 0)
                cmbOtobus.SelectedIndex = 0;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbOtobus.SelectedItem == null || string.IsNullOrWhiteSpace(txtKalkis.Text) ||
                string.IsNullOrWhiteSpace(txtVaris.Text) || !decimal.TryParse(txtFiyat.Text, out decimal fiyat))
            {
                MessageBox.Show("Lütfen tüm alanları geçerli değerlerle doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Otobus secilenOtobus = (Otobus)cmbOtobus.SelectedItem;

            if (_guncellenecekSefer == null)
            {
                string ekleSorgu = @"INSERT INTO Seferler (OtobusID, KalkisYeri, VarisYeri, TarihSaat, TabanFiyat) 
                                     VALUES (@otobusId, @kalkis, @varis, @tarihSaat, @fiyat);
                                     SELECT SCOPE_IDENTITY();";

                object yeniSeferIdObj = VeriTabani.TekDegerGetir(ekleSorgu,
                    new SqlParameter("@otobusId", secilenOtobus.OtobusID),
                    new SqlParameter("@kalkis", txtKalkis.Text.Trim()),
                    new SqlParameter("@varis", txtVaris.Text.Trim()),
                    new SqlParameter("@tarihSaat", dtpTarihSaat.Value),
                    new SqlParameter("@fiyat", fiyat)
                );

                int yeniSeferId = Convert.ToInt32(yeniSeferIdObj);

                for (int i = 1; i <= secilenOtobus.KoltukSayisi; i++)
                {
                    VeriTabani.SorguCalistir(
                        "INSERT INTO Koltuklar (SeferID, KoltukNo, DoluMu) VALUES (@seferId, @koltukNo, 0)",
                        new SqlParameter("@seferId", yeniSeferId),
                        new SqlParameter("@koltukNo", i)
                    );
                }

                MessageBox.Show("Yeni sefer ve 40 koltuğu başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string guncelleSorgu = @"UPDATE Seferler 
                                         SET OtobusID = @otobusId, KalkisYeri = @kalkis, VarisYeri = @varis, 
                                             TarihSaat = @tarihSaat, TabanFiyat = @fiyat 
                                         WHERE SeferID = @seferId";

                VeriTabani.SorguCalistir(guncelleSorgu,
                    new SqlParameter("@otobusId", secilenOtobus.OtobusID),
                    new SqlParameter("@kalkis", txtKalkis.Text.Trim()),
                    new SqlParameter("@varis", txtVaris.Text.Trim()),
                    new SqlParameter("@tarihSaat", dtpTarihSaat.Value),
                    new SqlParameter("@fiyat", fiyat),
                    new SqlParameter("@seferId", _guncellenecekSefer.SeferID)
                );

                MessageBox.Show("Sefer bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
