using System.Drawing;
using System.Windows.Forms;

namespace Code_NT106.Q13._2_Lab02_23520806
{
    partial class Lab02_Bai05
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.clbRooms = new System.Windows.Forms.CheckedListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.cmbMovies = new System.Windows.Forms.ComboBox();
            this.cmbRoomSelect = new System.Windows.Forms.ComboBox();
            this.clbSeats = new System.Windows.Forms.CheckedListBox();
            this.btnBuy = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.BTexit = new System.Windows.Forms.Button();
            this.btRead = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(33, 20);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(268, 22);
            this.txtTitle.TabIndex = 0;
            this.txtTitle.Text = "Tên phim";
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(337, 20);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(139, 22);
            this.txtPrice.TabIndex = 1;
            this.txtPrice.Text = "Giá vé chuẩn";
            // 
            // clbRooms
            // 
            this.clbRooms.Location = new System.Drawing.Point(504, 14);
            this.clbRooms.Name = "clbRooms";
            this.clbRooms.Size = new System.Drawing.Size(124, 38);
            this.clbRooms.TabIndex = 2;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(662, 14);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(109, 45);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Thêm phim";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(662, 120);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(109, 49);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Ghi vào file";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(20, 90);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResult.Size = new System.Drawing.Size(608, 200);
            this.txtResult.TabIndex = 5;
            // 
            // cmbMovies
            // 
            this.cmbMovies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMovies.Location = new System.Drawing.Point(20, 310);
            this.cmbMovies.Name = "cmbMovies";
            this.cmbMovies.Size = new System.Drawing.Size(200, 24);
            this.cmbMovies.TabIndex = 6;
            // 
            // cmbRoomSelect
            // 
            this.cmbRoomSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomSelect.Location = new System.Drawing.Point(240, 310);
            this.cmbRoomSelect.Name = "cmbRoomSelect";
            this.cmbRoomSelect.Size = new System.Drawing.Size(100, 24);
            this.cmbRoomSelect.TabIndex = 7;
            // 
            // clbSeats
            // 
            this.clbSeats.Location = new System.Drawing.Point(528, 310);
            this.clbSeats.Name = "clbSeats";
            this.clbSeats.Size = new System.Drawing.Size(100, 72);
            this.clbSeats.TabIndex = 8;
            // 
            // btnBuy
            // 
            this.btnBuy.Location = new System.Drawing.Point(662, 310);
            this.btnBuy.Name = "btnBuy";
            this.btnBuy.Size = new System.Drawing.Size(100, 40);
            this.btnBuy.TabIndex = 9;
            this.btnBuy.Text = "Mua vé";
            this.btnBuy.UseVisualStyleBackColor = true;
            this.btnBuy.Click += new System.EventHandler(this.btnBuy_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(662, 363);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 38);
            this.btnExport.TabIndex = 10;
            this.btnExport.Text = "Xuất thống kê";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(20, 410);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(560, 23);
            this.progressBar.TabIndex = 11;
            // 
            // BTexit
            // 
            this.BTexit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.BTexit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTexit.Location = new System.Drawing.Point(189, 473);
            this.BTexit.Name = "BTexit";
            this.BTexit.Size = new System.Drawing.Size(413, 34);
            this.BTexit.TabIndex = 12;
            this.BTexit.Text = "Thoát";
            this.BTexit.UseVisualStyleBackColor = false;
            this.BTexit.Click += new System.EventHandler(this.BTexit_Click_1);
            // 
            // btRead
            // 
            this.btRead.Location = new System.Drawing.Point(662, 65);
            this.btRead.Name = "btRead";
            this.btRead.Size = new System.Drawing.Size(109, 49);
            this.btRead.TabIndex = 13;
            this.btRead.Text = "Đọc từ file";
            this.btRead.UseVisualStyleBackColor = true;
            this.btRead.Click += new System.EventHandler(this.btRead_Click);
            // 
            // Lab02_Bai05
            // 
            this.ClientSize = new System.Drawing.Size(807, 552);
            this.Controls.Add(this.btRead);
            this.Controls.Add(this.BTexit);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.clbRooms);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.cmbMovies);
            this.Controls.Add(this.cmbRoomSelect);
            this.Controls.Add(this.clbSeats);
            this.Controls.Add(this.btnBuy);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.progressBar);
            this.Name = "Lab02_Bai05";
            this.Text = "Quản lý phòng vé";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.CheckedListBox clbRooms;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.ComboBox cmbMovies;
        private System.Windows.Forms.ComboBox cmbRoomSelect;
        private System.Windows.Forms.CheckedListBox clbSeats;
        private System.Windows.Forms.Button btnBuy;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.ProgressBar progressBar;
        private Button BTexit;
        private Button btRead;
    }
}
