// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;

namespace ChartTest
{
    /// <summary>
    /// ChartV2 示例入口：按图表类型分组，点击按钮弹出对应示例窗口
    /// </summary> 
    public sealed partial class MainForm : AntdUI.Window
    {
        public MainForm()
        {
            InitializeComponent();

            int total = 0;
            foreach (var group in ChartCatalog.Groups())
            {
                total += group.Examples.Count;
                int h = 84;
                if (group.Examples.Count > 6) h = 130;
                var card = new AntdUI.Panel
                {
                    Radius = 8,
                    Dock = System.Windows.Forms.DockStyle.Top,
                    BorderWidth = 1,
                    Size = new Size(0, h),
                    Padding = new System.Windows.Forms.Padding(8),
                    InnerPadding = new System.Windows.Forms.Padding(4),
                };
                var panel = new AntdUI.In.FlowLayoutPanel
                {
                    Dock = System.Windows.Forms.DockStyle.Fill,
                    AutoScroll = true
                };
                card.Controls.Add(panel);
                card.Controls.Add(new AntdUI.PageHeader
                {
                    Dock = System.Windows.Forms.DockStyle.Top,
                    Text = group.Name,
                    SubText = group.Examples.Count + " 个示例",
                    Size = new Size(0, 24)
                });

                foreach (var example in group.Examples)
                {
                    var button = new AntdUI.Button
                    {
                        Text = example.Name,
                        BorderWidth = 1,
                        AutoSize = true
                    };
                    button.Click += (s, e) => new ExampleForm(example).Show(this);
                    panel.Controls.Add(button);
                }
                scroll.Controls.Add(card);
                card.BringToFront();
            }
            pageHeader.SubText = string.Format("共 {0} 个示例 · 按图表类型分组，点击按钮弹出对应示例窗口", total);
        }
    }
}