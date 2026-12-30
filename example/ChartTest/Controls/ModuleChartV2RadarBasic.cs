// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2RadarBasic : UserControl
    {

        public ModuleChartV2RadarBasic(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            option.Radar = new AntdUI.ChartRadar();
            option.Radar.Indicators.Add(new AntdUI.ChartRadar.Indicator("销售", 6500));
            option.Radar.Indicators.Add(new AntdUI.ChartRadar.Indicator("管理", 16000));
            option.Radar.Indicators.Add(new AntdUI.ChartRadar.Indicator("信息技术", 30000));
            option.Radar.Indicators.Add(new AntdUI.ChartRadar.Indicator("客服", 38000));
            option.Radar.Indicators.Add(new AntdUI.ChartRadar.Indicator("研发", 52000));
            option.Radar.Indicators.Add(new AntdUI.ChartRadar.Indicator("市场", 25000));
            option.Series.Add(new AntdUI.ChartSeries("预算 vs 开销", AntdUI.ChartSeriesType.Radar).SetData(4200, 3000, 20000, 35000, 50000, 19000));
            var s2 = new AntdUI.ChartSeries("实际开销", AntdUI.ChartSeriesType.Radar);
            s2.SetData(5000, 14000, 28000, 26000, 42000, 21000);
            s2.Color = Color.FromArgb(145, 204, 117);
            option.Series.Add(s2);
            option.Series[0].AreaStyle = new AntdUI.ChartAreaStyle(.3F, false);
            s2.AreaStyle = new AntdUI.ChartAreaStyle(.3F, false);
            option.Legend = new AntdUI.ChartLegend { Position = AntdUI.ChartLegendPosition.Top };
            option.Title = new AntdUI.ChartTitle("基础雷达图");

            return option;
        }
    }
}
