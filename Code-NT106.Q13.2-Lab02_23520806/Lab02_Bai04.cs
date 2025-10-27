using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Code_NT106.Q13._2_Lab02_23520806
{
    public partial class Lab02_Bai04 : Form
    {
        public Lab02_Bai04()
        {
            InitializeComponent();
        }

        List<SinhVien> DSSV = new List<SinhVien>();
        int stt = 0;

        private void Thoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Xoa_Click(object sender, EventArgs e)
        {

        }

        private void Them_Click(object sender, EventArgs e)
        {
            SinhVien sv = new SinhVien();
            sv.HoTen = HoTenGhi.Text.Trim();

            // Validate MSSV
            if (!Regex.IsMatch(MSSVGhi.Text.Trim(), @"^\d{8}$"))
            {
                MessageBox.Show("MSSV không hợp lệ (phải có 8 chữ số).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            sv.MSSV = int.Parse(MSSVGhi.Text.Trim());

            // Kiểm tra MSSV trùng
            if (DSSV.Exists(x => x.MSSV == sv.MSSV))
            {
                MessageBox.Show("Sinh viên với MSSV này đã tồn tại. Bỏ qua.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate SDT
            if (!Regex.IsMatch(SDTGhi.Text.Trim(), @"^0\d{9}$"))
            {
                MessageBox.Show("SĐT không hợp lệ (bắt đầu 0 và có 10 chữ số).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            sv.SDT = SDTGhi.Text.Trim();

            // Validate điểm
            if (!float.TryParse(Diem1Ghi.Text.Trim(), out float d1) || d1 < 0 || d1 > 10)
            {
                MessageBox.Show("Điểm môn 1 không hợp lệ (0-10).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            sv.Diem1 = d1;

            if (!float.TryParse(Diem2Ghi.Text.Trim(), out float d2) || d2 < 0 || d2 > 10)
            {
                MessageBox.Show("Điểm môn 2 không hợp lệ (0-10).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            sv.Diem2 = d2;

            if (!float.TryParse(Diem3Ghi.Text.Trim(), out float d3) || d3 < 0 || d3 > 10)
            {
                MessageBox.Show("Điểm môn 3 không hợp lệ (0-10).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            sv.Diem3 = d3;

            sv.DiemTB = (sv.Diem1 + sv.Diem2 + sv.Diem3) / 3;
            DSSV.Add(sv);

            HienThiDanhSach();
        }

        private void HienThiDanhSach()
        {
            TTfile.Clear();
            foreach (var sv in DSSV)
            {
                TTfile.AppendText($"Họ tên: {sv.HoTen}\r\n");
                TTfile.AppendText($"MSSV: {sv.MSSV}\r\n");
                TTfile.AppendText($"SĐT: {sv.SDT}\r\n");
                TTfile.AppendText($"Điểm 1: {sv.Diem1}\r\n");
                TTfile.AppendText($"Điểm 2: {sv.Diem2}\r\n");
                TTfile.AppendText($"Điểm 3: {sv.Diem3}\r\n");
                TTfile.AppendText($"Điểm TB: {sv.DiemTB:F2}\r\n");
                TTfile.AppendText(new string('-', 30) + "\r\n");
            }
            stt = 0;
            if (DSSV.Count > 0) HienThiTrang(stt);
            Trang.Text = $"{DSSV.Count} sinh viên";
        }

        private void HienThiTrang(int index)
        {
            if (DSSV.Count == 0) return;
            var sv = DSSV[index];
            HoTenDoc.Text = sv.HoTen;
            MSSVDoc.Text = sv.MSSV.ToString();
            SDTDoc.Text = sv.SDT;
            Diem1Doc.Text = sv.Diem1.ToString();
            Diem2Doc.Text = sv.Diem2.ToString();
            Diem3Doc.Text = sv.Diem3.ToString();
            DiemTBDoc.Text = sv.DiemTB.ToString("F2");
            Trang.Text = $"{index + 1}/{DSSV.Count}";
        }

        private void TrSau_Click(object sender, EventArgs e)
        {
            if (stt + 1 < DSSV.Count)
            {
                stt++;
                HienThiTrang(stt);
            }
        }

        private void TrTruoc_Click(object sender, EventArgs e)
        {
            if (stt > 0)
            {
                stt--;
                HienThiTrang(stt);
            }
        }

        private void Doc_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (ofd.ShowDialog() != DialogResult.OK) return;

            string[] lines = File.ReadAllLines(ofd.FileName);
            if (lines.Length == 0)
            {
                MessageBox.Show("File rỗng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            for (int i = 0; i < lines.Length; i += 6)
            {
                if (i + 5 >= lines.Length) break;
                SinhVien sv = new SinhVien();
                sv.HoTen = lines[i].Trim();

                if (!Regex.IsMatch(lines[i + 1].Trim(), @"^\d{8}$"))
                {
                    MessageBox.Show($"MSSV '{lines[i + 1].Trim()}' không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }
                sv.MSSV = int.Parse(lines[i + 1].Trim());

                if (DSSV.Exists(x => x.MSSV == sv.MSSV))
                {
                    MessageBox.Show($"Sinh viên MSSV '{sv.MSSV}' đã tồn tại. ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }

                if (!Regex.IsMatch(lines[i + 2].Trim(), @"^0\d{9}$"))
                {
                    MessageBox.Show($"SĐT '{lines[i + 2].Trim()}' không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }
                sv.SDT = lines[i + 2].Trim();

                if (!float.TryParse(lines[i + 3].Trim(), out float d1) || d1 < 0 || d1 > 10)
                {
                    MessageBox.Show($"Điểm môn 1 '{lines[i + 3].Trim()}' không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }
                sv.Diem1 = d1;

                if (!float.TryParse(lines[i + 4].Trim(), out float d2) || d2 < 0 || d2 > 10)
                {
                    MessageBox.Show($"Điểm môn 2 '{lines[i + 4].Trim()}' không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }
                sv.Diem2 = d2;

                if (!float.TryParse(lines[i + 5].Trim(), out float d3) || d3 < 0 || d3 > 10)
                {
                    MessageBox.Show($"Điểm môn 3 '{lines[i + 5].Trim()}' không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    continue;
                }
                sv.Diem3 = d3;

                sv.DiemTB = (sv.Diem1 + sv.Diem2 + sv.Diem3) / 3;
                DSSV.Add(sv);
            }

            HienThiDanhSach();
        }

        private void Ghi_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            using (StreamWriter sw = new StreamWriter(sfd.FileName, false))
            {
                foreach (var sv in DSSV)
                {
                    sw.WriteLine($"Họ tên: {sv.HoTen}");
                    sw.WriteLine($"MSSV: {sv.MSSV}");
                    sw.WriteLine($"SĐT: {sv.SDT}");
                    sw.WriteLine($"Điểm 1: {sv.Diem1}");
                    sw.WriteLine($"Điểm 2: {sv.Diem2}");
                    sw.WriteLine($"Điểm 3: {sv.Diem3}");
                    sw.WriteLine($"Điểm TB: {sv.DiemTB:F2}");
                    sw.WriteLine(new string('-', 30));
                }
            }
            MessageBox.Show("Đã ghi dữ liệu ra file.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BTxoa_Click(object sender, EventArgs e)
        {
            DSSV.Clear();
            TTfile.Clear();
            stt = 0;
            HoTenDoc.Text = "";
            MSSVDoc.Text = "";
            SDTDoc.Text = "";
            Diem1Doc.Text = "";
            Diem2Doc.Text = "";
            Diem3Doc.Text = "";
            DiemTBDoc.Text = "";
            Trang.Text = "0/0";
        }

        private void BTexit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

    public class SinhVien
    {
        public string HoTen { get; set; }
        public string SDT { get; set; }
        public int MSSV { get; set; }
        public float Diem1 { get; set; }
        public float Diem2 { get; set; }
        public float Diem3 { get; set; }
        public float DiemTB;

        public SinhVien()
        {
            HoTen = "";
            SDT = "";
            MSSV = 0;
            Diem1 = 0;
            Diem2 = 0;
            Diem3 = 0;
            DiemTB = 0;
        }
    }
}
