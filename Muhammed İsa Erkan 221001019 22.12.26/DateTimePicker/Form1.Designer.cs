namespace DateTimePicker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_adisoyadi = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_babaadi = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_dogumyeri = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dateTimePicker_dogumtarihi = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.dateTimePicker_kayittarihi = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.dateTimePicker_mezuniyettarihi = new System.Windows.Forms.DateTimePicker();
            this.button_ekle = new System.Windows.Forms.Button();
            this.button_sil = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            this.label1.Text = "Adı Soyadı";
            // 
            // textBox_adisoyadi
            // 
            this.textBox_adisoyadi.Location = new System.Drawing.Point(110, 12);
            this.textBox_adisoyadi.Name = "textBox_adisoyadi";
            this.textBox_adisoyadi.Size = new System.Drawing.Size(150, 23);
            this.textBox_adisoyadi.TabIndex = 1;
            this.textBox_adisoyadi.Text = "Muhammed İsa Erkan";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 46);
            this.label2.Name = "label2";
            this.label2.TabIndex = 2;
            this.label2.Text = "Baba Adı";
            // 
            // textBox_babaadi
            // 
            this.textBox_babaadi.Location = new System.Drawing.Point(110, 43);
            this.textBox_babaadi.Name = "textBox_babaadi";
            this.textBox_babaadi.Size = new System.Drawing.Size(150, 23);
            this.textBox_babaadi.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 77);
            this.label3.Name = "label3";
            this.label3.TabIndex = 4;
            this.label3.Text = "Doğum Yeri";
            // 
            // textBox_dogumyeri
            // 
            this.textBox_dogumyeri.Location = new System.Drawing.Point(110, 74);
            this.textBox_dogumyeri.Name = "textBox_dogumyeri";
            this.textBox_dogumyeri.Size = new System.Drawing.Size(150, 23);
            this.textBox_dogumyeri.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(280, 15);
            this.label4.Name = "label4";
            this.label4.TabIndex = 6;
            this.label4.Text = "Doğum Tarihi";
            // 
            // dateTimePicker_dogumtarihi
            // 
            this.dateTimePicker_dogumtarihi.Location = new System.Drawing.Point(390, 12);
            this.dateTimePicker_dogumtarihi.Name = "dateTimePicker_dogumtarihi";
            this.dateTimePicker_dogumtarihi.Size = new System.Drawing.Size(150, 23);
            this.dateTimePicker_dogumtarihi.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(280, 46);
            this.label5.Name = "label5";
            this.label5.TabIndex = 8;
            this.label5.Text = "Kayıt Tarihi";
            // 
            // dateTimePicker_kayittarihi
            // 
            this.dateTimePicker_kayittarihi.Location = new System.Drawing.Point(390, 43);
            this.dateTimePicker_kayittarihi.Name = "dateTimePicker_kayittarihi";
            this.dateTimePicker_kayittarihi.Size = new System.Drawing.Size(150, 23);
            this.dateTimePicker_kayittarihi.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(280, 77);
            this.label6.Name = "label6";
            this.label6.TabIndex = 10;
            this.label6.Text = "Mezuniyet Tarihi";
            // 
            // dateTimePicker_mezuniyettarihi
            // 
            this.dateTimePicker_mezuniyettarihi.Location = new System.Drawing.Point(390, 74);
            this.dateTimePicker_mezuniyettarihi.Name = "dateTimePicker_mezuniyettarihi";
            this.dateTimePicker_mezuniyettarihi.Size = new System.Drawing.Size(150, 23);
            this.dateTimePicker_mezuniyettarihi.TabIndex = 11;
            // 
            // button_ekle
            // 
            this.button_ekle.Location = new System.Drawing.Point(560, 10);
            this.button_ekle.Name = "button_ekle";
            this.button_ekle.Size = new System.Drawing.Size(140, 30);
            this.button_ekle.TabIndex = 12;
            this.button_ekle.Text = "Ekle";
            this.button_ekle.UseVisualStyleBackColor = true;
            this.button_ekle.Click += new System.EventHandler(this.button_ekle_Click);
            // 
            // button_sil
            // 
            this.button_sil.Location = new System.Drawing.Point(560, 45);
            this.button_sil.Name = "button_sil";
            this.button_sil.Size = new System.Drawing.Size(140, 30);
            this.button_sil.TabIndex = 13;
            this.button_sil.Text = "Sil";
            this.button_sil.UseVisualStyleBackColor = true;
            this.button_sil.Click += new System.EventHandler(this.button_sil_Click);
            // 
            // listBox1
            // 
            this.listBox1.Location = new System.Drawing.Point(12, 110);
            this.listBox1.Name = "listBox1";
            this.listBox1.ItemHeight = 15;
            this.listBox1.Size = new System.Drawing.Size(690, 256);
            this.listBox1.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ClientSize = new System.Drawing.Size(720, 380);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.button_sil);
            this.Controls.Add(this.button_ekle);
            this.Controls.Add(this.dateTimePicker_mezuniyettarihi);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dateTimePicker_kayittarihi);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dateTimePicker_dogumtarihi);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox_dogumyeri);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox_babaadi);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_adisoyadi);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Muhammed İsa Erkan 221001019";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_adisoyadi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_babaadi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_dogumyeri;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dateTimePicker_dogumtarihi;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dateTimePicker_kayittarihi;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dateTimePicker_mezuniyettarihi;
        private System.Windows.Forms.Button button_ekle;
        private System.Windows.Forms.Button button_sil;
        private System.Windows.Forms.ListBox listBox1;
    }
}
