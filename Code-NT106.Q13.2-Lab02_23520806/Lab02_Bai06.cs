using Microsoft.Data.Sqlite;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Code_NT106.Q13._2_Lab02_23520806
{
    public partial class Lab02_Bai06 : Form
    {
        string dbPath = "MonAnDB.db";

        public Lab02_Bai06()
        {
            InitializeComponent();
            InitializeDatabase();
            LoadMonAn();
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
            {
                File.Create(dbPath).Close();
            }

            using (var conn = new SqliteConnection($"Data Source={dbPath}"))
            {
                conn.Open();
                var cmd = conn.CreateCommand();

                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS NguoiDung (
                                        IDNCC INTEGER PRIMARY KEY AUTOINCREMENT,
                                        HoVaTen TEXT NOT NULL,
                                        QuyenHan TEXT
                                    );";
                cmd.ExecuteNonQuery();

                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS MonAn (
                                        IDMA INTEGER PRIMARY KEY AUTOINCREMENT,
                                        TenMonAn TEXT NOT NULL,
                                        HinhAnh TEXT,
                                        IDNCC INTEGER,
                                        FOREIGN KEY(IDNCC) REFERENCES NguoiDung(IDNCC)
                                    );";
                cmd.ExecuteNonQuery();
            }
        }

        private void LoadMonAn()
        {
            listViewMonAn.Items.Clear();

            using (var conn = new SqliteConnection($"Data Source={dbPath}"))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"SELECT MonAn.IDMA, TenMonAn, HinhAnh, HoVaTen 
                                    FROM MonAn LEFT JOIN NguoiDung 
                                    ON MonAn.IDNCC = NguoiDung.IDNCC;";

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ListViewItem item = new ListViewItem(reader["IDMA"].ToString());
                        item.SubItems.Add(reader["TenMonAn"].ToString());
                        item.SubItems.Add(reader["HoVaTen"].ToString());
                        item.Tag = reader["HinhAnh"].ToString();
                        listViewMonAn.Items.Add(item);
                    }
                }
            }
        }

        private void btnAddNguoiDung_Click(object sender, EventArgs e)
        {
            using (var conn = new SqliteConnection($"Data Source={dbPath}"))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO NguoiDung (HoVaTen, QuyenHan) VALUES (@name, @role)";
                cmd.Parameters.AddWithValue("@name", txtNguoiDung.Text);
                cmd.Parameters.AddWithValue("@role", "Contributor");
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Đã thêm người dùng!");
        }

        private void btnAddMonAn_Click(object sender, EventArgs e)
        {
            if (!File.Exists(txtHinhAnh.Text))
            {
                MessageBox.Show("File hình ảnh không tồn tại!");
                return;
            }

            using (var conn = new SqliteConnection($"Data Source={dbPath}"))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO MonAn (TenMonAn, HinhAnh, IDNCC) VALUES (@ten, @hinh, @idncc)";
                cmd.Parameters.AddWithValue("@ten", txtTenMonAn.Text);
                cmd.Parameters.AddWithValue("@hinh", txtHinhAnh.Text);
                cmd.Parameters.AddWithValue("@idncc", (int)numericNguoiDung.Value);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Đã thêm món ăn!");
            LoadMonAn();
        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            if (listViewMonAn.Items.Count == 0) return;

            Random rnd = new Random();
            int index = rnd.Next(listViewMonAn.Items.Count);
            var item = listViewMonAn.Items[index];

            lblTenMonAn.Text = item.SubItems[1].Text;
            lblNguoiDung.Text = item.SubItems[2].Text;

            string imagePath = item.Tag.ToString();
            if (File.Exists(imagePath))
            {
                picMonAn.Image = Image.FromFile(imagePath);
            }
            else
            {
                picMonAn.Image = null;
            }
        }
    }
}
