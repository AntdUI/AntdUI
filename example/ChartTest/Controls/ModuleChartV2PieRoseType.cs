// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2PieRoseType : UserControl
    {

        public ModuleChartV2PieRoseType(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            // option = { legend: { top: 'bottom' }, series: [{ name: 'Nightingale Chart', type: 'pie', radius: [50, 250],
            //   center: ['50%', '50%'], roseType: 'area', itemStyle: { borderRadius: 8 }, data: [{ value: 40, name: 'rose 1' }, ...] }] }
            var s = new AntdUI.ChartSeries("Nightingale Chart", AntdUI.ChartSeriesType.Pie);
            // 大于 1 的半径按像素计算（官方示例为 [50, 250]，此处按示例窗口高度缩小）
            s.Radius = new float[] { 40F, 180F };
            s.RoseType = AntdUI.ChartRoseType.Area;
            s.ItemStyle.BorderRadius = 8;
            s.Label.Show = true;
            s.Label.Formatter = (item, series) => item.Name;
            string[] names = { "rose 1", "rose 2", "rose 3", "rose 4", "rose 5", "rose 6", "rose 7", "rose 8" };
            double[] values = { 40, 38, 32, 30, 28, 26, 22, 18 };
            for (int i = 0; i < names.Length; i++) s.Add(names[i], values[i]);
            option.Series.Add(s);
            option.Legend = new AntdUI.ChartLegend { Top = "bottom" };
            option.Title = new AntdUI.ChartTitle("Nightingale Chart");

            return option;
        }
    }
}
