using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Windows.Forms;

namespace SiteYonetimiOtomasyonu
{
    public partial class GiderForm : Form
    {
        private Form anaForm;

        public GiderForm(Form _anaForm)
        {
            InitializeComponent();
            anaForm = _anaForm;

            // Ekran X ile kapatılırsa da önceki ekrana dön; yoksa program gizli açık kalır
            FormClosed += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing)
                    anaForm.Show();
            };
            txtTutar.KeyPress += txtTutar_KeyPress;
        }

        private void GiderForm_Load(object sender, EventArgs e)
        {
            dtTarih.Value = DateTime.Now;
            ListeleGiderler();
        }

        private void txtTutar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string giderAdi = txtGiderAdi.Text.Trim();
            if (string.IsNullOrWhiteSpace(giderAdi))
            {
                MessageBox.Show("Lütfen gider adını girin.");
                return;
            }

            if (!decimal.TryParse(txtTutar.Text, out decimal tutar))
            {
                MessageBox.Show("Geçerli bir tutar girin.");
                return;
            }

            DateTime tarih = dtTarih.Value;
            string connStr = Veritabani.BaglantiCumlesi;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "INSERT INTO Giderler (GiderAdi, Tutar, Tarih) VALUES (@GiderAdi, @Tutar, @Tarih)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@GiderAdi", giderAdi);
                    cmd.Parameters.AddWithValue("@Tutar", tutar);
                    cmd.Parameters.AddWithValue("@Tarih", tarih);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("💸 Gider başarıyla eklendi.");
                txtGiderAdi.Clear();
                txtTutar.Clear();
                dtTarih.Value = DateTime.Now;
                ListeleGiderler();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gider eklenirken bir hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            ListeleGiderler();
        }


        private void ListeleGiderler()
        {
            string connStr = Veritabani.BaglantiCumlesi;
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = "SELECT * FROM Giderler WHERE 1=1";

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;

                    
                    if (!string.IsNullOrWhiteSpace(txtGiderAdi.Text))
                    {
                        sql += " AND GiderAdi LIKE @GiderAdi";
                        cmd.Parameters.AddWithValue("@GiderAdi", "%" + txtGiderAdi.Text.Trim() + "%");
                    }

                    cmd.CommandText = sql;

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dataGridView1.Columns.Contains("GiderID"))
                        dataGridView1.Columns["GiderID"].HeaderText = "ID";
                    if (dataGridView1.Columns.Contains("GiderAdi"))
                        dataGridView1.Columns["GiderAdi"].HeaderText = "Gider Adı";
                    if (dataGridView1.Columns.Contains("Tutar"))
                        dataGridView1.Columns["Tutar"].HeaderText = "Tutar (₺)";
                    if (dataGridView1.Columns.Contains("Tarih"))
                        dataGridView1.Columns["Tarih"].HeaderText = "Tarih";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giderleri listelerken bir hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void txtTutar_TextChanged(object sender, EventArgs e)
        {
            // Şu anda bu olay kullanılmıyor ancak hata almamak için tanımladık.
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            anaForm.Show();  
            this.Close();
        }
    }
}
