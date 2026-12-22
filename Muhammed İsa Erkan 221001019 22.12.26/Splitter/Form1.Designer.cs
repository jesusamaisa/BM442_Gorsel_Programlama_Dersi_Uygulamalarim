namespace Splitter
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
            this.button1 = new System.Windows.Forms.Button();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(0, 0);
            this.button1.Name = "button1";
            this.button1.Dock = System.Windows.Forms.DockStyle.Top;
            this.button1.Size = new System.Drawing.Size(360, 100);
            this.button1.TabIndex = 0;
            this.button1.Text = "button1 (Dock = Top)";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(0, 100);
            this.splitter1.Name = "splitter1";
            this.splitter1.Dock = System.Windows.Forms.DockStyle.Top;
            this.splitter1.BackColor = System.Drawing.Color.SteelBlue;
            this.splitter1.Size = new System.Drawing.Size(360, 5);
            this.splitter1.TabIndex = 1;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(0, 105);
            this.button2.Name = "button2";
            this.button2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button2.Size = new System.Drawing.Size(360, 195);
            this.button2.TabIndex = 2;
            this.button2.Text = "button2 (Dock = Fill)";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ClientSize = new System.Drawing.Size(360, 300);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.splitter1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Muhammed İsa Erkan 221001019";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.Button button2;
    }
}
