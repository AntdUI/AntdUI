using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSelect05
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
            s1 = new AntdUI.Select();
            s2 = new AntdUI.Select();
            s3 = new AntdUI.Select();
            s4 = new AntdUI.Select();
            s5 = new AntdUI.Select();
            s6 = new AntdUI.Select();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(s1);
            panel1.Controls.Add(s2);
            panel1.Controls.Add(s3);
            panel1.Controls.Add(s4);
            panel1.Controls.Add(s5);
            panel1.Controls.Add(s6);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(16, 12, 16, 12);
            panel1.Size = new Size(680, 120);
            panel1.TabIndex = 0;
            // 
            // s1
            // 
            s1.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s1.Location = new Point(16, 12);
            s1.Margin = new Padding(0, 0, 12, 12);
            s1.Name = "s1";
            s1.SelectedIndex = 1;
            s1.SelectedValue = "Tom";
            s1.Size = new Size(148, 40);
            s1.TabIndex = 1;
            // 
            // s2
            // 
            s2.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s2.Location = new Point(176, 12);
            s2.Margin = new Padding(0, 0, 12, 12);
            s2.Name = "s2";
            s2.Round = true;
            s2.SelectedIndex = 1;
            s2.SelectedValue = "Tom";
            s2.Size = new Size(148, 40);
            s2.TabIndex = 2;
            // 
            // s3
            // 
            s3.BackColor = Color.Transparent;
            s3.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s3.Location = new Point(336, 12);
            s3.Margin = new Padding(0, 0, 12, 12);
            s3.Name = "s3";
            s3.SelectedIndex = 1;
            s3.SelectedValue = "Tom";
            s3.Size = new Size(148, 40);
            s3.TabIndex = 3;
            s3.Variant = AntdUI.TVariant.Underlined;
            // 
            // s4
            // 
            s4.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s4.Location = new Point(496, 12);
            s4.Margin = new Padding(0, 0, 12, 12);
            s4.Name = "s4";
            s4.SelectedIndex = 1;
            s4.SelectedValue = "Tom";
            s4.Size = new Size(148, 40);
            s4.Status = AntdUI.TType.Error;
            s4.TabIndex = 4;
            // 
            // s5
            // 
            s5.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s5.Location = new Point(16, 64);
            s5.Margin = new Padding(0, 0, 12, 12);
            s5.Name = "s5";
            s5.SelectedIndex = 1;
            s5.SelectedValue = "Tom";
            s5.Size = new Size(148, 40);
            s5.Status = AntdUI.TType.Success;
            s5.TabIndex = 5;
            // 
            // s6
            // 
            s6.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s6.Location = new Point(176, 64);
            s6.Margin = new Padding(0, 0, 12, 12);
            s6.Name = "s6";
            s6.ReadOnly = true;
            s6.SelectedIndex = 1;
            s6.SelectedValue = "Tom";
            s6.Size = new Size(148, 40);
            s6.TabIndex = 6;
            // 
            // ModuleSelect05
            // 
            Controls.Add(panel1);
            Name = "ModuleSelect05";
            Size = new Size(680, 120);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel panel1;
        private AntdUI.Select s1;
        private AntdUI.Select s2;
        private AntdUI.Select s3;
        private AntdUI.Select s4;
        private AntdUI.Select s5;
        private AntdUI.Select s6;
    }
}
