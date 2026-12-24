using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSplitter01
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
            splitter1.SuspendLayout();
            splitterPanel1.SuspendLayout();
            splitterPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // splitter1
            // 
            splitter1.Controls.Add(splitterPanel1);
            splitter1.Controls.Add(splitterPanel2);
            splitter1.Dock = DockStyle.Fill;
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(700, 220);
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
            splitterPanel1.Size = new Size(279, 220);
            splitterPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(279, 220);
            label1.TabIndex = 0;
            label1.Text = "First";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitterPanel2
            // 
            splitterPanel2.Controls.Add(label2);
            splitterPanel2.Location = new Point(281, 0);
            splitterPanel2.Name = "splitterPanel2";
            splitterPanel2.Size = new Size(419, 220);
            splitterPanel2.TabIndex = 1;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(419, 220);
            label2.TabIndex = 0;
            label2.Text = "Second";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ModuleSplitter01
            // 
            Controls.Add(splitter1);
            Name = "ModuleSplitter01";
            Size = new Size(700, 220);
            splitter1.ResumeLayout(false);
            splitterPanel1.ResumeLayout(false);
            splitterPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Splitter splitter1;
        private AntdUI.SplitterPanel splitterPanel1;
        private AntdUI.Label label1;
        private AntdUI.SplitterPanel splitterPanel2;
        private AntdUI.Label label2;
    }
}
