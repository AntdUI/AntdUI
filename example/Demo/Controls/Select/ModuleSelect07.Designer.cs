using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSelect07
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
            list = new AntdUI.Select();
            cascade = new AntdUI.Select();
            styled = new AntdUI.Select();
            max = new AntdUI.Select();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(list);
            panel1.Controls.Add(cascade);
            panel1.Controls.Add(styled);
            panel1.Controls.Add(max);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(16, 12, 16, 12);
            panel1.Size = new Size(659, 120);
            panel1.TabIndex = 0;
            // 
            // list
            // 
            list.DropDownArrow = true;
            list.Items.AddRange(new AntdUI.ISelectItem[] {
                new AntdUI.SelectItem("Lucy"),
                new AntdUI.SelectItem("Tom"),
                new AntdUI.SelectItem("AduSkin"),
                new AntdUI.DividerSelectItem(),
                new AntdUI.SelectItem("WangLi"),
                new AntdUI.SelectItem("HUAWEI")
            });
            list.List = true;
            list.ListAutoWidth = true;
            list.LocalizationPlaceholderText = "Select.ph.ListAutoWidth";
            list.Location = new Point(16, 12);
            list.Margin = new Padding(0, 0, 12, 12);
            list.Name = "list";
            list.PlaceholderText = "列表 / 自动宽度 / 右上弹出";
            list.Placement = AntdUI.TAlignFrom.TR;
            list.Size = new Size(220, 40);
            list.TabIndex = 1;
            // 
            // cascade
            // 
            cascade.LocalizationPlaceholderText = "Select.ph.Cascade";
            cascade.Location = new Point(248, 12);
            cascade.Margin = new Padding(0, 0, 12, 12);
            cascade.Name = "cascade";
            cascade.PlaceholderText = "级联菜单";
            cascade.Size = new Size(180, 40);
            cascade.TabIndex = 2;
            // 
            // styled
            // 
            styled.DropDownArrow = true;
            styled.LocalizationPlaceholderText = "Select.ph.IconOnline";
            styled.Location = new Point(440, 12);
            styled.Margin = new Padding(0, 0, 12, 12);
            styled.Name = "styled";
            styled.PlaceholderText = "图标 / 在线状态";
            styled.Size = new Size(180, 40);
            styled.TabIndex = 3;
            // 
            // max
            // 
            max.DropDownArrow = true;
            max.DropDownRadius = 8;
            max.Items.AddRange(new AntdUI.ISelectItem[] {
                    new AntdUI.SelectItem("北京") { LocalizationText = "Select.City.Beijing" },
                    new AntdUI.SelectItem("上海") { LocalizationText = "Select.City.Shanghai" },
                    new AntdUI.SelectItem("广州") { LocalizationText = "Select.City.Guangzhou" },
                    new AntdUI.SelectItem("深圳") { LocalizationText = "Select.City.Shenzhen" },
                    new AntdUI.SelectItem("杭州") { LocalizationText = "Select.City.Hangzhou" },
                    new AntdUI.SelectItem("成都") { LocalizationText = "Select.City.Chengdu" },
                    new AntdUI.SelectItem("重庆") { LocalizationText = "Select.City.Chongqing" },
                    new AntdUI.SelectItem("武汉") { LocalizationText = "Select.City.Wuhan" }
                });
            max.LocalizationPlaceholderText = "Select.ph.Max3Radius";
            max.Location = new Point(16, 64);
            max.Margin = new Padding(0, 0, 12, 12);
            max.MaxCount = 3;
            max.Name = "max";
            max.PlaceholderText = "最多 3 项 / 圆角";
            max.Size = new Size(180, 40);
            max.TabIndex = 4;
            // 
            // ModuleSelect07
            // 
            Controls.Add(panel1);
            Name = "ModuleSelect07";
            Size = new Size(659, 120);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel panel1;
        private AntdUI.Select list;
        private AntdUI.Select cascade;
        private AntdUI.Select styled;
        private AntdUI.Select max;
    }
}
