using AntdUI;
using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable07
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
            selectEditStyle = new AntdUI.Select();
            selectEditMode = new AntdUI.Select();
            table1 = new AntdUI.Table();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(labelHint);
            panel1.Controls.Add(selectEditStyle);
            panel1.Controls.Add(selectEditMode);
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
            labelHint.LocalizationText = "Table.dEditCell.hint";
            labelHint.Location = new Point(300, 0);
            labelHint.Name = "labelHint";
            labelHint.Padding = new Padding(10);
            labelHint.Size = new Size(530, 42);
            labelHint.TabIndex = 2;
            labelHint.Text = "点击单元格进入编辑，操作列不可编辑";
            labelHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // selectEditStyle
            // 
            selectEditStyle.Dock = DockStyle.Left;
            selectEditStyle.List = true;
            selectEditStyle.ListAutoWidth = true;
            selectEditStyle.LocalizationPlaceholderText = "Table.dEditCell.style";
            selectEditStyle.Location = new Point(150, 0);
            selectEditStyle.Name = "selectEditStyle";
            selectEditStyle.PlaceholderText = "编辑风格";
            selectEditStyle.Size = new Size(150, 42);
            selectEditStyle.TabIndex = 1;
            selectEditStyle.SelectedValueChanged += selectEditStyle_SelectedValueChanged;
            // 
            // selectEditMode
            // 
            selectEditMode.Dock = DockStyle.Left;
            selectEditMode.List = true;
            selectEditMode.ListAutoWidth = true;
            selectEditMode.LocalizationPlaceholderText = "Table.dEditCell.mode";
            selectEditMode.Location = new Point(0, 0);
            selectEditMode.Name = "selectEditMode";
            selectEditMode.PlaceholderText = "编辑模式";
            selectEditMode.Size = new Size(150, 42);
            selectEditMode.TabIndex = 0;
            selectEditMode.SelectedValueChanged += selectEditMode_SelectedValueChanged;
            // 
            // table1
            // 
            table1.AutoSizeColumnsMode = ColumnsMode.Fill;
            table1.Bordered = true;
            table1.Dock = DockStyle.Fill;
            table1.Location = new Point(0, 42);
            table1.Name = "table1";
            table1.Padding = new Padding(4);
            table1.Radius = 6;
            table1.Size = new Size(830, 238);
            table1.TabIndex = 1;
            table1.CellButtonClick += table1_CellButtonClick;
            table1.CellBeginEdit += table1_CellBeginEdit;
            table1.CellEndEdit += table1_CellEndEdit;
            // 
            // ModuleTable07
            // 
            Controls.Add(table1);
            Controls.Add(panel1);
            Name = "ModuleTable07";
            Size = new Size(830, 280);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private AntdUI.Select selectEditMode;
        private AntdUI.Select selectEditStyle;
        private AntdUI.Label labelHint;
        private AntdUI.Table table1;
    }
}
