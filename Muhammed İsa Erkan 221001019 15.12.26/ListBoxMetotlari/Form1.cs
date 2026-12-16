using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListBoxMetotlari
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] gunler = { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };
            listBox1.Items.AddRange(gunler);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count >= 3)
                listBox1.Items.Insert(3, "Haftanın Günleri");
            else
                listBox1.Items.Insert(0, "Haftanın Günleri");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Önce bir eleman seçiniz.");
                return;
            }
            listBox1.Items.RemoveAt(listBox1.SelectedIndex);
            MessageBox.Show("Seçili olan eleman listeden silinmiştir.");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Remove("Salı");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                listBox1.Items.Remove(listBox1.SelectedItem);
                MessageBox.Show("Seçili olan eleman silindi");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Listede " + listBox1.Items.Count + " tane eleman vardır");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count > 0)
                MessageBox.Show("Listenin ilk elemanı: " + listBox1.Items[0]);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string aranan = textBox1.Text;
            int yer = listBox1.Items.IndexOf(aranan);
            if (yer < 0)
                MessageBox.Show("Aradığınız kelime bulunamamıştır");
            else
            {
                MessageBox.Show("Aradığınız kelime " + (yer + 1) + ". sıradadır");
                listBox1.SelectedIndex = yer;
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string ekle = textBox1.Text;
            if (listBox1.Items.Contains(ekle) == true)
                MessageBox.Show("Bu kelime zaten listede var");
            else
            {
                MessageBox.Show(ekle + " kelimesi listeye eklenmiştir.");
                listBox1.Items.Add(ekle);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string ekle = textBox1.Text;
            if (listBox1.FindStringExact(ekle) != -1)
                MessageBox.Show("Bu kelime zaten listede var");
            else
            {
                MessageBox.Show(ekle + " kelimesi listeye eklenmiştir.");
                listBox1.Items.Add(ekle);
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            int yer = listBox1.Items.Add(textBox1.Text);
            MessageBox.Show(textBox1.Text + " " + yer + " numaralı indise eklendi");
        }
    }
}
