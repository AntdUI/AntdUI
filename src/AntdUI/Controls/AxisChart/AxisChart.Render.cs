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
    public partial class AxisChart
    {
        /// <summary>次网格线超过这个数量就不画了（性能与可读性）。</summary>
        private const int MaxMinorGridLines = 400;

        /// <summary>
        /// 导出缩放系数。屏幕绘制恒为 1；导出 2 倍图时，位图分辨率与所有像素尺寸
        /// 同步放大，保证版面比例与 1 倍图完全一致（只是更清晰）。
        /// </summary>
        private float _scale = 1f;

        private float S(float value) => value * _scale;

        /// <summary>字体行高（随导出缩放）。GDI+ 的 GetHeight(g) 会跟着 Graphics 分辨率变，
        /// 这里等价实现：逻辑行高 × 缩放系数。</summary>
        private float H(Font font) => font.Height * _scale;

        /// <summary>
        /// 文本测量。Canvas 的测量不含 GDI+ 默认的左右边距（实测每段窄 3~4px），
        /// 用 SizeEm 补回，保证标签避让与版面留白和 GDI+ 一致。
        /// </summary>
        private static Size Measure(Canvas g, string text, Font font) => g.MeasureString(text, font).SizeEm(font);

        /// <summary>浮点矩形取整（Canvas 的文本绘制只接受整数矩形）。</summary>
        private static Rectangle R(RectangleF rect) => new Rectangle(
            (int)Math.Round(rect.X), (int)Math.Round(rect.Y),
            Math.Max(1, (int)Math.Round(rect.Width)), Math.Max(1, (int)Math.Round(rect.Height)));

        protected override void OnDraw(DrawEventArgs e)
        {
            DrawAll(e.Canvas, ClientRectangle, false);
            base.OnDraw(e);
        }

        /// <summary>把整张图画到指定画布上（导出图片时也走这里）。</summary>
        private void DrawAll(Canvas g, Rectangle bounds, bool forExport)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var background = new SolidBrush(Theme.Background))
                g.Fill(background, bounds);

            AxisGeometry geo = BuildGeometry(g, bounds);
            if (!forExport) geometry = geo;

            if (!geo.Valid) return;

            if (Theme.PlotBackground.ToArgb() != Theme.Background.ToArgb())
            {
                using (var brush = new SolidBrush(Theme.PlotBackground))
                    g.Fill(brush, geo.PlotArea);
            }

            DrawGrid(g, geo);
            DrawAxes(g, geo);
            DrawSeries(g, geo);
            DrawAnnotations(g, geo);
            DrawSelection(g, geo);
            DrawLegend(g, geo);
            DrawTitles(g, geo, bounds);
            if (Model.Series.Count == 0) DrawEmpty(g, geo);
            DrawCrosshair(g, geo, forExport);
        }

        #region 布局

        private AxisGeometry BuildGeometry(Canvas g, Rectangle bounds)
        {
            var geo = new AxisGeometry();
            geo.XScale = Model.XAxis.Scale;
            geo.YScale = Model.YAxis.Scale;

            AxisRange xRange = viewX != null ? viewX.Clone() : ComputeRange(Model.XAxis, true);
            AxisRange yRange = viewY != null ? viewY.Clone() : ComputeRange(Model.YAxis, false);

            geo.XMin = xRange.Min;
            geo.XMax = xRange.Max;
            geo.YMin = yRange.Min;
            geo.YMax = yRange.Max;

            if (bounds.Width < 40 * _scale || bounds.Height < 40 * _scale) return geo;

            float padding = S(Theme.Padding);
            float left = bounds.Left + padding;
            float top = bounds.Top + padding;
            float right = bounds.Right - padding;
            float bottom = bounds.Bottom - padding;

            // 主标题
            Font titleFont = Model.TitleFont ?? Theme.TitleFont;
            if (!string.IsNullOrEmpty(Model.Title))
                top += H(titleFont) + S(8);

            Font xLabelFont = Model.XAxis.LabelFont ?? Theme.TickFont;
            Font yLabelFont = Model.YAxis.LabelFont ?? Theme.TickFont;
            Font xTitleFont = Model.XAxis.TitleFont ?? Theme.AxisTitleFont;
            Font yTitleFont = Model.YAxis.TitleFont ?? Theme.AxisTitleFont;

            float xTickLength = S(Model.XAxis.TickLength);
            float yTickLength = S(Model.YAxis.TickLength);
            float xLabelHeight = Model.XAxis.ShowLabels ? H(xLabelFont) + S(2) : 0;
            float xTitleHeight = string.IsNullOrEmpty(Model.XAxis.Title) ? 0 : H(xTitleFont) + S(6);
            float yTitleWidth = string.IsNullOrEmpty(Model.YAxis.Title) ? 0 : H(yTitleFont) + S(6);

            // 先用估算高度算一遍 Y 刻度，量出标签宽度
            float probeHeight = Math.Max(20f * _scale, bottom - top - xLabelHeight - xTitleHeight);
            AxisTicks probeTicks = TickGenerator.Create(Model.YAxis, yRange.Min, yRange.Max, probeHeight);

            float yLabelWidth = 0;
            if (Model.YAxis.ShowLabels)
            {
                foreach (double value in probeTicks.Major)
                {
                    Size size = Measure(g, Model.YAxis.Format(value, yRange.Min, yRange.Max), yLabelFont);
                    if (size.Width > yLabelWidth) yLabelWidth = size.Width;
                }
                if (yLabelWidth > 0) yLabelWidth += S(6);
            }

            float plotLeft = left + yTitleWidth + yLabelWidth + (Model.YAxis.ShowTickMarks ? yTickLength : 0) + S(2);
            float plotTop = top;
            float plotRight = right - S(6);
            float plotBottom = bottom - xTitleHeight - xLabelHeight
                               - (Model.XAxis.ShowTickMarks ? xTickLength : 0);

            if (plotRight - plotLeft < 20 * _scale || plotBottom - plotTop < 20 * _scale) return geo;

            geo.PlotArea = new RectangleF(plotLeft, plotTop, plotRight - plotLeft, plotBottom - plotTop);
            geo.XTicks = TickGenerator.Create(Model.XAxis, xRange.Min, xRange.Max, geo.PlotArea.Width,
                H(xLabelFont) * 1.25f + S(8));
            geo.YTicks = TickGenerator.Create(Model.YAxis, yRange.Min, yRange.Max, geo.PlotArea.Height,
                H(yLabelFont) + S(3));
            geo.Prepare();
            geo.Valid = true;
            return geo;
        }

        /// <summary>按数据自动算范围；轴上限/下限填了就用填的。</summary>
        private AxisRange ComputeRange(AxisOption axis, bool isX)
        {
            double dataMin = double.MaxValue;
            double dataMax = double.MinValue;

            foreach (AxisSeries series in Model.Series)
            {
                if (!series.Visible) continue;
                double[] values = isX ? series.X : series.Y;
                if (values == null) continue;

                for (int i = 0; i < values.Length; i++)
                {
                    double v = values[i];
                    if (double.IsNaN(v) || double.IsInfinity(v)) continue;
                    if (axis.Scale != AxisScale.Linear && v <= 0) continue;
                    if (v < dataMin) dataMin = v;
                    if (v > dataMax) dataMax = v;
                }
            }

            bool hasData = dataMin <= dataMax;

            double min;
            double max;

            if (axis.Min.HasValue && axis.Max.HasValue && axis.Max.Value > axis.Min.Value)
            {
                min = axis.Min.Value;
                max = axis.Max.Value;
            }
            else
            {
                min = axis.Min.HasValue ? axis.Min.Value : (hasData ? dataMin : (axis.Scale == AxisScale.Linear ? 0 : 1));
                max = axis.Max.HasValue ? axis.Max.Value : (hasData ? dataMax : (axis.Scale == AxisScale.Linear ? 1 : 10));

                if (max <= min)
                {
                    double delta = Math.Abs(max) * 0.1;
                    if (delta <= 0) delta = 1;
                    min -= delta;
                    max += delta;
                }

                // 只有自动的一端才留白，手工指定的一端严格对齐
                bool autoMin = !axis.Min.HasValue;
                bool autoMax = !axis.Max.HasValue;

                if (axis.Scale == AxisScale.Linear)
                {
                    double pad = (max - min) * 0.04;
                    if (autoMin) min -= pad;
                    if (autoMax) max += pad;
                }
                else
                {
                    double t0 = AxisScaleUtil.Transform(axis.Scale, min);
                    double t1 = AxisScaleUtil.Transform(axis.Scale, max);
                    double pad = (t1 - t0) * 0.04;
                    if (autoMin) t0 -= pad;
                    if (autoMax) t1 += pad;
                    min = AxisScaleUtil.Inverse(axis.Scale, t0);
                    max = AxisScaleUtil.Inverse(axis.Scale, t1);
                }
            }

            if (axis.Scale != AxisScale.Linear)
            {
                if (min <= 0) min = AxisScaleUtil.MinPositive;
                if (max <= min) max = min * 10;
            }

            if (double.IsNaN(min) || double.IsNaN(max) || max <= min)
                return new AxisRange(axis.Scale == AxisScale.Linear ? 0 : 1, axis.Scale == AxisScale.Linear ? 1 : 10);

            return new AxisRange(min, max);
        }

        #endregion

        #region 网格与坐标轴

        private void DrawGrid(Canvas g, AxisGeometry geo)
        {
            RectangleF area = geo.PlotArea;
            SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;

            if (Model.XAxis.ShowMinorGrid || Model.YAxis.ShowMinorGrid)
            {
                int count = 0;
                if (Model.XAxis.ShowMinorGrid) count += geo.XTicks.Minor.Length;
                if (Model.YAxis.ShowMinorGrid) count += geo.YTicks.Minor.Length;

                if (count <= MaxMinorGridLines)
                {
                    using (var pen = new Pen(Model.XAxis.MinorGridColor ?? Theme.MinorGridColor, S(1f)))
                    {
                        foreach (double value in geo.XTicks.Minor)
                            DrawVLine(g, pen, geo.XToPixelSafe(value), area);
                        foreach (double value in geo.YTicks.Minor)
                            DrawHLine(g, pen, geo.YToPixelSafe(value), area);
                    }
                }
            }

            if (Model.XAxis.ShowGrid)
            {
                using (var pen = new Pen(Model.XAxis.GridColor ?? Theme.GridColor, S(1f)))
                    foreach (double value in geo.XTicks.Major) DrawVLine(g, pen, geo.XToPixelSafe(value), area);
            }
            if (Model.YAxis.ShowGrid)
            {
                using (var pen = new Pen(Model.YAxis.GridColor ?? Theme.GridColor, S(1f)))
                    foreach (double value in geo.YTicks.Major) DrawHLine(g, pen, geo.YToPixelSafe(value), area);
            }

            g.SmoothingMode = oldMode;
        }

        private void DrawVLine(Canvas g, Pen pen, float x, RectangleF area)
        {
            if (x < area.Left - 0.5f || x > area.Right + 0.5f) return;
            float px = Crisp(x);
            g.DrawLine(pen, px, area.Top, px, area.Bottom);
        }

        private void DrawHLine(Canvas g, Pen pen, float y, RectangleF area)
        {
            if (y < area.Top - 0.5f || y > area.Bottom + 0.5f) return;
            float py = Crisp(y);
            g.DrawLine(pen, area.Left, py, area.Right, py);
        }

        /// <summary>把坐标对到像素中心，1 像素线才不糊。</summary>
        private float Crisp(float value)
        {
            float rounded = (float)Math.Round(value);
            return _scale >= 1.5f ? rounded : rounded + 0.5f;
        }

        private void DrawAxes(Canvas g, AxisGeometry geo)
        {
            RectangleF area = geo.PlotArea;
            Font xFont = Model.XAxis.LabelFont ?? Theme.TickFont;
            Font yFont = Model.YAxis.LabelFont ?? Theme.TickFont;
            Color axisColor = Model.XAxis.AxisColor ?? Theme.AxisColor;
            Color labelColor = Model.XAxis.LabelColor ?? Theme.SecondaryTextColor;
            float xTickLength = S(Model.XAxis.TickLength);
            float yTickLength = S(Model.YAxis.TickLength);
            float xGap = S(Model.XAxis.LabelGap);
            float yGap = S(Model.YAxis.LabelGap);

            SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            using (var pen = new Pen(axisColor, S(1f)))
            {
                if (Model.XAxis.ShowAxisLine)
                {
                    float y = Crisp(area.Bottom);
                    g.DrawLine(pen, area.Left, y, area.Right, y);
                }
                if (Model.YAxis.ShowAxisLine)
                {
                    float x = Crisp(area.Left);
                    g.DrawLine(pen, x, area.Top, x, area.Bottom);
                }
                if (Model.XAxis.ShowTickMarks)
                {
                    float y = area.Bottom;
                    foreach (double value in geo.XTicks.Major)
                    {
                        float px = Crisp(geo.XToPixelSafe(value));
                        if (px < area.Left || px > area.Right) continue;
                        g.DrawLine(pen, px, y, px, y + xTickLength);
                    }
                }
                if (Model.YAxis.ShowTickMarks)
                {
                    float x = area.Left;
                    foreach (double value in geo.YTicks.Major)
                    {
                        float py = Crisp(geo.YToPixelSafe(value));
                        if (py < area.Top || py > area.Bottom) continue;
                        g.DrawLine(pen, x - yTickLength, py, x, py);
                    }
                }
            }
            g.SmoothingMode = oldMode;

            // 刻度文字（自动避让重叠）
            using (var brush = new SolidBrush(labelColor))
            {
                if (Model.XAxis.ShowLabels)
                {
                    float y = area.Bottom + xTickLength + xGap;
                    var boxes = new List<RectangleF>();
                    var texts = new List<string>();
                    var centers = new List<float>();

                    for (int i = 0; i < geo.XTicks.Major.Length; i++)
                    {
                        double value = geo.XTicks.Major[i];
                        float px = geo.XToPixelSafe(value);
                        if (px < area.Left - 2 || px > area.Right + 2) continue;

                        string text = Model.XAxis.Format(value, geo.XMin, geo.XMax);
                        Size size = Measure(g, text, xFont);
                        boxes.Add(new RectangleF(px - size.Width / 2f, y, size.Width, size.Height));
                        texts.Add(text);
                        centers.Add(px);
                    }

                    foreach (int index in ChooseLabels(boxes, true, S(3)))
                    {
                        g.DrawText(texts[index], xFont, brush,
                            R(new RectangleF(centers[index] - 300 * _scale, y, 600 * _scale, boxes[index].Height)),
                            FormatFlags.HorizontalCenter | FormatFlags.Top);
                    }
                }

                if (Model.YAxis.ShowLabels)
                {
                    // 从上往下排（像素 y 从小到大），冲突时优先保留最下面那个
                    float x = area.Left - yTickLength - yGap;
                    var boxes = new List<RectangleF>();
                    var texts = new List<string>();

                    for (int i = geo.YTicks.Major.Length - 1; i >= 0; i--)
                    {
                        double value = geo.YTicks.Major[i];
                        float py = geo.YToPixelSafe(value);
                        if (py < area.Top - 2 || py > area.Bottom + 2) continue;

                        string text = Model.YAxis.Format(value, geo.YMin, geo.YMax);
                        Size size = Measure(g, text, yFont);
                        boxes.Add(new RectangleF(x - size.Width, py - size.Height / 2f, size.Width, size.Height));
                        texts.Add(text);
                    }

                    foreach (int index in ChooseLabels(boxes, false, S(1)))
                    {
                        RectangleF box = boxes[index];
                        g.DrawText(texts[index], yFont, brush,
                            R(new RectangleF(x - 300 * _scale, box.Top, 300 * _scale, box.Height)),
                            FormatFlags.Right | FormatFlags.VerticalCenter);
                    }
                }
            }
        }

        /// <summary>
        /// 刻度标签避让：按顺序贪心保留不重叠的标签；如果最后一个和前面撞了，
        /// 就用它替换掉前一个（保证区间端点始终有标注，例如 250）。
        /// </summary>
        private static List<int> ChooseLabels(List<RectangleF> boxes, bool horizontal, float gap)
        {
            var keep = new List<int>();
            for (int i = 0; i < boxes.Count; i++)
            {
                if (keep.Count == 0)
                {
                    keep.Add(i);
                    continue;
                }

                RectangleF previous = boxes[keep[keep.Count - 1]];
                bool overlap = horizontal
                    ? boxes[i].Left < previous.Right + gap
                    : boxes[i].Top < previous.Bottom + gap;

                if (!overlap) keep.Add(i);
                else if (i == boxes.Count - 1)
                {
                    keep.RemoveAt(keep.Count - 1);
                    keep.Add(i);
                }
            }
            return keep;
        }

        #endregion

        #region 系列与注释

        private void DrawSeries(Canvas g, AxisGeometry geo)
        {
            RectangleF area = geo.PlotArea;
            SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Region oldClip = g.Clip;
            g.SetClip(area, CombineMode.Intersect);

            foreach (AxisSeries series in Model.Series)
            {
                if (!series.Visible || series.PointCount == 0) continue;

                using (Pen pen = series.CreatePen(_scale))
                using (var brush = new SolidBrush(series.Color))
                {
                    var points = new List<PointF>(series.PointCount);
                    for (int i = 0; i < series.PointCount; i++)
                    {
                        double x = series.X[i];
                        double y = series.Y[i];

                        if (double.IsNaN(x) || double.IsInfinity(x) || double.IsNaN(y) || double.IsInfinity(y))
                        {
                            FlushLine(g, pen, points, series.ShowLine);
                            points.Clear();
                            continue;
                        }

                        points.Add(new PointF(geo.XToPixelSafe(x), geo.YToPixelSafe(y)));
                    }
                    FlushLine(g, pen, points, series.ShowLine);

                    if (series.ShowMarkers && series.MarkerShape != MarkerShape.None)
                    {
                        for (int i = 0; i < series.PointCount; i++)
                        {
                            PointF p = new PointF(geo.XToPixelSafe(series.X[i]), geo.YToPixelSafe(series.Y[i]));
                            if (!area.Contains(p)) continue;
                            DrawMarker(g, brush, series.MarkerShape, p, S(series.MarkerSize));
                        }
                    }
                }
            }

            g.Clip = oldClip;
            g.SmoothingMode = oldMode;
        }

        private static void FlushLine(Canvas g, Pen pen, List<PointF> points, bool showLine)
        {
            if (points.Count >= 2 && showLine) g.DrawLines(pen, points.ToArray());
        }

        private static void DrawMarker(Canvas g, Brush brush, MarkerShape shape, PointF p, float size)
        {
            float r = Math.Max(1.5f, size / 2f);
            switch (shape)
            {
                case MarkerShape.Square:
                    g.Fill(brush, p.X - r, p.Y - r, r * 2, r * 2);
                    break;
                case MarkerShape.Diamond:
                    g.FillPolygon(brush, new[]
                    {
                        new PointF(p.X, p.Y - r),
                        new PointF(p.X + r, p.Y),
                        new PointF(p.X, p.Y + r),
                        new PointF(p.X - r, p.Y)
                    });
                    break;
                default:
                    g.FillEllipse(brush, new RectangleF(p.X - r, p.Y - r, r * 2, r * 2));
                    break;
            }
        }

        private void DrawAnnotations(Canvas g, AxisGeometry geo)
        {
            SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 注释是画在绘图区里的文字，和折线一样必须裁剪：
            // 旋转后的文字会溢出锚点，锚点出视野时还会被 XToPixelSafe 夹到视野外 3 个跨度，
            // 不裁剪就会压住坐标轴标签、图例，甚至画到控件外面。
            Region oldClip = g.Clip;
            g.SetClip(geo.PlotArea, CombineMode.Intersect);

            foreach (AxisAnnotation annotation in Model.Annotations)
            {
                if (!annotation.Visible || string.IsNullOrEmpty(annotation.Text)) continue;
                if (!InView(geo, annotation)) continue;

                Font font = annotation.Font ?? Theme.AnnotationFont;
                Color color = annotation.Color ?? Theme.TextColor;

                float px = geo.XToPixelSafe(annotation.X) + S(annotation.OffsetX);
                float py = geo.YToPixelSafe(annotation.Y) + S(annotation.OffsetY);

                Size size = Measure(g, annotation.Text, font);
                RectangleF textRect = AlignRect(annotation.Alignment, size);

                GraphicsState state = g.Save();
                g.TranslateTransform(px, py);
                if (Math.Abs(annotation.Rotation) > 0.01f) g.RotateTransform(annotation.Rotation);

                if (annotation.BackColor.HasValue || annotation.BorderColor.HasValue)
                {
                    float pad = S(annotation.Padding);
                    var box = new RectangleF(textRect.X - pad, textRect.Y - pad, textRect.Width + pad * 2, textRect.Height + pad * 2);
                    using (GraphicsPath path = CreateRoundRect(box, S(annotation.CornerRadius)))
                    {
                        if (annotation.BackColor.HasValue)
                            using (var brush = new SolidBrush(annotation.BackColor.Value)) g.Fill(brush, path);
                        if (annotation.BorderColor.HasValue)
                            using (var pen = new Pen(annotation.BorderColor.Value, S(1f))) g.Draw(pen, path);
                    }
                }

                using (var brush = new SolidBrush(color))
                    g.DrawText(annotation.Text, font, brush, R(textRect), FormatFlags.Center);

                g.Restore(state);
            }

            g.Clip = oldClip;
            g.SmoothingMode = oldMode;
        }

        /// <summary>锚点是否落在当前视野内（含极小的相对容差，避免落在边界的注释被误判）。</summary>
        private static bool InView(AxisGeometry geo, AxisAnnotation annotation)
        {
            double spanX = Math.Abs(geo.XMax - geo.XMin);
            double spanY = Math.Abs(geo.YMax - geo.YMin);
            double tolX = spanX * 1e-6;
            double tolY = spanY * 1e-6;

            if (double.IsNaN(annotation.X) || annotation.X < geo.XMin - tolX || annotation.X > geo.XMax + tolX) return false;
            if (double.IsNaN(annotation.Y) || annotation.Y < geo.YMin - tolY || annotation.Y > geo.YMax + tolY) return false;
            return true;
        }

        private static RectangleF AlignRect(ContentAlignment alignment, Size size)
        {
            float x;
            float y;

            switch (alignment)
            {
                case ContentAlignment.TopLeft: x = 0; y = -size.Height; break;
                case ContentAlignment.TopCenter: x = -size.Width / 2; y = -size.Height; break;
                case ContentAlignment.TopRight: x = -size.Width; y = -size.Height; break;
                case ContentAlignment.MiddleLeft: x = 0; y = -size.Height / 2; break;
                case ContentAlignment.MiddleRight: x = -size.Width; y = -size.Height / 2; break;
                case ContentAlignment.BottomLeft: x = 0; y = 0; break;
                case ContentAlignment.BottomCenter: x = -size.Width / 2; y = 0; break;
                case ContentAlignment.BottomRight: x = -size.Width; y = 0; break;
                default: x = -size.Width / 2; y = -size.Height / 2; break;
            }

            return new RectangleF(x, y, size.Width, size.Height);
        }

        #endregion

        #region 选择线 / 十字线 / 图例 / 标题

        private void DrawSelection(Canvas g, AxisGeometry geo)
        {
            selectionBox = RectangleF.Empty;

            AxisSelection sel = Model.Selection;
            if (!sel.Visible) return;

            RectangleF area = geo.PlotArea;
            Color color = sel.Color ?? Theme.SelectionColor;
            float px = geo.XToPixelSafe(sel.X);
            float py = geo.YToPixelSafe(sel.Y);

            SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var pen = new Pen(color, S(sel.LineWidth)))
            {
                pen.DashStyle = sel.LineStyle;
                if (sel.ShowVertical && px >= area.Left - 1 && px <= area.Right + 1)
                    g.DrawLine(pen, px, area.Top, px, area.Bottom);
                if (sel.ShowHorizontal && py >= area.Top - 1 && py <= area.Bottom + 1)
                    g.DrawLine(pen, area.Left, py, area.Right, py);
            }

            if (sel.ShowPoint && area.Contains(px, py))
            {
                float r = S(sel.PointRadius);
                using (var white = new SolidBrush(Color.White))
                    g.FillEllipse(white, new RectangleF(px - r - S(1.5f), py - r - S(1.5f), (r + S(1.5f)) * 2, (r + S(1.5f)) * 2));
                using (var brush = new SolidBrush(color))
                    g.FillEllipse(brush, new RectangleF(px - r, py - r, r * 2, r * 2));
            }

            if (sel.ShowLabel)
            {
                string text = string.Format(sel.LabelFormat,
                    Model.XAxis.Format(sel.X),
                    Model.YAxis.Format(sel.Y));
                selectionBox = DrawChip(g, text, new PointF(px, py),
                    new SizeF(S(sel.LabelOffset.X), S(sel.LabelOffset.Y)), area);
            }

            g.SmoothingMode = oldMode;
        }

        /// <summary>选择点读数框占用的矩形，鼠标读数框绘制时用来避让。</summary>
        private RectangleF selectionBox = RectangleF.Empty;

        /// <summary>图例占用的矩形，读数框绘制时用来避让。每次绘制由 DrawLegend 刷新。</summary>
        private RectangleF legendBox = RectangleF.Empty;

        /// <summary>图例各角的尝试顺序（固定，保证同一张图每次绘制的避让结果一致）。</summary>
        private static readonly AxisCorner[] CornerOrder =
        {
            AxisCorner.TopRight, AxisCorner.TopLeft, AxisCorner.BottomRight, AxisCorner.BottomLeft
        };

        private void DrawCrosshair(Canvas g, AxisGeometry geo, bool forExport)
        {
            if (forExport || !hasMouse || !Model.ShowCrosshair) return;
            if (!geo.PlotArea.Contains(mouse)) return;

            Color color = Color.FromArgb(110, Theme.SecondaryTextColor);
            SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var pen = new Pen(color, S(1f)) { DashStyle = DashStyle.Dot })
            {
                g.DrawLine(pen, mouse.X, geo.PlotArea.Top, mouse.X, geo.PlotArea.Bottom);
                g.DrawLine(pen, geo.PlotArea.Left, mouse.Y, geo.PlotArea.Right, mouse.Y);
            }

            string text = Model.XAxis.Format(geo.PixelToX(mouse.X), geo.XMin, geo.XMax) + "  ,  " +
                          Model.YAxis.Format(geo.PixelToY(mouse.Y), geo.YMin, geo.YMax);
            DrawReadout(g, text, geo.PlotArea, mouse);

            g.SmoothingMode = oldMode;
        }

        /// <summary>读数框：跟随鼠标（默认）或固定在某个角，并且不会压住图例。</summary>
        private void DrawReadout(Canvas g, string text, RectangleF area, Point anchor)
        {
            Font font = Theme.TickFont;
            Size size = Measure(g, text, font);
            var chip = new SizeF(size.Width + S(14), size.Height + S(8));

            RectangleF box = Model.ReadoutPosition == AxisReadoutPosition.Follow
                ? PlaceFollow(area, chip, anchor)
                : PlaceCorner(area, chip, ToCorner(Model.ReadoutPosition), true);

            DrawChipBox(g, text, box, font, size);
        }

        private static AxisCorner ToCorner(AxisReadoutPosition position)
        {
            switch (position)
            {
                case AxisReadoutPosition.TopLeft: return AxisCorner.TopLeft;
                case AxisReadoutPosition.BottomLeft: return AxisCorner.BottomLeft;
                case AxisReadoutPosition.BottomRight: return AxisCorner.BottomRight;
                default: return AxisCorner.TopRight;
            }
        }

        /// <summary>跟随鼠标：优先右下方，贴边就往另一侧翻，压到图例就换一个象限。</summary>
        private RectangleF PlaceFollow(RectangleF area, SizeF size, Point anchor)
        {
            float gap = S(14);
            PointF[] offsets =
            {
                new PointF(gap, gap),
                new PointF(-gap - size.Width, gap),
                new PointF(gap, -gap - size.Height),
                new PointF(-gap - size.Width, -gap - size.Height)
            };

            RectangleF fallback = RectangleF.Empty;
            foreach (PointF offset in offsets)
            {
                var box = new RectangleF(anchor.X + offset.X, anchor.Y + offset.Y, size.Width, size.Height);
                if (fallback.IsEmpty) fallback = box;
                if (!FitsIn(box, area, S(4)) || HitsOccupied(box)) continue;
                return box;
            }
            return ClampToPlot(fallback, area);
        }

        /// <summary>把一个尺寸的框放到绘图区的某个角。</summary>
        private RectangleF PlaceCorner(RectangleF area, SizeF size, AxisCorner corner)
        {
            float pad = S(8);
            float x = corner == AxisCorner.TopLeft || corner == AxisCorner.BottomLeft
                ? area.Left + pad
                : area.Right - pad - size.Width;
            float y = corner == AxisCorner.TopLeft || corner == AxisCorner.TopRight
                ? area.Top + pad
                : area.Bottom - pad - size.Height;
            return ClampToPlot(new RectangleF(x, y, size.Width, size.Height), area);
        }

        /// <summary>放到指定角；<paramref name="avoidLegend"/> 为 true 时被图例占用的角会依次让给其他角。</summary>
        private RectangleF PlaceCorner(RectangleF area, SizeF size, AxisCorner corner, bool avoidLegend)
        {
            RectangleF box = PlaceCorner(area, size, corner);
            if (!avoidLegend || !HitsOccupied(box)) return box;

            foreach (AxisCorner other in CornerOrder)
            {
                if (other == corner) continue;
                RectangleF alt = PlaceCorner(area, size, other);
                if (!HitsOccupied(alt)) return alt;
            }
            return box;
        }

        /// <summary>与图例或选择点读数框相撞。</summary>
        private bool HitsOccupied(RectangleF box)
        {
            if (!legendBox.IsEmpty && legendBox.IntersectsWith(box)) return true;
            return !selectionBox.IsEmpty && selectionBox.IntersectsWith(box);
        }

        private static bool FitsIn(RectangleF box, RectangleF area, float pad)
        {
            return box.Left >= area.Left + pad && box.Top >= area.Top + pad
                && box.Right <= area.Right - pad && box.Bottom <= area.Bottom - pad;
        }

        /// <summary>把框夹回绘图区内（绘图区比框还小时贴左上）。</summary>
        private RectangleF ClampToPlot(RectangleF box, RectangleF area)
        {
            float pad = S(4);
            float x = box.Width + pad * 2 <= area.Width
                ? Math.Min(Math.Max(box.X, area.Left + pad), area.Right - pad - box.Width)
                : area.Left + pad;
            float y = box.Height + pad * 2 <= area.Height
                ? Math.Min(Math.Max(box.Y, area.Top + pad), area.Bottom - pad - box.Height)
                : area.Top + pad;
            return new RectangleF(x, y, box.Width, box.Height);
        }

        private void DrawLegend(Canvas g, AxisGeometry geo)
        {
            legendBox = RectangleF.Empty;
            if (!Model.ShowLegend) return;

            var items = new List<AxisSeries>();
            foreach (AxisSeries series in Model.Series)
                if (series.Visible && !string.IsNullOrEmpty(series.Name)) items.Add(series);
            if (items.Count == 0) return;

            Font font = Theme.TickFont;
            float rowHeight = H(font) + S(5);
            float sampleWidth = S(20);
            float maxTextWidth = 0;

            foreach (AxisSeries series in items)
            {
                Size size = Measure(g, series.Name, font);
                if (size.Width > maxTextWidth) maxTextWidth = size.Width;
            }

            float width = S(10) + sampleWidth + S(6) + maxTextWidth + S(10);
            float height = S(8) + rowHeight * items.Count;

            RectangleF box = PlaceCorner(geo.PlotArea, new SizeF(width, height), Model.LegendCorner);
            legendBox = box;

            SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = CreateRoundRect(box, S(4)))
            {
                using (var brush = new SolidBrush(Theme.LegendBackground)) g.Fill(brush, path);
                using (var pen = new Pen(Theme.AxisColor, S(1f))) g.Draw(pen, path);
            }

            float y = box.Top + S(4) + rowHeight / 2f;
            foreach (AxisSeries series in items)
            {
                using (var pen = new Pen(series.Color, Math.Max(S(1.5f), S(series.LineWidth))) { DashStyle = series.LineStyle })
                    g.DrawLine(pen, box.Left + S(10), y, box.Left + S(10) + sampleWidth, y);

                using (var brush = new SolidBrush(Theme.SecondaryTextColor))
                    g.DrawText(series.Name, font, brush,
                        R(new RectangleF(box.Left + S(10) + sampleWidth + S(6), y - H(font) / 2f, maxTextWidth + S(4), H(font))),
                        FormatFlags.Left | FormatFlags.VerticalCenter);

                y += rowHeight;
            }
            g.SmoothingMode = oldMode;
        }

        private void DrawTitles(Canvas g, AxisGeometry geo, Rectangle bounds)
        {
            if (!string.IsNullOrEmpty(Model.Title))
            {
                Font font = Model.TitleFont ?? Theme.TitleFont;
                using (var brush = new SolidBrush(Model.TitleColor ?? Theme.TextColor))
                    g.DrawText(Model.Title, font, brush,
                        R(new RectangleF(bounds.Left, bounds.Top + S(Theme.Padding), bounds.Width, H(font) + S(4))),
                        FormatFlags.HorizontalCenter | FormatFlags.Top);
            }

            if (!string.IsNullOrEmpty(Model.XAxis.Title))
            {
                Font font = Model.XAxis.TitleFont ?? Theme.AxisTitleFont;
                float labelHeight = Model.XAxis.ShowLabels ? H(Model.XAxis.LabelFont ?? Theme.TickFont) + S(4) : 0;
                float y = geo.PlotArea.Bottom
                          + (Model.XAxis.ShowTickMarks ? S(Model.XAxis.TickLength) : 0)
                          + labelHeight + S(Model.XAxis.LabelGap);
                using (var brush = new SolidBrush(Model.XAxis.TitleColor ?? Theme.TextColor))
                    g.DrawText(Model.XAxis.Title, font, brush,
                        R(new RectangleF(geo.PlotArea.Left, y, geo.PlotArea.Width, H(font) + S(4))),
                        FormatFlags.HorizontalCenter | FormatFlags.Top);
            }

            if (!string.IsNullOrEmpty(Model.YAxis.Title))
            {
                Font font = Model.YAxis.TitleFont ?? Theme.AxisTitleFont;
                using (var brush = new SolidBrush(Model.YAxis.TitleColor ?? Theme.TextColor))
                {
                    GraphicsState state = g.Save();
                    g.TranslateTransform(bounds.Left + S(Theme.Padding) + H(font) / 2f + S(1),
                        geo.PlotArea.Top + geo.PlotArea.Height / 2f);
                    g.RotateTransform(-90);
                    g.DrawText(Model.YAxis.Title, font, brush,
                        R(new RectangleF(-geo.PlotArea.Height / 2f, -H(font) / 2f, geo.PlotArea.Height, H(font) + S(4))),
                        FormatFlags.Center);
                    g.Restore(state);
                }
            }
        }

        private void DrawEmpty(Canvas g, AxisGeometry geo)
        {
            if (string.IsNullOrEmpty(Model.EmptyText)) return;

            using (var brush = new SolidBrush(Theme.SecondaryTextColor))
                g.DrawText(Model.EmptyText, Theme.AxisTitleFont, brush, R(geo.PlotArea), FormatFlags.Center);
        }

        #endregion

        #region 小工具

        /// <summary>画一个读数小卡片（相对于某个点），返回它实际占用的矩形。</summary>
        private RectangleF DrawChip(Canvas g, string text, PointF anchor, SizeF offset, RectangleF limit)
        {
            Font font = Theme.TickFont;
            Size size = Measure(g, text, font);
            float width = size.Width + S(14);
            float height = size.Height + S(8);

            float x = anchor.X + offset.Width;
            // offset.Height > 0 表示放在点下方，< 0 表示放在点上方（都是"留出间距"的意思）
            float top = offset.Height >= 0 ? anchor.Y + offset.Height : anchor.Y + offset.Height - height;

            if (x + width > limit.Right - S(4)) x = anchor.X - offset.Width - width;
            if (x < limit.Left + S(4)) x = limit.Left + S(4);
            if (top + height > limit.Bottom - S(4)) top = anchor.Y - Math.Abs(offset.Height) - height;
            if (top < limit.Top + S(4)) top = anchor.Y + Math.Abs(offset.Height);

            var box = new RectangleF(x, top, width, height);
            DrawChipBox(g, text, box, font, size);
            return box;
        }

        private void DrawChipBox(Canvas g, string text, RectangleF box, Font font, Size textSize)
        {
            SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = CreateRoundRect(box, S(4)))
            {
                using (var brush = new SolidBrush(Theme.TooltipBackground)) g.Fill(brush, path);
                using (var pen = new Pen(Theme.TooltipBorder, S(1f))) g.Draw(pen, path);
            }

            using (var brush = new SolidBrush(Theme.TooltipText))
                g.DrawText(text, font, brush, R(box), FormatFlags.Center);

            g.SmoothingMode = oldMode;
        }

        private GraphicsPath CreateRoundRect(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0 || rect.Width < radius * 2 || rect.Height < radius * 2)
            {
                path.AddRectangle(rect);
                return path;
            }

            float d = radius * 2;
            path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        #endregion
    }
}
