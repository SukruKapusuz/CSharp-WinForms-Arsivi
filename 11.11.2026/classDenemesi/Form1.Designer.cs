namespace classDenemesi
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
            label2 = new Label();
            label1 = new Label();
            btnHesap = new Button();
            txtKisa = new TextBox();
            txtUzun = new TextBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(198, 131);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 6;
            label2.Text = "Kısa Kenar:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(198, 94);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 7;
            label1.Text = "Uzun Kenar:";
            // 
            // btnHesap
            // 
            btnHesap.Location = new Point(285, 193);
            btnHesap.Name = "btnHesap";
            btnHesap.Size = new Size(75, 23);
            btnHesap.TabIndex = 5;
            btnHesap.Text = "Hesapla";
            btnHesap.UseVisualStyleBackColor = true;
            // 
            // txtKisa
            // 
            txtKisa.Location = new Point(348, 131);
            txtKisa.Name = "txtKisa";
            txtKisa.Size = new Size(100, 23);
            txtKisa.TabIndex = 3;
            // 
            // txtUzun
            // 
            txtUzun.Location = new Point(348, 86);
            txtUzun.Name = "txtUzun";
            txtUzun.Size = new Size(100, 23);
            txtUzun.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(647, 302);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnHesap);
            Controls.Add(txtKisa);
            Controls.Add(txtUzun);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Button btnHesap;
        private TextBox txtKisa;
        private TextBox txtUzun;
    }
}
