// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2AreaBasic : UserControl
    {
        static readonly string[] DAYS = new string[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

        public ModuleChartV2AreaBasic(AntdUI.BaseForm _form)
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
            var s = new AntdUI.ChartSeries("邮件营销", AntdUI.ChartSeriesType.Line).SetData(820, 932, 901, 934, 1290, 1330, 1320);
            s.AreaStyle = new AntdUI.ChartAreaStyle();
            option.Series.Add(s);
            option.Title = new AntdUI.ChartTitle("Basic Area Chart");

            return option;
        }
    }
}
