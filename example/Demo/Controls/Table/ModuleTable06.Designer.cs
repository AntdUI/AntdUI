using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable06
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
            cbCol8 = new AntdUI.Checkbox();
            cbCol7 = new AntdUI.Checkbox();
            cbCol6 = new AntdUI.Checkbox();
            cbCol5 = new AntdUI.Checkbox();
            cbCol4 = new AntdUI.Checkbox();
            cbCol3 = new AntdUI.Checkbox();
            cbCol2 = new AntdUI.Checkbox();
            cbCol1 = new AntdUI.Checkbox();
            table1 = new AntdUI.Table();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(cbCol8);
            panel1.Controls.Add(cbCol7);
            panel1.Controls.Add(cbCol6);
            panel1.Controls.Add(cbCol5);
            panel1.Controls.Add(cbCol4);
            panel1.Controls.Add(cbCol3);
            panel1.Controls.Add(cbCol2);
            panel1.Controls.Add(cbCol1);
            panel1.Dock = DockStyle.Top;
            panel1.Font = new Font("Microsoft YaHei UI", 10F);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(830, 42);
            panel1.TabIndex = 1;
            // 
            // cbCol8
            // 
            cbCol8.AutoSizeMode = AntdUI.TAutoSize.Width;
            cbCol8.Checked = true;
            cbCol8.CheckState = CheckState.Checked;
            cbCol8.Dock = DockStyle.Left;
            cbCol8.LocalizationText = "Table.Column.column8";
            cbCol8.Location = new Point(420, 0);
            cbCol8.Name = "cbCol8";
            cbCol8.Size = new Size(60, 42);
            cbCol8.TabIndex = 7;
            cbCol8.Tag = "col8";
            cbCol8.Text = "列 8";
            cbCol8.CheckedChanged += check_CheckedChanged;
            // 
            // cbCol7
            // 
            cbCol7.AutoSizeMode = AntdUI.TAutoSize.Width;
            cbCol7.Checked = true;
            cbCol7.CheckState = CheckState.Checked;
            cbCol7.Dock = DockStyle.Left;
            cbCol7.LocalizationText = "Table.Column.column7";
            cbCol7.Location = new Point(360, 0);
            cbCol7.Name = "cbCol7";
            cbCol7.Size = new Size(60, 42);
            cbCol7.TabIndex = 6;
            cbCol7.Tag = "col7";
            cbCol7.Text = "列 7";
            cbCol7.CheckedChanged += check_CheckedChanged;
            // 
            // cbCol6
            // 
            cbCol6.AutoSizeMode = AntdUI.TAutoSize.Width;
            cbCol6.Checked = true;
            cbCol6.CheckState = CheckState.Checked;
            cbCol6.Dock = DockStyle.Left;
            cbCol6.LocalizationText = "Table.Column.column6";
            cbCol6.Location = new Point(300, 0);
            cbCol6.Name = "cbCol6";
            cbCol6.Size = new Size(60, 42);
            cbCol6.TabIndex = 5;
            cbCol6.Tag = "col6";
            cbCol6.Text = "列 6";
            cbCol6.CheckedChanged += check_CheckedChanged;
            // 
            // cbCol5
            // 
            cbCol5.AutoSizeMode = AntdUI.TAutoSize.Width;
            cbCol5.Checked = true;
            cbCol5.CheckState = CheckState.Checked;
            cbCol5.Dock = DockStyle.Left;
            cbCol5.LocalizationText = "Table.Column.column5";
            cbCol5.Location = new Point(240, 0);
            cbCol5.Name = "cbCol5";
            cbCol5.Size = new Size(60, 42);
            cbCol5.TabIndex = 4;
            cbCol5.Tag = "col5";
            cbCol5.Text = "列 5";
            cbCol5.CheckedChanged += check_CheckedChanged;
            // 
            // cbCol4
            // 
            cbCol4.AutoSizeMode = AntdUI.TAutoSize.Width;
            cbCol4.Checked = true;
            cbCol4.CheckState = CheckState.Checked;
            cbCol4.Dock = DockStyle.Left;
            cbCol4.LocalizationText = "Table.Column.column4";
            cbCol4.Location = new Point(180, 0);
            cbCol4.Name = "cbCol4";
            cbCol4.Size = new Size(60, 42);
            cbCol4.TabIndex = 3;
            cbCol4.Tag = "col4";
            cbCol4.Text = "列 4";
            cbCol4.CheckedChanged += check_CheckedChanged;
            // 
            // cbCol3
            // 
            cbCol3.AutoSizeMode = AntdUI.TAutoSize.Width;
            cbCol3.Checked = true;
            cbCol3.CheckState = CheckState.Checked;
            cbCol3.Dock = DockStyle.Left;
            cbCol3.LocalizationText = "Table.Column.column3";
            cbCol3.Location = new Point(120, 0);
            cbCol3.Name = "cbCol3";
            cbCol3.Size = new Size(60, 42);
            cbCol3.TabIndex = 2;
            cbCol3.Tag = "col3";
            cbCol3.Text = "列 3";
            cbCol3.CheckedChanged += check_CheckedChanged;
            // 
            // cbCol2
            // 
            cbCol2.AutoSizeMode = AntdUI.TAutoSize.Width;
            cbCol2.Checked = true;
            cbCol2.CheckState = CheckState.Checked;
            cbCol2.Dock = DockStyle.Left;
            cbCol2.LocalizationText = "Table.Column.column2";
            cbCol2.Location = new Point(60, 0);
            cbCol2.Name = "cbCol2";
            cbCol2.Size = new Size(60, 42);
            cbCol2.TabIndex = 1;
            cbCol2.Tag = "col2";
            cbCol2.Text = "列 2";
            cbCol2.CheckedChanged += check_CheckedChanged;
            // 
            // cbCol1
            // 
            cbCol1.AutoSizeMode = AntdUI.TAutoSize.Width;
            cbCol1.Checked = true;
            cbCol1.CheckState = CheckState.Checked;
            cbCol1.Dock = DockStyle.Left;
            cbCol1.LocalizationText = "Table.Column.column1";
            cbCol1.Location = new Point(0, 0);
            cbCol1.Name = "cbCol1";
            cbCol1.Size = new Size(60, 42);
            cbCol1.TabIndex = 0;
            cbCol1.Tag = "col1";
            cbCol1.Text = "列 1";
            cbCol1.CheckedChanged += check_CheckedChanged;
            // 
            // table1
            // 
            table1.AutoSizeColumnsMode = AntdUI.ColumnsMode.Fill;
            table1.Bordered = true;
            table1.Dock = DockStyle.Fill;
            table1.Location = new Point(0, 42);
            table1.Name = "table1";
            table1.Radius = 6;
            table1.Size = new Size(830, 138);
            table1.TabIndex = 2;
            // 
            // ModuleTable06
            // 
            Controls.Add(table1);
            Controls.Add(panel1);
            Name = "ModuleTable06";
            Size = new Size(830, 180);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private AntdUI.Checkbox cbCol1;
        private AntdUI.Checkbox cbCol2;
        private AntdUI.Checkbox cbCol3;
        private AntdUI.Checkbox cbCol4;
        private AntdUI.Checkbox cbCol5;
        private AntdUI.Checkbox cbCol6;
        private AntdUI.Checkbox cbCol7;
        private AntdUI.Checkbox cbCol8;
        private AntdUI.Table table1;
    }
}
