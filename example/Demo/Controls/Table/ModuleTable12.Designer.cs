using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable12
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
            labelHint = new AntdUI.Label();
            table1 = new AntdUI.Table();
            SuspendLayout();
            // 
            // labelHint
            // 
            labelHint.Dock = DockStyle.Top;
            labelHint.Font = new Font("Microsoft YaHei UI", 9.5F);
            labelHint.LocalizationText = "Table.dStacked.hint";
            labelHint.Location = new Point(0, 0);
            labelHint.Name = "labelHint";
            labelHint.Padding = new Padding(10);
            labelHint.Size = new Size(845, 32);
            labelHint.TabIndex = 0;
            labelHint.Text = "堆叠表头：通过 StackedHeaderRows 将多个列组合成一个分组表头";
            // 
            // table1
            // 
            table1.AutoSizeColumnsMode = AntdUI.ColumnsMode.Fill;
            table1.Dock = DockStyle.Fill;
            table1.Location = new Point(0, 32);
            table1.Name = "table1";
            table1.Radius = 6;
            table1.Size = new Size(845, 368);
            table1.TabIndex = 1;
            // 
            // ModuleTable12
            // 
            Controls.Add(table1);
            Controls.Add(labelHint);
            Name = "ModuleTable12";
            Size = new Size(845, 400);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Label labelHint;
        private AntdUI.Table table1;
    }
}
