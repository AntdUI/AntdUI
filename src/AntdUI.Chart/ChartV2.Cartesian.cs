// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AntdUI
{
    /// <summary>
    /// Chart V2 渲染：笛卡尔坐标系（折线/柱状/散点、多 Y 轴、markArea、markLine、dataZoom）
    /// </summary>
    public partial class ChartV2
    {
        #region 刻度

        static double NiceNum(double x, bool round)
        {
            if (x <= 0 || double.IsNaN(x) || double.IsInfinity(x)) return 1;
            double exp = Math.Floor(Math.Log10(x)), f = x / Math.Pow(10, exp), nf;
            if (round) { if (f < 1.5) nf = 1; else if (f < 3) nf = 2; else if (f < 7) nf = 5; else nf = 10; }
            else { if (f <= 1) nf = 1; else if (f <= 2) nf = 2; else if (f <= 5) nf = 5; else nf = 10; }
            return nf * Math.Pow(10, exp);
        }

        static void NiceScale(double min, double max, int split, out double lo, out double hi, out double interval)
        {
            if (double.IsNaN(min) || double.IsNaN(max) || double.IsInfinity(min) || double.IsInfinity(max)) { min = 0; max = 1; }
            if (max - min < 1e-12)
            {
                if (Math.Abs(min) < 1e-12) { min = 0; max = 1; }
                else { double d = Math.Abs(min) * .5; min -= d; max += d; }
            }
            double range = NiceNum(max - min, false);
            interval = NiceNum(range / Math.Max(1, split), true);
            lo = Math.Floor(min / interval) * interval;
            hi = Math.Ceiling(max / interval) * interval;
            if (lo == 0) lo = 0; // 消除 -0
            if (hi - lo < interval * .5) hi = lo + interval;
        }

        static string FormatTick(double v, double interval)
        {
            if (interval >= 1) return v.ToString("#,0");
            int dec = (int)Math.Ceiling(-Math.Log10(interval));
            if (dec < 0) dec = 0; if (dec > 6) dec = 6;
            return v.ToString("#,0." + new string('0', dec));
        }

        #endregion

        sealed class CartSeries
        {
            public ChartSeries Series = null!;
            public int Index;
            public double[] Top = new double[0], Base = new double[0], TopN = new double[0], BaseN = new double[0];
            public int Group;
        }

        internal sealed class CartScale
        {
            public bool Horizontal;
            public bool IsCategoryX;
            public RectangleF Plot;
            public double D0, D1;
            public int Count;
            public double VMin, VMax;
            public double[] YMin = new double[0], YMax = new double[0];
            public float IndexPos(int i, ChartV2 c) => Horizontal ? Plot.Top + (float)((i - D0) / (D1 - D0) * Plot.Height) : Plot.Left + (float)((i - D0) / (D1 - D0) * Plot.Width);
            public float ValuePos(double v, int axis, ChartV2 c)
            {
                double min = VMin, max = VMax;
                if (!Horizontal)
                {
                    if (axis >= 0 && axis < YMin.Length) { min = YMin[axis]; max = YMax[axis]; }
                    return (float)(Plot.Bottom - (v - min) / (max - min) * Plot.Height);
                }
                return (float)(Plot.Left + (v - min) / (max - min) * Plot.Width);
            }
        }

        CartScale? cartScale;
        List<CartSeries> cartInfos = new List<CartSeries>();

        CartSeries? FindCartInfo(ChartSeries series)
        {
            for (int i = 0; i < cartInfos.Count; i++) if (ReferenceEquals(cartInfos[i].Series, series)) return cartInfos[i];
            return null;
        }

        internal void FillHoverPoints(int index)
        {
            hoverPoints.Clear();
            var sc = cartScale;
            if (sc == null || index < 0) return;
            var p = sc.Plot;
            foreach (var s in option.Series)
            {
                if (!s.Selected || index >= s.Data.Count || IsPolar(s, option)) continue;
                if (s.Type != ChartSeriesType.Line && s.Type != ChartSeriesType.Bar && s.Type != ChartSeriesType.Scatter) continue;
                var d = s.Data[index];
                if (!d.Value.HasValue) continue;
                if (s.Type == ChartSeriesType.Bar) continue;
                // 堆叠折线取累计值，保证悬停标记与折线位置一致
                double val = d.Value.Value;
                if (s.Type == ChartSeriesType.Line && s.Stack != null)
                {
                    var info = FindCartInfo(s);
                    if (info != null && index < info.Top.Length) val = val >= 0 ? info.Top[index] : -info.TopN[index];
                }
                float x, y;
                if (s.Type == ChartSeriesType.Scatter && !sc.IsCategoryX)
                {
                    if (!d.X.HasValue) continue;
                    x = sc.ValuePos(d.X.Value, 0, this); y = sc.ValuePos(val, s.YAxisIndex, this);
                }
                else if (sc.Horizontal) { x = sc.ValuePos(val, s.YAxisIndex, this); y = sc.IndexPos(index, this); }
                else { x = sc.IndexPos(index, this); y = sc.ValuePos(val, s.YAxisIndex, this); }
                if (x < p.Left - 2 || x > p.Right + 2 || y < p.Top - 2 || y > p.Bottom + 2) continue;
                hoverPoints.Add(new ChartHoverPoint(new PointF(x, y), SeriesColor(option.Series.IndexOf(s), s), s.Type == ChartSeriesType.Scatter ? (float)(d.Size ?? s.SymbolSize) / 2 : (float)s.SymbolSize / 2));
            }
        }

        #region 渲染

        internal void RenderCartesian(Canvas g, RectangleF area, List<ChartSeries> seriesList, float anim)
        {
            var xa = option.XAxis;
            if (option.YAxes.Count == 0) option.YAxes.Add(new ChartAxis(ChartAxisType.Value));
            var yAxis = option.YAxes;
            var dz = option.DataZoom;
            bool zoom = dz != null && dz.Show;

            bool horizontal = xa.Type == ChartAxisType.Value && yAxis[0].Type == ChartAxisType.Category;
            bool hasScatterValueX = xa.Type == ChartAxisType.Value && !horizontal;
            var catAxis = horizontal ? yAxis[0] : (xa.Type == ChartAxisType.Category ? xa : null);

            // 系列信息
            var infos = new List<CartSeries>();
            int n = 0;
            foreach (var s in seriesList)
            {
                var info = new CartSeries { Series = s, Index = option.Series.IndexOf(s) };
                infos.Add(info);
                if (s.Data.Count > n) n = s.Data.Count;
            }
            if (catAxis != null && catAxis.Data.Count > n) n = catAxis.Data.Count;
            if (n == 0) { cartInfos = infos; DrawText(g, "无数据显示", new ChartTextStyle(12) { Color = Style.Get(Colour.TextQuaternary) }, area, ChartAlign.Center); return; }
            cartInfos = infos;

            // 索引域
            bool gap = catAxis != null && (catAxis.BoundaryGap ?? true);
            double d0 = gap ? -.5 : 0, d1 = gap ? n - .5 : Math.Max(0, n - 1);
            if (d1 - d0 < 1e-9) d1 = d0 + 1;
            if (zoom && catAxis != null)
            {
                float s = dz!.Start / 100, e = dz.End / 100;
                double span = d1 - d0;
                d0 = d0 + span * s; d1 = d1 - span * (1 - e);
            }
            if (catAxis != null && catAxis.Inverse)
            {
                double full0 = gap ? -.5 : 0, full1 = gap ? n - .5 : Math.Max(0, n - 1);
                double o0 = d0, o1 = d1;
                d0 = full0 + (full1 - o1); d1 = full0 + (full1 - o0);
            }

            // 堆叠
            var stacks = new Dictionary<string, CartSeries>();
            foreach (var info in infos)
            {
                int len = info.Series.Data.Count;
                info.Top = new double[len]; info.Base = new double[len]; info.TopN = new double[len]; info.BaseN = new double[len];
                bool stacked = info.Series.Stack != null && (info.Series.Type == ChartSeriesType.Bar || info.Series.Type == ChartSeriesType.Line) && !hasScatterValueX;
                if (stacked && stacks.TryGetValue(info.Series.Stack!, out var prev))
                {
                    Array.Copy(prev.Top, info.Base, len); Array.Copy(prev.TopN, info.BaseN, len);
                }
                for (int i = 0; i < len; i++)
                {
                    var v = info.Series.Data[i].Value;
                    if (!v.HasValue) { info.Top[i] = info.Base[i]; info.TopN[i] = info.BaseN[i]; continue; }
                    if (v >= 0) info.Top[i] = info.Base[i] + v.Value; else info.TopN[i] = info.BaseN[i] - v.Value;
                }
                if (stacked) stacks[info.Series.Stack!] = info;
            }

            // 数值轴范围
            var yAxesUsed = new List<int>();
            bool useStack = !hasScatterValueX;
            double vmin = double.MaxValue, vmax = double.MinValue;
            if (horizontal)
            {
                foreach (var info in infos)
                {
                    if (info.Series.Type == ChartSeriesType.Bar || info.Series.Type == ChartSeriesType.Line)
                        for (int i = 0; i < info.Top.Length; i++) { vmin = Math.Min(vmin, Math.Min(info.Base[i], info.Top[i])); vmax = Math.Max(vmax, Math.Max(info.Base[i], info.Top[i])); }
                    else foreach (var d in info.Series.Data) if (d.Value.HasValue) { vmin = Math.Min(vmin, d.Value.Value); vmax = Math.Max(vmax, d.Value.Value); }
                    foreach (var d in info.Series.Data) if (d.X.HasValue) { vmin = Math.Min(vmin, d.X.Value); vmax = Math.Max(vmax, d.X.Value); }
                }
                if (infos.Count > 0 && infos[0].Series.Type == ChartSeriesType.Bar) { vmin = Math.Min(vmin, 0); vmax = Math.Max(vmax, 0); }
            }
            if (xa.Type == ChartAxisType.Value)
            {
                foreach (var info in infos)
                {
                    if (info.Series.Type == ChartSeriesType.Scatter) foreach (var d in info.Series.Data) if (d.X.HasValue) { vmin = Math.Min(vmin, d.X.Value); vmax = Math.Max(vmax, d.X.Value); }
                    else if (horizontal && info.Series.Type != ChartSeriesType.Scatter)
                    {
                        for (int i = 0; i < info.Top.Length; i++) { vmin = Math.Min(vmin, Math.Min(info.Base[i], info.Top[i])); vmax = Math.Max(vmax, Math.Max(info.Base[i], info.Top[i])); }
                    }
                }
                if (horizontal) { vmin = Math.Min(vmin, 0); vmax = Math.Max(vmax, 0); }
            }
            double xDomain0 = vmin, xDomain1 = vmax;
            if (zoom && xa.Type == ChartAxisType.Value)
            {
                double span = xDomain1 - xDomain0;
                xDomain0 += span * dz!.Start / 100; xDomain1 -= span * (1 - dz.End / 100);
            }
            // 若 X 为数值轴而未得到范围
            if (xa.Type == ChartAxisType.Value && (double.IsInfinity(xDomain0) || xDomain1 - xDomain0 < 1e-12)) { xDomain0 = 0; xDomain1 = Math.Max(1, xDomain1); }

            // Y 轴范围（每个 Y 轴）
            foreach (var info in infos) if (!yAxesUsed.Contains(info.Series.YAxisIndex)) yAxesUsed.Add(info.Series.YAxisIndex);
            int yCount = Math.Max(yAxesUsed.Count, 1);
            var yMin = new double[yCount]; var yMax = new double[yCount]; var yInterval = new double[yCount];
            var xInterval = 1.0;
            if (horizontal) NiceScale(xa.Min ?? xDomain0, xa.Max ?? xDomain1, xa.SplitNumber, out xDomain0, out xDomain1, out xInterval);
            else if (xa.Type == ChartAxisType.Value)
            {
                NiceScale(xa.Min ?? xDomain0, xa.Max ?? xDomain1, xa.SplitNumber, out xDomain0, out xDomain1, out xInterval);
                if (xa.Min.HasValue) xDomain0 = xa.Min.Value;
                if (xa.Max.HasValue) xDomain1 = xa.Max.Value;
            }
            for (int k = 0; k < yCount; k++)
            {
                var axis = option.GetYAxis(yAxesUsed.Count > 0 ? yAxesUsed[k] : k);
                double lo = double.MaxValue, hi = double.MinValue;
                if (horizontal)
                {
                    // 横向柱状图：Y 为类目轴，不计算数值范围
                    lo = 0; hi = 1;
                }
                else
                {
                    foreach (var info in infos)
                    {
                        if (info.Series.YAxisIndex != (yAxesUsed.Count > 0 ? yAxesUsed[k] : k)) continue;
                        if (info.Series.Type == ChartSeriesType.Bar || info.Series.Type == ChartSeriesType.Line)
                        {
                            for (int i = 0; i < info.Top.Length; i++)
                            {
                                lo = Math.Min(lo, Math.Min(info.Base[i], info.Top[i])); hi = Math.Max(hi, Math.Max(info.Base[i], info.Top[i]));
                                lo = Math.Min(lo, Math.Min(-info.BaseN[i], -info.TopN[i])); hi = Math.Max(hi, Math.Max(-info.BaseN[i], -info.TopN[i]));
                            }
                        }
                        else foreach (var d in info.Series.Data) if (d.Value.HasValue) { lo = Math.Min(lo, d.Value.Value); hi = Math.Max(hi, d.Value.Value); }
                        if (info.Series.Type == ChartSeriesType.Bar || info.Series.AreaStyle != null) { lo = Math.Min(lo, 0); hi = Math.Max(hi, 0); }
                    }
                    if (lo > hi) { lo = 0; hi = 1; }
                    NiceScale(axis.Min ?? lo, axis.Max ?? hi, axis.SplitNumber, out yMin[k], out yMax[k], out yInterval[k]);
                    if (axis.Min.HasValue) yMin[k] = axis.Min.Value;
                    if (axis.Max.HasValue) yMax[k] = axis.Max.Value;
                    if (yMax[k] - yMin[k] < 1e-12) yMax[k] = yMin[k] + 1;
                }
            }

            // 滑动条预留
            bool slider = zoom && dz!.Slider;
            if (slider) area.Height -= ScrollBar.SIZE;

            // 布局：grid 偏移 + 标签测量（containLabel 时标签包含在 grid 区域内）
            float dpi = Dpi;
            var grid = option.Grid;
            var axisText = new ChartTextStyle(12);
            float gl = grid.Left.IsAuto ? (grid.ContainLabel ? 0F : .07F * area.Width) : grid.Left.Resolve(area.Width, dpi);
            float gr = grid.Right.IsAuto ? (grid.ContainLabel ? 0F : .07F * area.Width) : grid.Right.Resolve(area.Width, dpi);
            float gt = grid.Top.IsAuto ? (grid.ContainLabel ? 0F : .1F * area.Height) : grid.Top.Resolve(area.Height, dpi);
            float gb = grid.Bottom.IsAuto ? (grid.ContainLabel ? 0F : .12F * area.Height) : grid.Bottom.Resolve(area.Height, dpi);
            float pl = 0F, pr = 0F, pt = 0F, pb = 0F;
            if (grid.ContainLabel)
            {
                pl = 8 * dpi; pr = 8 * dpi; pt = 12 * dpi; pb = 8 * dpi;
                if (horizontal)
                {
                    float tickB = ChartAxis.TickVisible(xa, true) ? xa.AxisTick.Length * dpi : 0F;
                    pb += MeasureText(g, FormatTick(xDomain1, xInterval), axisText).Height + xa.AxisLabel.Margin * dpi + tickB + 5 * dpi;
                    float wl = 0;
                    foreach (var lb in catAxis!.Data) wl = Math.Max(wl, MeasureText(g, lb, TextStyleOf(catAxis.AxisLabel)).Width);
                    if (catAxis.Show && catAxis.AxisLabel.Show)
                    {
                        float wlMargin = catAxis.AxisLabel.Margin * dpi;
                        float wlTick = ChartAxis.TickVisible(catAxis, false) ? catAxis.AxisTick.Length * dpi : 0F;
                        pl = Math.Max(pl, wl + wlMargin + wlTick + 4 * dpi);
                    }
                    if (xa.Name != null) pr += MeasureText(g, xa.Name, xa.NameTextStyle).Width + xa.NameGap * dpi;
                }
                else
                {
                    float wl = 0, wr = 0, sideMargin = 0F;
                    for (int k = 0; k < yCount; k++)
                    {
                        var axis = option.GetYAxis(yAxesUsed.Count > 0 ? yAxesUsed[k] : k);
                        if (!axis.Show || !axis.AxisLabel.Show) continue;
                        var ticks = Ticks(yMin[k], yMax[k], yInterval[k]);
                        float w = 0;
                        foreach (var t in ticks)
                        {
                            var lb = axis.AxisLabel.Formatter != null ? axis.AxisLabel.Formatter(t, 0) : FormatTick(t, yInterval[k]);
                            w = Math.Max(w, MeasureText(g, lb, TextStyleOf(axis.AxisLabel)).Width);
                        }
                        float m = axis.AxisLabel.Margin * dpi + (ChartAxis.TickVisible(axis, xa.Type == ChartAxisType.Category) ? axis.AxisTick.Length * dpi : 0F) + 4 * dpi;
                        if (IsRightAxis(axis, k, yCount)) { wr = Math.Max(wr, w); sideMargin = Math.Max(sideMargin, m); }
                        else { wl = Math.Max(wl, w); sideMargin = Math.Max(sideMargin, m); }
                        if (axis.Name != null && axis.Position == ChartAxisPosition.Left) pt = Math.Max(pt, MeasureText(g, axis.Name, axis.NameTextStyle).Height + axis.NameGap * dpi);
                    }
                    if (wl > 0) pl = Math.Max(pl, wl + sideMargin);
                    if (wr > 0) pr = Math.Max(pr, wr + sideMargin);
                    // 顶部刻度标签半高
                    var y0 = option.GetYAxis(yAxesUsed.Count > 0 ? yAxesUsed[0] : 0);
                    pt = Math.Max(pt, MeasureText(g, "0", TextStyleOf(y0.AxisLabel)).Height * .5F + 5 * dpi);
                    // X 轴
                    var xl = xa.AxisLabel;
                    if (xa.Show && xl.Show)
                    {
                        float tickX = ChartAxis.TickVisible(xa, false) ? xa.AxisTick.Length * dpi : 0F;
                        if (catAxis != null)
                        {
                            float lh = 0;
                            foreach (var lb in catAxis.Data)
                            {
                                var sz = MeasureText(g, lb, TextStyleOf(xl));
                                lh = Math.Max(lh, xl.Rotate != 0 ? Math.Abs(sz.Width * (float)Math.Sin(xl.Rotate * Math.PI / 180)) + sz.Height : sz.Height);
                            }
                            lh = Math.Max(lh, MeasureText(g, "0", TextStyleOf(xl)).Height);
                            pb = Math.Max(pb, lh + xl.Margin * dpi + tickX + 4 * dpi);
                        }
                        else pb = Math.Max(pb, MeasureText(g, FormatTick(xDomain1, xInterval), TextStyleOf(xl)).Height + xl.Margin * dpi + tickX + 4 * dpi);
                        if (xa.Name != null)
                        {
                            if (xa.NameLocation == ChartNameLocation.Middle) pb += MeasureText(g, xa.Name, xa.NameTextStyle).Height + 6 * dpi;
                            else pr = Math.Max(pr, MeasureText(g, xa.Name, xa.NameTextStyle).Width + xa.NameGap * dpi + 4 * dpi);
                        }
                        if (xa.Position == ChartAxisPosition.Top && xa.Name != null) pt = Math.Max(pt, MeasureText(g, xa.Name, xa.NameTextStyle).Height + 16 * dpi);
                    }
                }
                if (xa.Show && xa.Position == ChartAxisPosition.Top) { var t = pt; pt = pb; pb = t; }
            }
            var gridRect = new RectangleF(area.X + gl, area.Y + gt, Math.Max(1F, area.Width - gl - gr), Math.Max(1F, area.Height - gt - gb));
            RectangleF plot;
            if (grid.ContainLabel) plot = new RectangleF(gridRect.X + pl, gridRect.Y + pt, Math.Max(1F, gridRect.Width - pl - pr), Math.Max(1F, gridRect.Height - pt - pb));
            else plot = gridRect;
            if (horizontal && slider) plot.Height -= ScrollBar.SIZE;
            plot.Width = Math.Max(1F, plot.Width); plot.Height = Math.Max(1F, plot.Height);

            // 缩放状态
            var scale = new CartScale { Horizontal = horizontal, Plot = plot, D0 = d0, D1 = d1, Count = n, VMin = xDomain0, VMax = xDomain1, YMin = yMin, YMax = yMax, IsCategoryX = catAxis != null };
            cartScale = scale;

            float IndexPos(int i) => horizontal ? (float)(plot.Top + (i - d0) / (d1 - d0) * plot.Height) : (float)(plot.Left + (i - d0) / (d1 - d0) * plot.Width);
            float ValuePos(double v, int axisIndex)
            {
                int k = Math.Max(0, yAxesUsed.IndexOf(axisIndex));
                if (horizontal || !scale.IsCategoryX && axisIndex < 0) return (float)(plot.Left + (v - xDomain0) / (xDomain1 - xDomain0) * plot.Width);
                if (k >= yMin.Length) k = 0;
                return (float)(plot.Bottom - (v - yMin[k]) / (yMax[k] - yMin[k]) * plot.Height);
            }
            if (!scale.IsCategoryX && !horizontal) cartScale.IsCategoryX = false;

            // 背景
            if (grid.BackgroundColor.HasValue) g.Fill(grid.BackgroundColor.Value, plot);
            if (grid.Show) using (var pen = CreatePen(grid.BorderColor ?? Style.Get(Colour.BorderColor), grid.BorderWidth)) g.Draw(pen, plot);

            // 分隔线（各轴使用自己的 SplitLine 样式，默认 #E0E6F1）
            for (int k = 0; k < yCount; k++)
            {
                var axis = option.GetYAxis(yAxesUsed.Count > 0 ? yAxesUsed[k] : k);
                var sl = axis.SplitLine;
                if (!ChartAxis.SplitLineVisible(axis)) continue;
                using (var splitPen = CreatePen(sl.LineStyle.Color ?? SplitDefaultColor, sl.LineStyle.Width, sl.LineStyle.Type))
                {
                    foreach (var t in Ticks(yMin[k], yMax[k], yInterval[k]))
                    {
                        float y = ValuePos(t, yAxesUsed.Count > 0 ? yAxesUsed[k] : 0);
                        if (y < plot.Top - .5F || y > plot.Bottom + .5F) continue;
                        Line(g, splitPen, plot.Left, y, plot.Right, y);
                    }
                }
            }
            if (horizontal)
            {
                var sl = catAxis!.SplitLine;
                if (ChartAxis.SplitLineVisible(catAxis))
                {
                    using (var splitPen = CreatePen(sl.LineStyle.Color ?? SplitDefaultColor, sl.LineStyle.Width, sl.LineStyle.Type))
                    {
                        for (int i = 0; i < n; i++) { float y = IndexPos(i); if (y >= plot.Top && y <= plot.Bottom) Line(g, splitPen, plot.Left, y, plot.Right, y); }
                    }
                }
            }
            else if (ChartAxis.SplitLineVisible(xa))
            {
                var sl = xa.SplitLine;
                using (var splitPen = CreatePen(sl.LineStyle.Color ?? SplitDefaultColor, sl.LineStyle.Width, sl.LineStyle.Type))
                {
                    if (catAxis != null) for (int i = 0; i < n; i++) { float x = IndexPos(i); if (x >= plot.Left && x <= plot.Right) Line(g, splitPen, x, plot.Top, x, plot.Bottom); }
                    else foreach (var t in Ticks(xDomain0, xDomain1, xInterval)) { float x = ValuePos(t, -1); if (x >= plot.Left - .5F && x <= plot.Right + .5F) Line(g, splitPen, x, plot.Top, x, plot.Bottom); }
                }
            }
            // 分隔区域
            if (xa.SplitArea.Show && xa.Type == ChartAxisType.Value)
            {
                var colors = xa.SplitArea.Colors ?? new[] { Color.FromArgb(0, 0, 0, 0), Color.FromArgb(20, 0, 0, 0) };
                var ticks = Ticks(xDomain0, xDomain1, xInterval);
                for (int i = 0; i < ticks.Count - 1; i++)
                {
                    float x0 = ValuePos(ticks[i], -1), x1 = ValuePos(ticks[i + 1], -1);
                    if (colors[i % colors.Length].A > 0) g.Fill(colors[i % colors.Length], new RectangleF(x0, plot.Top, x1 - x0, plot.Height));
                }
            }

            // 标记区域
            foreach (var info in infos) DrawMarkAreas(g, info, plot, IndexPos, ValuePos);

            // 轴
            DrawCartesianAxes(g, plot, IndexPos, ValuePos, n, d0, d1, xDomain0, xDomain1, xInterval, yMin, yMax, yInterval, yAxesUsed, horizontal, catAxis);

            // 柱状图
            DrawBars(g, infos, plot, IndexPos, ValuePos, yAxesUsed, anim);
            // 折线/面积：先画所有面积，再画所有折线，最后画所有符号与标签（悬停点不被其他系列面积遮挡）
            foreach (var info in infos)
            {
                if (info.Series.Type == ChartSeriesType.Line) DrawLineArea(g, info, plot, IndexPos, ValuePos, anim);
            }
            foreach (var info in infos)
            {
                if (info.Series.Type == ChartSeriesType.Line) DrawLineStroke(g, info, plot, IndexPos, ValuePos, anim);
            }
            foreach (var info in infos)
            {
                if (info.Series.Type == ChartSeriesType.Line) DrawLineSymbols(g, info, plot, IndexPos, ValuePos, anim);
            }
            foreach (var info in infos)
            {
                if (info.Series.Type == ChartSeriesType.Scatter) DrawScatter(g, info, plot, IndexPos, ValuePos, anim);
            }
            // 标记线
            foreach (var info in infos) DrawMarkLines(g, info, plot, IndexPos, ValuePos);

            // 命中信息
            var hit = new ChartCartHit { Plot = plot, Count = n, IsCategory = catAxis != null, Step = horizontal ? plot.Height / (float)(d1 - d0) : plot.Width / (float)(d1 - d0), XValues = null, Scale = scale, Horizontal = horizontal };
            if (!hit.IsCategory)
            {
                var xs = new List<float>(); var xv = new List<double>();
                foreach (var info in infos)
                {
                    if (info.Series.Type != ChartSeriesType.Scatter) continue;
                    foreach (var d in info.Series.Data) { if (!d.X.HasValue) continue; xs.Add(ValuePos(d.X.Value, -1)); xv.Add(d.X.Value); }
                    if (xs.Count > 0) break;
                }
                hit.Xs = xs.ToArray(); hit.XValues = xv.ToArray(); hit.Count = xs.Count;
            }
            cartHit = hit;

            // 滑动条
            if (slider)
            {
                float spanPct = ChartV2.ZoomSpan(dz!);
                int virtualW = (int)(plot.Width * 100 / Math.Max(1, spanPct));
                ScrollBar.EnabledX = true;
                ScrollBar.SetVrSize(virtualW, 0, Rectangle.Round(new RectangleF(plot.X, area.Bottom, plot.Width, ScrollBar.SIZE)));
                int usable = ScrollBar.MaxX - (int)plot.Width;
                if (usable > 0)
                {
                    int desired = (int)Math.Round(usable * dz!.Start / (100 - spanPct));
                    if (Math.Abs(ScrollBar.ValueX - desired) > 1)
                    {
                        syncScroll = true;
                        ScrollBar.ValueX = desired;
                        syncScroll = false;
                    }
                }
            }
            else ScrollBar.EnabledX = false;
        }

        static List<double> Ticks(double min, double max, double interval)
        {
            var list = new List<double>();
            if (interval <= 0 || double.IsNaN(interval)) return list;
            int guard = 0;
            for (double v = min; v <= max + interval * .5 && guard < 1000; v += interval, guard++) list.Add(v);
            return list;
        }

        static bool IsRightAxis(ChartAxis axis, int k, int count) => axis.Position == ChartAxisPosition.Right;

        #endregion

        #region 轴

        int LabelInterval(Canvas g, ChartAxis axis, int n, float step, bool vertical)
        {
            if (n <= 1) return 1;
            if (axis.AxisLabel.Interval.HasValue) return Math.Max(1, axis.AxisLabel.Interval.Value == 0 ? 1 : axis.AxisLabel.Interval.Value);
            float maxW = 0;
            var font = GetFont(TextStyleOf(axis.AxisLabel));
            if (axis.Data.Count == 0)
            {
                // 未提供类目名时按索引文本估算
                var s0 = g.MeasureString((n - 1).ToString(), font, int.MaxValue, FormatFlags.Left | FormatFlags.Top | FormatFlags.NoWrap);
                maxW = s0.Width + 4 * Dpi;
            }
            foreach (var lb in axis.Data)
            {
                if (lb == null) continue;
                var s = g.MeasureString(lb, font, int.MaxValue, FormatFlags.Left | FormatFlags.Top | FormatFlags.NoWrap);
                // 旋转标签按水平投影宽度计算，避免相邻标签碰撞
                float w = axis.AxisLabel.Rotate != 0 ? Math.Abs(s.Width * (float)Math.Cos(axis.AxisLabel.Rotate * Math.PI / 180)) + Math.Abs(s.Height * (float)Math.Sin(axis.AxisLabel.Rotate * Math.PI / 180)) + 4 * Dpi : s.Width + 4 * Dpi;
                maxW = Math.Max(maxW, w);
            }
            if (maxW <= 0) return 1;
            return Math.Max(1, (int)Math.Ceiling(maxW * 1.1F / Math.Max(1, step)));
        }

        void DrawAxisLabelRotated(Canvas g, string text, ChartAxis axis, Color color, float x, float y, bool below)
        {
            var font = GetFont(TextStyleOf(axis.AxisLabel));
            if (axis.AxisLabel.Rotate == 0)
            {
                var sz = g.MeasureString(text, font, int.MaxValue, FormatFlags.Left | FormatFlags.Top | FormatFlags.NoWrap);
                var r = new RectangleF(x - sz.Width / 2 - 2, below ? y : y - sz.Height, sz.Width + 4, sz.Height);
                g.String(text, font, color, Rectangle.Round(r), FormatFlags.HorizontalCenter | FormatFlags.Top);
                return;
            }
            // 旋转：以标签顶部中心为锚点，逆时针为正
            float angle = -axis.AxisLabel.Rotate;
            bool clockwise = angle > 0;
            var sz2 = g.MeasureString(text, font, int.MaxValue, FormatFlags.Left | FormatFlags.Top | FormatFlags.NoWrap);
            var state = g.Save();
            g.TranslateTransform(x, below ? y : y + 0);
            g.RotateTransform(angle);
            float dx = clockwise ? 0 : -sz2.Width;
            if (!below) dx = clockwise ? 0 : -sz2.Width;
            g.String(text, font, color, dx, below ? 0 : -sz2.Height);
            g.Restore(state);
        }

        void DrawCartesianAxes(Canvas g, RectangleF plot, Func<int, float> indexPos, Func<double, int, float> valuePos, int n, double d0, double d1,
            double xDomain0, double xDomain1, double xInterval, double[] yMin, double[] yMax, double[] yInterval, List<int> yAxesUsed, bool horizontal, ChartAxis? catAxis)
        {
            var xa = option.XAxis;
            float dpi = Dpi, step = horizontal ? plot.Height / (float)(d1 - d0) : plot.Width / (float)(d1 - d0);
            // ECharts：数值轴的轴线/刻度在另一轴为类目轴时默认隐藏
            bool yOtherCat = !horizontal && xa.Type == ChartAxisType.Category;
            bool xOtherCat = horizontal;
            Color AxisColor(ChartAxis a) => a.AxisLine.Color ?? AxisDefaultColor;
            Color TickColor(ChartAxis a) => a.AxisTick.Color ?? a.AxisLine.Color ?? AxisDefaultColor;
            Color LabelColor(ChartAxis a) => a.AxisLabel.Color ?? a.AxisLine.Color ?? AxisDefaultColor;
            ChartTextStyle LabelStyle(ChartAxis a) => new ChartTextStyle(a.AxisLabel.FontSize, LabelColor(a));

            // Y 轴
            for (int k = 0; k < yMin.Length; k++)
            {
                int idx = yAxesUsed.Count > 0 ? yAxesUsed[k] : k;
                var axis = option.GetYAxis(idx);
                if (horizontal || !axis.Show) continue;
                bool right = IsRightAxis(axis, k, yMin.Length);
                float ax = right ? plot.Right : plot.Left;
                using (var pen = CreatePen(AxisColor(axis), axis.AxisLine.Width))
                using (var tickPen = CreatePen(TickColor(axis), 1))
                {
                    if (ChartAxis.AxisLineVisible(axis, yOtherCat)) Line(g, pen, ax, plot.Top, ax, plot.Bottom);
                    var ticks = Ticks(yMin[k], yMax[k], yInterval[k]);
                    foreach (var t in ticks)
                    {
                        float y = valuePos(t, idx);
                        if (y < plot.Top - 1 || y > plot.Bottom + 1) continue;
                        if (ChartAxis.TickVisible(axis, yOtherCat))
                        {
                            float dir = (right ? 1 : -1) * (axis.AxisLabel.Inside ? -1 : 1);
                            Line(g, tickPen, ax, y, ax + dir * axis.AxisTick.Length * dpi, y);
                        }
                        if (!axis.AxisLabel.Show) continue;
                        var lb = axis.AxisLabel.Formatter != null ? axis.AxisLabel.Formatter(t, 0) : FormatTick(t, yInterval[k]);
                        if (string.IsNullOrEmpty(lb)) continue;
                        var sz = MeasureText(g, lb, LabelStyle(axis));
                        float lx;
                        if (axis.AxisLabel.Inside) lx = right ? ax - sz.Width - axis.AxisLabel.Margin * dpi : ax + axis.AxisLabel.Margin * dpi;
                        else lx = right ? ax + axis.AxisLabel.Margin * dpi : ax - sz.Width - axis.AxisLabel.Margin * dpi;
                        DrawText(g, lb, LabelStyle(axis), new RectangleF(lx, y - sz.Height / 2, sz.Width + 4, sz.Height), ChartAlign.Left, ChartAlign.Center);
                    }
                }
                // 轴名称
                if (axis.Name != null && axis.Show)
                {
                    var sz = MeasureText(g, axis.Name, axis.NameTextStyle);
                    if (axis.NameLocation == ChartNameLocation.Middle)
                    {
                        var state = g.Save();
                        float nx = right ? plot.Right + sz.Height + 8 * dpi : plot.Left - sz.Height - 8 * dpi;
                        g.TranslateTransform(nx, plot.Top + plot.Height / 2);
                        g.RotateTransform(-90);
                        g.String(axis.Name, GetFont(axis.NameTextStyle), TextColor(axis.NameTextStyle), -sz.Width / 2, -sz.Height / 2);
                        g.Restore(state);
                    }
                    else
                    {
                        float ny = plot.Top - axis.NameGap * dpi - sz.Height;
                        var r = new RectangleF(ax - sz.Width / 2 - 4, ny, sz.Width + 8, sz.Height);
                        if (axis.NameLocation == ChartNameLocation.Start) r.Offset(0, plot.Height);
                        DrawText(g, axis.Name, axis.NameTextStyle, r, ChartAlign.Center, ChartAlign.Top);
                    }
                }
            }

            // X 轴 / 横向类目轴
            bool xTop = xa.Position == ChartAxisPosition.Top;
            float ay = xTop ? plot.Top : plot.Bottom;
            float tickDir = xTop ? -1 : 1;
            if (horizontal)
            {
                var cat = catAxis!;
                if (cat.Show)
                {
                    using (var pen = CreatePen(AxisColor(cat), cat.AxisLine.Width))
                    using (var tickPen = CreatePen(TickColor(cat), 1))
                    {
                        if (ChartAxis.AxisLineVisible(cat, false)) Line(g, pen, plot.Left, plot.Top, plot.Left, plot.Bottom);
                        int interval = LabelInterval(g, cat, n, step, true);
                        int offset = (int)Math.Floor(interval / 2.0) % interval;
                        for (int i = 0; i < n; i++)
                        {
                            float y = indexPos(i);
                            if (y < plot.Top - 1 || y > plot.Bottom + 1) continue;
                            if (ChartAxis.TickVisible(cat, false))
                            {
                                float ty = cat.AxisTick.AlignWithLabel ? y : y + step / 2;
                                if (ty <= plot.Bottom + 1) Line(g, tickPen, plot.Left - tickDir * 0, ty, plot.Left - cat.AxisTick.Length * dpi, ty);
                            }
                            if (!cat.AxisLabel.Show || (i % interval != offset && n > 1)) continue;
                            var lb = cat.Data.Count > i ? cat.Data[i] : i.ToString();
                            var sz = MeasureText(g, lb, LabelStyle(cat));
                            float lx = cat.AxisLabel.Inside ? plot.Left + cat.AxisLabel.Margin * dpi : plot.Left - sz.Width - cat.AxisLabel.Margin * dpi;
                            DrawText(g, lb, LabelStyle(cat), new RectangleF(lx, y - sz.Height / 2, sz.Width + 4, sz.Height), ChartAlign.Left, ChartAlign.Center);
                        }
                    }
                    if (cat.Name != null)
                    {
                        var sz = MeasureText(g, cat.Name, cat.NameTextStyle);
                        DrawText(g, cat.Name, cat.NameTextStyle, new RectangleF(plot.Left - sz.Width - 8 * dpi, plot.Top - sz.Height - 2 * dpi, sz.Width + 4, sz.Height + 2), ChartAlign.Left, ChartAlign.Top);
                    }
                }
            }
            if (xa.Show)
            {
                using (var pen = CreatePen(AxisColor(xa), xa.AxisLine.Width))
                using (var tickPen = CreatePen(TickColor(xa), 1))
                {
                    if (ChartAxis.AxisLineVisible(xa, xOtherCat)) Line(g, pen, plot.Left, ay, plot.Right, ay);
                    if (catAxis != null && !horizontal)
                    {
                        int interval = LabelInterval(g, catAxis, n, step, false);
                        int offset = (int)Math.Floor(interval / 2.0) % interval;
                        for (int i = 0; i < n; i++)
                        {
                            float x = indexPos(i);
                            if (x < plot.Left - 1 || x > plot.Right + 1) continue;
                            if (ChartAxis.TickVisible(xa, xOtherCat))
                            {
                                // 与标签对齐时刻度在类目中心，否则位于类目边界
                                float tx = xa.AxisTick.AlignWithLabel ? x : x - step / 2;
                                if (tx >= plot.Left - 1 && tx <= plot.Right + 1) Line(g, tickPen, tx, ay, tx, ay + tickDir * xa.AxisTick.Length * dpi);
                            }
                            if (!xa.AxisLabel.Show || (i % interval != offset && n > 1)) continue;
                            var lb = catAxis.Data.Count > i ? catAxis.Data[i] : i.ToString();
                            DrawAxisLabelRotated(g, lb, xa, LabelStyle(xa).Color!.Value, x, ay + tickDir * (xa.AxisLabel.Margin * dpi + (ChartAxis.TickVisible(xa, xOtherCat) ? xa.AxisTick.Length * dpi : 0)), !xTop);
                        }
                        if (ChartAxis.TickVisible(xa, xOtherCat))
                        {
                            float last = indexPos(n - 1) + step / 2;
                            if (!xa.AxisTick.AlignWithLabel && last <= plot.Right + 1 && last >= plot.Left) Line(g, tickPen, last, ay, last, ay + tickDir * xa.AxisTick.Length * dpi);
                        }
                    }
                    else if (!horizontal)
                    {
                        int guard = 0;
                        for (double t = xDomain0; t <= xDomain1 + xInterval * .5 && guard < 200; t += xInterval, guard++)
                        {
                            float x = valuePos(t, -1);
                            if (x < plot.Left - 1 || x > plot.Right + 1) continue;
                            if (ChartAxis.TickVisible(xa, xOtherCat)) Line(g, tickPen, x, ay, x, ay + tickDir * xa.AxisTick.Length * dpi);
                            if (!xa.AxisLabel.Show) continue;
                            var lb = xa.AxisLabel.Formatter != null ? xa.AxisLabel.Formatter(t, 0) : FormatTick(t, xInterval);
                            if (string.IsNullOrEmpty(lb)) continue;
                            var sz = MeasureText(g, lb, LabelStyle(xa));
                            DrawText(g, lb, LabelStyle(xa), new RectangleF(x - sz.Width / 2 - 2, ay + tickDir * (xa.AxisLabel.Margin * dpi + (ChartAxis.TickVisible(xa, xOtherCat) ? xa.AxisTick.Length * dpi : 0)) - (xTop ? sz.Height : 0), sz.Width + 4, sz.Height), ChartAlign.Left, ChartAlign.Top);
                        }
                    }
                    else
                    {
                        // 横向柱状图的数值 X 轴
                        int guard = 0;
                        for (double t = xDomain0; t <= xDomain1 + xInterval * .5 && guard < 200; t += xInterval, guard++)
                        {
                            float x = valuePos(t, -1);
                            if (x < plot.Left - 1 || x > plot.Right + 1) continue;
                            if (ChartAxis.TickVisible(xa, xOtherCat)) Line(g, tickPen, x, ay, x, ay + tickDir * xa.AxisTick.Length * dpi);
                            if (!xa.AxisLabel.Show) continue;
                            var lb = xa.AxisLabel.Formatter != null ? xa.AxisLabel.Formatter(t, 0) : FormatTick(t, xInterval);
                            if (string.IsNullOrEmpty(lb)) continue;
                            var sz = MeasureText(g, lb, LabelStyle(xa));
                            DrawText(g, lb, LabelStyle(xa), new RectangleF(x - sz.Width / 2 - 2, ay + tickDir * (xa.AxisLabel.Margin * dpi + (ChartAxis.TickVisible(xa, xOtherCat) ? xa.AxisTick.Length * dpi : 0)) - (xTop ? sz.Height : 0), sz.Width + 4, sz.Height), ChartAlign.Left, ChartAlign.Top);
                        }
                    }
                }
            }
            // X 轴名称
            if (xa.Name != null && xa.Show)
            {
                var sz = MeasureText(g, xa.Name, xa.NameTextStyle);
                if (xa.NameLocation == ChartNameLocation.Middle)
                {
                    float ny = xTop ? plot.Top - sz.Height - 26 * dpi : plot.Bottom + 26 * dpi;
                    if (catAxis != null && catAxis!.AxisLabel.Rotate != 0) ny += 20 * dpi * (xTop ? -1 : 1);
                    DrawText(g, xa.Name, xa.NameTextStyle, new RectangleF(plot.Left, ny, plot.Width, sz.Height), ChartAlign.Center, ChartAlign.Top);
                }
                else
                {
                    float ny = xTop ? ay - sz.Height - xa.NameGap * dpi : ay + xa.NameGap * dpi;
                    if (catAxis != null && catAxis.AxisLabel.Rotate != 0) ny += 24 * dpi * (xTop ? -1 : 1);
                    var r = new RectangleF(plot.Right + 4 * dpi, ny, sz.Width + 4, sz.Height);
                    DrawText(g, xa.Name, xa.NameTextStyle, r, ChartAlign.Left, ChartAlign.Top);
                }
            }
        }
        #endregion

        /// <summary>
        /// 系列裁剪区域：Clip 时限制在绘图区，入场动画时限制为已展开的宽度
        /// </summary>
        RectangleF SeriesClip(RectangleF plot, bool clip, float anim)
        {
            if (!clip && anim >= 1) return new RectangleF(plot.Left - 1e5F, plot.Top - 1e5F, 2e5F, 2e5F);
            float w = anim < 1 ? plot.Width * anim + 1 : plot.Width + 2;
            return clip ? new RectangleF(plot.Left - 1, plot.Top - 1, w, plot.Height + 2) : new RectangleF(plot.Left - 1, plot.Top - 1e5F, w, 2e5F);
        }

        #region 柱状图

        void DrawBars(Canvas g, List<CartSeries> infos, RectangleF plot, Func<int, float> indexPos, Func<double, int, float> valuePos, List<int> yAxesUsed, float anim)
        {
            var bars = new List<CartSeries>();
            foreach (var info in infos) if (info.Series.Type == ChartSeriesType.Bar) bars.Add(info);
            if (bars.Count == 0) return;
            bool horizontal = option.XAxis.Type == ChartAxisType.Value;
            float dpi = Dpi;
            int n = 0;
            foreach (var b in bars) n = Math.Max(n, b.Series.Data.Count);
            var catData = horizontal ? option.YAxes[0].Data : option.XAxis.Data;
            n = Math.Max(n, catData.Count);
            float step = horizontal ? plot.Height / (float)(cartScale!.D1 - cartScale.D0) : plot.Width / (float)(cartScale!.D1 - cartScale.D0);

            // 分组
            var groups = new List<string>();
            foreach (var b in bars)
            {
                string key = b.Series.Stack ?? ("#" + b.Index);
                if (!groups.Contains(key)) groups.Add(key);
                b.Group = groups.IndexOf(key);
            }
            int gc = groups.Count;
            float band = step * (1 - bars[0].Series.BarCategoryGap);
            float barW = bars[0].Series.BarWidth ?? band / (gc + (gc - 1) * bars[0].Series.BarGap);
            if (bars[0].Series.BarWidth.HasValue) barW *= dpi;
            float gapBetween = barW * bars[0].Series.BarGap;
            float totalW = barW * gc + gapBetween * (gc - 1);

            var brushes = new Dictionary<Color, Brush>();
            Brush BrushOf(Color c)
            {
                if (!brushes.TryGetValue(c, out var b)) { b = new SolidBrush(c); brushes[c] = b; }
                return b;
            }
            var labels = new List<Tuple<ChartLabel, string, RectangleF, bool>>();
            var clipState = g.Save();
            if (anim < 1 || bars[0].Series.Clip) g.SetClip(new RectangleF(plot.Left - 1, plot.Top - 1, plot.Width + 2, plot.Height + 2));
            for (int i = 0; i < n; i++)
            {
                float c = indexPos(i);
                if (c < (horizontal ? plot.Top - step : plot.Left - step) || c > (horizontal ? plot.Bottom + step : plot.Right + step)) continue;
                foreach (var b in bars)
                {
                    if (i >= b.Series.Data.Count || !b.Series.Data[i].Value.HasValue) continue;
                    double v = b.Series.Data[i].Value!.Value;
                    // 堆叠基线（动画期间由基线向目标高度生长）
                    double baseV = v >= 0 ? b.Base[i] : -b.BaseN[i];
                    double topV = baseV + ((v >= 0 ? b.Top[i] : -b.TopN[i]) - baseV) * anim;
                    float x0 = valuePos(baseV, b.Series.YAxisIndex), x1 = valuePos(topV, b.Series.YAxisIndex);
                    float size = Math.Abs(x1 - x0);
                    if (size < .5F && v != 0) size = .5F;
                    float bx = horizontal ? Math.Min(x0, x1) : c - totalW / 2 + b.Group * (barW + gapBetween);
                    float by = horizontal ? c - totalW / 2 + b.Group * (barW + gapBetween) : Math.Min(x0, x1);
                    var rect = new RectangleF(horizontal ? bx : bx, by, horizontal ? size : barW, horizontal ? barW : size);
                    var item = b.Series.Data[i];
                    var style = item.ItemStyle ?? b.Series.ItemStyle;
                    var color = ItemColor(b.Index, i, b.Series, item);
                    if (style.Opacity < 1) color = Alpha(color, style.Opacity);
                    if (b.Series.ShowBackground)
                    {
                        var bgr = new RectangleF(horizontal ? plot.Left : c - barW / 2, horizontal ? c - barW / 2 : plot.Top, horizontal ? plot.Width : barW, horizontal ? barW : plot.Height);
                        g.Fill(b.Series.BackgroundStyle?.Color ?? Color.FromArgb(30, Style.Get(Colour.TextBase)), bgr);
                    }
                    float radius = style.BorderRadius * dpi;
                    if (radius > 0 && b.Series.Stack != null)
                    {
                        // 堆叠：仅外侧圆角
                        bool topmost = !HasAbove(bars, b, i, v >= 0), bottommost = !HasBelow(bars, b, i, v >= 0);
                        if (horizontal) { }
                        else
                        {
                            float tl = topmost ? radius : 0, tr = topmost ? radius : 0, bl = bottommost ? radius : 0, br = bottommost ? radius : 0;
                            if (v < 0) { tl = bl; tr = br; bl = topmost ? radius : 0; br = topmost ? radius : 0; }
                            using (var path = RoundedRect(rect, tl, tr, br, bl))
                            {
                                FillShape(g, path, style, color, rect, BrushOf);
                                if (style.BorderColor.HasValue && style.BorderWidth > 0) using (var pen = CreatePen(style.BorderColor.Value, style.BorderWidth)) g.Draw(pen, path);
                            }
                            goto next;
                        }
                    }
                    if (radius > 0 || style.BorderColor.HasValue && style.BorderWidth > 0 || style.ColorStops != null)
                    {
                        using (var path = RoundedRect(rect, radius))
                        {
                            FillShape(g, path, style, color, rect, BrushOf);
                            if (style.BorderColor.HasValue && style.BorderWidth > 0) using (var pen = CreatePen(style.BorderColor.Value, style.BorderWidth)) g.Draw(pen, path);
                        }
                    }
                    else g.Fill(BrushOf(color), rect);
                next:
                    if (rect.Width > 0 && rect.Height > 0 && hitShapes.Count < 5000)
                        hitShapes.Add(new ChartHitShape { SeriesIndex = b.Index, ItemIndex = i, Box = rect, BoxColor = color, BoxBorder = style.BorderColor, BoxBorderWidth = style.BorderWidth, BoxRadius = radius, Center = new PointF(rect.X + rect.Width / 2, rect.Y + rect.Height / 2), Anchor = new PointF(rect.X + rect.Width / 2, rect.Y + rect.Height / 2) });
                    // 标签在裁剪区域之外绘制（堆叠柱默认放在柱条内部，过矮的柱条不绘制）
                    var label = item.Label ?? (b.Series.Label.Show ? b.Series.Label : null);
                    if (label != null && label.Show && anim >= 1 && rect.Height > 0 && rect.Width > 0)
                    {
                        if (b.Series.Stack != null && label.Position == ChartLabelPosition.Top && item.Label == null)
                        {
                            label = new ChartLabel { Show = true, Position = ChartLabelPosition.Inside, Style = b.Series.Label.Style, Distance = b.Series.Label.Distance, Formatter = b.Series.Label.Formatter };
                        }
                        bool inside = label.Position == ChartLabelPosition.Inside || label.Position == ChartLabelPosition.Center || label.Position == ChartLabelPosition.InsideTop || label.Position == ChartLabelPosition.InsideBottom;
                        if (!inside || (horizontal ? rect.Width : rect.Height) >= GetFont(label.Style).Height) labels.Add(Tuple.Create(label, FormatNumber(v), rect, v >= 0));
                    }
                }
            }
            g.Restore(clipState);
            foreach (var l in labels) DrawItemLabel(g, l.Item1, l.Item2, l.Item3, horizontal, l.Item4, Style.Get(Colour.Text));
            foreach (var b in brushes.Values) b.Dispose();
        }

        /// <summary>
        /// 同一堆叠组内是否有正向柱条位于其上方
        /// </summary>
        static bool HasAbove(List<CartSeries> bars, CartSeries b, int i, bool positive)
        {
            foreach (var o in bars)
            {
                if (o == b || o.Series.Stack != b.Series.Stack || i >= o.Series.Data.Count) continue;
                if (!o.Series.Data[i].Value.HasValue) continue;
                if (positive && o.Base[i] >= b.Top[i] && o.Top[i] > o.Base[i]) return true;
                if (!positive && o.BaseN[i] >= b.TopN[i] && o.TopN[i] > o.BaseN[i]) return true;
            }
            return false;
        }
        /// <summary>
        /// 同一堆叠组内是否有柱条位于其下方
        /// </summary>
        static bool HasBelow(List<CartSeries> bars, CartSeries b, int i, bool positive) => positive ? b.Base[i] > 0 : b.BaseN[i] > 0;

        void FillShape(Canvas g, GraphicsPath path, ChartItemStyle style, Color color, RectangleF bounds, Func<Color, Brush> brushOf)
        {
            if (style.ColorStops != null && style.ColorStops.Count > 1)
            {
                using (var b = CreateFill(style, bounds)) g.Fill(b, path);
            }
            else g.Fill(brushOf(color), path);
        }

        void DrawItemLabel(Canvas g, ChartLabel label, string text, RectangleF rect, bool horizontal, bool positive, Color defaultColor)
        {
            var color = label.Style.Color ?? defaultColor;
            float d = label.Distance * Dpi;
            var pos = label.Position;
            RectangleF r;
            float h = GetFont(label.Style).Height + 2;
            if (horizontal)
            {
                if (pos == ChartLabelPosition.Inside || pos == ChartLabelPosition.Center || pos == ChartLabelPosition.InsideRight) r = new RectangleF(rect.X + d, rect.Y, rect.Width - 2 * d, rect.Height);
                else if (pos == ChartLabelPosition.InsideLeft) r = new RectangleF(rect.X, rect.Y, rect.Width - d, rect.Height);
                else r = new RectangleF(positive ? rect.Right + d : rect.X - d - 100, rect.Y, 100, rect.Height);
                DrawText(g, text, new ChartTextStyle(label.Style.FontSize, color, label.Style.Bold) { FontFamily = label.Style.FontFamily }, r, positive ? ChartAlign.Left : ChartAlign.Right, ChartAlign.Center);
                return;
            }
            switch (pos)
            {
                case ChartLabelPosition.Inside:
                case ChartLabelPosition.Center:
                    r = new RectangleF(rect.X, rect.Y, rect.Width, rect.Height); break;
                case ChartLabelPosition.InsideTop: r = new RectangleF(rect.X, rect.Y + d, rect.Width, h); break;
                case ChartLabelPosition.InsideBottom: r = new RectangleF(rect.X, rect.Bottom - d - h, rect.Width, h); break;
                case ChartLabelPosition.Bottom:
                    r = new RectangleF(rect.X, rect.Bottom + d, rect.Width, h); break;
                default:
                    r = new RectangleF(rect.X, positive ? rect.Top - d - h : rect.Bottom + d, rect.Width, h); break;
            }
            if (pos == ChartLabelPosition.Bottom) r = new RectangleF(rect.X, rect.Bottom + d, rect.Width, h);
            if (label.Rotate != 0)
            {
                DrawRotatedText(g, text, label.Style, color, new PointF(r.X + r.Width / 2, r.Y + r.Height / 2), -label.Rotate, ChartAlign.Center);
                return;
            }
            DrawText(g, text, new ChartTextStyle(label.Style.FontSize, color, label.Style.Bold) { FontFamily = label.Style.FontFamily }, r, ChartAlign.Center, ChartAlign.Center);
        }

        #endregion

        #region 折线/散点

        PointF[] BuildPoints(CartSeries info, RectangleF plot, Func<int, float> indexPos, Func<double, int, float> valuePos, out bool[] valid)
        {
            var s = info.Series;
            int len = s.Data.Count;
            var pts = new PointF[len];
            valid = new bool[len];
            bool stacked = s.Stack != null && s.Type == ChartSeriesType.Line;
            bool horizontal = option.XAxis.Type == ChartAxisType.Value && option.YAxes.Count > 0 && option.YAxes[0].Type == ChartAxisType.Category;
            bool valueX = option.XAxis.Type == ChartAxisType.Value && !horizontal;
            for (int i = 0; i < len; i++)
            {
                var d = s.Data[i];
                valid[i] = d.Value.HasValue && !(s.Type == ChartSeriesType.Scatter && valueX && !d.X.HasValue);
                if (!valid[i]) continue;
                double v = stacked ? (d.Value >= 0 ? info.Top[i] : -info.TopN[i]) : d.Value!.Value;
                if (s.Type == ChartSeriesType.Scatter && valueX) pts[i] = new PointF(valuePos(d.X!.Value, -1), valuePos(d.Value!.Value, s.YAxisIndex));
                else if (horizontal) pts[i] = new PointF(valuePos(v, s.YAxisIndex), indexPos(i));
                else pts[i] = new PointF(indexPos(i), valuePos(v, s.YAxisIndex));
            }
            return pts;
        }

        static PointF[] Decimate(PointF[] pts, int plotWidth)
        {
            if (pts.Length <= plotWidth * 2 || pts.Length < 4) return pts;
            var list = new List<PointF>(plotWidth * 3 + 2);
            int lastCol = int.MinValue;
            PointF mn = PointF.Empty, mx = PointF.Empty;
            bool has = false;
            void Flush()
            {
                if (!has) return;
                if (mn.Y <= mx.Y) { list.Add(mn); list.Add(mx); }
                else { list.Add(mx); list.Add(mn); }
                has = false;
            }
            foreach (var p in pts)
            {
                int col = (int)Math.Floor(p.X);
                if (col != lastCol)
                {
                    Flush();
                    lastCol = col; mn = mx = p; has = true;
                }
                else
                {
                    if (p.Y < mn.Y) mn = p;
                    if (p.Y > mx.Y) mx = p;
                }
            }
            Flush();
            return list.ToArray();
        }

        GraphicsPath BuildLinePath(PointF[] pts, bool smooth, ChartStep step, bool[] valid)
        {
            var path = new GraphicsPath();
            int i = 0;
            while (i < pts.Length)
            {
                while (i < pts.Length && !valid[i]) i++;
                if (i >= pts.Length) break;
                int start = i;
                while (i + 1 < pts.Length && valid[i + 1]) i++;
                int end = i;
                int count = end - start + 1;
                path.StartFigure();
                path.AddLine(pts[start], pts[start]);
                if (count == 1) { i++; continue; }
                if (smooth && count > 2)
                {
                    for (int k = start; k < end; k++)
                    {
                        var p0 = pts[Math.Max(start, k - 1)]; var p1 = pts[k]; var p2 = pts[k + 1]; var p3 = pts[Math.Min(end, k + 2)];
                        float c1x = p1.X + (p2.X - p0.X) / 6, c1y = p1.Y + (p2.Y - p0.Y) / 6;
                        float c2x = p2.X - (p3.X - p1.X) / 6, c2y = p2.Y - (p3.Y - p1.Y) / 6;
                        path.AddBezier(p1.X, p1.Y, c1x, c1y, c2x, c2y, p2.X, p2.Y);
                    }
                }
                else if (step != ChartStep.None)
                {
                    for (int k = start; k < end; k++)
                    {
                        var a = pts[k]; var b = pts[k + 1];
                        if (step == ChartStep.Start) { path.AddLine(a.X, a.Y, a.X, b.Y); path.AddLine(a.X, b.Y, b.X, b.Y); }
                        else if (step == ChartStep.End) { path.AddLine(a.X, a.Y, b.X, a.Y); path.AddLine(b.X, a.Y, b.X, b.Y); }
                        else { path.AddLine(a.X, a.Y, (a.X + b.X) / 2, a.Y); path.AddLine((a.X + b.X) / 2, a.Y, (a.X + b.X) / 2, b.Y); path.AddLine((a.X + b.X) / 2, b.Y, b.X, b.Y); }
                    }
                }
                else
                {
                    var seg = new PointF[count];
                    Array.Copy(pts, start, seg, 0, count);
                    path.AddLines(seg);
                }
                i++;
            }
            return path;
        }

        PointF[] BuildLinePoints(CartSeries info, RectangleF plot, Func<int, float> indexPos, Func<double, int, float> valuePos, out bool[] valid, out bool decimated)
        {
            var s = info.Series;
            var pts = BuildPoints(info, plot, indexPos, valuePos, out valid);
            decimated = false;
            if (s.Sampling && pts.Length > plot.Width * 2 && !s.Smooth)
            {
                // 超多点降采样（按像素列取极值）
                pts = Decimate(pts, (int)plot.Width);
                decimated = true;
                valid = new bool[pts.Length];
                for (int i = 0; i < pts.Length; i++) valid[i] = true;
            }
            return pts;
        }

        void DrawLineArea(Canvas g, CartSeries info, RectangleF plot, Func<int, float> indexPos, Func<double, int, float> valuePos, float anim)
        {
            var s = info.Series;
            if (s.Data.Count == 0 || s.AreaStyle == null) return;
            var pts = BuildLinePoints(info, plot, indexPos, valuePos, out var valid, out _);
            var color = SeriesColor(info.Index, s);
            var state = g.Save();
            g.SetClip(SeriesClip(plot, s.Clip, anim));
            // 面积
            var top = pts; var topValid = valid;
            var basePts = new PointF[pts.Length];
            bool stacked = s.Stack != null;
            for (int i = 0; i < pts.Length; i++)
            {
                if (!valid[i]) continue;
                double bv = stacked ? (s.Data[i].Value >= 0 ? info.Base[i] : -info.BaseN[i]) : 0;
                basePts[i] = new PointF(pts[i].X, valuePos(bv, s.YAxisIndex));
            }
            var area = new GraphicsPath();
            int ia = 0;
            while (ia < pts.Length)
            {
                while (ia < pts.Length && !topValid[ia]) ia++;
                if (ia >= pts.Length) break;
                int start = ia;
                while (ia + 1 < pts.Length && topValid[ia + 1]) ia++;
                int end = ia; ia++;
                if (end == start) continue;
                area.StartFigure();
                area.AddLine(pts[start], pts[start]);
                AddSegment(area, pts, start, end, s.Smooth);
                // 基线反向使用同样的曲线，保证与相邻堆叠系列无缝衔接
                int len = end - start + 1;
                var rev = new PointF[len];
                for (int k = 0; k < len; k++) rev[k] = basePts[end - k];
                if (s.Smooth && len > 2) AddSegment(area, rev, 0, len - 1, true);
                else for (int k = 0; k < len; k++) area.AddLine(rev[k], rev[k]);
                area.CloseFigure();
            }
            if (s.AreaStyle.Gradient)
            {
                using (var b = new LinearGradientBrush(new PointF(0, plot.Top), new PointF(0, plot.Bottom), Alpha(s.AreaStyle.Color ?? color, s.AreaStyle.Opacity), Alpha(s.AreaStyle.Color ?? color, 0)))
                    g.Fill(b, area);
            }
            else using (var b = new SolidBrush(Alpha(s.AreaStyle.Color ?? color, s.AreaStyle.Opacity))) g.Fill(b, area);
            area.Dispose();
            g.Restore(state);
        }

        void DrawLineStroke(Canvas g, CartSeries info, RectangleF plot, Func<int, float> indexPos, Func<double, int, float> valuePos, float anim)
        {
            var s = info.Series;
            if (s.Data.Count == 0) return;
            var pts = BuildLinePoints(info, plot, indexPos, valuePos, out var valid, out _);
            var color = SeriesColor(info.Index, s);
            var state = g.Save();
            g.SetClip(SeriesClip(plot, s.Clip, anim));
            using (var path = BuildLinePath(pts, s.Smooth, s.Step, valid))
            using (var pen = CreatePen(LineStyleColor(s, color), s.LineStyle.Width, s.LineStyle.Type))
                g.Draw(pen, path);
            g.Restore(state);
        }

        void DrawLineSymbols(Canvas g, CartSeries info, RectangleF plot, Func<int, float> indexPos, Func<double, int, float> valuePos, float anim)
        {
            var s = info.Series;
            if (s.Data.Count == 0) return;
            var pts = BuildLinePoints(info, plot, indexPos, valuePos, out var valid, out bool decimated);
            var color = SeriesColor(info.Index, s);
            // 标记（不参与裁剪，boundaryGap=false 时首尾点也能完整显示）
            float revealX = anim < 1 ? plot.Left + plot.Width * anim + 1 : float.MaxValue;
            int visibleCount = 0;
            foreach (var v in valid) if (v) visibleCount++;
            if (s.ShowSymbol && s.Symbol != ChartSymbol.None && visibleCount <= plot.Width + 2 && s.Type == ChartSeriesType.Line)
            {
                float r = (float)s.SymbolSize / 2 * Dpi;
                // 与 ECharts 一致：空心圆点 + 细描边
                var fillColor = s.ItemStyle.Color ?? Style.Get(Colour.BgContainer);
                using (var fill = new SolidBrush(fillColor))
                using (var pen = CreatePen(color, 1))
                {
                    for (int i = 0; i < pts.Length; i++)
                    {
                        if (!valid[i] || pts[i].X > revealX) continue;
                        DrawSymbol(g, s.Symbol, pts[i], r, fill, pen);
                        if (!decimated && hitShapes.Count < 5000 && pts[i].X >= plot.Left && pts[i].X <= plot.Right && pts[i].Y >= plot.Top && pts[i].Y <= plot.Bottom)
                            hitShapes.Add(new ChartHitShape { SeriesIndex = info.Index, ItemIndex = i, Center = pts[i], Radius = Math.Max(r + 2.5F * Dpi, 5 * Dpi), Anchor = pts[i] });
                    }
                }
            }
            // 数据标签
            if (s.Label.Show && !decimated)
            {
                for (int i = 0; i < pts.Length && i < s.Data.Count; i++)
                {
                    if (!valid[i] || pts[i].X < plot.Left || pts[i].X > plot.Right || pts[i].X > revealX) continue;
                    DrawPointLabel(g, s.Label, s.Data[i], s, pts[i], color);
                }
            }
        }

        Color LineStyleColor(ChartSeries s, Color color)
        {
            var c = s.LineStyle.Color ?? color;
            return Alpha(c, s.LineStyle.Opacity);
        }

        static void AddSegment(GraphicsPath path, PointF[] pts, int start, int end, bool smooth)
        {
            if (!smooth || end - start < 2) { for (int k = start + 1; k <= end; k++) path.AddLine(pts[k], pts[k]); return; }
            for (int k = start; k < end; k++)
            {
                var p0 = pts[Math.Max(start, k - 1)]; var p1 = pts[k]; var p2 = pts[k + 1]; var p3 = pts[Math.Min(end, k + 2)];
                path.AddBezier(p1.X, p1.Y, p1.X + (p2.X - p0.X) / 6, p1.Y + (p2.Y - p0.Y) / 6, p2.X - (p3.X - p1.X) / 6, p2.Y - (p3.Y - p1.Y) / 6, p2.X, p2.Y);
            }
        }

        void DrawPointLabel(Canvas g, ChartLabel label, ChartDataItem item, ChartSeries series, PointF p, Color seriesColor)
        {
            string? text = LabelText(label, item, series) ?? (label.Formatter == null && string.IsNullOrEmpty(label.FormatterText) ? FormatNumber(item.Value ?? 0) : null);
            if (string.IsNullOrEmpty(text)) return;
            var color = label.Style.Color ?? Style.Get(Colour.Text);
            float d = label.Distance * Dpi, h = GetFont(label.Style).Height + 2;
            var sz = MeasureText(g, text, label.Style);
            RectangleF r;
            switch (label.Position)
            {
                case ChartLabelPosition.Bottom: r = new RectangleF(p.X - sz.Width, p.Y + d, sz.Width * 2, h); break;
                case ChartLabelPosition.Left: r = new RectangleF(p.X - d - sz.Width * 2, p.Y - h / 2, sz.Width * 2, h); break;
                case ChartLabelPosition.Right: r = new RectangleF(p.X + d, p.Y - h / 2, sz.Width * 2, h); break;
                default: r = new RectangleF(p.X - sz.Width, p.Y - d - h, sz.Width * 2, h); break;
            }
            var align = label.Position == ChartLabelPosition.Left ? ChartAlign.Right : label.Position == ChartLabelPosition.Right ? ChartAlign.Left : ChartAlign.Center;
            if (label.Rotate != 0) { DrawRotatedText(g, text, label.Style, color, new PointF(r.X + r.Width / 2, r.Y + h / 2), -label.Rotate, ChartAlign.Center); return; }
            DrawText(g, text, label.Style.Color.HasValue ? label.Style : new ChartTextStyle(label.Style.FontSize, color, label.Style.Bold), r, align, ChartAlign.Center);
        }

        internal void DrawSymbol(Canvas g, ChartSymbol symbol, PointF p, float r, Brush fill, Pen pen)
        {
            using (var path = SymbolPath(symbol, p, r))
            {
                if (path == null) return;
                g.Fill(fill, path);
                g.Draw(pen, path);
            }
        }

        internal static GraphicsPath? SymbolPath(ChartSymbol symbol, PointF p, float r)
        {
            if (symbol == ChartSymbol.None || r <= 0) return null;
            var path = new GraphicsPath();
            switch (symbol)
            {
                case ChartSymbol.Rect: path.AddRectangle(new RectangleF(p.X - r, p.Y - r, r * 2, r * 2)); break;
                case ChartSymbol.RoundRect: path.AddPath(RoundedRect(new RectangleF(p.X - r, p.Y - r, r * 2, r * 2), r * .5F), false); break;
                case ChartSymbol.Triangle: path.AddPolygon(new[] { new PointF(p.X, p.Y - r), new PointF(p.X - r, p.Y + r * .8F), new PointF(p.X + r, p.Y + r * .8F) }); break;
                case ChartSymbol.Diamond: path.AddPolygon(new[] { new PointF(p.X, p.Y - r), new PointF(p.X + r, p.Y), new PointF(p.X, p.Y + r), new PointF(p.X - r, p.Y) }); break;
                case ChartSymbol.Arrow: path.AddPolygon(new[] { new PointF(p.X, p.Y - r), new PointF(p.X + r * .8F, p.Y + r), new PointF(p.X, p.Y + r * .4F), new PointF(p.X - r * .8F, p.Y + r) }); break;
                case ChartSymbol.Pin:
                    path.AddEllipse(p.X - r, p.Y - r, r * 2, r * 2);
                    path.AddLine(p.X - r * .5F, p.Y + r * .6F, p.X, p.Y + r * 1.6F);
                    path.AddLine(p.X, p.Y + r * 1.6F, p.X + r * .5F, p.Y + r * .6F);
                    path.CloseFigure(); break;
                default: path.AddEllipse(p.X - r, p.Y - r, r * 2, r * 2); break;
            }
            return path;
        }

        void DrawScatter(Canvas g, CartSeries info, RectangleF plot, Func<int, float> indexPos, Func<double, int, float> valuePos, float anim)
        {
            var s = info.Series;
            if (s.Data.Count == 0) return;
            var pts = BuildPoints(info, plot, indexPos, valuePos, out var valid);
            var color = SeriesColor(info.Index, s);
            var style = s.ItemStyle;
            float baseR = (float)s.SymbolSize / 2 * Dpi;
            var state = g.Save();
            g.SetClip(SeriesClip(plot, s.Clip, anim));
            bool radial = style.Radial && style.ColorStops != null && style.ColorStops.Count > 1;
            var brushes = new Dictionary<float, Brush>();
            for (int i = 0; i < pts.Length && i < s.Data.Count; i++)
            {
                if (!valid[i]) continue;
                var d = s.Data[i];
                float r = d.Size.HasValue ? (float)d.Size.Value / 2 * Dpi : baseR;
                if (r <= 0) r = 1;
                var c = ItemColor(info.Index, i, s, d);
                float alpha = style.Opacity * (d.ItemStyle?.Opacity ?? 1F);
                var cc = Alpha(c, alpha);
                if (radial)
                {
                    using (var path = SymbolPath(s.Symbol, pts[i], r))
                    {
                        if (path == null) continue;
                        using (var pgb = new PathGradientBrush(path))
                        {
                            pgb.CenterColor = Alpha(style.ColorStops![0], alpha);
                            pgb.SurroundColors = new[] { Alpha(style.ColorStops[style.ColorStops.Count - 1], alpha) };
                            g.Fill(pgb, path);
                        }
                        if (style.BorderColor.HasValue) using (var pen = CreatePen(Alpha(style.BorderColor.Value, alpha), style.BorderWidth)) g.Draw(pen, path);
                    }
                }
                else
                {
                    using (var path = SymbolPath(s.Symbol, pts[i], r))
                    {
                        if (path == null) continue;
                        using (var b = new SolidBrush(cc)) g.Fill(b, path);
                        if (style.BorderColor.HasValue) using (var pen = CreatePen(Alpha(style.BorderColor.Value, alpha), style.BorderWidth)) g.Draw(pen, path);
                    }
                }
                if (hitShapes.Count < 5000 && pts[i].X >= plot.Left && pts[i].X <= plot.Right && pts[i].Y >= plot.Top && pts[i].Y <= plot.Bottom)
                    hitShapes.Add(new ChartHitShape { SeriesIndex = info.Index, ItemIndex = i, Center = pts[i], Radius = Math.Max(r, 4 * Dpi), Anchor = pts[i] });
            }
            if (s.Label.Show)
            {
                for (int i = 0; i < pts.Length && i < s.Data.Count; i++)
                {
                    if (!valid[i]) continue;
                    DrawPointLabel(g, s.Label, s.Data[i], s, pts[i], color);
                }
            }
            g.Restore(state);
        }

        #endregion

        #region 标记

        void DrawMarkAreas(Canvas g, CartSeries info, RectangleF plot, Func<int, float> indexPos, Func<double, int, float> valuePos)
        {
            foreach (var ma in info.Series.MarkAreas)
            {
                foreach (var r in ma.Items)
                {
                    // 解析范围
                    double? x0 = r.XFrom, x1 = r.XTo, y0 = r.YFrom, y1 = r.YTo;
                    var xa = option.XAxis;
                    bool categoryX = xa.Type == ChartAxisType.Category;
                    if (r.XCategoryFrom != null || r.XCategoryTo != null)
                    {
                        int i0 = r.XCategoryFrom != null ? Math.Max(0, xa.Data.IndexOf(r.XCategoryFrom)) : 0;
                        int i1 = r.XCategoryTo != null ? Math.Max(0, xa.Data.IndexOf(r.XCategoryTo)) : Math.Max(0, xa.Data.Count - 1);
                        if (i1 < i0) { var t = i0; i0 = i1; i1 = t; }
                        // 类目边界
                        float p0 = indexPos(i0), p1 = indexPos(i1);
                        float step = plot.Width / (float)(cartScale!.D1 - cartScale.D0);
                        x0 = null; // 以像素处理
                        var rect = new RectangleF(p0 - step / 2, plot.Top, p1 - p0 + step, plot.Height);
                        if (r.YFrom.HasValue || r.YTo.HasValue) { rect.Y = valuePos(r.YTo ?? double.MaxValue, info.Series.YAxisIndex); rect.Height = valuePos(r.YFrom ?? double.MinValue, info.Series.YAxisIndex) - rect.Y; }
                        FillMarkArea(g, ma, r, rect, info);
                        continue;
                    }
                    if (x0 == null && x1 == null && y0 == null && y1 == null) continue;
                    if (categoryX)
                    {
                        int i0 = (int)Math.Round(x0 ?? 0), i1 = (int)Math.Round(x1 ?? Math.Max(0, info.Series.Data.Count - 1));
                        if (i1 < i0) { var t = i0; i0 = i1; i1 = t; }
                        float step = plot.Width / (float)(cartScale!.D1 - cartScale.D0);
                        float p0 = indexPos(i0) - step / 2, p1 = indexPos(i1) + step / 2;
                        var rect = new RectangleF(p0, plot.Top, p1 - p0, plot.Height);
                        if (y0.HasValue || y1.HasValue) { rect.Y = valuePos(y1 ?? cartScale!.YMax[0], info.Series.YAxisIndex); rect.Height = valuePos(y0 ?? cartScale!.YMin[0], info.Series.YAxisIndex) - rect.Y; }
                        FillMarkArea(g, ma, r, rect, info);
                    }
                    else
                    {
                        var sc = cartScale!;
                        float px0 = valuePos(x0 ?? sc.VMin, -1), px1 = valuePos(x1 ?? sc.VMax, -1);
                        float py0 = valuePos(y0 ?? (sc.YMin.Length > 0 ? sc.YMin[0] : 0), info.Series.YAxisIndex), py1 = valuePos(y1 ?? (sc.YMax.Length > 0 ? sc.YMax[0] : 1), info.Series.YAxisIndex);
                        var rect = RectangleF.FromLTRB(Math.Min(px0, px1), Math.Min(py0, py1), Math.Max(px0, px1), Math.Max(py0, py1));
                        rect.Intersect(plot);
                        FillMarkArea(g, ma, r, rect, info);
                    }
                }
            }
        }

        void FillMarkArea(Canvas g, ChartMarkArea ma, ChartMarkRange r, RectangleF rect, CartSeries info)
        {
            if (rect.Width <= 0 || rect.Height <= 0) return;
            var style = r.ItemStyle ?? ma.ItemStyle;
            var color = style.Color ?? ChartPalette.Default[0];
            g.Fill(Alpha(color, style.Opacity), rect);
            var label = ma.Label;
            if (label.Show && !string.IsNullOrEmpty(r.Name))
                DrawText(g, r.Name, label.Style, RectangleF.Inflate(rect, -4 * Dpi, -2 * Dpi), ChartAlign.Center, ChartAlign.Top);
        }

        void DrawMarkLines(Canvas g, CartSeries info, RectangleF plot, Func<int, float> indexPos, Func<double, int, float> valuePos)
        {
            foreach (var ml in info.Series.MarkLines)
            {
                if (ml.X.HasValue && option.XAxis.Type == ChartAxisType.Value)
                {
                    float x = valuePos(ml.X.Value, -1);
                    using (var pen = CreatePen(ml.LineStyle.Color ?? Color.FromArgb(84, 112, 198), ml.LineStyle.Width, ml.LineStyle.Type)) Line(g, pen, x, plot.Top, x, plot.Bottom);
                    if (ml.Label.Show && ml.Name != null) DrawText(g, ml.Name, ml.Label.Style, new RectangleF(x + 4 * Dpi, plot.Top, 200 * Dpi, 20 * Dpi), ChartAlign.Left, ChartAlign.Top);
                }
                if (ml.Y.HasValue)
                {
                    float y = valuePos(ml.Y.Value, info.Series.YAxisIndex);
                    using (var pen = CreatePen(ml.LineStyle.Color ?? Color.FromArgb(84, 112, 198), ml.LineStyle.Width, ml.LineStyle.Type)) Line(g, pen, plot.Left, y, plot.Right, y);
                    if (ml.Label.Show && ml.Name != null) DrawText(g, ml.Name, ml.Label.Style, new RectangleF(plot.Right - 200 * Dpi, y - 20 * Dpi, 200 * Dpi, 20 * Dpi), ChartAlign.Right, ChartAlign.Bottom);
                }
            }
        }

        #endregion
    }
}
