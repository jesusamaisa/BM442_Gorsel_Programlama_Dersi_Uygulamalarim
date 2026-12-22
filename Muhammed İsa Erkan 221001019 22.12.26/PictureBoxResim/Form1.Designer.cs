namespace PictureBoxResim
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
            this.button_dosyadanyukle = new System.Windows.Forms.Button();
            this.button_panodanyapistir = new System.Windows.Forms.Button();
            this.button_panoyakopyala = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton_normal = new System.Windows.Forms.RadioButton();
            this.radioButton_sigdir = new System.Windows.Forms.RadioButton();
            this.radioButton_otoboyut = new System.Windows.Forms.RadioButton();
            this.radioButton_ortala = new System.Windows.Forms.RadioButton();
            this.checkBox_dose = new System.Windows.Forms.CheckBox();
            this.button_sil = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button_dosyadanyukle
            // 
            this.button_dosyadanyukle.Location = new System.Drawing.Point(12, 12);
            this.button_dosyadanyukle.Name = "button_dosyadanyukle";
            this.button_dosyadanyukle.Size = new System.Drawing.Size(170, 30);
            this.button_dosyadanyukle.TabIndex = 0;
            this.button_dosyadanyukle.Text = "Resmi dosyadan yükle";
            this.button_dosyadanyukle.UseVisualStyleBackColor = true;
            this.button_dosyadanyukle.Click += new System.EventHandler(this.button_dosyadanyukle_Click);
            // 
            // button_panodanyapistir
            // 
            this.button_panodanyapistir.Location = new System.Drawing.Point(12, 48);
            this.button_panodanyapistir.Name = "button_panodanyapistir";
            this.button_panodanyapistir.Size = new System.Drawing.Size(170, 30);
            this.button_panodanyapistir.TabIndex = 1;
            this.button_panodanyapistir.Text = "Resmi panodan yapıştır";
            this.button_panodanyapistir.UseVisualStyleBackColor = true;
            this.button_panodanyapistir.Click += new System.EventHandler(this.button_panodanyapistir_Click);
            // 
            // button_panoyakopyala
            // 
            this.button_panoyakopyala.Location = new System.Drawing.Point(12, 84);
            this.button_panoyakopyala.Name = "button_panoyakopyala";
            this.button_panoyakopyala.Size = new System.Drawing.Size(170, 30);
            this.button_panoyakopyala.TabIndex = 2;
            this.button_panoyakopyala.Text = "Resmi panoya kopyala";
            this.button_panoyakopyala.UseVisualStyleBackColor = true;
            this.button_panoyakopyala.Click += new System.EventHandler(this.button_panoyakopyala_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton_normal);
            this.groupBox1.Controls.Add(this.radioButton_sigdir);
            this.groupBox1.Controls.Add(this.radioButton_otoboyut);
            this.groupBox1.Controls.Add(this.radioButton_ortala);
            this.groupBox1.Location = new System.Drawing.Point(195, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(300, 105);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.Text = "Gösterim Modu";
            // 
            // radioButton_normal
            // 
            this.radioButton_normal.AutoSize = true;
            this.radioButton_normal.Location = new System.Drawing.Point(12, 25);
            this.radioButton_normal.Name = "radioButton_normal";
            this.radioButton_normal.Checked = true;
            this.radioButton_normal.TabIndex = 4;
            this.radioButton_normal.Text = "Normal";
            this.radioButton_normal.CheckedChanged += new System.EventHandler(this.radioButton_normal_CheckedChanged);
            // 
            // radioButton_sigdir
            // 
            this.radioButton_sigdir.AutoSize = true;
            this.radioButton_sigdir.Location = new System.Drawing.Point(150, 25);
            this.radioButton_sigdir.Name = "radioButton_sigdir";
            this.radioButton_sigdir.TabIndex = 5;
            this.radioButton_sigdir.Text = "Sığdır";
            this.radioButton_sigdir.CheckedChanged += new System.EventHandler(this.radioButton_sigdir_CheckedChanged);
            // 
            // radioButton_otoboyut
            // 
            this.radioButton_otoboyut.AutoSize = true;
            this.radioButton_otoboyut.Location = new System.Drawing.Point(12, 55);
            this.radioButton_otoboyut.Name = "radioButton_otoboyut";
            this.radioButton_otoboyut.TabIndex = 6;
            this.radioButton_otoboyut.Text = "Otomatik boyutlandır";
            this.radioButton_otoboyut.CheckedChanged += new System.EventHandler(this.radioButton_otoboyut_CheckedChanged);
            // 
            // radioButton_ortala
            // 
            this.radioButton_ortala.AutoSize = true;
            this.radioButton_ortala.Location = new System.Drawing.Point(150, 55);
            this.radioButton_ortala.Name = "radioButton_ortala";
            this.radioButton_ortala.TabIndex = 7;
            this.radioButton_ortala.Text = "Ortala";
            this.radioButton_ortala.CheckedChanged += new System.EventHandler(this.radioButton_ortala_CheckedChanged);
            // 
            // checkBox_dose
            // 
            this.checkBox_dose.AutoSize = true;
            this.checkBox_dose.Location = new System.Drawing.Point(505, 20);
            this.checkBox_dose.Name = "checkBox_dose";
            this.checkBox_dose.TabIndex = 8;
            this.checkBox_dose.Text = "Döşe";
            this.checkBox_dose.CheckedChanged += new System.EventHandler(this.checkBox_dose_CheckedChanged);
            // 
            // button_sil
            // 
            this.button_sil.Location = new System.Drawing.Point(505, 48);
            this.button_sil.Name = "button_sil";
            this.button_sil.Size = new System.Drawing.Size(100, 30);
            this.button_sil.TabIndex = 9;
            this.button_sil.Text = "Resmi sil";
            this.button_sil.UseVisualStyleBackColor = true;
            this.button_sil.Click += new System.EventHandler(this.button_sil_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 125);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Size = new System.Drawing.Size(595, 320);
            this.pictureBox1.TabIndex = 10;
            // 
            // openFileDialog1
            // 
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ClientSize = new System.Drawing.Size(620, 460);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button_sil);
            this.Controls.Add(this.checkBox_dose);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button_panoyakopyala);
            this.Controls.Add(this.button_panodanyapistir);
            this.Controls.Add(this.button_dosyadanyukle);
            this.Name = "Form1";
            this.Text = "Muhammed İsa Erkan 221001019";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button_dosyadanyukle;
        private System.Windows.Forms.Button button_panodanyapistir;
        private System.Windows.Forms.Button button_panoyakopyala;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton_normal;
        private System.Windows.Forms.RadioButton radioButton_sigdir;
        private System.Windows.Forms.RadioButton radioButton_otoboyut;
        private System.Windows.Forms.RadioButton radioButton_ortala;
        private System.Windows.Forms.CheckBox checkBox_dose;
        private System.Windows.Forms.Button button_sil;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
    }
}
