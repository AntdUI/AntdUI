// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;

namespace AntdUI
{
    /// <summary>一次刻度计算的结果（主/次刻度的数据值）。</summary>
    internal sealed class AxisTicks
    {
        public static readonly AxisTicks Empty = new AxisTicks(new double[0], new double[0]);

        public AxisTicks(double[] major, double[] minor)
        {
            Major = major ?? new double[0];
            Minor = minor ?? new double[0];
        }

        public double[] Major { get; private set; }
        public double[] Minor { get; private set; }
    }

    /// <summary>按轴配置与像素长度生成刻度。</summary>
    internal static class TickGenerator
    {
        /// <summary>线性轴每个主刻度大致占用的像素（自动密度用）。</summary>
        private const float PixelsPerTick = 58f;

        /// <summary>对数轴每个主刻度至少占用的像素（自动密度用）。</summary>
        private const float LogPixelsPerTick = 26f;

        public static AxisTicks Create(AxisOption axis, double min, double max, float pixelLength)
        {
            return Create(axis, min, max, pixelLength, 0f);
        }

        /// <param name="minSpacing">相邻刻度标签的最小像素间距（按字体高度算），0 = 用默认值。</param>
        public static AxisTicks Create(AxisOption axis, double min, double max, float pixelLength, float minSpacing)
        {
            if (axis == null) return AxisTicks.Empty;
            if (double.IsNaN(min) || double.IsNaN(max) || max <= min) return AxisTicks.Empty;
            if (pixelLength < 20) pixelLength = 20;

            if (axis.Scale == AxisScale.Linear) return CreateLinear(axis, min, max, pixelLength, minSpacing);
            return CreateLog(axis, min, max, pixelLength, minSpacing);
        }

        #region 线性轴

        private static AxisTicks CreateLinear(AxisOption axis, double min, double max, float pixelLength, float minSpacing)
        {
            if (axis.Ticks != null && axis.Ticks.Length > 0)
            {
                var explicitTicks = Filter(axis.Ticks, min, max);
                return new AxisTicks(explicitTicks, BuildLinearMinor(explicitTicks, min, max));
            }

            float spacing = Math.Max(PixelsPerTick, minSpacing * 2.6f);
            int target = axis.MaxMajorTicks > 0
                ? axis.MaxMajorTicks
                : Math.Max(2, (int)(pixelLength / spacing));

            double step = NiceStep((max - min) / target);
            double start = Math.Ceiling(min / step - 1e-9) * step;

            var major = new List<double>();
            for (double v = start; v <= max + step * 1e-6 && major.Count < 500; v += step)
            {
                double value = AxisScaleUtil.RoundSignificant(v, 12);
                if (value >= min - step * 1e-6) major.Add(value);
            }

            double minorStep = step / MinorDivisions(step);
            var minor = new List<double>();
            for (double v = Math.Ceiling(min / minorStep) * minorStep; v <= max; v += minorStep)
                minor.Add(AxisScaleUtil.RoundSignificant(v, 12));

            return new AxisTicks(major.ToArray(), minor.ToArray());
        }

        /// <summary>把原始步长规整成 1/2/5 × 10^n。</summary>
        private static double NiceStep(double raw)
        {
            if (raw <= 0 || double.IsNaN(raw) || double.IsInfinity(raw)) return 1;
            double exponent = Math.Floor(Math.Log10(raw));
            double fraction = raw / Math.Pow(10, exponent);

            double nice;
            if (fraction <= 1.0) nice = 1;
            else if (fraction <= 2.0) nice = 2;
            else if (fraction <= 5.0) nice = 5;
            else nice = 10;

            return nice * Math.Pow(10, exponent);
        }

        private static int MinorDivisions(double step)
        {
            double exponent = Math.Floor(Math.Log10(step));
            double fraction = Math.Round(step / Math.Pow(10, exponent), 3);
            if (Math.Abs(fraction - 2) < 0.01) return 4;
            if (Math.Abs(fraction - 5) < 0.01) return 5;
            return 5;
        }

        private static double[] BuildLinearMinor(double[] major, double min, double max)
        {
            if (major.Length < 2) return new double[0];
            double step = major[1] - major[0];
            if (step <= 0) return new double[0];

            double minorStep = step / 5;
            var minor = new List<double>();
            for (double v = Math.Ceiling(min / minorStep) * minorStep; v <= max; v += minorStep)
                minor.Add(AxisScaleUtil.RoundSignificant(v, 12));
            return minor.ToArray();
        }

        #endregion

