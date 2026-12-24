using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSplitter06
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
            splitter2 = new AntdUI.Splitter();
            splitterPanel3 = new AntdUI.SplitterPanel();
            label2 = new AntdUI.Label();
            splitterPanel4 = new AntdUI.SplitterPanel();
            label3 = new AntdUI.Label();
            splitter1.SuspendLayout();
            splitterPanel1.SuspendLayout();
            splitterPanel2.SuspendLayout();
            splitter2.SuspendLayout();
            splitterPanel3.SuspendLayout();
            splitterPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // splitter1
            // 
            splitter1.Controls.Add(splitterPanel1);
            splitter1.Controls.Add(splitterPanel2);
            splitter1.Dock = DockStyle.Fill;
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(700, 320);
            splitter1.TabIndex = 0;
            // 
            // splitterPanel1
            // 
            splitterPanel1.Collapsible = true;
            splitterPanel1.Controls.Add(label1);
            splitterPanel1.Location = new Point(0, 0);
            splitterPanel1.Name = "splitterPanel1";
            splitterPanel1.ShowCollapsibleIcon = AntdUI.SplitterIconMode.Visible;
            splitterPanel1.Size = new Size(349, 320);
            splitterPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(349, 320);
            label1.TabIndex = 0;
            label1.Text = "Left";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitterPanel2
            // 
            splitterPanel2.Controls.Add(splitter2);
            splitterPanel2.Location = new Point(351, 0);
            splitterPanel2.Name = "splitterPanel2";
            splitterPanel2.Size = new Size(349, 320);
            splitterPanel2.TabIndex = 1;
            // 
            // splitter2
            // 
            splitter2.Controls.Add(splitterPanel3);
            splitter2.Controls.Add(splitterPanel4);
            splitter2.Dock = DockStyle.Fill;
            splitter2.Location = new Point(0, 0);
            splitter2.Name = "splitter2";
            splitter2.Size = new Size(349, 320);
            splitter2.TabIndex = 0;
            splitter2.Vertical = true;
            // 
            // splitterPanel3
            // 
            splitterPanel3.Controls.Add(label2);
            splitterPanel3.Location = new Point(0, 0);
            splitterPanel3.Name = "splitterPanel3";
            splitterPanel3.Size = new Size(349, 159);
            splitterPanel3.TabIndex = 0;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(349, 159);
            label2.TabIndex = 0;
            label2.Text = "Top";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // splitterPanel4
            // 
            splitterPanel4.Controls.Add(label3);
            splitterPanel4.Location = new Point(0, 161);
            splitterPanel4.Name = "splitterPanel4";
            splitterPanel4.Size = new Size(349, 159);
            splitterPanel4.TabIndex = 1;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(349, 159);
            label3.TabIndex = 0;
            label3.Text = "Bottom";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ModuleSplitter06
            // 
            Controls.Add(splitter1);
            Name = "ModuleSplitter06";
            Size = new Size(700, 320);
            splitter1.ResumeLayout(false);
            splitterPanel1.ResumeLayout(false);
            splitterPanel2.ResumeLayout(false);
            splitter2.ResumeLayout(false);
            splitterPanel3.ResumeLayout(false);
            splitterPanel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Splitter splitter1;
        private AntdUI.SplitterPanel splitterPanel1;
        private AntdUI.Label label1;
        private AntdUI.SplitterPanel splitterPanel2;
        private AntdUI.Splitter splitter2;
        private AntdUI.SplitterPanel splitterPanel3;
        private AntdUI.Label label2;
        private AntdUI.SplitterPanel splitterPanel4;
        private AntdUI.Label label3;
    }
}
