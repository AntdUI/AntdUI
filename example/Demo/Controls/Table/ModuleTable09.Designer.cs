using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable09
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
            checkRowDrag = new AntdUI.Checkbox();
            checkColumnDrag = new AntdUI.Checkbox();
            table1 = new AntdUI.Table();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(labelHint);
            panel1.Controls.Add(checkRowDrag);
            panel1.Controls.Add(checkColumnDrag);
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
            labelHint.LocalizationText = "Table.dDrag.hint";
            labelHint.Location = new Point(184, 0);
            labelHint.Name = "labelHint";
            labelHint.Padding = new Padding(10);
            labelHint.Size = new Size(646, 42);
            labelHint.TabIndex = 2;
            labelHint.Text = "拖拽表头调整列顺序，拖动左侧手柄列调整行顺序";
            labelHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // checkRowDrag
            // 
            checkRowDrag.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkRowDrag.Checked = true;
            checkRowDrag.CheckState = CheckState.Checked;
            checkRowDrag.Dock = DockStyle.Left;
            checkRowDrag.LocalizationText = "Table.dDrag.rowDrag";
            checkRowDrag.Location = new Point(92, 0);
            checkRowDrag.Name = "checkRowDrag";
            checkRowDrag.Size = new Size(92, 42);
            checkRowDrag.TabIndex = 1;
            checkRowDrag.Text = "行拖拽排序";
            checkRowDrag.CheckedChanged += checkRowDrag_CheckedChanged;
            // 
            // checkColumnDrag
            // 
            checkColumnDrag.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkColumnDrag.Checked = true;
            checkColumnDrag.CheckState = CheckState.Checked;
            checkColumnDrag.Dock = DockStyle.Left;
            checkColumnDrag.LocalizationText = "Table.dDrag.colDrag";
            checkColumnDrag.Location = new Point(0, 0);
            checkColumnDrag.Name = "checkColumnDrag";
            checkColumnDrag.Size = new Size(92, 42);
            checkColumnDrag.TabIndex = 0;
            checkColumnDrag.Text = "列拖拽排序";
            checkColumnDrag.CheckedChanged += checkColumnDrag_CheckedChanged;
            // 
            // table1
            // 
            table1.AutoSizeColumnsMode = AntdUI.ColumnsMode.Fill;
            table1.Bordered = true;
            table1.ColumnDragSort = true;
            table1.Dock = DockStyle.Fill;
            table1.Location = new Point(0, 42);
            table1.Name = "table1";
            table1.Radius = 6;
            table1.Size = new Size(830, 398);
            table1.TabIndex = 1;
            table1.RowEndDragging += table1_RowEndDragging;
            table1.ColumnEndDragging += table1_ColumnEndDragging;
            // 
            // ModuleTable09
            // 
            Controls.Add(table1);
            Controls.Add(panel1);
            Name = "ModuleTable09";
            Size = new Size(830, 440);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private AntdUI.Checkbox checkColumnDrag;
        private AntdUI.Checkbox checkRowDrag;
        private AntdUI.Label labelHint;
        private AntdUI.Table table1;
    }
}
