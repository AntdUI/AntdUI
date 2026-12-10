// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// 坐标图控件：以真实数值坐标轴绘制折线，支持线性 / 对数坐标、优先数系刻度、旋转注释、选择十字线与滚轮缩放。
    ///
    /// 与 <see cref="Chart"/> 的分工：<see cref="Chart"/> 用类目轴回答「哪个比哪个高」，适合柱状、饼图、雷达图；
    /// 本控件用数值轴回答「x 等于某值时 y 是多少」，适合工程曲线、对数坐标、需要精确读数的场景。
    ///
    /// 典型用法：
    /// <code>
    /// var chart = new AxisChart();
    /// chart.Text = "普通V带选型";
    /// chart.XAxis.Scale = AxisScale.Log10;
    /// chart.YAxis.Scale = AxisScale.Log10;
    /// chart.XAxis.SetLimits(0.8, 250);
    /// chart.YAxis.SetLimits(100, 5000);
    /// chart.AddLine("Z", xs, ys, Color.Gray);
    /// chart.AddText("d1=50~71mm", 1.6, 1600).Rotation = -45;
    /// chart.Selection.Set(5.0, 1500);
    /// </code>
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent("SelectionChanged")]
    [Description("坐标图控件（数值轴），支持线性/对数坐标、优先数系刻度、注释与选择点。")]
    public partial class AxisChart : IControl
    {
        private enum DragMode
        {
            None,
            Pending,
            Pan,
            GuideX,
            GuideY
        }

        private AxisGeometry? geometry;
        private Point mouse;
        private bool hasMouse;

        private DragMode drag;
        private Point dragStart;
        private AxisRange? dragX;
        private AxisRange? dragY;

        private AxisRange? viewX;
        private AxisRange? viewY;

        public AxisChart() : base(ControlType.Default)
        {
            Model = new AxisModel();
            Theme = CreateTheme();
            ApplyThemeFonts();
            BackColor = Theme.Background;

            EnableZoom = true;
            EnablePan = true;
            EnableDoubleClickReset = true;
            AllowSelect = true;
            ZoomFactor = 0.82f;
        }

        /// <summary>按当前 AntdUI 主题生成配色（字体由 <see cref="ApplyThemeFonts"/> 单独处理）。</summary>
        private AxisTheme CreateTheme()
        {
            var theme = AxisTheme.CreateDefault();

            theme.Background = Style.Db.BgBase;
            theme.PlotBackground = Style.Db.BgContainer;
            theme.TextColor = Style.Db.Text;
            theme.SecondaryTextColor = Style.Db.TextSecondary;
            theme.AxisColor = Style.Db.BorderColor;
            theme.GridColor = AxisTheme.Mix(Style.Db.BorderColor, Style.Db.BgContainer, 0.45f);
            theme.MinorGridColor = AxisTheme.Mix(Style.Db.BorderColor, Style.Db.BgContainer, 0.75f);
            theme.SelectionColor = Style.Db.Primary;
            theme.TooltipBackground = Style.Db.BgElevated;
            theme.TooltipBorder = Style.Db.BorderColor;
            theme.TooltipText = Style.Db.Text;
            theme.LegendBackground = AxisTheme.Mix(Style.Db.BgContainer, Style.Db.BgBase, 0.4f);

            theme.SeriesPalette = new[]
            {
                Style.Db.Primary,
                Color.FromArgb(82, 196, 26),
                Color.FromArgb(250, 173, 20),
                Color.FromArgb(255, 77, 79),
                Color.FromArgb(114, 46, 209),
                Color.FromArgb(19, 194, 194),
                Color.FromArgb(235, 47, 150),
                Color.FromArgb(250, 140, 22)
            };

            return theme;
        }

        /// <summary>按控件当前字体（跟随 AntdUI 全局字体）重建主题字体，并释放上一批。</summary>
        private void ApplyThemeFonts()
        {
            if (_theme == null) return;
            Font? baseFont = Font;
            if (baseFont == null) return;
            if (themeFontsOwned) _theme.DisposeFonts();
            _theme.TitleFont = new Font(baseFont.FontFamily, baseFont.Size + 1.5f, FontStyle.Bold);
            _theme.AxisTitleFont = new Font(baseFont.FontFamily, baseFont.Size);
            _theme.TickFont = new Font(baseFont.FontFamily, Math.Max(6f, baseFont.Size - 1f));
            _theme.AnnotationFont = new Font(baseFont.FontFamily, baseFont.Size);
            themeFontsOwned = true;
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            ApplyThemeFonts();
            InvalidateAll();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && themeFontsOwned && _theme != null)
            {
                _theme.DisposeFonts();
                themeFontsOwned = false;
            }
            base.Dispose(disposing);
        }

        protected override void OnColorSchemeChanged(EventArgs e)
        {
            base.OnColorSchemeChanged(e);
            if (themeFontsOwned && _theme != null) _theme.DisposeFonts();
            themeFontsOwned = false;
            Theme = CreateTheme();
            ApplyThemeFonts();
            BackColor = Theme.Background;
            InvalidateAll();
        }

        #region 属性

        /// <summary>数据与配置。</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AxisModel Model { get; private set; }

        private AxisTheme? _theme;
        /// <summary>主题字体是否由本控件创建（是则控件负责释放）。</summary>
        private bool themeFontsOwned;

        /// <summary>配色主题，默认跟随 AntdUI。</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AxisTheme Theme
        {
            get
            {
                if (_theme == null)
                {
                    _theme = CreateTheme();
                    ApplyThemeFonts();
                }
                return _theme;
            }
            set
            {
                _theme = value ?? AxisTheme.CreateDefault();
                themeFontsOwned = false;
                BackColor = _theme.Background;
                InvalidateAll();
            }
        }

        [Browsable(false)]
        public AxisOption XAxis => Model.XAxis;

        [Browsable(false)]
        public AxisOption YAxis => Model.YAxis;

        [Browsable(false)]
        public AxisSelection Selection => Model.Selection;

        /// <summary>标题。</summary>
        public override string Text => base.Text;

        /// <summary>标题变化时同步到数据模型。</summary>
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (Model != null) Model.Title = Text ?? string.Empty;
            InvalidateAll();
        }

        /// <summary>是否允许鼠标点击选点。</summary>
        [Category("行为"), DefaultValue(true), Description("点击绘图区是否设置 x/y 选择线。")]
        public bool AllowSelect { get; set; }

        /// <summary>是否允许滚轮缩放。只要看图不要缩放时设为 false。</summary>
        [Category("行为"), DefaultValue(true), Description("滚轮缩放（Ctrl 只缩 X，Shift 只缩 Y）。关闭后滚轮不再改变视图。")]
        public bool EnableZoom { get; set; }

        /// <summary>是否允许拖拽平移。</summary>
        [Category("行为"), DefaultValue(true), Description("按住左键拖动平移视图。")]
        public bool EnablePan { get; set; }

        /// <summary>是否允许双击复位视图。</summary>
        [Category("行为"), DefaultValue(true), Description("双击绘图区恢复到自动范围。")]
        public bool EnableDoubleClickReset { get; set; }

        private bool readOnlyView;

        /// <summary>
        /// 只读视图：一次关掉滚轮缩放、拖拽平移和双击复位，只保留查看与选点。
        /// 设为 true 时视图立即回到初始范围。
        /// </summary>
        [Category("行为"), DefaultValue(false), Description("只读视图：关闭滚轮缩放、拖拽平移与双击复位，仅保留查看与点击选点。")]
        public bool ReadOnlyView
        {
            get => readOnlyView;
            set
            {
                if (readOnlyView == value) return;
                readOnlyView = value;
                EnableZoom = !value;
                EnablePan = !value;
                EnableDoubleClickReset = !value;
                if (value) ResetView();
            }
        }

        /// <summary>每格滚轮的缩放系数。</summary>
        [Category("行为"), DefaultValue(0.82f)]
        public float ZoomFactor { get; set; }

        /// <summary>鼠标跟随十字线。</summary>
        [Category("外观"), DefaultValue(true)]
        public bool ShowCrosshair
        {
            get => Model.ShowCrosshair;
            set
            {
                Model.ShowCrosshair = value;
                Invalidate();
            }
        }

        /// <summary>是否显示图例（工程图多用注释直接标在线上，默认关）。</summary>
        [Category("外观"), DefaultValue(false)]
        public bool ShowLegend
        {
            get => Model.ShowLegend;
            set
            {
                Model.ShowLegend = value;
                Invalidate();
            }
        }

        /// <summary>是否显示网格线（同时作用于 X / Y 轴）。</summary>
        [Category("外观"), DefaultValue(true)]
        public bool ShowGrid
        {
            get => Model.XAxis.ShowGrid || Model.YAxis.ShowGrid;
            set
            {
                Model.XAxis.ShowGrid = value;
                Model.YAxis.ShowGrid = value;
                InvalidateAll();
            }
        }

        /// <summary>是否显示次网格线（对数坐标下用于细分刻度）。</summary>
        [Category("外观"), DefaultValue(true)]
        public bool ShowMinorGrid
        {
            get => Model.XAxis.ShowMinorGrid || Model.YAxis.ShowMinorGrid;
            set
            {
                Model.XAxis.ShowMinorGrid = value;
                Model.YAxis.ShowMinorGrid = value;
                InvalidateAll();
            }
        }

        /// <summary>没有数据时的提示文字。</summary>
        [Category("外观"), DefaultValue("暂无数据")]
        public string EmptyText
        {
            get => Model.EmptyText;
            set
            {
                Model.EmptyText = value ?? string.Empty;
                Invalidate();
            }
        }

        #endregion

        #region 事件

        /// <summary>选择线变化（点击、拖拽）。</summary>
        [Category("行为"), Description("x/y 选择线变化时触发。")]
        public event EventHandler<AxisSelectionEventArgs>? SelectionChanged;

        /// <summary>点选到系列数据点。</summary>
        [Category("行为"), Description("点击位置附近有数据点时触发，带系列与下标。")]
        public event EventHandler<AxisPickEventArgs>? PointPicked;

        protected virtual void OnSelectionChanged(AxisSelectionEventArgs e) => SelectionChanged?.Invoke(this, e);

        protected virtual void OnPointPicked(AxisPickEventArgs e) => PointPicked?.Invoke(this, e);

        #endregion

        #region 数据操作

        /// <summary>加一条折线。</summary>
        public AxisSeries AddLine(string name, double[] xs, double[] ys, Color color)
        {
            if (color.IsEmpty) color = Theme.GetSeriesColor(Model.Series.Count);
            var series = Model.AddLine(name, xs, ys, color);
            InvalidateAll();
            return series;
        }

        /// <summary>加一条折线（颜色按调色板取）。</summary>
        public AxisSeries AddLine(string name, double[] xs, double[] ys) => AddLine(name, xs, ys, Color.Empty);

        /// <summary>加一条文字注释。</summary>
        public AxisAnnotation AddText(string text, double x, double y)
        {
            var annotation = Model.AddText(text, x, y);
            InvalidateAll();
            return annotation;
        }

        /// <summary>清空所有系列与注释。</summary>
        public void Clear()
        {
            Model.Clear();
            viewX = null;
            viewY = null;
            InvalidateAll();
        }

        /// <summary>按数据重新计算范围（等同双击复位）。</summary>
        public void AutoScale() => ResetView();

        /// <summary>回到初始视图。</summary>
        public void ResetView()
        {
            viewX = null;
            viewY = null;
            InvalidateAll();
        }

        /// <summary>刷新（数据数组被就地修改后调用）。</summary>
        public void RefreshData() => InvalidateAll();

        private void InvalidateAll()
        {
            geometry = null;
            Invalidate();
        }

        #endregion

        #region 导出图片

        /// <summary>把当前图表渲染成位图（可直接插进报告/文档）。</summary>
        public Bitmap RenderImage(int width, int height, float scale)
        {
            if (width < 10) width = 10;
            if (height < 10) height = 10;
            if (scale <= 0) scale = 1f;

            var bitmap = new Bitmap((int)Math.Round(width * scale), (int)Math.Round(height * scale), PixelFormat.Format32bppArgb);
            bitmap.SetResolution(96f * scale, 96f * scale);

            _scale = scale;
            try
            {
                using (var graphics = Graphics.FromImage(bitmap))
                using (var canvas = graphics.High())
                    DrawAll(canvas, new Rectangle(0, 0, bitmap.Width, bitmap.Height), true);
            }
            finally
            {
                _scale = 1f;
            }
            return bitmap;
        }

        /// <summary>导出 PNG。</summary>
        public void SaveImage(string path, int width, int height, float scale)
        {
            using (Bitmap bitmap = RenderImage(width, height, scale))
                bitmap.Save(path, ImageFormat.Png);
        }

        #endregion

        #region 鼠标交互

        private float HitTolerance => Model.Selection.HitTolerance * Dpi;

        private AxisGeometry? Geometry
        {
            get
            {
                if (geometry == null)
                {
                    if (IsDisposed) return null;
                    using (var graphics = CreateGraphics())
                    using (var canvas = graphics.High())
                        geometry = BuildGeometry(canvas, ClientRectangle);
                }
                return geometry;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            mouse = e.Location;
            hasMouse = true;

            AxisGeometry? geo = Geometry;
            if (geo == null || !geo.Valid) return;

            if (drag == DragMode.Pending && EnablePan &&
                Math.Abs(e.X - dragStart.X) + Math.Abs(e.Y - dragStart.Y) > 4)
                drag = DragMode.Pan;

            switch (drag)
            {
                case DragMode.Pan:
                    if (EnablePan) DoPan(geo, e.Location);
                    return;

                case DragMode.GuideX:
                    Model.Selection.SetX(ClampX(geo, geo.PixelToX(e.X)));
                    RaiseSelection(true, false, false);
                    return;

                case DragMode.GuideY:
                    Model.Selection.SetY(ClampY(geo, geo.PixelToY(e.Y)));
                    RaiseSelection(false, true, false);
                    return;
            }

            UpdateCursor(geo, e.Location);
            if (Model.ShowCrosshair) Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hasMouse = false;
            if (Model.ShowCrosshair) Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();

            AxisGeometry? geo = Geometry;
            if (geo == null || !geo.Valid) return;
            if (e.Button != MouseButtons.Left) return;

            AxisSelection sel = Model.Selection;
            if (sel.Visible && sel.Draggable)
            {
                float tol = Math.Max(4f, HitTolerance);
                if (sel.ShowVertical && Math.Abs(e.X - geo.XToPixel(sel.X)) <= tol)
                {
                    drag = DragMode.GuideX;
                    Capture = true;
                    Cursor = Cursors.SizeWE;
                    return;
                }
                if (sel.ShowHorizontal && Math.Abs(e.Y - geo.YToPixel(sel.Y)) <= tol)
                {
                    drag = DragMode.GuideY;
                    Capture = true;
                    Cursor = Cursors.SizeNS;
                    return;
                }
            }

            drag = DragMode.Pending;
            dragStart = e.Location;
            dragX = new AxisRange(geo.XMin, geo.XMax);
            dragY = new AxisRange(geo.YMin, geo.YMax);
            if (EnablePan) Capture = true;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            DragMode mode = drag;
            drag = DragMode.None;
            Capture = false;

            if (mode == DragMode.Pending && AllowSelect)
            {
                AxisGeometry? geo = Geometry;
                if (geo != null && geo.Valid && geo.PlotArea.Contains(e.Location)) ApplyClick(geo, e.Location);
            }
            else if (mode == DragMode.GuideX || mode == DragMode.GuideY)
                RaiseSelection(mode == DragMode.GuideX, mode == DragMode.GuideY, true);

            UpdateCursor(Geometry, e.Location);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button == MouseButtons.Left && EnableDoubleClickReset) ResetView();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (!EnableZoom)
            {
                base.OnMouseWheel(e);
                return;
            }

            AxisGeometry? geo = Geometry;
            if (geo == null || !geo.Valid) return;

            bool xOnly = (ModifierKeys & Keys.Control) == Keys.Control;
            bool yOnly = (ModifierKeys & Keys.Shift) == Keys.Shift;

            float factor = e.Delta > 0 ? ZoomFactor : 1f / ZoomFactor;
            ZoomAt(geo, e.Location, factor, !yOnly, !xOnly);
            base.OnMouseWheel(e);
        }

        private void ApplyClick(AxisGeometry geo, Point location)
        {
            double x = ClampX(geo, geo.PixelToX(location.X));
            double y = ClampY(geo, geo.PixelToY(location.Y));

            Model.Selection.Set(x, y);
            RaiseSelection(true, true, true);
            Invalidate();

            AxisSeries? series;
            int index = FindNearestPoint(geo, location, out series);
            OnPointPicked(new AxisPickEventArgs(x, y, series, index));
        }

        private void DoPan(AxisGeometry geo, Point location)
        {
            if (dragX == null || dragY == null) return;

            float dx = location.X - dragStart.X;
            float dy = location.Y - dragStart.Y;
            if (Math.Abs(dx) < 0.01f && Math.Abs(dy) < 0.01f) return;

            double spanX = AxisScaleUtil.Transform(geo.XScale, dragX.Max) - AxisScaleUtil.Transform(geo.XScale, dragX.Min);
            double spanY = AxisScaleUtil.Transform(geo.YScale, dragY.Max) - AxisScaleUtil.Transform(geo.YScale, dragY.Min);

            double shiftX = -dx / Math.Max(1f, geo.PlotArea.Width) * spanX;
            double shiftY = dy / Math.Max(1f, geo.PlotArea.Height) * spanY;

            double x0 = AxisScaleUtil.Transform(geo.XScale, dragX.Min) + shiftX;
            double x1 = AxisScaleUtil.Transform(geo.XScale, dragX.Max) + shiftX;
            double y0 = AxisScaleUtil.Transform(geo.YScale, dragY.Min) + shiftY;
            double y1 = AxisScaleUtil.Transform(geo.YScale, dragY.Max) + shiftY;

            viewX = new AxisRange(AxisScaleUtil.Inverse(geo.XScale, x0), AxisScaleUtil.Inverse(geo.XScale, x1));
            viewY = new AxisRange(AxisScaleUtil.Inverse(geo.YScale, y0), AxisScaleUtil.Inverse(geo.YScale, y1));

            Cursor = Cursors.SizeAll;
            InvalidateAll();
        }

        private void ZoomAt(AxisGeometry geo, Point location, float factor, bool zoomX, bool zoomY)
        {
            if (zoomX)
            {
                double anchor = AxisScaleUtil.Transform(geo.XScale, geo.PixelToX(location.X));
                double t0 = AxisScaleUtil.Transform(geo.XScale, geo.XMin);
                double t1 = AxisScaleUtil.Transform(geo.XScale, geo.XMax);
                double n0 = anchor + (t0 - anchor) * factor;
                double n1 = anchor + (t1 - anchor) * factor;
                if (Math.Abs(n1 - n0) > 1e-12)
                    viewX = new AxisRange(AxisScaleUtil.Inverse(geo.XScale, n0), AxisScaleUtil.Inverse(geo.XScale, n1));
            }

            if (zoomY)
            {
                double anchor = AxisScaleUtil.Transform(geo.YScale, geo.PixelToY(location.Y));
                double t0 = AxisScaleUtil.Transform(geo.YScale, geo.YMin);
                double t1 = AxisScaleUtil.Transform(geo.YScale, geo.YMax);
                double n0 = anchor + (t0 - anchor) * factor;
                double n1 = anchor + (t1 - anchor) * factor;
                if (Math.Abs(n1 - n0) > 1e-12)
                    viewY = new AxisRange(AxisScaleUtil.Inverse(geo.YScale, n0), AxisScaleUtil.Inverse(geo.YScale, n1));
            }

            InvalidateAll();
        }

        private void UpdateCursor(AxisGeometry? geo, Point location)
        {
            if (geo == null || !geo.Valid)
            {
                Cursor = Cursors.Default;
                return;
            }

            AxisSelection sel = Model.Selection;
            if (sel.Visible && sel.Draggable)
            {
                float tol = Math.Max(4f, HitTolerance);
                if (sel.ShowVertical && Math.Abs(location.X - geo.XToPixel(sel.X)) <= tol)
                {
                    Cursor = Cursors.SizeWE;
                    return;
                }
                if (sel.ShowHorizontal && Math.Abs(location.Y - geo.YToPixel(sel.Y)) <= tol)
                {
                    Cursor = Cursors.SizeNS;
                    return;
                }
            }

            Cursor = (EnablePan || AllowSelect) && geo.PlotArea.Contains(location) ? Cursors.Cross : Cursors.Default;
        }

        private void RaiseSelection(bool changedX, bool changedY, bool finished)
        {
            Invalidate();
            OnSelectionChanged(new AxisSelectionEventArgs(Model.Selection.X, Model.Selection.Y, changedX, changedY, finished));
        }

        private static double ClampX(AxisGeometry geo, double x) => Math.Min(geo.XMax, Math.Max(geo.XMin, x));

        private static double ClampY(AxisGeometry geo, double y) => Math.Min(geo.YMax, Math.Max(geo.YMin, y));

        /// <summary>找点击位置附近最近的系列数据点（像素距离）。</summary>
        private int FindNearestPoint(AxisGeometry geo, Point location, out AxisSeries? found)
        {
            found = null;
            int foundIndex = -1;
            double best = 12 * Dpi;

            foreach (AxisSeries series in Model.Series)
            {
                if (!series.Visible) continue;
                int count = series.PointCount;
                for (int i = 0; i < count; i++)
                {
                    float px = geo.XToPixel(series.X[i]);
                    float py = geo.YToPixel(series.Y[i]);
                    double distance = Math.Sqrt((px - location.X) * (px - location.X) + (py - location.Y) * (py - location.Y));
                    if (distance < best)
                    {
                        best = distance;
                        found = series;
                        foundIndex = i;
                    }
                }
            }
            return foundIndex;
        }

        #endregion

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            InvalidateAll();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            InvalidateAll();
        }
    }
}
