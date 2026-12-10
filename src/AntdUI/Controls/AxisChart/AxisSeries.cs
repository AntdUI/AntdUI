// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AntdUI
{
    /// <summary>标记点形状。</summary>
    public enum MarkerShape
    {
        None = 0,
        Circle = 1,
        Square = 2,
        Diamond = 3
    }

    /// <summary>
    /// 一条折线系列。X/Y 用真实数据值（不要自己取对数），
    /// 对数换算由坐标轴负责。
    /// </summary>
    public class AxisSeries
    {
        public AxisSeries()
        {
            LineWidth = 2f;
            LineStyle = DashStyle.Solid;
            MarkerShape = MarkerShape.None;
            MarkerSize = 5f;
            Visible = true;
        }

        public AxisSeries(string name, double[] xs, double[] ys, Color color) : this()
        {
            Name = name;
            X = xs;
            Y = ys;
            Color = color;
        }

        /// <summary>系列名（图例用）。</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>X 数据（真实值）。</summary>
        public double[] X { get; set; } = new double[0];

        /// <summary>Y 数据（真实值）。</summary>
        public double[] Y { get; set; } = new double[0];

        public Color Color { get; set; }

        public float LineWidth { get; set; }

        public DashStyle LineStyle { get; set; }

        /// <summary>自定义虚线样式（LineStyle 为 Custom 时生效）。</summary>
        public float[]? DashPattern { get; set; }

        /// <summary>是否画折线。</summary>
        public bool ShowLine { get; set; } = true;

        /// <summary>是否画数据点标记。</summary>
        public bool ShowMarkers { get; set; }

        public MarkerShape MarkerShape { get; set; }

        public float MarkerSize { get; set; }

        public bool Visible { get; set; }

        /// <summary>挂在系列上的业务对象，事件里带回去用。</summary>
        public object? Tag { get; set; }

        internal int PointCount
        {
            get
            {
                if (X == null || Y == null) return 0;
                return Math.Min(X.Length, Y.Length);
            }
        }

        /// <summary>按 X 找到最接近的一个数据点（用于点选吸附）。</summary>
        internal int IndexOfNearestX(double x)
        {
            int count = PointCount;
            if (count == 0) return -1;

            int best = 0;
            double bestDistance = double.MaxValue;
            for (int i = 0; i < count; i++)
            {
                double d = Math.Abs(X[i] - x);
                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = i;
                }
            }
            return best;
        }

        internal Pen CreatePen(float scale)
        {
            var pen = new Pen(Color, Math.Max(0.5f, LineWidth * scale));
            pen.DashStyle = LineStyle;
            if (LineStyle == DashStyle.Custom && DashPattern != null && DashPattern.Length > 0)
                pen.DashPattern = DashPattern;
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            pen.LineJoin = LineJoin.Round;
            return pen;
        }
    }
}
