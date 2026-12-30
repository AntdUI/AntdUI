// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2BarLabelRotation : UserControl
    {

        public ModuleChartV2BarLabelRotation(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            string[] cats = new string[] { "Java", "C#", "Python", "JavaScript", "Go", "Rust", "TypeScript", "Kotlin", "Swift", "PHP", "Ruby", "Scala" };
            option.XAxis.SetData(cats);
            option.XAxis.AxisLabel.Rotate = 45;
            option.YAxis.AxisLabel.Rotate = 0;
            double[] values = { 167, 126, 98, 120, 90, 60, 75, 48, 36, 52, 28, 22 };
            var s = new AntdUI.ChartSeries("语言热度", AntdUI.ChartSeriesType.Bar);
            foreach (var v in values) s.Add(v);
            s.Label.Show = true;
            s.Label.Position = AntdUI.ChartLabelPosition.Top;
            s.Label.Rotate = 45;
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Bar Label Rotation");

            return option;
        }
    }
}
