namespace otelRezervasyon
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtMisafirAdi = new TextBox();
            txtGeceSayisi = new TextBox();
            cmbOdaTipi = new ComboBox();
            btnRezervasyonEkle = new Button();
            lstRezervasyonlar = new ListBox();
            lblSonuc = new Label();
            SuspendLayout();
            // 
            // txtMisafirAdi
            // 
            txtMisafirAdi.Location = new Point(50, 30);
            txtMisafirAdi.Name = "txtMisafirAdi";
            txtMisafirAdi.PlaceholderText = "Misafir Adı";
            txtMisafirAdi.Size = new Size(160, 23);
            txtMisafirAdi.TabIndex = 0;
            // 
            // txtGeceSayisi
            // 
            txtGeceSayisi.Location = new Point(50, 65);
            txtGeceSayisi.Name = "txtGeceSayisi";
            txtGeceSayisi.PlaceholderText = "Gece Sayısı";
            txtGeceSayisi.Size = new Size(160, 23);
            txtGeceSayisi.TabIndex = 1;
            // 
            // cmbOdaTipi
            // 
            cmbOdaTipi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOdaTipi.FormattingEnabled = true;
            cmbOdaTipi.Items.AddRange(new object[] { "Standart Oda", "Deluxe Oda", "Süit Oda" });
            cmbOdaTipi.Location = new Point(50, 100);
            cmbOdaTipi.Name = "cmbOdaTipi";
            cmbOdaTipi.Size = new Size(160, 23);
            cmbOdaTipi.TabIndex = 2;
            // 
            // btnRezervasyonEkle
            // 
            btnRezervasyonEkle.Location = new Point(50, 140);
            btnRezervasyonEkle.Name = "btnRezervasyonEkle";
            btnRezervasyonEkle.Size = new Size(160, 35);
            btnRezervasyonEkle.TabIndex = 3;
            btnRezervasyonEkle.Text = "Rezervasyon Ekle";
            btnRezervasyonEkle.UseVisualStyleBackColor = true;
            btnRezervasyonEkle.Click += btnRezervasyonEkle_Click;
            // 
            // lstRezervasyonlar
            // 
            lstRezervasyonlar.FormattingEnabled = true;
            lstRezervasyonlar.ItemHeight = 15;
            lstRezervasyonlar.Location = new Point(250, 30);
            lstRezervasyonlar.Name = "lstRezervasyonlar";
            lstRezervasyonlar.Size = new Size(480, 229);
            lstRezervasyonlar.TabIndex = 4;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(250, 275);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(79, 15);
            lblSonuc.TabIndex = 5;
            lblSonuc.Text = "Sonuç Detayı:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 400);
            Controls.Add(lblSonuc);
            Controls.Add(lstRezervasyonlar);
            Controls.Add(btnRezervasyonEkle);
            Controls.Add(cmbOdaTipi);
            Controls.Add(txtGeceSayisi);
            Controls.Add(txtMisafirAdi);
            Name = "Form1";
            Text = "Otel Rezervasyon Sistemi";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMisafirAdi;
        private TextBox txtGeceSayisi;
        private ComboBox cmbOdaTipi;
        private Button btnRezervasyonEkle;
        private ListBox lstRezervasyonlar;
        private Label lblSonuc;
    }
}
