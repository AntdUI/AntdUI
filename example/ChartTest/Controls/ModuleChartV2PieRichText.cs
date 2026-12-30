// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2PieRichText : UserControl
    {

        public ModuleChartV2PieRichText(AntdUI.BaseForm _form)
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
            s.Radius = new float[] { .4F, .7F };
            s.Label.Show = true;
            s.Label.Rich = new Dictionary<string, AntdUI.ChartTextStyle> {
                { "a", new AntdUI.ChartTextStyle(16, null, true) { LineHeight = 33 } },
                { "b", new AntdUI.ChartTextStyle(12) },
                { "per", new AntdUI.ChartTextStyle(12, Color.FromArgb(255, 255, 255), true) { LineHeight = 1 } }
            };
            s.Label.Formatter = (item, series) => "{a|" + item.Name + "}\n{b|" + item.Value + "}  {per|" + (item.Value.Value / 2272.0 * 100).ToString("0.##") + "%}";
            s.Add("直达", 335); s.Add("邮件营销", 310); s.Add("联盟广告", 234); s.Add("视频广告", 135); s.Add("搜索引擎", 1548);
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Pie Special Label");

            return option;
        }
    }
}
