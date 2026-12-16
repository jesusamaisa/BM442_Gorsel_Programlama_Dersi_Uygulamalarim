using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace PanelKaydirma
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Bitmap resim = new Bitmap(900, 700);
            using (Graphics g = Graphics.FromImage(resim))
            {
                using (LinearGradientBrush f = new LinearGradientBrush(new Rectangle(0, 0, 900, 700), Color.SkyBlue, Color.DarkBlue, 45f))
                    g.FillRectangle(f, 0, 0, 900, 700);
                for (int i = 0; i < 9; i++)
                    for (int j = 0; j < 7; j++)
                        g.DrawString(i + "," + j, new Font("Segoe UI", 12F), Brushes.White, i * 100 + 30, j * 100 + 40);
                g.DrawString("Muhammed İsa Erkan 221001019", new Font("Segoe UI", 14F, FontStyle.Bold), Brushes.Yellow, 30, 8);
            }
            pictureBox1.Image = resim;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            panel1.AutoScroll = checkBox1.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
        }
    }
}
