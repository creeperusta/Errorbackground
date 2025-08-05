namespace Errorbackground
{
    partial class Form1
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
            this.Error = new System.ComponentModel.BackgroundWorker();
            this.Errorbutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Errorbutton
            // 
            this.Errorbutton.Location = new System.Drawing.Point(258, 151);
            this.Errorbutton.Name = "Errorbutton";
            this.Errorbutton.Size = new System.Drawing.Size(205, 78);
            this.Errorbutton.TabIndex = 0;
            this.Errorbutton.Text = "mzzwzqddaddqqnq";
            this.Errorbutton.UseVisualStyleBackColor = true;
            this.Errorbutton.Click += new System.EventHandler(this.Errorbutton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Errorbutton);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.ComponentModel.BackgroundWorker Error;
        private System.Windows.Forms.Button Errorbutton;
    }
}

