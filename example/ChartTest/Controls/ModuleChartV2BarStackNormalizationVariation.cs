// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2BarStackNormalizationVariation : UserControl
    {

        public ModuleChartV2BarStackNormalizationVariation(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            option.XAxis.SetData("全部", "周一", "周二", "周三", "周四", "周五", "周六", "周日");
            option.YAxis.Max = 100;
            string[] names = { "直接访问", "邮件营销", "联盟广告", "视频广告", "搜索引擎" };
            double[][] data = {
                new double[] { 0, 30, 31, 28, 32, 28, 28, 32 }, new double[] { 0, 12, 13, 10, 13, 9, 23, 21 },
                new double[] { 0, 22, 18, 19, 23, 29, 33, 31 }, new double[] { 0, 15, 23, 20, 15, 19, 33, 41 },
                new double[] { 0, 86, 102, 96, 103, 167, 160, 157 } };
            for (int i = 0; i < names.Length; i++)
            {
                var s = new AntdUI.ChartSeries(names[i], AntdUI.ChartSeriesType.Bar);
                foreach (var v in data[i]) s.Add(v);
                s.Stack = "广告";
                s.Label.Show = true;
                option.Series.Add(s);
            }
            // 第一类目显示汇总柱
            var all = new AntdUI.ChartSeries("全部", AntdUI.ChartSeriesType.Bar);
            all.SetData(100, null, null, null, null, null, null, null);
            all.ItemStyle.Color = Color.FromArgb(145, 204, 117);
            all.Stack = "汇总";
            option.Series.Insert(0, all);
            option.Legend = new AntdUI.ChartLegend();
            option.Title = new AntdUI.ChartTitle("Stacked Bar Normalization and Variation");

            return option;
        }
    }
}
