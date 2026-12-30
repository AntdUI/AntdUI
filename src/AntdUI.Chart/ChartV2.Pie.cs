// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace AntdUI
{
    /// <summary>
    /// Chart V2 渲染：饼图（环形、玫瑰图、padAngle、圆角、富文本标签、视觉引导线）
    /// </summary>
    public partial class ChartV2
    {
        internal void RenderPie(Canvas g, RectangleF area, List<ChartSeries> pies, float anim)
        {
            float w = area.Width / pies.Count;
            float x = area.X;
            foreach (var s in pies)
            {
                RenderPieSingle(g, new RectangleF(x, area.Y, w, area.Height), s, option.Series.IndexOf(s), anim);
                x += w;
            }
        }

        static PointF Polar(PointF c, float r, float deg)
        {
            double rad = deg * Math.PI / 180;
            return new PointF(c.X + r * (float)Math.Cos(rad), c.Y + r * (float)Math.Sin(rad));
        }

        /// <summary>
        /// 解析半径（0~1 为相对比例，大于 1 为像素）
        /// </summary>
        static float ResolveRadius(float v, float minSide, float dpi) => v > 1 ? v * dpi : minSide / 2 * v;

        /// <summary>
        /// 扇形路径（支持圆角、内外半径），角度为 GDI 度数
        /// </summary>
        internal static GraphicsPath SectorPath(PointF c, float r0, float r1, float a0, float a1, float radius)
        {
            var path = new GraphicsPath();
            if (r1 <= 0) return path;
            float sweep = a1 - a0;
            if (Math.Abs(sweep) >= 359.99F || Math.Abs(sweep) < .01F)
            {
                path.AddEllipse(c.X - r1, c.Y - r1, r1 * 2, r1 * 2);
                if (r0 > 0) path.AddEllipse(c.X - r0, c.Y - r0, r0 * 2, r0 * 2);
                return path;
            }
            int dir = sweep > 0 ? 1 : -1;
            if (radius > 0)
            {
                // 圆角半径受径向厚度与扇区角度共同限制
                float thick = r0 > 0 ? r1 - r0 : r1;
                float r = Math.Min(radius, thick / 2);
                float offO = 0, offI = 0;
                for (int k = 0; k < 12; k++)
                {
                    offO = (float)(Math.Asin(r / (r1 - r)) * 180 / Math.PI);
                    offI = r0 > 0 ? (float)(Math.Asin(r / (r0 + r)) * 180 / Math.PI) : 0;
                    if (2 * (offO + offI) < Math.Abs(sweep)) break;
                    r *= .7F;
                    if (r < .5F) { r = 0; break; }
                }
                if (r > 0)
                {
                    var outer = new RectangleF(c.X - r1, c.Y - r1, r1 * 2, r1 * 2);
                    path.StartFigure();
                    path.AddArc(outer, a0 + dir * offO, sweep - dir * 2 * offO);
                    // 末端外角
                    Corner(path, Polar(c, r1 - r, a1 - dir * offO), Polar(c, r1, a1 - dir * offO), Polar(c, Dist(r1 - r, r), a1), dir, r);
                    if (r0 > 0)
                    {
                        path.AddLine(Polar(c, Dist(r0 + r, r), a1), Polar(c, Dist(r0 + r, r), a1));
                        // 末端内角
                        Corner(path, Polar(c, r0 + r, a1 - dir * offI), Polar(c, r0, a1 - dir * offI), Polar(c, Dist(r0 + r, r), a1), -dir, r);
                        var inner = new RectangleF(c.X - r0, c.Y - r0, r0 * 2, r0 * 2);
                        path.AddArc(inner, a1 - dir * offI, -(sweep - dir * 2 * offI));
                        // 起始端内角
                        Corner(path, Polar(c, r0 + r, a0 + dir * offI), Polar(c, r0, a0 + dir * offI), Polar(c, Dist(r0 + r, r), a0), dir, r);
                        path.AddLine(Polar(c, Dist(r1 - r, r), a0), Polar(c, Dist(r1 - r, r), a0));
                    }
                    else
                    {
                        path.AddLine(c, c);
                        path.AddLine(Polar(c, Dist(r1 - r, r), a0), Polar(c, Dist(r1 - r, r), a0));
                    }
                    // 起始端外角
                    Corner(path, Polar(c, r1 - r, a0 + dir * offO), Polar(c, Dist(r1 - r, r), a0), Polar(c, r1, a0 + dir * offO), dir, r);
                    path.CloseFigure();
                    return path;
                }
            }
            // 直角
            var outerR = new RectangleF(c.X - r1, c.Y - r1, r1 * 2, r1 * 2);
            path.AddArc(outerR, a0, sweep);
            if (r0 > 0)
            {
                var innerR = new RectangleF(c.X - r0, c.Y - r0, r0 * 2, r0 * 2);
                path.AddArc(innerR, a1, -sweep);
            }
            else path.AddLine(Polar(c, r1, a1), c);
            path.CloseFigure();
            return path;
        }

        /// <summary>直角边上的切点到圆心的距离</summary>
        static float Dist(float d, float r) => (float)Math.Sqrt(Math.Max(0, d * d - r * r));

        /// <summary>
        /// 圆角弧（圆心 pc，从 from 到 to，沿 travel 方向）
        /// </summary>
        static void Corner(GraphicsPath path, PointF pc, PointF from, PointF to, int travel, float r)
        {
            float a = (float)(Math.Atan2(from.Y - pc.Y, from.X - pc.X) * 180 / Math.PI);
            float b = (float)(Math.Atan2(to.Y - pc.Y, to.X - pc.X) * 180 / Math.PI);
            float d = b - a;
            while (d > 180) d -= 360;
            while (d < -180) d += 360;
            float sw = travel > 0 ? (d < 0 ? d + 360 : d) : (d > 0 ? d - 360 : d);
            const int n = 8;
            for (int k = 1; k <= n; k++)
            {
                double rad = (a + sw * k / n) * Math.PI / 180;
                var p = new PointF(pc.X + r * (float)Math.Cos(rad), pc.Y + r * (float)Math.Sin(rad));
                path.AddLine(p, p);
            }
        }

        void RenderPieSingle(Canvas g, RectangleF area, ChartSeries s, int seriesIndex, float anim)
        {
            int n = s.Data.Count;
            if (n == 0) return;
            float dpi = Dpi;
            float minSide = Math.Min(area.Width, area.Height);
            float R1 = ResolveRadius(s.Radius[s.Radius.Length - 1], minSide, dpi), R0 = s.Radius.Length > 1 ? ResolveRadius(s.Radius[0], minSide, dpi) : 0;
            if (R0 >= R1) R0 = 0;
            var center = new PointF(area.X + area.Width * s.Center.X, area.Y + area.Height * s.Center.Y);

            double total = 0, maxV = double.MinValue;
            int valid = 0;
            foreach (var d in s.Data)
            {
                if (!d.Value.HasValue || d.Value.Value <= 0) continue;
                total += d.Value.Value; maxV = Math.Max(maxV, d.Value.Value); valid++;
            }
            if (total <= 0) return;

            // 角度
            var angles = new float[n];
            for (int i = 0; i < n; i++)
            {
                var d = s.Data[i];
                if (!d.Value.HasValue || d.Value.Value <= 0) { angles[i] = 0; continue; }
                angles[i] = s.RoseType == ChartRoseType.Area ? 360F / valid : (float)(d.Value.Value / total * 360);
            }
            angles = angles.Select(a => a * anim).ToArray();
            float pad = Math.Min(s.PadAngle, 360F / valid / 3) * anim;
            // ECharts 起始角 90 为正上方，GDI 角度以右侧为 0 顺时针为正
            float cur = -s.StartAngle;
            var labels = new List<PieLabel>();
            var lineColor = Style.Get(Colour.TextSecondary);
            for (int i = 0; i < n; i++)
            {
                float ang = angles[i];
                if (ang <= 0) { cur += s.Clockwise ? ang : -ang; continue; }
                float a0 = cur, a1 = cur + (s.Clockwise ? ang : -ang);
                if (s.Clockwise) a1 -= (valid > 1 ? pad : 0); else a1 += (valid > 1 ? pad : 0);
                cur += s.Clockwise ? ang : -ang;
                float r1 = R1;
                if (s.RoseType != ChartRoseType.None)
                {
                    // ECharts：roseType 半径按数值线性映射 [r0, r1]
                    double v = s.Data[i].Value!.Value;
                    double p = maxV > 0 ? v / maxV : 0;
                    r1 = R0 + (R1 - R0) * (float)p;
                }
                var item = s.Data[i];
                var style = item.ItemStyle ?? s.ItemStyle;
                var color = ItemColor(seriesIndex, i, s, item);
                color = Alpha(color, style.Opacity * (item.ItemStyle?.Opacity ?? 1F));
                float mid = (a0 + a1) / 2;
                var c = center;
                if (!item.Selected && s.SelectedMode)
                {
                    float off = s.SelectedOffset * dpi;
                    c = Polar(center, off, mid);
                }
                using (var path = SectorPath(c, R0, r1, a0, a1, style.BorderRadius * dpi))
                {
                    if (style.ColorStops != null && style.ColorStops.Count > 1)
                    {
                        using (var b = new LinearGradientBrush(new PointF(c.X - r1, c.Y - r1), new PointF(c.X + r1, c.Y + r1), style.ColorStops[0], style.ColorStops[style.ColorStops.Count - 1])) g.Fill(b, path);
                    }
                    else using (var b = new SolidBrush(color)) g.Fill(b, path);
                    // ECharts 饼图默认 1px 白色描边
                    float bw = style.BorderWidth > 0 ? style.BorderWidth : 1F;
                    using (var pen = CreatePen(style.BorderColor ?? Color.White, bw)) g.Draw(pen, path);
                }
                hitShapes.Add(new ChartHitShape { SeriesIndex = seriesIndex, ItemIndex = i, Center = c, R0 = R0, R1 = r1, A0 = Math.Min(a0, a1), A1 = Math.Max(a0, a1), IsPie = true, Radius = 0 });
                // 标签
                var label = item.Label ?? (s.Label.Show ? s.Label : null);
                if (label != null && label.Show)
                {
                    string? text = PieLabelText(label, item, s, total);
                    if (!string.IsNullOrEmpty(text))
                    {
                        var pos = label.Position;
                        if (pos == ChartLabelPosition.Outside || pos == ChartLabelPosition.Top) pos = ChartLabelPosition.Outside;
                        if (pos != ChartLabelPosition.Outside)
                        {
                            // 环形图中心标签仅在悬停时显示
                            if (pos == ChartLabelPosition.Center && R0 > 0) continue;
                            var rr = pos == ChartLabelPosition.Center ? 0 : (R0 + r1) / 2;
                            var p = Polar(c, rr, mid);
                            DrawLabelAt(g, text, label, p, ChartAlign.Center);
                        }
                        else labels.Add(new PieLabel { Text = text!, Label = label, Color = s.LabelLineColor ?? color, Mid = mid, R = r1, Center = c });
                    }
                }
            }
            // 引导线与外部标签（防重叠）
            if (labels.Count > 0 && s.LabelLineShow) DrawPieLabels(g, labels, s, lineColor);
            else if (labels.Count > 0) DrawPieLabels(g, labels, s, lineColor);
        }

        static string? PieLabelText(ChartLabel label, ChartDataItem item, ChartSeries s, double total)
        {
            var custom = LabelText(label, item, s, total > 0 ? (item.Value ?? 0) / total * 100 : 0);
            if (custom != null) return custom;
            // ECharts 饼图默认标签为数据名 {b}
            return item.Name ?? FormatNumber(item.Value ?? 0);
        }

        internal string? PieCenterText(ChartLabel label, ChartDataItem item, ChartSeries s)
        {
            if (!label.Show) return null;
            double total = 0;
            foreach (var d in s.Data) if (d.Value.HasValue && d.Value.Value > 0) total += d.Value.Value;
            double percent = total > 0 ? (item.Value ?? 0) / total * 100 : 0;
            var custom = LabelText(label, item, s, percent);
            if (custom != null) return custom;
            return item.Name ?? FormatNumber(item.Value ?? 0);
        }

        sealed class PieLabel
        {
            public string Text = "";
            public ChartLabel Label = new ChartLabel();
            public Color Color;
            public float Mid, R;
            public PointF Center;
        }

        void DrawPieLabels(Canvas g, List<PieLabel> labels, ChartSeries s, Color lineColor)
        {
            float dpi = Dpi, len1 = s.LabelLineLength * dpi, len2 = s.LabelLineLength2 * dpi;
            foreach (var side in new[] { true, false })
            {
                var list = labels.Where(l => (Math.Cos(l.Mid * Math.PI / 180) >= 0) == side).ToList();
                if (list.Count == 0) continue;
                float YOf(PieLabel l) => l.Center.Y + (float)Math.Sin(l.Mid * Math.PI / 180) * l.R;
                list.Sort((a, b) => YOf(a).CompareTo(YOf(b)));
                float lineH = GetFont(s.Label.Style).Height * (s.Label.Rich != null ? 1.6F : 1.5F);
                var ys = new float[list.Count];
                for (int i = 0; i < list.Count; i++) ys[i] = YOf(list[i]);
                if (s.AvoidLabelOverlap)
                {
                    for (int i = 1; i < list.Count; i++) if (ys[i] - ys[i - 1] < lineH) ys[i] = ys[i - 1] + lineH;
                    // 整体回移，保持标签组围绕原始中心
                    float origin = YOf(list[list.Count / 2]);
                    float shift = origin - ys[list.Count / 2];
                    for (int i = 0; i < list.Count; i++) ys[i] += shift;
                }
                for (int i = 0; i < list.Count; i++)
                {
                    var l = list[i];
                    var p0 = Polar(l.Center, l.R, l.Mid);
                    var p1 = Polar(l.Center, l.R + len1, l.Mid);
                    float y = ys[i];
                    float x1 = p1.X, x2 = x1 + (side ? len2 : -len2);
                    // 标签宽度
                    SizeF sz;
                    float textW = 0;
                    if (l.Label.Rich != null) { sz = MeasureRich(g, l.Text, l.Label.Style, l.Label.Rich); textW = sz.Width; }
                    else
                    {
                        float h = 0;
                        foreach (var line in l.Text.Split('\n')) { var ls = MeasureText(g, line, l.Label.Style); textW = Math.Max(textW, ls.Width); h += ls.Height * 1.2F; }
                        sz = new SizeF(textW, h);
                    }
                    if (len2 <= 0) x2 = side ? x1 + 4 * dpi : x1 - 4 * dpi;
                    float tx = side ? x2 + 4 * dpi : x2 - 4 * dpi - textW;
                    // 限制在控件范围内
                    if (tx + textW > canvasRect.Right - 2) tx = canvasRect.Right - 2 - textW;
                    if (tx < canvasRect.Left + 2) tx = canvasRect.Left + 2;
                    if (s.LabelLineShow)
                    {
                        using (var pen = CreatePen(l.Color, 1))
                        {
                            if (s.LabelLineSmooth)
                            {
                                using (var path = new GraphicsPath())
                                {
                                    path.AddLine(p0, p1);
                                    path.AddBezier(p1, new PointF(p1.X + (x2 - p1.X) * .5F, p1.Y), new PointF(x2 - (side ? 10 * dpi : -10 * dpi), y), new PointF(x2, y));
                                    g.Draw(pen, path);
                                }
                            }
                            else { g.DrawLine(pen, p0, p1); g.DrawLine(pen, p1, new PointF(x2, y)); }
                        }
                    }
                    if (len2 <= 0)
                    {
                        // 引导线只有一段：标签紧贴线尾
                        DrawLabelLines(g, l, p1, ChartAlign.Center);
                        continue;
                    }
                    if (l.Label.Rich != null) DrawRich(g, l.Text, l.Label.Style, TextColor(l.Label.Style), new PointF(tx, y - sz.Height / 2), ChartAlign.Left, l.Label.Rich);
                    else DrawLabelLines(g, l, new PointF(side ? x2 + 4 * dpi : x2 - 4 * dpi, y), side ? ChartAlign.Left : ChartAlign.Right);
                }
            }
        }

        void DrawLabelLines(Canvas g, PieLabel l, PointF anchor, ChartAlign align)
        {
            var lines = l.Text.Split('\n');
            float h = 0;
            foreach (var line in lines) h += MeasureText(g, line, l.Label.Style).Height * 1.2F;
            float y = anchor.Y - h / 2;
            foreach (var line in lines)
            {
                var sz = MeasureText(g, line, l.Label.Style);
                float w = sz.Width + 8 * Dpi;
                RectangleF r = align == ChartAlign.Center ? new RectangleF(anchor.X - w, y, w * 2, sz.Height)
                    : align == ChartAlign.Right ? new RectangleF(anchor.X - w, y, w, sz.Height)
                    : new RectangleF(anchor.X, y, w, sz.Height);
                DrawText(g, line, l.Label.Style, r, align, ChartAlign.Top);
                y += sz.Height * 1.2F;
            }
        }

        void DrawLabelAt(Canvas g, string? text, ChartLabel label, PointF p, ChartAlign align)
        {
            if (string.IsNullOrEmpty(text)) return;
            var color = TextColor(label.Style);
            if (label.Rich != null)
            {
                var sz = MeasureRich(g, text, label.Style, label.Rich);
                DrawRich(g, text, label.Style, color, new PointF(p.X - sz.Width / 2, p.Y - sz.Height / 2), ChartAlign.Left, label.Rich);
            }
            else DrawLabelLines(g, new PieLabel { Text = text!, Label = label }, p, ChartAlign.Center);
        }
    }
}
