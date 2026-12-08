using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSelect03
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
            combo1 = new System.Windows.Forms.Panel();
            s2 = new AntdUI.Select();
            s1 = new AntdUI.Select();
            combo2 = new System.Windows.Forms.Panel();
            button1 = new AntdUI.Button();
            s3 = new AntdUI.Select();
            combo3 = new System.Windows.Forms.Panel();
            s4 = new AntdUI.Select();
            input1 = new AntdUI.Input();
            panel1.SuspendLayout();
            combo1.SuspendLayout();
            combo2.SuspendLayout();
            combo3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(combo1);
            panel1.Controls.Add(combo2);
            panel1.Controls.Add(combo3);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(16, 12, 16, 12);
            panel1.Size = new Size(680, 112);
            panel1.TabIndex = 0;
            // 
            // combo1
            // 
            combo1.Controls.Add(s2);
            combo1.Controls.Add(s1);
            combo1.Location = new Point(16, 12);
            combo1.Margin = new Padding(0, 0, 12, 12);
            combo1.Name = "combo1";
            combo1.Size = new Size(300, 40);
            combo1.TabIndex = 1;
            // 
            // s2
            // 
            s2.Dock = DockStyle.Right;
            s2.Items.AddRange(new AntdUI.ISelectItem[] {
                    new AntdUI.SelectItem("广州") { LocalizationText = "Select.City.Guangzhou" },
                    new AntdUI.SelectItem("深圳") { LocalizationText = "Select.City.Shenzhen" },
                    new AntdUI.SelectItem("杭州") { LocalizationText = "Select.City.Hangzhou" },
                    new AntdUI.SelectItem("成都") { LocalizationText = "Select.City.Chengdu" }
                });
            s2.JoinMode = AntdUI.TJoinMode.Right;
            s2.Location = new Point(150, 0);
            s2.Margin = new Padding(0);
            s2.Name = "s2";
            s2.LocalizationPlaceholderText = "Select.ph.City";
            s2.PlaceholderText = "城市";
            s2.Size = new Size(150, 40);
            s2.TabIndex = 1;
            // 
            // s1
            // 
            s1.Dock = DockStyle.Left;
            s1.Items.AddRange(new AntdUI.ISelectItem[] {
                    new AntdUI.SelectItem("广东") { LocalizationText = "Select.Province.Guangdong" },
                    new AntdUI.SelectItem("浙江") { LocalizationText = "Select.Province.Zhejiang" },
                    new AntdUI.SelectItem("四川") { LocalizationText = "Select.Province.Sichuan" }
                });
            s1.JoinMode = AntdUI.TJoinMode.Left;
            s1.Location = new Point(0, 0);
            s1.Margin = new Padding(0);
            s1.Name = "s1";
            s1.LocalizationPlaceholderText = "Select.ph.Province";
            s1.PlaceholderText = "省 / 地区";
            s1.SelectedIndex = 0;
            s1.SelectedValue = "广东";
            s1.Size = new Size(150, 40);
            s1.TabIndex = 0;
            s1.LocalizationText = "Select.Province.Guangdong";
            // 
            // combo2
            // 
            combo2.Controls.Add(button1);
            combo2.Controls.Add(s3);
            combo2.Location = new Point(328, 12);
            combo2.Margin = new Padding(0, 0, 12, 12);
            combo2.Name = "combo2";
            combo2.Size = new Size(300, 40);
            combo2.TabIndex = 2;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Right;
            button1.IconSvg = "SearchOutlined";
            button1.JoinMode = AntdUI.TJoinMode.Right;
            button1.Location = new Point(250, 0);
            button1.Name = "button1";
            button1.Size = new Size(50, 40);
            button1.TabIndex = 1;
            button1.Type = AntdUI.TTypeMini.Primary;
            // 
            // s3
            // 
            s3.AllowClear = true;
            s3.Dock = DockStyle.Left;
            s3.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s3.JoinMode = AntdUI.TJoinMode.Left;
            s3.Location = new Point(0, 0);
            s3.Margin = new Padding(0);
            s3.Name = "s3";
            s3.LocalizationPlaceholderText = "Select.ph.SearchAfterSelect";
            s3.PlaceholderText = "选择后搜索";
            s3.Size = new Size(250, 40);
            s3.TabIndex = 0;
            // 
            // combo3
            // 
            combo3.Controls.Add(s4);
            combo3.Controls.Add(input1);
            combo3.Location = new Point(16, 64);
            combo3.Margin = new Padding(0, 0, 12, 12);
            combo3.Name = "combo3";
            combo3.Size = new Size(300, 40);
            combo3.TabIndex = 3;
            // 
            // s4
            // 
            s4.Dock = DockStyle.Right;
            s4.Items.AddRange(new object[] { "AND", "OR" });
            s4.JoinMode = AntdUI.TJoinMode.Right;
            s4.Location = new Point(190, 0);
            s4.Margin = new Padding(0);
            s4.Name = "s4";
            s4.SelectedIndex = 0;
            s4.SelectedValue = "AND";
            s4.Size = new Size(110, 40);
            s4.TabIndex = 1;
            // 
            // input1
            // 
            input1.Dock = DockStyle.Left;
            input1.JoinMode = AntdUI.TJoinMode.Left;
            input1.Location = new Point(0, 0);
            input1.Margin = new Padding(0);
            input1.Name = "input1";
            input1.LocalizationPlaceholderText = "Select.ph.Keyword";
            input1.PlaceholderText = "关键字";
            input1.Size = new Size(190, 40);
            input1.TabIndex = 0;
            // 
            // ModuleSelect03
            // 
            Controls.Add(panel1);
            Name = "ModuleSelect03";
            Size = new Size(680, 112);
            panel1.ResumeLayout(false);
            combo1.ResumeLayout(false);
            combo2.ResumeLayout(false);
            combo3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel panel1;
        private System.Windows.Forms.Panel combo1;
        private System.Windows.Forms.Panel combo2;
        private System.Windows.Forms.Panel combo3;
        private AntdUI.Select s1;
        private AntdUI.Select s2;
        private AntdUI.Select s3;
        private AntdUI.Select s4;
        private AntdUI.Input input1;
        private AntdUI.Button button1;
    }
}
