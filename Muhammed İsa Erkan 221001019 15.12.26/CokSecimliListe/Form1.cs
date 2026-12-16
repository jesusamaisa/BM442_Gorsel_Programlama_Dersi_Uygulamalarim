using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CokSecimliListe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listBox1.SelectionMode = SelectionMode.MultiSimple;
            listBox2.SelectionMode = SelectionMode.MultiExtended;
            listBox1.Items.AddRange(new string[] { "serdar", "funda", "didem", "ahmet", "mehmet", "ayşe", "fatma" });
        }

        private void button_ekle_Click(object sender, EventArgs e)
        {
            if (textBox_isimgir.Text.Trim() != "")
                listBox1.Items.Add(textBox_isimgir.Text);
        }

        private void button_sil_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndices.Count == 0) return;
            DialogResult c;
            c = MessageBox.Show(listBox1.SelectedIndices.Count.ToString() + " eleman silinsin mi?", "Sil", MessageBoxButtons.YesNo);
            if (c == DialogResult.Yes)
            {
                for (int i = listBox1.SelectedIndices.Count - 1; i >= 0; i--)
                    listBox1.Items.RemoveAt(listBox1.SelectedIndices[i]);
            }
        }

        private void button_sagaaktar_Click(object sender, EventArgs e)
        {
            for (int i = listBox1.SelectedIndices.Count - 1; i >= 0; i--)
            {
                listBox2.Items.Add(listBox1.SelectedItems[i]);
                listBox1.Items.RemoveAt(listBox1.SelectedIndices[i]);
            }
        }

        private void button_solaaktar_Click(object sender, EventArgs e)
        {
            for (int i = listBox2.SelectedIndices.Count - 1; i >= 0; i--)
            {
                listBox1.Items.Add(listBox2.SelectedItems[i]);
                listBox2.Items.RemoveAt(listBox2.SelectedIndices[i]);
            }
        }
    }
}
