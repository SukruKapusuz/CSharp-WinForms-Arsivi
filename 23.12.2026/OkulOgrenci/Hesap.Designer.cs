namespace OkulOgrenci
{
    partial class HesapOl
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
            btnEkle = new Button();
            txtYeniParola = new TextBox();
            txtParola = new TextBox();
            txtAd = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(251, 398);
            btnEkle.Margin = new Padding(5);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(169, 38);
            btnEkle.TabIndex = 0;
            btnEkle.Text = "Hesap Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            // 
            // txtYeniParola
            // 
            txtYeniParola.Location = new Point(196, 166);
            txtYeniParola.Margin = new Padding(5);
            txtYeniParola.Name = "txtYeniParola";
            txtYeniParola.Size = new Size(169, 35);
            txtYeniParola.TabIndex = 1;
            // 
            // txtParola
            // 
            txtParola.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            txtParola.Location = new Point(196, 124);
            txtParola.Margin = new Padding(5);
            txtParola.Name = "txtParola";
            txtParola.PasswordChar = '*';
            txtParola.Size = new Size(169, 34);
            txtParola.TabIndex = 2;
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            txtAd.Location = new Point(196, 82);
            txtAd.Margin = new Padding(5);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(169, 34);
            txtAd.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 128);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(164, 28);
            label3.TabIndex = 4;
            label3.Text = "Parola........................";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 82);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(152, 28);
            label2.TabIndex = 5;
            label2.Text = "Kullanıcı Adı.......";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 173);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(166, 28);
            label1.TabIndex = 4;
            label1.Text = "Parola (yeniden)..";
            label1.Click += label3_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Erkek", "Kız" });
            comboBox1.Location = new Point(196, 271);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(169, 36);
            comboBox1.TabIndex = 6;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(196, 211);
            textBox1.Margin = new Padding(5);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(169, 35);
            textBox1.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 218);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(121, 28);
            label4.TabIndex = 4;
            label4.Text = "Tc Kimlik......";
            label4.Click += label3_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(28, 274);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(133, 28);
            label5.TabIndex = 4;
            label5.Text = "Cinsiyet............";
            label5.Click += label3_Click;
            // 
            // HesapOl
            // 
            AutoScaleDimensions = new SizeF(12F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cyan;
            ClientSize = new Size(665, 450);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtParola);
            Controls.Add(txtAd);
            Controls.Add(textBox1);
            Controls.Add(txtYeniParola);
            Controls.Add(btnEkle);
            Font = new Font("Comic Sans MS", 15F, FontStyle.Regular, GraphicsUnit.Point, 162);
            Margin = new Padding(5);
            Name = "HesapOl";
            Text = "Hesap Oluştur";
            Load += HesapOl_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnEkle;
        private TextBox txtYeniParola;
        private TextBox txtParola;
        private TextBox txtAd;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox comboBox1;
        private TextBox textBox1;
        private Label label4;
        private Label label5;
    }
}