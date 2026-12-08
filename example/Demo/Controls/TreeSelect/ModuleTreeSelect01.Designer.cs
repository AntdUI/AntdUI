using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTreeSelect01
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            panel1 = new FlowLayoutPanel();
            tree = new AntdUI.TreeSelect();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(tree);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(16, 12, 16, 12);
            panel1.Size = new Size(400, 64);
            panel1.TabIndex = 0;
            // 
            // tree
            // 
            tree.DefaultExpandAll = true;
            tree.DropDownArrow = true;
            tree.LocalizationPlaceholderText = "TreeSelect.ph.Search";
            tree.Location = new Point(16, 12);
            tree.Margin = new Padding(0, 0, 12, 12);
            tree.Name = "tree";
            tree.PlaceholderText = "搜索 / 过滤节点";
            tree.Size = new Size(280, 40);
            tree.TabIndex = 1;
            // 
            // ModuleTreeSelect01
            // 
            Controls.Add(panel1);
            Name = "ModuleTreeSelect01";
            Size = new Size(400, 64);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel panel1;
        private AntdUI.TreeSelect tree;
    }
}
