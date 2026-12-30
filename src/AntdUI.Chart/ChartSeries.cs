// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Drawing;

namespace AntdUI
{
    /// <summary>
    /// 系列（对应 ECharts series）
    /// </summary>
    public class ChartSeries : ChartModel
    {
        #region 基础

        string? name;
        /// <summary>
        /// 名称
        /// </summary>
        public string? Name { get => name; set => Set(ref name, value); }

        ChartSeriesType type = ChartSeriesType.Line;
        /// <summary>
        /// 类型
        /// </summary>
        public ChartSeriesType Type { get => type; set => Set(ref type, value); }

        bool selected = true;
        /// <summary>
        /// 是否显示（图例点击切换）
        /// </summary>
        public bool Selected { get => selected; set => SetNoAnim(ref selected, value); }

        int yAxisIndex;
        /// <summary>
        /// 使用的 Y 轴索引
        /// </summary>
        public int YAxisIndex { get => yAxisIndex; set => Set(ref yAxisIndex, value); }

        string? stack;
        /// <summary>
        /// 堆叠组（相同名称堆叠）
        /// </summary>
        public string? Stack { get => stack; set => Set(ref stack, value); }

        #endregion

        #region 数据

        ChartCollection<ChartDataItem> data = new ChartCollection<ChartDataItem>();
        /// <summary>
        /// 数据
        /// </summary>
        public ChartCollection<ChartDataItem> Data { get => data; set { data = value ?? new ChartCollection<ChartDataItem>(); if (Owner != null) data.Attach(Owner, this); Owner?.ChartChanged(); } }

        /// <summary>
        /// 设置数据
        /// </summary>
        public ChartSeries SetData(params double?[] values)
        {
            data.Clear();
            foreach (var v in values) data.Add(new ChartDataItem(v));
            return this;
        }

        /// <summary>
        /// 添加数据
        /// </summary>
        public ChartSeries Add(double? value, string? name = null)
        {
            data.Add(new ChartDataItem(value, name));
            return this;
        }

        /// <summary>
        /// 添加二维数据（散点/气泡）
        /// </summary>
        public ChartSeries AddXY(double x, double y, double? size = null, string? name = null)
        {
            data.Add(new ChartDataItem(y, name) { X = x, Size = size });
            return this;
        }

        /// <summary>
        /// 添加带名称的数据（饼图/漏斗）
        /// </summary>
        public ChartSeries Add(string name, double value) => Add(value, name);

        #endregion

        #region 样式

        Color? color;
        /// <summary>
        /// 颜色（快捷设置 ItemStyle.Color）
        /// </summary>
        public Color? Color { get => color; set => Set(ref color, value); }

        ChartItemStyle itemStyle = new ChartItemStyle();
        /// <summary>
        /// 图形样式
        /// </summary>
        public ChartItemStyle ItemStyle { get => itemStyle; set { itemStyle = value ?? new ChartItemStyle(); Owner?.ChartChanged(); } }

        ChartLineStyle lineStyle = new ChartLineStyle();
        /// <summary>
        /// 线样式
        /// </summary>
        public ChartLineStyle LineStyle { get => lineStyle; set { lineStyle = value ?? new ChartLineStyle(); Owner?.ChartChanged(); } }

        ChartLabel label = new ChartLabel();
        /// <summary>
        /// 标签
        /// </summary>
        public ChartLabel Label { get => label; set { label = value ?? new ChartLabel(); Owner?.ChartChanged(); } }

        bool smooth;
        /// <summary>
        /// 平滑曲线
        /// </summary>
        public bool Smooth { get => smooth; set => Set(ref smooth, value); }

        ChartStep step = ChartStep.None;
        /// <summary>
        /// 阶梯
        /// </summary>
        public ChartStep Step { get => step; set => Set(ref step, value); }

        bool connectNulls;
        /// <summary>
        /// 连接空数据
        /// </summary>
        public bool ConnectNulls { get => connectNulls; set => Set(ref connectNulls, value); }

