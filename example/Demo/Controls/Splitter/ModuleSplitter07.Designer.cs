using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSplitter07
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
            layout = new TableLayoutPanel();
            splitter1 = new AntdUI.Splitter();
            splitterPanel1 = new AntdUI.SplitterPanel();
            label1 = new AntdUI.Label();
            splitterPanel2 = new AntdUI.SplitterPanel();
            label2 = new AntdUI.Label();
            splitter2 = new AntdUI.Splitter();
            splitterPanel3 = new AntdUI.SplitterPanel();
            label3 = new AntdUI.Label();
            splitterPanel4 = new AntdUI.SplitterPanel();
            label4 = new AntdUI.Label();
            layout.SuspendLayout();
            splitter1.SuspendLayout();
            splitterPanel1.SuspendLayout();
            splitterPanel2.SuspendLayout();
            splitter2.SuspendLayout();
            splitterPanel3.SuspendLayout();
            splitterPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(splitter1, 0, 0);
            layout.Controls.Add(splitter2, 0, 1);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Margin = new Padding(0);
            layout.Name = "layout";
            layout.RowCount = 2;
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            layout.Size = new Size(700, 440);
            layout.TabIndex = 0;
            // 
            // splitter1
            // 
            splitter1.Controls.Add(splitterPanel1);
            splitter1.Controls.Add(splitterPanel2);
            splitter1.Dock = DockStyle.Fill;
            splitter1.Lazy = true;
            splitter1.Location = new Point(3, 3);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(694, 214);
            splitter1.TabIndex = 0;
            // 
            // splitterPanel1
            // 
            splitterPanel1.Controls.Add(label1);
            splitterPanel1.DefaultSize = "40%";
            splitterPanel1.Location = new Point(0, 0);
            splitterPanel1.MaxSize = "70%";
            splitterPanel1.MinSize = "20%";
            splitterPanel1.Name = "splitterPanel1";
            splitterPanel1.Size = new Size(277, 214);
            splitterPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(277, 214);
            label1.TabIndex = 0;
            label1.Text = "First";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitterPanel2
            // 
            splitterPanel2.Controls.Add(label2);
            splitterPanel2.Location = new Point(279, 0);
            splitterPanel2.Name = "splitterPanel2";
            splitterPanel2.Size = new Size(415, 214);
            splitterPanel2.TabIndex = 1;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(415, 214);
            label2.TabIndex = 0;
            label2.Text = "Second";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitter2
            // 
            splitter2.Controls.Add(splitterPanel3);
            splitter2.Controls.Add(splitterPanel4);
            splitter2.Dock = DockStyle.Fill;
            splitter2.Lazy = true;
            splitter2.Location = new Point(3, 223);
            splitter2.Name = "splitter2";
            splitter2.Size = new Size(694, 214);
            splitter2.TabIndex = 0;
            splitter2.Vertical = true;
            // 
            // splitterPanel3
            // 
            splitterPanel3.Controls.Add(label3);
            splitterPanel3.DefaultSize = "40%";
            splitterPanel3.Location = new Point(0, 0);
            splitterPanel3.MaxSize = "70%";
            splitterPanel3.MinSize = "30%";
            splitterPanel3.Name = "splitterPanel3";
            splitterPanel3.Size = new Size(694, 85);
            splitterPanel3.TabIndex = 0;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(694, 85);
            label3.TabIndex = 0;
            label3.Text = "First";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitterPanel4
            // 
            splitterPanel4.Controls.Add(label4);
            splitterPanel4.Location = new Point(0, 87);
            splitterPanel4.Name = "splitterPanel4";
            splitterPanel4.Size = new Size(694, 127);
            splitterPanel4.TabIndex = 1;
            // 
            // label4
            // 
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(694, 127);
            label4.TabIndex = 0;
            label4.Text = "Second";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ModuleSplitter07
            // 
            Controls.Add(layout);
            Name = "ModuleSplitter07";
            Size = new Size(700, 440);
            layout.ResumeLayout(false);
            splitter1.ResumeLayout(false);
            splitterPanel1.ResumeLayout(false);
            splitterPanel2.ResumeLayout(false);
            splitter2.ResumeLayout(false);
            splitterPanel3.ResumeLayout(false);
            splitterPanel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel layout;
        private AntdUI.Splitter splitter1;
        private AntdUI.SplitterPanel splitterPanel1;
        private AntdUI.Label label1;
        private AntdUI.SplitterPanel splitterPanel2;
        private AntdUI.Label label2;
        private AntdUI.Splitter splitter2;
        private AntdUI.SplitterPanel splitterPanel3;
        private AntdUI.Label label3;
        private AntdUI.SplitterPanel splitterPanel4;
        private AntdUI.Label label4;
    }
}
