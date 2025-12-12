using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace WindowsFormsApp10_Timer
{
    public partial class Form1 : Form
    {
        private System.Timers.Timer timer;
        private int h, m, s, ms;
        private void label1_Click(object sender, EventArgs e)
        {

        }
        
        public Form1()
        {
            InitializeComponent();
            timer = new System.Timers.Timer(1); 
            timer.Elapsed += Timer_Elapsed;
            timer.AutoReset = true;
            label1.Text = "00:00:00:00";

            this.Load+= form1_load;

        }
        private void form1_load(object sender, EventArgs e)
        { 
            timer.Start();
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            
            this.Invoke((Action)(() =>
            {ms+= 1;
                if (ms >= 100)
                {
                    ms = 0;
                    s += 1;
                }
                if (s >= 60)
                {
                    s = 0;
                    m += 1;
                }
                if (m >= 60)
                {
                    m = 0;
                    h += 1;
                }

                label1.Text = string.Format("{0}:{1}:{2}:{3}",
                    h.ToString("00"),
                    m.ToString("00"),
                    s.ToString("00"),
                    ms.ToString("00"));

                if (h == 0 && m == 0 && s == 10 && ms == 0)
                {
                    MessageBox.Show("The timer is going to stop");
                }

               
                if (h == 0 && m ==0 && s == 15 && ms == 0)
                {
                    timer.Stop();
                    MessageBox.Show("Timer stopped after 15 seconds");
                }
            }));
        }

        private void startBTN_Click(object sender, EventArgs e)
        {
            if (timer != null && !timer.Enabled)
                timer.Start();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (timer != null)
                timer.Stop();
        }

        private void restBTN_Click(object sender, EventArgs e)
        {
            if (timer != null) timer.Stop();
            h = m = s = ms = 0;
            label1.Text = "00:00:00:00";
        }
    }
}
