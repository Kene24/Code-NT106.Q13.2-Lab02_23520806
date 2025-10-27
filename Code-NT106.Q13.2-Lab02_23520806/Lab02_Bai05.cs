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
    public partial class Lab02_Bai05 : Form
    {
        List<Movie> movies = new List<Movie>();
        Dictionary<int, HashSet<string>> soldSeatsByRoom = new Dictionary<int, HashSet<string>>();
        string inputPath = "input5.txt";
        string outputPath = "output5.txt";
        private bool isFirstPurchase = true;

        public Lab02_Bai05()
        {
            InitializeComponent();
            clbRooms.Items.AddRange(new object[] { 1, 2, 3 });
            cmbMovies.SelectedIndexChanged += cmbMovies_SelectedIndexChanged;
            cmbRoomSelect.SelectedIndexChanged += cmbRoomSelect_SelectedIndexChanged;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            if (txtTitle.Text=="")
            {
                MessageBox.Show("Vui lòng điền tên phim!");
                return;
            }
            if (!double.TryParse(txtPrice.Text, out double price))
            {
                MessageBox.Show("Giá vé không hợp lệ.");
                return;
            }

            var rooms = clbRooms.CheckedItems.Cast<int>().ToList();
            if (rooms.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một phòng chiếu.");
                return;
            }

            var seats = GenerateSeats(price);
            movies.Add(new Movie
            {
                Title = title,
                Price = price,
                Rooms = rooms,
                Seats = seats
            });

            cmbMovies.Items.Add(title);
            txtResult.AppendText($"Thêm: {title} - {price}đ - Phòng: {string.Join(",", rooms)} - Số ghế: {seats.Count}" + Environment.NewLine);
        }

        private List<Seat> GenerateSeats(double basePrice)
        {
            var seats = new List<Seat>();
            for (int i = 1; i <= 5; i++)
            {
                seats.Add(new Seat { Code = $"A{i}", Type = "VIP", Price = basePrice * 2 });
                seats.Add(new Seat { Code = $"B{i}", Type = "Thường", Price = basePrice });
                seats.Add(new Seat { Code = $"C{i}", Type = "Vớt", Price = basePrice * 0.25 });
            }
            return seats;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (StreamWriter writer = new StreamWriter(inputPath))
            {
                foreach (var m in movies)
                {
                    writer.WriteLine($"Tên phim: {m.Title}");
                    writer.WriteLine($"Giá vé chuẩn: {m.Price}");
                    writer.WriteLine($"Phòng chiếu: {string.Join(",", m.Rooms)}");
                    writer.WriteLine("Danh sách ghế:");
                    foreach (var seat in m.Seats)
                    {
                        writer.WriteLine($"- {seat.Code} ({seat.Type}) - Giá: {seat.Price:N0}đ");
                    }
                    writer.WriteLine(new string('-', 40));
                }
            }
            MessageBox.Show("Đã ghi dữ liệu vào input5.txt");
        }

        private void cmbMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbRoomSelect.Items.Clear();
            var movie = movies.FirstOrDefault(m => m.Title == cmbMovies.SelectedItem.ToString());
            if (movie != null)
            {
                foreach (var room in movie.Rooms)
                {
                    cmbRoomSelect.Items.Add(room);
                }
                if (cmbRoomSelect.Items.Count > 0)
                    cmbRoomSelect.SelectedIndex = 0;
            }
        }

        private void cmbRoomSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            clbSeats.Items.Clear();
            if (cmbRoomSelect.SelectedItem == null) return;
            int room = (int)cmbRoomSelect.SelectedItem;

            if (!soldSeatsByRoom.ContainsKey(room))
                soldSeatsByRoom[room] = new HashSet<string>();

            var allSeats = new List<string>
            {
                "A1","A2","A3","A4","A5",
                "B1","B2","B3","B4","B5",
                "C1","C2","C3","C4","C5"
            };

            foreach (var seat in allSeats)
            {
                if (!soldSeatsByRoom[room].Contains(seat))
                    clbSeats.Items.Add(seat);
            }
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            if (cmbMovies.SelectedItem == null || cmbRoomSelect.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn phim và phòng chiếu.");
                cmbMovies.SelectedIndex = -1;
                return;
            }
            if (clbSeats.CheckedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế để mua.");
                return;
            }
            var movie = movies.First(m => m.Title == cmbMovies.SelectedItem.ToString());
            int room = (int)cmbRoomSelect.SelectedItem;
            var selectedSeats = clbSeats.CheckedItems.Cast<string>().ToList();

            if (!soldSeatsByRoom.ContainsKey(room))
                soldSeatsByRoom[room] = new HashSet<string>();

            double total = 0;
            List<string> linesToWrite = new List<string>();
            linesToWrite.Add($"Phim: {movie.Title}");
            linesToWrite.Add($"Phòng chiếu: {room}");
            linesToWrite.Add("Ghế đã mua:");

            foreach (var seat in selectedSeats)
            {
                if (soldSeatsByRoom[room].Contains(seat))
                {
                    MessageBox.Show($"Ghế {seat} đã được mua.");
                    return;
                }

                soldSeatsByRoom[room].Add(seat);
                movie.Sold++;

                string type = seat.StartsWith("A") ? "VIP" : seat.StartsWith("B") ? "Thường" : "Vớt";
                double multiplier = type == "VIP" ? 2 : type == "Thường" ? 1 : 0.25;
                double price = movie.Price * multiplier;
                total += price;

                linesToWrite.Add($"- {seat} ({type}) - Giá: {price:N0}đ");
            }

            movie.Revenue += total;
            linesToWrite.Add($"Tổng tiền: {total:N0}đ");
            linesToWrite.Add(new string('-', 40));

            File.AppendAllLines(outputPath, linesToWrite);

            if (isFirstPurchase)
            {
                txtResult.Clear();
                isFirstPurchase = false;
            }

            txtResult.AppendText($"--Mua {selectedSeats.Count} vé cho phim {movie.Title} \n Ghế: {string.Join(", ", selectedSeats)}; Phòng {room} \n Tổng: {total:N0}đ---" + Environment.NewLine);
            cmbRoomSelect_SelectedIndexChanged(null, null);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (movies.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu phim để xuất.");
                return;
            }

            // Tính toán lại thông tin thống kê cho từng phim
            foreach (var m in movies)
            {
                int totalSeats = m.Rooms.Count * 15; // Mỗi phòng 15 ghế
                m.Remaining = totalSeats - m.Sold;
                m.SellRate = totalSeats > 0 ? (double)m.Sold / totalSeats : 0;
            }

            // Sắp xếp phim theo doanh thu giảm dần
            var ranked = movies.OrderByDescending(m => m.Revenue).ToList();
            for (int i = 0; i < ranked.Count; i++)
                ranked[i].Rank = i + 1;

            // Xóa nội dung cũ trong output5.txt trước khi ghi
            using (StreamWriter writer = new StreamWriter(outputPath, false, Encoding.UTF8))
            {
                // Xóa vùng hiển thị cũ
                txtResult.Clear();
                txtResult.AppendText("THỐNG KÊ DOANH THU PHÒNG VÉ\n\n");

                // Ghi từng phim
                foreach (var m in ranked)
                {
                    writer.WriteLine($"Tên phim: {m.Title}");
                    writer.WriteLine($"   - Phòng chiếu: {string.Join(", ", m.Rooms)}");
                    writer.WriteLine($"   - Số vé bán ra: {m.Sold}");
                    writer.WriteLine($"   - Số vé tồn: {m.Remaining}");
                    writer.WriteLine($"   - Tỉ lệ vé bán ra: {m.SellRate:P2}");
                    writer.WriteLine($"   - Doanh thu: {m.Revenue:N0}đ");
                    writer.WriteLine($"   - Xếp hạng doanh thu: {m.Rank}");
                    writer.WriteLine(new string('-', 40));

                    // Hiển thị song song trên màn hình
                    txtResult.AppendText($"Tên phim: {m.Title}\r\n");
                    txtResult.AppendText($"   - Phòng chiếu: {string.Join(", ", m.Rooms)}\r\n");
                    txtResult.AppendText($"   - Số vé bán ra: {m.Sold}\r\n");
                    txtResult.AppendText($"   - Số vé tồn: {m.Remaining}\r\n");
                    txtResult.AppendText($"   - Tỉ lệ vé bán ra: {m.SellRate:P2}\r\n");
                    txtResult.AppendText($"   - Doanh thu: {m.Revenue:N0}đ\r\n");
                    txtResult.AppendText($"   - Xếp hạng doanh thu: {m.Rank}\r\n");
                    txtResult.AppendText(new string('-', 40) + "\r\n\r\n");
                }
                System.Diagnostics.Process.Start("notepad.exe", outputPath);

            }

            MessageBox.Show("Đã xuất thống kê ra file output5.txt và hiển thị trên màn hình.");
        }

        public class Movie
        {
            public string Title;
            public double Price;
            public List<int> Rooms;
            public List<Seat> Seats;
            public int Sold;
            public int Remaining;
            public double Revenue;
            public double SellRate;
            public int Rank;
        }

        public class Seat
        {
            public string Code;
            public string Type;
            public double Price;
        }

        private void cmbMovies_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void BTexit_Click(object sender, EventArgs e)
        {

        }

        private void BTexit_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void btRead_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Chọn file dữ liệu phim";
            ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

            if (ofd.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("Bạn chưa chọn file nào.");
                return;
            }

            string path = ofd.FileName;
            if (!File.Exists(path))
            {
                MessageBox.Show("File không tồn tại.");
                return;
            }

            // Đọc và loại bỏ dòng rỗng
            var rawLines = File.ReadAllLines(path)
                               .Select(l => l.Trim())
                               .Where(l => !string.IsNullOrWhiteSpace(l))
                               .ToList();

            if (rawLines.Count == 0)
            {
                MessageBox.Show("File rỗng.");
                return;
            }

            // Kiểm tra số dòng
            if (rawLines.Count % 3 != 0)
            {
                MessageBox.Show("File có định dạng không hợp lệ.");
            }

            int addedCount = 0;

            for (int i = 0; i + 2 < rawLines.Count; i += 3)
            {
                string title = rawLines[i];
                string priceLine = rawLines[i + 1];
                string roomsLine = rawLines[i + 2];

                if (string.IsNullOrWhiteSpace(title)) continue;

                if (!double.TryParse(priceLine, out double price))
                {
                    MessageBox.Show($"Giá vé không hợp lệ cho phim: {title} (\"{priceLine}\"). Bỏ qua phim này.");
                    continue;
                }

                // Cho phép tách bằng nhiều ký tự phân cách
                var roomParts = roomsLine.Split(new char[] { ',', ';', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                List<int> rooms = new List<int>();
                foreach (var part in roomParts)
                {
                    if (int.TryParse(part, out int room))
                        rooms.Add(room);
                }

                if (rooms.Count == 0)
                {
                    MessageBox.Show($"Không tìm thấy phòng hợp lệ cho phim: {title}. Bỏ qua phim này.");
                    continue;
                }

                // Kiểm tra nếu phim đã tồn tại thì bỏ qua (tránh trùng)
                bool exists = movies.Any(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
                if (exists)
                {
                    MessageBox.Show($"Phim \"{title}\" đã tồn tại, bỏ qua để tránh trùng lặp.");
                    continue;
                }

                // Sinh danh sách ghế dựa vào giá chuẩn
                var seats = GenerateSeats(price);

                Movie newMovie = new Movie
                {
                    Title = title,
                    Price = price,
                    Rooms = rooms,
                    Seats = seats
                };

                // Thêm vào danh sách chính
                movies.Add(newMovie);
                cmbMovies.Items.Add(newMovie.Title);

                // Đảm bảo soldSeatsByRoom có đủ key cho các phòng
                foreach (var room in rooms)
                {
                    if (!soldSeatsByRoom.ContainsKey(room))
                        soldSeatsByRoom[room] = new HashSet<string>();
                }

                addedCount++;
            }

            if (addedCount > 0)
            {
                // Nếu chưa có phim nào được chọn thì chọn phim đầu tiên
                if (cmbMovies.SelectedIndex == -1 && cmbMovies.Items.Count > 0)
                    cmbMovies.SelectedIndex = 0;

                txtResult.AppendText($"\r\nĐã thêm {addedCount} phim mới từ file.\r\n");
                foreach (var m in movies.Skip(movies.Count - addedCount))
                {
                    txtResult.AppendText($"{m.Title} - Giá: {m.Price:N0}đ - Phòng: {string.Join(", ", m.Rooms)}\r\n");
                }

                MessageBox.Show($"Đã thêm {addedCount} phim mới vào danh sách.");
            }
            else
            {
                MessageBox.Show("Không có phim mới được thêm.");
            }
        }



    }
}