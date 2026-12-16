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

namespace TabControl
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Bitmap SimgeCiz(Color renk, string harf)
        {
            Bitmap b = new Bitmap(24, 24);
            using (Graphics g = Graphics.FromImage(b))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillEllipse(new SolidBrush(renk), 1, 1, 22, 22);
                g.DrawString(harf, new Font("Segoe UI", 9F, FontStyle.Bold), Brushes.White, 5, 3);
            }
            return b;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            imageList1.Images.Add(SimgeCiz(Color.SteelBlue, "K"));
            imageList1.Images.Add(SimgeCiz(Color.SeaGreen, "İ"));
            imageList1.Images.Add(SimgeCiz(Color.DarkOrange, "E"));
            tabControl1.ImageList = imageList1;
            tabPage1.ImageIndex = 0;
            tabPage2.ImageIndex = 1;
            tabPage3.ImageIndex = 2;
            comboBox1.Items.AddRange(new string[] { "A Rh+", "A Rh-", "B Rh+", "B Rh-", "AB Rh+", "AB Rh-", "0 Rh+", "0 Rh-" });
            listBox1.Items.AddRange(new string[] { "İngilizce", "Almanca", "Fransızca", "Arapça" });
            foreach (TabAlignment h in Enum.GetValues(typeof(TabAlignment)))
                comboBox2.Items.Add(h);
            comboBox2.SelectedItem = TabAlignment.Top;
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Text = "TabControl - " + tabControl1.SelectedTab.Text;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            tabControl1.Alignment = (TabAlignment)comboBox2.SelectedItem;
        }
    }
}
