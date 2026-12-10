// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;

namespace AntdUI
{
    /// <summary>坐标轴刻度类型。</summary>
    public enum AxisScale
    {
        /// <summary>线性坐标（等距）。</summary>
        Linear = 0,

        /// <summary>常用对数坐标（底 10）。机械行业选型图、功率-转速图基本都用它。</summary>
        Log10 = 1,

        /// <summary>以 2 为底的对数坐标（倍频程、频谱图）。</summary>
        Log2 = 2
    }

    /// <summary>
    /// 优先数系（GB/T 321 / ISO 3）。对数坐标上机械行业习惯按 R5/R10/R20 打刻度，
    /// 例如 1、1.25、1.6、2、2.5、3.15、4、5、6.3、8、10……
    /// </summary>
    public enum PreferredNumberSeries
    {
        /// <summary>不用优先数系（对数轴按 1-2-5 十进制打刻度）。</summary>
        None = 0,
        /// <summary>R5：1、1.6、2.5、4、6.3</summary>
        R5 = 5,
        /// <summary>R10：1、1.25、1.6、2、2.5、3.15、4、5、6.3、8</summary>
        R10 = 10,
        /// <summary>R20：1、1.12、1.25、1.4、1.6、1.8、2、2.24、2.5、2.8、3.15、3.55、4……</summary>
        R20 = 20,
        /// <summary>R40：最密的一档。</summary>
        R40 = 40
    }

    /// <summary>对数/线性坐标的换算工具（内部使用）。</summary>
    internal static class AxisScaleUtil
    {
        /// <summary>对数轴能接受的最小正数，用来兜住 0 与负数。</summary>
        public const double MinPositive = 1e-12;

        public static bool IsLog(AxisScale scale)
        {
            return scale != AxisScale.Linear;
        }

        /// <summary>数据值 → 变换值（对数轴取对数，线性轴原样返回）。</summary>
        public static double Transform(AxisScale scale, double value)
        {
            if (scale == AxisScale.Linear) return value;

            if (value < MinPositive) value = MinPositive;
            return scale == AxisScale.Log2 ? Math.Log(value, 2.0) : Math.Log10(value);
        }

        /// <summary>变换值 → 数据值。</summary>
        public static double Inverse(AxisScale scale, double transformed)
        {
            if (scale == AxisScale.Linear) return transformed;
            return scale == AxisScale.Log2 ? Math.Pow(2.0, transformed) : Math.Pow(10.0, transformed);
        }

        /// <summary>对数轴的底数。</summary>
        public static double LogBase(AxisScale scale)
        {
            return scale == AxisScale.Log2 ? 2.0 : 10.0;
        }

        /// <summary>把浮点误差抹掉（0.8*10 算出来会是 8.000000000000002）。</summary>
        public static double RoundSignificant(double value, int digits)
        {
            if (value == 0 || double.IsNaN(value) || double.IsInfinity(value)) return value;
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(Math.Abs(value))) - (digits - 1));
            return Math.Round(value / magnitude) * magnitude;
        }
    }

    /// <summary>优先数系取值表（以 1~10 为一个十倍程）。</summary>
    internal static class PreferredNumbers
    {
        private static readonly double[] R40 =
        {
            1.00, 1.06, 1.12, 1.18, 1.25, 1.32, 1.40, 1.50, 1.60, 1.70,
            1.80, 1.90, 2.00, 2.12, 2.24, 2.36, 2.50, 2.65, 2.80, 3.00,
            3.15, 3.35, 3.55, 3.75, 4.00, 4.25, 4.50, 4.75, 5.00, 5.30,
            5.60, 6.00, 6.30, 6.70, 7.10, 7.50, 8.00, 8.50, 9.00, 9.50
        };

        /// <summary>取指定数系在一个十倍程内的基数。</summary>
        public static double[] GetBaseValues(PreferredNumberSeries series)
        {
            int step;
            switch (series)
            {
                case PreferredNumberSeries.R5: step = 8; break;
                case PreferredNumberSeries.R10: step = 4; break;
                case PreferredNumberSeries.R20: step = 2; break;
                case PreferredNumberSeries.R40: step = 1; break;
                default: return new double[0];
            }

            var list = new List<double>(R40.Length / step + 1);
            for (int i = 0; i < R40.Length; i += step) list.Add(R40[i]);
            return list.ToArray();
        }

        /// <summary>在 [min,max] 区间内列出优先数（含各个十倍程）。</summary>
        public static List<double> InRange(double min, double max, PreferredNumberSeries series)
        {
            var result = new List<double>();
            double[] baseValues = GetBaseValues(series);
            if (baseValues.Length == 0 || max <= min || min <= 0) return result;

            int startExp = (int)Math.Floor(Math.Log10(min)) - 1;
            int endExp = (int)Math.Ceiling(Math.Log10(max)) + 1;

            for (int exp = startExp; exp <= endExp; exp++)
            {
                double factor = Math.Pow(10, exp);
                for (int i = 0; i < baseValues.Length; i++)
                {
                    double value = AxisScaleUtil.RoundSignificant(baseValues[i] * factor, 12);
                    if (value >= min * 0.999999 && value <= max * 1.000001) result.Add(value);
                }
            }

            result.Sort();
            return result;
        }

        /// <summary>数量太多时按 2 的倍数抽稀（R20 → R10 → R5），保持数系特征。</summary>
        public static double[] Thin(List<double> values, int maxCount)
        {
            if (values == null || values.Count == 0) return new double[0];
            if (maxCount <= 0 || values.Count <= maxCount) return values.ToArray();

            int stride = 1;
            while (values.Count / stride > maxCount && stride < 64) stride *= 2;

            var result = new List<double>();
            for (int i = 0; i < values.Count; i += stride) result.Add(values[i]);

            // 抽稀容易把最后一个刻度（如 250）丢掉，紧挨着就补回来
            double last = values[values.Count - 1];
            double keptLast = result[result.Count - 1];
            if (last > keptLast && last / keptLast < 1.8) result.Add(last);

            return result.ToArray();
        }
    }
}
