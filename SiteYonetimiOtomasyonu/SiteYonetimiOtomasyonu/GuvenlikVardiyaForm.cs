using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SiteYonetimiOtomasyonu
{
    public partial class GuvenlikVardiyaForm : Form
    {
        private Form anaForm;

        public GuvenlikVardiyaForm(Form _anaForm = null)
        {
            InitializeComponent();
            anaForm = _anaForm;

            // Ekran X ile kapatılırsa da önceki ekrana dön; yoksa program gizli açık kalır
            FormClosed += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing)
                    anaForm?.Show();
            };
        }

        private void GuvenlikVardiyaForm_Load(object sender, EventArgs e)
        {
            try
            {
                
                cmbGun.Items.AddRange(new string[] { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" });
                cmbVardiya.Items.AddRange(new string[] { "Gündüz", "Gece" });

                
                string connStr = Veritabani.BaglantiCumlesi;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlDataAdapter da = new SqlDataAdapter("SELECT PersonelID, AdSoyad FROM Personel WHERE Gorev = 'Güvenlik'", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbPersonel.DisplayMember = "AdSoyad";
                    cmbPersonel.ValueMember = "PersonelID";
                    cmbPersonel.DataSource = dt;
                }

                ListeleVardiyalar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Form yüklenirken bir hata oluştu: " + ex.Message);
            }
        }

        private void ListeleVardiyalar()
        {
            try
            {
                string connStr = Veritabani.BaglantiCumlesi;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlDataAdapter da = new SqlDataAdapter(@"
                        SELECT 
                            GV.VardiyaID, 
                            P.AdSoyad AS 'Personel', 
                            GV.Gun, 
                            GV.Vardiya 
                        FROM GuvenlikVardiyalar GV
                        INNER JOIN Personel P ON GV.PersonelID = P.PersonelID", conn);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vardiyalar listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            if (anaForm != null)
            {
                anaForm.Show();
            }
            else
            {
                MainForm main = new MainForm();
                main.Show();
            }
            this.Close();
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            string connStr = Veritabani.BaglantiCumlesi;
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                List<string> conditions = new List<string>();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                if (cmbPersonel.SelectedValue != null)
                {
                    conditions.Add("GV.PersonelID = @PersonelID");
                    cmd.Parameters.AddWithValue("@PersonelID", cmbPersonel.SelectedValue);
                }

                if (!string.IsNullOrWhiteSpace(cmbGun.Text))
                {
                    conditions.Add("GV.Gun = @Gun");
                    cmd.Parameters.AddWithValue("@Gun", cmbGun.Text);
                }

                if (!string.IsNullOrWhiteSpace(cmbVardiya.Text))
                {
                    conditions.Add("GV.Vardiya = @Vardiya");
                    cmd.Parameters.AddWithValue("@Vardiya", cmbVardiya.Text);
                }

                string query = @"
            SELECT GV.VardiyaID, P.AdSoyad, GV.Gun, GV.Vardiya
            FROM GuvenlikVardiyalar GV
            INNER JOIN Personel P ON GV.PersonelID = P.PersonelID";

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



        private void btnEkle_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (cmbPersonel.SelectedValue == null || cmbGun.SelectedItem == null || cmbVardiya.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen tüm alanları doldurun.");
                    return;
                }

                int personelID = Convert.ToInt32(cmbPersonel.SelectedValue);
                string gun = cmbGun.SelectedItem.ToString();
                string vardiya = cmbVardiya.SelectedItem.ToString();

                string connStr = Veritabani.BaglantiCumlesi;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("INSERT INTO GuvenlikVardiyalar (PersonelID, Gun, Vardiya) VALUES (@PersonelID, @Gun, @Vardiya)", conn);
                    cmd.Parameters.AddWithValue("@PersonelID", personelID);
                    cmd.Parameters.AddWithValue("@Gun", gun);
                    cmd.Parameters.AddWithValue("@Vardiya", vardiya);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Vardiya başarıyla eklendi.");
                ListeleVardiyalar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Vardiya eklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}