        bool showSymbol = true;
        /// <summary>
        /// 是否显示标记
        /// </summary>
        public bool ShowSymbol { get => showSymbol; set => Set(ref showSymbol, value); }

        ChartSymbol symbol = ChartSymbol.Circle;
        /// <summary>
        /// 标记形状
        /// </summary>
        public ChartSymbol Symbol { get => symbol; set => Set(ref symbol, value); }

        double symbolSize = 8;
        /// <summary>
        /// 标记大小（直径像素）
        /// </summary>
        public double SymbolSize { get => symbolSize; set => Set(ref symbolSize, value); }

        bool sampling = true;
        /// <summary>
        /// 超多点时自动降采样（按像素列取极值）
        /// </summary>
        public bool Sampling { get => sampling; set => Set(ref sampling, value); }

        ChartAreaStyle? areaStyle;
        /// <summary>
        /// 面积样式（设置后显示面积）
        /// </summary>
        public ChartAreaStyle? AreaStyle { get => areaStyle; set => Set(ref areaStyle, value); }

        #endregion

        #region 柱状图

        float? barWidth;
        /// <summary>
        /// 柱宽（像素，null 自动）
        /// </summary>
        public float? BarWidth { get => barWidth; set => Set(ref barWidth, value); }

        float barGap = .3F;
        /// <summary>
        /// 不同系列柱间距离比例（0~1）
        /// </summary>
        public float BarGap { get => barGap; set => Set(ref barGap, value); }

        float barCategoryGap = .2F;
        /// <summary>
        /// 类目间距比例（0~1）
        /// </summary>
        public float BarCategoryGap { get => barCategoryGap; set => Set(ref barCategoryGap, value); }

        bool showBackground;
        /// <summary>
        /// 显示柱条背景
        /// </summary>
        public bool ShowBackground { get => showBackground; set => Set(ref showBackground, value); }

        ChartItemStyle? backgroundStyle;
        /// <summary>
        /// 柱条背景样式
        /// </summary>
        public ChartItemStyle? BackgroundStyle { get => backgroundStyle; set => Set(ref backgroundStyle, value); }

        #endregion

        #region 饼图

        float[] radius = new float[] { 0F, .75F };
        /// <summary>
        /// 半径 [内, 外]（0~1 为相对于宽高较小者一半的比例，大于 1 为像素）
        /// </summary>
        public float[] Radius { get => radius; set => Set(ref radius, value ?? new float[] { 0F, .75F }); }

        PointF center = new PointF(.5F, .5F);
        /// <summary>
        /// 中心点比例
        /// </summary>
        public PointF Center { get => center; set => Set(ref center, value); }

        ChartRoseType roseType = ChartRoseType.None;
        /// <summary>
        /// 玫瑰图类型
        /// </summary>
        public ChartRoseType RoseType { get => roseType; set => Set(ref roseType, value); }

        float padAngle;
        /// <summary>
        /// 扇区间隙角度
        /// </summary>
        public float PadAngle { get => padAngle; set => Set(ref padAngle, value); }

        float minAngle;
        /// <summary>
        /// 最小扇区角度
        /// </summary>
        public float MinAngle { get => minAngle; set => Set(ref minAngle, value); }

        bool clockwise = true;
        /// <summary>
        /// 是否顺时针
        /// </summary>
        public bool Clockwise { get => clockwise; set => Set(ref clockwise, value); }

        float startAngle = 90F;
        /// <summary>
        /// 起始角度（ECharts 方向，90 为正上方）
        /// </summary>
        public float StartAngle { get => startAngle; set => Set(ref startAngle, value); }

        bool selectedMode = true;
        /// <summary>
        /// 点击扇区突出
        /// </summary>
        public bool SelectedMode { get => selectedMode; set => Set(ref selectedMode, value); }

