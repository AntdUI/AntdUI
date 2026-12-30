// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace ChartTest
{
    /// <summary>
    /// 单个图表示例窗口
    /// </summary>
    public sealed partial class ExampleForm : AntdUI.Window
    {
        public ExampleForm(ChartExample example)
        {
            InitializeComponent();
            pageHeader.Text = example.Title;
            Text = example.Title;

            var content = example.Create(this);
            content.Dock = DockStyle.Fill;
            Controls.Add(content);
        }
    }
}
