// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2PiePadAngle : UserControl
    {

        public ModuleChartV2PiePadAngle(AntdUI.BaseForm _form)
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
            s.Radius = new float[] { .35F, .7F };
            s.PadAngle = 2;
            s.ItemStyle.BorderRadius = 6;
            s.Label.Show = true;
            s.LabelLineLength2 = 0;
            s.Label.Formatter = (item, series) => (item.Name ?? "") + "\n" + item.Value + " " + (item.Value.Value / 2272.0 * 100).ToString("0.##") + "%";
            s.Add("Direct", 335); s.Add("联盟广告", 310); s.Add("邮件营销", 274); s.Add("视频广告", 235); s.Add("搜索引擎", 1118);
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Pie with padAngle");

            return option;
        }
    }
}