        #region 对数轴

        private static AxisTicks CreateLog(AxisOption axis, double min, double max, float pixelLength, float minSpacing)
        {
            // 对数轴必须落在正数域；min 若是 0（缩放时下溢）会让 Log10 得到 -∞，
            // 转 int 后变 int.MinValue，刻度循环会跑几十亿次把界面卡死，这里先兜住。
            if (!(min > 0) || !(max > 0) || double.IsInfinity(min) || double.IsInfinity(max))
                return AxisTicks.Empty;

            // 1) 手工刻度优先
            if (axis.Ticks != null && axis.Ticks.Length > 0)
                return new AxisTicks(Filter(axis.Ticks, min, max), BuildLogMinor(min, max));

            // 2) 优先数系（机械行业默认）
            if (axis.TickSeries != PreferredNumberSeries.None)
            {
                List<double> values = PreferredNumbers.InRange(min, max, axis.TickSeries);
                if (values.Count >= 2)
                {
                    float spacing = Math.Max(LogPixelsPerTick, minSpacing);
                    int maxCount = axis.MaxMajorTicks > 0
                        ? axis.MaxMajorTicks
                        : Math.Max(2, (int)(pixelLength / spacing));
                    return new AxisTicks(PreferredNumbers.Thin(values, maxCount), BuildLogMinor(min, max));
                }
            }

            // 3) 兜底：十进制数量级 + （跨度小时）2、5 倍数
            double logMin = Math.Log10(min);
            double logMax = Math.Log10(max);
            if (double.IsNaN(logMin) || double.IsNaN(logMax)) return AxisTicks.Empty;

            int startExp = ClampExponent(Math.Floor(logMin));
            int endExp = ClampExponent(Math.Ceiling(logMax));
            bool dense = logMax - logMin <= 1.6;

            var major = new List<double>();
            for (int exp = startExp; exp <= endExp && major.Count < 1000; exp++)
            {
                double decade = Math.Pow(10, exp);
                if (double.IsInfinity(decade) || decade <= 0) break;
                if (dense)
                {
                    for (int m = 1; m <= 9; m++)
                    {
                        double v = decade * m;
                        if (v >= min * 0.999999 && v <= max * 1.000001) major.Add(v);
                    }
                }
                else
                {
                    double[] multiples = { 1, 2, 5 };
                    foreach (double m in multiples)
                    {
                        double v = decade * m;
                        if (v >= min * 0.999999 && v <= max * 1.000001) major.Add(v);
                    }
                }
            }

            major.Sort();
            return new AxisTicks(major.ToArray(), BuildLogMinor(min, max));
        }

        /// <summary>十倍程指数允许的范围（10^±300 仍在 double 表示范围内）。</summary>
        private const int MaxExponent = 300;

        /// <summary>先把指数夹到可表示范围再转 int，避免 (int)(-∞) = int.MinValue 造成的天文数字循环。</summary>
        private static int ClampExponent(double value)
        {
            if (double.IsNaN(value)) return 0;
            if (value > MaxExponent) return MaxExponent;
            if (value < -MaxExponent) return -MaxExponent;
            return (int)value;
        }

        /// <summary>对数轴次刻度：每个十倍程内的 2~9。</summary>
        private static double[] BuildLogMinor(double min, double max)
        {
            var minor = new List<double>();
            if (!(min > 0) || !(max > 0)) return minor.ToArray();

            double logMin = Math.Log10(min);
            double logMax = Math.Log10(max);
            if (double.IsNaN(logMin) || double.IsNaN(logMax)) return minor.ToArray();

            int startExp = ClampExponent(Math.Floor(logMin) - 1);
            int endExp = ClampExponent(Math.Ceiling(logMax));

            for (int exp = startExp; exp <= endExp && minor.Count < 2000; exp++)
            {
                double decade = Math.Pow(10, exp);
                if (double.IsInfinity(decade) || decade <= 0) break;
                for (int m = 2; m <= 9; m++)
                {
                    double v = decade * m;
                    if (v >= min * 1.000001 && v <= max * 0.999999) minor.Add(v);
                }
            }
            return minor.ToArray();
        }

        #endregion

        private static double[] Filter(double[] values, double min, double max)
        {
            var list = new List<double>(values.Length);
            foreach (double v in values)
            {
                if (double.IsNaN(v) || double.IsInfinity(v)) continue;
                if (v < min * 0.999999 || v > max * 1.000001) continue;
                list.Add(v);
            }
            list.Sort();
            return list.ToArray();
        }
    }
}
