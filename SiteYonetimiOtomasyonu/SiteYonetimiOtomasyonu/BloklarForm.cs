using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SiteYonetimiOtomasyonu
{
    public partial class BloklarForm : Form
    {
        private Form anaForm;

        public BloklarForm(Form _anaForm)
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

        private void btnListele_Click(object sender, EventArgs e)
        {
            string connectionString = Veritabani.BaglantiCumlesi;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Bloklar", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string blokAdi = txtBlokAdi.Text.Trim();
            if (blokAdi == "")
            {
                MessageBox.Show("Lütfen blok adını girin.");
                return;
            }

            try
            {
                int eklenen;
                using (SqlConnection conn = new SqlConnection(Veritabani.BaglantiCumlesi))
                {
                    // Aynı adda blok varsa kayıt eklenmez
                    string sql = "INSERT INTO Bloklar (BlokAdi) SELECT @BlokAdi WHERE NOT EXISTS (SELECT 1 FROM Bloklar WHERE BlokAdi = @BlokAdi)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.Add("@BlokAdi", SqlDbType.NVarChar, 10).Value = blokAdi;

                    conn.Open();
                    eklenen = cmd.ExecuteNonQuery();
                }

                if (eklenen == 0)
                {
                    MessageBox.Show("Bu adda bir blok zaten var.");
                    return;
                }

                MessageBox.Show("Blok eklendi.");
                txtBlokAdi.Clear();
                btnListele.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Blok eklenirken hata: " + ex.Message);
            }
        }

        private void btnDaireler_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                try
                {
                    var hucre = dataGridView1.CurrentRow.Cells["BlokID"].Value;

                    if (hucre == null || hucre == DBNull.Value)
                    {
                        MessageBox.Show("Seçilen satırda geçerli bir BlokID yok.");
                        return;
                    }

                    int secilenBlokID = Convert.ToInt32(hucre);
                    DaireForm form = new DaireForm(this, secilenBlokID);
                    form.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gerçek hata:\n" + ex.ToString(), "Detaylı Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
            else
            {
                MessageBox.Show("Lütfen bir blok seçin.");
            }
        }


        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            anaForm.Show();
            this.Close();
        }
    }
}
