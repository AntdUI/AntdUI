// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2PieLegend : UserControl
    {

        public ModuleChartV2PieLegend(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            var s = new AntdUI.ChartSeries("访问来源", AntdUI.ChartSeriesType.Pie);
            s.Radius = new float[] { 0F, .65F };
            s.Label.Show = false;
            string[] names = { "江西省", "浙江省", "江苏省", "四川省", "湖北省", "湖南省", "河南省", "河北省", "山东省", "山西省", "陕西省", "安徽省", "福建省", "广东省", "广西壮族自治区", "海南省", "贵州省", "云南省", "北京市", "上海市", "天津市", "重庆市" };
            double[] values = { 820, 932, 901, 934, 1290, 1330, 1520, 1200, 980, 860, 760, 700, 650, 1500, 480, 220, 390, 410, 880, 900, 360, 420 };
            for (int i = 0; i < names.Length; i++) s.Add(names[i], values[i]);
            option.Series.Add(s);
            option.Legend = new AntdUI.ChartLegend { Type = AntdUI.ChartLegendType.Scroll, Position = AntdUI.ChartLegendPosition.Top };
            option.Title = new AntdUI.ChartTitle("Pie with Scrollable Legend");

            return option;
        }
    }
}
