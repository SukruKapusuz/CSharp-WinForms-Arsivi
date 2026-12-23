namespace KütüphaneKlass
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
            txtKitapAdi = new TextBox();
            txtGecikmeGunu = new TextBox();
            lblKitapAdi = new Label();
            lblGecikmeGunu = new Label();
            btnHesapla = new Button();
            lblSonuc = new Label();
            label1 = new Label();
            txtGunlukCeza = new TextBox();
            SuspendLayout();
            // 
            // txtKitapAdi
            // 
            txtKitapAdi.Location = new Point(180, 44);
            txtKitapAdi.Margin = new Padding(4);
            txtKitapAdi.Name = "txtKitapAdi";
            txtKitapAdi.Size = new Size(240, 26);
            txtKitapAdi.TabIndex = 1;
            txtKitapAdi.TextChanged += txtKitapAdi_TextChanged;
            // 
            // txtGecikmeGunu
            // 
            txtGecikmeGunu.Location = new Point(180, 108);
            txtGecikmeGunu.Margin = new Padding(4);
            txtGecikmeGunu.Name = "txtGecikmeGunu";
            txtGecikmeGunu.Size = new Size(240, 26);
            txtGecikmeGunu.TabIndex = 3;
            // 
            // lblKitapAdi
            // 
            lblKitapAdi.AutoSize = true;
            lblKitapAdi.Location = new Point(51, 57);
            lblKitapAdi.Margin = new Padding(4, 0, 4, 0);
            lblKitapAdi.Name = "lblKitapAdi";
            lblKitapAdi.Size = new Size(77, 19);
            lblKitapAdi.TabIndex = 0;
            lblKitapAdi.Text = "Kitap Adı:";
            // 
            // lblGecikmeGunu
            // 
            lblGecikmeGunu.AutoSize = true;
            lblGecikmeGunu.Location = new Point(51, 111);
            lblGecikmeGunu.Margin = new Padding(4, 0, 4, 0);
            lblGecikmeGunu.Name = "lblGecikmeGunu";
            lblGecikmeGunu.Size = new Size(114, 19);
            lblGecikmeGunu.TabIndex = 2;
            lblGecikmeGunu.Text = "Gecikme Günü:";
            // 
            // btnHesapla
            // 
            btnHesapla.Location = new Point(194, 184);
            btnHesapla.Margin = new Padding(4);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(202, 41);
            btnHesapla.TabIndex = 4;
            btnHesapla.Text = "Gecikme Hesapla";
            btnHesapla.UseVisualStyleBackColor = true;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSonuc.Location = new Point(405, 44);
            lblSonuc.Margin = new Padding(4, 0, 4, 0);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(0, 19);
            lblSonuc.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 153);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(160, 19);
            label1.TabIndex = 2;
            label1.Text = "gecikme tutarı(günlük)";
            // 
            // txtGunlukCeza
            // 
            txtGunlukCeza.Location = new Point(219, 146);
            txtGunlukCeza.Margin = new Padding(4);
            txtGunlukCeza.Name = "txtGunlukCeza";
            txtGunlukCeza.Size = new Size(201, 26);
            txtGunlukCeza.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(694, 323);
            Controls.Add(btnHesapla);
            Controls.Add(txtGunlukCeza);
            Controls.Add(txtGecikmeGunu);
            Controls.Add(label1);
            Controls.Add(lblSonuc);
            Controls.Add(lblGecikmeGunu);
            Controls.Add(txtKitapAdi);
            Controls.Add(lblKitapAdi);
            Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Kütüphane Gecikme Takip";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKitapAdi;
        private TextBox txtGecikmeGunu;
        private Label lblKitapAdi;
        private Label lblGecikmeGunu;
        private Button btnHesapla;
        private Label lblSonuc;
        private Label label1;
        private TextBox txtGunlukCeza;
    }
}
