// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Globalization;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleSplitter02 : UserControl
    {
        AntdUI.BaseForm form;

        public ModuleSplitter02(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
        }

        private void splitter_Resizing(object sender, AntdUI.SplitterResizeEventArgs e)
        {
            splitterPanel1.PanelSize = Pct(e.Percents, 0);
            splitterPanel2.PanelSize = Pct(e.Percents, 1);
        }

        static string Pct(float[] percents, int index)
        {
            if (index < 0 || index >= percents.Length) return "0%";
            return (percents[index] * 100F).ToString("0.##", CultureInfo.InvariantCulture) + "%";
        }

        private void switch1_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            splitterPanel1.Resizable = e.Value;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            splitterPanel1.PanelSize = "50%";
            splitterPanel2.PanelSize = "50%";
        }
    }
}
