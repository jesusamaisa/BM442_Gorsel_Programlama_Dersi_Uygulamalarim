namespace OgrenciListeleri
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
            this.Txt_adisoyadi = new System.Windows.Forms.TextBox();
            this.listBox_adisoyadi = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Txt_bolumu = new System.Windows.Forms.TextBox();
            this.listBox_bolumu = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Txt_babaadi = new System.Windows.Forms.TextBox();
            this.listBox_babaadi = new System.Windows.Forms.ListBox();
            this.Btn_ekle = new System.Windows.Forms.Button();
            this.Btn_sil = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            this.label1.Text = "Öğrencinin Adı Soyadı";
            // 
            // Txt_adisoyadi
            // 
            this.Txt_adisoyadi.Location = new System.Drawing.Point(12, 32);
            this.Txt_adisoyadi.Name = "Txt_adisoyadi";
            this.Txt_adisoyadi.Size = new System.Drawing.Size(180, 23);
            this.Txt_adisoyadi.TabIndex = 1;
            this.Txt_adisoyadi.Text = "Muhammed İsa Erkan";
            // 
            // listBox_adisoyadi
            // 
            this.listBox_adisoyadi.Location = new System.Drawing.Point(12, 62);
            this.listBox_adisoyadi.Name = "listBox_adisoyadi";
            this.listBox_adisoyadi.ItemHeight = 15;
            this.listBox_adisoyadi.Size = new System.Drawing.Size(180, 260);
            this.listBox_adisoyadi.TabIndex = 2;
            this.listBox_adisoyadi.SelectedIndexChanged += new System.EventHandler(this.eleman_tiklanirsa);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(205, 12);
            this.label2.Name = "label2";
            this.label2.TabIndex = 3;
            this.label2.Text = "Öğrencinin Bölümü";
            // 
            // Txt_bolumu
            // 
            this.Txt_bolumu.Location = new System.Drawing.Point(205, 32);
            this.Txt_bolumu.Name = "Txt_bolumu";
            this.Txt_bolumu.Size = new System.Drawing.Size(180, 23);
            this.Txt_bolumu.TabIndex = 4;
            // 
            // listBox_bolumu
            // 
            this.listBox_bolumu.Location = new System.Drawing.Point(205, 62);
            this.listBox_bolumu.Name = "listBox_bolumu";
            this.listBox_bolumu.ItemHeight = 15;
            this.listBox_bolumu.Size = new System.Drawing.Size(180, 260);
            this.listBox_bolumu.TabIndex = 5;
            this.listBox_bolumu.SelectedIndexChanged += new System.EventHandler(this.eleman_tiklanirsa);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(398, 12);
            this.label3.Name = "label3";
            this.label3.TabIndex = 6;
            this.label3.Text = "Öğrencinin Baba Adı";
            // 
            // Txt_babaadi
            // 
            this.Txt_babaadi.Location = new System.Drawing.Point(398, 32);
            this.Txt_babaadi.Name = "Txt_babaadi";
            this.Txt_babaadi.Size = new System.Drawing.Size(180, 23);
            this.Txt_babaadi.TabIndex = 7;
            // 
            // listBox_babaadi
            // 
            this.listBox_babaadi.Location = new System.Drawing.Point(398, 62);
            this.listBox_babaadi.Name = "listBox_babaadi";
            this.listBox_babaadi.ItemHeight = 15;
            this.listBox_babaadi.Size = new System.Drawing.Size(180, 260);
            this.listBox_babaadi.TabIndex = 8;
            this.listBox_babaadi.SelectedIndexChanged += new System.EventHandler(this.eleman_tiklanirsa);
            // 
            // Btn_ekle
            // 
            this.Btn_ekle.Location = new System.Drawing.Point(12, 330);
            this.Btn_ekle.Name = "Btn_ekle";
            this.Btn_ekle.Size = new System.Drawing.Size(180, 35);
            this.Btn_ekle.TabIndex = 9;
            this.Btn_ekle.Text = "Listeye Ekle";
            this.Btn_ekle.UseVisualStyleBackColor = true;
            this.Btn_ekle.Click += new System.EventHandler(this.Btn_ekle_Click);
            // 
            // Btn_sil
            // 
            this.Btn_sil.Location = new System.Drawing.Point(205, 330);
            this.Btn_sil.Name = "Btn_sil";
            this.Btn_sil.Size = new System.Drawing.Size(180, 35);
            this.Btn_sil.TabIndex = 10;
            this.Btn_sil.Text = "Listeden Sil";
            this.Btn_sil.UseVisualStyleBackColor = true;
            this.Btn_sil.Click += new System.EventHandler(this.Btn_sil_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ClientSize = new System.Drawing.Size(600, 380);
            this.Controls.Add(this.Btn_sil);
            this.Controls.Add(this.Btn_ekle);
            this.Controls.Add(this.listBox_babaadi);
            this.Controls.Add(this.Txt_babaadi);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.listBox_bolumu);
            this.Controls.Add(this.Txt_bolumu);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.listBox_adisoyadi);
            this.Controls.Add(this.Txt_adisoyadi);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Muhammed İsa Erkan 221001019";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Txt_adisoyadi;
        private System.Windows.Forms.ListBox listBox_adisoyadi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Txt_bolumu;
        private System.Windows.Forms.ListBox listBox_bolumu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Txt_babaadi;
        private System.Windows.Forms.ListBox listBox_babaadi;
        private System.Windows.Forms.Button Btn_ekle;
        private System.Windows.Forms.Button Btn_sil;
    }
}
