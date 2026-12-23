namespace SiteYonetimiOtomasyonu
{
    partial class BloklarForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnListele = new System.Windows.Forms.Button();
            this.btnDaireler = new System.Windows.Forms.Button();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.lblBlokAdi = new System.Windows.Forms.Label();
            this.txtBlokAdi = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridView1.Location = new System.Drawing.Point(0, 41);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(800, 409);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnListele
            // 
            this.btnListele.Location = new System.Drawing.Point(12, 12);
            this.btnListele.Name = "btnListele";
            this.btnListele.Size = new System.Drawing.Size(92, 23);
            this.btnListele.TabIndex = 1;
            this.btnListele.Text = "Blokları Listele";
            this.btnListele.UseVisualStyleBackColor = true;
            this.btnListele.Click += new System.EventHandler(this.btnListele_Click);
            // 
            // btnDaireler
            // 
            this.btnDaireler.Location = new System.Drawing.Point(122, 12);
            this.btnDaireler.Name = "btnDaireler";
            this.btnDaireler.Size = new System.Drawing.Size(75, 23);
            this.btnDaireler.TabIndex = 2;
            this.btnDaireler.Text = "Daireler";
            this.btnDaireler.UseVisualStyleBackColor = true;
            this.btnDaireler.Click += new System.EventHandler(this.btnDaireler_Click);
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.Location = new System.Drawing.Point(708, 12);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(80, 23);
            this.btnAnaSayfa.TabIndex = 17;
            this.btnAnaSayfa.Text = "Geri Dön";
            this.btnAnaSayfa.UseVisualStyleBackColor = true;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);
            // 
            // lblBlokAdi
            // 
            this.lblBlokAdi.AutoSize = true;
            this.lblBlokAdi.Location = new System.Drawing.Point(230, 17);
            this.lblBlokAdi.Name = "lblBlokAdi";
            this.lblBlokAdi.Size = new System.Drawing.Size(49, 13);
            this.lblBlokAdi.TabIndex = 3;
            this.lblBlokAdi.Text = "Blok Adı:";
            // 
            // txtBlokAdi
            // 
            this.txtBlokAdi.Location = new System.Drawing.Point(285, 13);
            this.txtBlokAdi.MaxLength = 10;
            this.txtBlokAdi.Name = "txtBlokAdi";
            this.txtBlokAdi.Size = new System.Drawing.Size(100, 20);
            this.txtBlokAdi.TabIndex = 4;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(395, 12);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(75, 23);
            this.btnKaydet.TabIndex = 5;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // BloklarForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.txtBlokAdi);
            this.Controls.Add(this.lblBlokAdi);
            this.Controls.Add(this.btnAnaSayfa);
            this.Controls.Add(this.btnDaireler);
            this.Controls.Add(this.btnListele);
            this.Controls.Add(this.dataGridView1);
            this.Name = "BloklarForm";
            this.Text = "BloklarForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnListele;
        private System.Windows.Forms.Button btnDaireler;
        private System.Windows.Forms.Button btnAnaSayfa;
        private System.Windows.Forms.Label lblBlokAdi;
        private System.Windows.Forms.TextBox txtBlokAdi;
        private System.Windows.Forms.Button btnKaydet;
    }
}