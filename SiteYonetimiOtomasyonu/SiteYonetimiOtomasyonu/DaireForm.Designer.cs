namespace SiteYonetimiOtomasyonu
{
    partial class DaireForm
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
            this.cmbBloklar = new System.Windows.Forms.ComboBox();
            this.txtDaireNo = new System.Windows.Forms.TextBox();
            this.txtOdaSayisi = new System.Windows.Forms.TextBox();
            this.txtKatNo = new System.Windows.Forms.TextBox();
            this.txtKiraci = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDaireNo = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtEvSahibi = new System.Windows.Forms.TextBox();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.btnAidatDetay = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbBloklar
            // 
            this.cmbBloklar.FormattingEnabled = true;
            this.cmbBloklar.Location = new System.Drawing.Point(53, 5);
            this.cmbBloklar.Name = "cmbBloklar";
            this.cmbBloklar.Size = new System.Drawing.Size(121, 21);
            this.cmbBloklar.TabIndex = 0;
            // 
            // txtDaireNo
            // 
            this.txtDaireNo.Location = new System.Drawing.Point(406, 7);
            this.txtDaireNo.Name = "txtDaireNo";
            this.txtDaireNo.Size = new System.Drawing.Size(100, 20);
            this.txtDaireNo.TabIndex = 1;
            // 
            // txtOdaSayisi
            // 
            this.txtOdaSayisi.Location = new System.Drawing.Point(582, 5);
            this.txtOdaSayisi.Name = "txtOdaSayisi";
            this.txtOdaSayisi.Size = new System.Drawing.Size(100, 20);
            this.txtOdaSayisi.TabIndex = 3;
            // 
            // txtKatNo
            // 
            this.txtKatNo.Location = new System.Drawing.Point(250, 7);
            this.txtKatNo.Name = "txtKatNo";
            this.txtKatNo.Size = new System.Drawing.Size(100, 20);
            this.txtKatNo.TabIndex = 4;
            // 
            // txtKiraci
            // 
            this.txtKiraci.Location = new System.Drawing.Point(243, 43);
            this.txtKiraci.Name = "txtKiraci";
            this.txtKiraci.Size = new System.Drawing.Size(100, 20);
            this.txtKiraci.TabIndex = 5;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(374, 41);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(75, 23);
            this.btnEkle.TabIndex = 6;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.UseVisualStyleBackColor = true;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridView1.Location = new System.Drawing.Point(0, 75);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(800, 375);
            this.dataGridView1.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Bloklar:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(201, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Kat No:";
            // 
            // lblDaireNo
            // 
            this.lblDaireNo.AutoSize = true;
            this.lblDaireNo.Location = new System.Drawing.Point(348, 10);
            this.lblDaireNo.Name = "lblDaireNo";
            this.lblDaireNo.Size = new System.Drawing.Size(52, 13);
            this.lblDaireNo.TabIndex = 10;
            this.lblDaireNo.Text = "Daire No:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(516, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Oda Sayısı:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 46);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Ev Sahibi:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(201, 46);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(36, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Kiracı:";
            // 
            // txtEvSahibi
            // 
            this.txtEvSahibi.Location = new System.Drawing.Point(73, 43);
            this.txtEvSahibi.Name = "txtEvSahibi";
            this.txtEvSahibi.Size = new System.Drawing.Size(100, 20);
            this.txtEvSahibi.TabIndex = 14;
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.Location = new System.Drawing.Point(708, 3);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(80, 23);
            this.btnAnaSayfa.TabIndex = 15;
            this.btnAnaSayfa.Text = "Geri Dön";
            this.btnAnaSayfa.UseVisualStyleBackColor = true;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);
            // 
            // btnAidatDetay
            // 
            this.btnAidatDetay.Location = new System.Drawing.Point(464, 40);
            this.btnAidatDetay.Name = "btnAidatDetay";
            this.btnAidatDetay.Size = new System.Drawing.Size(75, 23);
            this.btnAidatDetay.TabIndex = 16;
            this.btnAidatDetay.Text = "Aidat Detayı";
            this.btnAidatDetay.UseVisualStyleBackColor = true;
            this.btnAidatDetay.Click += new System.EventHandler(this.btnAidatDetay_Click);
            // 
            // DaireForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAidatDetay);
            this.Controls.Add(this.btnAnaSayfa);
            this.Controls.Add(this.txtEvSahibi);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lblDaireNo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtKiraci);
            this.Controls.Add(this.txtKatNo);
            this.Controls.Add(this.txtOdaSayisi);
            this.Controls.Add(this.txtDaireNo);
            this.Controls.Add(this.cmbBloklar);
            this.Name = "DaireForm";
            this.Text = "DaireForm";
            this.Load += new System.EventHandler(this.DaireForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbBloklar;
        private System.Windows.Forms.TextBox txtDaireNo;
        private System.Windows.Forms.TextBox txtOdaSayisi;
        private System.Windows.Forms.TextBox txtKatNo;
        private System.Windows.Forms.TextBox txtKiraci;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDaireNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtEvSahibi;
        private System.Windows.Forms.Button btnAnaSayfa;
        private System.Windows.Forms.Button btnAidatDetay;
    }
}