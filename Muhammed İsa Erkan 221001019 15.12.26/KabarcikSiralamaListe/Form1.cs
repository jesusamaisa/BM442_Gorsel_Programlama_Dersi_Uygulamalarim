using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KabarcikSiralamaListe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random r = new Random();
            listBox1.Items.Clear();
            for (int i = 0; i < numericUpDown1.Value; i++)
            {
                int rastgele_sayi = r.Next(100);
                listBox1.Items.Add(rastgele_sayi.ToString());
            }
        }

        private void Sirala()
        {
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                for (int j = i; j < listBox1.Items.Count; j++)
                {
                    int sayi1, sayi2;
                    sayi1 = Convert.ToInt16(listBox1.Items[i]);
                    sayi2 = Convert.ToInt16(listBox1.Items[j]);
                    if (sayi2 > sayi1)
                    {
                        listBox1.Items[i] = sayi2.ToString();
                        listBox1.Items[j] = sayi1.ToString();
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DateTime baslama_zamani, bitis_zamani;
            TimeSpan fark;
            this.Text = "Lütfen bekleyiniz";
            baslama_zamani = DateTime.Now;
            Sirala();
            bitis_zamani = DateTime.Now;
            fark = bitis_zamani - baslama_zamani;
            this.Text = "Muhammed İsa Erkan 221001019";
            label2.Text = "BeginUpdate olmadan:\n" + fark.TotalSeconds.ToString("0.000") + " saniye sürdü";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DateTime baslama_zamani, bitis_zamani;
            TimeSpan fark;
            this.Text = "Lütfen bekleyiniz";
            baslama_zamani = DateTime.Now;
            listBox1.BeginUpdate();
            Sirala();
            listBox1.EndUpdate();
            bitis_zamani = DateTime.Now;
            fark = bitis_zamani - baslama_zamani;
            this.Text = "Muhammed İsa Erkan 221001019";
            label2.Text = "BeginUpdate ile:\n" + fark.TotalSeconds.ToString("0.000") + " saniye sürdü";
        }
    }
}
