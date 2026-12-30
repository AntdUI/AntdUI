// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2AreaStack : UserControl
    {
        static readonly string[] DAYS = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        public ModuleChartV2AreaStack(AntdUI.BaseForm _form)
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
            option.XAxis.BoundaryGap = false;
            string[] names = { "邮件营销", "联盟广告", "视频广告", "直接访问", "搜索引擎" };
            double[][] data = {
                new double[] { 120, 132, 101, 134, 90, 230, 210 }, new double[] { 220, 182, 191, 234, 290, 330, 310 },
                new double[] { 150, 232, 201, 154, 190, 330, 410 }, new double[] { 320, 332, 301, 334, 390, 330, 320 },
                new double[] { 820, 932, 901, 934, 1290, 1330, 1320 } };
            for (int i = 0; i < names.Length; i++)
            {
                var s = new AntdUI.ChartSeries(names[i], AntdUI.ChartSeriesType.Line);
                foreach (var v in data[i]) s.Add(v);
                s.Stack = "总量";
                s.Smooth = true;
                s.AreaStyle = new AntdUI.ChartAreaStyle(.6F);
                option.Series.Add(s);
            }
            option.Legend = new AntdUI.ChartLegend();
            option.Title = new AntdUI.ChartTitle("Stacked Area Chart");

            return option;
        }
    }
}
