namespace EditorCodeC
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            tạoMớiToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            mởFileToolStripMenuItem = new ToolStripMenuItem();
            lưuFileToolStripMenuItem = new ToolStripMenuItem();
            thoátToolStripMenuItem = new ToolStripMenuItem();
            biênDịchVàToolStripMenuItem = new ToolStripMenuItem();
            biênDịchToolStripMenuItem = new ToolStripMenuItem();
            thựcThiToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            toolStripButton2 = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            toolStripButton3 = new ToolStripButton();
            panel1 = new Panel();
            panel2 = new Panel();
            richTextBox1 = new RichTextBox();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            menuStrip.SuspendLayout();
            toolStrip1.SuspendLayout();
            panel1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, biênDịchVàToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(704, 28);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.AutoSize = false;
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tạoMớiToolStripMenuItem, toolStripSeparator2, mởFileToolStripMenuItem, lưuFileToolStripMenuItem, thoátToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(40, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // tạoMớiToolStripMenuItem
            // 
            tạoMớiToolStripMenuItem.AutoSize = false;
            tạoMớiToolStripMenuItem.Image = (Image)resources.GetObject("tạoMớiToolStripMenuItem.Image");
            tạoMớiToolStripMenuItem.Name = "tạoMớiToolStripMenuItem";
            tạoMớiToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+N";
            tạoMớiToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            tạoMớiToolStripMenuItem.Size = new Size(210, 26);
            tạoMớiToolStripMenuItem.Text = "Tạo mới";
            tạoMớiToolStripMenuItem.Click += tạoMớiToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(221, 6);
            // 
            // mởFileToolStripMenuItem
            // 
            mởFileToolStripMenuItem.AutoSize = false;
            mởFileToolStripMenuItem.Image = (Image)resources.GetObject("mởFileToolStripMenuItem.Image");
            mởFileToolStripMenuItem.Name = "mởFileToolStripMenuItem";
            mởFileToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+O";
            mởFileToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            mởFileToolStripMenuItem.Size = new Size(210, 26);
            mởFileToolStripMenuItem.Text = "Mở file";
            mởFileToolStripMenuItem.Click += mởFileToolStripMenuItem_Click;
            // 
            // lưuFileToolStripMenuItem
            // 
            lưuFileToolStripMenuItem.AutoSize = false;
            lưuFileToolStripMenuItem.Image = (Image)resources.GetObject("lưuFileToolStripMenuItem.Image");
            lưuFileToolStripMenuItem.Name = "lưuFileToolStripMenuItem";
            lưuFileToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl + S";
            lưuFileToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            lưuFileToolStripMenuItem.Size = new Size(224, 26);
            lưuFileToolStripMenuItem.Text = "Lưu file";
            lưuFileToolStripMenuItem.Click += lưuFileToolStripMenuItem_Click;
            // 
            // thoátToolStripMenuItem
            // 
            thoátToolStripMenuItem.AutoSize = false;
            thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            thoátToolStripMenuItem.ShortcutKeyDisplayString = "Alt+F4";
            thoátToolStripMenuItem.Size = new Size(210, 26);
            thoátToolStripMenuItem.Text = "Thoát";
            thoátToolStripMenuItem.Click += thoátToolStripMenuItem_Click;
            // 
            // biênDịchVàToolStripMenuItem
            // 
            biênDịchVàToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { biênDịchToolStripMenuItem, thựcThiToolStripMenuItem });
            biênDịchVàToolStripMenuItem.Name = "biênDịchVàToolStripMenuItem";
            biênDịchVàToolStripMenuItem.Size = new Size(157, 24);
            biênDịchVàToolStripMenuItem.Text = "Biên dịch và thực thi";
            // 
            // biênDịchToolStripMenuItem
            // 
            biênDịchToolStripMenuItem.Image = (Image)resources.GetObject("biênDịchToolStripMenuItem.Image");
            biênDịchToolStripMenuItem.Name = "biênDịchToolStripMenuItem";
            biênDịchToolStripMenuItem.ShortcutKeyDisplayString = "F6";
            biênDịchToolStripMenuItem.ShortcutKeys = Keys.F6;
            biênDịchToolStripMenuItem.Size = new Size(177, 26);
            biênDịchToolStripMenuItem.Text = "Biên dịch";
            biênDịchToolStripMenuItem.Click += biênDịchToolStripMenuItem_Click;
            // 
            // thựcThiToolStripMenuItem
            // 
            thựcThiToolStripMenuItem.Image = (Image)resources.GetObject("thựcThiToolStripMenuItem.Image");
            thựcThiToolStripMenuItem.Name = "thựcThiToolStripMenuItem";
            thựcThiToolStripMenuItem.ShortcutKeyDisplayString = "F5";
            thựcThiToolStripMenuItem.ShortcutKeys = Keys.F5;
            thựcThiToolStripMenuItem.Size = new Size(177, 26);
            thựcThiToolStripMenuItem.Text = "Thực thi";
            thựcThiToolStripMenuItem.Click += thựcThiToolStripMenuItem_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1, toolStripButton2, toolStripSeparator1, toolStripButton3 });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Padding = new Padding(0, 0, 1, 20);
            toolStrip1.Size = new Size(704, 47);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(29, 24);
            toolStripButton1.Text = "toolStripButton1";
            // 
            // toolStripButton2
            // 
            toolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton2.Image = (Image)resources.GetObject("toolStripButton2.Image");
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(29, 24);
            toolStripButton2.Text = "toolStripButton2";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 27);
            // 
            // toolStripButton3
            // 
            toolStripButton3.Image = (Image)resources.GetObject("toolStripButton3.Image");
            toolStripButton3.ImageTransparentColor = Color.Magenta;
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(86, 24);
            toolStripButton3.Text = "Thực thi";
            toolStripButton3.Click += toolStripButton3_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(richTextBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 75);
            panel1.Margin = new Padding(3, 100, 3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(704, 694);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Dock = DockStyle.Left;
            panel2.Font = new Font("Segoe UI", 3F);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(55, 690);
            panel2.TabIndex = 3;
            panel2.Paint += panel2_Paint;
            // 
            // richTextBox1
            // 
            richTextBox1.AcceptsTab = true;
            richTextBox1.BorderStyle = BorderStyle.FixedSingle;
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Font = new Font("Cascadia Mono", 14F);
            richTextBox1.Location = new Point(0, 0);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(700, 690);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            richTextBox1.KeyPress += richTextBox1_KeyPress;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1 });
            statusStrip1.Location = new Point(0, 743);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(704, 26);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.ForeColor = Color.Green;
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(50, 20);
            toolStripStatusLabel1.Text = "Ready";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(704, 769);
            Controls.Add(statusStrip1);
            Controls.Add(panel1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip);
            Name = "Form1";
            Text = "Form1";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem biênDịchVàToolStripMenuItem;
        private ToolStripMenuItem tạoMớiToolStripMenuItem;
        private ToolStripMenuItem lưuFileToolStripMenuItem;
        private ToolStripMenuItem thoátToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripButton toolStripButton2;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton toolStripButton3;
        private ToolStripMenuItem biênDịchToolStripMenuItem;
        private ToolStripMenuItem thựcThiToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem mởFileToolStripMenuItem;
        private Panel panel1;
        private RichTextBox richTextBox1;
        private Panel panel2;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
    }
}
