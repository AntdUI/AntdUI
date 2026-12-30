// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2FunnelBasic : UserControl
    {

        public ModuleChartV2FunnelBasic(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            var s = new AntdUI.ChartSeries("漏斗图", AntdUI.ChartSeriesType.Funnel);
            s.Left = "10%";
            s.Width = "80%";
            s.FunnelGap = 2;
            s.Label.Show = true;
            s.Label.Position = AntdUI.ChartLabelPosition.Inside;
            s.Label.FormatterText = "{b}";
            s.Add("访问", 100); s.Add("咨询", 80); s.Add("订单", 60); s.Add("成单", 40); s.Add("复购", 20);
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Funnel Chart");
            return option;
        }
    }
}
