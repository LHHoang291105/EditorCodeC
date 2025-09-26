using System.Diagnostics;
using System.Text.RegularExpressions;

namespace EditorCodeC
{
    public partial class Form1 : Form
    {
        private string? file_Path = null;
        private bool hasTextChanged = false;
        private bool suceedCompile = false;
        private string[] keywords = new string[]
        {
            "int", "float", "char", "double", "long", "short",
            "if", "else", "for", "while", "do", "switch", "case", "break", "continue",
            "return", "void", "include", "main", "typedef", "struct", "class"
        };

        public Form1()
        {
            InitializeComponent();
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            statusStrip1.BringToFront();
            richTextBox1.SelectionIndent = 55;

            // Đồng bộ panel số dòng
            richTextBox1.VScroll += (s, e) => panel2.Invalidate();
            richTextBox1.MouseWheel += (s, e) => panel2.Invalidate();
            richTextBox1.Resize += (s, e) => panel2.Invalidate();
            richTextBox1.FontChanged += (s, e) => panel2.Invalidate();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            hasTextChanged = true;
            suceedCompile = false;

            int selectionStart = richTextBox1.SelectionStart;
            int selectionLength = richTextBox1.SelectionLength;

            richTextBox1.SuspendLayout();
            richTextBox1.SelectAll();
            richTextBox1.SelectionColor = Color.Black;

            // 🔹 Keywords
            foreach (var keyword in keywords)
            {
                foreach (Match m in Regex.Matches(richTextBox1.Text, @"\b" + keyword + @"\b"))
                {
                    richTextBox1.Select(m.Index, m.Length);
                    richTextBox1.SelectionColor = Color.Blue;
                }
            }


            foreach (Match m in Regex.Matches(richTextBox1.Text, "\"[\\s\\S]*?\""))
            {
                richTextBox1.Select(m.Index, m.Length);
                richTextBox1.SelectionColor = Color.Brown;
            }

            foreach (Match m in Regex.Matches(richTextBox1.Text, "//.*?$", RegexOptions.Multiline))
            {
                richTextBox1.Select(m.Index, m.Length);
                richTextBox1.SelectionColor = Color.Green;
            }


            richTextBox1.Select(selectionStart, selectionLength);
            richTextBox1.SelectionColor = Color.Black;
            richTextBox1.ResumeLayout();

            panel2.Invalidate();
        }


        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            using (Font font = new Font("Cascadia Mono", 12))
            using (Brush brush = new SolidBrush(Color.Black))
            {
                int firstCharIndex = richTextBox1.GetCharIndexFromPosition(new Point(0, 0));
                int firstLine = richTextBox1.GetLineFromCharIndex(firstCharIndex);
                int lineHeight = TextRenderer.MeasureText("A", font).Height;
                int visibleLines = richTextBox1.Height / lineHeight + 1;

                for (int i = 0; i < visibleLines && firstLine + i < richTextBox1.Lines.Length; i++)
                {
                    int y = 4 + i * lineHeight;
                    e.Graphics.DrawString((firstLine + i).ToString(), font, brush, 5, y);
                }
            }
        }


        private void lưuFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (file_Path == null)
            {
                using SaveFileDialog saveFile = new SaveFileDialog
                {
                    Title = "Save C++ source file",
                    Filter = "C++ source files (*.cpp)|*.cpp|All files (*.*)|*.*",
                    FileName = "program.cpp",
                    DefaultExt = "cpp",
                    AddExtension = true
                };

                if (saveFile.ShowDialog() == DialogResult.OK)
                    file_Path = saveFile.FileName;
                else return;
            }

