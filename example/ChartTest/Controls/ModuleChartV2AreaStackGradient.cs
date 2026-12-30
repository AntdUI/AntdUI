// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2AreaStackGradient : UserControl
    {

        public ModuleChartV2AreaStackGradient(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            option.XAxis.SetData("周一", "周二", "周三", "周四", "周五", "周六", "周日");
            option.XAxis.BoundaryGap = false;
            option.Tooltip.Trigger = AntdUI.ChartTrigger.Axis;
            option.Tooltip.PointerType = AntdUI.ChartAxisPointerType.Shadow;
            option.Legend = new AntdUI.ChartLegend();
            Color[] colors = { Color.FromArgb(128, 255, 165), Color.FromArgb(0, 221, 255), Color.FromArgb(55, 162, 255), Color.FromArgb(255, 0, 135) };
            double[][] data = {
                new double[] { 140, 232, 101, 264, 90, 340, 250 }, new double[] { 120, 282, 111, 234, 280, 340, 310 },
                new double[] { 320, 132, 201, 134, 190, 230, 410 }, new double[] { 220, 182, 391, 234, 290, 330, 310 } };
            for (int i = 0; i < 4; i++)
            {
                var s = new AntdUI.ChartSeries("Line " + (i + 1), AntdUI.ChartSeriesType.Line);
                foreach (var v in data[i]) s.Add(v);
                s.Stack = "总量";
                s.Color = colors[i];
                s.LineStyle.Width = 0;
                s.ShowSymbol = false;
                s.Smooth = true;
                s.AreaStyle = new AntdUI.ChartAreaStyle(1F, true);
                s.ItemStyle.Color = colors[i];
                option.Series.Add(s);
            }
            option.YAxis.AxisLabel.Color = Color.FromArgb(128, 128, 128);
            option.Title = new AntdUI.ChartTitle("Gradient Stacked Area Chart");

            return option;
        }
    }
}
