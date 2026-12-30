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
    /// Chart V2 渲染：雷达图、漏斗图、极坐标柱状图
    /// </summary>
    public partial class ChartV2
    {
        internal ChartRadar RadarConfig => option.Radar ??= new ChartRadar();

        #region 雷达图

        internal void RenderRadar(Canvas g, RectangleF area, List<ChartSeries> radars, float anim)
        {
            var radar = RadarConfig;
            if (radar.Indicators.Count == 0)
            {
                foreach (var d in radars[0].Data) radar.Indicators.Add(new ChartRadar.Indicator(d.Name ?? "", Math.Max(100, d.Value ?? 100)));
                if (radar.Indicators.Count == 0) return;
            }
            int n = radar.Indicators.Count;
            float dpi = Dpi;
            var center = new PointF(area.X + area.Width * radar.Center.X, area.Y + area.Height * radar.Center.Y);
            float R = Math.Min(area.Width, area.Height) / 2 * radar.Radius * Math.Max(.01F, anim);
            // 角度：从正上方开始顺时针
            float[] angles = new float[n];
            for (int i = 0; i < n; i++) angles[i] = -90 + 360F * i / n;

            // 分隔区域与线
            var areaColors = radar.SplitAreaColors ?? new[] { Color.FromArgb(255, 255, 255, 255), Color.FromArgb(0, 0, 0, 0) };
            var themeBg = Style.Get(Colour.BgContainer);
            var themeFill = Style.Get(Colour.FillTertiary);
            int split = Math.Max(1, radar.SplitNumber);
            for (int k = split; k >= 1; k--)
            {
                float r = R * k / split;
                using (var path = radar.ShapeCircle ? CirclePath(center, r) : PolygonPath(center, r, angles))
                {
                    if (radar.ShowSplitArea && k < split)
                    {
                        var c = (k % 2 == 0) ? (areaColors.Length > 0 ? areaColors[0] : themeBg) : (areaColors.Length > 1 ? areaColors[1] : themeFill);
                        if (c.A > 0) g.Fill(c, path);
                    }
                    if (radar.ShowSplitLine) using (var pen = CreatePen(Style.Get(Colour.BorderColor), 1)) g.Draw(pen, path);
                }
            }
            // 轴线与名称
            if (radar.ShowAxisLine) using (var pen = CreatePen(Style.Get(Colour.BorderColor), 1)) foreach (var a in angles) g.DrawLine(pen, center, Polar(center, R, a));
            var nameStyle = radar.AxisNameStyle;
            var nameColor = TextColor(nameStyle);
            for (int i = 0; i < n; i++)
            {
                var p = Polar(center, R + 14 * dpi, angles[i]);
                var sz = MeasureText(g, radar.Indicators[i].Name, nameStyle);
                float x = p.X, y = p.Y;
                if (Math.Abs(Math.Cos(angles[i] * Math.PI / 180)) < .01F) x -= sz.Width / 2;
                else if (Math.Cos(angles[i] * Math.PI / 180) < 0) x -= sz.Width;
                y -= sz.Height / 2;
                DrawText(g, radar.Indicators[i].Name, nameStyle, new RectangleF(x - 2, y, sz.Width + 4, sz.Height), ChartAlign.Center, ChartAlign.Center);
            }

            // 系列
            foreach (var s in radars)
            {
                int si = option.Series.IndexOf(s);
                var color = SeriesColor(si, s);
                var pts = new PointF[n];
                for (int i = 0; i < n; i++)
                {
                    var ind = radar.Indicators[i];
                    double v = i < s.Data.Count ? s.Data[i].Value ?? ind.Min : ind.Min;
                    double t = (v - ind.Min) / (ind.Max - ind.Min);
                    if (double.IsNaN(t) || t < 0) t = 0; if (t > 1) t = 1;
                    pts[i] = Polar(center, R * (float)t, angles[i]);
                }
                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(pts);
                    var areaStyle = s.AreaStyle;
                    if (areaStyle != null) using (var b = new SolidBrush(Alpha(areaStyle.Color ?? color, areaStyle.Opacity))) g.Fill(b, path);
                    using (var pen = CreatePen(LineStyleColor(s, color), s.LineStyle.Width, s.LineStyle.Type)) g.Draw(pen, path);
                }
                if (s.ShowSymbol && s.Symbol != ChartSymbol.None)
                {
                    float r = (float)s.SymbolSize / 2 * dpi;
                    using (var fill = new SolidBrush(s.ItemStyle.Color ?? Style.Get(Colour.BgContainer)))
                    using (var pen = CreatePen(color, 1))
                        foreach (var p in pts) DrawSymbol(g, s.Symbol, p, r, fill, pen);
                }
                if (s.Label.Show)
                {
                    for (int i = 0; i < n && i < s.Data.Count; i++)
                        DrawPointLabel(g, s.Label, s.Data[i], s, pts[i], color);
                }
                hitShapes.Add(new ChartHitShape { SeriesIndex = si, ItemIndex = 0, Polygon = pts, Anchor = pts[0] });
            }
        }

        static GraphicsPath CirclePath(PointF c, float r)
        {
            var path = new GraphicsPath();
            path.AddEllipse(c.X - r, c.Y - r, r * 2, r * 2);
            return path;
        }

        static GraphicsPath PolygonPath(PointF c, float r, float[] angles)
        {
            var path = new GraphicsPath();
            var pts = new PointF[angles.Length];
            for (int i = 0; i < angles.Length; i++) pts[i] = Polar(c, r, angles[i]);
            path.AddPolygon(pts);
            return path;
        }

        #endregion

        #region 漏斗图

        internal void RenderFunnel(Canvas g, RectangleF area, List<ChartSeries> funnels, float anim)
        {
            // 多漏斗系列重叠绘制，z 值大者在上（与 ECharts 一致）
            var order = new List<ChartSeries>(funnels);
            order.Sort((a, b) => a.Z != b.Z ? a.Z.CompareTo(b.Z) : funnels.IndexOf(a).CompareTo(funnels.IndexOf(b)));
            var state = g.Save();
            if (anim < 1) g.SetClip(new RectangleF(area.X, area.Y - 2, area.Width, area.Height * anim + 2));
            foreach (var s in order) RenderFunnelSingle(g, area, s, option.Series.IndexOf(s));
            g.Restore(state);
        }

        void RenderFunnelSingle(Canvas g, RectangleF area, ChartSeries s, int seriesIndex)
        {
            int n = s.Data.Count;
            if (n == 0) return;
            float dpi = Dpi, gap = s.FunnelGap * dpi;
            // 漏斗区域（ECharts：left/top/right/bottom 默认 80/60/80/60）
            float fx = s.Left.IsAuto ? 80 * dpi : s.Left.Resolve(area.Width, dpi);
            float fy = s.Top.IsAuto ? 60 * dpi : s.Top.Resolve(area.Height, dpi);
            float fw = s.Width.IsAuto ? Math.Max(1, area.Width - 160 * dpi) : s.Width.Resolve(area.Width, dpi);
            float fh = s.Height.IsAuto ? Math.Max(1, area.Height - 120 * dpi) : s.Height.Resolve(area.Height, dpi);
            var view = new RectangleF(area.X + fx, area.Y + fy, Math.Max(1, fw), Math.Max(1, fh));

            var order = new List<int>();
            for (int i = 0; i < n; i++) order.Add(i);
            if (s.Sort == ChartFunnelSort.Descending) order.Sort((a, b) => (s.Data[b].Value ?? 0).CompareTo(s.Data[a].Value ?? 0));
            else if (s.Sort == ChartFunnelSort.Ascending) order.Sort((a, b) => (s.Data[a].Value ?? 0).CompareTo(s.Data[b].Value ?? 0));

            double maxV = double.MinValue, minV = double.MaxValue, total = 0;
            foreach (var d in s.Data) { var v = d.Value ?? 0; maxV = Math.Max(maxV, v); minV = Math.Min(minV, v); total += Math.Max(0, v); }
            if (minV > 0) minV = 0;
            if (maxV - minV < 1e-12) maxV = minV + 1;
            float maxW = view.Width * s.FunnelMaxSize, minW = view.Width * s.FunnelMinSize;
            float sliceH = (view.Height - gap * (n - 1)) / n;
            var widths = new float[n];
            for (int i = 0; i < n; i++)
            {
                var v = s.Data[i].Value ?? 0;
                double p = (v - minV) / (maxV - minV);
                if (p < 0) p = 0; if (p > 1) p = 1;
                widths[i] = minW + (maxW - minW) * (float)p;
            }
            float y = view.Y;
            var labels = new List<Tuple<ChartLabel, string, PointF[], RectangleF>>();
            for (int k = 0; k < n; k++)
            {
                int i = order[k];
                float wTop = widths[i];
                float wBottom = k + 1 < n ? widths[order[k + 1]] : minW;
                float leftTop = view.X + (view.Width - wTop) / 2, leftBottom = view.X + (view.Width - wBottom) / 2;
                if (s.FunnelAlign == ChartAlign.Left) { leftTop = view.X; leftBottom = view.X; }
                else if (s.FunnelAlign == ChartAlign.Right) { leftTop = view.Right - wTop; leftBottom = view.Right - wBottom; }
                var pts = new[] { new PointF(leftTop, y), new PointF(leftTop + wTop, y), new PointF(leftBottom + wBottom, y + sliceH), new PointF(leftBottom, y + sliceH) };
                var item = s.Data[i];
                var color = ItemColor(seriesIndex, i, s, item);
                var style = item.ItemStyle ?? s.ItemStyle;
                var fillColor = Alpha(color, style.Opacity);
                var borderColor = style.BorderColor ?? Color.White;
                var borderW = style.BorderWidth > 0 ? style.BorderWidth : 1F;
                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(pts);
                    if (style.ColorStops != null && style.ColorStops.Count > 1)
                    {
                        using (var b = new LinearGradientBrush(new PointF(0, y), new PointF(0, y + sliceH), style.ColorStops[0], style.ColorStops[style.ColorStops.Count - 1])) g.Fill(b, path);
                    }
                    else using (var b = new SolidBrush(fillColor)) g.Fill(b, path);
                    if (borderW > 0) using (var pen = CreatePen(borderColor, borderW)) g.Draw(pen, path);
                }
                hitShapes.Add(new ChartHitShape { SeriesIndex = seriesIndex, ItemIndex = i, Polygon = pts, Anchor = new PointF((pts[0].X + pts[1].X + pts[2].X + pts[3].X) / 4, y + sliceH / 2) });
                var label = item.Label ?? (s.Label.Show ? s.Label : null);
                if (label != null && label.Show)
                {
                    double v = item.Value ?? 0;
                    string? text = LabelText(label, item, s, total > 0 ? v / total * 100 : 0) ?? item.Name;
                    if (!string.IsNullOrEmpty(text))
                    {
                        var pos = label.Position;
                        bool inside = pos == ChartLabelPosition.Inside || pos == ChartLabelPosition.Center || pos == ChartLabelPosition.InsideTop || pos == ChartLabelPosition.InsideBottom || pos == ChartLabelPosition.InsideLeft || pos == ChartLabelPosition.InsideRight;
                        if (inside)
                        {
                            var mid = new PointF((pts[0].X + pts[1].X + pts[2].X + pts[3].X) / 4, (pts[0].Y + pts[1].Y + pts[2].Y + pts[3].Y) / 4);
                            var align = pos == ChartLabelPosition.InsideLeft ? ChartAlign.Left : pos == ChartLabelPosition.InsideRight ? ChartAlign.Right : ChartAlign.Center;
                            DrawText(g, text!, label.Style, new RectangleF(mid.X - 200 * dpi, mid.Y - 20 * dpi, 400 * dpi, 40 * dpi), align, ChartAlign.Center);
                        }
                        else labels.Add(Tuple.Create(label, text!, pts, new RectangleF(view.X, view.Y, view.Width, view.Height)));
                    }
                }
                y += sliceH + gap;
            }
            // 外侧标签（默认右侧，与 ECharts funnel 默认 label.position='outer' 一致）
            foreach (var l in labels)
            {
                var label = l.Item1; var text = l.Item2; var pts = l.Item3;
                bool left = label.Position == ChartLabelPosition.Left;
                float lineLen = s.LabelLineLength * dpi;
                float x1, y1, x2;
                if (left) { x1 = (pts[3].X + pts[0].X) / 2; y1 = (pts[3].Y + pts[0].Y) / 2; x2 = x1 - lineLen; }
                else { x1 = (pts[1].X + pts[2].X) / 2; y1 = (pts[1].Y + pts[2].Y) / 2; x2 = x1 + lineLen; }
                if (s.LabelLineShow)
                {
                    using (var pen = CreatePen(Style.Get(Colour.TextSecondary), 1F, ChartLineType.Solid))
                    {
                        g.DrawLine(pen, x1, y1, x2, y1);
                    }
                }
                float textX = left ? x2 - 5 * dpi : x2 + 5 * dpi;
                float ty = y1 - 20 * dpi;
                var sz = MeasureText(g, text, label.Style);
                if (left)
                {
                    if (textX - sz.Width < canvasRect.Left + 2) textX = canvasRect.Left + 2 + sz.Width;
                    DrawText(g, text, label.Style, new RectangleF(textX - 300 * dpi, ty, 300 * dpi, 40 * dpi), ChartAlign.Right, ChartAlign.Center);
                }
                else
                {
                    if (textX + sz.Width > canvasRect.Right - 2) textX = canvasRect.Right - 2 - sz.Width;
                    DrawText(g, text, label.Style, new RectangleF(textX, ty, 300 * dpi, 40 * dpi), ChartAlign.Left, ChartAlign.Center);
                }
            }
        }

        #endregion

        #region 极坐标柱状图

        internal void RenderPolar(Canvas g, RectangleF area, List<ChartSeries> polars, float anim)
        {
            var groups = new List<int>();
            foreach (var s in polars) if (!groups.Contains(s.PolarIndex)) groups.Add(s.PolarIndex);
            foreach (var pi in groups)
            {
                var list = new List<ChartSeries>();
                foreach (var s in polars) if (s.PolarIndex == pi) list.Add(s);
                RenderPolarSingle(g, area, list, pi, anim);
            }
        }

        void RenderPolarSingle(Canvas g, RectangleF area, List<ChartSeries> polars, int pi, float anim)
        {
            var polar = pi < option.Polars.Count ? option.Polars[pi] : new ChartPolar();
            var angleAxis = pi < option.AngleAxes.Count ? option.AngleAxes[pi] : new ChartAngleAxis();
            var radiusAxis = pi < option.RadiusAxes.Count ? option.RadiusAxes[pi] : new ChartRadiusAxis();
            float dpi = Dpi;
            var center = new PointF(area.X + area.Width * polar.Center.X, area.Y + area.Height * polar.Center.Y);
            float R = Math.Min(area.Width, area.Height) / 2 * polar.Radius;

            int n = angleAxis.Data.Count;
            foreach (var s in polars) n = Math.Max(n, s.Data.Count);
            if (n == 0) return;

            // 径向范围
            double lo = radiusAxis.Min ?? 0, hi = radiusAxis.Max ?? 0;
            if (!radiusAxis.Max.HasValue || !radiusAxis.Min.HasValue)
            {
                double mx = double.MinValue, mn = double.MaxValue;
                foreach (var s in polars) foreach (var d in s.Data) if (d.Value.HasValue) { mx = Math.Max(mx, d.Value.Value); mn = Math.Min(mn, d.Value.Value); }
                NiceScale(radiusAxis.Min ?? Math.Min(mn, 0), radiusAxis.Max ?? mx, radiusAxis.SplitNumber, out var nlo, out var nhi, out var interval);
                if (!radiusAxis.Min.HasValue) lo = nlo;
                if (!radiusAxis.Max.HasValue) hi = nhi;
            }
            if (hi - lo < 1e-9) hi = lo + 1;
            NiceScale(lo, hi, radiusAxis.SplitNumber, out lo, out hi, out var rInterval);

            float start = angleAxis.StartAngle, end = angleAxis.EndAngle ?? polar.EndAngle ?? (angleAxis.Clockwise ? start - 360 : start + 360);
            // 转为 GDI 角度（顺时针为正）
            float g0 = -start, g1 = -end;
            float band = (g1 - g0) / n;
            int dir = band >= 0 ? 1 : -1;
            var borderColor = Style.Get(Colour.BorderColor);

            // 网格（径向分隔弧）与径向轴标签
            var ticks = Ticks(lo, hi, rInterval);
            var ray = new PointF((float)Math.Cos(g0 * Math.PI / 180), (float)Math.Sin(g0 * Math.PI / 180));
            var normal = new PointF(ray.Y, -ray.X);
            var labelStyle = TextStyleOf(radiusAxis.AxisLabel);
            for (int k = 0; k < ticks.Count; k++)
            {
                float r = R * (float)((ticks[k] - lo) / (hi - lo));
                if (r > .5F)
                {
                    using (var path = new GraphicsPath())
                    {
                        path.AddEllipse(center.X - r, center.Y - r, r * 2, r * 2);
                        using (var pen = CreatePen(radiusAxis.SplitLine.LineStyle.Color ?? borderColor, radiusAxis.SplitLine.LineStyle.Width)) g.Draw(pen, path);
                    }
                }
                if (radiusAxis.Show && radiusAxis.AxisLabel.Show && (k > 0 || pi == 0))
                {
                    var p = new PointF(center.X + ray.X * r, center.Y + ray.Y * r);
                    if (k > 0 || r > 0) using (var pen = CreatePen(borderColor, 1)) Line(g, pen, p.X, p.Y, p.X + normal.X * 5 * dpi, p.Y + normal.Y * 5 * dpi);
                    var lb = radiusAxis.AxisLabel.Formatter != null ? radiusAxis.AxisLabel.Formatter(ticks[k], k) : FormatTick(ticks[k], rInterval);
                    if (!string.IsNullOrEmpty(lb))
                    {
                        var sz = MeasureText(g, lb, labelStyle);
                        float w = sz.Width + 6 * dpi;
                        var nx = p.X + normal.X * 6 * dpi; var ny = p.Y + normal.Y * 6 * dpi;
                        // 标签位于刻度外侧（沿法线方向）
                        RectangleF lr = Math.Abs(normal.X) >= Math.Abs(normal.Y)
                            ? (normal.X < 0 ? new RectangleF(nx - w, p.Y - sz.Height, w, sz.Height) : new RectangleF(nx, p.Y - sz.Height, w, sz.Height))
                            : (normal.Y < 0 ? new RectangleF(p.X - w, ny - sz.Height, w * 2, sz.Height) : new RectangleF(p.X - w, ny, w * 2, sz.Height));
                        DrawText(g, lb, labelStyle, lr, Math.Abs(normal.X) >= Math.Abs(normal.Y) ? (normal.X < 0 ? ChartAlign.Right : ChartAlign.Left) : ChartAlign.Center, ChartAlign.Center);
                    }
                }
            }

            // 角度轴：轴线（起点边 → 圆心 → 终点边）、类目分隔线、标签
            if (angleAxis.AxisLine.Show)
            {
                using (var pen = CreatePen(angleAxis.AxisLine.Color ?? borderColor, angleAxis.AxisLine.Width))
                {
                    var ps = Polar(center, R, g0);
                    var pe = Polar(center, R, g1);
                    Line(g, pen, ps.X, ps.Y, center.X, center.Y);
                    Line(g, pen, center.X, center.Y, pe.X, pe.Y);
                    // 末端小刻度
                    Line(g, pen, ps.X, ps.Y, ps.X + normal.X * 5 * dpi * dir, ps.Y + normal.Y * 5 * dpi * dir);
                    var normalEnd = new PointF((float)Math.Sin(g1 * Math.PI / 180), -(float)Math.Cos(g1 * Math.PI / 180));
                    Line(g, pen, pe.X, pe.Y, pe.X - normalEnd.X * 5 * dpi * dir, pe.Y - normalEnd.Y * 5 * dpi * dir);
                }
            }
            var angleStyle = TextStyleOf(angleAxis.AxisLabel);
            for (int i = 0; i <= n; i++)
            {
                float a = g0 + band * i;
                if (angleAxis.AxisLine.Show && i > 0 && i < n) using (var pen = CreatePen(Style.Get(Colour.Split), 1)) Line(g, pen, center.X, center.Y, Polar(center, R, a).X, Polar(center, R, a).Y);
                if (i == n) break;
                if (!angleAxis.Show || !angleAxis.AxisLabel.Show || i >= angleAxis.Data.Count) continue;
                float mid = g0 + band * (i + .5F);
                var p = Polar(center, R + 10 * dpi, mid);
                var lb = angleAxis.Data[i];
                var sz = MeasureText(g, lb, angleStyle);
                if (angleAxis.AxisLabel.Rotate != 0) DrawRotatedText(g, lb, angleStyle, TextColor(angleStyle), p, angleAxis.AxisLabel.Rotate, ChartAlign.Center);
                else DrawText(g, lb, angleStyle, new RectangleF(p.X - sz.Width / 2 - 2, p.Y - sz.Height / 2, sz.Width + 4, sz.Height), ChartAlign.Center, ChartAlign.Center);
            }

            // 柱条（同一极坐标系内的系列按角度分组）
            float bandW = band * (1 - (polars.Count > 0 ? polars[0].BarCategoryGap : .2F));
            float each = bandW / Math.Max(1, polars.Count);
            foreach (var s in polars)
            {
                int si = option.Series.IndexOf(s);
                int idx = polars.IndexOf(s);
                int count = s.Data.Count;
                for (int i = 0; i < count && i < n; i++)
                {
                    var d = s.Data[i];
                    if (!d.Value.HasValue) continue;
                    float r1 = R * (float)(Math.Max(0, d.Value.Value - lo) / (hi - lo));
                    float a0 = g0 + band * i + (band - bandW) / 2 + each * idx;
                    float a1 = a0 + each * .9F * anim;
                    var color = ItemColor(si, i, s, d);
                    var style = d.ItemStyle ?? s.ItemStyle;
                    using (var path = SectorPath(center, 0, r1, Math.Min(a0, a1), Math.Max(a0, a1), style.BorderRadius * dpi))
                    {
                        if (style.ColorStops != null && style.ColorStops.Count > 1)
                        {
                            using (var b = new LinearGradientBrush(new PointF(0, center.Y - r1), new PointF(0, center.Y + r1), style.ColorStops[0], style.ColorStops[style.ColorStops.Count - 1])) g.Fill(b, path);
                        }
                        else using (var b = new SolidBrush(Alpha(color, style.Opacity))) g.Fill(b, path);
                        if (style.BorderColor.HasValue) using (var pen = CreatePen(style.BorderColor.Value, style.BorderWidth)) g.Draw(pen, path);
                    }
                    hitShapes.Add(new ChartHitShape { SeriesIndex = si, ItemIndex = i, Center = center, R0 = 0, R1 = r1, A0 = Math.Min(a0, a1), A1 = Math.Max(a0, a1) });
                    // 标签
                    var label = d.Label ?? (s.Label.Show ? s.Label : null);
                    if (label != null && label.Show && anim >= 1)
                    {
                        string? text = label.Formatter != null ? label.Formatter(d, s) : FormatNumber(d.Value.Value);
                        if (!string.IsNullOrEmpty(text))
                        {
                            float mid = (a0 + a1) / 2;
                            var p = Polar(center, r1 + GetFont(label.Style).Height / 2 + 2 * dpi, mid);
                            if (label.Position == ChartLabelPosition.Radial)
                            {
                                float angle = mid + 90;
                                if (Math.Cos(mid * Math.PI / 180) < 0) angle += 180;
                                DrawRotatedText(g, text, label.Style, TextColor(label.Style), p, angle, ChartAlign.Center);
                            }
                            else if (label.Position == ChartLabelPosition.Tangential)
                            {
                                float angle = mid;
                                if (Math.Cos(mid * Math.PI / 180) < 0) angle += 180;
                                DrawRotatedText(g, text, label.Style, TextColor(label.Style), p, angle, ChartAlign.Center);
                            }
                            else DrawText(g, text, label.Style, new RectangleF(p.X - 50 * dpi, p.Y - 10 * dpi, 100 * dpi, 20 * dpi), ChartAlign.Center, ChartAlign.Center);
                        }
                    }
                }
            }
        }

        #endregion
    }
}
