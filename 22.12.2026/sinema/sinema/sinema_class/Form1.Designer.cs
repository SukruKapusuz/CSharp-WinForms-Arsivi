namespace sinema_class
{
    partial class SinemaForm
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
            label1 = new Label();
            label2 = new Label();
            cmbBiletTuru = new ComboBox();
            cmbFilm = new ComboBox();
            btnSatisEkle = new Button();
            label3 = new Label();
            cmbBltAd = new ComboBox();
            lstEkran = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 53);
            label1.Name = "label1";
            label1.Size = new Size(62, 19);
            label1.TabIndex = 1;
            label1.Text = "Film adı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 117);
            label2.Name = "label2";
            label2.Size = new Size(77, 19);
            label2.TabIndex = 1;
            label2.Text = "Bilet adeti";
            label2.Click += label2_Click;
            // 
            // cmbBiletTuru
            // 
            cmbBiletTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBiletTuru.FormattingEnabled = true;
            cmbBiletTuru.Items.AddRange(new object[] { "Tam", "Öğrenci", "Vip" });
            cmbBiletTuru.Location = new Point(106, 80);
            cmbBiletTuru.Name = "cmbBiletTuru";
            cmbBiletTuru.Size = new Size(114, 25);
            cmbBiletTuru.TabIndex = 2;
            // 
            // cmbFilm
            // 
            cmbFilm.BackColor = Color.White;
            cmbFilm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilm.FormattingEnabled = true;
            cmbFilm.Items.AddRange(new object[] { "Spiderman 1", "Spiderman 2", "Spiderman 3", "Spiderman 4", "Spiderman 5" });
            cmbFilm.Location = new Point(106, 47);
            cmbFilm.Name = "cmbFilm";
            cmbFilm.Size = new Size(114, 25);
            cmbFilm.TabIndex = 3;
            // 
            // btnSatisEkle
            // 
            btnSatisEkle.Location = new Point(109, 172);
            btnSatisEkle.Name = "btnSatisEkle";
            btnSatisEkle.Size = new Size(86, 26);
            btnSatisEkle.TabIndex = 4;
            btnSatisEkle.Text = "Ekle";
            btnSatisEkle.UseVisualStyleBackColor = true;
            btnSatisEkle.Click += btnSatisEkle_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 86);
            label3.Name = "label3";
            label3.Size = new Size(76, 19);
            label3.TabIndex = 1;
            label3.Text = "Bilet  Türü";
            label3.Click += label2_Click;
            // 
            // cmbBltAd
            // 
            cmbBltAd.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBltAd.FormattingEnabled = true;
            cmbBltAd.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            cmbBltAd.Location = new Point(106, 114);
            cmbBltAd.Name = "cmbBltAd";
            cmbBltAd.Size = new Size(114, 25);
            cmbBltAd.TabIndex = 5;
            // 
            // lstEkran
            // 
            lstEkran.BackColor = SystemColors.InactiveCaption;
            lstEkran.FormattingEnabled = true;
            lstEkran.ItemHeight = 17;
            lstEkran.Location = new Point(226, 46);
            lstEkran.Name = "lstEkran";
            lstEkran.Size = new Size(494, 276);
            lstEkran.TabIndex = 6;
            // 
            // SinemaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 128);
            ClientSize = new Size(743, 341);
            Controls.Add(lstEkran);
            Controls.Add(cmbBltAd);
            Controls.Add(btnSatisEkle);
            Controls.Add(cmbFilm);
            Controls.Add(cmbBiletTuru);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "SinemaForm";
            Text = "Sinema Bilet Ücreti";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFilm;
        private Label label1;
        private Label label2;
        private ComboBox cmbBiletTuru;
        private ComboBox cmbFilm;
        private Button btnSatisEkle;
        private Label label3;
        private ComboBox cmbBltAd;
        private ListBox lstEkran;
    }
}
