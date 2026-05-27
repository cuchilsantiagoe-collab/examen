namespace examen
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.nt1 = new System.Windows.Forms.TextBox();
            this.nt2 = new System.Windows.Forms.TextBox();
            this.nt3 = new System.Windows.Forms.TextBox();
            this.nt4 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // nt1
            // 
            this.nt1.Location = new System.Drawing.Point(433, 156);
            this.nt1.Name = "nt1";
            this.nt1.Size = new System.Drawing.Size(100, 20);
            this.nt1.TabIndex = 0;
            // 
            // nt2
            // 
            this.nt2.Location = new System.Drawing.Point(433, 198);
            this.nt2.Name = "nt2";
            this.nt2.Size = new System.Drawing.Size(100, 20);
            this.nt2.TabIndex = 1;
            // 
            // nt3
            // 
            this.nt3.Location = new System.Drawing.Point(433, 237);
            this.nt3.Name = "nt3";
            this.nt3.Size = new System.Drawing.Size(100, 20);
            this.nt3.TabIndex = 2;
            // 
            // nt4
            // 
            this.nt4.Location = new System.Drawing.Point(433, 274);
            this.nt4.Name = "nt4";
            this.nt4.Size = new System.Drawing.Size(100, 20);
            this.nt4.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(433, 111);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.nt4);
            this.Controls.Add(this.nt3);
            this.Controls.Add(this.nt2);
            this.Controls.Add(this.nt1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox nt1;
        private System.Windows.Forms.TextBox nt2;
        private System.Windows.Forms.TextBox nt3;
        private System.Windows.Forms.TextBox nt4;
        private System.Windows.Forms.Button button1;
    }
}