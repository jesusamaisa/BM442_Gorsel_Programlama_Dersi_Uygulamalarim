using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SiraliListe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] liste = { "masa", "serdar", "bilgisayar", "kalem", "çay", "araba", "saat", "anne", "okul" };
            listBox1.Items.AddRange(liste);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            listBox2.Sorted = true;
            listBox2.Items.AddRange(listBox1.Items);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox1.Items.AddRange(new object[] { "12", "21", "100", "5", "93", "59", "18", "1000", "49" });
            listBox2.Items.Clear();
            listBox2.Sorted = true;
            listBox2.Items.AddRange(listBox1.Items);
            MessageBox.Show("Sayılar alfabetik olarak sıralandı; sayısal sıralama için algoritma gerekir.");
        }
    }
}
