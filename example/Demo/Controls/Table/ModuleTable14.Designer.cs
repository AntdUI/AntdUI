using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable14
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
            btnRandom = new AntdUI.Button();
            selectAnimation = new AntdUI.Select();
            table1 = new AntdUI.Table();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(labelHint);
            panel1.Controls.Add(btnRandom);
            panel1.Controls.Add(selectAnimation);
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
            labelHint.LocalizationText = "Table.dFlash.hint";
            labelHint.Location = new Point(294, 0);
            labelHint.Name = "labelHint";
            labelHint.Padding = new Padding(10);
            labelHint.Size = new Size(536, 42);
            labelHint.TabIndex = 2;
            labelHint.Text = "通过 RowFlashAnimation 自定义焦点行动画，点击按钮随机强调一行";
            labelHint.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnRandom
            // 
            btnRandom.AutoSizeMode = AntdUI.TAutoSize.Width;
            btnRandom.Dock = DockStyle.Left;
            btnRandom.LocalizationText = "Table.dFlash.highlight";
            btnRandom.Location = new Point(210, 0);
            btnRandom.Name = "btnRandom";
            btnRandom.Size = new Size(84, 42);
            btnRandom.TabIndex = 1;
            btnRandom.Text = "强调随机行";
            btnRandom.Type = AntdUI.TTypeMini.Primary;
            btnRandom.Click += btnRandom_Click;
            // 
            // selectAnimation
            // 
            selectAnimation.Dock = DockStyle.Left;
            selectAnimation.List = true;
            selectAnimation.ListAutoWidth = true;
            selectAnimation.LocalizationPlaceholderText = "Table.dFlash.style";
            selectAnimation.Location = new Point(0, 0);
            selectAnimation.Name = "selectAnimation";
            selectAnimation.PlaceholderText = "选择强调动画";
            selectAnimation.Size = new Size(210, 42);
            selectAnimation.TabIndex = 0;
            selectAnimation.SelectedValueChanged += selectAnimation_SelectedValueChanged;
            // 
            // table1
            // 
            table1.AutoSizeColumnsMode = AntdUI.ColumnsMode.Fill;
            table1.Dock = DockStyle.Fill;
            table1.Location = new Point(0, 42);
            table1.Name = "table1";
            table1.Padding = new Padding(4);
            table1.Radius = 6;
            table1.Size = new Size(830, 398);
            table1.TabIndex = 1;
            // 
            // ModuleTable14
            // 
            Controls.Add(table1);
            Controls.Add(panel1);
            Name = "ModuleTable14";
            Size = new Size(830, 440);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private AntdUI.Select selectAnimation;
        private AntdUI.Button btnRandom;
        private AntdUI.Label labelHint;
        private AntdUI.Table table1;
    }
}
