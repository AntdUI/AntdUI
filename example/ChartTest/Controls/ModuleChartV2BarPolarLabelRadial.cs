// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2BarPolarLabelRadial : UserControl
    {
        static readonly string[] DAYS = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        public ModuleChartV2BarPolarLabelRadial(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            option.Polar = new AntdUI.ChartPolar();
            option.AngleAxis = new AntdUI.ChartAngleAxis();
            option.AngleAxis.Data.AddRange(DAYS);
            option.RadiusAxis = new AntdUI.ChartRadiusAxis { Max = 80 };
            var s = new AntdUI.ChartSeries("极坐标柱状图", AntdUI.ChartSeriesType.Bar);
            s.SetData(59, 23, 44, 66, 72, 68, 58);
            s.Label.Show = true;
            s.Label.Position = AntdUI.ChartLabelPosition.Radial;
            s.Label.Style = new AntdUI.ChartTextStyle(12, Color.FromArgb(84, 112, 198));
            s.Label.Formatter = (item, series) => item.Value.ToString();
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Radial Polar Bar Label Position");

            return option;
        }
    }
}
