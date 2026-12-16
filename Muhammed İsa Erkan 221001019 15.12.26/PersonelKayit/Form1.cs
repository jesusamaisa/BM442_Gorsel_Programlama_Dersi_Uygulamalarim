using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace PersonelKayit
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string dosya_adi = "personel_kayit.dat";
        int yer = -1;
        string aranan = "";

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] meslekler = { "Mühendis", "Öğretmen", "Öğrenci", "Programcı", "Muhasebeci", "Satış Pazarlama",
                                   "Ekonomist", "Müfettiş", "Avukat" };
            comboBox_meslek.Items.AddRange(meslekler);
            string[] birim = { "Satış", "Pazarlama", "Reklam", "Üretim", "Muhasebe", "Teknik Destek", "Yazılım",
                               "Network", "Yönetim", "Çağrı Merkezi" };
            comboBox_birim.Items.AddRange(birim);
            try
            {
                System.IO.TextReader dosya_ac = System.IO.File.OpenText(dosya_adi);
                string satir;
                while ((satir = dosya_ac.ReadLine()) != null)
                {
                    listBox1.Items.Add(satir);
                    satir = dosya_ac.ReadLine();
                    listBox2.Items.Add(satir);
                    satir = dosya_ac.ReadLine();
                    listBox3.Items.Add(satir);
                }
                dosya_ac.Close();
            }
            catch
            {
            }
            label6.Text = listBox1.Items.Count.ToString();
            label5.Text = (listBox1.SelectedIndex + 1).ToString();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.IO.TextWriter dosya_kaydet = System.IO.File.CreateText(dosya_adi);
            for (int i = 0; i < listBox1.Items.Count; i++)
            {
                dosya_kaydet.WriteLine(listBox1.Items[i]);
                dosya_kaydet.WriteLine(listBox2.Items[i]);
                dosya_kaydet.WriteLine(listBox3.Items[i]);
            }
            dosya_kaydet.Close();
        }

        private void listbox_secim(object sender, EventArgs e)
        {
            int indis;
            indis = (sender as ListBox).SelectedIndex;
            listBox1.SelectedIndex = indis;
            listBox2.SelectedIndex = indis;
            listBox3.SelectedIndex = indis;
            int top_indis;
            top_indis = (sender as ListBox).TopIndex;
            listBox1.TopIndex = top_indis;
            listBox2.TopIndex = top_indis;
            listBox3.TopIndex = top_indis;
            textBox_adsoyad.Text = listBox1.Text;
            comboBox_meslek.Text = listBox2.Text;
            comboBox_birim.Text = listBox3.Text;
            label5.Text = (listBox1.SelectedIndex + 1).ToString();
        }

        private void button_ekle_Click(object sender, EventArgs e)
        {
            if (textBox_adsoyad.Text.Trim() == "") return;
            int yer2;
            yer2 = listBox1.FindStringExact(textBox_adsoyad.Text);
            if (yer2 < 0)
            {
                listBox1.Items.Add(textBox_adsoyad.Text);
                listBox2.Items.Add(comboBox_meslek.Text);
                listBox3.Items.Add(comboBox_birim.Text);
                label6.Text = listBox1.Items.Count.ToString();
            }
            else
            {
                listBox1.SelectedIndex = yer2;
                MessageBox.Show("Bu eleman listede var");
            }
        }

        private void button_sil_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex < 0)
            {
                MessageBox.Show("Önce silinecek elemanı seçiniz");
                return;
            }
            int indis;
            DialogResult c;
            indis = listBox1.SelectedIndex;
            c = MessageBox.Show(listBox1.SelectedItem + " silinsin mi?", "Silme", MessageBoxButtons.YesNo);
            if (c == DialogResult.Yes)
            {
                listBox1.Items.RemoveAt(indis);
                listBox2.Items.RemoveAt(indis);
                listBox3.Items.RemoveAt(indis);
                label6.Text = listBox1.Items.Count.ToString();
            }
        }

        private void button_bul_Click(object sender, EventArgs e)
        {
            aranan = textBox_aranan.Text;
            yer = listBox1.FindStringExact(aranan);
            if (yer < 0)
            {
                yer = listBox1.FindString(aranan);
                if (yer < 0)
                    MessageBox.Show(aranan + " ifadesi bulunamadı");
            }
            if (yer >= 0)
                listBox1.SelectedIndex = yer;
        }

        private void button_sonrakinibul_Click(object sender, EventArgs e)
        {
            if (aranan == "") return;
            if (yer < listBox1.Items.Count - 1)
            {
                yer = listBox1.FindString(aranan, yer);
                if (yer >= 0)
                    listBox1.SelectedIndex = yer;
            }
        }

        private void button_degistir_Click(object sender, EventArgs e)
        {
            int indis;
            string adsoyad, meslek, birim;
            adsoyad = textBox_adsoyad.Text;
            meslek = comboBox_meslek.Text;
            birim = comboBox_birim.Text;
            indis = listBox1.SelectedIndex;
            if (indis < 0)
                MessageBox.Show("Önce değiştirilecek kişiyi seçin");
            else
            {
                listBox1.Items[indis] = adsoyad;
                listBox2.Items[indis] = meslek;
                listBox3.Items[indis] = birim;
            }
        }

        private void button_arayaekle_Click(object sender, EventArgs e)
        {
            int indis;
            indis = listBox1.SelectedIndex;
            if (indis < 0)
                MessageBox.Show("Önce elemanın nereye ekleneceğini seçiniz");
            else
            {
                int yer2;
                yer2 = listBox1.FindStringExact(textBox_adsoyad.Text);
                if (yer2 < 0)
                {
                    listBox1.Items.Insert(indis, textBox_adsoyad.Text);
                    listBox2.Items.Insert(indis, comboBox_meslek.Text);
                    listBox3.Items.Insert(indis, comboBox_birim.Text);
                    label6.Text = listBox1.Items.Count.ToString();
                }
                else
                {
                    listBox1.SelectedIndex = yer2;
                    MessageBox.Show("Bu eleman zaten var");
                }
            }
        }

        private void button_yenikisi_Click(object sender, EventArgs e)
        {
            textBox_adsoyad.Text = "";
            comboBox_meslek.Text = "";
            comboBox_birim.Text = "";
            textBox_adsoyad.Focus();
        }
    }
}
