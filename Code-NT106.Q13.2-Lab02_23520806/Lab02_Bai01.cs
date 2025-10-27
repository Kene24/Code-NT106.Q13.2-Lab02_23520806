using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Code_NT106.Q13._2_Lab02_23520806
{
    public partial class Lab02_Bai01 : Form
    {
        public Lab02_Bai01()
        {
            InitializeComponent();
        }

        private void BTread_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở hộp thoại chọn file
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Đọc toàn bộ nội dung file
                    using (StreamReader sr = new StreamReader(ofd.FileName))
                    {
                        string content = sr.ReadToEnd();
                        rTBdata.Text = content;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file: " + ex.Message);
            }
        }

        private void BTwrite_Click(object sender, EventArgs e)
        {
            try
            {
                // Mở hộp thoại chọn file
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                string ip = (rTBdata.Text).ToUpper();
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Ghi nội dung vào file
                    using (StreamWriter sr = new StreamWriter(ofd.FileName))
                    {
                        sr.WriteLine(ip);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file: " + ex.Message);
                return;
            }
        }

        private void rTBdata_TextChanged(object sender, EventArgs e)
        {

        }

        private void LBtitle_Click(object sender, EventArgs e)
        {

        }

        private void BTexit_Click(object sender, EventArgs e)
        {
            Lab02_Bai01.ActiveForm.Close();
        }
    }
}