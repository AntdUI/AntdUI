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
    public partial class ModuleChartV2BarGradient : UserControl
    {
        static readonly string[] DAYS = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        public ModuleChartV2BarGradient(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
            chart.PointClick += chart_Click;
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            option.XAxis.SetData(DAYS);
            option.YAxis.Max = 400;
            option.DataZoom = new AntdUI.ChartDataZoom { Start = 0, End = 100, MinSpan = 20 };
            var s = new AntdUI.ChartSeries("销量", AntdUI.ChartSeriesType.Bar);
            s.SetData(120, 200, 150, 80, 70, 110, 130);
            s.BarWidth = 30;
            s.ItemStyle.ColorStops = new List<Color> { Color.FromArgb(131, 191, 246), Color.FromArgb(24, 141, 240) };
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Clickable Column Chart with Gradient");

            return option;
        }


        // 点击柱子缩放到该柱子所在区间
        void chart_Click(object sender, AntdUI.ChartHitEventArgs e)
        {
            if (e.ItemIndex >= 0 && chart.Option.DataZoom != null)
            {
                int n = chart.Option.XAxis.Data.Count;
                float span = chart.Option.DataZoom.MinSpan;
                float start = Math.Min(100 - span, e.ItemIndex / (float)Math.Max(1, n) * 100);
                chart.Option.DataZoom.Start = start;
                chart.Option.DataZoom.End = start + span;
            }
        }
    }
}
