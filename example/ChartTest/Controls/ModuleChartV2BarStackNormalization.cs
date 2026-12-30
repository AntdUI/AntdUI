// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2BarStackNormalization : UserControl
    {
        static readonly string[] DAYS = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        public ModuleChartV2BarStackNormalization(AntdUI.BaseForm _form)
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
            // 归一化：每个类目下各系列占比之和为 100%
            option.YAxis.Max = 100;
            option.YAxis.Name = "占比 (%)";
            string[] names = { "直接访问", "邮件营销", "联盟广告", "视频广告", "搜索引擎" };
            double[][] data = {
                new double[] { 320, 302, 301, 334, 390, 330, 320 }, new double[] { 120, 132, 101, 134, 90, 230, 210 },
                new double[] { 220, 182, 191, 234, 290, 330, 310 }, new double[] { 150, 212, 201, 154, 190, 330, 410 },
                new double[] { 862, 1018, 964, 1026, 1679, 1600, 1570 } };
            var sums = new double[DAYS.Length];
            foreach (var row in data) for (int i = 0; i < row.Length; i++) sums[i] += row[i];
            for (int i = 0; i < names.Length; i++)
            {
                var s = new AntdUI.ChartSeries(names[i], AntdUI.ChartSeriesType.Bar);
                for (int k = 0; k < data[i].Length; k++) s.Add(Math.Round(data[i][k] / sums[k] * 100, 1));
                s.Stack = "广告";
                s.Label.Show = true;
                option.Series.Add(s);
            }
            option.Legend = new AntdUI.ChartLegend();
            option.Title = new AntdUI.ChartTitle("Stacked Bar Normalization");

            return option;
        }
    }
}
