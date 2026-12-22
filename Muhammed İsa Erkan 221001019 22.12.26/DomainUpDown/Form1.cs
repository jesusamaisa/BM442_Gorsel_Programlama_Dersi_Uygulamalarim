using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DomainUpDown
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] renkler = { "Kırmızı", "Sarı", "Yeşil", "Mavi", "Pembe", "Kahverengi", "Siyah" };
            domainUpDown1.Items.AddRange(renkler);
            domainUpDown1.Wrap = true;
            domainUpDown1.SelectedIndex = 0;
        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {
            if (domainUpDown1.SelectedIndex < 0) return;
            string secili = domainUpDown1.SelectedItem.ToString();
            if (secili == "Kırmızı")
                panel1.BackColor = Color.Red;
            if (secili == "Sarı")
                panel1.BackColor = Color.Yellow;
            if (secili == "Yeşil")
                panel1.BackColor = Color.Green;
            if (secili == "Mavi")
                panel1.BackColor = Color.Blue;
            if (secili == "Pembe")
                panel1.BackColor = Color.Pink;
            if (secili == "Kahverengi")
                panel1.BackColor = Color.Brown;
            if (secili == "Siyah")
                panel1.BackColor = Color.Black;
        }
    }
}
