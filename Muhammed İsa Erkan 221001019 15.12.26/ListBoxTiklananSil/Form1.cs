using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListBoxTiklananSil
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox1.Items.AddRange(new string[] { "Ankara", "İzmir", "Muğla", "Sakarya", "Kocaeli", "Bursa", "Antalya" });
        }

        private void listBox1_MouseClick(object sender, MouseEventArgs e)
        {
            int indis = listBox1.IndexFromPoint(e.Location);
            if (indis >= 0)
                listBox1.Items.RemoveAt(indis);
        }
    }
}
