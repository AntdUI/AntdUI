// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Drawing;

namespace AntdUI
{
    /// <summary>一段数据范围（数据值）。</summary>
    internal sealed class AxisRange
    {
        public AxisRange(double min, double max)
        {
            Min = min;
            Max = max;
        }

        public double Min { get; set; }
        public double Max { get; set; }

        public double Span
        {
            get { return Max - Min; }
        }

        public AxisRange Clone()
        {
            return new AxisRange(Min, Max);
        }
    }

    /// <summary>
    /// 绘图区几何：绘图矩形、当前范围、刻度，以及「数据值 ↔ 像素」的换算。
    /// 每次重绘重新计算，鼠标交互直接复用最后一次的结果。
    /// </summary>
    internal sealed class AxisGeometry
    {
        public RectangleF PlotArea;
        public bool Valid;

        public AxisScale XScale = AxisScale.Linear;
        public AxisScale YScale = AxisScale.Linear;

        public double XMin, XMax, YMin, YMax;
        public double XT0, XT1, YT0, YT1;

        public AxisTicks XTicks = AxisTicks.Empty;
        public AxisTicks YTicks = AxisTicks.Empty;

        /// <summary>算出变换后的范围，避免每帧重复取对数。</summary>
        public void Prepare()
        {
            XT0 = AxisScaleUtil.Transform(XScale, XMin);
            XT1 = AxisScaleUtil.Transform(XScale, XMax);
            YT0 = AxisScaleUtil.Transform(YScale, YMin);
            YT1 = AxisScaleUtil.Transform(YScale, YMax);

            if (Math.Abs(XT1 - XT0) < 1e-12) XT1 = XT0 + 1e-12;
            if (Math.Abs(YT1 - YT0) < 1e-12) YT1 = YT0 + 1e-12;
        }

        public float XToPixel(double x)
        {
            double t = AxisScaleUtil.Transform(XScale, x);
            return (float)(PlotArea.Left + (t - XT0) / (XT1 - XT0) * PlotArea.Width);
        }

        public float YToPixel(double y)
        {
            double t = AxisScaleUtil.Transform(YScale, y);
            return (float)(PlotArea.Bottom - (t - YT0) / (YT1 - YT0) * PlotArea.Height);
        }

        public PointF ToPixel(double x, double y)
        {
            return new PointF(XToPixel(x), YToPixel(y));
        }

        /// <summary>
        /// 带保护的换算：把远超视野的点限制在视野外 3 个跨度内。
        /// 避免 1e300 这种数据把 GDI+ 坐标撑爆（也保证线段的走向还是对的）。
        /// </summary>
        public float XToPixelSafe(double x)
        {
            double t = AxisScaleUtil.Transform(XScale, x);
            double span = XT1 - XT0;
            double low = XT0 - span * 3;
            double high = XT1 + span * 3;
            if (t < low) t = low;
            if (t > high) t = high;
            return (float)(PlotArea.Left + (t - XT0) / (XT1 - XT0) * PlotArea.Width);
        }

        public float YToPixelSafe(double y)
        {
            double t = AxisScaleUtil.Transform(YScale, y);
            double span = YT1 - YT0;
            double low = YT0 - span * 3;
            double high = YT1 + span * 3;
            if (t < low) t = low;
            if (t > high) t = high;
            return (float)(PlotArea.Bottom - (t - YT0) / (YT1 - YT0) * PlotArea.Height);
        }

        public double PixelToX(float px)
        {
            double t = XT0 + (px - PlotArea.Left) / Math.Max(1e-6, PlotArea.Width) * (XT1 - XT0);
            return AxisScaleUtil.Inverse(XScale, t);
        }

        public double PixelToY(float py)
        {
            double t = YT0 + (PlotArea.Bottom - py) / Math.Max(1e-6, PlotArea.Height) * (YT1 - YT0);
            return AxisScaleUtil.Inverse(YScale, t);
        }

        public bool Contains(PointF p)
        {
            return PlotArea.Contains(p);
        }
    }
}
