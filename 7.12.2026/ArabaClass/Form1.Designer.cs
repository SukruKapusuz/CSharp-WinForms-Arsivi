namespace ArabaClass
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.TextBox txtMusteri;
        private System.Windows.Forms.Label lblPlaka;
        private System.Windows.Forms.TextBox txtPlaka;
        private System.Windows.Forms.Label lblMarkaModel;
        private System.Windows.Forms.TextBox txtMarkaModel;
        private System.Windows.Forms.Label lblGun;
        private System.Windows.Forms.NumericUpDown numGun;
        private System.Windows.Forms.Label lblUcret;
        private System.Windows.Forms.TextBox txtGunlukUcret;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.ListBox lstKiralamalar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        private void InitializeComponent()
        {
            this.lblMusteri = new System.Windows.Forms.Label();
            this.txtMusteri = new System.Windows.Forms.TextBox();
            this.lblPlaka = new System.Windows.Forms.Label();
            this.txtPlaka = new System.Windows.Forms.TextBox();
            this.lblMarkaModel = new System.Windows.Forms.Label();
            this.txtMarkaModel = new System.Windows.Forms.TextBox();
            this.lblGun = new System.Windows.Forms.Label();
            this.numGun = new System.Windows.Forms.NumericUpDown();
            this.lblUcret = new System.Windows.Forms.Label();
            this.txtGunlukUcret = new System.Windows.Forms.TextBox();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.lstKiralamalar = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.numGun)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMusteri
            // 
            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Location = new System.Drawing.Point(36, 35);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(118, 13);
            this.lblMusteri.TabIndex = 0;
            this.lblMusteri.Text = "Müşteri Ad Soyad:";
            // 
            // txtMusteri
            // 
            this.txtMusteri.Location = new System.Drawing.Point(180, 32);
            this.txtMusteri.Name = "txtMusteri";
            this.txtMusteri.Size = new System.Drawing.Size(220, 19);
            this.txtMusteri.TabIndex = 1;
            // 
            // lblPlaka
            // 
            this.lblPlaka.AutoSize = true;
            this.lblPlaka.Location = new System.Drawing.Point(36, 75);
            this.lblPlaka.Name = "lblPlaka";
            this.lblPlaka.Size = new System.Drawing.Size(47, 13);
            this.lblPlaka.TabIndex = 2;
            this.lblPlaka.Text = "Plaka:";
            // 
            // txtPlaka
            // 
            this.txtPlaka.Location = new System.Drawing.Point(180, 72);
            this.txtPlaka.Name = "txtPlaka";
            this.txtPlaka.Size = new System.Drawing.Size(220, 19);
            this.txtPlaka.TabIndex = 3;
            // 
            // lblMarkaModel
            // 
            this.lblMarkaModel.AutoSize = true;
            this.lblMarkaModel.Location = new System.Drawing.Point(36, 115);
            this.lblMarkaModel.Name = "lblMarkaModel";
            this.lblMarkaModel.Size = new System.Drawing.Size(96, 13);
            this.lblMarkaModel.TabIndex = 4;
            this.lblMarkaModel.Text = "Marka / Model:";
            // 
            // txtMarkaModel
            // 
            this.txtMarkaModel.Location = new System.Drawing.Point(180, 112);
            this.txtMarkaModel.Name = "txtMarkaModel";
            this.txtMarkaModel.Size = new System.Drawing.Size(220, 19);
            this.txtMarkaModel.TabIndex = 5;
            // 
            // lblGun
            // 
            this.lblGun.AutoSize = true;
            this.lblGun.Location = new System.Drawing.Point(36, 155);
            this.lblGun.Name = "lblGun";
            this.lblGun.Size = new System.Drawing.Size(75, 13);
            this.lblGun.TabIndex = 6;
            this.lblGun.Text = "Kiralama Gün:";
            // 
            // numGun
            // 
            this.numGun.Location = new System.Drawing.Point(180, 152);
            this.numGun.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numGun.Name = "numGun";
            this.numGun.Size = new System.Drawing.Size(120, 19);
            this.numGun.TabIndex = 7;
            this.numGun.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblUcret
            // 
            this.lblUcret.AutoSize = true;
            this.lblUcret.Location = new System.Drawing.Point(36, 195);
            this.lblUcret.Name = "lblUcret";
            this.lblUcret.Size = new System.Drawing.Size(103, 13);
            this.lblUcret.TabIndex = 8;
            this.lblUcret.Text = "Günlük Ücret (TL):";
            // 
            // txtGunlukUcret
            // 
            this.txtGunlukUcret.Location = new System.Drawing.Point(180, 192);
            this.txtGunlukUcret.Name = "txtGunlukUcret";
            this.txtGunlukUcret.Size = new System.Drawing.Size(220, 19);
            this.txtGunlukUcret.TabIndex = 9;
            // 
            // btnHesapla
            // 
            this.btnHesapla.BackColor = System.Drawing.Color.White;
            this.btnHesapla.Location = new System.Drawing.Point(180, 235);
            this.btnHesapla.Name = "btnHesapla";
            this.btnHesapla.Size = new System.Drawing.Size(220, 36);
            this.btnHesapla.TabIndex = 10;
            this.btnHesapla.Text = "Kiralamayı Hesapla";
            this.btnHesapla.UseVisualStyleBackColor = false;
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);
            // 
            // lblSonuc
            // 
            this.lblSonuc.AutoSize = true;
            this.lblSonuc.Location = new System.Drawing.Point(36, 295);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Size = new System.Drawing.Size(0, 13);
            this.lblSonuc.TabIndex = 11;
            // 
            // lstKiralamalar
            // 
            this.lstKiralamalar.FormattingEnabled = true;
            this.lstKiralamalar.Location = new System.Drawing.Point(430, 35);
            this.lstKiralamalar.Name = "lstKiralamalar";
            this.lstKiralamalar.Size = new System.Drawing.Size(450, 236);
            this.lstKiralamalar.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cyan;
            this.ClientSize = new System.Drawing.Size(933, 450);
            this.Controls.Add(this.lstKiralamalar);
            this.Controls.Add(this.lblSonuc);
            this.Controls.Add(this.btnHesapla);
            this.Controls.Add(this.txtGunlukUcret);
            this.Controls.Add(this.lblUcret);
            this.Controls.Add(this.numGun);
            this.Controls.Add(this.lblGun);
            this.Controls.Add(this.txtMarkaModel);
            this.Controls.Add(this.lblMarkaModel);
            this.Controls.Add(this.txtPlaka);
            this.Controls.Add(this.lblPlaka);
            this.Controls.Add(this.txtMusteri);
            this.Controls.Add(this.lblMusteri);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Form1";
            this.Text = "Araç Kiralama";
            ((System.ComponentModel.ISupportInitialize)(this.numGun)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}