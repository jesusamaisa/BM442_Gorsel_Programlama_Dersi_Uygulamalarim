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

namespace PictureBoxResim
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = OrnekResim(300, 200);
        }

        private void button_dosyadanyukle_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Resim dosyaları|*.bmp;*.jpg;*.jpeg;*.gif;*.png;*.tif;*.tiff";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                radioButton_normal.Checked = true;
            }
        }

        private void button_panodanyapistir_Click(object sender, EventArgs e)
        {
            IDataObject pano_resmi = Clipboard.GetDataObject();
            if (pano_resmi.GetDataPresent(DataFormats.Bitmap))
                pictureBox1.Image = (Bitmap)pano_resmi.GetData(DataFormats.Bitmap);
            else
                MessageBox.Show("Panoda uygun resim yok");
        }

        private void button_panoyakopyala_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
                Clipboard.SetImage(pictureBox1.Image);
        }

        private void button_sil_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = null;
        }

        private void radioButton_normal_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
        }

        private void radioButton_sigdir_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void radioButton_otoboyut_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
        }

        private void radioButton_ortala_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
        }

        private void checkBox_dose_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_dose.Checked)
            {
                pictureBox1.BackgroundImage = pictureBox1.Image;
                pictureBox1.BackgroundImageLayout = ImageLayout.Tile;
            }
            else
                pictureBox1.BackgroundImage = null;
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
