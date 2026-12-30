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
    /// 坐标轴（X 轴 / Y 轴 通用）
    /// </summary>
    public class ChartAxis : ChartModel
    {
        ChartAxisType type = ChartAxisType.Category;
        /// <summary>
        /// 轴类型：category 类目轴，value 数值轴
        /// </summary>
        public ChartAxisType Type { get => type; set => Set(ref type, value); }

        bool show = true;
        /// <summary>
        /// 是否显示轴
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

        ChartAxisPosition position = ChartAxisPosition.Bottom;
        /// <summary>
        /// 位置（X 轴：Top/Bottom；Y 轴：Left/Right）
        /// </summary>
        public ChartAxisPosition Position { get => position; set => Set(ref position, value); }

        string? name;
        /// <summary>
        /// 负责人（轴名称）
        /// </summary>
        public string? Name { get => name; set => Set(ref name, value); }

        ChartNameLocation nameLocation = ChartNameLocation.End;
        /// <summary>
        /// 轴名称位置
        /// </summary>
        public ChartNameLocation NameLocation { get => nameLocation; set => Set(ref nameLocation, value); }

        ChartTextStyle nameTextStyle = new ChartTextStyle(12);
        /// <summary>
        /// 轴名称样式
        /// </summary>
        public ChartTextStyle NameTextStyle { get => nameTextStyle; set { nameTextStyle = value ?? new ChartTextStyle(12); Owner?.ChartChanged(); } }

        float nameGap = 15F;
        /// <summary>
        /// 轴名称与轴线距离
        /// </summary>
        public float NameGap { get => nameGap; set => Set(ref nameGap, value); }

        double? min, max;
        /// <summary>
        /// 最小值（数值轴，null 自动）
        /// </summary>
        public double? Min { get => min; set => Set(ref min, value); }

        /// <summary>
        /// 最大值（数值轴，null 自动）
        /// </summary>
        public double? Max { get => max; set => Set(ref max, value); }

        int splitNumber = 5;
        /// <summary>
        /// 分割段数
        /// </summary>
        public int SplitNumber { get => splitNumber; set => Set(ref splitNumber, value); }

        List<string> data = new List<string>();
        /// <summary>
        /// 类目数据（类目轴）
        /// </summary>
        public List<string> Data { get => data; set => Set(ref data, value ?? new List<string>()); }

        bool? boundaryGap;
        /// <summary>
        /// 两边留白（类目轴默认 true，数值轴默认 false）
        /// </summary>
        public bool? BoundaryGap { get => boundaryGap; set => Set(ref boundaryGap, value); }

        bool inverse;
        /// <summary>
        /// 反向
        /// </summary>
        public bool Inverse { get => inverse; set => Set(ref inverse, value); }

        ChartAxisLine axisLine = new ChartAxisLine();
        /// <summary>
        /// 轴线
        /// </summary>
        public ChartAxisLine AxisLine { get => axisLine; set { axisLine = value ?? new ChartAxisLine(); Owner?.ChartChanged(); } }

        ChartAxisTick axisTick = new ChartAxisTick();
        /// <summary>
        /// 刻度
        /// </summary>
        public ChartAxisTick AxisTick { get => axisTick; set { axisTick = value ?? new ChartAxisTick(); Owner?.ChartChanged(); } }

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

        ChartSplitArea splitArea = new ChartSplitArea();
        /// <summary>
        /// 分隔区域
        /// </summary>
        public ChartSplitArea SplitArea { get => splitArea; set { splitArea = value ?? new ChartSplitArea(); Owner?.ChartChanged(); } }

        public ChartAxis() : this(ChartAxisType.Category) { }
        public ChartAxis(ChartAxisType type)
        {
            this.type = type;
        }

        /// <summary>
        /// 设置类目数据
        /// </summary>
        public ChartAxis SetData(params string[] items)
        {
            data.Clear();
            data.AddRange(items);
            Owner?.ChartChanged();
            return this;
        }

        /// <summary>
        /// 轴线是否显示（ECharts：数值轴在存在类目轴时默认隐藏，无类目轴时显示）
        /// </summary>
        internal static bool AxisLineVisible(ChartAxis axis, bool hasCategory)
            => axis.AxisLine.ShowSet ? axis.AxisLine.Show : (axis.Type == ChartAxisType.Category || !hasCategory);

        /// <summary>
        /// 刻度是否可见（数值轴在存在类目轴时默认隐藏；类目轴默认不显示，对齐标签时自动显示）
        /// </summary>
        internal static bool TickVisible(ChartAxis axis, bool hasCategory = true)
            => axis.AxisTick.AlignWithLabel || (axis.AxisTick.ShowSet ? axis.AxisTick.Show : (axis.Type == ChartAxisType.Value && !hasCategory));

        /// <summary>
        /// 分隔线是否显示（类目轴默认隐藏，数值轴默认显示）
        /// </summary>
        internal static bool SplitLineVisible(ChartAxis axis)
            => axis.SplitLine.ShowSet ? axis.SplitLine.Show : axis.Type == ChartAxisType.Value;

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            nameTextStyle.Attach(owner);
            axisLine.Attach(owner);
            axisTick.Attach(owner);
            axisLabel.Attach(owner);
            splitLine.Attach(owner);
            splitArea.Attach(owner);
        }
    }

    /// <summary>
    /// 轴线
    /// </summary>
    public class ChartAxisLine : ChartModel
    {
        bool show = true;
        internal bool ShowSet;
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Show { get => show; set { ShowSet = true; Set(ref show, value); } }

        Color? color;
        /// <summary>
        /// 颜色
        /// </summary>
        public Color? Color { get => color; set => Set(ref color, value); }

        float width = 1F;
        /// <summary>
        /// 宽度
        /// </summary>
        public float Width { get => width; set => Set(ref width, value); }
    }

    /// <summary>
    /// 轴刻度
    /// </summary>
    public class ChartAxisTick : ChartModel
    {
        bool show = true;
        internal bool ShowSet;
        /// <summary>
        /// 是否显示（默认自动：数值轴无类目轴时显示，类目轴需配合 AlignWithLabel）
        /// </summary>
        public bool Show { get => show; set { ShowSet = true; Set(ref show, value); } }

        bool alignWithLabel;
        /// <summary>
        /// 刻度与标签对齐（类目轴）
        /// </summary>
        public bool AlignWithLabel { get => alignWithLabel; set => Set(ref alignWithLabel, value); }

        float length = 5F;
        /// <summary>
        /// 刻度长度
        /// </summary>
        public float Length { get => length; set => Set(ref length, value); }

        Color? color;
        /// <summary>
        /// 颜色
        /// </summary>
        public Color? Color { get => color; set => Set(ref color, value); }
    }

    /// <summary>
    /// 轴标签
    /// </summary>
    public class ChartAxisLabel : ChartModel
    {
        bool show = true;
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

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
        {
            get => fontSize;
            set => Set(ref fontSize, value);
        }

        float rotate;
        /// <summary>
        /// 旋转角度
        /// </summary>
        public float Rotate { get => rotate; set => Set(ref rotate, value); }

        int? interval;
        /// <summary>
        /// 标签间隔（null 自动，0 显示全部）
        /// </summary>
        public int? Interval { get => interval; set => Set(ref interval, value); }

        bool inside;
        /// <summary>
        /// 朝内
        /// </summary>
        public bool Inside { get => inside; set => Set(ref inside, value); }

        float margin = 8F;
        /// <summary>
        /// 与轴线距离
        /// </summary>
        public float Margin { get => margin; set => Set(ref margin, value); }

        /// <summary>
        /// 自定义格式（值，索引）
        /// </summary>
        public Func<double, int, string?>? Formatter;
    }

    /// <summary>
    /// 分隔线
    /// </summary>
    public class ChartSplitLine : ChartModel
    {
        bool show = true;
        internal bool ShowSet;
        /// <summary>
        /// 是否显示（默认自动：数值轴显示，类目轴隐藏）
        /// </summary>
        public bool Show { get => show; set { ShowSet = true; Set(ref show, value); } }

        ChartLineStyle lineStyle = new ChartLineStyle { Color = Color.FromArgb(224, 230, 241), Width = 1F };
        /// <summary>
        /// 线样式
        /// </summary>
        public ChartLineStyle LineStyle { get => lineStyle; set { lineStyle = value ?? new ChartLineStyle(); Owner?.ChartChanged(); } }

        internal override void Attach(ChartV2 owner)
        {
            Owner = owner;
            lineStyle.Attach(owner);
        }
    }

    /// <summary>
    /// 分隔区域
    /// </summary>
    public class ChartSplitArea : ChartModel
    {
        bool show;
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Show { get => show; set => Set(ref show, value); }

        Color[]? colors;
        /// <summary>
        /// 交替颜色
        /// </summary>
        public Color[]? Colors { get => colors; set => Set(ref colors, value); }
    }

    /// <summary>
    /// 线样式
    /// </summary>
    public class ChartLineStyle : ChartModel
    {
        Color? color;
        /// <summary>
        /// 颜色
        /// </summary>
        public Color? Color { get => color; set => Set(ref color, value); }

        float width = 2F;
        /// <summary>
        /// 宽度
        /// </summary>
        public float Width { get => width; set => Set(ref width, value); }

        ChartLineType type = ChartLineType.Solid;
        /// <summary>
        /// 线型
        /// </summary>
        public ChartLineType Type { get => type; set => Set(ref type, value); }

        float opacity = 1F;
        /// <summary>
        /// 透明度
        /// </summary>
        public float Opacity { get => opacity; set => Set(ref opacity, value); }
    }

    public enum ChartAxisType { Category, Value }
    public enum ChartAxisPosition { Top, Bottom, Left, Right }
    public enum ChartNameLocation { Start, Middle, End }
}
