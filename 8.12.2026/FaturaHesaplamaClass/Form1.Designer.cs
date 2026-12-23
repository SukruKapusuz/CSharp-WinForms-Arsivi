namespace FaturaHesaplamaClass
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
            txtİlkFatura = new TextBox();
            txtİkinciFatura = new TextBox();
            txtBirimFiyatı = new TextBox();
            btnHesapla = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblSonuc = new Label();
            SuspendLayout();
            // 
            // txtİlkFatura
            // 
            txtİlkFatura.Location = new Point(177, 26);
            txtİlkFatura.Name = "txtİlkFatura";
            txtİlkFatura.Size = new Size(90, 29);
            txtİlkFatura.TabIndex = 0;
            // 
            // txtİkinciFatura
            // 
            txtİkinciFatura.Location = new Point(177, 61);
            txtİkinciFatura.Name = "txtİkinciFatura";
            txtİkinciFatura.Size = new Size(90, 29);
            txtİkinciFatura.TabIndex = 0;
            // 
            // txtBirimFiyatı
            // 
            txtBirimFiyatı.Location = new Point(177, 96);
            txtBirimFiyatı.Name = "txtBirimFiyatı";
            txtBirimFiyatı.Size = new Size(90, 29);
            txtBirimFiyatı.TabIndex = 0;
            // 
            // btnHesapla
            // 
            btnHesapla.Location = new Point(111, 236);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(90, 40);
            btnHesapla.TabIndex = 1;
            btnHesapla.Text = "Hesapla";
            btnHesapla.UseVisualStyleBackColor = true;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 34);
            label1.Name = "label1";
            label1.Size = new Size(163, 21);
            label1.TabIndex = 2;
            label1.Text = "İlk Endeksi Giriniz....:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 69);
            label2.Name = "label2";
            label2.Size = new Size(160, 21);
            label2.TabIndex = 2;
            label2.Text = "Son Endeksi Giriniz.:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 101);
            label3.Name = "label3";
            label3.Size = new Size(157, 21);
            label3.TabIndex = 2;
            label3.Text = "Birim Fiyatı..............:";
      
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(7, 144);
            label4.Name = "label4";
            label4.Size = new Size(158, 21);
            label4.TabIndex = 2;
            label4.Text = "Fatura Ücreti............:";
            
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(174, 144);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(0, 21);
            lblSonuc.TabIndex = 2;

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RoyalBlue;
            ClientSize = new Size(353, 335);
            Controls.Add(lblSonuc);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnHesapla);
            Controls.Add(txtBirimFiyatı);
            Controls.Add(txtİkinciFatura);
            Controls.Add(txtİlkFatura);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Fatura Hesap";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtİlkFatura;
        private TextBox txtİkinciFatura;
        private TextBox txtBirimFiyatı;
        private Button btnHesapla;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblSonuc;
    }
}
