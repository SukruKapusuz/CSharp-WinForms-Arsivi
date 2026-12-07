namespace _3genSetGet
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
            btnHesap = new Button();
            txtKenar1 = new TextBox();
            txtKenar3 = new TextBox();
            txtKenar2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblCevre = new Label();
            SuspendLayout();
            // 
            // btnHesap
            // 
            btnHesap.Location = new Point(120, 127);
            btnHesap.Name = "btnHesap";
            btnHesap.Size = new Size(100, 23);
            btnHesap.TabIndex = 0;
            btnHesap.Text = "Hesapla";
            btnHesap.UseVisualStyleBackColor = true;
            btnHesap.Click += btnHesap_Click;
            // 
            // txtKenar1
            // 
            txtKenar1.Location = new Point(120, 40);
            txtKenar1.Name = "txtKenar1";
            txtKenar1.Size = new Size(100, 23);
            txtKenar1.TabIndex = 1;
            // 
            // txtKenar3
            // 
            txtKenar3.Location = new Point(120, 98);
            txtKenar3.Name = "txtKenar3";
            txtKenar3.Size = new Size(100, 23);
            txtKenar3.TabIndex = 1;
            // 
            // txtKenar2
            // 
            txtKenar2.Location = new Point(120, 69);
            txtKenar2.Name = "txtKenar2";
            txtKenar2.Size = new Size(100, 23);
            txtKenar2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 51);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 2;
            label1.Text = "Kenar 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 80);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 2;
            label2.Text = "Kenar 2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(68, 104);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 2;
            label3.Text = "Kenar 3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(292, 51);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 3;
            label4.Text = "Çevresi";
            // 
            // lblCevre
            // 
            lblCevre.AutoSize = true;
            lblCevre.Location = new Point(360, 48);
            lblCevre.Name = "lblCevre";
            lblCevre.Size = new Size(0, 15);
            lblCevre.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(522, 245);
            Controls.Add(lblCevre);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtKenar2);
            Controls.Add(txtKenar3);
            Controls.Add(txtKenar1);
            Controls.Add(btnHesap);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnHesap;
        private TextBox txtKenar1;
        private TextBox txtKenar3;
        private TextBox txtKenar2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblCevre;
    }
}
