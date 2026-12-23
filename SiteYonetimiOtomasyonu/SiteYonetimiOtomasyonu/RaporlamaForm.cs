using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Collections.Generic;

namespace SiteYonetimiOtomasyonu
{
    public partial class RaporlamaForm : Form
    {
        private Form anaForm;

        public RaporlamaForm(Form _anaForm)
        {
            InitializeComponent();
            anaForm = _anaForm;

            // Ekran X ile kapatılırsa da önceki ekrana dön; yoksa program gizli açık kalır
            FormClosed += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing)
                    anaForm.Show();
            };
        }

        private void RaporlamaForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Veritabani.BaglantiCumlesi))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Bloklar", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbBloklar.DisplayMember = "BlokAdi";
                    cmbBloklar.ValueMember = "BlokID";
                    cmbBloklar.DataSource = dt;

                    // Grafik için aidat veya gider kaydı olan yıllar (en yeni başta)
                    SqlCommand cmdYil = new SqlCommand(@"
                        SELECT YEAR(OdemeTarihi) AS Yil FROM Aidatlar WHERE OdemeDurumu = 1 AND OdemeTarihi IS NOT NULL
                        UNION
                        SELECT YEAR(Tarih) FROM Giderler
                        ORDER BY Yil DESC", conn);
                    conn.Open();
                    using (SqlDataReader reader = cmdYil.ExecuteReader())
                        while (reader.Read())
                            cmbYil.Items.Add(reader.GetInt32(0));

                    if (cmbYil.Items.Count == 0)
                        cmbYil.Items.Add(DateTime.Now.Year);
                    cmbYil.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor verileri yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            anaForm.Show();
            this.Close();
        }

        private void btnBlokAidat_Click_1(object sender, EventArgs e)
        {
            try
            {
                int blokID = Convert.ToInt32(cmbBloklar.SelectedValue);
                using (SqlConnection conn = new SqlConnection(Veritabani.BaglantiCumlesi))
                {
                    SqlCommand cmd = new SqlCommand("SELECT dbo.BlokBazindaAidat(@BlokID)", conn);
                    cmd.Parameters.AddWithValue("@BlokID", blokID);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    MessageBox.Show($"Seçilen Blokta Ödenen Aidat Toplamı: {result} ₺");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Blok bazlı aidat alınırken hata: " + ex.Message);
            }
        }

        private void btnToplamAidat_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Veritabani.BaglantiCumlesi))
                {
                    SqlCommand cmd = new SqlCommand("SELECT dbo.ToplamAidat()", conn);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    lblToplamAidat.Text = "Toplam Ödenen Aidat: " + result.ToString() + " ₺";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Toplam aidat hesaplanırken hata: " + ex.Message);
            }
        }

        private void btnOdemeYok_Click_1(object sender, EventArgs e)
        {
            try
            {
                int blokID = Convert.ToInt32(cmbBloklar.SelectedValue);
                using (SqlConnection conn = new SqlConnection(Veritabani.BaglantiCumlesi))
                {
                    SqlDataAdapter da = new SqlDataAdapter("EXEC OdemeYapilmayanAidatlar @BlokID", conn);
                    da.SelectCommand.Parameters.AddWithValue("@BlokID", blokID);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödenmeyen aidatlar listelenirken hata: " + ex.Message);
            }
        }

        private void btnGrafik_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (cmbYil.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen bir yıl seçin.");
                    return;
                }
                int yil = (int)cmbYil.SelectedItem;

                chart1.Series.Clear();

                Series aidatSerisi = new Series("Aidat Geliri") { ChartType = SeriesChartType.Column };
                Series giderSerisi = new Series("Gider") { ChartType = SeriesChartType.Column };

                Dictionary<int, decimal> aidatData = new Dictionary<int, decimal>();
                Dictionary<int, decimal> giderData = new Dictionary<int, decimal>();

                using (SqlConnection conn = new SqlConnection(Veritabani.BaglantiCumlesi))
                {
                    conn.Open();

                    SqlCommand cmdAidat = new SqlCommand(@"
                        SELECT MONTH(OdemeTarihi) AS Ay, SUM(Tutar) AS AidatGeliri
                        FROM Aidatlar
                        WHERE OdemeDurumu = 1 AND YEAR(OdemeTarihi) = @Yil
                        GROUP BY MONTH(OdemeTarihi)", conn);
                    cmdAidat.Parameters.AddWithValue("@Yil", yil);
                    SqlDataReader reader1 = cmdAidat.ExecuteReader();
                    while (reader1.Read())
                        aidatData[reader1.GetInt32(0)] = reader1.GetDecimal(1);
                    reader1.Close();

                    SqlCommand cmdGider = new SqlCommand(@"
                        SELECT MONTH(Tarih) AS Ay, SUM(Tutar) AS GiderToplami
                        FROM Giderler
                        WHERE YEAR(Tarih) = @Yil
                        GROUP BY MONTH(Tarih)", conn);
                    cmdGider.Parameters.AddWithValue("@Yil", yil);
                    SqlDataReader reader2 = cmdGider.ExecuteReader();
                    while (reader2.Read())
                        giderData[reader2.GetInt32(0)] = reader2.GetDecimal(1);
                    reader2.Close();
                }

                for (int ay = 1; ay <= 12; ay++)
                {
                    string ayAdi = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(ay);
                    decimal aidat = aidatData.ContainsKey(ay) ? aidatData[ay] : 0;
                    decimal gider = giderData.ContainsKey(ay) ? giderData[ay] : 0;

                    aidatSerisi.Points.AddXY(ayAdi, (double)aidat);
                    giderSerisi.Points.AddXY(ayAdi, (double)gider);
                }

                chart1.Series.Add(aidatSerisi);
                chart1.Series.Add(giderSerisi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Grafik verisi alınırken hata: " + ex.Message);
            }
        }
    }
}