        float selectedOffset = 10F;
        /// <summary>
        /// 选中偏移（像素）
        /// </summary>
        public float SelectedOffset { get => selectedOffset; set => Set(ref selectedOffset, value); }

        float labelLineLength = 15F;
        /// <summary>
        /// 视觉引导线第一段长度
        /// </summary>
        public float LabelLineLength { get => labelLineLength; set => Set(ref labelLineLength, value); }

        float labelLineLength2 = 15F;
        /// <summary>
        /// 视觉引导线第二段长度
        /// </summary>
        public float LabelLineLength2 { get => labelLineLength2; set => Set(ref labelLineLength2, value); }

        bool labelLineSmooth;
        /// <summary>
        /// 视觉引导线曲线
        /// </summary>
        public bool LabelLineSmooth { get => labelLineSmooth; set => Set(ref labelLineSmooth, value); }

        bool labelLineShow = true;
        /// <summary>
        /// 是否显示视觉引导线
        /// </summary>
        public bool LabelLineShow { get => labelLineShow; set => Set(ref labelLineShow, value); }

        Color? labelLineColor;
        /// <summary>
        /// 引导线颜色（默认与扇区同色）
        /// </summary>
        public Color? LabelLineColor { get => labelLineColor; set => Set(ref labelLineColor, value); }

        bool avoidLabelOverlap = true;
        /// <summary>
        /// 是否避免标签重叠
        /// </summary>
        public bool AvoidLabelOverlap { get => avoidLabelOverlap; set => Set(ref avoidLabelOverlap, value); }

        ChartLabel? emphasisLabel;
        /// <summary>
        /// 悬停高亮标签（如环形图中心文本）
        /// </summary>
        public ChartLabel? EmphasisLabel { get => emphasisLabel; set { if (emphasisLabel == value) return; emphasisLabel = value; if (Owner != null && emphasisLabel != null) emphasisLabel.Attach(Owner); Owner?.ChartChanged(); } }

        int polarIndex;
        /// <summary>
        /// 使用的极坐标系索引
        /// </summary>
        public int PolarIndex { get => polarIndex; set => Set(ref polarIndex, value); }

        bool clip = true;
        /// <summary>
        /// 是否裁剪超出绘图区的图形
        /// </summary>
        public bool Clip { get => clip; set => Set(ref clip, value); }

        #endregion

        #region 漏斗图

        ChartFunnelSort sort = ChartFunnelSort.Descending;
        /// <summary>
        /// 排序
        /// </summary>
        public ChartFunnelSort Sort { get => sort; set => Set(ref sort, value); }

        float funnelGap;
        /// <summary>
        /// 间隙（像素）
        /// </summary>
        public float FunnelGap { get => funnelGap; set => Set(ref funnelGap, value); }

        float funnelMinSize = 0F;
        /// <summary>
        /// 最小宽度（0~1）
        /// </summary>
        public float FunnelMinSize { get => funnelMinSize; set => Set(ref funnelMinSize, value); }

        float funnelMaxSize = 1F;
        /// <summary>
        /// 最大宽度（0~1）
        /// </summary>
        public float FunnelMaxSize { get => funnelMaxSize; set => Set(ref funnelMaxSize, value); }

        ChartAlign funnelAlign = ChartAlign.Center;
        /// <summary>
        /// 对齐
        /// </summary>
        public ChartAlign FunnelAlign { get => funnelAlign; set => Set(ref funnelAlign, value); }

        ChartLength funnelLeft = ChartLength.Auto;
        /// <summary>
        /// 漏斗区域左边距（auto 为 80px）
        /// </summary>
        public ChartLength Left { get => funnelLeft; set => Set(ref funnelLeft, value); }

        ChartLength funnelTop = ChartLength.Auto;
        /// <summary>
        /// 漏斗区域上边距（auto 为 60px）
        /// </summary>
        public ChartLength Top { get => funnelTop; set => Set(ref funnelTop, value); }

