// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2PolarEndAngle : UserControl
    {
        static readonly string[] DAYS = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        public ModuleChartV2PolarEndAngle(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            // option = { tooltip: {}, angleAxis: [{ type: 'category', polarIndex: 0, startAngle: 90, endAngle: 0, data: ['S1','S2','S3'] },
            //   { type: 'category', polarIndex: 1, startAngle: -90, endAngle: -180, data: ['T1','T2','T3'] }],
            //   radiusAxis: [{ polarIndex: 0 }, { polarIndex: 1 }], polar: [{}, {}],
            //   series: [{ type: 'bar', polarIndex: 0, data: [1, 2, 3] }, { type: 'bar', polarIndex: 1, data: [1, 2, 3] }] }
            option.Polars.Add(new AntdUI.ChartPolar());
            option.Polars.Add(new AntdUI.ChartPolar());
            option.AngleAxes.Add(new AntdUI.ChartAngleAxis { StartAngle = 90, EndAngle = 0 });
            option.AngleAxes[0].Data.AddRange(new[] { "S1", "S2", "S3" });
            option.AngleAxes.Add(new AntdUI.ChartAngleAxis { StartAngle = -90, EndAngle = -180 });
            option.AngleAxes[1].Data.AddRange(new[] { "T1", "T2", "T3" });
            option.RadiusAxes.Add(new AntdUI.ChartRadiusAxis());
            option.RadiusAxes.Add(new AntdUI.ChartRadiusAxis());
            var s1 = new AntdUI.ChartSeries("S", AntdUI.ChartSeriesType.Bar) { PolarIndex = 0 };
            s1.SetData(1, 2, 3);
            var s2 = new AntdUI.ChartSeries("T", AntdUI.ChartSeriesType.Bar) { PolarIndex = 1 };
            s2.SetData(1, 2, 3);
            option.Series.Add(s1);
            option.Series.Add(s2);
            option.Title = new AntdUI.ChartTitle("Polar End Angle");

            return option;
        }
    }
}
