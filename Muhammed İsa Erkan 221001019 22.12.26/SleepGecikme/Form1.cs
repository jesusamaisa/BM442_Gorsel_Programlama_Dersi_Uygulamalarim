using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;

namespace SleepGecikme
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int saniye = (int)numericUpDown1.Value;
            this.Text = saniye + " saniye bekleyiniz";
            this.Refresh();
            System.Threading.Thread.Sleep(saniye * 1000);
            this.Text = saniye + " saniye bitti";
        }
    }
}
