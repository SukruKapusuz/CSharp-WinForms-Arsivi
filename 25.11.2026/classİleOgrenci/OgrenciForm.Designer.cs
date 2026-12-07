namespace classİleOgrenci
{
    partial class OgrenciForm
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
            lstBox = new ListBox();
            btnTemizle = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // lstBox
            // 
            lstBox.BackColor = Color.Chartreuse;
            lstBox.FormattingEnabled = true;
            lstBox.ItemHeight = 15;
            lstBox.Location = new Point(12, 12);
            lstBox.Name = "lstBox";
            lstBox.Size = new Size(776, 304);
            lstBox.TabIndex = 0;
            // 
            // btnTemizle
            // 
            btnTemizle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnTemizle.Location = new Point(12, 322);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(180, 116);
            btnTemizle.TabIndex = 1;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // button2
            // 
            button2.Location = new Point(302, 373);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 1;
            button2.Text = "button1";
            button2.UseVisualStyleBackColor = true;
            // 
            // OgrenciForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Chartreuse;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(btnTemizle);
            Controls.Add(lstBox);
            Name = "OgrenciForm";
            Text = "Öğrenciler";
            FormClosed += OgrenciForm_FormClosed;
            ResumeLayout(false);
        }

        #endregion

        private ListBox lstBox;
        private Button btnTemizle;
        private Button button2;
    }
}