using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSelectMultiple02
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
            s1 = new AntdUI.SelectMultiple();
            s2 = new AntdUI.SelectMultiple();
            s3 = new AntdUI.SelectMultiple();
            s4 = new AntdUI.SelectMultiple();
            s5 = new AntdUI.SelectMultiple();
            s6 = new AntdUI.SelectMultiple();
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
            panel1.Size = new Size(539, 172);
            panel1.TabIndex = 0;
            // 
            // s1
            // 
            s1.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s1.Location = new Point(16, 12);
            s1.Margin = new Padding(0, 0, 12, 12);
            s1.MaxTagCount = 2;
            s1.Name = "s1";
            s1.Size = new Size(240, 40);
            s1.TabIndex = 1;
            s1.TagBorderColor = Color.FromArgb(22, 119, 255);
            s1.TagBordered = true;
            // 
            // s2
            // 
            s2.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s2.List = true;
            s2.Location = new Point(268, 12);
            s2.Margin = new Padding(0, 0, 12, 12);
            s2.MaxTagTextLength = 4;
            s2.Name = "s2";
            s2.Size = new Size(240, 40);
            s2.TabIndex = 2;
            // 
            // s3
            // 
            s3.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s3.Location = new Point(16, 64);
            s3.Margin = new Padding(0, 0, 12, 12);
            s3.Name = "s3";
            s3.Size = new Size(240, 40);
            s3.TabIndex = 3;
            s3.TagBack = Color.FromArgb(230, 247, 237);
            s3.TagFore = Color.FromArgb(19, 129, 75);
            s3.TagHeight = 24;
            s3.TagRadius = -1;
            // 
            // s4
            // 
            s4.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s4.Location = new Point(268, 64);
            s4.Margin = new Padding(0, 0, 12, 12);
            s4.MaxTagCount = 1;
            s4.Name = "s4";
            s4.Size = new Size(240, 40);
            s4.TabIndex = 4;
            s4.TagCloseSvg = "CloseCircleFilled";
            // 
            // s5
            // 
            s5.AutoHeight = true;
            s5.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s5.Location = new Point(16, 116);
            s5.Margin = new Padding(0, 0, 12, 12);
            s5.Name = "s5";
            s5.Size = new Size(190, 40);
            s5.TabIndex = 5;
            // 
            // s6
            // 
            s6.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s6.Location = new Point(218, 116);
            s6.Margin = new Padding(0, 0, 12, 12);
            s6.Name = "s6";
            s6.Size = new Size(240, 40);
            s6.TabIndex = 6;
            s6.DrawTag += TagDraw;
            // 
            // ModuleSelectMultiple02
            // 
            Controls.Add(panel1);
            Name = "ModuleSelectMultiple02";
            Size = new Size(539, 172);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel panel1;
        private AntdUI.SelectMultiple s1;
        private AntdUI.SelectMultiple s2;
        private AntdUI.SelectMultiple s3;
        private AntdUI.SelectMultiple s4;
        private AntdUI.SelectMultiple s5;
        private AntdUI.SelectMultiple s6;
    }
}
