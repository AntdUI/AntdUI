using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable10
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
            checkShowTip = new AntdUI.Checkbox();
            checkLineBreak = new AntdUI.Checkbox();
            checkEllipsis = new AntdUI.Checkbox();
            table1 = new AntdUI.Table();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(labelHint);
            panel1.Controls.Add(checkShowTip);
            panel1.Controls.Add(checkLineBreak);
            panel1.Controls.Add(checkEllipsis);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(840, 42);
            panel1.TabIndex = 0;
            // 
            // labelHint
            // 
            labelHint.Dock = DockStyle.Fill;
            labelHint.Font = new Font("Microsoft YaHei UI", 9.5F);
            labelHint.LocalizationText = "Table.dEllipsis.hint";
            labelHint.Location = new Point(240, 0);
            labelHint.Name = "labelHint";
            labelHint.Padding = new Padding(10);
            labelHint.Size = new Size(600, 42);
            labelHint.TabIndex = 3;
            labelHint.Text = "超出列宽的单元格内容自动省略，悬浮查看完整文本";
            labelHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // checkShowTip
            // 
            checkShowTip.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkShowTip.Checked = true;
            checkShowTip.CheckState = CheckState.Checked;
            checkShowTip.Dock = DockStyle.Left;
            checkShowTip.LocalizationText = "Table.dEllipsis.showTip";
            checkShowTip.Location = new Point(160, 0);
            checkShowTip.Name = "checkShowTip";
            checkShowTip.Size = new Size(80, 42);
            checkShowTip.TabIndex = 2;
            checkShowTip.Text = "悬浮提示";
            checkShowTip.CheckedChanged += checkShowTip_CheckedChanged;
            // 
            // checkLineBreak
            // 
            checkLineBreak.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkLineBreak.Dock = DockStyle.Left;
            checkLineBreak.LocalizationText = "Table.dEllipsis.lineBreak";
            checkLineBreak.Location = new Point(80, 0);
            checkLineBreak.Name = "checkLineBreak";
            checkLineBreak.Size = new Size(80, 42);
            checkLineBreak.TabIndex = 1;
            checkLineBreak.Text = "自动换行";
            checkLineBreak.CheckedChanged += checkLineBreak_CheckedChanged;
            // 
            // checkEllipsis
            // 
            checkEllipsis.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkEllipsis.Checked = true;
            checkEllipsis.CheckState = CheckState.Checked;
            checkEllipsis.Dock = DockStyle.Left;
            checkEllipsis.LocalizationText = "Table.dEllipsis.ellipsis";
            checkEllipsis.Location = new Point(0, 0);
            checkEllipsis.Name = "checkEllipsis";
            checkEllipsis.Size = new Size(80, 42);
            checkEllipsis.TabIndex = 0;
            checkEllipsis.Text = "自动省略";
            checkEllipsis.CheckedChanged += checkEllipsis_CheckedChanged;
            // 
            // table1
            // 
            table1.Bordered = true;
            table1.Dock = DockStyle.Fill;
            table1.Location = new Point(0, 42);
            table1.Name = "table1";
            table1.Radius = 6;
            table1.Size = new Size(840, 238);
            table1.TabIndex = 1;
            // 
            // ModuleTable10
            // 
            Controls.Add(table1);
            Controls.Add(panel1);
            Name = "ModuleTable10";
            Size = new Size(840, 280);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private AntdUI.Checkbox checkEllipsis;
        private AntdUI.Checkbox checkLineBreak;
        private AntdUI.Checkbox checkShowTip;
        private AntdUI.Label labelHint;
        private AntdUI.Table table1;
    }
}
