// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2MultipleYAxis : UserControl
    {
        static readonly string[] DAYS = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        public ModuleChartV2MultipleYAxis(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            option.XAxis.SetData(DAYS);
            var y1 = option.YAxis;
            y1.Name = "蒸发量";
            y1.NameTextStyle = new AntdUI.ChartTextStyle(12, Color.FromArgb(91, 112, 198));
            y1.AxisLabel.Color = Color.FromArgb(91, 112, 198);
            y1.AxisLine.Color = Color.FromArgb(91, 112, 198);
            y1.Min = 0;
            y1.Max = 250;
            var y2 = new AntdUI.ChartAxis(AntdUI.ChartAxisType.Value) { Name = "降水量", Position = AntdUI.ChartAxisPosition.Right };
            y2.NameTextStyle = new AntdUI.ChartTextStyle(12, Color.FromArgb(145, 204, 117));
            y2.AxisLabel.Color = Color.FromArgb(145, 204, 117);
            y2.AxisLine.Color = Color.FromArgb(145, 204, 117);
            y2.Min = 0;
            y2.Max = 250;
            option.YAxes.Add(y2);
            option.Series.Add(new AntdUI.ChartSeries("蒸发量", AntdUI.ChartSeriesType.Line).SetData(150, 230, 224, 218, 135, 147, 260));
            var s2 = new AntdUI.ChartSeries("降水量", AntdUI.ChartSeriesType.Line);
            s2.SetData(50, 130, 124, 118, 35, 47, 160);
            s2.YAxisIndex = 1;
            option.Series.Add(s2);
            option.Legend = new AntdUI.ChartLegend();
            option.Title = new AntdUI.ChartTitle("Multiple Y Axes");

            return option;
        }
    }
}
