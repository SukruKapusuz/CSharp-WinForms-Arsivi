namespace otoparkSistemiClass
{
    partial class Otopark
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
            txtPlaka = new TextBox();
            txtSaat = new TextBox();
            txtSaatlikUcret = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnHesapla = new Button();
            lblSonuc = new Label();
            SuspendLayout();
            // 
            // txtPlaka
            // 
            txtPlaka.Location = new Point(155, 35);
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(140, 23);
            txtPlaka.TabIndex = 1;
            // 
            // txtSaat
            // 
            txtSaat.Location = new Point(155, 70);
            txtSaat.Name = "txtSaat";
            txtSaat.Size = new Size(140, 23);
            txtSaat.TabIndex = 3;
            // 
            // txtSaatlikUcret
            // 
            txtSaatlikUcret.Location = new Point(155, 105);
            txtSaatlikUcret.Name = "txtSaatlikUcret";
            txtSaatlikUcret.Size = new Size(140, 23);
            txtSaatlikUcret.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 38);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 0;
            label1.Text = "Araç Plakası:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 73);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 2;
            label2.Text = "Kalınan Saat:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 108);
            label3.Name = "label3";
            label3.Size = new Size(99, 15);
            label3.TabIndex = 4;
            label3.Text = "Saatlik Ücret (TL):";
            // 
            // btnHesapla
            // 
            btnHesapla.Location = new Point(155, 150);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(140, 30);
            btnHesapla.TabIndex = 6;
            btnHesapla.Text = "Ücreti Hesapla";
            btnHesapla.UseVisualStyleBackColor = true;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSonuc.Location = new Point(35, 195);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(58, 17);
            lblSonuc.TabIndex = 7;
            lblSonuc.Text = "Sonuç: -";
            // 
            // Otopark
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(343, 278);
            Controls.Add(lblSonuc);
            Controls.Add(btnHesapla);
            Controls.Add(txtSaatlikUcret);
            Controls.Add(label3);
            Controls.Add(txtSaat);
            Controls.Add(label2);
            Controls.Add(txtPlaka);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Otopark";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Otopark Ücreti Hesaplama";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPlaka;
        private TextBox txtSaat;
        private TextBox txtSaatlikUcret;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnHesapla;
        private Label lblSonuc;
    }
}
