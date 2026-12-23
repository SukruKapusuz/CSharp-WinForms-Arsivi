namespace Abonelik
{
    partial class Abonelik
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
            label1 = new Label();
            cmbSure = new ComboBox();
            comboBox3 = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            txtİsim = new TextBox();
            dataGridView1 = new DataGridView();
            btnHesapla = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(75, 23);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 0;
            label1.Text = "isim:";
            // 
            // cmbSure
            // 
            cmbSure.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSure.FormattingEnabled = true;
            cmbSure.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "28", "29", "30", "31", "32", "33", "34", "35", "36", "37", "38", "39", "40", "41", "42", "43", "44", "45", "46", "47", "48", "49", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59", "60" });
            cmbSure.Location = new Point(113, 44);
            cmbSure.Name = "cmbSure";
            cmbSure.Size = new Size(121, 23);
            cmbSure.TabIndex = 1;
            // 
            // comboBox3
            // 
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "Ücretsiz (Freemium) Üyelik", "Standart (Bireysel / Pro) Üyelik", "Kurumsal (Enterprise / VIP) Üyelik" });
            comboBox3.Location = new Point(113, 73);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(121, 23);
            comboBox3.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 81);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 0;
            label2.Text = "Üyelik türü";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(78, 52);
            label3.Name = "label3";
            label3.Size = new Size(29, 15);
            label3.TabIndex = 0;
            label3.Text = "süre";
            // 
            // txtİsim
            // 
            txtİsim.Location = new Point(113, 20);
            txtİsim.Name = "txtİsim";
            txtİsim.Size = new Size(121, 23);
            txtİsim.TabIndex = 2;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(0, 233);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(800, 217);
            dataGridView1.TabIndex = 3;
            // 
            // btnHesapla
            // 
            btnHesapla.Location = new Point(113, 132);
            btnHesapla.Name = "btnHesapla";
            btnHesapla.Size = new Size(121, 63);
            btnHesapla.TabIndex = 4;
            btnHesapla.Text = "Ekle";
            btnHesapla.UseVisualStyleBackColor = true;
            // 
            // Abonelik
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHesapla);
            Controls.Add(dataGridView1);
            Controls.Add(txtİsim);
            Controls.Add(comboBox3);
            Controls.Add(cmbSure);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Abonelik";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Abonelik";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbSure
        private ComboBox comboBox3;
        private Label label2;
        private Label label3;
        private TextBox txtİsim;
        private DataGridView dataGridView1;
        private Button btnHesapla;
    }
}
