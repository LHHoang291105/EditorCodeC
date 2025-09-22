namespace EditorCodeC
{
    public partial class Form1 : Form
    {
        private string? file_Path = null;

        public Form1()
        {
            InitializeComponent();
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            statusStrip1.BringToFront();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            richTextBox1.SelectionIndent = 55;
            panel2.Invalidate();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            using (Font font = new Font("Cascadia Mono", 12))
            using (Brush brush = new SolidBrush(Color.Black))
            {
                int x = 8;
                int Linelength = richTextBox1.Lines.Length + 1;
                for (int i = 0; i < Linelength; i++)
                {
                    e.Graphics.DrawString(i.ToString(), font, brush, 5, x);
                    x += 29;
                }
            }
        }


        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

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
                {
                    file_Path = saveFile.FileName;
                }

                else
                {
                    return;
                }

            }
            File.WriteAllText(file_Path, richTextBox1.Text);
            toolStripStatusLabel1.Text = $"Saved: {file_Path}";
            this.Text = "Editor C - " + Path.GetFileName(file_Path);
        }

        private void tạoMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}

