// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Globalization;

namespace AntdUI
{
    #region 基础

    /// <summary>
    /// 图表模型基类：属性变更时自动通知所属控件刷新
    /// </summary>
    public abstract class ChartModel
    {
        internal ChartV2? Owner;
        internal ChartV2? GetOwner() => Owner;

        /// <summary>
        /// 设置字段并通知刷新
        /// </summary>
        protected bool Set<T>(ref T field, T value)
        {
            if (Equals(field, value)) return false;
            field = value;
            Owner?.ChartChanged();
            return true;
        }

        /// <summary>
        /// 设置字段并刷新（不播放入场动画，用于选中/翻页等交互状态）
        /// </summary>
        protected bool SetNoAnim<T>(ref T field, T value)
        {
            if (Equals(field, value)) return false;
            field = value;
            Owner?.ChartChanged(false);
            return true;
        }

        internal virtual void Attach(ChartV2 owner) => Owner = owner;
    }

    /// <summary>
    /// 带通知的集合
    /// </summary>
    public class ChartCollection<T> : Collection<T> where T : ChartModel
    {
        internal ChartV2? Owner;
        internal ChartModel? Parent;

        void Notify(T item)
        {
            var owner = Owner ?? Parent?.GetOwner();
            if (item != null && owner != null) item.Attach(owner);
            owner?.ChartChanged();
        }
        protected override void InsertItem(int index, T item)
        {
            base.InsertItem(index, item);
            Notify(item);
        }
        protected override void RemoveItem(int index)
        {
            base.RemoveItem(index);
            (Owner ?? Parent?.GetOwner())?.ChartChanged();
        }
        protected override void SetItem(int index, T item)
        {
            base.SetItem(index, item);
            Notify(item);
        }
        protected override void ClearItems()
        {
            base.ClearItems();
            (Owner ?? Parent?.GetOwner())?.ChartChanged();
        }

        internal void Attach(ChartV2 owner, ChartModel parent)
        {
            Owner = owner;
            Parent = parent;
            foreach (var it in Items) it.Attach(owner);
        }

        /// <summary>
        /// 批量添加
        /// </summary>
        public void AddRange(IEnumerable<T> items)
        {
            foreach (var it in items) Add(it);
        }
    }

    /// <summary>
    /// 文本样式
    /// </summary>
    public class ChartTextStyle : ChartModel
    {
        Color? color;
        /// <summary>
        /// 文本颜色
        /// </summary>
        public Color? Color { get => color; set => Set(ref color, value); }

        float? fontSize;
        /// <summary>
        /// 字号
        /// </summary>
        public float? FontSize
        { get => fontSize; set => Set(ref fontSize, value); }

        bool bold;
        /// <summary>
        /// 是否加粗
        /// </summary>
        public bool Bold { get => bold; set => Set(ref bold, value); }

        string? fontFamily;
        /// <summary>
        /// 字体
        /// </summary>
        public string? FontFamily { get => fontFamily; set => Set(ref fontFamily, value); }

        float lineHeight = 0F;
        /// <summary>
        /// 行高（0 为自动）
        /// </summary>
        public float LineHeight { get => lineHeight; set => Set(ref lineHeight, value); }

        public ChartTextStyle() { }
        public ChartTextStyle(float? size, Color? color = null, bool bold = false)
        {
            fontSize = size;
            this.color = color;
            this.bold = bold;
        }
    }

    /// <summary>
    /// ECharts 默认色板
    /// </summary>
    public static class ChartPalette
    {
        /// <summary>
        /// 默认调色板
        /// </summary>
        public static readonly Color[] Default =
        {
            Color.FromArgb(91, 112, 198), Color.FromArgb(145, 204, 117), Color.FromArgb(250, 200, 88), Color.FromArgb(238, 102, 102),
            Color.FromArgb(115, 192, 222), Color.FromArgb(59, 162, 114), Color.FromArgb(252, 132, 82), Color.FromArgb(154, 96, 180), Color.FromArgb(234, 124, 204)
        };

        public static Color Get(int index, IList<Color>? palette = null)
        {
            if (palette != null && palette.Count > 0) return palette[((index % palette.Count) + palette.Count) % palette.Count];
            return Default[((index % Default.Length) + Default.Length) % Default.Length];
        }
    }

    /// <summary>
    /// 尺寸/位置值：支持像素、百分比（"3%"）与关键字（auto/left/center/right/top/middle/bottom）
    /// </summary>
    public struct ChartLength : IEquatable<ChartLength>
    {
        internal ChartLengthType Type;
        internal float Value;

        /// <summary>
        /// 是否为 auto（自动）
        /// </summary>
        public bool IsAuto => Type == ChartLengthType.Auto;

        /// <summary>
        /// 自动
        /// </summary>
        public static readonly ChartLength Auto = new ChartLength { Type = ChartLengthType.Auto };

        /// <summary>
        /// 像素值
        /// </summary>
        public static ChartLength Px(float value) => new ChartLength { Type = ChartLengthType.Pixel, Value = value };
        /// <summary>
        /// 百分比（0~100）
        /// </summary>
        public static ChartLength Percent(float value) => new ChartLength { Type = ChartLengthType.Percent, Value = value };
        /// <summary>
        /// 关键字
        /// </summary>
        public static ChartLength Keyword(ChartLengthType type) => new ChartLength { Type = type, Value = 0F };

