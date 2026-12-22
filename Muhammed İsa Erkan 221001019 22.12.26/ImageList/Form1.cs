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

namespace ImageList
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Bitmap Sekil(int boyut, int tur, Color renk)
        {
            Bitmap b = new Bitmap(boyut, boyut);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Brush f = new SolidBrush(renk);
                int k = boyut - 4;
                if (tur == 0) g.FillEllipse(f, 2, 2, k, k);
                else if (tur == 1) g.FillRectangle(f, 2, 2, k, k);
                else if (tur == 2) g.FillPolygon(f, new Point[] { new Point(boyut / 2, 2), new Point(boyut - 2, boyut - 2), new Point(2, boyut - 2) });
                else g.FillPie(f, 2, 2, k, k, 30, 300);
            }
            return b;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Color[] renkler = { Color.Tomato, Color.SeaGreen, Color.RoyalBlue, Color.Gold };
            for (int i = 0; i < 4; i++)
            {
                imageList1.Images.Add(Sekil(64, i, renkler[i]));
                imageList2.Images.Add(Sekil(32, i, renkler[i]));
            }
            numericUpDown1.Maximum = imageList1.Images.Count;
            numericUpDown1.Minimum = 1;
            numericUpDown1_ValueChanged(sender, e);
            button1.ImageList = imageList2;
            button1.ImageIndex = 0;
            button2.ImageList = imageList2;
            button2.ImageIndex = 2;
            label1.Text = "ImageSize: " + imageList1.ImageSize.Width + "x" + imageList1.ImageSize.Height +
                          ", ColorDepth: " + imageList1.ColorDepth;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = imageList1.Images[Convert.ToInt16(numericUpDown1.Value) - 1];
        }
    }
}
