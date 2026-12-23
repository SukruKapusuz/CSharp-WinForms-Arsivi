namespace OkulOgrenci
{
    partial class LoginForm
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
            btnGiris = new Button();
            txtAd = new TextBox();
            txtParola = new TextBox();
            label2 = new Label();
            label3 = new Label();
            btnHesapOlustur = new Button();
            SuspendLayout();
            // 
            // btnGiris
            // 
            btnGiris.Location = new Point(148, 241);
            btnGiris.Margin = new Padding(5, 5, 5, 5);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(129, 73);
            btnGiris.TabIndex = 0;
            btnGiris.Text = "Giriş";
            btnGiris.UseVisualStyleBackColor = true;
            // 
            // txtAd
            // 
            txtAd.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            txtAd.Location = new Point(228, 70);
            txtAd.Margin = new Padding(5, 5, 5, 5);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(169, 34);
            txtAd.TabIndex = 1;
            // 
            // txtParola
            // 
            txtParola.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            txtParola.Location = new Point(228, 131);
            txtParola.Margin = new Padding(5, 5, 5, 5);
            txtParola.Name = "txtParola";
            txtParola.PasswordChar = '*';
            txtParola.Size = new Size(169, 34);
            txtParola.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(93, 87);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(116, 23);
            label2.TabIndex = 2;
            label2.Text = "Kullanıcı Adı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(149, 143);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(65, 23);
            label3.TabIndex = 2;
            label3.Text = "Parola";
            // 
            // btnHesapOlustur
            // 
            btnHesapOlustur.Location = new Point(312, 241);
            btnHesapOlustur.Margin = new Padding(5, 5, 5, 5);
            btnHesapOlustur.Name = "btnHesapOlustur";
            btnHesapOlustur.Size = new Size(129, 73);
            btnHesapOlustur.TabIndex = 0;
            btnHesapOlustur.Text = "Hesap Oluştur";
            btnHesapOlustur.UseVisualStyleBackColor = true;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(12F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Cyan;
            ClientSize = new Size(599, 399);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtParola);
            Controls.Add(txtAd);
            Controls.Add(btnHesapOlustur);
            Controls.Add(btnGiris);
            Font = new Font("Times New Roman", 15F, FontStyle.Bold, GraphicsUnit.Point, 162);
            ForeColor = SystemColors.ControlDarkDark;
            Margin = new Padding(5, 5, 5, 5);
            Name = "LoginForm";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGiris;
        private TextBox txtAd;
        private TextBox txtParola;
        private Label label2;
        private Label label3;
        private Button btnHesapOlustur;
    }
}