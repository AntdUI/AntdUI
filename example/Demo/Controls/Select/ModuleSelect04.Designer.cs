using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSelect04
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
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(16, 12, 16, 12);
            panel1.Size = new Size(659, 119);
            panel1.TabIndex = 0;
            // 
            // s1
            // 
            s1.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s1.Location = new Point(16, 12);
            s1.Margin = new Padding(0, 0, 12, 12);
            s1.Name = "s1";
            s1.LocalizationPlaceholderText = "Select.ph.PrefixIcon";
            s1.PlaceholderText = "前缀图标";
            s1.PrefixSvg = "UserOutlined";
            s1.Size = new Size(190, 40);
            s1.TabIndex = 1;
            // 
            // s2
            // 
            s2.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s2.Location = new Point(218, 12);
            s2.Margin = new Padding(0, 0, 12, 12);
            s2.Name = "s2";
            s2.LocalizationPlaceholderText = "Select.ph.SuffixIcon";
            s2.PlaceholderText = "后缀图标";
            s2.Size = new Size(190, 40);
            s2.SuffixSvg = "SearchOutlined";
            s2.TabIndex = 2;
            // 
            // s3
            // 
            s3.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s3.Location = new Point(420, 12);
            s3.Margin = new Padding(0, 0, 12, 12);
            s3.Name = "s3";
            s3.LocalizationPlaceholderText = "Select.ph.AffixText";
            s3.PlaceholderText = "前后缀文本";
            s3.LocalizationPrefixText = "Select.Affix.Name";
            s3.PrefixText = "姓名";
            s3.Size = new Size(190, 40);
            s3.LocalizationSuffixText = "Select.Affix.Person";
            s3.SuffixText = "人";
            s3.TabIndex = 3;
            // 
            // s4
            // 
            s4.AllowClear = true;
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
            s4.Location = new Point(16, 64);
            s4.Margin = new Padding(0, 0, 12, 12);
            s4.Name = "s4";
            s4.LocalizationPlaceholderText = "Select.ph.IconText";
            s4.PlaceholderText = "图标 + 文本";
            s4.PrefixSvg = "EnvironmentOutlined";
            s4.Size = new Size(190, 40);
            s4.LocalizationSuffixText = "Select.ph.City";
            s4.SuffixText = "城市";
            s4.TabIndex = 4;
            // 
            // s5
            // 
            s5.Items.AddRange(new object[] { "Lucy", "Tom", "AduSkin", "WangLi", "HUAWEI", "XIAOMI" });
            s5.Location = new Point(218, 64);
            s5.Margin = new Padding(0, 0, 12, 12);
            s5.Name = "s5";
            s5.LocalizationPlaceholderText = "Select.ph.ColorPrefix";
            s5.PlaceholderText = "着色前缀";
            s5.PrefixFore = Color.FromArgb(22, 119, 255);
            s5.LocalizationPrefixText = "Select.Affix.Status";
            s5.PrefixText = "状态";
            s5.Size = new Size(190, 40);
            s5.TabIndex = 5;
            // 
            // ModuleSelect04
            // 
            Controls.Add(panel1);
            Name = "ModuleSelect04";
            Size = new Size(659, 119);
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
    }
}
