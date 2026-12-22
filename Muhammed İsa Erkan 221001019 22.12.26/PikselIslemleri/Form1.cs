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

namespace PikselIslemleri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.Image = OrnekResim(340, 240);
        }

        private void button_resimyukle_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Resim dosyaları|*.bmp;*.jpeg;*.jpg;*.gif;*.png";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
        }

        private void button_negatifgoruntu_Click(object sender, EventArgs e)
        {
            Color r;
            Bitmap bmp = new Bitmap(pictureBox1.Image);
            progressBar1.Maximum = bmp.Width * bmp.Height;
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    r = bmp.GetPixel(i, j);
                    r = Color.FromArgb(r.A, (byte)~r.R, (byte)~r.G, (byte)~r.B);
                    bmp.SetPixel(i, j, r);
                }
                if ((i % 10) == 0)
                {
                    progressBar1.Value = i * bmp.Height;
                    Application.DoEvents();
                }
            }
            progressBar1.Value = progressBar1.Maximum;
            pictureBox2.Image = bmp;
        }

        private void button_embossefekti_Click(object sender, EventArgs e)
        {
            Color renk1, renk2, renk3;
            Bitmap bmp = new Bitmap(pictureBox1.Image);
            int r, g, b;
            progressBar1.Maximum = bmp.Width * bmp.Height;
            for (int i = 0; i < bmp.Width - 1; i++)
            {
                for (int j = 0; j < bmp.Height - 1; j++)
                {
                    renk1 = bmp.GetPixel(i, j);
                    renk2 = bmp.GetPixel(i + 1, j + 1);
                    r = Math.Abs((int)(renk1.R) - renk2.R) + 128;
                    if (r > 255) r = 255;
                    g = Math.Abs((int)(renk1.G) - renk2.G) + 128;
                    if (g > 255) g = 255;
                    b = Math.Abs((int)(renk1.B) - renk2.B) + 128;
                    if (b > 255) b = 255;
                    renk3 = Color.FromArgb(r, g, b);
                    bmp.SetPixel(i, j, renk3);
                }
                if ((i % 10) == 0)
                {
                    progressBar1.Value = i * bmp.Height;
                    Application.DoEvents();
                }
            }
            progressBar1.Value = progressBar1.Maximum;
            pictureBox2.Image = bmp;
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
