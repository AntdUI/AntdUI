// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2ScatterSimple : UserControl
    {

        public ModuleChartV2ScatterSimple(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            // option = { xAxis: {}, yAxis: {}, series: [{ symbolSize: 20, data: [[10.0, 8.04], ...], type: 'scatter' }] }
            option.XAxis.Type = AntdUI.ChartAxisType.Value;
            option.YAxis.Type = AntdUI.ChartAxisType.Value;
            double[,] pts = {
                { 10.0, 8.04 }, { 8.07, 6.95 }, { 13.0, 7.58 }, { 9.05, 8.81 }, { 11.0, 8.33 }, { 14.0, 7.66 }, { 13.4, 6.81 }, { 10.0, 6.33 },
                { 14.0, 8.96 }, { 12.5, 6.82 }, { 9.15, 7.2 }, { 11.5, 7.2 }, { 3.03, 4.23 }, { 12.2, 7.83 }, { 2.02, 4.47 }, { 1.05, 3.33 },
                { 4.05, 4.96 }, { 6.03, 7.24 }, { 12.0, 6.26 }, { 12.0, 8.84 }, { 9.0, 6.82 }, { 5.02, 5.68 } };
            var s = new AntdUI.ChartSeries(null, AntdUI.ChartSeriesType.Scatter);
            s.SymbolSize = 20;
            for (int i = 0; i < pts.GetLength(0); i++) s.AddXY(pts[i, 0], pts[i, 1]);
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Basic Scatter Chart");
            return option;
        }
    }
}
