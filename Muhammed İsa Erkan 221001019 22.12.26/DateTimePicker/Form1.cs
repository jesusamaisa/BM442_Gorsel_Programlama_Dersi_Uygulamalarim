using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DateTimePicker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Boolean mezun_oldu;

        private void Form1_Load(object sender, EventArgs e)
        {
            dateTimePicker_dogumtarihi.Format = DateTimePickerFormat.Short;
            dateTimePicker_kayittarihi.Format = DateTimePickerFormat.Short;
            dateTimePicker_mezuniyettarihi.Format = DateTimePickerFormat.Short;
            dateTimePicker_dogumtarihi.MaxDate = DateTime.Now;
            dateTimePicker_kayittarihi.MaxDate = DateTime.Now;
            dateTimePicker_mezuniyettarihi.ShowCheckBox = true;
            dateTimePicker_mezuniyettarihi.Checked = false;
            listBox1.Font = new Font("Courier New", 10, FontStyle.Regular);
        }

        private void button_ekle_Click(object sender, EventArgs e)
        {
            string ogrenci_adisoyadi, ogrenci_babaadi, ogrenci_dogumyeri;
            DateTime dogum_tarihi, kayit_tarihi, mezuniyet_tarihi;
            ogrenci_adisoyadi = textBox_adisoyadi.Text;
            ogrenci_babaadi = textBox_babaadi.Text;
            ogrenci_dogumyeri = textBox_dogumyeri.Text;
            dogum_tarihi = dateTimePicker_dogumtarihi.Value;
            kayit_tarihi = dateTimePicker_kayittarihi.Value;
            mezuniyet_tarihi = dateTimePicker_mezuniyettarihi.Value;
            if (dateTimePicker_mezuniyettarihi.Checked)
                mezun_oldu = true;
            else
                mezun_oldu = false;
            if (dogum_tarihi > kayit_tarihi)
            {
                MessageBox.Show("Doğum tarihi veya Kayıt tarihi yanlış girilmiş");
                return;
            }

            if (mezun_oldu)
            {
                if (kayit_tarihi > mezuniyet_tarihi)
                {
                    MessageBox.Show("Kayıt veya Mezuniyet tarihi yanlış girilmiş");
                    return;
                }
            }

            listBox1.Items.Add(ogrenci_adisoyadi.PadRight(15) + ogrenci_babaadi.PadLeft(10) + ogrenci_dogumyeri.PadLeft(10) +
                               dogum_tarihi.ToShortDateString().PadLeft(15) + kayit_tarihi.ToShortDateString().PadLeft(15) +
                               (mezun_oldu ? mezuniyet_tarihi.ToShortDateString() : "-").PadLeft(15));
        }

        private void button_sil_Click(object sender, EventArgs e)
        {
            listBox1.Items.Remove(listBox1.SelectedItem);
        }
    }
}
