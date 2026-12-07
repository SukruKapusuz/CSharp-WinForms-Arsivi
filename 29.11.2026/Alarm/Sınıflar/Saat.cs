
using System;

namespace Alarm.Sınıflar
{
    public class Saat
    {
        public string AlarmSaati { get; set; }
        public bool CaldiMi { get; set; }

        public Saat(string alarmSaati)
        {
            AlarmSaati = alarmSaati;
            CaldiMi = false;
        }

        public bool VaktiGeldiMi(string suAnkiSaat)
        {
            if (!CaldiMi && AlarmSaati == suAnkiSaat)
            {
                CaldiMi = true;
                return true;
            }
            return false;
        }
    }
}