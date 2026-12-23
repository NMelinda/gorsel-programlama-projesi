using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SiteYonetimiOtomasyonu
{
    public partial class AidatForm : Form
    {
        private Form anaForm;
        private int? gelenDaireID = null;

        public AidatForm(Form _anaForm, int? daireID = null)
        {
            InitializeComponent();
            anaForm = _anaForm;

            // Ekran X ile kapatılırsa da önceki ekrana dön; yoksa program gizli açık kalır
            FormClosed += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing)
                    anaForm.Show();
            };
            gelenDaireID = daireID;
        }

        private void AidatForm_Load(object sender, EventArgs e)
        {
            try
            {
                string connStr = Veritabani.BaglantiCumlesi;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlCommand cmd = new SqlCommand("SELECT DaireID, DaireNo FROM Daireler", conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    cmbDaireler.DisplayMember = "DaireID";  
                    cmbDaireler.ValueMember = "DaireID";    
                    cmbDaireler.DataSource = dt;
                }

                if (gelenDaireID.HasValue)
                {
                    cmbDaireler.SelectedValue = gelenDaireID.Value;
                    btnListele.PerformClick();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            try
            {
                int daireID = Convert.ToInt32(cmbDaireler.SelectedValue);
                string connStr = Veritabani.BaglantiCumlesi;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT * FROM Aidatlar WHERE DaireID = @DaireID";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@DaireID", daireID);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnOde_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int aidatID = Convert.ToInt32(dataGridView1.CurrentRow.Cells["AidatID"].Value);
                    DateTime odemeTarihi = dtOdemeTarihi.Value;

                    string connStr = Veritabani.BaglantiCumlesi;
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        SqlCommand cmd = new SqlCommand("AidatOde", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@AidatID", aidatID);
                        cmd.Parameters.AddWithValue("@OdemeTarihi", odemeTarihi);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Aidat ödendi.");
                    }

                    btnListele.PerformClick();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ödeme sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            anaForm.Show();
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbDaireler_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
