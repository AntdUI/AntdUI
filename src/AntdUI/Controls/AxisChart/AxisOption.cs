// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Drawing;

namespace AntdUI
{
    /// <summary>
    /// 一条坐标轴的配置：刻度类型、范围、标题、刻度策略、网格样式。
    /// 数据范围留空（null）时按系列数据自动计算。
    /// </summary>
    public class AxisOption
    {
        public AxisOption()
        {
            Scale = AxisScale.Linear;
            NumberFormat = "0.###";
            TickSeries = PreferredNumberSeries.R10;
            ShowLabels = true;
            ShowGrid = true;
            ShowMinorGrid = true;
            ShowAxisLine = true;
            ShowTickMarks = true;
            LabelGap = 6;
            TickLength = 4;
        }

        /// <summary>刻度类型：线性 / log10 / log2。</summary>
        public AxisScale Scale { get; set; }

        /// <summary>范围下限（数据值，不是对数值）。null = 按数据自动。</summary>
        public double? Min { get; set; }

        /// <summary>范围上限（数据值，不是对数值）。null = 按数据自动。</summary>
        public double? Max { get; set; }

        /// <summary>轴标题，例如「计算功率Pca/kW」。</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>轴标题字体，null 用主题字体。</summary>
        public Font? TitleFont { get; set; }

        /// <summary>刻度标签字体，null 用主题字体。</summary>
        public Font? LabelFont { get; set; }

        /// <summary>刻度数字格式（默认 "0.###"）。</summary>
        public string NumberFormat { get; set; }

        /// <summary>≥1000 时是否缩写为 1.25k（工程图常用）。</summary>
        public bool KiloSuffix { get; set; }

        /// <summary>完全自定义刻度文字；设置后忽略 NumberFormat。</summary>
        public Func<double, string>? Formatter { get; set; }

        /// <summary>
        /// 手工指定主刻度（数据值）。设置后不再自动生成，
        /// 例如 { 0.8, 1, 1.25, 1.6, 2, 2.5, ... }。
        /// </summary>
        public double[]? Ticks { get; set; }

        /// <summary>对数轴自动刻度用哪个优先数系（线性轴忽略）。</summary>
        public PreferredNumberSeries TickSeries { get; set; }

        /// <summary>主刻度最大数量；0 = 按像素长度自动决定密度。</summary>
        public int MaxMajorTicks { get; set; }

        /// <summary>是否显示刻度标签。</summary>
        public bool ShowLabels { get; set; }

        /// <summary>是否画主网格线。</summary>
        public bool ShowGrid { get; set; }

        /// <summary>是否画次网格线（对数轴的 2~9 细线）。</summary>
        public bool ShowMinorGrid { get; set; }

        /// <summary>是否画轴线。</summary>
        public bool ShowAxisLine { get; set; }

        /// <summary>是否画刻度短线。</summary>
        public bool ShowTickMarks { get; set; }

        /// <summary>刻度短线长度（像素）。</summary>
        public int TickLength { get; set; }

        /// <summary>标签与轴线的间距（像素）。</summary>
        public int LabelGap { get; set; }

        /// <summary>标签颜色，null 用主题次要文字色。</summary>
        public Color? LabelColor { get; set; }

        /// <summary>标题颜色，null 用主题文字色。</summary>
        public Color? TitleColor { get; set; }

        /// <summary>主网格颜色，null 用主题网格色。</summary>
        public Color? GridColor { get; set; }

        /// <summary>次网格颜色，null 用主题次网格色。</summary>
        public Color? MinorGridColor { get; set; }

        /// <summary>轴线颜色，null 用主题轴线色。</summary>
        public Color? AxisColor { get; set; }

        /// <summary>设置范围（数据值）。</summary>
        public void SetLimits(double min, double max)
        {
            if (double.IsNaN(min) || double.IsNaN(max)) return;
            if (max < min)
            {
                double t = min;
                min = max;
                max = t;
            }
            Min = min;
            Max = max;
        }

        /// <summary>恢复按数据自动计算范围。</summary>
        public void ClearLimits()
        {
            Min = null;
            Max = null;
        }

        /// <summary>把数据值格式化成刻度文字。</summary>
        public string Format(double value)
        {
            return FormatCore(value, double.NaN, double.NaN);
        }

        /// <summary>
        /// 按轴当前视野范围格式化刻度文字。同一根轴内统一采用一种记数法，
        /// 避免「160000」和「1E+6」混排（缩放后量级跨度大时尤其明显）。
        /// </summary>
        internal string Format(double value, double rangeMin, double rangeMax)
        {
            return FormatCore(value, rangeMin, rangeMax);
        }

        private string FormatCore(double value, double rangeMin, double rangeMax)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return string.Empty;
            if (Formatter != null) return Formatter(value);

            if (KiloSuffix && Math.Abs(value) >= 1000 && !UseScientific(value, rangeMin, rangeMax))
                return TrimNegativeZero((value / 1000.0).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)) + "k";

            if (UseScientific(value, rangeMin, rangeMax))
                return value.ToString("0.###E+0", System.Globalization.CultureInfo.InvariantCulture);

            string format = string.IsNullOrEmpty(NumberFormat) ? "0.###" : NumberFormat;
            return TrimNegativeZero(value.ToString(format, System.Globalization.CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// 是否改用科学记数。给了范围时按整根轴判断（量级跨度大就统一用科学记数），
        /// 没给范围时退回按单个值判断。
        /// </summary>
        private static bool UseScientific(double value, double rangeMin, double rangeMax)
        {
            double magnitude = Math.Abs(value);
            if (magnitude == 0) return false;

            if (double.IsNaN(rangeMin) || double.IsNaN(rangeMax))
                return magnitude >= 1e6 || magnitude < 1e-4;

            double axisMagnitude = Math.Max(Math.Abs(rangeMin), Math.Abs(rangeMax));
            if (axisMagnitude >= 1e6) return true;
            if (rangeMin > 0 && rangeMin < 1e-4) return true;
            return false;
        }

        /// <summary>把 -0 / -0.0 / -0.00 这类负零显示改成 0（刻度计算会产生 -1E-16 这种值）。</summary>
        private static string TrimNegativeZero(string text)
        {
            if (text.Length > 1 && text[0] == '-' && text.TrimStart('-', '0', '.').Length == 0) return text.Substring(1);
            return text;
        }

        internal AxisOption Clone()
        {
            return (AxisOption)MemberwiseClone();
        }
    }
}
