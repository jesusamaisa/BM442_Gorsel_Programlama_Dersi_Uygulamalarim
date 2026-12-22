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

namespace ResimSecme
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Rectangle secili_alan = new Rectangle(0, 0, 0, 0);

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.Image = OrnekResim(600, 380);
        }

        private void button_resimyukle_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Resim dosyaları|*.bmp;*.jpeg;*.jpg;*.gif;*.png";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                secili_alan.X = e.X;
                secili_alan.Y = e.Y;
                secili_alan.Width = 0;
                secili_alan.Height = 0;
                pictureBox1.Invalidate();
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                secili_alan.Width = Math.Abs(secili_alan.Left - e.X);
                secili_alan.Height = Math.Abs(secili_alan.Top - e.Y);
                pictureBox1.Invalidate();
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Red), secili_alan);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if ((secili_alan.Height == 0) || (secili_alan.Width == 0))
            {
                MessageBox.Show("Seçili alan yok");
                return;
            }
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Resim yok");
                return;
            }

            Bitmap secili_resim = new Bitmap(secili_alan.Width, secili_alan.Height);
            Graphics grafik = Graphics.FromImage(secili_resim);
            grafik.DrawImage(pictureBox1.Image, new Rectangle(0, 0, secili_alan.Width, secili_alan.Height), secili_alan, GraphicsUnit.Pixel);
            pictureBox1.Image = secili_resim;
            grafik.Dispose();
            secili_alan.X = 0;
            secili_alan.Y = 0;
            secili_alan.Width = 0;
            secili_alan.Height = 0;
        }

        private void button_sagacevir_Click(object sender, EventArgs e)
        {
            if ((secili_alan.Height == 0) || (secili_alan.Width == 0))
            {
                MessageBox.Show("Seçili alan yok");
                return;
            }
            if (pictureBox1.Image == null)
            {
                MessageBox.Show("Resim yok");
                return;
            }

            Bitmap secili_resim = new Bitmap(secili_alan.Width, secili_alan.Height);
            Graphics grafik = Graphics.FromImage(secili_resim);
            grafik.TranslateTransform(-secili_alan.Width / 2f, -secili_alan.Height / 2f, System.Drawing.Drawing2D.MatrixOrder.Append);
            grafik.RotateTransform(20, System.Drawing.Drawing2D.MatrixOrder.Append);
            grafik.TranslateTransform(secili_alan.Width / 2f, secili_alan.Height / 2f, System.Drawing.Drawing2D.MatrixOrder.Append);
            grafik.DrawImage(pictureBox1.Image, new Rectangle(0, 0, secili_alan.Width, secili_alan.Height), secili_alan, GraphicsUnit.Pixel);
            grafik.Dispose();
            Bitmap yeni = new Bitmap(pictureBox1.Image);
            using (Graphics g = Graphics.FromImage(yeni))
                g.DrawImage(secili_resim, secili_alan);
            pictureBox1.Image = yeni;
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
