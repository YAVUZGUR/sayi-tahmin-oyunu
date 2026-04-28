using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SayiTahminOyunu
{
    public partial class Form1 : Form
    {
        private string hedefSayi = "";
        private int hamle = 0;
        private readonly Stopwatch kronometre = new Stopwatch();

        // SQL Server bağlantı bilgini gerekirse değiştir.
        private readonly string connectionString = "Server=.\\SQLEXPRESS;Database=SayiTahminDB;Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
            GridAyarla();
            OyunBaslamadanDurum();
            SkorGetir();
            OrtalamaHamleGoster();
        }

        private void OyunBaslamadanDurum()
        {
            lblDurum.Text = "Oyuna başlamak için oyuncu adını yaz ve Başla'ya tıkla.";
            lblSure.Text = "Süre: 0 sn";
            lblHamle.Text = "Hamle: 0";
            txtTahmin.Enabled = false;
            btnTahmin.Enabled = false;
        }

        private void OyunBaslat()
        {
            hedefSayi = RastgeleSayiUret();
            MessageBox.Show("Hedef sayı: " + hedefSayi);
            hamle = 0;
            lstSonuclar.Items.Clear();
            txtTahmin.Clear();
            txtTahmin.Enabled = true;
            btnTahmin.Enabled = true;
            txtTahmin.Focus();

            kronometre.Reset();
            kronometre.Start();

            oyunTimer.Start();
            lblHamle.Text = "Hamle: 0";
            lblSure.Text = "Süre: 0 sn";
            lblDurum.Text = "Oyun başladı. 4 basamaklı ve farklı rakamlı tahmin gir.";
        }

        private string RastgeleSayiUret()
        {
            Random rnd = new Random();
            string sayi = "";

            // İlk basamak 0 olmasın ki sayı gerçekten 4 basamaklı olsun.
            sayi += rnd.Next(1, 10).ToString();

            while (sayi.Length < 4)
            {
                int rakam = rnd.Next(0, 10);
                if (!sayi.Contains(rakam.ToString()))
                {
                    sayi += rakam.ToString();
                }
            }

            return sayi;
        }

        private bool TahminGecerliMi(string tahmin)
        {
            if (string.IsNullOrWhiteSpace(txtOyuncu.Text))
            {
                MessageBox.Show("Önce oyuncu adını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOyuncu.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(hedefSayi))
            {
                MessageBox.Show("Önce oyunu başlatınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (tahmin.Length != 4)
            {
                MessageBox.Show("Tahmin tam olarak 4 basamaklı olmalıdır.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTahmin.Focus();
                return false;
            }

            if (!tahmin.All(char.IsDigit))
            {
                MessageBox.Show("Sadece rakam giriniz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTahmin.Focus();
                return false;
            }

            if (tahmin[0] == '0')
            {
                MessageBox.Show("İlk basamak 0 olamaz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTahmin.Focus();
                return false;
            }

            if (tahmin.Distinct().Count() != 4)
            {
                MessageBox.Show("Tüm rakamlar birbirinden farklı olmalıdır.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTahmin.Focus();
                return false;
            }

            return true;
        }

        private void TahminYap()
        {
            string tahmin = txtTahmin.Text.Trim();

            if (!TahminGecerliMi(tahmin))
                return;

            hamle++;
            lblHamle.Text = "Hamle: " + hamle;

            int arti = 0;
            int eksi = 0;

            for (int i = 0; i < 4; i++)
            {
                if (tahmin[i] == hedefSayi[i])
                    arti++;
                else if (hedefSayi.Contains(tahmin[i]))
                    eksi++;
            }

            lstSonuclar.Items.Add(
                hamle.ToString() + ". Tahmin: " + tahmin +
                "   Sonuç: +" + arti + " / -" + eksi);

            lblDurum.Text = "Son tahmin sonucu: +" + arti + " / -" + eksi;
            txtTahmin.Clear();
            txtTahmin.Focus();

            if (arti == 4)
            {
                OyunBitir();
            }
        }

        private void OyunBitir()
        {
            kronometre.Stop();
            oyunTimer.Stop();

            int gecenSure = (int)Math.Ceiling(kronometre.Elapsed.TotalSeconds);

            lblDurum.Text = "Tebrikler! Sayıyı buldun: " + hedefSayi;
            MessageBox.Show(
                "Tebrikler " + txtOyuncu.Text + "!\n\n" +
                "Hedef Sayı: " + hedefSayi + "\n" +
                "Toplam Hamle: " + hamle + "\n" +
                "Geçen Süre: " + gecenSure + " saniye",
                "Oyun Bitti",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            VeritabaniHazirMi();
            Kaydet(gecenSure);
            SkorGetir();
            OrtalamaHamleGoster();

            txtTahmin.Enabled = false;
            btnTahmin.Enabled = false;
        }

        private void VeritabaniHazirMi()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string createTableSql = @"
IF OBJECT_ID('dbo.OyunLoglar', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OyunLoglar
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        OyuncuAdi NVARCHAR(50) NOT NULL,
        HedefSayi NVARCHAR(4) NOT NULL,
        HamleSayisi INT NOT NULL,
        Sure INT NOT NULL,
        Tarih DATETIME NOT NULL
    )
END";

                    using (SqlCommand cmd = new SqlCommand(createTableSql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "SQL bağlantısı kurulamadı.\n\n" + ex.Message +
                    "\n\nBağlantı cümlesini kendi bilgisayarına göre düzenlemelisin.",
                    "SQL Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Kaydet(int gecenSure)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"INSERT INTO dbo.OyunLoglar
                                   (OyuncuAdi, HedefSayi, HamleSayisi, Sure, Tarih)
                                   VALUES
                                   (@OyuncuAdi, @HedefSayi, @HamleSayisi, @Sure, @Tarih)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@OyuncuAdi", txtOyuncu.Text.Trim());
                        cmd.Parameters.AddWithValue("@HedefSayi", hedefSayi);
                        cmd.Parameters.AddWithValue("@HamleSayisi", hamle);
                        cmd.Parameters.AddWithValue("@Sure", gecenSure);
                        cmd.Parameters.AddWithValue("@Tarih", DateTime.Now);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Oyun kaydı SQL Server'a yazılamadı.\n\n" + ex.Message,
                    "Kayıt Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SkorGetir()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"SELECT TOP 10
                                      OyuncuAdi AS [Oyuncu Adı],
                                      HamleSayisi AS [Hamle],
                                      Sure AS [Süre (sn)],
                                      Tarih
                                   FROM dbo.OyunLoglar
                                   ORDER BY HamleSayisi ASC, Sure ASC, Tarih ASC";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvSkorlar.DataSource = dt;
                    }
                }
            }
            catch
            {
                dgvSkorlar.DataSource = null;
            }
        }

        private void OrtalamaHamleGoster()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = "SELECT ISNULL(AVG(CAST(HamleSayisi AS FLOAT)), 0) FROM dbo.OyunLoglar";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        double ortalama = Convert.ToDouble(cmd.ExecuteScalar());
                        lblOrtalama.Text = "Ortalama Hamle: " + ortalama.ToString("0.00");

                        int maxDeger = 20;
                        int deger = (int)Math.Round(ortalama);
                        if (deger < 0) deger = 0;
                        if (deger > maxDeger) deger = maxDeger;

                        progressOrtalama.Maximum = maxDeger;
                        progressOrtalama.Value = deger;
                    }
                }
            }
            catch
            {
                lblOrtalama.Text = "Ortalama Hamle: SQL bekleniyor";
                progressOrtalama.Maximum = 20;
                progressOrtalama.Value = 0;
            }
        }

        private void GridAyarla()
        {
            dgvSkorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSkorlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSkorlar.MultiSelect = false;
            dgvSkorlar.ReadOnly = true;
            dgvSkorlar.RowHeadersVisible = false;
            dgvSkorlar.AllowUserToAddRows = false;
            dgvSkorlar.AllowUserToDeleteRows = false;
            dgvSkorlar.BackgroundColor = Color.White;
            dgvSkorlar.BorderStyle = BorderStyle.None;
        }

        private void btnBasla_Click(object sender, EventArgs e)
        {
            OyunBaslat();
        }

        private void btnTahmin_Click(object sender, EventArgs e)
        {
            TahminYap();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            SkorGetir();
            OrtalamaHamleGoster();
            lblDurum.Text = "Skor tablosu yenilendi.";
        }

        private void txtTahmin_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Sadece rakam ve kontrol tuşları
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtTahmin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TahminYap();
                e.SuppressKeyPress = true;
            }
        }

        private void oyunTimer_Tick(object sender, EventArgs e)
        {
            lblSure.Text = "Süre: " + ((int)Math.Floor(kronometre.Elapsed.TotalSeconds)).ToString() + " sn";
        }
    }
}
