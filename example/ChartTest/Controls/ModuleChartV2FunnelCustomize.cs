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
    public partial class ModuleChartV2FunnelCustomize : UserControl
    {

        public ModuleChartV2FunnelCustomize(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            // option = { title: { text: 'Funnel' }, tooltip: { trigger: 'item', formatter: '{a} <br/>{b} : {c}%' },
            //   legend: { data: ['Show','Click','Visit','Inquiry','Order'] },
            //   series: [
            //     { name: 'Expected', type: 'funnel', left: '10%', width: '80%', label: { formatter: '{b}Expected' },
            //       labelLine: { show: false }, itemStyle: { opacity: 0.7 },
            //       emphasis: { label: { position: 'inside', formatter: '{b}Expected: {c}%' } },
            //       data: [{ value: 60, name: 'Visit' }, { value: 40, name: 'Inquiry' }, { value: 20, name: 'Order' }, { value: 80, name: 'Click' }, { value: 100, name: 'Show' }] },
            //     { name: 'Actual', type: 'funnel', left: '10%', width: '80%', maxSize: '80%',
            //       label: { position: 'inside', formatter: '{c}%', color: '#fff' },
            //       itemStyle: { opacity: 0.5, borderColor: '#fff', borderWidth: 2 },
            //       emphasis: { label: { position: 'inside', formatter: '{b}Actual: {c}%' } },
            //       data: [{ value: 30, name: 'Visit' }, ...], z: 100 } ] };
            var expected = new AntdUI.ChartSeries("Expected", AntdUI.ChartSeriesType.Funnel);
            expected.Left = "10%";
            expected.Width = "80%";
            expected.Label.Show = true;
            expected.Label.FormatterText = "{b}Expected";
            expected.LabelLineShow = false;
            expected.ItemStyle.Opacity = 0.7F;
            expected.EmphasisLabel = new AntdUI.ChartLabel { Show = true, Position = AntdUI.ChartLabelPosition.Inside, FormatterText = "{b}Expected: {c}%" };
            expected.Add("Visit", 60); expected.Add("Inquiry", 40); expected.Add("Order", 20); expected.Add("Click", 80); expected.Add("Show", 100);

            var actual = new AntdUI.ChartSeries("Actual", AntdUI.ChartSeriesType.Funnel);
            actual.Left = "10%";
            actual.Width = "80%";
            actual.FunnelMaxSize = .8F;
            actual.Label.Show = true;
            actual.Label.Position = AntdUI.ChartLabelPosition.Inside;
            actual.Label.FormatterText = "{c}%";
            actual.Label.Style.Color = Color.White;
            actual.ItemStyle.Opacity = 0.5F;
            actual.ItemStyle.BorderColor = Color.White;
            actual.ItemStyle.BorderWidth = 2;
            actual.EmphasisLabel = new AntdUI.ChartLabel { Show = true, Position = AntdUI.ChartLabelPosition.Inside, FormatterText = "{b}Actual: {c}%" };
            actual.Z = 100;
            actual.Add("Visit", 30); actual.Add("Inquiry", 10); actual.Add("Order", 5); actual.Add("Click", 50); actual.Add("Show", 80);

            option.Series.Add(expected);
            option.Series.Add(actual);
            option.Tooltip.Trigger = AntdUI.ChartTrigger.Item;
            option.Tooltip.FormatterText = "{a} <br/>{b} : {c}%";
            option.Legend = new AntdUI.ChartLegend { Data = new List<string> { "Show", "Click", "Visit", "Inquiry", "Order" } };
            option.Title = new AntdUI.ChartTitle("Customized Funnel");
            return option;
        }
    }
}
