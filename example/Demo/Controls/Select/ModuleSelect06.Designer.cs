using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSelect06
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
            box1 = new System.Windows.Forms.Panel();
            s1 = new AntdUI.Select();
            label1 = new AntdUI.Label();
            box2 = new System.Windows.Forms.Panel();
            s2 = new AntdUI.Select();
            label2 = new AntdUI.Label();
            box3 = new System.Windows.Forms.Panel();
            s3 = new AntdUI.Select();
            label3 = new AntdUI.Label();
            box4 = new System.Windows.Forms.Panel();
            s4 = new AntdUI.Select();
            label4 = new AntdUI.Label();
            box5 = new System.Windows.Forms.Panel();
            s5 = new AntdUI.Select();
            label5 = new AntdUI.Label();
            box6 = new System.Windows.Forms.Panel();
            s6 = new AntdUI.Select();
            label6 = new AntdUI.Label();
            panel1.SuspendLayout();
            box1.SuspendLayout();
            box2.SuspendLayout();
            box3.SuspendLayout();
            box4.SuspendLayout();
            box5.SuspendLayout();
            box6.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(box1);
            panel1.Controls.Add(box2);
            panel1.Controls.Add(box3);
            panel1.Controls.Add(box4);
            panel1.Controls.Add(box5);
            panel1.Controls.Add(box6);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(16, 12, 16, 12);
            panel1.Size = new Size(633, 180);
            panel1.TabIndex = 0;
            // 
            // box1
            // 
            box1.Controls.Add(s1);
            box1.Controls.Add(label1);
            box1.Location = new Point(16, 12);
            box1.Margin = new Padding(0, 0, 12, 12);
            box1.Name = "box1";
            box1.Size = new Size(180, 70);
            box1.TabIndex = 1;
            // 
            // s1
            // 
            s1.Dock = DockStyle.Bottom;
            s1.DropDownArrow = true;
            s1.Items.AddRange(new AntdUI.ISelectItem[] {
                    new AntdUI.SelectItem("北京") { LocalizationText = "Select.City.Beijing" },
                    new AntdUI.SelectItem("上海") { LocalizationText = "Select.City.Shanghai" },
                    new AntdUI.SelectItem("广州") { LocalizationText = "Select.City.Guangzhou" },
                    new AntdUI.SelectItem("深圳") { LocalizationText = "Select.City.Shenzhen" },
                    new AntdUI.SelectItem("杭州") { LocalizationText = "Select.City.Hangzhou" },
                    new AntdUI.SelectItem("成都") { LocalizationText = "Select.City.Chengdu" },
                    new AntdUI.SelectItem("重庆") { LocalizationText = "Select.City.Chongqing" },
                    new AntdUI.SelectItem("武汉") { LocalizationText = "Select.City.Wuhan" }
                });
            s1.Location = new Point(0, 30);
            s1.Name = "s1";
            s1.LocalizationPlaceholderText = "Select.ph.OpenMenu";
            s1.PlaceholderText = "打开菜单";
            s1.Size = new Size(180, 40);
            s1.TabIndex = 1;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Microsoft YaHei UI", 9F);
            label1.ForeColor = Color.FromArgb(166, 0, 0, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Padding = new Padding(0, 0, 0, 4);
            label1.Size = new Size(180, 24);
            label1.TabIndex = 0;
            label1.LocalizationText = "Select.Placement.BL";
            label1.Text = "BL 左下";
            // 
            // box2
            // 
            box2.Controls.Add(s2);
            box2.Controls.Add(label2);
            box2.Location = new Point(208, 12);
            box2.Margin = new Padding(0, 0, 12, 12);
            box2.Name = "box2";
            box2.Size = new Size(180, 70);
            box2.TabIndex = 2;
            // 
            // s2
            // 
            s2.Dock = DockStyle.Bottom;
            s2.DropDownArrow = true;
            s2.Items.AddRange(new AntdUI.ISelectItem[] {
                    new AntdUI.SelectItem("北京") { LocalizationText = "Select.City.Beijing" },
                    new AntdUI.SelectItem("上海") { LocalizationText = "Select.City.Shanghai" },
                    new AntdUI.SelectItem("广州") { LocalizationText = "Select.City.Guangzhou" },
                    new AntdUI.SelectItem("深圳") { LocalizationText = "Select.City.Shenzhen" },
                    new AntdUI.SelectItem("杭州") { LocalizationText = "Select.City.Hangzhou" },
                    new AntdUI.SelectItem("成都") { LocalizationText = "Select.City.Chengdu" },
                    new AntdUI.SelectItem("重庆") { LocalizationText = "Select.City.Chongqing" },
                    new AntdUI.SelectItem("武汉") { LocalizationText = "Select.City.Wuhan" }
                });
            s2.Location = new Point(0, 30);
            s2.Name = "s2";
            s2.LocalizationPlaceholderText = "Select.ph.OpenMenu";
            s2.PlaceholderText = "打开菜单";
            s2.Placement = AntdUI.TAlignFrom.Bottom;
            s2.Size = new Size(180, 40);
            s2.TabIndex = 1;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Microsoft YaHei UI", 9F);
            label2.ForeColor = Color.FromArgb(166, 0, 0, 0);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Padding = new Padding(0, 0, 0, 4);
            label2.Size = new Size(180, 24);
            label2.TabIndex = 0;
            label2.LocalizationText = "Select.Placement.B";
            label2.Text = "Bottom 下方";
            // 
            // box3
            // 
            box3.Controls.Add(s3);
            box3.Controls.Add(label3);
            box3.Location = new Point(400, 12);
            box3.Margin = new Padding(0, 0, 12, 12);
            box3.Name = "box3";
            box3.Size = new Size(180, 70);
            box3.TabIndex = 3;
            // 
            // s3
            // 
            s3.Dock = DockStyle.Bottom;
            s3.DropDownArrow = true;
            s3.Items.AddRange(new AntdUI.ISelectItem[] {
                    new AntdUI.SelectItem("北京") { LocalizationText = "Select.City.Beijing" },
                    new AntdUI.SelectItem("上海") { LocalizationText = "Select.City.Shanghai" },
                    new AntdUI.SelectItem("广州") { LocalizationText = "Select.City.Guangzhou" },
                    new AntdUI.SelectItem("深圳") { LocalizationText = "Select.City.Shenzhen" },
                    new AntdUI.SelectItem("杭州") { LocalizationText = "Select.City.Hangzhou" },
                    new AntdUI.SelectItem("成都") { LocalizationText = "Select.City.Chengdu" },
                    new AntdUI.SelectItem("重庆") { LocalizationText = "Select.City.Chongqing" },
                    new AntdUI.SelectItem("武汉") { LocalizationText = "Select.City.Wuhan" }
                });
            s3.Location = new Point(0, 30);
            s3.Name = "s3";
            s3.LocalizationPlaceholderText = "Select.ph.OpenMenu";
            s3.PlaceholderText = "打开菜单";
            s3.Placement = AntdUI.TAlignFrom.BR;
            s3.Size = new Size(180, 40);
            s3.TabIndex = 1;
            // 
            // label3
            // 
            label3.Dock = DockStyle.Top;
            label3.Font = new Font("Microsoft YaHei UI", 9F);
            label3.ForeColor = Color.FromArgb(166, 0, 0, 0);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Padding = new Padding(0, 0, 0, 4);
            label3.Size = new Size(180, 24);
            label3.TabIndex = 0;
            label3.LocalizationText = "Select.Placement.BR";
            label3.Text = "BR 右下";
            // 
            // box4
            // 
            box4.Controls.Add(s4);
            box4.Controls.Add(label4);
            box4.Location = new Point(16, 94);
            box4.Margin = new Padding(0, 0, 12, 12);
            box4.Name = "box4";
            box4.Size = new Size(180, 70);
            box4.TabIndex = 4;
            // 
            // s4
            // 
            s4.Dock = DockStyle.Bottom;
            s4.DropDownArrow = true;
            s4.Items.AddRange(new AntdUI.ISelectItem[] {
                    new AntdUI.SelectItem("北京") { LocalizationText = "Select.City.Beijing" },
                    new AntdUI.SelectItem("上海") { LocalizationText = "Select.City.Shanghai" },
                    new AntdUI.SelectItem("广州") { LocalizationText = "Select.City.Guangzhou" },
                    new AntdUI.SelectItem("深圳") { LocalizationText = "Select.City.Shenzhen" },
                    new AntdUI.SelectItem("杭州") { LocalizationText = "Select.City.Hangzhou" },
                    new AntdUI.SelectItem("成都") { LocalizationText = "Select.City.Chengdu" },
                    new AntdUI.SelectItem("重庆") { LocalizationText = "Select.City.Chongqing" },
                    new AntdUI.SelectItem("武汉") { LocalizationText = "Select.City.Wuhan" }
                });
            s4.Location = new Point(0, 30);
            s4.Name = "s4";
            s4.LocalizationPlaceholderText = "Select.ph.OpenMenu";
            s4.PlaceholderText = "打开菜单";
            s4.Placement = AntdUI.TAlignFrom.TL;
            s4.Size = new Size(180, 40);
            s4.TabIndex = 1;
            // 
            // label4
            // 
            label4.Dock = DockStyle.Top;
            label4.Font = new Font("Microsoft YaHei UI", 9F);
            label4.ForeColor = Color.FromArgb(166, 0, 0, 0);
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Padding = new Padding(0, 0, 0, 4);
            label4.Size = new Size(180, 24);
            label4.TabIndex = 0;
            label4.LocalizationText = "Select.Placement.TL";
            label4.Text = "TL 左上";
            // 
            // box5
            // 
            box5.Controls.Add(s5);
            box5.Controls.Add(label5);
            box5.Location = new Point(208, 94);
            box5.Margin = new Padding(0, 0, 12, 12);
            box5.Name = "box5";
            box5.Size = new Size(180, 70);
            box5.TabIndex = 5;
            // 
            // s5
            // 
            s5.Dock = DockStyle.Bottom;
            s5.DropDownArrow = true;
            s5.Items.AddRange(new AntdUI.ISelectItem[] {
                    new AntdUI.SelectItem("北京") { LocalizationText = "Select.City.Beijing" },
                    new AntdUI.SelectItem("上海") { LocalizationText = "Select.City.Shanghai" },
                    new AntdUI.SelectItem("广州") { LocalizationText = "Select.City.Guangzhou" },
                    new AntdUI.SelectItem("深圳") { LocalizationText = "Select.City.Shenzhen" },
                    new AntdUI.SelectItem("杭州") { LocalizationText = "Select.City.Hangzhou" },
                    new AntdUI.SelectItem("成都") { LocalizationText = "Select.City.Chengdu" },
                    new AntdUI.SelectItem("重庆") { LocalizationText = "Select.City.Chongqing" },
                    new AntdUI.SelectItem("武汉") { LocalizationText = "Select.City.Wuhan" }
                });
            s5.Location = new Point(0, 30);
            s5.Name = "s5";
            s5.LocalizationPlaceholderText = "Select.ph.OpenMenu";
            s5.PlaceholderText = "打开菜单";
            s5.Placement = AntdUI.TAlignFrom.Top;
            s5.Size = new Size(180, 40);
            s5.TabIndex = 1;
            // 
            // label5
            // 
            label5.Dock = DockStyle.Top;
            label5.Font = new Font("Microsoft YaHei UI", 9F);
            label5.ForeColor = Color.FromArgb(166, 0, 0, 0);
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Padding = new Padding(0, 0, 0, 4);
            label5.Size = new Size(180, 24);
            label5.TabIndex = 0;
            label5.LocalizationText = "Select.Placement.T";
            label5.Text = "Top 上方";
            // 
            // box6
            // 
            box6.Controls.Add(s6);
            box6.Controls.Add(label6);
            box6.Location = new Point(400, 94);
            box6.Margin = new Padding(0, 0, 12, 12);
            box6.Name = "box6";
            box6.Size = new Size(180, 70);
            box6.TabIndex = 6;
            // 
            // s6
            // 
            s6.Dock = DockStyle.Bottom;
            s6.DropDownArrow = true;
            s6.Items.AddRange(new AntdUI.ISelectItem[] {
                    new AntdUI.SelectItem("北京") { LocalizationText = "Select.City.Beijing" },
                    new AntdUI.SelectItem("上海") { LocalizationText = "Select.City.Shanghai" },
                    new AntdUI.SelectItem("广州") { LocalizationText = "Select.City.Guangzhou" },
                    new AntdUI.SelectItem("深圳") { LocalizationText = "Select.City.Shenzhen" },
                    new AntdUI.SelectItem("杭州") { LocalizationText = "Select.City.Hangzhou" },
                    new AntdUI.SelectItem("成都") { LocalizationText = "Select.City.Chengdu" },
                    new AntdUI.SelectItem("重庆") { LocalizationText = "Select.City.Chongqing" },
                    new AntdUI.SelectItem("武汉") { LocalizationText = "Select.City.Wuhan" }
                });
            s6.Location = new Point(0, 30);
            s6.Name = "s6";
            s6.LocalizationPlaceholderText = "Select.ph.OpenMenu";
            s6.PlaceholderText = "打开菜单";
            s6.Placement = AntdUI.TAlignFrom.TR;
            s6.Size = new Size(180, 40);
            s6.TabIndex = 1;
            // 
            // label6
            // 
            label6.Dock = DockStyle.Top;
            label6.Font = new Font("Microsoft YaHei UI", 9F);
            label6.ForeColor = Color.FromArgb(166, 0, 0, 0);
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Padding = new Padding(0, 0, 0, 4);
            label6.Size = new Size(180, 24);
            label6.TabIndex = 0;
            label6.LocalizationText = "Select.Placement.TR";
            label6.Text = "TR 右上";
            // 
            // ModuleSelect06
            // 
            Controls.Add(panel1);
            Name = "ModuleSelect06";
            Size = new Size(633, 180);
            panel1.ResumeLayout(false);
            box1.ResumeLayout(false);
            box2.ResumeLayout(false);
            box3.ResumeLayout(false);
            box4.ResumeLayout(false);
            box5.ResumeLayout(false);
            box6.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel panel1;
        private System.Windows.Forms.Panel box1;
        private System.Windows.Forms.Panel box2;
        private System.Windows.Forms.Panel box3;
        private System.Windows.Forms.Panel box4;
        private System.Windows.Forms.Panel box5;
        private System.Windows.Forms.Panel box6;
        private AntdUI.Label label1;
        private AntdUI.Label label2;
        private AntdUI.Label label3;
        private AntdUI.Label label4;
        private AntdUI.Label label5;
        private AntdUI.Label label6;
        private AntdUI.Select s1;
        private AntdUI.Select s2;
        private AntdUI.Select s3;
        private AntdUI.Select s4;
        private AntdUI.Select s5;
        private AntdUI.Select s6;
    }
}
