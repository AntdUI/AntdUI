using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable13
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
            checkCustomSummary = new AntdUI.Checkbox();
            table1 = new AntdUI.Table();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(labelHint);
            panel1.Controls.Add(checkCustomSummary);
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
            labelHint.LocalizationText = "Table.dSummary.hint";
            labelHint.Location = new Point(92, 0);
            labelHint.Name = "labelHint";
            labelHint.Padding = new Padding(10);
            labelHint.Size = new Size(738, 42);
            labelHint.TabIndex = 1;
            labelHint.Text = "开启自定义汇总后右键表头可切换汇总方式，选中行可单独汇总";
            labelHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // checkCustomSummary
            // 
            checkCustomSummary.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkCustomSummary.Dock = DockStyle.Left;
            checkCustomSummary.LocalizationText = "Table.dSummary.custom";
            checkCustomSummary.Location = new Point(0, 0);
            checkCustomSummary.Name = "checkCustomSummary";
            checkCustomSummary.Size = new Size(92, 42);
            checkCustomSummary.TabIndex = 0;
            checkCustomSummary.Text = "自定义汇总";
            checkCustomSummary.CheckedChanged += checkCustomSummary_CheckedChanged;
            // 
            // table1
            // 
            table1.AutoSizeColumnsMode = AntdUI.ColumnsMode.Fill;
            table1.Dock = DockStyle.Fill;
            table1.Location = new Point(0, 42);
            table1.Name = "table1";
            table1.Radius = 6;
            table1.Size = new Size(830, 378);
            table1.TabIndex = 1;
            // 
            // ModuleTable13
            // 
            Controls.Add(table1);
            Controls.Add(panel1);
            Name = "ModuleTable13";
            Size = new Size(830, 420);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private AntdUI.Checkbox checkCustomSummary;
        private AntdUI.Label labelHint;
        private AntdUI.Table table1;
    }
}
