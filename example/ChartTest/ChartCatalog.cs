// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using ChartTest.Controls;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ChartTest
{
    /// <summary>
    /// 图表示例目录项
    /// </summary>
    public sealed class ChartExample
    {
        public string Name { get; }
        public string Title { get; }
        public Func<AntdUI.BaseForm, Control> Create { get; }

        public ChartExample(string name, string title, Func<AntdUI.BaseForm, Control> create)
        {
            Name = name;
            Title = title;
            Create = create;
        }
    }

    /// <summary>
    /// 图表示例分组
    /// </summary>
    public sealed class ChartGroup
    {
        public string Name { get; }
        public List<ChartExample> Examples { get; }

        public ChartGroup(string name, params ChartExample[] examples)
        {
            Name = name;
            Examples = new List<ChartExample>(examples);
        }
    }

    /// <summary>
    /// ChartV2 示例目录（ECharts 风格图表）
    /// </summary>
    public static class ChartCatalog
    {
        static ChartExample Item(string group, string name, Func<AntdUI.BaseForm, Control> create)
            => new ChartExample(name, group + " · " + name, create);

        public static List<ChartGroup> Groups()
        {
            var list = new List<ChartGroup>();

            list.Add(new ChartGroup("折线图",
                Item("折线图", "基础折线图", f => new ModuleChartV2LineBasic(f)),
                Item("折线图", "基础平滑折线图", f => new ModuleChartV2LineSmooth(f)),
                Item("折线图", "基础面积图", f => new ModuleChartV2AreaBasic(f)),
                Item("折线图", "堆叠折线图", f => new ModuleChartV2LineStack(f)),
                Item("折线图", "堆叠面积图", f => new ModuleChartV2AreaStack(f)),
                Item("折线图", "渐变堆叠面积图", f => new ModuleChartV2AreaStackGradient(f))
            ));

            list.Add(new ChartGroup("柱状图",
                Item("柱状图", "基础柱状图", f => new ModuleChartV2BarBasic(f)),
                Item("柱状图", "坐标轴刻度与标签对齐", f => new ModuleChartV2BarTickAlign(f)),
                Item("柱状图", "带背景色的柱状图", f => new ModuleChartV2BarBackground(f)),
                Item("柱状图", "自定义单个柱子颜色", f => new ModuleChartV2BarDataColor(f)),
                Item("柱状图", "极坐标柱状图标签（径向）", f => new ModuleChartV2BarPolarLabelRadial(f)),
                Item("柱状图", "极坐标柱状图标签（切向）", f => new ModuleChartV2BarPolarLabelTangential(f)),
                Item("柱状图", "极坐标系 endAngle", f => new ModuleChartV2PolarEndAngle(f)),
                Item("柱状图", "特性示例：渐变色 点击缩放", f => new ModuleChartV2BarGradient(f)),
                Item("柱状图", "柱状图标签旋转", f => new ModuleChartV2BarLabelRotation(f)),
                Item("柱状图", "堆叠柱状图", f => new ModuleChartV2BarStack(f)),
                Item("柱状图", "带圆角的堆积柱状图", f => new ModuleChartV2BarStackBorderRadius(f)),
                Item("柱状图", "堆叠柱状图的归一化", f => new ModuleChartV2BarStackNormalization(f)),
                Item("柱状图", "堆叠柱状图的归一化和变化", f => new ModuleChartV2BarStackNormalizationVariation(f)),
                Item("柱状图", "多 Y 轴示例", f => new ModuleChartV2MultipleYAxis(f))
            ));

            list.Add(new ChartGroup("饼图",
                Item("饼图", "圆角环形图", f => new ModuleChartV2PieBorderRadius(f)),
                Item("饼图", "环形图", f => new ModuleChartV2PieDoughnut(f)),
                Item("饼图", "基础饼图", f => new ModuleChartV2PieBasic(f)),
                Item("饼图", "饼图扇区间隙", f => new ModuleChartV2PiePadAngle(f)),
                Item("饼图", "南丁格尔玫瑰图", f => new ModuleChartV2PieRoseType(f)),
                Item("饼图", "可滚动的图例", f => new ModuleChartV2PieLegend(f)),
                Item("饼图", "富文本标签", f => new ModuleChartV2PieRichText(f))
            ));

            list.Add(new ChartGroup("散点图",
                Item("散点图", "基础散点图", f => new ModuleChartV2ScatterSimple(f)),
                Item("散点图", "气泡图", f => new ModuleChartV2BubbleGradient(f))
            ));

            list.Add(new ChartGroup("雷达图",
                Item("雷达图", "雷达图", f => new ModuleChartV2RadarBasic(f))
            ));

            list.Add(new ChartGroup("漏斗图",
                Item("漏斗图", "漏斗图", f => new ModuleChartV2FunnelBasic(f)),
                Item("漏斗图", "自定义漏斗图", f => new ModuleChartV2FunnelCustomize(f))
            ));

            return list;
        }
    }
}
