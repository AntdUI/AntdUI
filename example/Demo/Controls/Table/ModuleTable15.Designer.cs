using AntdUI;
using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable15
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
            panel1 = new System.Windows.Forms.Panel();
            labelHint = new AntdUI.Label();
            labelCount = new AntdUI.Label();
            switchTree = new AntdUI.Switch();
            table1 = new AntdUI.Table();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(labelHint);
            panel1.Controls.Add(labelCount);
            panel1.Controls.Add(switchTree);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(830, 42);
            panel1.TabIndex = 0;
            // 
            // labelHint
            // 
            labelHint.Dock = DockStyle.Fill;
            labelHint.Font = new Font("Microsoft YaHei UI", 9.5F);
            labelHint.LocalizationText = "Table.dVirtual.hint";
            labelHint.Location = new Point(177, 0);
            labelHint.Name = "labelHint";
            labelHint.Padding = new Padding(10);
            labelHint.Size = new Size(653, 42);
            labelHint.TabIndex = 2;
            labelHint.Text = "VirtualMode 虚拟列表只绘制可见区域，可切换树形模式";
            labelHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelCount
            // 
            labelCount.AutoSizeMode = TAutoSize.Width;
            labelCount.Dock = DockStyle.Left;
            labelCount.Location = new Point(94, 0);
            labelCount.Name = "labelCount";
            labelCount.Padding = new Padding(8, 0, 8, 0);
            labelCount.Size = new Size(83, 42);
            labelCount.TabIndex = 1;
            labelCount.Text = "共 10000 行";
            // 
            // switchTree
            // 
            switchTree.AutoSizeMode = TAutoSize.Width;
            switchTree.CheckedText = "树形模式";
            switchTree.Dock = DockStyle.Left;
            switchTree.LocalizationCheckedText = "Table.dVirtual.treeOn";
            switchTree.LocalizationUnCheckedText = "Table.dVirtual.treeOff";
            switchTree.Location = new Point(0, 0);
            switchTree.Name = "switchTree";
            switchTree.Padding = new Padding(0, 4, 0, 4);
            switchTree.Size = new Size(94, 42);
            switchTree.TabIndex = 0;
            switchTree.UnCheckedText = "平铺模式";
            switchTree.CheckedChanged += switchTree_CheckedChanged;
            // 
            // table1
            // 
            table1.AutoSizeColumnsMode = ColumnsMode.Fill;
            table1.Bordered = true;
            table1.Dock = DockStyle.Fill;
            table1.Location = new Point(0, 42);
            table1.Name = "table1";
            table1.Size = new Size(830, 398);
            table1.TabIndex = 1;
            table1.VirtualMode = true;
            // 
            // ModuleTable15
            // 
            Controls.Add(table1);
            Controls.Add(panel1);
            Name = "ModuleTable15";
            Size = new Size(830, 440);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private AntdUI.Switch switchTree;
        private AntdUI.Label labelCount;
        private AntdUI.Label labelHint;
        private AntdUI.Table table1;
    }
}
