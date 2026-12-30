// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2BarBackground : UserControl
    {
        static readonly string[] DAYS = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        public ModuleChartV2BarBackground(AntdUI.BaseForm _form)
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
            var s = new AntdUI.ChartSeries("销量", AntdUI.ChartSeriesType.Bar);
            s.SetData(120, 200, 150, 80, 70, 110, 130);
            s.ShowBackground = true;
            s.BackgroundStyle = new AntdUI.ChartItemStyle { Color = Color.FromArgb(51, 180, 180, 180) };
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Bar with Background");

            return option;
        }
    }
}
