using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SiteYonetimiOtomasyonu
{
    public partial class PersonelForm : Form
    {
        private Form anaForm;

        public PersonelForm(Form _anaForm)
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

        private void PersonelForm_Load(object sender, EventArgs e)
        {
            string connStr = Veritabani.BaglantiCumlesi;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Bloklar", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbBloklar.DisplayMember = "BlokAdi";
                cmbBloklar.ValueMember = "BlokID";
                cmbBloklar.DataSource = dt;
            }

            ListelePersonel();
        }

        private void ListelePersonel()
        {
            string connStr = Veritabani.BaglantiCumlesi;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Personel", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            anaForm.Show();   
            this.Close();     
        }

        private void btnEkle_Click_1(object sender, EventArgs e)
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string gorev = txtGorev.Text.Trim();
            int? blokID = cmbBloklar.SelectedValue as int?;

            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(gorev))
            {
                MessageBox.Show("Lütfen ad-soyad ve görev alanlarını doldurun.");
                return;
            }

            string connStr = Veritabani.BaglantiCumlesi;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO Personel (AdSoyad, Gorev, BlokID) VALUES (@AdSoyad, @Gorev, @BlokID)", conn);
                cmd.Parameters.AddWithValue("@AdSoyad", adSoyad);
                cmd.Parameters.AddWithValue("@Gorev", gorev);
                cmd.Parameters.AddWithValue("@BlokID", (object)blokID ?? DBNull.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Personel eklendi.");
            ListelePersonel();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            string connStr = Veritabani.BaglantiCumlesi;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                List<string> conditions = new List<string>();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                
                if (!string.IsNullOrWhiteSpace(txtAdSoyad.Text))
                {
                    conditions.Add("AdSoyad LIKE @AdSoyad");
                    cmd.Parameters.AddWithValue("@AdSoyad", "%" + txtAdSoyad.Text.Trim() + "%");
                }

                
                if (!string.IsNullOrWhiteSpace(txtGorev.Text))
                {
                    conditions.Add("Gorev LIKE @Gorev");
                    cmd.Parameters.AddWithValue("@Gorev", "%" + txtGorev.Text.Trim() + "%");
                }

                
                if (cmbBloklar.SelectedValue != null)
                {
                    conditions.Add("BlokID = @BlokID");
                    cmd.Parameters.AddWithValue("@BlokID", cmbBloklar.SelectedValue);
                }

                string query = "SELECT * FROM Personel";

                if (conditions.Count > 0)
                {
                    query += " WHERE " + string.Join(" AND ", conditions);
                }

                cmd.CommandText = query;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

    }
}
