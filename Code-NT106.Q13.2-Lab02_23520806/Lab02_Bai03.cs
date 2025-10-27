using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Code_NT106.Q13._2_Lab02_23520806
{
    public partial class Lab02_Bai03 : Form
    {
        public Lab02_Bai03()
        {
            InitializeComponent();
        }

        private void BTread_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    rTBinput.Clear();
                    rTBoutput.Clear();

                    string dt = File.ReadAllText(ofd.FileName);

                    // 🔹 Kiểm tra file rỗng
                    if (string.IsNullOrWhiteSpace(dt))
                    {
                        MessageBox.Show("File nhập vào đang rỗng hoặc không có dữ liệu!",
                                        "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 🔹 Kiểm tra ký tự hợp lệ (chỉ cho phép số, ngoặc, toán tử, khoảng trắng, xuống dòng)
                    if (Regex.IsMatch(dt, @"[^0-9\(\)\s*/+\-\r\n\.]"))
                    {
                        MessageBox.Show("Lỗi: Dữ liệu chứa ký tự không hợp lệ!",
                                        "Lỗi cú pháp", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 🔹 Làm sạch dữ liệu (vẫn giữ ngoặc, dấu chấm và toán tử)
                    dt = Regex.Replace(dt, @"[^\d\(\)\s*/+\-\r\n\.]", "");
                    dt = dt.Trim();

                    // 🔹 Hiển thị dữ liệu đầu vào lên RichTextBox
                    rTBinput.Text = dt;

                    // 🔹 Nếu sau khi làm sạch mà không còn gì => coi như file rỗng
                    if (string.IsNullOrWhiteSpace(dt))
                    {
                        MessageBox.Show("File không chứa biểu thức hợp lệ để tính toán!",
                                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 🔹 Xử lý từng dòng
                    string[] lines = dt.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string rawLine in lines)
                    {
                        string expr = rawLine.Trim();

                        if (string.IsNullOrWhiteSpace(expr))
                            continue;

                        // Kiểm tra đầu/cuối dòng có toán tử (trừ dấu âm ở đầu)
                        if (Regex.IsMatch(expr, @"(^[*/+])|([*/+\-]$)"))
                        {
                            rTBoutput.AppendText($"{expr} = Lỗi: Toán tử ở đầu/cuối dòng.\n");
                            continue;
                        }

                        // Kiểm tra nhiều toán tử liền nhau (trừ trường hợp '-(' cho số âm trong ngoặc)
                        if (Regex.IsMatch(expr, @"[*/+\-]{2,}") && !Regex.IsMatch(expr, @"\(-"))
                        {
                            rTBoutput.AppendText($"{expr} = Lỗi: Nhiều toán tử liền nhau.\n");
                            continue;
                        }

                        try
                        {
                            double result = ExpressionEvaluator.Evaluate(expr);
                            rTBoutput.AppendText($"{expr} = {result}\n");
                        }
                        catch (Exception ex)
                        {
                            rTBoutput.AppendText($"{expr} = Lỗi: {ex.Message}\n");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void BTexit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Lab02_Bai03_Load(object sender, EventArgs e)
        {

        }

        private void LBtitle_Click(object sender, EventArgs e)
        {

        }

        private void BTwrite_Click(object sender, EventArgs e)
        {
            try
            {
                string outputPath = Path.Combine(Application.StartupPath, "output3.txt");

                // Kiểm tra xem có nội dung để ghi không
                if (string.IsNullOrWhiteSpace(rTBoutput.Text))
                {
                    MessageBox.Show("Không có dữ liệu để ghi vào file!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ghi nội dung ra file (tự tạo mới nếu chưa có)
                File.WriteAllText(outputPath, rTBoutput.Text);

                // Xác nhận file đã được tạo thành công
                if (File.Exists(outputPath))
                {
                    MessageBox.Show($"Đã ghi dữ liệu ra file:output3.txt", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // (Tuỳ chọn) Mở file bằng Notepad để xem ngay
                    System.Diagnostics.Process.Start("notepad.exe", outputPath);
                }
                else
                {
                    MessageBox.Show("Lỗi: Không thể tạo file output3.txt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }

    //Bộ tính toán
    class ExpressionEvaluator
    {
        public static double Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                throw new Exception("Biểu thức trống.");

            expression = expression.Replace(" ", "");

            var values = new Stack<double>();
            var ops = new Stack<char>();

            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];

                // Nếu là khoảng trắng thì bỏ qua
                if (c == ' ')
                    continue;

                // Nếu là mở ngoặc
                if (c == '(')
                {
                    ops.Push(c);
                }
                // Nếu là số hoặc dấu âm trước số
                else if (char.IsDigit(c) || (c == '-' && (i == 0 || expression[i - 1] == '(' || "+-*/".Contains(expression[i - 1]))))
                {
                    string num = c.ToString();
                    i++;
                    while (i < expression.Length && (char.IsDigit(expression[i]) || expression[i] == '.'))
                    {
                        num += expression[i];
                        i++;
                    }
                    i--;
                    if (double.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out double val))
                        values.Push(val);
                    else
                        throw new Exception($"Số không hợp lệ: {num}");
                }
                // Nếu là đóng ngoặc
                else if (c == ')')
                {
                    while (ops.Count > 0 && ops.Peek() != '(')
                    {
                        ApplyOperator(values, ops.Pop());
                    }

                    if (ops.Count == 0)
                        throw new Exception("Thiếu dấu mở ngoặc '('.");

                    ops.Pop(); // Bỏ '(' ra khỏi stack
                }
                // Nếu là toán tử
                else if ("+-*/".Contains(c))
                {
                    while (ops.Count > 0 && Precedence(ops.Peek()) >= Precedence(c))
                    {
                        ApplyOperator(values, ops.Pop());
                    }
                    ops.Push(c);
                }
                else
                {
                    throw new Exception($"Ký tự không hợp lệ: '{c}'");
                }
            }

            // Xử lý phần còn lại
            while (ops.Count > 0)
            {
                if (ops.Peek() == '(' || ops.Peek() == ')')
                    throw new Exception("Dấu ngoặc không hợp lệ.");
                ApplyOperator(values, ops.Pop());
            }

            if (values.Count != 1)
                throw new Exception("Biểu thức không hợp lệ.");

            return values.Pop();
        }

        private static int Precedence(char op)
        {
            if (op == '+' || op == '-') return 1;
            if (op == '*' || op == '/') return 2;
            return 0;
        }

        private static void ApplyOperator(Stack<double> values, char op)
        {
            if (values.Count < 2)
                throw new Exception("Thiếu toán hạng.");

            double b = values.Pop();
            double a = values.Pop();

            switch (op)
            {
                case '+': values.Push(a + b); break;
                case '-': values.Push(a - b); break;
                case '*': values.Push(a * b); break;
                case '/':
                    if (b == 0) throw new Exception("Chia cho 0.");
                    values.Push(a / b);
                    break;
            }
        }
    }


}
