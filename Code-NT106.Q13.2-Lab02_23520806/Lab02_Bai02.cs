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
    public partial class Lab02_Bai02 : Form
    {
        public Lab02_Bai02()
        {
            InitializeComponent();
        }

        private void BTexit_Click(object sender, EventArgs e)
        {
            Lab02_Bai01.ActiveForm.Close();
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
                    TBfilename.Clear();
                    TBsize.Clear();
                    TBcharactercount.Clear();
                    TBlinecount.Clear();
                    TBurl.Clear();
                    TBwordscount.Clear();   
                    var fi = new System.IO.FileInfo(ofd.FileName);
                    // Đọc toàn bộ nội dung file
                    string dt;
                    using (System.IO.StreamReader sr = new System.IO.StreamReader(ofd.FileName))
                    {
                        dt = sr.ReadToEnd();
                        rTBdata.Text = dt;
                    }
                    TBurl.Text = ofd.FileName; 
                    int countCharacter = 0;
                    foreach (string line in File.ReadLines(ofd.FileName.ToString()))
                    {
                        countCharacter += line.Count(c => c != '\r' && c != '\n');
                    }
                    TBcharactercount.Text = countCharacter.ToString();
                    TBwordscount.Text = (dt.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length.ToString());
                    TBlinecount.Text = (dt.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length.ToString());
                    TBfilename.Text = ofd.SafeFileName;
                    TBsize.Text = (fi.Length).ToString() + " Byte";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file: " + ex.Message);
                return;
            }
        }

        private string FormatBytes(long length)
        {
            throw new NotImplementedException();
        }
    }
}
