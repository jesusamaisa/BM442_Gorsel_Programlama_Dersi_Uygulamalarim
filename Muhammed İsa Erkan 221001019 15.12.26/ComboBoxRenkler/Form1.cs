using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComboBoxRenkler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] renkler_listesi = { "Kırmızı", "Yeşil", "Sarı", "Mavi", "Pembe", "Kahverengi" };
            comboBox1.Items.AddRange(renkler_listesi);
        }

        private Color RenkBul(string eleman)
        {
            Color renkler = Color.Black;
            if (eleman == "Kırmızı")
                renkler = Color.Red;
            else if (eleman == "Yeşil")
                renkler = Color.Green;
            else if (eleman == "Sarı")
                renkler = Color.Goldenrod;
            else if (eleman == "Mavi")
                renkler = Color.Blue;
            else if (eleman == "Pembe")
                renkler = Color.HotPink;
            else if (eleman == "Kahverengi")
                renkler = Color.Brown;
            return renkler;
        }

        private void comboBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            string eleman = comboBox1.Items[e.Index].ToString();
            Color renkler = RenkBul(eleman);
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                e.Graphics.FillRectangle(new SolidBrush(Color.Turquoise), e.Bounds.Left, e.Bounds.Top, e.Bounds.Width, e.Bounds.Height);
            else
                e.Graphics.FillRectangle(new SolidBrush(renkler), e.Bounds.Left, e.Bounds.Top, e.Bounds.Width, e.Bounds.Height);
            e.Graphics.DrawString(eleman, e.Font, new SolidBrush(Color.White), e.Bounds.Left, e.Bounds.Top);
            e.DrawFocusRectangle();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Color renkler = RenkBul(comboBox1.SelectedItem.ToString());
            this.BackColor = renkler;
        }
    }
}
