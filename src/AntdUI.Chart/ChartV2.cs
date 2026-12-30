// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Chart 图表控件 V2（ECharts 风格）
    /// </summary>
    /// <remarks>
    /// 继承 IControl，使用 OnDraw + Canvas 渲染，支持折线/柱状/饼/散点/雷达/漏斗/极坐标柱状图，
    /// 多 Y 轴、markArea、dataZoom、图例翻页、超多点自动降采样，完整 DPI 与触屏适配。
    /// </remarks>
    [Description("Chart 图表控件 V2")]
    [ToolboxItem(true)]
    [DefaultProperty("Option")]
    public partial class ChartV2 : IControl
    {
        #region 字段

        readonly ChartV2ScrollBar ScrollBar;
        readonly Dictionary<string, Font> fonts = new Dictionary<string, Font>();
        Bitmap? cache;
        Size cacheSize;
        bool dirty = true;

        internal PointF mousePoint = new PointF(-1, -1);
        internal int hoverIndex = -1, hoverSeries = -1, hoverItem = -1;
        internal ChartHitShape? hoverShape;
        internal int hoverLegend = -1, hoverPage = 0;
        internal List<ChartRectHit> legendHits = new List<ChartRectHit>();
        internal RectangleF prevRect = RectangleF.Empty, nextRect = RectangleF.Empty;
        internal List<ChartHitShape> hitShapes = new List<ChartHitShape>();
        internal ChartCartHit? cartHit;

        bool mouseDown, dragged;
        Point downPoint;
        float panStart;

        AnimationTask? animationTask;
        volatile float animProgress = 1F;
        volatile bool animPending;
        internal float Anim => animProgress;

        #endregion

        public ChartV2()
        {
            ScrollBar = new ChartV2ScrollBar(this);
            option.Attach(this);
        }

        #region 属性

        ChartOption option = new ChartOption();
        /// <summary>
        /// 图表配置
        /// </summary>
        [Description("图表配置"), Category("数据")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ChartOption Option
        {
            get => option;
            set
            {
                if (option == value) return;
                option = value ?? new ChartOption();
                option.Attach(this);
                ChartChanged();
            }
        }

        /// <summary>
        /// 当前 DPI
        /// </summary>
        [Browsable(false)]
        public float ChartDpi => Dpi;

        bool enableAnimation = true;
        /// <summary>
        /// 是否启用入场动画
        /// </summary>
        [Description("是否启用入场动画"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool EnableAnimation
        {
            get => enableAnimation;
            set
            {
                if (enableAnimation == value) return;
                enableAnimation = value;
                if (!value)
                {
                    animationTask?.Dispose();
                    animationTask = null;
                    if (animProgress < 1F)
                    {
                        animProgress = 1F;
                        ChartChanged(false);
                    }
                }
            }
        }

        /// <summary>
        /// 入场动画时长（毫秒）
        /// </summary>
        [Description("入场动画时长（毫秒）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(200)]
        public int AnimationDuration { get; set; } = 200;

        /// <summary>
        /// 重新播放入场动画
        /// </summary>
        public void PlayAnimation() { animPending = true; if (IsHandleCreated) Invalidate(); }

        void StartAnimation()
        {
            animationTask?.Dispose();
            animationTask = null;
            if (EnableAnimation && Config.Animation && AnimationDuration > 0)
            {
                animProgress = 0F;
                var t = Animation.TotalFrames(10, AnimationDuration);
                animationTask = new AnimationTask(new AnimationFixedConfig(i =>
                {
                    animProgress = i;
                    dirty = true;
                    if (i >= 1F) animationTask = null;
                    if (!IsDisposed && IsHandleCreated) Invalidate();
                }, 10, t, true, AnimationType.Ball));
            }
            else animProgress = 1F;
        }

        #endregion

        #region 事件

        /// <summary>
        /// 点击数据项时发生
        /// </summary>
        [Description("点击数据项时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event EventHandler<ChartHitEventArgs>? PointClick;

        /// <summary>
        /// 悬停数据项变化时发生
        /// </summary>
        [Description("悬停数据项变化时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event EventHandler<ChartHitEventArgs>? PointHover;

        /// <summary>
        /// 点击图例时发生
        /// </summary>
        [Description("点击图例时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event EventHandler? LegendChanged;

        /// <summary>
        /// 区域缩放变化时发生
        /// </summary>
        [Description("区域缩放变化时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event EventHandler? DataZoomChanged;

        #endregion

        #region 内部状态

        /// <summary>
        /// 矩形命中（图例等）
        /// </summary>
        internal sealed class ChartRectHit
        {
            public RectangleF Rect;
            public int Index;
            /// <summary>数据项索引（-1 表示系列）</summary>
            public int ItemIndex;
            public ChartRectHit(RectangleF rect, int index, int itemIndex = -1) { Rect = rect; Index = index; ItemIndex = itemIndex; }
        }

        /// <summary>
        /// 数据项命中形状
        /// </summary>
        internal sealed class ChartHitShape
        {
            public int SeriesIndex, ItemIndex;
            public PointF[]? Polygon;
            // 扇形
            public PointF Center;
            public float R0, R1, A0, A1;
            // 圆形
            public float Radius;
            public PointF Anchor;
            public bool IsPie;
            // 矩形（柱状图）
            public RectangleF? Box;
            public Color BoxColor;
            public Color? BoxBorder;
            public float BoxBorderWidth;
            public float BoxRadius;

            public bool Contains(PointF p)
            {
                if (Box.HasValue) return Box.Value.Contains(p);
                if (Polygon != null)
                {
                    bool inside = false;
                    for (int i = 0, j = Polygon.Length - 1; i < Polygon.Length; j = i++)
                    {
                        var a = Polygon[i]; var b = Polygon[j];
                        if ((a.Y > p.Y) != (b.Y > p.Y) && p.X < (b.X - a.X) * (p.Y - a.Y) / (b.Y - a.Y) + a.X) inside = !inside;
                    }
                    return inside;
                }
                if (Radius > 0)
                {
                    float dx = p.X - Center.X, dy = p.Y - Center.Y;
                    return dx * dx + dy * dy <= Radius * Radius;
                }
                if (R1 <= 0) return false;
                float dist = (float)Math.Sqrt((p.X - Center.X) * (p.X - Center.X) + (p.Y - Center.Y) * (p.Y - Center.Y));
                if (dist < R0 - 2 || dist > R1 + 2) return false;
                float ang = (float)(Math.Atan2(p.Y - Center.Y, p.X - Center.X) * 180 / Math.PI);
                if (ang < 0) ang += 360;
                float a0 = A0 % 360; if (a0 < 0) a0 += 360;
                float d = ang - a0; if (d < 0) d += 360;
                return d <= (A1 - A0);
            }
        }

        /// <summary>
        /// 笛卡尔坐标命中信息
        /// </summary>
        internal sealed class ChartCartHit
        {
            public RectangleF Plot;
            public int Count;
            public bool IsCategory;
            public float Step;
            public bool Horizontal;
            internal CartScale? Scale;
            public float[]? Xs;
            /// <summary>数值轴 X 数据（与索引对应）</summary>
            public double[]? XValues;
            /// <summary>
            /// 根据鼠标位置计算最近的类目/数据索引（考虑 boundaryGap、缩放与反向）
            /// </summary>
            public int IndexAt(float x, float y = float.NaN)
            {
                if (Count <= 0) return -1;
                var sc = Scale;
                if (sc != null && sc.IsCategoryX)
                {
                    float pos, other;
                    if (sc.Horizontal)
                    {
                        pos = float.IsNaN(y) ? x : y;
                        other = x;
                        if (other < sc.Plot.Left - 1 || other > sc.Plot.Right + 1) return -1;
                        if (pos < sc.Plot.Top - 1 || pos > sc.Plot.Bottom + 1) return -1;
                    }
                    else
                    {
                        pos = x;
                        if (pos < sc.Plot.Left - 1 || pos > sc.Plot.Right + 1) return -1;
                        if (!float.IsNaN(y) && (y < sc.Plot.Top - 1 || y > sc.Plot.Bottom + 1)) return -1;
                    }
                    double span = sc.D1 - sc.D0;
                    if (Math.Abs(span) < 1e-9) return 0;
                    float start = sc.Horizontal ? sc.Plot.Top : sc.Plot.Left;
                    float size = sc.Horizontal ? sc.Plot.Height : sc.Plot.Width;
                    double v = sc.D0 + (pos - start) / Math.Max(1F, size) * span;
                    int idx = (int)Math.Floor(v + 0.5);
                    if (idx < 0) idx = 0;
                    if (idx >= Count) idx = Count - 1;
                    return idx;
                }
                if (x < Plot.Left - 1 || x > Plot.Right + 1) return -1;
                if (!float.IsNaN(y) && (y < Plot.Top - 1 || y > Plot.Bottom + 1)) return -1;
                if (IsCategory) return Math.Max(0, Math.Min(Count - 1, (int)((x - Plot.Left) / Step)));
                if (Xs == null || Xs.Length == 0) return -1;
                int lo = 0, hi = Xs.Length - 1;
                if (x <= Xs[0]) return 0;
                if (x >= Xs[hi]) return hi;
                while (lo < hi - 1)
                {
                    int mid = (lo + hi) / 2;
                    if (Xs[mid] <= x) lo = mid; else hi = mid;
                }
                return (x - Xs[lo] <= Xs[hi] - x) ? lo : hi;
            }
            /// <summary>
            /// 类目/数据索引在绘图区中的位置（类目 X 反向、缩放、boundaryGap；横向柱状图返回 Y）
            /// </summary>
            public float XOf(int index)
            {
                var sc = Scale;
                if (sc != null && sc.IsCategoryX)
                {
                    double span = sc.D1 - sc.D0;
                    if (Math.Abs(span) < 1e-9) return sc.Horizontal ? sc.Plot.Top : sc.Plot.Left;
                    double t = (index - sc.D0) / span;
                    return sc.Horizontal
                        ? (float)(sc.Plot.Top + t * sc.Plot.Height)
                        : (float)(sc.Plot.Left + t * sc.Plot.Width);
                }
                if (sc != null && !sc.IsCategoryX)
                {
                    if (Scale != null && Xs != null && index >= 0 && index < Xs.Length) return Xs[index];
                }
                return Xs != null && index >= 0 && index < Xs.Length ? Xs[index] : Plot.Left;
            }
        }

        #endregion

        #region 刷新

        internal void ChartChanged() => ChartChanged(true);

        /// <summary>
        /// 刷新图表
        /// </summary>
        /// <param name="animate">是否重新播放入场动画（缩放、平移、图例翻页等交互不重播）</param>
        internal void ChartChanged(bool animate)
        {
            dirty = true;
            if (animate) animPending = true;
            if (IsHandleCreated) Invalidate();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            dirty = true;
        }

        protected override void OnColorSchemeChanged(EventArgs e) => dirty = true;

        internal void OnScrollChanged()
        {
            var dz = option.DataZoom;
            if (dz == null || !dz.Show || syncScroll) return;
            float span = ZoomSpan(dz);
            int usable = ScrollBar.MaxX - (int)(cartHit?.Plot.Width ?? 0);
            if (usable <= 0) return;
            float start = (float)Math.Round(ScrollBar.ValueX / (double)usable * (100 - span));
            SetZoom(start, start + span);
            DataZoomChanged?.Invoke(this, EventArgs.Empty);
        }

        internal static float ZoomSpan(ChartDataZoom dz)
        {
            float span = dz.End - dz.Start;
            if (span < dz.MinSpan) span = dz.MinSpan;
            if (span > 100) span = 100;
            return span;
        }

        internal void SetZoom(float start, float end)
        {
            var dz = option.DataZoom;
            if (dz == null) return;
            float span = ZoomSpan(dz);
            if (start < 0) { start = 0; end = span; }
            if (end > 100) { end = 100; start = 100 - span; }
            if (Math.Abs(dz.Start - start) < .01F && Math.Abs(dz.End - end) < .01F) return;
            dz.Start = start;
            dz.End = end;
            ChartChanged(false);
        }
        bool syncScroll;

        /// <summary>
        /// 强制重绘（数据变更后调用）
        /// </summary>
        public void RefreshChart() => ChartChanged();

        #endregion

        #region 渲染入口

        protected override void OnDraw(DrawEventArgs e)
        {
            var rect = e.Rect;
            if (rect.Width <= 0 || rect.Height <= 0) return;
            if (IsDisposed) return;
            if (animPending)
            {
                animPending = false;
                StartAnimation();
            }
            if (cache == null || cacheSize != rect.Size || dirty)
            {
                cache?.Dispose();
                cache = new Bitmap(rect.Width, rect.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
                cacheSize = rect.Size;
                using (var g = Graphics.FromImage(cache).High(Dpi))
                {
                    canvasRect = rect;
                    hitShapes.Clear();
                    legendHits.Clear();
                    cartHit = null;
                    prevRect = nextRect = RectangleF.Empty;
                    RenderChart(g, rect);
                }
                dirty = false;
            }
            e.Canvas.Image(cache, rect.X, rect.Y);
            DrawOverlay(e.Canvas, rect);
        }

        #endregion

        #region 字体与颜色

        internal RectangleF canvasRect;

        internal Font GetFont(ChartTextStyle? style)
        {
            var size = style?.FontSize;
            bool bold = style?.Bold ?? false;
            string family = style?.FontFamily ?? Font.FontFamily.Name;
            string key = size + "|" + bold + "|" + family;
            if (fonts.TryGetValue(key, out var font)) return font;
            var fontStyle = bold ? FontStyle.Bold : FontStyle.Regular;
            if (size.HasValue)
            {
                try { font = new Font(family, size.Value, fontStyle, GraphicsUnit.Point); }
                catch { font = new Font(Font.FontFamily, size.Value, fontStyle, GraphicsUnit.Point); }
                fonts[key] = font;
                return font;
            }
            else
            {
                try { font = new Font(family, Font.Size, fontStyle, GraphicsUnit.Point); }
                catch { font = new Font(Font.FontFamily, Font.Size, fontStyle, GraphicsUnit.Point); }
                fonts[key] = font;
                return font;
            }
        }

        internal SizeF MeasureText(Canvas g, string? text, ChartTextStyle? style)
        {
            if (string.IsNullOrEmpty(text)) return SizeF.Empty;
            var font = GetFont(style);
            var s = g.MeasureString(text, font, int.MaxValue, FormatFlags.Left | FormatFlags.Top | FormatFlags.NoWrap);
            return new SizeF(s.Width, s.Height);
        }

        internal Color TextColor(ChartTextStyle? style) => style?.Color ?? Style.Get(Colour.Text);

        static void Line(Canvas g, Pen pen, float x, float y, float x2, float y2) => g.DrawLine(pen, new PointF(x, y), new PointF(x2, y2));

        internal static bool IsPolar(ChartSeries s, ChartOption option) => s.Type == ChartSeriesType.Bar && option.Polars.Count > 0;

        /// <summary>ECharts 坐标轴/轴标签默认颜色</summary>
        internal static readonly Color AxisDefaultColor = Color.FromArgb(110, 112, 121);
        /// <summary>ECharts 分隔线默认颜色</summary>
        internal static readonly Color SplitDefaultColor = Color.FromArgb(224, 230, 241);

        internal static ChartTextStyle TextStyleOf(ChartAxisLabel label) => new ChartTextStyle(label.FontSize, label.Color ?? AxisDefaultColor);

        internal static Color Alpha(Color color, float opacity)
        {
            if (opacity >= 1F) return color;
            if (opacity <= 0F) opacity = 0F;
            int a = (int)(color.A * opacity);
            return Color.FromArgb(a, color);
        }

        internal Color PaletteAt(int index) => ChartPalette.Get(index, option.Palette);

        internal Color SeriesColor(int seriesIndex, ChartSeries series)
        {
            if (series.Color.HasValue) return series.Color.Value;
            if (series.ItemStyle.Color.HasValue) return series.ItemStyle.Color.Value;
            return PaletteAt(seriesIndex);
        }

        internal Color ItemColor(int seriesIndex, int itemIndex, ChartSeries series, ChartDataItem? item)
        {
            if (item?.ItemStyle?.Color != null) return item.ItemStyle.Color.Value;
            if (item?.ItemStyle?.ColorStops != null && item.ItemStyle.ColorStops.Count > 0) return item.ItemStyle.ColorStops[0];
            if (series.Color.HasValue) return series.Color.Value;
            if (series.ItemStyle.Color.HasValue) return series.ItemStyle.Color.Value;
            if (series.ItemStyle.ColorStops != null && series.ItemStyle.ColorStops.Count > 0) return series.ItemStyle.ColorStops[0];
            if (series.Type == ChartSeriesType.Pie || series.Type == ChartSeriesType.Funnel) return PaletteAt(itemIndex);
            return PaletteAt(seriesIndex);
        }

        internal static DashStyle ToDash(ChartLineType type)
        {
            switch (type)
            {
                case ChartLineType.Dashed: return DashStyle.Dash;
                case ChartLineType.Dotted: return DashStyle.Dot;
                default: return DashStyle.Solid;
            }
        }

        internal Pen CreatePen(Color color, float width, ChartLineType type = ChartLineType.Solid)
        {
            var pen = new Pen(color, Math.Max(1F, width * Dpi)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            if (type != ChartLineType.Solid) pen.DashStyle = ToDash(type);
            return pen;
        }

        internal Brush CreateFill(ChartItemStyle style, RectangleF bounds)
        {
            var color = style.Color ?? PaletteAt(0);
            if (style.ColorStops != null && style.ColorStops.Count > 1)
            {
                float angle = style.GradientAngle;
                PointF p1, p2;
                if (angle == 0F) { p1 = new PointF(bounds.Left, bounds.Top); p2 = new PointF(bounds.Right, bounds.Top); }
                else
                {
                    p1 = new PointF(bounds.Left, bounds.Top); p2 = new PointF(bounds.Left, bounds.Bottom);
                    if (angle != 90F)
                    {
                        double rad = angle * Math.PI / 180;
                        p2 = new PointF(p1.X + (float)Math.Cos(rad), p1.Y - (float)Math.Sin(rad));
                    }
                }
                var colors = style.ColorStops.ToArray();
                var brush = new LinearGradientBrush(p1, p2, colors[0], colors[colors.Length - 1]);
                var blend = new ColorBlend(colors.Length);
                for (int i = 0; i < colors.Length; i++)
                {
                    blend.Colors[i] = colors[i];
                    blend.Positions[i] = i / (float)(colors.Length - 1);
                }
                brush.InterpolationColors = blend;
                return brush;
            }
            return new SolidBrush(Alpha(color, style.Opacity));
        }

        internal void DrawText(Canvas g, string? text, ChartTextStyle? style, RectangleF rect, ChartAlign align = ChartAlign.Left, ChartAlign valign = ChartAlign.Center)
        {
            if (string.IsNullOrEmpty(text)) return;
            var flags = FormatFlags.NoWrap;
            flags |= valign == ChartAlign.Top ? FormatFlags.Top : valign == ChartAlign.Bottom ? FormatFlags.Bottom : FormatFlags.VerticalCenter;
            flags |= align == ChartAlign.Left ? FormatFlags.Left : align == ChartAlign.Right ? FormatFlags.Right : FormatFlags.HorizontalCenter;
            var font = GetFont(style);
            var size = g.MeasureString(text, font, int.MaxValue, FormatFlags.Left | FormatFlags.Top | FormatFlags.NoWrap);
            if (align == ChartAlign.Left) rect.Width = size.Width + 4;
            else if (align == ChartAlign.Right) rect.X = rect.Right - size.Width - 4;
            g.String(text, font, TextColor(style), Rectangle.Round(rect), flags);
        }

        internal void DrawRotatedText(Canvas g, string? text, ChartTextStyle? style, Color color, PointF anchor, float angle, ChartAlign align)
        {
            if (string.IsNullOrEmpty(text)) return;
            var state = g.Save();
            g.TranslateTransform(anchor.X, anchor.Y);
            g.RotateTransform(angle);
            var font = GetFont(style);
            var size = g.MeasureString(text, font, int.MaxValue, FormatFlags.Left | FormatFlags.Top | FormatFlags.NoWrap);
            float dx = align == ChartAlign.Center ? -size.Width / 2 : align == ChartAlign.Right ? -size.Width : 0;
            g.String(text, font, color, dx, -size.Height / 2F);
            g.Restore(state);
        }

        /// <summary>
        /// 富文本（{key|text}，换行 \n）
        /// </summary>
        internal SizeF MeasureRich(Canvas g, string? text, ChartTextStyle style, Dictionary<string, ChartTextStyle>? rich)
        {
            float w = 0, h = 0;
            if (string.IsNullOrEmpty(text)) return SizeF.Empty;
            foreach (var line in (text ?? "").Split('\n'))
            {
                float lw = 0, lh = 0;
                foreach (var seg in ParseRich(line, style, rich))
                {
                    var s = g.MeasureString(seg.Item1, GetFont(seg.Item2), int.MaxValue, FormatFlags.Left | FormatFlags.Top | FormatFlags.NoWrap);
                    lw += s.Width;
                    lh = Math.Max(lh, seg.Item2.LineHeight > 0 ? seg.Item2.LineHeight * Dpi : s.Height);
                }
                w = Math.Max(w, lw);
                h += lh;
            }
            return new SizeF(w, h);
        }

        internal void DrawRich(Canvas g, string? text, ChartTextStyle style, Color color, PointF location, ChartAlign align, Dictionary<string, ChartTextStyle>? rich)
        {
            if (string.IsNullOrEmpty(text)) return;
            var total = MeasureRich(g, text, style, rich);
            float y = location.Y;
            foreach (var line in (text ?? "").Split('\n'))
            {
                var segs = ParseRich(line, style, rich);
                float lw = 0, lh = 0;
                foreach (var seg in segs)
                {
                    var s = g.MeasureString(seg.Item1, GetFont(seg.Item2), int.MaxValue, FormatFlags.Left | FormatFlags.Top | FormatFlags.NoWrap);
                    lw += s.Width;
                    lh = Math.Max(lh, seg.Item2.LineHeight > 0 ? seg.Item2.LineHeight * Dpi : s.Height);
                }
                float x = location.X + (align == ChartAlign.Center ? -lw / 2 : align == ChartAlign.Right ? -lw : 0);
                foreach (var seg in segs)
                {
                    var font = GetFont(seg.Item2);
                    var s = g.MeasureString(seg.Item1, font, int.MaxValue, FormatFlags.Left | FormatFlags.Top | FormatFlags.NoWrap);
                    g.String(seg.Item1, font, seg.Item2.Color ?? color, x, y + (lh - s.Height) / 2);
                    x += s.Width;
                }
                y += lh;
            }
        }

        static List<Tuple<string, ChartTextStyle>> ParseRich(string line, ChartTextStyle style, Dictionary<string, ChartTextStyle>? rich)
        {
            var list = new List<Tuple<string, ChartTextStyle>>();
            if (rich == null || !line.Contains("{"))
            {
                list.Add(Tuple.Create(line, style));
                return list;
            }
            int i = 0;
            var buffer = new System.Text.StringBuilder();
            while (i < line.Length)
            {
                int start = line.IndexOf('{', i);
                if (start < 0) { buffer.Append(line, i, line.Length - i); break; }
                if (start > i) buffer.Append(line, i, start - i);
                int bar = line.IndexOf('|', start);
                int end = line.IndexOf('}', start);
                if (bar < 0 || end < 0 || bar > end) { buffer.Append(line, start, line.Length - start); break; }
                if (buffer.Length > 0) { list.Add(Tuple.Create(buffer.ToString(), style)); buffer.Length = 0; }
                string key = line.Substring(start + 1, bar - start - 1);
                ChartTextStyle? rs;
                if (!rich.TryGetValue(key, out rs) || rs == null) rs = style;
                list.Add(Tuple.Create(line.Substring(bar + 1, end - bar - 1), rs));
                i = end + 1;
            }
            if (buffer.Length > 0) list.Add(Tuple.Create(buffer.ToString(), style));
            return list;
        }

        internal static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0 || rect.Width <= 0 || rect.Height <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            float r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2);
            float d = r * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// 圆角矩形（可分别指定四角）
        /// </summary>
        internal static GraphicsPath RoundedRect(RectangleF rect, float tl, float tr, float br, float bl)
        {
            var path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            float max = Math.Min(rect.Width, rect.Height) / 2;
            tl = Math.Max(0, Math.Min(tl, max)); tr = Math.Max(0, Math.Min(tr, max)); br = Math.Max(0, Math.Min(br, max)); bl = Math.Max(0, Math.Min(bl, max));
            if (tl <= 0 && tr <= 0 && br <= 0 && bl <= 0) { path.AddRectangle(rect); return path; }
            path.StartFigure();
            path.AddLine(rect.X + tl, rect.Y, rect.Right - tr, rect.Y);
            if (tr > 0) path.AddArc(rect.Right - tr * 2, rect.Y, tr * 2, tr * 2, 270, 90);
            path.AddLine(rect.Right, rect.Y + tr, rect.Right, rect.Bottom - br);
            if (br > 0) path.AddArc(rect.Right - br * 2, rect.Bottom - br * 2, br * 2, br * 2, 0, 90);
            path.AddLine(rect.Right - br, rect.Bottom, rect.X + bl, rect.Bottom);
            if (bl > 0) path.AddArc(rect.X, rect.Bottom - bl * 2, bl * 2, bl * 2, 90, 90);
            path.AddLine(rect.X, rect.Bottom - bl, rect.X, rect.Y + tl);
            if (tl > 0) path.AddArc(rect.X, rect.Y, tl * 2, tl * 2, 180, 90);
            path.CloseFigure();
            return path;
        }

        #endregion

        #region 鼠标

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (ScrollBar.MouseDownY(e.X, e.Y) && ScrollBar.MouseDownX(e.X, e.Y))
            {
                OnTouchDown(e.X, e.Y);
                mouseDown = true;
                dragged = false;
                downPoint = e.Location;
                panStart = option.DataZoom?.Start ?? 0;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            mousePoint = e.Location;
            if (ScrollBar.MouseMoveY(e.X, e.Y) && ScrollBar.MouseMoveX(e.X, e.Y))
            {
                if (OnTouchMove(e.X, e.Y))
                {
                    if (mouseDown)
                    {
                        var dz = option.DataZoom;
                        if (dz != null && dz.Show && dz.MoveOnMouseMove && cartHit != null && cartHit.Plot.Contains(downPoint))
                        {
                            if (Math.Abs(e.X - downPoint.X) > SystemInformation.DragSize.Width) dragged = true;
                            if (dragged)
                            {
                                float span = ZoomSpan(dz);
                                SetZoom(panStart - (e.X - downPoint.X) / cartHit.Plot.Width * span, panStart - (e.X - downPoint.X) / cartHit.Plot.Width * span + span);
                            }
                        }
                    }
                    UpdateHover(e.X, e.Y);
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (ScrollBar.MouseUpY() && ScrollBar.MouseUpX() && OnTouchUp())
            {
                if (!mouseDown) return;
                mouseDown = false;
                if (!dragged) OnClickAt(e.X, e.Y);
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            ScrollBar.Leave();
            hoverIndex = -1; hoverShape = null; hoverLegend = -1; hoverPage = 0; hoverSeries = hoverItem = -1;
            SetCursor(false);
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            var dz = option.DataZoom;
            if (dz != null && dz.Show && dz.ZoomOnMouseWheel && cartHit != null && cartHit.Plot.Contains(e.Location) && ZoomSpan(dz) > dz.MinSpan)
            {
                float span = ZoomSpan(dz);
                float anchor = (e.X - cartHit.Plot.Left) / cartHit.Plot.Width;
                float ratio = e.Delta > 0 ? .8F : 1.25F;
                float ns = Math.Max(dz.MinSpan, Math.Min(100, span * ratio));
                float start = dz.Start + (span - ns) * anchor;
                SetZoom(start, start + ns);
                DataZoomChanged?.Invoke(this, EventArgs.Empty);
                return;
            }
            ScrollBar.MouseWheelY(e);
            ScrollBar.MouseWheelX(e);
        }

        void UpdateHover(int x, int y)
        {
            int oldIndex = hoverIndex, oldSeries = hoverSeries, oldItem = hoverItem, oldLegend = hoverLegend, oldPage = hoverPage;
            var oldShape = hoverShape;
            var p = new PointF(x, y);

            hoverLegend = -1; hoverPage = 0;
            foreach (var it in legendHits)
            {
                if (it.Rect.Contains(p)) { hoverLegend = it.Index; break; }
            }
            if (hoverLegend < 0)
            {
                if (!prevRect.IsEmpty && prevRect.Contains(p)) hoverPage = -1;
                else if (!nextRect.IsEmpty && nextRect.Contains(p)) hoverPage = 1;
            }

            hoverShape = null; hoverIndex = -1; hoverSeries = hoverItem = -1;
            var tooltip = option.TooltipValue;
            bool tooltipOn = option.TooltipConfigured && tooltip.Show;
            if (hoverLegend < 0 && hoverPage == 0)
            {
                bool itemOnly = HasItemOnly(option);
                bool axisMode = tooltipOn && tooltip.Trigger == ChartTrigger.Axis && cartHit != null && !itemOnly;
                ChartHitShape? shapeHit = null;
                for (int i = hitShapes.Count - 1; i >= 0; i--)
                {
                    if (hitShapes[i].Contains(p)) { shapeHit = hitShapes[i]; break; }
                }
                if (axisMode)
                {
                    int idx = cartHit!.IndexAt(x, y);
                    if (idx >= 0) hoverIndex = idx;
                    // 轴触发时仍记录鼠标下的柱条/数据项用于强调
                    if (shapeHit != null) { hoverShape = shapeHit; hoverSeries = shapeHit.SeriesIndex; hoverItem = shapeHit.ItemIndex; }
                }
                else
                {
                    if (shapeHit != null)
                    {
                        hoverShape = shapeHit; hoverSeries = shapeHit.SeriesIndex; hoverItem = shapeHit.ItemIndex;
                    }
                    else if (cartHit != null && !itemOnly && HasCartesianSeries(option))
                    {
                        // 未配置提示框时保留悬浮点效果（折线/柱状图的最近索引高亮）
                        int idx = cartHit.IndexAt(x, y);
                        if (idx >= 0) hoverIndex = idx;
                    }
                }
            }

            bool changed = oldIndex != hoverIndex || oldSeries != hoverSeries || oldItem != hoverItem || oldLegend != hoverLegend || oldPage != hoverPage || !ReferenceEquals(oldShape, hoverShape);
            // 提示框显示时需跟随鼠标移动
            bool tipActive = option.TooltipConfigured && option.TooltipValue.Show && (hoverShape != null || hoverIndex >= 0);
            if (changed || tipActive) Invalidate();

            bool hand = hoverLegend >= 0 || hoverPage != 0;
            if (!hand && hoverShape != null)
            {
                int si = hoverShape.SeriesIndex;
                if (si >= 0 && si < option.Series.Count)
                {
                    var s = option.Series[si];
                    hand = (s.Type == ChartSeriesType.Pie && s.SelectedMode) || s.Type == ChartSeriesType.Funnel || s.Type == ChartSeriesType.Scatter;
                }
            }
            SetCursor(hand);

            if ((oldSeries != hoverSeries || oldItem != hoverItem) && hoverSeries >= 0 && hoverSeries < option.Series.Count)
            {
                var series = option.Series[hoverSeries];
                PointHover?.Invoke(this, new ChartHitEventArgs(hoverSeries, hoverItem, series, hoverItem >= 0 && hoverItem < series.Data.Count ? series.Data[hoverItem] : null, x, y));
            }
        }

        static bool HasItemOnly(ChartOption option)
        {
            foreach (var s in option.Series)
            {
                if (s.Type == ChartSeriesType.Pie || s.Type == ChartSeriesType.Funnel || s.Type == ChartSeriesType.Radar) return true;
                if (s.Type == ChartSeriesType.Bar && IsPolar(s, option)) return true;
            }
            return false;
        }

        /// <summary>是否包含需要坐标轴索引高亮的系列（折线/直角坐标柱状）</summary>
        static bool HasCartesianSeries(ChartOption option)
        {
            foreach (var s in option.Series)
            {
                if ((s.Type == ChartSeriesType.Line || s.Type == ChartSeriesType.Bar) && !(s.Type == ChartSeriesType.Bar && IsPolar(s, option))) return true;
            }
            return false;
        }

        void OnClickAt(int x, int y)
        {
            var p = new PointF(x, y);
            foreach (var it in legendHits)
            {
                if (!it.Rect.Contains(p)) continue;
                var legend = option.Legend;
                if (legend != null && legend.SelectedMode && it.Index >= 0 && it.Index < option.Series.Count)
                {
                    var s = option.Series[it.Index];
                    if (it.ItemIndex >= 0 && it.ItemIndex < s.Data.Count)
                    {
                        var item = s.Data[it.ItemIndex];
                        item.Selected = !item.Selected;
                    }
                    else s.Selected = !s.Selected;
                    ChartChanged(false);
                    LegendChanged?.Invoke(this, EventArgs.Empty);
                }
                return;
            }
            if (!prevRect.IsEmpty && prevRect.Contains(p)) { LegendPage(-1); return; }
            if (!nextRect.IsEmpty && nextRect.Contains(p)) { LegendPage(1); return; }

            UpdateHover(x, y);
            if (hoverShape != null)
            {
                int si = hoverShape.SeriesIndex;
                ChartSeries? s = si >= 0 && si < option.Series.Count ? option.Series[si] : null;
                if (s != null)
                {
                    if (s.Type == ChartSeriesType.Pie && s.SelectedMode && hoverItem >= 0 && hoverItem < s.Data.Count)
                    {
                        var item = s.Data[hoverItem];
                        item.Selected = !item.Selected;
                        ChartChanged(false);
                    }
                }
                PointClick?.Invoke(this, new ChartHitEventArgs(si, hoverItem, s, s != null && hoverItem >= 0 && hoverItem < s.Data.Count ? s.Data[hoverItem] : null, x, y));
                return;
            }
            if (hoverIndex >= 0) PointClick?.Invoke(this, new ChartHitEventArgs(-1, hoverIndex, null, null, x, y));
            else PointClick?.Invoke(this, new ChartHitEventArgs(-1, -1, null, null, x, y));
        }

        void LegendPage(int delta)
        {
            var legend = option.Legend;
            if (legend == null) return;
            legend.Page = Math.Max(0, legend.Page + delta);
            ChartChanged(false);
        }

        #endregion

        #region 触屏

        protected override bool OnTouchScrollX(int x, int y, int value)
        {
            if (ScrollBar.MouseWheelX(value)) return true;
            var dz = option.DataZoom;
            if (dz != null && dz.Show && cartHit != null)
            {
                float span = ZoomSpan(dz);
                float d = -value / cartHit.Plot.Width * span;
                if (dz.Start + d < 0) d = -dz.Start;
                if (dz.End + d > 100) d = 100 - dz.End;
                if (Math.Abs(d) < .01F) return false;
                SetZoom(dz.Start + d, dz.End + d);
                return true;
            }
            return false;
        }

        protected override bool OnTouchScrollY(int x, int y, int value) => ScrollBar.MouseWheelY(value);

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                cache?.Dispose();
                cache = null;
                foreach (var f in fonts.Values) f.Dispose();
                fonts.Clear();
                ScrollBar.Dispose();
                animationTask?.Dispose();
                animationTask = null;
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// 数据项命中事件
    /// </summary>
    public class ChartHitEventArgs : EventArgs
    {
        /// <summary>系列索引（-1 为未命中）</summary>
        public int SeriesIndex { get; }
        /// <summary>数据索引（-1 为未命中）</summary>
        public int ItemIndex { get; }
        /// <summary>系列</summary>
        public ChartSeries? Series { get; }
        /// <summary>数据项</summary>
        public ChartDataItem? Item { get; }
        /// <summary>鼠标 X</summary>
        public int X { get; }
        /// <summary>鼠标 Y</summary>
        public int Y { get; }
        public ChartHitEventArgs(int seriesIndex, int itemIndex, ChartSeries? series, ChartDataItem? item, int x, int y)
        {
            SeriesIndex = seriesIndex; ItemIndex = itemIndex; Series = series; Item = item; X = x; Y = y;
        }
    }

    internal class ChartV2ScrollBar : ScrollBar
    {
        readonly ChartV2 chart;
        public ChartV2ScrollBar(ChartV2 chart) : base(chart, false, true)
        {
            this.chart = chart;
            Back = false;
        }
        public override void OnValueXChanged(int value) => chart.OnScrollChanged();
    }
}
