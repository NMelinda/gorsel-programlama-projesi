namespace SiteYonetimiOtomasyonu
{
    partial class RaporlamaForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblToplamAidat = new System.Windows.Forms.Label();
            this.cmbBloklar = new System.Windows.Forms.ComboBox();
            this.btnToplamAidat = new System.Windows.Forms.Button();
            this.btnOdemeYok = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnBlokAidat = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnGrafik = new System.Windows.Forms.Button();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.lblYil = new System.Windows.Forms.Label();
            this.cmbYil = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblToplamAidat
            // 
            this.lblToplamAidat.AutoSize = true;
            this.lblToplamAidat.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblToplamAidat.ForeColor = System.Drawing.Color.Green;
            this.lblToplamAidat.Location = new System.Drawing.Point(12, 126);
            this.lblToplamAidat.Name = "lblToplamAidat";
            this.lblToplamAidat.Size = new System.Drawing.Size(11, 13);
            this.lblToplamAidat.TabIndex = 0;
            this.lblToplamAidat.Text = "-";
            // 
            // cmbBloklar
            // 
            this.cmbBloklar.FormattingEnabled = true;
            this.cmbBloklar.Location = new System.Drawing.Point(52, 6);
            this.cmbBloklar.Name = "cmbBloklar";
            this.cmbBloklar.Size = new System.Drawing.Size(100, 21);
            this.cmbBloklar.TabIndex = 1;
            // 
            // btnToplamAidat
            // 
            this.btnToplamAidat.Location = new System.Drawing.Point(15, 62);
            this.btnToplamAidat.Name = "btnToplamAidat";
            this.btnToplamAidat.Size = new System.Drawing.Size(271, 23);
            this.btnToplamAidat.TabIndex = 2;
            this.btnToplamAidat.Text = "Toplam Ödenen Aidat";
            this.btnToplamAidat.UseVisualStyleBackColor = true;
            this.btnToplamAidat.Click += new System.EventHandler(this.btnToplamAidat_Click_1);
            // 
            // btnOdemeYok
            // 
            this.btnOdemeYok.Location = new System.Drawing.Point(15, 91);
            this.btnOdemeYok.Name = "btnOdemeYok";
            this.btnOdemeYok.Size = new System.Drawing.Size(185, 23);
            this.btnOdemeYok.TabIndex = 3;
            this.btnOdemeYok.Text = "Ödenmeyen Aidatlar";
            this.btnOdemeYok.UseVisualStyleBackColor = true;
            this.btnOdemeYok.Click += new System.EventHandler(this.btnOdemeYok_Click_1);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(15, 145);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(773, 293);
            this.dataGridView1.TabIndex = 4;
            // 
            // btnBlokAidat
            // 
            this.btnBlokAidat.Location = new System.Drawing.Point(15, 33);
            this.btnBlokAidat.Name = "btnBlokAidat";
            this.btnBlokAidat.Size = new System.Drawing.Size(271, 23);
            this.btnBlokAidat.TabIndex = 5;
            this.btnBlokAidat.Text = "Blok Bazlı Aidat";
            this.btnBlokAidat.UseVisualStyleBackColor = true;
            this.btnBlokAidat.Click += new System.EventHandler(this.btnBlokAidat_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Blok:";
            // 
            // chart1
            // 
            chartArea2.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart1.Legends.Add(legend2);
            this.chart1.Location = new System.Drawing.Point(292, 12);
            this.chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chart1.Series.Add(series2);
            this.chart1.Size = new System.Drawing.Size(496, 113);
            this.chart1.TabIndex = 7;
            this.chart1.Text = "chart1";
            // 
            // btnGrafik
            // 
            this.btnGrafik.Location = new System.Drawing.Point(206, 91);
            this.btnGrafik.Name = "btnGrafik";
            this.btnGrafik.Size = new System.Drawing.Size(80, 23);
            this.btnGrafik.TabIndex = 8;
            this.btnGrafik.Text = "Grafiği Getir";
            this.btnGrafik.UseVisualStyleBackColor = true;
            this.btnGrafik.Click += new System.EventHandler(this.btnGrafik_Click_1);
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.Location = new System.Drawing.Point(206, 116);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(80, 23);
            this.btnAnaSayfa.TabIndex = 9;
            this.btnAnaSayfa.Text = "Geri Dön";
            this.btnAnaSayfa.UseVisualStyleBackColor = true;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);
            // 
            // lblYil
            // 
            this.lblYil.AutoSize = true;
            this.lblYil.Location = new System.Drawing.Point(168, 9);
            this.lblYil.Name = "lblYil";
            this.lblYil.Size = new System.Drawing.Size(21, 13);
            this.lblYil.TabIndex = 10;
            this.lblYil.Text = "Yıl:";
            // 
            // cmbYil
            // 
            this.cmbYil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYil.FormattingEnabled = true;
            this.cmbYil.Location = new System.Drawing.Point(206, 6);
            this.cmbYil.Name = "cmbYil";
            this.cmbYil.Size = new System.Drawing.Size(80, 21);
            this.cmbYil.TabIndex = 11;
            // 
            // RaporlamaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cmbYil);
            this.Controls.Add(this.lblYil);
            this.Controls.Add(this.btnAnaSayfa);
            this.Controls.Add(this.btnGrafik);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnBlokAidat);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnOdemeYok);
            this.Controls.Add(this.btnToplamAidat);
            this.Controls.Add(this.cmbBloklar);
            this.Controls.Add(this.lblToplamAidat);
            this.Name = "RaporlamaForm";
            this.Text = "RaporlamaForm";
            this.Load += new System.EventHandler(this.RaporlamaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblToplamAidat;
        private System.Windows.Forms.ComboBox cmbBloklar;
        private System.Windows.Forms.Button btnToplamAidat;
        private System.Windows.Forms.Button btnOdemeYok;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnBlokAidat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btnGrafik;
        private System.Windows.Forms.Button btnAnaSayfa;
        private System.Windows.Forms.Label lblYil;
        private System.Windows.Forms.ComboBox cmbYil;
    }
}