namespace Code_NT106.Q13._2_Lab02_23520806
{
    partial class Lab02_Bai03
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
            this.BTread = new System.Windows.Forms.Button();
            this.BTexit = new System.Windows.Forms.Button();
            this.rTBinput = new System.Windows.Forms.RichTextBox();
            this.rTBoutput = new System.Windows.Forms.RichTextBox();
            this.LBtitle = new System.Windows.Forms.Label();
            this.LBinput = new System.Windows.Forms.Label();
            this.LBoutput = new System.Windows.Forms.Label();
            this.BTwrite = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BTread
            // 
            this.BTread.BackColor = System.Drawing.Color.White;
            this.BTread.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTread.Location = new System.Drawing.Point(38, 378);
            this.BTread.Name = "BTread";
            this.BTread.Size = new System.Drawing.Size(155, 34);
            this.BTread.TabIndex = 22;
            this.BTread.Text = "Read file";
            this.BTread.UseVisualStyleBackColor = false;
            this.BTread.Click += new System.EventHandler(this.BTread_Click);
            // 
            // BTexit
            // 
            this.BTexit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.BTexit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTexit.Location = new System.Drawing.Point(430, 378);
            this.BTexit.Name = "BTexit";
            this.BTexit.Size = new System.Drawing.Size(331, 34);
            this.BTexit.TabIndex = 23;
            this.BTexit.Text = "Thoát";
            this.BTexit.UseVisualStyleBackColor = false;
            this.BTexit.Click += new System.EventHandler(this.BTexit_Click);
            // 
            // rTBinput
            // 
            this.rTBinput.Location = new System.Drawing.Point(38, 102);
            this.rTBinput.Name = "rTBinput";
            this.rTBinput.ReadOnly = true;
            this.rTBinput.Size = new System.Drawing.Size(331, 258);
            this.rTBinput.TabIndex = 24;
            this.rTBinput.Text = "";
            // 
            // rTBoutput
            // 
            this.rTBoutput.Location = new System.Drawing.Point(430, 102);
            this.rTBoutput.Name = "rTBoutput";
            this.rTBoutput.ReadOnly = true;
            this.rTBoutput.Size = new System.Drawing.Size(331, 258);
            this.rTBoutput.TabIndex = 25;
            this.rTBoutput.Text = "";
            // 
            // LBtitle
            // 
            this.LBtitle.AutoSize = true;
            this.LBtitle.Font = new System.Drawing.Font("Arial Black", 10.8F, System.Drawing.FontStyle.Bold);
            this.LBtitle.Location = new System.Drawing.Point(361, 22);
            this.LBtitle.Name = "LBtitle";
            this.LBtitle.Size = new System.Drawing.Size(74, 26);
            this.LBtitle.TabIndex = 26;
            this.LBtitle.Text = "Bài 03";
            this.LBtitle.Click += new System.EventHandler(this.LBtitle_Click);
            // 
            // LBinput
            // 
            this.LBinput.AutoSize = true;
            this.LBinput.Location = new System.Drawing.Point(180, 74);
            this.LBinput.Name = "LBinput";
            this.LBinput.Size = new System.Drawing.Size(38, 16);
            this.LBinput.TabIndex = 27;
            this.LBinput.Text = "input:";
            // 
            // LBoutput
            // 
            this.LBoutput.AutoSize = true;
            this.LBoutput.Location = new System.Drawing.Point(579, 74);
            this.LBoutput.Name = "LBoutput";
            this.LBoutput.Size = new System.Drawing.Size(46, 16);
            this.LBoutput.TabIndex = 28;
            this.LBoutput.Text = "output:";
            // 
            // BTwrite
            // 
            this.BTwrite.BackColor = System.Drawing.Color.White;
            this.BTwrite.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTwrite.Location = new System.Drawing.Point(214, 378);
            this.BTwrite.Name = "BTwrite";
            this.BTwrite.Size = new System.Drawing.Size(155, 34);
            this.BTwrite.TabIndex = 29;
            this.BTwrite.Text = "Write file";
            this.BTwrite.UseVisualStyleBackColor = false;
            this.BTwrite.Click += new System.EventHandler(this.BTwrite_Click);
            // 
            // Lab02_Bai03
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BTwrite);
            this.Controls.Add(this.LBoutput);
            this.Controls.Add(this.LBinput);
            this.Controls.Add(this.LBtitle);
            this.Controls.Add(this.rTBoutput);
            this.Controls.Add(this.rTBinput);
            this.Controls.Add(this.BTexit);
            this.Controls.Add(this.BTread);
            this.Name = "Lab02_Bai03";
            this.Text = "Lab02_Bai03";
            this.Load += new System.EventHandler(this.Lab02_Bai03_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTread;
        private System.Windows.Forms.Button BTexit;
        private System.Windows.Forms.RichTextBox rTBinput;
        private System.Windows.Forms.RichTextBox rTBoutput;
        private System.Windows.Forms.Label LBtitle;
        private System.Windows.Forms.Label LBinput;
        private System.Windows.Forms.Label LBoutput;
        private System.Windows.Forms.Button BTwrite;
    }
}