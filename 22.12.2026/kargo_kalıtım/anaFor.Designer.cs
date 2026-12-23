namespace kargo_kalıtım
{
    partial class kargo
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
            txtAd = new TextBox();
            txtKg = new TextBox();
            rdyBtnHiz = new RadioButton();
            rdyBtnNormal = new RadioButton();
            btnHesapla = new Button();
            label1 = new Label();
            label2 = new Label();
            lblSonuc = new Label();
            SuspendLayout();
            // 
            // txtAd
            // 
            txtAd.BackColor = Color.Turquoise;
            txtAd.Location = new Point(91, 36);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(114, 25);
            txtAd.TabIndex = 0;
            // 
            // txtKg
            // 
            txtKg.BackColor = Color.Turquoise;
            txtKg.Location = new Point(91, 69);
            txtKg.Name = "txtKg";
            txtKg.Size = new Size(114, 25);
            txtKg.TabIndex = 0;
            // 
            // rdyBtnHiz
            // 
            rdyBtnHiz.AutoSize = true;
            rdyBtnHiz.Location = new Point(91, 157);
            rdyBtnHiz.Name = "rdyBtnHiz";
            rdyBtnHiz.Size = new Size(102, 23);
            rdyBtnHiz.TabIndex = 1;
            rdyBtnHiz.Text = "Hızlı Kargo";
            rdyBtnHiz.UseVisualStyleBackColor = true;
            // 
            // rdyBtnNormal
            // 
            rdyBtnNormal.AutoSize = true;
            rdyBtnNormal.Checked = true;
            rdyBtnNormal.Location = new Point(91, 128);
            rdyBtnNormal.Name = "rdyBtnNormal";
            rdyBtnNormal.Size = new Size(129, 23);
            rdyBtnNormal.TabIndex = 1;
            rdyBtnNormal.TabStop = true;
            rdyBtnNormal.Text = "Standart Kargo";
            rdyBtnNormal.UseVisualStyleBackColor = true;
            rdyBtnNormal.CheckedChanged += rdyBtnNormal_CheckedChanged;
            // 
            // btnHesapla
            // 
            btnHesapla.BackColor = Color.Turquoise;
            btnHesapla.Location = new Point(95, 226);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(98, 36);
            btnHesapla.TabIndex = 2;
            btnHesapla.Text = "Hesapla";
            btnHesapla.UseVisualStyleBackColor = false;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 42);
            label1.Name = "label1";
            label1.Size = new Size(28, 19);
            label1.TabIndex = 3;
            label1.Text = "Ad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 75);
            label2.Name = "label2";
            label2.Size = new Size(54, 19);
            label2.TabIndex = 3;
            label2.Text = "Ağırlık";
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(78, 187);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(50, 19);
            lblSonuc.TabIndex = 4;
            lblSonuc.Text = "label3";
            // 
            // kargo
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(285, 321);
            Controls.Add(lblSonuc);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnHesapla);
            Controls.Add(rdyBtnNormal);
            Controls.Add(rdyBtnHiz);
            Controls.Add(txtKg);
            Controls.Add(txtAd);
            Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "kargo";
            Text = "Kargo Ücreti";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAd;
        private TextBox txtKg;
        private RadioButton rdyBtnHiz;
        private RadioButton rdyBtnNormal;
        private Button btnHesapla;
        private Label label1;
        private Label label2;
        private Label lblSonuc;
    }
}
