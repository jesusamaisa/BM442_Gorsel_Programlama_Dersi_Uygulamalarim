using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResimOzellikleri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Bitmap ornek = new Bitmap(220, 160);
            using (Graphics g = Graphics.FromImage(ornek))
            {
                g.Clear(Color.LightSteelBlue);
                g.DrawString("Resim Seç ile\nbir resim açınız", new Font("Segoe UI", 12F), Brushes.Navy, 20, 50);
            }
            pictureBox1.Image = ornek;
            Goster(ornek);
        }

        private void Goster(Image resim)
        {
            label6.Text = resim.PhysicalDimension.Width + " x " + resim.PhysicalDimension.Height;
            label7.Text = resim.PixelFormat.ToString();
            label8.Text = resim.HorizontalResolution.ToString();
            label9.Text = resim.VerticalResolution.ToString();
            Guid[] g;
            g = resim.FrameDimensionsList;
            System.Drawing.Imaging.FrameDimension f;
            f = new System.Drawing.Imaging.FrameDimension(g[0]);
            label10.Text = resim.GetFrameCount(f).ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Resim dosyaları|*.bmp;*.jpg;*.jpeg;*.gif;*.png;*.tif";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Image resim;
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                resim = pictureBox1.Image;
                Goster(resim);
            }
        }
    }
}
