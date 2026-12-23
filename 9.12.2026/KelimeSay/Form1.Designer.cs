namespace KelimeSay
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
            txtGiris = new TextBox();
            btnHesapla = new Button();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // txtGiris
            // 
            txtGiris.Location = new Point(12, 12);
            txtGiris.Multiline = true;
            txtGiris.Name = "txtGiris";
            txtGiris.Size = new Size(199, 177);
            txtGiris.TabIndex = 0;
            // 
            // btnHesapla
            // 
            btnHesapla.Location = new Point(66, 263);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(94, 44);
            btnHesapla.TabIndex = 1;
            btnHesapla.Text = "Analiz";
            btnHesapla.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(217, 12);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(279, 364);
            listBox1.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(508, 395);
            Controls.Add(listBox1);
            Controls.Add(btnHesapla);
            Controls.Add(txtGiris);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kelime Say";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtGiris;
        private Button btnHesapla;
        private ListBox listBox1;
    }
}
