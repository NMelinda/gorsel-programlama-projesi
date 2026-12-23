using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SiteYonetimiOtomasyonu
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Şu anda bu olay kullanılmıyor ancak hata almamak için tanımladık.
        }

        private void btnBloklar_Click_1(object sender, EventArgs e)
        {
            BloklarForm form = new BloklarForm(this);
            form.Show();
            this.Hide();
        }

        private void btnDaireler_Click_1(object sender, EventArgs e)
        {
            DaireForm form = new DaireForm(this);
            form.Show();
            this.Hide();
        }

        private void btnAidat_Click_1(object sender, EventArgs e)
        {
            AidatForm form = new AidatForm(this);
            form.Show();
            this.Hide();
        }

        private void btnPersonel_Click_1(object sender, EventArgs e)
        {
            PersonelForm form = new PersonelForm(this);
            form.Show();
            this.Hide();
        }

        private void btnVardiya_Click_1(object sender, EventArgs e)
        {
            GuvenlikVardiyaForm form = new GuvenlikVardiyaForm(this);
            form.Show();
            this.Hide();
        }

        private void btnRaporlama_Click_1(object sender, EventArgs e)
        {
            RaporlamaForm form = new RaporlamaForm(this);
            form.Show();
            this.Hide();
        }

        private void btnGider_Click(object sender, EventArgs e)
        {
            GiderForm form = new GiderForm(this);
            form.Show();
            this.Hide();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
