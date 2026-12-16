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

namespace OgrenciListeleri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string dosya_adi = "bilgi_kayit.dat";

        private void Btn_ekle_Click(object sender, EventArgs e)
        {
            listBox_adisoyadi.Items.Add(Txt_adisoyadi.Text);
            listBox_bolumu.Items.Add(Txt_bolumu.Text);
            listBox_babaadi.Items.Add(Txt_babaadi.Text);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            System.IO.TextWriter bilgiyaz = System.IO.File.CreateText(dosya_adi);
            for (int i = 0; i < listBox_adisoyadi.Items.Count; i++)
            {
                bilgiyaz.WriteLine(listBox_adisoyadi.Items[i]);
                bilgiyaz.WriteLine(listBox_bolumu.Items[i]);
                bilgiyaz.WriteLine(listBox_babaadi.Items[i]);
            }

            bilgiyaz.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                System.IO.TextReader bilgioku = System.IO.File.OpenText(dosya_adi);
                string satir;
                while ((satir = bilgioku.ReadLine()) != null)
                {
                    listBox_adisoyadi.Items.Add(satir);
                    satir = bilgioku.ReadLine();
                    listBox_bolumu.Items.Add(satir);
                    satir = bilgioku.ReadLine();
                    listBox_babaadi.Items.Add(satir);
                }

                bilgioku.Close();
            }
            catch
            {
            }
        }

        private void eleman_tiklanirsa(object sender, EventArgs e)
        {
            int indis;
            indis = (sender as ListBox).SelectedIndex;
            listBox_adisoyadi.SelectedIndex = indis;
            listBox_bolumu.SelectedIndex = indis;
            listBox_babaadi.SelectedIndex = indis;
            int top_indis;
            top_indis = (sender as ListBox).TopIndex;
            listBox_adisoyadi.TopIndex = top_indis;
            listBox_bolumu.TopIndex = top_indis;
            listBox_babaadi.TopIndex = top_indis;
        }

        private void Btn_sil_Click(object sender, EventArgs e)
        {
            int indis;
            indis = listBox_adisoyadi.SelectedIndex;
            if (indis < 0)
                MessageBox.Show("Silinecek olan elemanı seçiniz");
            else
            {
                listBox_adisoyadi.Items.RemoveAt(indis);
                listBox_bolumu.Items.RemoveAt(indis);
                listBox_babaadi.Items.RemoveAt(indis);
            }
        }
    }
}
