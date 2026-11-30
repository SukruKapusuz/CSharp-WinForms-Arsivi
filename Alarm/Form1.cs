using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Alarm.Sınıflar;

namespace Alarm
{
    public partial class Form1 : Form
    {
        List<Saat> alarmlar = new List<Saat>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnKayıt_Click(object sender, EventArgs e)
        {
            string secilenSaat = dtmpSaat.Value.ToString("HH:mm");
            Saat yeniAlarm = new Saat(secilenSaat);

            alarmlar.Add(yeniAlarm);
            lstbx.Items.Add(yeniAlarm.AlarmSaati);
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            string suAn = DateTime.Now.ToString("HH:mm");
            lblSaat.Text = suAn;

            foreach (Saat alarm in alarmlar)
            {
                if (alarm.VaktiGeldiMi(suAn))
                {
                    MessageBox.Show("Alarm vakti geldi: " + alarm.AlarmSaati, "İkaz");
                }
            }
        }
    }
}