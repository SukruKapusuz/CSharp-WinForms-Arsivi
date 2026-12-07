using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace classİleOgrenci
{
    public partial class OgrenciForm : Form
    {
        public OgrenciForm()
        {
            InitializeComponent();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Kaydet kaydet = new Kaydet();

        }

        private void OgrenciForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Kaydet kaydet = new Kaydet();
            kaydet.Show();
        }
    }
}
