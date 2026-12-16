namespace CokSecimliListe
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
            this.textBox_isimgir = new System.Windows.Forms.TextBox();
            this.button_ekle = new System.Windows.Forms.Button();
            this.button_sil = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.button_sagaaktar = new System.Windows.Forms.Button();
            this.button_solaaktar = new System.Windows.Forms.Button();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // textBox_isimgir
            // 
            this.textBox_isimgir.Location = new System.Drawing.Point(12, 12);
            this.textBox_isimgir.Name = "textBox_isimgir";
            this.textBox_isimgir.Size = new System.Drawing.Size(190, 23);
            this.textBox_isimgir.TabIndex = 0;
            this.textBox_isimgir.Text = "Muhammed İsa Erkan";
            // 
            // button_ekle
            // 
            this.button_ekle.Location = new System.Drawing.Point(210, 10);
            this.button_ekle.Name = "button_ekle";
            this.button_ekle.Size = new System.Drawing.Size(75, 28);
            this.button_ekle.TabIndex = 1;
            this.button_ekle.Text = "Ekle";
            this.button_ekle.UseVisualStyleBackColor = true;
            this.button_ekle.Click += new System.EventHandler(this.button_ekle_Click);
            // 
            // button_sil
            // 
            this.button_sil.Location = new System.Drawing.Point(290, 10);
            this.button_sil.Name = "button_sil";
            this.button_sil.Size = new System.Drawing.Size(75, 28);
            this.button_sil.TabIndex = 2;
            this.button_sil.Text = "Sil";
            this.button_sil.UseVisualStyleBackColor = true;
            this.button_sil.Click += new System.EventHandler(this.button_sil_Click);
            // 
            // listBox1
            // 
            this.listBox1.Location = new System.Drawing.Point(12, 45);
            this.listBox1.Name = "listBox1";
            this.listBox1.ItemHeight = 15;
            this.listBox1.Size = new System.Drawing.Size(190, 280);
            this.listBox1.TabIndex = 3;
            // 
            // button_sagaaktar
            // 
            this.button_sagaaktar.Location = new System.Drawing.Point(210, 120);
            this.button_sagaaktar.Name = "button_sagaaktar";
            this.button_sagaaktar.Size = new System.Drawing.Size(50, 35);
            this.button_sagaaktar.TabIndex = 4;
            this.button_sagaaktar.Text = ">>";
            this.button_sagaaktar.UseVisualStyleBackColor = true;
            this.button_sagaaktar.Click += new System.EventHandler(this.button_sagaaktar_Click);
            // 
            // button_solaaktar
            // 
            this.button_solaaktar.Location = new System.Drawing.Point(210, 165);
            this.button_solaaktar.Name = "button_solaaktar";
            this.button_solaaktar.Size = new System.Drawing.Size(50, 35);
            this.button_solaaktar.TabIndex = 5;
            this.button_solaaktar.Text = "<<";
            this.button_solaaktar.UseVisualStyleBackColor = true;
            this.button_solaaktar.Click += new System.EventHandler(this.button_solaaktar_Click);
            // 
            // listBox2
            // 
            this.listBox2.Location = new System.Drawing.Point(268, 45);
            this.listBox2.Name = "listBox2";
            this.listBox2.ItemHeight = 15;
            this.listBox2.Size = new System.Drawing.Size(195, 280);
            this.listBox2.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ClientSize = new System.Drawing.Size(480, 340);
            this.Controls.Add(this.listBox2);
            this.Controls.Add(this.button_solaaktar);
            this.Controls.Add(this.button_sagaaktar);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.button_sil);
            this.Controls.Add(this.button_ekle);
            this.Controls.Add(this.textBox_isimgir);
            this.Name = "Form1";
            this.Text = "Muhammed İsa Erkan 221001019";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_isimgir;
        private System.Windows.Forms.Button button_ekle;
        private System.Windows.Forms.Button button_sil;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button button_sagaaktar;
        private System.Windows.Forms.Button button_solaaktar;
        private System.Windows.Forms.ListBox listBox2;
    }
}
