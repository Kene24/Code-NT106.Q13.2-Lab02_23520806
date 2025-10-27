namespace Code_NT106.Q13._2_Lab02_23520806
{
    partial class Lab02_Bai06
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.listViewMonAn = new System.Windows.Forms.ListView();
            this.columnID = new System.Windows.Forms.ColumnHeader();
            this.columnTen = new System.Windows.Forms.ColumnHeader();
            this.columnNguoi = new System.Windows.Forms.ColumnHeader();
            this.txtTenMonAn = new System.Windows.Forms.TextBox();
            this.txtHinhAnh = new System.Windows.Forms.TextBox();
            this.numericNguoiDung = new System.Windows.Forms.NumericUpDown();
            this.txtNguoiDung = new System.Windows.Forms.TextBox();
            this.btnAddMonAn = new System.Windows.Forms.Button();
            this.btnAddNguoiDung = new System.Windows.Forms.Button();
            this.btnRandom = new System.Windows.Forms.Button();
            this.picMonAn = new System.Windows.Forms.PictureBox();
            this.lblTenMonAn = new System.Windows.Forms.Label();
            this.lblNguoiDung = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericNguoiDung)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMonAn)).BeginInit();
            this.SuspendLayout();
            // 
            // listViewMonAn
            // 
            this.listViewMonAn.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnID,
            this.columnTen,
            this.columnNguoi});
            this.listViewMonAn.FullRowSelect = true;
            this.listViewMonAn.GridLines = true;
            this.listViewMonAn.HideSelection = false;
            this.listViewMonAn.Location = new System.Drawing.Point(12, 12);
            this.listViewMonAn.Name = "listViewMonAn";
            this.listViewMonAn.Size = new System.Drawing.Size(450, 400);
            this.listViewMonAn.TabIndex = 0;
            this.listViewMonAn.UseCompatibleStateImageBehavior = false;
            this.listViewMonAn.View = System.Windows.Forms.View.Details;
            // 
            // columnID
            // 
            this.columnID.Text = "ID";
            this.columnID.Width = 50;
            // 
            // columnTen
            // 
            this.columnTen.Text = "Tên Món Ăn";
            this.columnTen.Width = 200;
            // 
            // columnNguoi
            // 
            this.columnNguoi.Text = "Người Đóng Góp";
            this.columnNguoi.Width = 180;
            // 
            // txtTenMonAn
            // 
            this.txtTenMonAn.Location = new System.Drawing.Point(480, 40);
            this.txtTenMonAn.Name = "txtTenMonAn";
            this.txtTenMonAn.Size = new System.Drawing.Size(200, 31);
            this.txtTenMonAn.TabIndex = 1;
            this.txtTenMonAn.Text = "Tên món ăn";
            // 
            // txtHinhAnh
            // 
            this.txtHinhAnh.Location = new System.Drawing.Point(480, 80);
            this.txtHinhAnh.Name = "txtHinhAnh";
            this.txtHinhAnh.Size = new System.Drawing.Size(200, 31);
            this.txtHinhAnh.TabIndex = 2;
            this.txtHinhAnh.Text = "Đường dẫn hình ảnh";
            // 
            // numericNguoiDung
            // 
            this.numericNguoiDung.Location = new System.Drawing.Point(480, 120);
            this.numericNguoiDung.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericNguoiDung.Name = "numericNguoiDung";
            this.numericNguoiDung.Size = new System.Drawing.Size(200, 31);
            this.numericNguoiDung.TabIndex = 3;
            this.numericNguoiDung.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtNguoiDung
            // 
            this.txtNguoiDung.Location = new System.Drawing.Point(480, 170);
            this.txtNguoiDung.Name = "txtNguoiDung";
            this.txtNguoiDung.Size = new System.Drawing.Size(200, 31);
            this.txtNguoiDung.TabIndex = 4;
            this.txtNguoiDung.Text = "Tên người dùng mới";
            // 
            // btnAddMonAn
            // 
            this.btnAddMonAn.Location = new System.Drawing.Point(480, 210);
            this.btnAddMonAn.Name = "btnAddMonAn";
            this.btnAddMonAn.Size = new System.Drawing.Size(200, 40);
            this.btnAddMonAn.TabIndex = 5;
            this.btnAddMonAn.Text = "Thêm Món Ăn";
            this.btnAddMonAn.UseVisualStyleBackColor = true;
            this.btnAddMonAn.Click += new System.EventHandler(this.btnAddMonAn_Click);
            // 
            // btnAddNguoiDung
            // 
            this.btnAddNguoiDung.Location = new System.Drawing.Point(480, 260);
            this.btnAddNguoiDung.Name = "btnAddNguoiDung";
            this.btnAddNguoiDung.Size = new System.Drawing.Size(200, 40);
            this.btnAddNguoiDung.TabIndex = 6;
            this.btnAddNguoiDung.Text = "Thêm Người Dùng";
            this.btnAddNguoiDung.UseVisualStyleBackColor = true;
            this.btnAddNguoiDung.Click += new System.EventHandler(this.btnAddNguoiDung_Click);
            // 
            // btnRandom
            // 
            this.btnRandom.Location = new System.Drawing.Point(480, 310);
            this.btnRandom.Name = "btnRandom";
            this.btnRandom.Size = new System.Drawing.Size(200, 40);
            this.btnRandom.TabIndex = 7;
            this.btnRandom.Text = "Chọn Ngẫu Nhiên";
            this.btnRandom.UseVisualStyleBackColor = true;
            this.btnRandom.Click += new System.EventHandler(this.btnRandom_Click);
            // 
            // picMonAn
            // 
            this.picMonAn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMonAn.Location = new System.Drawing.Point(700, 40);
            this.picMonAn.Name = "picMonAn";
            this.picMonAn.Size = new System.Drawing.Size(300, 300);
            this.picMonAn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picMonAn.TabIndex = 8;
            this.picMonAn.TabStop = false;
            // 
            // lblTenMonAn
            // 
            this.lblTenMonAn.AutoSize = true;
            this.lblTenMonAn.Location = new System.Drawing.Point(700, 350);
            this.lblTenMonAn.Name = "lblTenMonAn";
            this.lblTenMonAn.Size = new System.Drawing.Size(120, 25);
            this.lblTenMonAn.TabIndex = 9;
            this.lblTenMonAn.Text = "Tên Món Ăn";
            // 
            // lblNguoiDung
            // 
            this.lblNguoiDung.AutoSize = true;
            this.lblNguoiDung.Location = new System.Drawing.Point(700, 380);
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Size = new System.Drawing.Size(140, 25);
            this.lblNguoiDung.TabIndex = 10;
            this.lblNguoiDung.Text = "Người Đóng Góp";
            // 
            // Lab02_Bai06
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 450);
            this.Controls.Add(this.lblNguoiDung);
            this.Controls.Add(this.lblTenMonAn);
            this.Controls.Add(this.picMonAn);
            this.Controls.Add(this.btnRandom);
            this.Controls.Add(this.btnAddNguoiDung);
            this.Controls.Add(this.btnAddMonAn);
            this.Controls.Add(this.txtNguoiDung);
            this.Controls.Add(this.numericNguoiDung);
            this.Controls.Add(this.txtHinhAnh);
            this.Controls.Add(this.txtTenMonAn);
            this.Controls.Add(this.listViewMonAn);
            this.Name = "Lab02_Bai06";
            this.Text = "Lab02_Bai06 - Hôm nay ăn gì?";
            ((System.ComponentModel.ISupportInitialize)(this.numericNguoiDung)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMonAn)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListView listViewMonAn;
        private System.Windows.Forms.ColumnHeader columnID;
        private System.Windows.Forms.ColumnHeader columnTen;
        private System.Windows.Forms.ColumnHeader columnNguoi;
        private System.Windows.Forms.TextBox txtTenMonAn;
        private System.Windows.Forms.TextBox txtHinhAnh;
        private System.Windows.Forms.NumericUpDown numericNguoiDung;
        private System.Windows.Forms.TextBox txtNguoiDung;
        private System.Windows.Forms.Button btnAddMonAn;
        private System.Windows.Forms.Button btnAddNguoiDung;
        private System.Windows.Forms.Button btnRandom;
        private System.Windows.Forms.PictureBox picMonAn;
        private System.Windows.Forms.Label lblTenMonAn;
        private System.Windows.Forms.Label lblNguoiDung;
    }
}
