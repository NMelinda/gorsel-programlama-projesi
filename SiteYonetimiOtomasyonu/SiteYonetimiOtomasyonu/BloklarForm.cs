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
