using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSelect02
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
            combo1 = new System.Windows.Forms.Panel();
            button1 = new AntdUI.Button();
            s2 = new AntdUI.Select();
            combo2 = new System.Windows.Forms.Panel();
            button2 = new AntdUI.Button();
            s3 = new AntdUI.Select();
            s4 = new AntdUI.Select();
            panel1.SuspendLayout();
            combo1.SuspendLayout();
            combo2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(s1);
            panel1.Controls.Add(combo1);
            panel1.Controls.Add(combo2);
            panel1.Controls.Add(s4);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(16, 12, 16, 12);
            panel1.Size = new Size(598, 112);
            panel1.TabIndex = 0;
            // 
            // s1
            // 
            s1.AllowClear = true;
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
            s1.Location = new Point(16, 12);
            s1.Margin = new Padding(0, 0, 12, 12);
            s1.Name = "s1";
            s1.LocalizationPlaceholderText = "Select.ph.InputSearch";
            s1.PlaceholderText = "输入以搜索";
            s1.Size = new Size(220, 40);
            s1.TabIndex = 1;
            // 
            // combo1
            // 
            combo1.Controls.Add(button1);
            combo1.Controls.Add(s2);
            combo1.Location = new Point(248, 12);
            combo1.Margin = new Padding(0, 0, 12, 12);
            combo1.Name = "combo1";
            combo1.Size = new Size(280, 40);
            combo1.TabIndex = 2;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Right;
            button1.IconSvg = "SearchOutlined";
            button1.JoinMode = AntdUI.TJoinMode.Right;
            button1.Location = new Point(230, 0);
            button1.Name = "button1";
            button1.Size = new Size(50, 40);
            button1.TabIndex = 1;
            button1.Type = AntdUI.TTypeMini.Primary;
            // 
            // s2
            // 
            s2.AllowClear = true;
            s2.Dock = DockStyle.Left;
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
            s2.JoinMode = AntdUI.TJoinMode.Left;
            s2.Location = new Point(0, 0);
            s2.Margin = new Padding(0);
            s2.Name = "s2";
            s2.LocalizationPlaceholderText = "Select.ph.SearchCity";
            s2.PlaceholderText = "搜索城市";
            s2.Size = new Size(230, 40);
            s2.TabIndex = 0;
            // 
            // combo2
            // 
            combo2.Controls.Add(button2);
            combo2.Controls.Add(s3);
            combo2.Enabled = false;
            combo2.Location = new Point(16, 64);
            combo2.Margin = new Padding(0, 0, 12, 12);
            combo2.Name = "combo2";
            combo2.Size = new Size(280, 40);
            combo2.TabIndex = 3;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Right;
            button2.IconSvg = "SearchOutlined";
            button2.JoinMode = AntdUI.TJoinMode.Right;
            button2.Location = new Point(230, 0);
            button2.Name = "button2";
            button2.Size = new Size(50, 40);
            button2.TabIndex = 1;
            button2.Type = AntdUI.TTypeMini.Primary;
            // 
            // s3
            // 
            s3.Dock = DockStyle.Left;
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
            s3.JoinMode = AntdUI.TJoinMode.Left;
            s3.Location = new Point(0, 0);
            s3.Margin = new Padding(0);
            s3.Name = "s3";
            s3.LocalizationPlaceholderText = "Select.ph.Disabled";
            s3.PlaceholderText = "禁用状态";
            s3.SelectedIndex = 0;
            s3.SelectedValue = "北京";
            s3.Size = new Size(230, 40);
            s3.TabIndex = 0;
            s3.LocalizationText = "Select.City.Beijing";
            // 
            // s4
            // 
            s4.AllowClear = true;
            s4.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s4.List = true;
            s4.Location = new Point(308, 64);
            s4.Margin = new Padding(0, 0, 12, 12);
            s4.Name = "s4";
            s4.LocalizationPlaceholderText = "Select.ph.ListSearch";
            s4.PlaceholderText = "列表搜索";
            s4.Size = new Size(220, 40);
            s4.TabIndex = 4;
            // 
            // ModuleSelect02
            // 
            Controls.Add(panel1);
            Name = "ModuleSelect02";
            Size = new Size(598, 112);
            panel1.ResumeLayout(false);
            combo1.ResumeLayout(false);
            combo2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel panel1;
        private System.Windows.Forms.Panel combo1;
        private System.Windows.Forms.Panel combo2;
        private AntdUI.Select s1;
        private AntdUI.Select s2;
        private AntdUI.Select s3;
        private AntdUI.Select s4;
        private AntdUI.Button button1;
        private AntdUI.Button button2;
    }
}
