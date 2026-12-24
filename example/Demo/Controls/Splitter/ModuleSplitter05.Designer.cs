using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSplitter05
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
            splitterPanel3 = new AntdUI.SplitterPanel();
            label3 = new AntdUI.Label();
            splitter1.SuspendLayout();
            splitterPanel1.SuspendLayout();
            splitterPanel2.SuspendLayout();
            splitterPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // splitter1
            // 
            splitter1.Controls.Add(splitterPanel1);
            splitter1.Controls.Add(splitterPanel2);
            splitter1.Controls.Add(splitterPanel3);
            splitter1.Dock = DockStyle.Fill;
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(700, 220);
            splitter1.TabIndex = 0;
            // 
            // splitterPanel1
            // 
            splitterPanel1.Collapsible = true;
            splitterPanel1.Controls.Add(label1);
            splitterPanel1.Location = new Point(0, 0);
            splitterPanel1.Name = "splitterPanel1";
            splitterPanel1.ShowCollapsibleIcon = AntdUI.SplitterIconMode.Visible;
            splitterPanel1.Size = new Size(232, 220);
            splitterPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(232, 220);
            label1.TabIndex = 0;
            label1.Text = "Panel 1";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitterPanel2
            // 
            splitterPanel2.Collapsible = true;
            splitterPanel2.Controls.Add(label2);
            splitterPanel2.Location = new Point(234, 0);
            splitterPanel2.Name = "splitterPanel2";
            splitterPanel2.ShowCollapsibleIcon = AntdUI.SplitterIconMode.Visible;
            splitterPanel2.Size = new Size(232, 220);
            splitterPanel2.TabIndex = 1;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(232, 220);
            label2.TabIndex = 0;
            label2.Text = "Panel 2";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitterPanel3
            // 
            splitterPanel3.Controls.Add(label3);
            splitterPanel3.Location = new Point(468, 0);
            splitterPanel3.Name = "splitterPanel3";
            splitterPanel3.Size = new Size(232, 220);
            splitterPanel3.TabIndex = 2;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(232, 220);
            label3.TabIndex = 0;
            label3.Text = "Panel 3";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ModuleSplitter05
            // 
            Controls.Add(splitter1);
            Name = "ModuleSplitter05";
            Size = new Size(700, 220);
            splitter1.ResumeLayout(false);
            splitterPanel1.ResumeLayout(false);
            splitterPanel2.ResumeLayout(false);
            splitterPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Splitter splitter1;
        private AntdUI.SplitterPanel splitterPanel1;
        private AntdUI.Label label1;
        private AntdUI.SplitterPanel splitterPanel2;
        private AntdUI.Label label2;
        private AntdUI.SplitterPanel splitterPanel3;
        private AntdUI.Label label3;
    }
}
