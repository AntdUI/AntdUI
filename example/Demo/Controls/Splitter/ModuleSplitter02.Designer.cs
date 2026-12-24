using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSplitter02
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

        private void InitializeComponent()
        {
            splitter1 = new AntdUI.Splitter();
            splitterPanel1 = new AntdUI.SplitterPanel();
            label1 = new AntdUI.Label();
            splitterPanel2 = new AntdUI.SplitterPanel();
            label2 = new AntdUI.Label();
            switch1 = new AntdUI.Switch();
            button1 = new AntdUI.Button();
            panel1 = new System.Windows.Forms.Panel();
            splitter1.SuspendLayout();
            splitterPanel1.SuspendLayout();
            splitterPanel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // splitter1
            // 
            splitter1.Controls.Add(splitterPanel1);
            splitter1.Controls.Add(splitterPanel2);
            splitter1.Dock = DockStyle.Fill;
            splitter1.Location = new Point(0, 42);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(700, 228);
            splitter1.TabIndex = 0;
            splitter1.Resizing += splitter_Resizing;
            splitter1.ResizeEnded += splitter_Resizing;
            // 
            // splitterPanel1
            // 
            splitterPanel1.Controls.Add(label1);
            splitterPanel1.Location = new Point(0, 0);
            splitterPanel1.Name = "splitterPanel1";
            splitterPanel1.PanelSize = "50%";
            splitterPanel1.Size = new Size(349, 228);
            splitterPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(349, 228);
            label1.TabIndex = 0;
            label1.Text = "First";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitterPanel2
            // 
            splitterPanel2.Controls.Add(label2);
            splitterPanel2.Location = new Point(351, 0);
            splitterPanel2.Name = "splitterPanel2";
            splitterPanel2.PanelSize = "50%";
            splitterPanel2.Size = new Size(349, 228);
            splitterPanel2.TabIndex = 1;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(349, 228);
            label2.TabIndex = 0;
            label2.Text = "Second";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // switch1
            // 
            switch1.AutoSizeMode = AntdUI.TAutoSize.Width;
            switch1.Checked = true;
            switch1.CheckedText = "Enabled";
            switch1.Dock = DockStyle.Left;
            switch1.Location = new Point(0, 0);
            switch1.Name = "switch1";
            switch1.Padding = new Padding(0, 4, 0, 4);
            switch1.Size = new Size(96, 42);
            switch1.TabIndex = 0;
            switch1.UnCheckedText = "Disabled";
            switch1.CheckedChanged += switch1_CheckedChanged;
            // 
            // button1
            // 
            button1.AutoSizeMode = AntdUI.TAutoSize.Width;
            button1.BorderWidth = 1F;
            button1.Dock = DockStyle.Right;
            button1.Location = new Point(644, 0);
            button1.Name = "button1";
            button1.Size = new Size(56, 42);
            button1.TabIndex = 1;
            button1.Text = "Reset";
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(button1);
            panel1.Controls.Add(switch1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(700, 42);
            panel1.TabIndex = 1;
            // 
            // ModuleSplitter02
            // 
            Controls.Add(splitter1);
            Controls.Add(panel1);
            Name = "ModuleSplitter02";
            Size = new Size(700, 270);
            splitter1.ResumeLayout(false);
            splitterPanel1.ResumeLayout(false);
            splitterPanel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Splitter splitter1;
        private AntdUI.SplitterPanel splitterPanel1;
        private AntdUI.Label label1;
        private AntdUI.SplitterPanel splitterPanel2;
        private AntdUI.Label label2;
        private AntdUI.Switch switch1;
        private AntdUI.Button button1;
        private System.Windows.Forms.Panel panel1;
    }
}
