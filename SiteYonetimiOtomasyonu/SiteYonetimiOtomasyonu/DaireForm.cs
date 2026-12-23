using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SiteYonetimiOtomasyonu
{
    public partial class DaireForm : Form
    {
        private Form anaForm;
        int? blokID = null;

        public DaireForm(Form _anaForm, int? gelenBlokID = null)
        {
            InitializeComponent();
            anaForm = _anaForm;

            // Ekran X ile kapatılırsa da önceki ekrana dön; yoksa program gizli açık kalır
            FormClosed += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing)
                    anaForm.Show();
            };
            blokID = gelenBlokID;
        }

        private void DaireForm_Load(object sender, EventArgs e)
        {
            try
            {
                string connStr = Veritabani.BaglantiCumlesi;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT BlokID, BlokAdi FROM Bloklar", conn);
                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    cmbBloklar.DisplayMember = "BlokAdi";
                    cmbBloklar.ValueMember = "BlokID";
                    cmbBloklar.DataSource = dt;
                }

                ListeleDaireler();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu:\n" + ex.ToString(), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtKatNo.Text, out int katNo))
            {
                MessageBox.Show("Kat numarası geçerli değil.");
                return;
            }

            if (!int.TryParse(txtDaireNo.Text, out int daireNo)) // ✅ lblDaireNo yerine txtDaireNo yapıldı
            {
                MessageBox.Show("Daire numarası geçerli değil.");
                return;
            }

            if (cmbBloklar.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir blok seçin.");
                return;
            }

            int blokID = (int)cmbBloklar.SelectedValue;
            string odaSayisi = txtOdaSayisi.Text.Trim();
            string evSahibi = txtEvSahibi.Text.Trim();
            string kiraci = txtKiraci.Text.Trim();

            string connStr = Veritabani.BaglantiCumlesi;
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "INSERT INTO Daireler (BlokID, KatNo, DaireNo, OdaSayisi, EvSahibi, Kiraci) VALUES (@BlokID, @KatNo, @DaireNo, @OdaSayisi, @EvSahibi, @Kiraci)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@BlokID", blokID);
                    cmd.Parameters.AddWithValue("@KatNo", katNo);
                    cmd.Parameters.AddWithValue("@DaireNo", daireNo);
                    cmd.Parameters.AddWithValue("@OdaSayisi", odaSayisi);
                    cmd.Parameters.AddWithValue("@EvSahibi", evSahibi);
                    cmd.Parameters.AddWithValue("@Kiraci", kiraci);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Yeni daire başarıyla eklendi.");
                ListeleDaireler();

                txtKatNo.Clear();
                txtDaireNo.Clear();
                txtOdaSayisi.Clear();
                txtEvSahibi.Clear();
                txtKiraci.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Daire eklenirken hata:\n" + ex.ToString(), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListeleDaireler()
        {
            string connStr = Veritabani.BaglantiCumlesi;
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "SELECT * FROM Daireler";
                    if (blokID.HasValue)
                        sql += " WHERE BlokID = @BlokID";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    if (blokID.HasValue)
                        cmd.Parameters.AddWithValue("@BlokID", blokID.Value);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri listeleme hatası:\n" + ex.ToString(), "Detaylı Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            anaForm.Show();
            this.Close();
        }

        private void btnAidatDetay_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                var daireIDObj = dataGridView1.CurrentRow.Cells["DaireID"].Value;
                if (daireIDObj != null && int.TryParse(daireIDObj.ToString(), out int daireID))
                {
                    AidatForm aidatForm = new AidatForm(this, daireID);
                    aidatForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Seçili daire geçersiz.");
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir daire seçin.");
            }
        }
    }
}
