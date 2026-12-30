// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2BarTickAlign : UserControl
    {

        public ModuleChartV2BarTickAlign(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            // 类目过多时自动隐藏重叠标签（AxisLabel.Interval = null），刻度与标签对齐
            var labels = new string[101];
            for (int i = 0; i < labels.Length; i++) labels[i] = i.ToString();
            option.XAxis.SetData(labels);
            option.XAxis.AxisTick.AlignWithLabel = true;
            option.XAxis.AxisLabel.Rotate = 45;
            var rnd = new Random(6);
            var s = new AntdUI.ChartSeries("销量", AntdUI.ChartSeriesType.Bar);
            for (int i = 0; i <= 100; i++) s.Add(rnd.Next(2, 60));
            s.BarWidth = 6;
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Axis Align with Tick");

            return option;
        }
    }
}
