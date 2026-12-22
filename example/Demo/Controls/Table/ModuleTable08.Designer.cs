using AntdUI;
using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable08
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
            btnEdit = new AntdUI.Button();
            btnAdd = new AntdUI.Button();
            editableTable1 = new EditableTable();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(labelHint);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(btnAdd);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(830, 40);
            panel1.TabIndex = 0;
            // 
            // labelHint
            // 
            labelHint.Dock = DockStyle.Fill;
            labelHint.Font = new Font("Microsoft YaHei UI", 9.5F);
            labelHint.LocalizationText = "Table.dEditRow.hint";
            labelHint.Location = new Point(144, 0);
            labelHint.Name = "labelHint";
            labelHint.Padding = new Padding(10);
            labelHint.Size = new Size(686, 40);
            labelHint.TabIndex = 2;
            labelHint.Text = "行级编辑：操作列切换为保存 / 取消，姓名填 test 演示服务端拒绝保存";
            labelHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnEdit
            // 
            btnEdit.AutoSizeMode = TAutoSize.Width;
            btnEdit.BorderWidth = 1F;
            btnEdit.Dock = DockStyle.Left;
            btnEdit.LocalizationText = "Table.dEditRow.editFirst";
            btnEdit.Location = new Point(72, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(72, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "编辑首行";
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.AutoSizeMode = TAutoSize.Width;
            btnAdd.Dock = DockStyle.Left;
            btnAdd.LocalizationText = "Table.dEditRow.add";
            btnAdd.Location = new Point(0, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(72, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "新增一行";
            btnAdd.Type = TTypeMini.Primary;
            btnAdd.Click += btnAdd_Click;
            // 
            // editableTable1
            // 
            editableTable1.AutoSizeColumnsMode = ColumnsMode.Fill;
            editableTable1.Bordered = true;
            editableTable1.BuiltinActions = true;
            editableTable1.Dock = DockStyle.Fill;
            editableTable1.Location = new Point(0, 40);
            editableTable1.Name = "editableTable1";
            editableTable1.Padding = new Padding(4);
            editableTable1.Radius = 6;
            editableTable1.Size = new Size(830, 200);
            editableTable1.TabIndex = 1;
            // 
            // ModuleTable08
            // 
            Controls.Add(editableTable1);
            Controls.Add(panel1);
            Name = "ModuleTable08";
            Size = new Size(830, 240);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private AntdUI.Button btnAdd;
        private AntdUI.Button btnEdit;
        private AntdUI.Label labelHint;
        private AntdUI.EditableTable editableTable1;
    }
}
