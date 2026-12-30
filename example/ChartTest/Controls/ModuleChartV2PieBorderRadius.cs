// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace ChartTest.Controls
{
    public partial class ModuleChartV2PieBorderRadius : UserControl
    {

        public ModuleChartV2PieBorderRadius(AntdUI.BaseForm _form)
        {
            InitializeComponent();
            chart.Option = BuildOption();
            // 点击数据项提示
            chart.PointClick += (s, e) => { if (e.Item != null) AntdUI.Message.success(_form, $"点击 {e.Series?.Name}: {e.Item.Name} = {e.Item.Value}"); };
        }

        static AntdUI.ChartOption BuildOption()
        {
            var option = new AntdUI.ChartOption();
            // option = { tooltip: { trigger: 'item' }, legend: { top: '5%', left: 'center' },
            //   series: [{ name: 'Access From', type: 'pie', radius: ['40%', '70%'], avoidLabelOverlap: false,
            //     itemStyle: { borderRadius: 10, borderColor: '#fff', borderWidth: 2 },
            //     label: { show: false, position: 'center' },
            //     emphasis: { label: { show: true, fontSize: 40, fontWeight: 'bold' } },
            //     labelLine: { show: false }, data: [...] }] }
            var s = new AntdUI.ChartSeries("Access From", AntdUI.ChartSeriesType.Pie);
            s.Radius = new float[] { .4F, .7F };
            s.AvoidLabelOverlap = false;
            s.ItemStyle.BorderRadius = 10;
            s.ItemStyle.BorderColor = Color.White;
            s.ItemStyle.BorderWidth = 2;
            s.Label.Show = false;
            s.Label.Position = AntdUI.ChartLabelPosition.Center;
            s.EmphasisLabel = new AntdUI.ChartLabel { Show = true, Position = AntdUI.ChartLabelPosition.Center };
            s.EmphasisLabel.Style.FontSize = 40;
            s.EmphasisLabel.Style.Bold = true;
            s.LabelLineShow = false;
            s.Add("Search Engine", 1048); s.Add("Direct", 735); s.Add("Email", 580); s.Add("Union Ads", 484); s.Add("Video Ads", 300);
            option.Series.Add(s);
            option.Tooltip.Trigger = AntdUI.ChartTrigger.Item;
            option.Legend = new AntdUI.ChartLegend { Top = "5%", Left = "center" };
            option.Title = new AntdUI.ChartTitle("Doughnut Chart with Rounded Corner");
            return option;
        }
    }
}
