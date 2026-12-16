namespace PersonelKayit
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_adsoyad = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox_meslek = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBox_birim = new System.Windows.Forms.ComboBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.listBox3 = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.button_ekle = new System.Windows.Forms.Button();
            this.button_sil = new System.Windows.Forms.Button();
            this.button_degistir = new System.Windows.Forms.Button();
            this.button_arayaekle = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox_aranan = new System.Windows.Forms.TextBox();
            this.button_bul = new System.Windows.Forms.Button();
            this.button_sonrakinibul = new System.Windows.Forms.Button();
            this.button_yenikisi = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBox_adsoyad);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.comboBox_meslek);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.comboBox_birim);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(612, 95);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.Text = "Personel";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 25);
            this.label1.Name = "label1";
            this.label1.TabIndex = 1;
            this.label1.Text = "Adı Soyadı";
            // 
            // textBox_adsoyad
            // 
            this.textBox_adsoyad.Location = new System.Drawing.Point(12, 45);
            this.textBox_adsoyad.Name = "textBox_adsoyad";
            this.textBox_adsoyad.Size = new System.Drawing.Size(190, 23);
            this.textBox_adsoyad.TabIndex = 2;
            this.textBox_adsoyad.Text = "Muhammed İsa Erkan";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(212, 25);
            this.label2.Name = "label2";
            this.label2.TabIndex = 3;
            this.label2.Text = "Mesleği";
            // 
            // comboBox_meslek
            // 
            this.comboBox_meslek.Location = new System.Drawing.Point(212, 45);
            this.comboBox_meslek.Name = "comboBox_meslek";
            this.comboBox_meslek.Size = new System.Drawing.Size(190, 23);
            this.comboBox_meslek.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(412, 25);
            this.label3.Name = "label3";
            this.label3.TabIndex = 5;
            this.label3.Text = "Çalıştığı Birim";
            // 
            // comboBox_birim
            // 
            this.comboBox_birim.Location = new System.Drawing.Point(412, 45);
            this.comboBox_birim.Name = "comboBox_birim";
            this.comboBox_birim.Size = new System.Drawing.Size(185, 23);
            this.comboBox_birim.TabIndex = 6;
            // 
            // listBox1
            // 
            this.listBox1.Location = new System.Drawing.Point(12, 115);
            this.listBox1.Name = "listBox1";
            this.listBox1.ItemHeight = 15;
            this.listBox1.Size = new System.Drawing.Size(195, 220);
            this.listBox1.TabIndex = 7;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listbox_secim);
            // 
            // listBox2
            // 
            this.listBox2.Location = new System.Drawing.Point(212, 115);
            this.listBox2.Name = "listBox2";
            this.listBox2.ItemHeight = 15;
            this.listBox2.Size = new System.Drawing.Size(195, 220);
            this.listBox2.TabIndex = 8;
            this.listBox2.SelectedIndexChanged += new System.EventHandler(this.listbox_secim);
            // 
            // listBox3
            // 
            this.listBox3.Location = new System.Drawing.Point(412, 115);
            this.listBox3.Name = "listBox3";
            this.listBox3.ItemHeight = 15;
            this.listBox3.Size = new System.Drawing.Size(212, 220);
            this.listBox3.TabIndex = 9;
            this.listBox3.SelectedIndexChanged += new System.EventHandler(this.listbox_secim);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 345);
            this.label4.Name = "label4";
            this.label4.TabIndex = 10;
            this.label4.Text = "Seçili kayıt:";
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(95, 345);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 20);
            this.label5.TabIndex = 11;
            this.label5.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(140, 345);
            this.label7.Name = "label7";
            this.label7.TabIndex = 12;
            this.label7.Text = "Personel sayısı:";
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(250, 345);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 20);
            this.label6.TabIndex = 13;
            this.label6.Text = "0";
            // 
            // button_ekle
            // 
            this.button_ekle.Location = new System.Drawing.Point(300, 340);
            this.button_ekle.Name = "button_ekle";
            this.button_ekle.Size = new System.Drawing.Size(75, 30);
            this.button_ekle.TabIndex = 14;
            this.button_ekle.Text = "Ekle";
            this.button_ekle.UseVisualStyleBackColor = true;
            this.button_ekle.Click += new System.EventHandler(this.button_ekle_Click);
            // 
            // button_sil
            // 
            this.button_sil.Location = new System.Drawing.Point(380, 340);
            this.button_sil.Name = "button_sil";
            this.button_sil.Size = new System.Drawing.Size(75, 30);
            this.button_sil.TabIndex = 15;
            this.button_sil.Text = "Sil";
            this.button_sil.UseVisualStyleBackColor = true;
            this.button_sil.Click += new System.EventHandler(this.button_sil_Click);
            // 
            // button_degistir
            // 
            this.button_degistir.Location = new System.Drawing.Point(460, 340);
            this.button_degistir.Name = "button_degistir";
            this.button_degistir.Size = new System.Drawing.Size(80, 30);
            this.button_degistir.TabIndex = 16;
            this.button_degistir.Text = "Değiştir";
            this.button_degistir.UseVisualStyleBackColor = true;
            this.button_degistir.Click += new System.EventHandler(this.button_degistir_Click);
            // 
            // button_arayaekle
            // 
            this.button_arayaekle.Location = new System.Drawing.Point(545, 340);
            this.button_arayaekle.Name = "button_arayaekle";
            this.button_arayaekle.Size = new System.Drawing.Size(79, 30);
            this.button_arayaekle.TabIndex = 17;
            this.button_arayaekle.Text = "Araya Ekle";
            this.button_arayaekle.UseVisualStyleBackColor = true;
            this.button_arayaekle.Click += new System.EventHandler(this.button_arayaekle_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 382);
            this.label8.Name = "label8";
            this.label8.TabIndex = 18;
            this.label8.Text = "Aranan";
            // 
            // textBox_aranan
            // 
            this.textBox_aranan.Location = new System.Drawing.Point(70, 379);
            this.textBox_aranan.Name = "textBox_aranan";
            this.textBox_aranan.Size = new System.Drawing.Size(150, 23);
            this.textBox_aranan.TabIndex = 19;
            // 
            // button_bul
            // 
            this.button_bul.Location = new System.Drawing.Point(228, 376);
            this.button_bul.Name = "button_bul";
            this.button_bul.Size = new System.Drawing.Size(70, 30);
            this.button_bul.TabIndex = 20;
            this.button_bul.Text = "Bul";
            this.button_bul.UseVisualStyleBackColor = true;
            this.button_bul.Click += new System.EventHandler(this.button_bul_Click);
            // 
            // button_sonrakinibul
            // 
            this.button_sonrakinibul.Location = new System.Drawing.Point(303, 376);
            this.button_sonrakinibul.Name = "button_sonrakinibul";
            this.button_sonrakinibul.Size = new System.Drawing.Size(110, 30);
            this.button_sonrakinibul.TabIndex = 21;
            this.button_sonrakinibul.Text = "Sonrakini Bul";
            this.button_sonrakinibul.UseVisualStyleBackColor = true;
            this.button_sonrakinibul.Click += new System.EventHandler(this.button_sonrakinibul_Click);
            // 
            // button_yenikisi
            // 
            this.button_yenikisi.Location = new System.Drawing.Point(418, 376);
            this.button_yenikisi.Name = "button_yenikisi";
            this.button_yenikisi.Size = new System.Drawing.Size(206, 30);
            this.button_yenikisi.TabIndex = 22;
            this.button_yenikisi.Text = "Yeni Kişi";
            this.button_yenikisi.UseVisualStyleBackColor = true;
            this.button_yenikisi.Click += new System.EventHandler(this.button_yenikisi_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ClientSize = new System.Drawing.Size(640, 420);
            this.Controls.Add(this.button_yenikisi);
            this.Controls.Add(this.button_sonrakinibul);
            this.Controls.Add(this.button_bul);
            this.Controls.Add(this.textBox_aranan);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.button_arayaekle);
            this.Controls.Add(this.button_degistir);
            this.Controls.Add(this.button_sil);
            this.Controls.Add(this.button_ekle);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.listBox3);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Muhammed İsa Erkan 221001019";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_adsoyad;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox_meslek;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox_birim;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ListBox listBox2;
        private System.Windows.Forms.ListBox listBox3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button_ekle;
        private System.Windows.Forms.Button button_sil;
        private System.Windows.Forms.Button button_degistir;
        private System.Windows.Forms.Button button_arayaekle;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox_aranan;
        private System.Windows.Forms.Button button_bul;
        private System.Windows.Forms.Button button_sonrakinibul;
        private System.Windows.Forms.Button button_yenikisi;
    }
}
