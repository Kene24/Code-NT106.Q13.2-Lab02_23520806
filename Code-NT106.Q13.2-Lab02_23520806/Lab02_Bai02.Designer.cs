namespace Code_NT106.Q13._2_Lab02_23520806
{
    partial class Lab02_Bai02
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
            this.BTexit = new System.Windows.Forms.Button();
            this.LBfilename = new System.Windows.Forms.Label();
            this.LBsize = new System.Windows.Forms.Label();
            this.LBurl = new System.Windows.Forms.Label();
            this.LBlinecount = new System.Windows.Forms.Label();
            this.LBwordscount = new System.Windows.Forms.Label();
            this.LBcharactercount = new System.Windows.Forms.Label();
            this.LBtitle = new System.Windows.Forms.Label();
            this.TBfilename = new System.Windows.Forms.TextBox();
            this.TBsize = new System.Windows.Forms.TextBox();
            this.TBlinecount = new System.Windows.Forms.TextBox();
            this.TBurl = new System.Windows.Forms.TextBox();
            this.TBcharactercount = new System.Windows.Forms.TextBox();
            this.TBwordscount = new System.Windows.Forms.TextBox();
            this.rTBdata = new System.Windows.Forms.RichTextBox();
            this.BTread = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BTexit
            // 
            this.BTexit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.BTexit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTexit.Location = new System.Drawing.Point(38, 378);
            this.BTexit.Name = "BTexit";
            this.BTexit.Size = new System.Drawing.Size(413, 34);
            this.BTexit.TabIndex = 6;
            this.BTexit.Text = "Thoát";
            this.BTexit.UseVisualStyleBackColor = false;
            this.BTexit.Click += new System.EventHandler(this.BTexit_Click);
            // 
            // LBfilename
            // 
            this.LBfilename.AutoSize = true;
            this.LBfilename.Location = new System.Drawing.Point(35, 131);
            this.LBfilename.Name = "LBfilename";
            this.LBfilename.Size = new System.Drawing.Size(72, 16);
            this.LBfilename.TabIndex = 7;
            this.LBfilename.Text = "File  name:";
            // 
            // LBsize
            // 
            this.LBsize.AutoSize = true;
            this.LBsize.Location = new System.Drawing.Point(35, 172);
            this.LBsize.Name = "LBsize";
            this.LBsize.Size = new System.Drawing.Size(36, 16);
            this.LBsize.TabIndex = 8;
            this.LBsize.Text = "Size:";
            // 
            // LBurl
            // 
            this.LBurl.AutoSize = true;
            this.LBurl.Location = new System.Drawing.Point(35, 214);
            this.LBurl.Name = "LBurl";
            this.LBurl.Size = new System.Drawing.Size(34, 16);
            this.LBurl.TabIndex = 9;
            this.LBurl.Text = "URL";
            // 
            // LBlinecount
            // 
            this.LBlinecount.AutoSize = true;
            this.LBlinecount.Location = new System.Drawing.Point(35, 252);
            this.LBlinecount.Name = "LBlinecount";
            this.LBlinecount.Size = new System.Drawing.Size(70, 16);
            this.LBlinecount.TabIndex = 10;
            this.LBlinecount.Text = "Line count:";
            // 
            // LBwordscount
            // 
            this.LBwordscount.AutoSize = true;
            this.LBwordscount.Location = new System.Drawing.Point(35, 293);
            this.LBwordscount.Name = "LBwordscount";
            this.LBwordscount.Size = new System.Drawing.Size(85, 16);
            this.LBwordscount.TabIndex = 11;
            this.LBwordscount.Text = "Words count:";
            // 
            // LBcharactercount
            // 
            this.LBcharactercount.AutoSize = true;
            this.LBcharactercount.Location = new System.Drawing.Point(35, 330);
            this.LBcharactercount.Name = "LBcharactercount";
            this.LBcharactercount.Size = new System.Drawing.Size(103, 16);
            this.LBcharactercount.TabIndex = 12;
            this.LBcharactercount.Text = "Character count:";
            // 
            // LBtitle
            // 
            this.LBtitle.AutoSize = true;
            this.LBtitle.Font = new System.Drawing.Font("Arial Black", 10.8F, System.Drawing.FontStyle.Bold);
            this.LBtitle.Location = new System.Drawing.Point(377, 22);
            this.LBtitle.Name = "LBtitle";
            this.LBtitle.Size = new System.Drawing.Size(74, 26);
            this.LBtitle.TabIndex = 13;
            this.LBtitle.Text = "Bài 02";
            // 
            // TBfilename
            // 
            this.TBfilename.Location = new System.Drawing.Point(147, 131);
            this.TBfilename.Name = "TBfilename";
            this.TBfilename.ReadOnly = true;
            this.TBfilename.Size = new System.Drawing.Size(304, 22);
            this.TBfilename.TabIndex = 14;
            // 
            // TBsize
            // 
            this.TBsize.Location = new System.Drawing.Point(147, 167);
            this.TBsize.Name = "TBsize";
            this.TBsize.ReadOnly = true;
            this.TBsize.Size = new System.Drawing.Size(304, 22);
            this.TBsize.TabIndex = 15;
            // 
            // TBlinecount
            // 
            this.TBlinecount.Location = new System.Drawing.Point(147, 248);
            this.TBlinecount.Name = "TBlinecount";
            this.TBlinecount.ReadOnly = true;
            this.TBlinecount.Size = new System.Drawing.Size(304, 22);
            this.TBlinecount.TabIndex = 17;
            // 
            // TBurl
            // 
            this.TBurl.Location = new System.Drawing.Point(147, 209);
            this.TBurl.Name = "TBurl";
            this.TBurl.ReadOnly = true;
            this.TBurl.Size = new System.Drawing.Size(304, 22);
            this.TBurl.TabIndex = 16;
            // 
            // TBcharactercount
            // 
            this.TBcharactercount.Location = new System.Drawing.Point(147, 328);
            this.TBcharactercount.Name = "TBcharactercount";
            this.TBcharactercount.ReadOnly = true;
            this.TBcharactercount.Size = new System.Drawing.Size(304, 22);
            this.TBcharactercount.TabIndex = 19;
            // 
            // TBwordscount
            // 
            this.TBwordscount.Location = new System.Drawing.Point(147, 290);
            this.TBwordscount.Name = "TBwordscount";
            this.TBwordscount.ReadOnly = true;
            this.TBwordscount.Size = new System.Drawing.Size(304, 22);
            this.TBwordscount.TabIndex = 18;
            // 
            // rTBdata
            // 
            this.rTBdata.Location = new System.Drawing.Point(477, 71);
            this.rTBdata.Name = "rTBdata";
            this.rTBdata.ReadOnly = true;
            this.rTBdata.Size = new System.Drawing.Size(280, 340);
            this.rTBdata.TabIndex = 20;
            this.rTBdata.Text = "";
            // 
            // BTread
            // 
            this.BTread.BackColor = System.Drawing.Color.White;
            this.BTread.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTread.Location = new System.Drawing.Point(38, 71);
            this.BTread.Name = "BTread";
            this.BTread.Size = new System.Drawing.Size(413, 34);
            this.BTread.TabIndex = 21;
            this.BTread.Text = "Read file";
            this.BTread.UseVisualStyleBackColor = false;
            this.BTread.Click += new System.EventHandler(this.BTread_Click);
            // 
            // Lab02_Bai02
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BTread);
            this.Controls.Add(this.rTBdata);
            this.Controls.Add(this.TBcharactercount);
            this.Controls.Add(this.TBwordscount);
            this.Controls.Add(this.TBlinecount);
            this.Controls.Add(this.TBurl);
            this.Controls.Add(this.TBsize);
            this.Controls.Add(this.TBfilename);
            this.Controls.Add(this.LBtitle);
            this.Controls.Add(this.LBcharactercount);
            this.Controls.Add(this.LBwordscount);
            this.Controls.Add(this.LBlinecount);
            this.Controls.Add(this.LBurl);
            this.Controls.Add(this.LBsize);
            this.Controls.Add(this.LBfilename);
            this.Controls.Add(this.BTexit);
            this.Name = "Lab02_Bai02";
            this.Text = "Lab02_Bai02";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BTexit;
        private System.Windows.Forms.Label LBfilename;
        private System.Windows.Forms.Label LBsize;
        private System.Windows.Forms.Label LBurl;
        private System.Windows.Forms.Label LBlinecount;
        private System.Windows.Forms.Label LBwordscount;
        private System.Windows.Forms.Label LBcharactercount;
        private System.Windows.Forms.Label LBtitle;
        private System.Windows.Forms.TextBox TBfilename;
        private System.Windows.Forms.TextBox TBsize;
        private System.Windows.Forms.TextBox TBlinecount;
        private System.Windows.Forms.TextBox TBurl;
        private System.Windows.Forms.TextBox TBcharactercount;
        private System.Windows.Forms.TextBox TBwordscount;
        private System.Windows.Forms.RichTextBox rTBdata;
        private System.Windows.Forms.Button BTread;
    }
}