        ChartLength funnelWidth = ChartLength.Auto;
        /// <summary>
        /// 漏斗区域宽度（auto 为总宽 - 左右边距）
        /// </summary>
        public ChartLength Width { get => funnelWidth; set => Set(ref funnelWidth, value); }

        ChartLength funnelHeight = ChartLength.Auto;
        /// <summary>
        /// 漏斗区域高度（auto 为总高 - 上下边距）
        /// </summary>
        public ChartLength Height { get => funnelHeight; set => Set(ref funnelHeight, value); }

        int z;
        /// <summary>
        /// 层叠（数值越大越靠上，对应 ECharts z）
        /// </summary>
        public int Z { get => z; set => Set(ref z, value); }

        #endregion

        #region 标注

        ChartCollection<ChartMarkArea> markAreas = new ChartCollection<ChartMarkArea>();
        /// <summary>
        /// 标记区域
        /// </summary>
        public ChartCollection<ChartMarkArea> MarkAreas => markAreas;

        ChartCollection<ChartMarkLine> markLines = new ChartCollection<ChartMarkLine>();
        /// <summary>
        /// 标记线
        /// </summary>
        public ChartCollection<ChartMarkLine> MarkLines => markLines;

        #endregion

        public ChartSeries() { }
        public ChartSeries(string? name, ChartSeriesType type = ChartSeriesType.Line)
        {
            this.name = name;
            this.type = type;
        }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            itemStyle.Attach(owner);
            lineStyle.Attach(owner);
            label.Attach(owner);
            areaStyle?.Attach(owner);
            backgroundStyle?.Attach(owner);
            emphasisLabel?.Attach(owner);
            data.Attach(owner, this);
            markAreas.Attach(owner, this);
            markLines.Attach(owner, this);
        }
    }

    /// <summary>
    /// 数据项
    /// </summary>
    public class ChartDataItem : ChartModel
    {
        double? value;
        /// <summary>
        /// 值
        /// </summary>
        public double? Value { get => value; set => Set(ref value, value); }

        double? x;
        /// <summary>
        /// X 值（数值轴散点）
        /// </summary>
        public double? X { get => x; set => Set(ref x, value); }

        double? size;
        /// <summary>
        /// 大小（气泡图直径像素）
        /// </summary>
        public double? Size { get => size; set => Set(ref size, value); }

        string? name;
        /// <summary>
        /// 名称
        /// </summary>
        public string? Name { get => name; set => Set(ref name, value); }

        ChartItemStyle? itemStyle;
        /// <summary>
        /// 单项样式（自定义单个柱子颜色等）
        /// </summary>
        public ChartItemStyle? ItemStyle { get => itemStyle; set => Set(ref itemStyle, value); }

        ChartLabel? label;
        /// <summary>
        /// 单项标签
        /// </summary>
        public ChartLabel? Label { get => label; set => Set(ref label, value); }

        bool selected = true;
        /// <summary>
        /// 是否选中（饼图）
        /// </summary>
        public bool Selected { get => selected; set => SetNoAnim(ref selected, value); }

        public ChartDataItem() { }
        public ChartDataItem(double? value, string? name = null)
        {
            this.value = value;
            this.name = name;
        }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            itemStyle?.Attach(owner);
            label?.Attach(owner);
        }
    }

    /// <summary>
    /// 图形样式
    /// </summary>
    public class ChartItemStyle : ChartModel
    {
        Color? color;
        /// <summary>
        /// 颜色
        /// </summary>
        public Color? Color { get => color; set => Set(ref color, value); }

        float opacity = 1F;
        /// <summary>
        /// 透明度（0~1）
        /// </summary>
        public float Opacity { get => opacity; set => Set(ref opacity, value); }

        Color? borderColor;
        /// <summary>
        /// 边框颜色
        /// </summary>
        public Color? BorderColor { get => borderColor; set => Set(ref borderColor, value); }

        float borderWidth;
        /// <summary>
        /// 边框宽度
        /// </summary>
        public float BorderWidth { get => borderWidth; set => Set(ref borderWidth, value); }

        float borderRadius;
        /// <summary>
        /// 圆角（像素）
        /// </summary>
        public float BorderRadius { get => borderRadius; set => Set(ref borderRadius, value); }

        List<Color>? colorStops;
        /// <summary>
        /// 渐变色（多个颜色时按方向渐变）
        /// </summary>
        public List<Color>? ColorStops { get => colorStops; set => Set(ref colorStops, value); }

        /// <summary>
        /// 径向渐变（气泡图，ColorStops[0] 中心色）
        /// </summary>
        public bool Radial { get => radial; set => Set(ref radial, value); }
        bool radial;

        float gradientAngle = 90F;
        /// <summary>
        /// 渐变方向角度（90 为自上而下，0 为自左向右）
        /// </summary>
        public float GradientAngle { get => gradientAngle; set => Set(ref gradientAngle, value); }
    }

    /// <summary>
    /// 面积样式
    /// </summary>
    public class ChartAreaStyle : ChartModel
    {
        float opacity = .7F;
        /// <summary>
        /// 透明度
        /// </summary>
        public float Opacity { get => opacity; set => Set(ref opacity, value); }

        bool gradient;
        /// <summary>
        /// 渐变（自上而下淡出，默认关闭，与 ECharts areaStyle 一致）
        /// </summary>
        public bool Gradient { get => gradient; set => Set(ref gradient, value); }

        Color? color;
        /// <summary>
        /// 颜色（默认系列颜色）
        /// </summary>
        public Color? Color { get => color; set => Set(ref color, value); }

        public ChartAreaStyle() { }
        public ChartAreaStyle(float opacity, bool gradient = false) { this.opacity = opacity; this.gradient = gradient; }
    }

    /// <summary>
    /// 标签
    /// </summary>
    public class ChartLabel : ChartModel
    {
        bool show;
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

        ChartLabelPosition position = ChartLabelPosition.Top;
        /// <summary>
        /// 位置
        /// </summary>
        public ChartLabelPosition Position { get => position; set => Set(ref position, value); }

        ChartTextStyle style = new ChartTextStyle(12);
        /// <summary>
        /// 文本样式
        /// </summary>
        public ChartTextStyle Style { get => style; set { style = value ?? new ChartTextStyle(12); Owner?.ChartChanged(); } }

        float distance = 5F;
        /// <summary>
        /// 距离（像素）
        /// </summary>
        public float Distance { get => distance; set => Set(ref distance, value); }

        float rotate;
        /// <summary>
        /// 旋转角度
        /// </summary>
        public float Rotate { get => rotate; set => Set(ref rotate, value); }

        /// <summary>
        /// 自定义内容
        /// </summary>
        public Func<ChartDataItem, ChartSeries, string?>? Formatter;

        string? formatterText;
        /// <summary>
        /// 模板格式（支持 {a} 系列名、{b} 数据名、{c} 数值、{d} 百分比）
        /// </summary>
        public string? FormatterText { get => formatterText; set => Set(ref formatterText, value); }

        Dictionary<string, ChartTextStyle>? rich;
        /// <summary>
        /// 富文本样式（{key|text}）
        /// </summary>
        public Dictionary<string, ChartTextStyle>? Rich { get => rich; set => Set(ref rich, value); }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            style.Attach(owner);
            if (rich != null) foreach (var it in rich.Values) it.Attach(owner);
        }
    }

    /// <summary>
    /// 标记区域（markArea）
    /// </summary>
    public class ChartMarkArea : ChartModel
    {
        ChartCollection<ChartMarkRange> items = new ChartCollection<ChartMarkRange>();
        /// <summary>
        /// 区域列表
        /// </summary>
        public ChartCollection<ChartMarkRange> Items => items;

        ChartItemStyle itemStyle = new ChartItemStyle { Color = Color.FromArgb(64, 176, 196, 222), Opacity = 1F };
        /// <summary>
        /// 样式
        /// </summary>
        public ChartItemStyle ItemStyle { get => itemStyle; set { itemStyle = value ?? new ChartItemStyle(); Owner?.ChartChanged(); } }

        ChartLabel label = new ChartLabel { Position = ChartLabelPosition.InsideTop };
        /// <summary>
        /// 标签
        /// </summary>
        public ChartLabel Label { get => label; set { label = value ?? new ChartLabel(); Owner?.ChartChanged(); } }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            itemStyle.Attach(owner);
            label.Attach(owner);
            items.Attach(owner, this);
        }
    }

    /// <summary>
    /// 标记区域范围（未设置的一侧取轴极值）
    /// </summary>
    public class ChartMarkRange : ChartModel
    {
        double? xFrom, xTo, yFrom, yTo;
        string? xCategoryFrom, xCategoryTo;

        /// <summary>X 起始值（数值轴）</summary>
        public double? XFrom { get => xFrom; set => Set(ref xFrom, value); }
        /// <summary>X 结束值（数值轴）</summary>
        public double? XTo { get => xTo; set => Set(ref xTo, value); }
        /// <summary>Y 起始值</summary>
        public double? YFrom { get => yFrom; set => Set(ref yFrom, value); }
        /// <summary>Y 结束值</summary>
        public double? YTo { get => yTo; set => Set(ref yTo, value); }
        /// <summary>X 起始类目名（类目轴）</summary>
        public string? XCategoryFrom { get => xCategoryFrom; set => Set(ref xCategoryFrom, value); }
        /// <summary>X 结束类目名（类目轴）</summary>
        public string? XCategoryTo { get => xCategoryTo; set => Set(ref xCategoryTo, value); }

        string? name;
        /// <summary>
        /// 名称
        /// </summary>
        public string? Name { get => name; set => Set(ref name, value); }

        ChartItemStyle? itemStyle;
        /// <summary>
        /// 单项样式
        /// </summary>
        public ChartItemStyle? ItemStyle { get => itemStyle; set => Set(ref itemStyle, value); }

        public ChartMarkRange() { }
        public ChartMarkRange(double? xFrom, double? xTo) { this.xFrom = xFrom; this.xTo = xTo; }
    }

    /// <summary>
    /// 标记线（markLine）
    /// </summary>
    public class ChartMarkLine : ChartModel
    {
        double? x, y;
        /// <summary>垂直线所在 X 值</summary>
        public double? X { get => x; set => Set(ref x, value); }
        /// <summary>水平线所在 Y 值</summary>
        public double? Y { get => y; set => Set(ref y, value); }

        string? name;
        /// <summary>
        /// 名称
        /// </summary>
        public string? Name { get => name; set => Set(ref name, value); }

        ChartLineStyle lineStyle = new ChartLineStyle { Type = ChartLineType.Dashed, Color = Color.FromArgb(84, 112, 198) };
        /// <summary>
        /// 线样式
        /// </summary>
        public ChartLineStyle LineStyle { get => lineStyle; set { lineStyle = value ?? new ChartLineStyle(); Owner?.ChartChanged(); } }

        ChartLabel label = new ChartLabel { Position = ChartLabelPosition.End };
        /// <summary>
        /// 标签
        /// </summary>
        public ChartLabel Label { get => label; set { label = value ?? new ChartLabel(); Owner?.ChartChanged(); } }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            lineStyle.Attach(owner);
            label.Attach(owner);
        }
    }

    #region 枚举

    public enum ChartSeriesType { Line, Bar, Pie, Scatter, Radar, Funnel }
    public enum ChartSymbol { None, Circle, Rect, RoundRect, Triangle, Diamond, Pin, Arrow }
    public enum ChartStep { None, Start, Middle, End }
    public enum ChartRoseType { None, Radius, Area }
    public enum ChartFunnelSort { Descending, Ascending, None }

    #endregion
}
