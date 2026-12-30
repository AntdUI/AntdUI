// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2BubbleGradient : UserControl
    {

        public ModuleChartV2BubbleGradient(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            option.XAxis.Type = AntdUI.ChartAxisType.Value;
            option.YAxis.Type = AntdUI.ChartAxisType.Value;
            option.XAxis.Min = 0;
            option.XAxis.Max = 100;
            option.YAxis.Min = 0;
            option.YAxis.Max = 100;
            option.XAxis.SplitLine.Show = true;
            option.YAxis.SplitLine.Show = true;
            option.Tooltip.Trigger = AntdUI.ChartTrigger.Item;
            var s = new AntdUI.ChartSeries("气泡", AntdUI.ChartSeriesType.Scatter);
            s.SymbolSize = 20;
            s.ItemStyle.Radial = true;
            s.ItemStyle.ColorStops = new List<Color> { Color.FromArgb(251, 118, 123), Color.FromArgb(204, 46, 72) };
            s.ItemStyle.Opacity = .8F;
            s.ItemStyle.BorderColor = Color.FromArgb(204, 46, 72);
            s.ItemStyle.BorderWidth = 1;
            var rnd = new Random(5);
            for (int i = 0; i < 18; i++) s.AddXY(rnd.Next(5, 95), rnd.Next(5, 95), rnd.Next(12, 60));
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Bubble Chart");

            return option;
        }
    }
}