            File.WriteAllText(file_Path, richTextBox1.Text);
            toolStripStatusLabel1.Text = $"Saved: {file_Path}";
            this.Text = "Editor C - " + Path.GetFileName(file_Path);
            hasTextChanged = false;
        }


        private void tạoMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (hasTextChanged)
            {
                var result = MessageBox.Show("Bạn có muốn lưu thay đổi trước khi tạo file mới?", "Xác nhận",
                                             MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Cancel) return;
                if (result == DialogResult.Yes) lưuFileToolStripMenuItem_Click(sender, e);
            }

            richTextBox1.Clear();
            file_Path = null;
            hasTextChanged = false;

            this.Text = "Editor C - Untitled";
            toolStripStatusLabel1.Text = "New File created";
        }


        private void mởFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (hasTextChanged)
            {
                var result = MessageBox.Show("Bạn có muốn lưu thay đổi trước khi mở file mới?", "Xác nhận",
                                             MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Cancel) return;
                if (result == DialogResult.Yes) lưuFileToolStripMenuItem_Click(sender, e);
            }

            using OpenFileDialog openFile = new OpenFileDialog
            {
                Title = "Open C++ source file",
                Filter = "C++ source files (*.cpp)|*.cpp|All files (*.*)|*.*",
                Multiselect = false,
                RestoreDirectory = true
            };

            if (file_Path != null)
            {
                string? dir = Path.GetDirectoryName(file_Path);
                openFile.InitialDirectory = dir;
                openFile.FileName = Path.GetFileName(file_Path);
            }
            else
            {
                openFile.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                file_Path = openFile.FileName;
                richTextBox1.Text = File.ReadAllText(file_Path);
                this.Text = "Editor C - " + Path.GetFileName(file_Path);
                toolStripStatusLabel1.Text = $"Opened: {file_Path}";
                hasTextChanged = false;
            }
        }

        private void richTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '(') { InsertPair("(", ")"); e.Handled = true; }
            else if (e.KeyChar == '{') { InsertPair("{", "}"); e.Handled = true; }
            else if (e.KeyChar == '[') { InsertPair("[", "]"); e.Handled = true; }
            else if (e.KeyChar == '"') { InsertPair("\"", "\""); e.Handled = true; }
            else if (e.KeyChar == '\'') { InsertPair("'", "'"); e.Handled = true; }
        }

        private void InsertPair(string openChar, string closeChar)
        {
            int pos = richTextBox1.SelectionStart;
            richTextBox1.SelectedText = openChar + closeChar;
            richTextBox1.SelectionStart = pos + 1;
        }


        private void biênDịchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (file_Path == null) lưuFileToolStripMenuItem_Click(sender, e);
            if (file_Path == null) return;

            string exePath = Path.ChangeExtension(file_Path!, ".exe");
            string gpp = Path.Combine(AppContext.BaseDirectory, "toolchain", "mingw64", "bin", "g++.exe");

            var psi = new ProcessStartInfo
            {
                FileName = gpp,
                Arguments = $"\"{file_Path}\" -o \"{exePath}\" -static-libstdc++ -static-libgcc",
                UseShellExecute = false,
                RedirectStandardError = true,
                RedirectStandardOutput = true,
                CreateNoWindow = true,
                WorkingDirectory = Path.GetDirectoryName(file_Path!)!,
                // giúp hiện tiếng Việt/UTF-8 nếu có
                StandardErrorEncoding = System.Text.Encoding.UTF8,
                StandardOutputEncoding = System.Text.Encoding.UTF8
            };

            try
            {
                using var proc = Process.Start(psi)!;
                string stderr = proc.StandardError.ReadToEnd();
                string stdout = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();

                // Ưu tiên ExitCode để quyết định thành công/thất bại
                if (proc.ExitCode == 0)
                {
                    toolStripStatusLabel1.ForeColor = Color.Green;
                    toolStripStatusLabel1.Text = "Compilation succeeded.";
                    suceedCompile = true;
                }
                else
                {
                    string msg = (stderr + Environment.NewLine + stdout).Trim();
                    if (string.IsNullOrWhiteSpace(msg))
                        msg = $"Compilation failed with exit code {proc.ExitCode}.";

                    toolStripStatusLabel1.ForeColor = Color.Red;
                    toolStripStatusLabel1.Text = "Compilation failed.";
                    suceedCompile = false;

                    // hiện chi tiết lỗi cho người dùng
                    MessageBox.Show(msg, "Compile errors", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                toolStripStatusLabel1.ForeColor = Color.Red;
                toolStripStatusLabel1.Text = "Compiler not found / cannot start.";
                suceedCompile = false;
                MessageBox.Show(ex.Message, "Run compiler error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void thựcThiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (file_Path == null) { lưuFileToolStripMenuItem_Click(this, EventArgs.Empty); if (file_Path == null) return; }

            string exePath = Path.ChangeExtension(file_Path!, ".exe");
            if (!suceedCompile || !File.Exists(exePath))
            {
                toolStripStatusLabel1.ForeColor = Color.Red;
                toolStripStatusLabel1.Text = "Chưa compile hoặc compile thất bại!";
                MessageBox.Show("Bạn cần compile (F6) trước khi run.", "Run error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string toolchainBin = Path.Combine(AppContext.BaseDirectory, "toolchain", "mingw64", "bin");
            string workDir = Path.GetDirectoryName(file_Path!)!;

            var psi = new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c \"\"{exePath}\" & echo. & echo --- Press any key to close --- & pause >nul\"",
                UseShellExecute = false,
                CreateNoWindow = false,
                WorkingDirectory = workDir
            };

            string curPath = Environment.GetEnvironmentVariable("PATH") ?? "";
            psi.Environment["PATH"] = curPath + ";" + toolchainBin;

            try
            {
                Process.Start(psi);
                toolStripStatusLabel1.ForeColor = Color.Green;
                toolStripStatusLabel1.Text = "Program is running...";
            }
            catch (Exception ex)
            {
                toolStripStatusLabel1.ForeColor = Color.Red;
                toolStripStatusLabel1.Text = "Run failed.";
                MessageBox.Show(ex.Message, "Run error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            biênDịchToolStripMenuItem_Click(sender, e);
            thựcThiToolStripMenuItem_Click(sender, e);
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
