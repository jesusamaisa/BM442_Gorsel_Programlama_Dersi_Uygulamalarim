using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CheckedListBox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] malzemeler = { "Telefon", "Saat", "Takı", "Kişisel bakım", "Oyuncak", "DVD", "Ekran kartı", "Mouse", "Parfüm" };
            int[] fiyatlar = { 34, 11, 25, 8, 15, 5, 13, 4, 11 };
            for (int i = 0; i < malzemeler.Length; i++)
            {
                checkedListBox1.Items.Add(malzemeler[i]);
                checkedListBox2.Items.Add(fiyatlar[i]);
            }
        }

        private void button_ekle_Click(object sender, EventArgs e)
        {
            int fiyat;
            if (textBox_malzemeadi.Text.Trim() == "" || !int.TryParse(textBox_fiyati.Text, out fiyat))
            {
                MessageBox.Show("Malzeme adı ve tam sayı fiyat giriniz.");
                return;
            }
            checkedListBox1.Items.Add(textBox_malzemeadi.Text);
            checkedListBox2.Items.Add(fiyat);
        }

        private void button_sil_Click(object sender, EventArgs e)
        {
            int indis;
            indis = checkedListBox1.SelectedIndex;
            if (indis < 0)
                MessageBox.Show("Önce listeden bir seçim yapınız");
            else
            {
                checkedListBox1.Items.RemoveAt(indis);
                checkedListBox2.Items.RemoveAt(indis);
                SatilanlariGuncelle();
            }
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0)
                checkedListBox2.SelectedIndex = checkedListBox1.SelectedIndex;
        }

        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke(new Action(SatilanlariGuncelle));
        }

        private void SatilanlariGuncelle()
        {
            int t = 0;
            listBox1.Items.Clear();
            listBox2.Items.Clear();
            for (int indis = 0; indis < checkedListBox1.Items.Count; indis++)
            {
                checkedListBox2.SetItemChecked(indis, checkedListBox1.GetItemChecked(indis));
                if (checkedListBox1.GetItemChecked(indis))
                {
                    listBox1.Items.Add(checkedListBox1.Items[indis]);
                    listBox2.Items.Add(checkedListBox2.Items[indis]);
                }
            }

            for (int i = 0; i < listBox2.Items.Count; i++)
                t = t + Convert.ToInt16(listBox2.Items[i].ToString());
            label4.Text = t.ToString();
        }
    }
}
