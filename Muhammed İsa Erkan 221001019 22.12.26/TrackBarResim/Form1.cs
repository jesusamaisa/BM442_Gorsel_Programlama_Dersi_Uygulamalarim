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

namespace TrackBarResim
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.Image = OrnekResim(160, 120);
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            double[] katsayilar = { 0.25, 0.5, 1, 2, 4 };
            pictureBox1.Width = Convert.ToInt32(pictureBox1.Image.Width * katsayilar[trackBar1.Value]);
            pictureBox1.Height = Convert.ToInt32(pictureBox1.Image.Height * katsayilar[trackBar1.Value]);
            label1.Text = katsayilar[trackBar1.Value] + "x";
        }

        private Bitmap OrnekResim(int en, int boy)
        {
            Bitmap b = new Bitmap(en, boy);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var gok = new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0, 0, en, boy), Color.DeepSkyBlue, Color.LightCyan, 90f))
                    g.FillRectangle(gok, 0, 0, en, boy);
                g.FillEllipse(Brushes.Gold, en * 0.7f, boy * 0.1f, en * 0.18f, en * 0.18f);
                g.FillPolygon(Brushes.SlateGray, new PointF[] { new PointF(0, boy * 0.75f), new PointF(en * 0.3f, boy * 0.35f), new PointF(en * 0.6f, boy * 0.75f) });
                g.FillPolygon(Brushes.DimGray, new PointF[] { new PointF(en * 0.35f, boy * 0.75f), new PointF(en * 0.65f, boy * 0.4f), new PointF(en, boy * 0.75f) });
                g.FillRectangle(Brushes.ForestGreen, 0, boy * 0.75f, en, boy * 0.25f);
                g.DrawString("C#", new Font("Segoe UI", en / 12f, FontStyle.Bold), Brushes.White, en * 0.05f, boy * 0.78f);
            }
            return b;
        }
    }
}
