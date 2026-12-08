using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSelectMultiple03
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            panel1 = new FlowLayoutPanel();
            cascade = new AntdUI.SelectMultiple();
            checkCascade = new AntdUI.SelectMultiple();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(cascade);
            panel1.Controls.Add(checkCascade);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(16, 12, 16, 12);
            panel1.Size = new Size(659, 64);
            panel1.TabIndex = 0;
            // 
            // cascade
            // 
            cascade.DropDownArrow = true;
            cascade.LocalizationPlaceholderText = "SelectMultiple.ph.Cascade";
            cascade.Location = new Point(16, 12);
            cascade.Margin = new Padding(0, 0, 12, 12);
            cascade.Name = "cascade";
            cascade.PlaceholderText = "级联菜单";
            cascade.Size = new Size(300, 40);
            cascade.TabIndex = 1;
            // 
            // checkCascade
            // 
            checkCascade.CheckMode = true;
            checkCascade.DropDownArrow = true;
            checkCascade.LocalizationPlaceholderText = "SelectMultiple.ph.CheckCascade";
            checkCascade.Location = new Point(328, 12);
            checkCascade.Margin = new Padding(0, 0, 12, 12);
            checkCascade.Name = "checkCascade";
            checkCascade.PlaceholderText = "级联多选（复选框）";
            checkCascade.Size = new Size(300, 40);
            checkCascade.TabIndex = 2;
            // 
            // ModuleSelectMultiple03
            // 
            Controls.Add(panel1);
            Name = "ModuleSelectMultiple03";
            Size = new Size(659, 64);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel panel1;
        private AntdUI.SelectMultiple cascade;
        private AntdUI.SelectMultiple checkCascade;
    }
}
