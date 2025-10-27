namespace Code_NT106.Q13._2_Lab02_23520806
{
    partial class Lab02_Bai01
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
            this.BTwrite = new System.Windows.Forms.Button();
            this.rTBdata = new System.Windows.Forms.RichTextBox();
            this.LBtitle = new System.Windows.Forms.Label();
            this.BTexit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BTread
            // 
            this.BTread.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTread.Location = new System.Drawing.Point(69, 99);
            this.BTread.Name = "BTread";
            this.BTread.Size = new System.Drawing.Size(118, 69);
            this.BTread.TabIndex = 1;
            this.BTread.Text = "Đọc file";
            this.BTread.UseVisualStyleBackColor = true;
            this.BTread.Click += new System.EventHandler(this.BTread_Click);
            // 
            // BTwrite
            // 
            this.BTwrite.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTwrite.Location = new System.Drawing.Point(69, 226);
            this.BTwrite.Name = "BTwrite";
            this.BTwrite.Size = new System.Drawing.Size(118, 69);
            this.BTwrite.TabIndex = 2;
            this.BTwrite.Text = "Ghi file";
            this.BTwrite.UseVisualStyleBackColor = true;
            this.BTwrite.Click += new System.EventHandler(this.BTwrite_Click);
            // 
            // rTBdata
            // 
            this.rTBdata.Location = new System.Drawing.Point(257, 50);
            this.rTBdata.Name = "rTBdata";
            this.rTBdata.Size = new System.Drawing.Size(507, 322);
            this.rTBdata.TabIndex = 3;
            this.rTBdata.Text = "";
            this.rTBdata.TextChanged += new System.EventHandler(this.rTBdata_TextChanged);
            // 
            // LBtitle
            // 
            this.LBtitle.AutoSize = true;
            this.LBtitle.Font = new System.Drawing.Font("Arial Black", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBtitle.Location = new System.Drawing.Point(377, 14);
            this.LBtitle.Name = "LBtitle";
            this.LBtitle.Size = new System.Drawing.Size(74, 26);
            this.LBtitle.TabIndex = 4;
            this.LBtitle.Text = "Bài 01";
            this.LBtitle.Click += new System.EventHandler(this.LBtitle_Click);
            // 
            // BTexit
            // 
            this.BTexit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.BTexit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTexit.Location = new System.Drawing.Point(69, 338);
            this.BTexit.Name = "BTexit";
            this.BTexit.Size = new System.Drawing.Size(118, 34);
            this.BTexit.TabIndex = 5;
            this.BTexit.Text = "Thoát";
            this.BTexit.UseVisualStyleBackColor = false;
            this.BTexit.Click += new System.EventHandler(this.BTexit_Click);
            // 
            // Lab02_Bai01
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BTexit);
            this.Controls.Add(this.LBtitle);
            this.Controls.Add(this.rTBdata);
            this.Controls.Add(this.BTwrite);
            this.Controls.Add(this.BTread);
            this.Name = "Lab02_Bai01";
            this.Text = "Lab02_Bai01";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTread;
        private System.Windows.Forms.Button BTwrite;
        private System.Windows.Forms.RichTextBox rTBdata;
        private System.Windows.Forms.Label LBtitle;
        private System.Windows.Forms.Button BTexit;
    }
}