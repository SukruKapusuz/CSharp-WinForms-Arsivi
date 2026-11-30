namespace Alarm
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lstbx = new System.Windows.Forms.ListBox();
            this.lblSaat = new System.Windows.Forms.Label();
            this.btnKayıt = new System.Windows.Forms.Button();
            this.dtmpSaat = new System.Windows.Forms.DateTimePicker();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lstbx
            // 
            this.lstbx.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstbx.FormattingEnabled = true;
            this.lstbx.ItemHeight = 15;
            this.lstbx.Location = new System.Drawing.Point(213, 170);
            this.lstbx.Name = "lstbx";
            this.lstbx.Size = new System.Drawing.Size(165, 109);
            this.lstbx.TabIndex = 2;
            // 
            // lblSaat
            // 
            this.lblSaat.AutoSize = true;
            this.lblSaat.Font = new System.Drawing.Font("Times New Roman", 100F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSaat.Location = new System.Drawing.Point(12, 9);
            this.lblSaat.Name = "lblSaat";
            this.lblSaat.Size = new System.Drawing.Size(0, 152);
            this.lblSaat.TabIndex = 3;
            // 
            // btnKayıt
            // 
            this.btnKayıt.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKayıt.Location = new System.Drawing.Point(17, 214);
            this.btnKayıt.Name = "btnKayıt";
            this.btnKayıt.Size = new System.Drawing.Size(169, 67);
            this.btnKayıt.TabIndex = 4;
            this.btnKayıt.Text = "Kaydet";
            this.btnKayıt.UseVisualStyleBackColor = true;
            this.btnKayıt.Click += new System.EventHandler(this.btnKayıt_Click);
            // 
            // dtmpSaat
            // 
            this.dtmpSaat.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtmpSaat.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtmpSaat.Location = new System.Drawing.Point(17, 170);
            this.dtmpSaat.Name = "dtmpSaat";
            this.dtmpSaat.ShowUpDown = true;
            this.dtmpSaat.Size = new System.Drawing.Size(169, 38);
            this.dtmpSaat.TabIndex = 1;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 291);
            this.Controls.Add(this.btnKayıt);
            this.Controls.Add(this.lblSaat);
            this.Controls.Add(this.dtmpSaat);
            this.Controls.Add(this.lstbx);
            this.Name = "Form1";
            this.Text = "Saat (Alarm)";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ListBox lstbx;
        private System.Windows.Forms.Label lblSaat;
        private System.Windows.Forms.Button btnKayıt;
        private System.Windows.Forms.DateTimePicker dtmpSaat;
        private System.Windows.Forms.Timer timer1;
    }
}

