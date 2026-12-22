using AntdUI;
using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable02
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
            rbRadio = new AntdUI.Radio();
            btnRandom = new AntdUI.Button();
            rbCheck = new AntdUI.Radio();
            table1 = new AntdUI.Table();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(rbRadio);
            panel1.Controls.Add(btnRandom);
            panel1.Controls.Add(rbCheck);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(845, 42);
            panel1.TabIndex = 0;
            // 
            // rbRadio
            // 
            rbRadio.AutoSizeMode = TAutoSize.Width;
            rbRadio.Dock = DockStyle.Left;
            rbRadio.LocalizationText = "Table.dSelect.radio";
            rbRadio.Location = new Point(68, 0);
            rbRadio.Name = "rbRadio";
            rbRadio.Size = new Size(68, 42);
            rbRadio.TabIndex = 1;
            rbRadio.Text = "单选框";
            rbRadio.CheckedChanged += radioMode_CheckedChanged;
            // 
            // btnRandom
            // 
            btnRandom.AutoSizeMode = TAutoSize.Width;
            btnRandom.BorderWidth = 1F;
            btnRandom.Dock = DockStyle.Right;
            btnRandom.LocalizationText = "Table.dSelect.random";
            btnRandom.Location = new Point(749, 0);
            btnRandom.Name = "btnRandom";
            btnRandom.Size = new Size(96, 42);
            btnRandom.TabIndex = 2;
            btnRandom.Text = "随机选择一行";
            btnRandom.Click += btnRandom_Click;
            // 
            // rbCheck
            // 
            rbCheck.AutoSizeMode = TAutoSize.Width;
            rbCheck.Checked = true;
            rbCheck.Dock = DockStyle.Left;
            rbCheck.LocalizationText = "Table.dSelect.checkbox";
            rbCheck.Location = new Point(0, 0);
            rbCheck.Name = "rbCheck";
            rbCheck.Size = new Size(68, 42);
            rbCheck.TabIndex = 0;
            rbCheck.Text = "复选框";
            rbCheck.CheckedChanged += radioMode_CheckedChanged;
            // 
            // table1
            // 
            table1.AutoSizeColumnsMode = ColumnsMode.Fill;
            table1.Bordered = true;
            table1.Dock = DockStyle.Fill;
            table1.Location = new Point(0, 42);
            table1.Name = "table1";
            table1.Radius = 6;
            table1.Size = new Size(820, 258);
            table1.TabIndex = 1;
            // 
            // ModuleTable02
            // 
            Controls.Add(table1);
            Controls.Add(panel1);
            Name = "ModuleTable02";
            Size = new Size(820, 300);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private AntdUI.Radio rbCheck;
        private AntdUI.Radio rbRadio;
        private AntdUI.Button btnRandom;
        private AntdUI.Table table1;
    }
}
