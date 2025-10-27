using System;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Code_NT106.Q13._2_Lab02_23520806
{
    public partial class Lab02_Bai07 : Form
    {
        public Lab02_Bai07()
        {
            InitializeComponent();
            LoadDrives();
        }

        private void LoadDrives()
        {
            listView1.Items.Clear();
            foreach (var drive in DriveInfo.GetDrives())
            {
                ListViewItem item = new ListViewItem(drive.Name);
                item.SubItems.Add("Drive");
                listView1.Items.Add(item);
            }
            labelPath.Text = "This PC";
        }

        private void LoadDirectory(string path)
        {
            try
            {
                listView1.Items.Clear();

                // Load folders
                string[] dirs = Directory.GetDirectories(path);
                foreach (string dir in dirs)
                {
                    ListViewItem item = new ListViewItem(Path.GetFileName(dir));
                    item.SubItems.Add("Folder");
                    item.Tag = dir;
                    listView1.Items.Add(item);
                }

                // Load files
                string[] files = Directory.GetFiles(path);
                foreach (string file in files)
                {
                    ListViewItem item = new ListViewItem(Path.GetFileName(file));
                    item.SubItems.Add("File");
                    item.Tag = file;
                    listView1.Items.Add(item);
                }

                labelPath.Text = path;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể truy cập: " + ex.Message);
            }
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                var selected = listView1.SelectedItems[0];
                string path = selected.Tag as string ?? selected.Text;

                if (Directory.Exists(path))
                {
                    LoadDirectory(path);
                }
                else if (File.Exists(path))
                {
                    ShowFileContent(path);
                }
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                var selected = listView1.SelectedItems[0];
                string path = selected.Tag as string;
                if (File.Exists(path))
                {
                    ShowFileContent(path);
                }
            }
        }

        private void ShowFileContent(string filePath)
        {
            pictureBox1.Visible = false;
            textBox1.Visible = false;

            string ext = Path.GetExtension(filePath).ToLower();

            if (ext == ".jpg" || ext == ".png" || ext == ".bmp" || ext == ".gif")
            {
                pictureBox1.Visible = true;
                pictureBox1.ImageLocation = filePath;
            }
            else if (ext == ".txt" || ext == ".cs" || ext == ".log")
            {
                textBox1.Visible = true;
                textBox1.Text = File.ReadAllText(filePath);
            }
            else
            {
                MessageBox.Show("Không hỗ trợ hiển thị loại file này!");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (labelPath.Text == "This PC")
                return;

            try
            {
                string parent = Directory.GetParent(labelPath.Text)?.FullName;
                if (string.IsNullOrEmpty(parent))
                    LoadDrives();
                else
                    LoadDirectory(parent);
            }
            catch
            {
                LoadDrives();
            }
        }
    }
}