        public static implicit operator ChartLength(float value) => Px(value);
        public static implicit operator ChartLength(int value) => Px(value);
        public static implicit operator ChartLength(double value) => Px((float)value);
        public static implicit operator ChartLength(string? value) => Parse(value);

        /// <summary>
        /// 解析 ECharts 风格的长度字符串
        /// </summary>
        public static ChartLength Parse(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return Auto;
            string s = value!.Trim();
            switch (s.ToLowerInvariant())
            {
                case "auto": return Auto;
                case "left": return Keyword(ChartLengthType.Left);
                case "center": return Keyword(ChartLengthType.Center);
                case "right": return Keyword(ChartLengthType.Right);
                case "top": return Keyword(ChartLengthType.Top);
                case "middle": return Keyword(ChartLengthType.Middle);
                case "bottom": return Keyword(ChartLengthType.Bottom);
            }
            if (s.EndsWith("%"))
            {
                float p;
                if (float.TryParse(s.Substring(0, s.Length - 1), NumberStyles.Float, CultureInfo.InvariantCulture, out p)) return Percent(p);
            }
            float v;
            if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v)) return Px(v);
            return Auto;
        }

        /// <summary>
        /// 换算为像素偏移（total 为可用总长，dpi 为缩放，auto 时返回 defaultValue）
        /// </summary>
        public float Resolve(float total, float dpi, float defaultValue = 0F)
        {
            switch (Type)
            {
                case ChartLengthType.Pixel: return Value * dpi;
                case ChartLengthType.Percent: return total * Value / 100F;
                case ChartLengthType.Left:
                case ChartLengthType.Top: return 0F;
                case ChartLengthType.Center:
                case ChartLengthType.Middle: return total / 2F;
                case ChartLengthType.Right:
                case ChartLengthType.Bottom: return total;
                default: return defaultValue;
            }
        }

        public bool Equals(ChartLength other) => Type == other.Type && Value.Equals(other.Value);
        public override bool Equals(object? obj) => obj is ChartLength && Equals((ChartLength)obj);
        public override int GetHashCode() => ((int)Type * 397) ^ Value.GetHashCode();
        public override string ToString()
        {
            switch (Type)
            {
                case ChartLengthType.Auto: return "auto";
                case ChartLengthType.Pixel: return Value.ToString(CultureInfo.InvariantCulture);
                case ChartLengthType.Percent: return Value.ToString(CultureInfo.InvariantCulture) + "%";
                default: return Type.ToString().ToLowerInvariant();
            }
        }
    }

    public enum ChartLengthType { Auto, Pixel, Percent, Left, Center, Right, Top, Middle, Bottom }

    #endregion

    #region 选项

    /// <summary>
    /// 图表配置（对应 ECharts option）
    /// </summary>
    public class ChartOption : ChartModel
    {
        /// <summary>
        /// 系列集合
        /// </summary>
        public ChartCollection<ChartSeries> Series { get; } = new ChartCollection<ChartSeries>();

        ChartAxis xAxis = new ChartAxis(ChartAxisType.Category);
        /// <summary>
        /// X 轴
        /// </summary>
        public ChartAxis XAxis { get => xAxis; set { if (xAxis == value) return; xAxis = value ?? new ChartAxis(ChartAxisType.Category); Owner?.ChartChanged(); } }

        /// <summary>
        /// Y 轴集合（支持多 Y 轴，series.YAxisIndex 对应索引）
        /// </summary>
        public ChartCollection<ChartAxis> YAxes { get; } = new ChartCollection<ChartAxis>();

        /// <summary>
        /// 获取 Y 轴（索引越界时取最后一个）
        /// </summary>
        public ChartAxis GetYAxis(int index)
        {
            if (YAxes.Count == 0) YAxes.Add(new ChartAxis(ChartAxisType.Value));
            if (index < 0) index = 0;
            if (index >= YAxes.Count) index = YAxes.Count - 1;
            return YAxes[index];
        }

        /// <summary>
        /// 第一个 Y 轴
        /// </summary>
        public ChartAxis YAxis => GetYAxis(0);

        ChartTitle? title;
        /// <summary>
        /// 标题
        /// </summary>
        public ChartTitle? Title { get => title; set { if (title == value) return; title = value; Owner?.ChartChanged(); } }

        ChartLegend? legend;
        /// <summary>
        /// 图例
        /// </summary>
        public ChartLegend? Legend { get => legend; set { if (legend == value) return; legend = value; Owner?.ChartChanged(); } }

        ChartTooltip tooltip = new ChartTooltip();
        bool tooltipConfigured;
        /// <summary>
        /// 提示框（未配置时不显示提示框与坐标轴指示器，仅保留悬浮/点击交互）
        /// </summary>
        public ChartTooltip Tooltip
        {
            get
            {
                tooltipConfigured = true;
                return tooltip;
            }
            set
            {
                tooltipConfigured = true;
                if (tooltip == value) return;
                tooltip = value ?? new ChartTooltip();
                Owner?.ChartChanged();
            }
        }
        /// <summary>内部读取提示框（不标记为已配置）</summary>
        internal ChartTooltip TooltipValue => tooltip;
        /// <summary>是否显式配置过提示框</summary>
        internal bool TooltipConfigured => tooltipConfigured;

        ChartGrid grid = new ChartGrid();
        /// <summary>
        /// 网格（绘图区）
        /// </summary>
        public ChartGrid Grid { get => grid; set { if (grid == value) return; grid = value ?? new ChartGrid(); Owner?.ChartChanged(); } }

        ChartDataZoom? dataZoom;
        /// <summary>
        /// 区域缩放（dataZoom）
        /// </summary>
        public ChartDataZoom? DataZoom { get => dataZoom; set { if (dataZoom == value) return; dataZoom = value; Owner?.ChartChanged(); } }

        ChartRadar? radar;
        /// <summary>
        /// 雷达图坐标系
        /// </summary>
        public ChartRadar? Radar { get => radar; set { if (radar == value) return; radar = value; Owner?.ChartChanged(); } }

        /// <summary>
        /// 极坐标系集合（支持多个极坐标系，series.PolarIndex 对应索引）
        /// </summary>
        public ChartCollection<ChartPolar> Polars { get; } = new ChartCollection<ChartPolar>();

        /// <summary>
        /// 第一个极坐标系（设置时写入 Polars[0]）
        /// </summary>
        public ChartPolar? Polar
        {
            get => Polars.Count > 0 ? Polars[0] : null;
            set { if (value == null || (Polars.Count > 0 && Polars[0] == value)) return; if (Polars.Count > 0) Polars[0] = value; else Polars.Add(value); }
        }

        /// <summary>
        /// 极坐标角度轴集合（与 Polars 索引对应）
        /// </summary>
        public ChartCollection<ChartAngleAxis> AngleAxes { get; } = new ChartCollection<ChartAngleAxis>();

        /// <summary>
        /// 第一个角度轴
        /// </summary>
        public ChartAngleAxis? AngleAxis
        {
            get => AngleAxes.Count > 0 ? AngleAxes[0] : null;
            set { if (value == null) return; if (AngleAxes.Count > 0 && AngleAxes[0] == value) return; if (AngleAxes.Count > 0) AngleAxes[0] = value; else AngleAxes.Add(value); }
        }

        /// <summary>
        /// 极坐标径向轴集合（与 Polars 索引对应）
        /// </summary>
        public ChartCollection<ChartRadiusAxis> RadiusAxes { get; } = new ChartCollection<ChartRadiusAxis>();

        /// <summary>
        /// 第一个径向轴
        /// </summary>
        public ChartRadiusAxis? RadiusAxis
        {
            get => RadiusAxes.Count > 0 ? RadiusAxes[0] : null;
            set { if (value == null) return; if (RadiusAxes.Count > 0 && RadiusAxes[0] == value) return; if (RadiusAxes.Count > 0) RadiusAxes[0] = value; else RadiusAxes.Add(value); }
        }

        Color[]? palette;
        /// <summary>
        /// 调色盘
        /// </summary>
        public Color[]? Palette { get => palette; set { if (palette == value) return; palette = value; Owner?.ChartChanged(); } }

        Color? background;
        /// <summary>
        /// 背景色
        /// </summary>
        public Color? Background { get => background; set => Set(ref background, value); }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            xAxis.Attach(owner);
            title?.Attach(owner);
            legend?.Attach(owner);
            tooltip.Attach(owner);
            grid.Attach(owner);
            dataZoom?.Attach(owner);
            radar?.Attach(owner);
            Polars.Attach(owner, this);
            AngleAxes.Attach(owner, this);
            RadiusAxes.Attach(owner, this);
            Series.Attach(owner, this);
            YAxes.Attach(owner, this);
        }
    }

    /// <summary>
    /// 标题（对应 ECharts title，默认水平居中置顶，内边距 5）
    /// </summary>
    public class ChartTitle : ChartModel
    {
        bool show = true;
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

        string? text;
        /// <summary>
        /// 主标题（支持 \n 换行）
        /// </summary>
        public string? Text { get => text; set => Set(ref text, value); }

        string? subtext;
        /// <summary>
        /// 副标题（支持 \n 换行）
        /// </summary>
        public string? Subtext { get => subtext; set => Set(ref subtext, value); }

        ChartLength left = ChartLength.Auto, top = ChartLength.Auto, right = ChartLength.Auto, bottom = ChartLength.Auto;
        /// <summary>
        /// 水平位置（auto 默认居中；可用像素、"5%"、"left"/"center"/"right"）
        /// </summary>
        public ChartLength Left { get => left; set => Set(ref left, value); }
        /// <summary>
        /// 垂直位置（auto 默认置顶；可用像素、"5%"、"top"/"middle"/"bottom"）
        /// </summary>
        public ChartLength Top { get => top; set => Set(ref top, value); }
        /// <summary>
        /// 右侧距离
        /// </summary>
        public ChartLength Right { get => right; set => Set(ref right, value); }
        /// <summary>
        /// 底部距离
        /// </summary>
        public ChartLength Bottom { get => bottom; set => Set(ref bottom, value); }

        ChartAlign textAlign = ChartAlign.Auto;
        /// <summary>
        /// 文本水平对齐（auto 按位置自动决定）
        /// </summary>
        public ChartAlign TextAlign { get => textAlign; set => Set(ref textAlign, value); }

        ChartAlign textVerticalAlign = ChartAlign.Auto;
        /// <summary>
        /// 文本垂直对齐（auto 按位置自动决定）
        /// </summary>
        public ChartAlign TextVerticalAlign { get => textVerticalAlign; set => Set(ref textVerticalAlign, value); }

        float padding = 5F;
        /// <summary>
        /// 内边距（像素）
        /// </summary>
        public float Padding { get => padding; set => Set(ref padding, value); }

        float itemGap = 10F;
        /// <summary>
        /// 主副标题间距（像素）
        /// </summary>
        public float ItemGap { get => itemGap; set => Set(ref itemGap, value); }

        ChartTextStyle textStyle = new ChartTextStyle(18, Color.FromArgb(70, 70, 70), true);
        /// <summary>
        /// 主标题样式
        /// </summary>
        public ChartTextStyle TextStyle { get => textStyle; set { textStyle = value ?? new ChartTextStyle(18, Color.FromArgb(70, 70, 70), true); Owner?.ChartChanged(); } }

        ChartTextStyle subtextStyle = new ChartTextStyle(12, Color.FromArgb(110, 112, 121));
        /// <summary>
        /// 副标题样式
        /// </summary>
        public ChartTextStyle SubtextStyle { get => subtextStyle; set { subtextStyle = value ?? new ChartTextStyle(12, Color.FromArgb(110, 112, 121)); Owner?.ChartChanged(); } }

        Color? backgroundColor;
        /// <summary>
        /// 背景颜色
        /// </summary>
        public Color? BackgroundColor { get => backgroundColor; set => Set(ref backgroundColor, value); }

        Color? borderColor;
        /// <summary>
        /// 边框颜色
        /// </summary>
        public Color? BorderColor { get => borderColor; set => Set(ref borderColor, value); }

        float borderWidth = 0F;
        /// <summary>
        /// 边框宽度
        /// </summary>
        public float BorderWidth { get => borderWidth; set => Set(ref borderWidth, value); }

        float borderRadius = 0F;
        /// <summary>
        /// 圆角（像素）
        /// </summary>
        public float BorderRadius { get => borderRadius; set => Set(ref borderRadius, value); }

        string? link, sublink;
        /// <summary>
        /// 主标题超链接（ECharts 兼容字段，仅保留配置，控件不自动跳转）
        /// </summary>
        public string? Link { get => link; set => Set(ref link, value); }
        /// <summary>
        /// 副标题超链接（ECharts 兼容字段，仅保留配置）
        /// </summary>
        public string? Sublink { get => sublink; set => Set(ref sublink, value); }
        string target = "blank", subtarget = "blank";
        /// <summary>
        /// 主标题链接打开方式（ECharts 兼容字段）
        /// </summary>
        public string Target { get => target; set => Set(ref target, value); }
        /// <summary>
        /// 副标题链接打开方式（ECharts 兼容字段）
        /// </summary>
        public string Subtarget { get => subtarget; set => Set(ref subtarget, value); }
        bool triggerEvent;
        /// <summary>
        /// 标题是否响应鼠标事件（ECharts 兼容字段）
        /// </summary>
        public bool TriggerEvent { get => triggerEvent; set => Set(ref triggerEvent, value); }

        public ChartTitle() { }
        public ChartTitle(string? text, string? subtext = null)
        {
            this.text = text;
            this.subtext = subtext;
        }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            textStyle.Attach(owner);
            subtextStyle.Attach(owner);
        }
    }

    /// <summary>
    /// 图例（对应 ECharts legend）
    /// </summary>
    public class ChartLegend : ChartModel
    {
        bool show = true;
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

        ChartLegendPosition position = ChartLegendPosition.Top;
        /// <summary>
        /// 停靠位置（未显式设置 Left/Top/Right/Bottom 时生效）
        /// </summary>
        public ChartLegendPosition Position { get => position; set => Set(ref position, value); }

        ChartOrient orient = ChartOrient.Horizontal;
        /// <summary>
        /// 布局朝向
        /// </summary>
        public ChartOrient Orient { get => orient; set => Set(ref orient, value); }

        ChartAlign align = ChartAlign.Center;
        /// <summary>
        /// 水平对齐方式
        /// </summary>
        public ChartAlign Align { get => align; set => Set(ref align, value); }

        ChartLength left = ChartLength.Auto, top = ChartLength.Auto, right = ChartLength.Auto, bottom = ChartLength.Auto;
        /// <summary>左侧位置（auto 由 Position 决定；可用像素、"5%"、"left"/"center"/"right"）</summary>
        public ChartLength Left { get => left; set => Set(ref left, value); }
        /// <summary>顶部位置（可用像素、"5%"、"top"/"middle"/"bottom"，"bottom" 表示置底）</summary>
        public ChartLength Top { get => top; set => Set(ref top, value); }
        /// <summary>右侧位置</summary>
        public ChartLength Right { get => right; set => Set(ref right, value); }
        /// <summary>底部位置</summary>
        public ChartLength Bottom { get => bottom; set => Set(ref bottom, value); }

        ChartLength width = ChartLength.Auto, height = ChartLength.Auto;
        /// <summary>宽度（auto 自动；可用像素或百分比）</summary>
        public ChartLength Width { get => width; set => Set(ref width, value); }
        /// <summary>高度（auto 自动；可用像素或百分比）</summary>
        public ChartLength Height { get => height; set => Set(ref height, value); }

        float padding = 5F;
        /// <summary>
        /// 内边距（像素）
        /// </summary>
        public float Padding { get => padding; set => Set(ref padding, value); }

        float itemWidth = 25F;
        /// <summary>
        /// 图例标记宽度（像素）
        /// </summary>
        public float ItemWidth { get => itemWidth; set => Set(ref itemWidth, value); }

        float itemHeight = 14F;
        /// <summary>
        /// 图例标记高度（像素）
        /// </summary>
        public float ItemHeight { get => itemHeight; set => Set(ref itemHeight, value); }

        float itemGap = 10F;
        /// <summary>
        /// 图例项间距（像素）
        /// </summary>
        public float ItemGap { get => itemGap; set => Set(ref itemGap, value); }

        ChartLegendType type = ChartLegendType.Plain;
        /// <summary>
        /// 类型（Scroll 支持翻页）
        /// </summary>
        public ChartLegendType Type { get => type; set => Set(ref type, value); }

        int page = 0;
        /// <summary>
        /// 当前页（Scroll 类型）
        /// </summary>
        [System.ComponentModel.Browsable(false)]
        public int Page { get => page; set => SetNoAnim(ref page, value); }

        ChartTextStyle textStyle = new ChartTextStyle(12);
        /// <summary>
        /// 文本样式
        /// </summary>
        public ChartTextStyle TextStyle { get => textStyle; set { textStyle = value ?? new ChartTextStyle(12); Owner?.ChartChanged(); } }

        ChartItemStyle itemStyle = new ChartItemStyle();
        /// <summary>
        /// 图例标记样式（Color/Opacity/BorderColor/BorderWidth）
        /// </summary>
        public ChartItemStyle ItemStyle { get => itemStyle; set { itemStyle = value ?? new ChartItemStyle(); Owner?.ChartChanged(); } }

        ChartLineStyle lineStyle = new ChartLineStyle();
        /// <summary>
        /// 图例中折线的样式
        /// </summary>
        public ChartLineStyle LineStyle { get => lineStyle; set { lineStyle = value ?? new ChartLineStyle(); Owner?.ChartChanged(); } }

        string? icon;
        /// <summary>
        /// 图例标记形状（circle/rect/roundRect/triangle/diamond/pin/arrow/none，null 按系列类型自动）
        /// </summary>
        public string? Icon { get => icon; set => Set(ref icon, value); }

        Color? inactiveColor = Color.FromArgb(204, 204, 204);
        /// <summary>
        /// 未选中颜色
        /// </summary>
        public Color? InactiveColor { get => inactiveColor; set => Set(ref inactiveColor, value); }

        Color? inactiveBorderColor;
        /// <summary>
        /// 未选中边框颜色（默认同未选中颜色）
        /// </summary>
        public Color? InactiveBorderColor { get => inactiveBorderColor; set => Set(ref inactiveBorderColor, value); }

        float? inactiveBorderWidth;
        /// <summary>
        /// 未选中边框宽度（null 同标记边框宽度）
        /// </summary>
        public float? InactiveBorderWidth { get => inactiveBorderWidth; set => Set(ref inactiveBorderWidth, value); }

        List<string>? data;
        /// <summary>
        /// 图例数据（默认取 series.Name，饼图/漏斗图取数据项名称）
        /// </summary>
        public List<string>? Data { get => data; set => Set(ref data, value); }

        bool selectedMode = true;
        /// <summary>
        /// 点击图例切换系列/数据项显示
        /// </summary>
        public bool SelectedMode { get => selectedMode; set => Set(ref selectedMode, value); }

        /// <summary>
        /// 图例文本格式化（参数为原始文本）
        /// </summary>
        public Func<string, string>? Formatter;

        Color? backgroundColor;
        /// <summary>
        /// 背景颜色
        /// </summary>
        public Color? BackgroundColor { get => backgroundColor; set => Set(ref backgroundColor, value); }

        Color? borderColor;
        /// <summary>
        /// 边框颜色
        /// </summary>
        public Color? BorderColor { get => borderColor; set => Set(ref borderColor, value); }

        float borderWidth = 0F;
        /// <summary>
        /// 边框宽度
        /// </summary>
        public float BorderWidth { get => borderWidth; set => Set(ref borderWidth, value); }

        float borderRadius = 0F;
        /// <summary>
        /// 圆角（像素）
        /// </summary>
        public float BorderRadius { get => borderRadius; set => Set(ref borderRadius, value); }

        int scrollDataIndex = 0;
        /// <summary>
        /// 滚动图例起始数据索引
        /// </summary>
        public int ScrollDataIndex { get => scrollDataIndex; set => Set(ref scrollDataIndex, value); }

        float pageButtonItemGap = 5F;
        /// <summary>
        /// 翻页按钮与页码文本的间距（像素）
        /// </summary>
        public float PageButtonItemGap { get => pageButtonItemGap; set => Set(ref pageButtonItemGap, value); }

        float pageButtonGap = 5F;
        /// <summary>
        /// 翻页按钮与图例项的间距（像素）
        /// </summary>
        public float PageButtonGap { get => pageButtonGap; set => Set(ref pageButtonGap, value); }

        ChartLegendPagePosition pageButtonPosition = ChartLegendPagePosition.End;
        /// <summary>
        /// 翻页按钮位置
        /// </summary>
        public ChartLegendPagePosition PageButtonPosition { get => pageButtonPosition; set => Set(ref pageButtonPosition, value); }

        string pageFormatter = "{current}/{total}";
        /// <summary>
        /// 页码文本格式
        /// </summary>
        public string PageFormatter { get => pageFormatter; set => Set(ref pageFormatter, value ?? "{current}/{total}"); }

        Color pageIconColor = Color.FromArgb(47, 69, 84);
        /// <summary>
        /// 翻页箭头颜色
        /// </summary>
        public Color PageIconColor { get => pageIconColor; set => Set(ref pageIconColor, value); }

        Color pageIconInactiveColor = Color.FromArgb(170, 170, 170);
        /// <summary>
        /// 翻页箭头不可用颜色
        /// </summary>
        public Color PageIconInactiveColor { get => pageIconInactiveColor; set => Set(ref pageIconInactiveColor, value); }

        float pageIconSize = 15F;
        /// <summary>
        /// 翻页箭头大小（像素）
        /// </summary>
        public float PageIconSize { get => pageIconSize; set => Set(ref pageIconSize, value); }

        ChartTextStyle pageTextStyle = new ChartTextStyle(12);
        /// <summary>
        /// 页码文本样式
        /// </summary>
        public ChartTextStyle PageTextStyle { get => pageTextStyle; set { pageTextStyle = value ?? new ChartTextStyle(12); Owner?.ChartChanged(); } }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            textStyle.Attach(owner);
            itemStyle.Attach(owner);
            lineStyle.Attach(owner);
            pageTextStyle.Attach(owner);
        }
    }

    /// <summary>
    /// 提示框
    /// </summary>
    public class ChartTooltip : ChartModel
    {
        bool show = true;
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

        ChartTrigger trigger = ChartTrigger.Item;
        /// <summary>
        /// 触发类型
        /// </summary>
        public ChartTrigger Trigger { get => trigger; set => Set(ref trigger, value); }

        /// <summary>
        /// 自定义内容（返回 null 使用默认）
        /// </summary>
        public Func<ChartTooltipInfo, string?>? Formatter;

        string? formatterText;
        /// <summary>
        /// 模板格式（支持 {a} 系列名、{b} 数据名、{c} 数值、{d} 百分比，换行可用 &lt;br/&gt; 或 \n）
        /// </summary>
        public string? FormatterText { get => formatterText; set => Set(ref formatterText, value); }

        Color? backgroundColor;
        /// <summary>
        /// 背景颜色
        /// </summary>
        public Color? BackgroundColor { get => backgroundColor; set => Set(ref backgroundColor, value); }

        Color? textColor;
        /// <summary>
        /// 文本颜色
        /// </summary>
        public Color? TextColor { get => textColor; set => Set(ref textColor, value); }

        Color? borderColor;
        /// <summary>
        /// 边框颜色
        /// </summary>
        public Color? BorderColor { get => borderColor; set => Set(ref borderColor, value); }

        float borderWidth = 1F;
        /// <summary>
        /// 边框宽度
        /// </summary>
        public float BorderWidth { get => borderWidth; set => Set(ref borderWidth, value); }

        float? fontSize;
        /// <summary>
        /// 字号
        /// </summary>
        public float? FontSize
        {
            get => fontSize;
            set => Set(ref fontSize, value);
        }

        float padding = 10F;
        /// <summary>
        /// 内边距（像素）
        /// </summary>
        public float Padding { get => padding; set => Set(ref padding, value); }

        bool confine = true;
        /// <summary>
        /// 限制在图表区域内
        /// </summary>
        public bool Confine { get => confine; set => Set(ref confine, value); }

        ChartAxisPointerType pointerType = ChartAxisPointerType.Line;
        /// <summary>
        /// 坐标轴指示器类型
        /// </summary>
        public ChartAxisPointerType PointerType { get => pointerType; set => Set(ref pointerType, value); }

        /// <summary>
        /// 是否显示坐标轴指示器
        /// </summary>
        public bool ShowPointer { get; set; } = true;
    }

    /// <summary>
    /// 提示框数据
    /// </summary>
    public class ChartTooltipInfo
    {
        /// <summary>
        /// 坐标轴/项目名称
        /// </summary>
        public string? Name { get; set; }
        /// <summary>
        /// 数据索引
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 触发类型
        /// </summary>
        public ChartTrigger Trigger { get; set; }
        /// <summary>
        /// 数据项
        /// </summary>
        public List<ChartTooltipItem> Items { get; } = new List<ChartTooltipItem>();
    }

    /// <summary>
    /// 提示框条目
    /// </summary>
    public class ChartTooltipItem
    {
        public ChartSeries Series { get; }
        public ChartDataItem Item { get; }
        public double Value { get; set; }
        /// <summary>
        /// 百分比（饼图）
        /// </summary>
        public double Percent { get; set; }
        /// <summary>
        /// 名称（雷达指示器等）
        /// </summary>
        public string? Name { get; set; }
        public Color Color { get; set; }
        public ChartTooltipItem(ChartSeries series, ChartDataItem item, double value, Color color)
        {
            Series = series;
            Item = item;
            Value = value;
            Color = color;
        }
    }

    /// <summary>
    /// 网格（绘图区，对应 ECharts grid）
    /// </summary>
    public class ChartGrid : ChartModel
    {
        bool show;
        /// <summary>
        /// 是否显示边框
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

        ChartLength left = ChartLength.Auto;
        /// <summary>
        /// 左边距（auto 自适应；可用像素或 "3%" 这样的百分比）
        /// </summary>
        public ChartLength Left { get => left; set => Set(ref left, value); }

        ChartLength right = ChartLength.Auto;
        /// <summary>
        /// 右边距（auto 自适应；可用像素或百分比）
        /// </summary>
        public ChartLength Right { get => right; set => Set(ref right, value); }

        ChartLength top = ChartLength.Auto;
        /// <summary>
        /// 上边距（auto 自适应；可用像素或百分比）
        /// </summary>
        public ChartLength Top { get => top; set => Set(ref top, value); }

        ChartLength bottom = ChartLength.Auto;
        /// <summary>
        /// 下边距（auto 自适应；可用像素或百分比）
        /// </summary>
        public ChartLength Bottom { get => bottom; set => Set(ref bottom, value); }

        bool containLabel = true;
        /// <summary>
        /// 网格区域是否包含坐标轴的刻度标签
        /// </summary>
        public bool ContainLabel { get => containLabel; set => Set(ref containLabel, value); }

        Color? backgroundColor;
        /// <summary>
        /// 网格背景色
        /// </summary>
        public Color? BackgroundColor { get => backgroundColor; set => Set(ref backgroundColor, value); }

        Color? borderColor;
        /// <summary>
        /// 边框颜色（Show 为 true 时生效）
        /// </summary>
        public Color? BorderColor { get => borderColor; set => Set(ref borderColor, value); }

        float borderWidth = 1F;
        /// <summary>
        /// 边框宽度
        /// </summary>
        public float BorderWidth { get => borderWidth; set => Set(ref borderWidth, value); }
    }

    /// <summary>
    /// 区域缩放（dataZoom）
    /// </summary>
    public class ChartDataZoom : ChartModel
    {
        bool show = true;
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

        bool slider = true;
        /// <summary>
        /// 是否显示底部滑动条（使用滚动条）
        /// </summary>
        public bool Slider { get => slider; set => Set(ref slider, value); }

        float start = 0F;
        /// <summary>
        /// 起始百分比（0~100）
        /// </summary>
        public float Start { get => start; set => SetNoAnim(ref start, value); }

        float end = 100F;
        /// <summary>
        /// 结束百分比（0~100）
        /// </summary>
        public float End { get => end; set => SetNoAnim(ref end, value); }

        float minSpan = 5F;
        /// <summary>
        /// 最小窗口百分比
        /// </summary>
        public float MinSpan { get => minSpan; set => Set(ref minSpan, value); }

        bool zoomOnMouseWheel = true;
        /// <summary>
        /// 鼠标滚轮缩放
        /// </summary>
        public bool ZoomOnMouseWheel { get => zoomOnMouseWheel; set => Set(ref zoomOnMouseWheel, value); }

        bool moveOnMouseMove = true;
        /// <summary>
        /// 按住鼠标拖动平移
        /// </summary>
        public bool MoveOnMouseMove { get => moveOnMouseMove; set => Set(ref moveOnMouseMove, value); }
    }

    #endregion

    #region 坐标系

    /// <summary>
    /// 雷达图坐标系
    /// </summary>
    public class ChartRadar : ChartModel
    {
        /// <summary>
        /// 雷达指示器
        /// </summary>
        public class Indicator
        {
            public string Name { get; set; }
            public double Max { get; set; } = 100;
            public double Min { get; set; }
            public Indicator(string name, double max = 100, double min = 0) { Name = name; Max = max; Min = min; }
        }

        /// <summary>
        /// 指示器集合
        /// </summary>
        public List<Indicator> Indicators { get; } = new List<Indicator>();

        float radius = .65F;
        /// <summary>
        /// 半径比例（0~1）
        /// </summary>
        public float Radius { get => radius; set => Set(ref radius, value); }

        PointF center = new PointF(.5F, .5F);
        /// <summary>
        /// 中心点比例
        /// </summary>
        public PointF Center { get => center; set => Set(ref center, value); }

        int splitNumber = 5;
        /// <summary>
        /// 分割段数
        /// </summary>
        public int SplitNumber { get => splitNumber; set => Set(ref splitNumber, value); }

        bool shapeCircle;
        /// <summary>
        /// 是否圆形（默认多边形）
        /// </summary>
        public bool ShapeCircle { get => shapeCircle; set => Set(ref shapeCircle, value); }

        ChartTextStyle axisName = new ChartTextStyle(12);
        /// <summary>
        /// 指示器名称样式
        /// </summary>
        public ChartTextStyle AxisNameStyle { get => axisName; set { axisName = value ?? new ChartTextStyle(12); Owner?.ChartChanged(); } }

        bool showSplitArea = true;
        /// <summary>
        /// 是否显示分隔区域
        /// </summary>
        public bool ShowSplitArea { get => showSplitArea; set => Set(ref showSplitArea, value); }

        Color[]? splitAreaColors;
        /// <summary>
        /// 分隔区域颜色（交替）
        /// </summary>
        public Color[]? SplitAreaColors { get => splitAreaColors; set => Set(ref splitAreaColors, value); }

        bool showSplitLine = true;
        /// <summary>
        /// 是否显示分隔线
        /// </summary>
        public bool ShowSplitLine { get => showSplitLine; set => Set(ref showSplitLine, value); }

        bool showAxisLine = true;
        /// <summary>
        /// 是否显示轴线
        /// </summary>
        public bool ShowAxisLine { get => showAxisLine; set => Set(ref showAxisLine, value); }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            axisName.Attach(owner);
        }
    }

    /// <summary>
    /// 极坐标系
    /// </summary>
    public class ChartPolar : ChartModel
    {
        PointF center = new PointF(.5F, .5F);
        /// <summary>
        /// 中心点比例
        /// </summary>
        public PointF Center { get => center; set => Set(ref center, value); }

        float radius = .7F;
        /// <summary>
        /// 半径比例（0~1，相对于宽高较小者的一半）
        /// </summary>
        public float Radius { get => radius; set => Set(ref radius, value); }

        float startAngle = 90F;
        /// <summary>
        /// 起始角度（度，ECharts 方向：90 为正上方，顺时针）
        /// </summary>
        public float StartAngle { get => startAngle; set => Set(ref startAngle, value); }

        float? endAngle;
        /// <summary>
        /// 终止角度（度，默认 startAngle - 360）
        /// </summary>
        public float? EndAngle { get => endAngle; set => Set(ref endAngle, value); }

        internal override void Attach(ChartV2 owner) => Owner = owner;
    }

    /// <summary>
    /// 极坐标角度轴
    /// </summary>
    public class ChartAngleAxis : ChartModel
    {
        /// <summary>
        /// 类目数据
        /// </summary>
        public List<string> Data { get; } = new List<string>();

        float startAngle = 90F;
        /// <summary>
        /// 起始角度
        /// </summary>
        public float StartAngle { get => startAngle; set => Set(ref startAngle, value); }

        float? endAngle;
        /// <summary>
        /// 终止角度（默认顺时针一周）
        /// </summary>
        public float? EndAngle { get => endAngle; set => Set(ref endAngle, value); }

        bool show = true;
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

        bool clockwise = true;
        /// <summary>
        /// 是否顺时针
        /// </summary>
        public bool Clockwise { get => clockwise; set => Set(ref clockwise, value); }

        ChartAxisLabel axisLabel = new ChartAxisLabel();
        /// <summary>
        /// 轴标签
        /// </summary>
        public ChartAxisLabel AxisLabel { get => axisLabel; set { axisLabel = value ?? new ChartAxisLabel(); Owner?.ChartChanged(); } }

        ChartAxisLine axisLine = new ChartAxisLine();
        /// <summary>
        /// 轴线
        /// </summary>
        public ChartAxisLine AxisLine { get => axisLine; set { axisLine = value ?? new ChartAxisLine(); Owner?.ChartChanged(); } }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            axisLabel.Attach(owner);
            axisLine.Attach(owner);
        }
    }

    /// <summary>
    /// 极坐标径向轴
    /// </summary>
    public class ChartRadiusAxis : ChartModel
    {
        double? min, max;
        /// <summary>最小值</summary>
        public double? Min { get => min; set => Set(ref min, value); }
        /// <summary>最大值</summary>
        public double? Max { get => max; set => Set(ref max, value); }

        int splitNumber = 5;
        /// <summary>
        /// 分割段数
        /// </summary>
        public int SplitNumber { get => splitNumber; set => Set(ref splitNumber, value); }

        bool show = true;
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

        ChartAxisLabel axisLabel = new ChartAxisLabel();
        /// <summary>
        /// 轴标签
        /// </summary>
        public ChartAxisLabel AxisLabel { get => axisLabel; set { axisLabel = value ?? new ChartAxisLabel(); Owner?.ChartChanged(); } }

        ChartSplitLine splitLine = new ChartSplitLine();
        /// <summary>
        /// 分隔线
        /// </summary>
        public ChartSplitLine SplitLine { get => splitLine; set { splitLine = value ?? new ChartSplitLine(); Owner?.ChartChanged(); } }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            axisLabel.Attach(owner);
            splitLine.Attach(owner);
        }
    }

    #endregion

    #region 枚举

    public enum ChartAlign { Left, Center, Right, Top, Bottom, Auto }
    public enum ChartOrient { Horizontal, Vertical }
    public enum ChartTrigger { Axis, Item }
    public enum ChartAxisPointerType { Line, Shadow }
    public enum ChartLegendPosition { Top, Bottom, Left, Right }
    public enum ChartLegendType { Plain, Scroll }
    public enum ChartLegendPagePosition { Start, End }
    public enum ChartLabelPosition
    {
        Top, Bottom, Left, Right, Center, Inside, InsideTop, InsideBottom, InsideLeft, InsideRight, Outside, Start, End, Radial, Tangential
    }
    public enum ChartLineType { Solid, Dashed, Dotted }

    #endregion
}
