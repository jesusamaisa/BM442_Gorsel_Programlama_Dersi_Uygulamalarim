using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProgressBar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Random r = new Random();
            for (int i = 0; i < 500; i++)
            {
                int rastgele_sayi = r.Next(100);
                listBox1.Items.Add(rastgele_sayi.ToString());
            }

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 500;
            comboBox1.Items.AddRange(new object[] { ProgressBarStyle.Blocks, ProgressBarStyle.Continuous, ProgressBarStyle.Marquee });
            comboBox1.SelectedIndex = 1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            progressBar1.Style = (ProgressBarStyle)comboBox1.SelectedItem;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime baslama_zamani, bitis_zamani;
            TimeSpan fark;
            this.Text = "Lütfen bekleyiniz";
            baslama_zamani = DateTime.Now;
            listBox1.BeginUpdate();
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
                progressBar1.Value = i;
            }
            listBox1.EndUpdate();
            progressBar1.Value = progressBar1.Maximum;
            bitis_zamani = DateTime.Now;
            fark = bitis_zamani - baslama_zamani;
            this.Text = "İşlem süresi " + fark.ToString().Substring(0, 8);
        }
    }
}
