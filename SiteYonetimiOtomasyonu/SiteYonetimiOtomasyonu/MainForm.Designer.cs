namespace SiteYonetimiOtomasyonu
{
    partial class MainForm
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnBloklar = new System.Windows.Forms.Button();
            this.btnDaireler = new System.Windows.Forms.Button();
            this.btnAidat = new System.Windows.Forms.Button();
            this.btnPersonel = new System.Windows.Forms.Button();
            this.btnVardiya = new System.Windows.Forms.Button();
            this.btnRaporlama = new System.Windows.Forms.Button();
            this.btnGider = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.btnGider, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnBloklar, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnDaireler, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnAidat, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnPersonel, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnVardiya, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnRaporlama, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnCikis, 2, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1067, 692);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // btnBloklar
            // 
            this.btnBloklar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBloklar.Location = new System.Drawing.Point(4, 5);
            this.btnBloklar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnBloklar.Name = "btnBloklar";
            this.btnBloklar.Size = new System.Drawing.Size(347, 220);
            this.btnBloklar.TabIndex = 0;
            this.btnBloklar.Text = "🏢 Bloklar Yönetimi";
            this.btnBloklar.UseVisualStyleBackColor = true;
            this.btnBloklar.Click += new System.EventHandler(this.btnBloklar_Click_1);
            // 
            // btnDaireler
            // 
            this.btnDaireler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDaireler.Location = new System.Drawing.Point(359, 5);
            this.btnDaireler.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDaireler.Name = "btnDaireler";
            this.btnDaireler.Size = new System.Drawing.Size(347, 220);
            this.btnDaireler.TabIndex = 1;
            this.btnDaireler.Text = "🚪 Daire Yönetimi";
            this.btnDaireler.UseVisualStyleBackColor = true;
            this.btnDaireler.Click += new System.EventHandler(this.btnDaireler_Click_1);
            // 
            // btnAidat
            // 
            this.btnAidat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAidat.Location = new System.Drawing.Point(714, 5);
            this.btnAidat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAidat.Name = "btnAidat";
            this.btnAidat.Size = new System.Drawing.Size(349, 220);
            this.btnAidat.TabIndex = 2;
            this.btnAidat.Text = "💰 Aidat İşlemleri";
            this.btnAidat.UseVisualStyleBackColor = true;
            this.btnAidat.Click += new System.EventHandler(this.btnAidat_Click_1);
            // 
            // btnPersonel
            // 
            this.btnPersonel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPersonel.Location = new System.Drawing.Point(4, 235);
            this.btnPersonel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPersonel.Name = "btnPersonel";
            this.btnPersonel.Size = new System.Drawing.Size(347, 220);
            this.btnPersonel.TabIndex = 3;
            this.btnPersonel.Text = "👥 Personel Yönetimi";
            this.btnPersonel.UseVisualStyleBackColor = true;
            this.btnPersonel.Click += new System.EventHandler(this.btnPersonel_Click_1);
            // 
            // btnVardiya
            // 
            this.btnVardiya.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVardiya.Location = new System.Drawing.Point(359, 235);
            this.btnVardiya.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnVardiya.Name = "btnVardiya";
            this.btnVardiya.Size = new System.Drawing.Size(347, 220);
            this.btnVardiya.TabIndex = 4;
            this.btnVardiya.Text = "🛡️ Güvenlik Vardiyası";
            this.btnVardiya.UseVisualStyleBackColor = true;
            this.btnVardiya.Click += new System.EventHandler(this.btnVardiya_Click_1);
            // 
            // btnRaporlama
            // 
            this.btnRaporlama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRaporlama.Location = new System.Drawing.Point(714, 235);
            this.btnRaporlama.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRaporlama.Name = "btnRaporlama";
            this.btnRaporlama.Size = new System.Drawing.Size(349, 220);
            this.btnRaporlama.TabIndex = 5;
            this.btnRaporlama.Text = "📊 Raporlama ve Grafikler";
            this.btnRaporlama.UseVisualStyleBackColor = true;
            this.btnRaporlama.Click += new System.EventHandler(this.btnRaporlama_Click_1);
            // 
            // btnGider
            // 
            this.btnGider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGider.Location = new System.Drawing.Point(4, 465);
            this.btnGider.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnGider.Name = "btnGider";
            this.btnGider.Size = new System.Drawing.Size(347, 222);
            this.btnGider.TabIndex = 7;
            this.btnGider.Text = "📉 Giderler";
            this.btnGider.UseVisualStyleBackColor = true;
            this.btnGider.Click += new System.EventHandler(this.btnGider_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCikis.Location = new System.Drawing.Point(714, 465);
            this.btnCikis.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(349, 222);
            this.btnCikis.TabIndex = 9;
            this.btnCikis.Text = "❌ Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1067, 692);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.Text = "Ana Sayfa";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btnBloklar;
        private System.Windows.Forms.Button btnDaireler;
        private System.Windows.Forms.Button btnAidat;
        private System.Windows.Forms.Button btnPersonel;
        private System.Windows.Forms.Button btnVardiya;
        private System.Windows.Forms.Button btnRaporlama;
        private System.Windows.Forms.Button btnGider;
        private System.Windows.Forms.Button btnCikis;
    }
}