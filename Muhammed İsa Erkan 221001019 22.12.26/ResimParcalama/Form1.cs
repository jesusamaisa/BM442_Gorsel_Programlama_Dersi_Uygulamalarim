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

namespace ResimParcalama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int sira = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
            Bitmap serit = new Bitmap(64 * 6, 64);
            using (Graphics g = Graphics.FromImage(serit))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                int[][] noktalar = {
                    new int[] { 4 }, new int[] { 0, 8 }, new int[] { 0, 4, 8 }, new int[] { 0, 2, 6, 8 },
                    new int[] { 0, 2, 4, 6, 8 }, new int[] { 0, 2, 3, 5, 6, 8 } };
                for (int i = 0; i < 6; i++)
                {
                    g.FillRectangle(Brushes.Ivory, i * 64 + 2, 2, 60, 60);
                    g.DrawRectangle(Pens.Black, i * 64 + 2, 2, 59, 59);
                    foreach (int n in noktalar[i])
                        g.FillEllipse(Brushes.DarkRed, i * 64 + 8 + (n % 3) * 18, 8 + (n / 3) * 18, 12, 12);
                }
            }
            pictureBox_serit.Image = serit;
            imageList1.Images.AddStrip(serit);
            label1.Text = "Şerit resimden " + imageList1.Images.Count + " parça elde edildi.";
            pictureBox1.Image = imageList1.Images[0];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = !timer1.Enabled;
            button1.Text = timer1.Enabled ? "Animasyonu durdur" : "Animasyonu başlat";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sira = (sira + 1) % imageList1.Images.Count;
            pictureBox1.Image = imageList1.Images[sira];
        }
    }
}
