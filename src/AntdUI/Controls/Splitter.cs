// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Splitter 分隔面板
    /// </summary>
    /// <remarks>自由切分指定区域，支持多面板、嵌套组合、折叠与延迟渲染。</remarks>
    [Description("Splitter 分隔面板")]
    [ToolboxItem(true)]
    [Designer(typeof(SplitterDesigner))]
    public class Splitter : IControl, IMessageFilter
    {
        #region 构造

        internal readonly List<SplitterPanel> panels = new List<SplitterPanel>();
        internal readonly List<string?> innerSizes = new List<string?>();
        readonly SplitterPanelCollection panelsCollection;

        public Splitter()
        {
            panelsCollection = new SplitterPanelCollection(this);
        }

        #endregion

        #region 属性

        bool vertical = false;
        /// <summary>
        /// 是否垂直方向
        /// </summary>
        [Description("是否垂直方向"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Vertical
        {
            get => vertical;
            set
            {
                if (vertical == value) return;
                vertical = value;
                UpdateLayout();
                InvalidateAll();
                OnPropertyChanged(nameof(Vertical));
            }
        }

        int barSize = 2;
        /// <summary>
        /// 分割线粗细
        /// </summary>
        [Description("分割线粗细"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(2)]
        public int BarSize
        {
            get => barSize;
            set
            {
                if (value < 1) value = 1;
                if (barSize == value) return;
                barSize = value;
                UpdateLayout();
                InvalidateAll();
                OnPropertyChanged(nameof(BarSize));
            }
        }

        bool useMessageFilter = true;
        /// <summary>
        /// 是否使用 IMessageFilter 弥补 TriggerSize 触发区域大小（可跨子控件命中），同时控制折叠按钮是否显示
        /// </summary>
        [Description("是否使用 IMessageFilter 弥补 TriggerSize 触发区域大小（同时控制折叠按钮显示）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool UseMessageFilter
        {
            get => useMessageFilter;
            set
            {
                if (useMessageFilter == value) return;
                useMessageFilter = value;
                UpdateMessageFilter();
                if (!value)
                {
                    hoverBar = -1;
                    HideButtons();
                    Invalidate();
                }
                OnPropertyChanged(nameof(UseMessageFilter));
            }
        }

        bool reserveTrigger = false;
        /// <summary>
        /// 布局时是否根据 TriggerSize 预留边距（false 时仅按 BarSize 留出分割线宽度，触发区域由消息过滤器或实际分割条命中）
        /// </summary>
        [Description("布局时是否根据 TriggerSize 预留边距"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ReserveTrigger
        {
            get => reserveTrigger;
            set
            {
                if (reserveTrigger == value) return;
                reserveTrigger = value;
                UpdateLayout();
                InvalidateAll();
                OnPropertyChanged(nameof(ReserveTrigger));
            }
        }

        int triggerSize = 6;
        /// <summary>
        /// 拖拽触发区域大小
        /// </summary>
        [Description("拖拽触发区域大小"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(6)]
        public int TriggerSize
        {
            get => triggerSize;
            set
            {
                if (value < 1) value = 1;
                if (triggerSize == value) return;
                triggerSize = value;
                UpdateLayout();
                InvalidateAll();
                OnPropertyChanged(nameof(TriggerSize));
            }
        }

        Size collapseButtonSize = new Size(24, 12);
        /// <summary>
        /// 折叠按钮大小（垂直分割方向时自动交换宽高）
        /// </summary>
        [Description("折叠按钮大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Size), "24, 12")]
        public Size CollapseButtonSize
        {
            get => collapseButtonSize;
            set
            {
                if (value.Width < 1) value = new Size(1, value.Height);
                if (value.Height < 1) value = new Size(value.Width, 1);
                if (collapseButtonSize == value) return;
                collapseButtonSize = value;
                UpdateButtons();
                InvalidateButtons();
                OnPropertyChanged(nameof(CollapseButtonSize));
            }
        }

        int collapseButtonGap = 4;
        /// <summary>
        /// 折叠按钮与分割线的间距
        /// </summary>
        [Description("折叠按钮与分割线的间距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(4)]
        public int CollapseButtonGap
        {
            get => collapseButtonGap;
            set
            {
                if (value < 0) value = 0;
                if (collapseButtonGap == value) return;
                collapseButtonGap = value;
                UpdateButtons();
                InvalidateButtons();
                OnPropertyChanged(nameof(CollapseButtonGap));
            }
        }

        int draggerSize = 20;
        /// <summary>
        /// 拖拽标识长度
        /// </summary>
        [Description("拖拽标识长度"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(20)]
        public int DraggerSize
        {
            get => draggerSize;
            set
            {
                if (value < 2) value = 2;
                if (draggerSize == value) return;
                draggerSize = value;
                InvalidateAll();
                OnPropertyChanged(nameof(DraggerSize));
            }
        }

        bool showDragger = true;
        /// <summary>
        /// 是否显示拖拽标识
        /// </summary>
        [Description("是否显示拖拽标识"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool ShowDragger
        {
            get => showDragger;
            set
            {
                if (showDragger == value) return;
                showDragger = value;
                InvalidateAll();
                OnPropertyChanged(nameof(ShowDragger));
            }
        }

        bool lazy = false;
        /// <summary>
        /// 延迟渲染模式：拖拽过程中不实时更新面板大小，松手后再应用
        /// </summary>
        [Description("延迟渲染模式：拖拽过程中不实时更新面板大小，松手后再应用"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Lazy
        {
            get => lazy;
            set
            {
                if (lazy == value) return;
                lazy = value;
                OnPropertyChanged(nameof(Lazy));
            }
        }

        bool useCache = true;
        /// <summary>
        /// 拖拽和折叠动画时使用缓存位图动画（隐藏面板，用截图做填充动画），关闭后改为实时修改面板大小
        /// </summary>
        [Description("拖拽和折叠动画时使用缓存位图动画"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool UseCache
        {
            get => useCache;
            set
            {
                if (useCache == value) return;
                useCache = value;
                OnPropertyChanged(nameof(UseCache));
            }
        }

        bool collapseMotion = false;
        /// <summary>
        /// 折叠/展开动画
        /// </summary>
        [Description("折叠/展开动画"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool CollapseMotion
        {
            get => collapseMotion;
            set
            {
                if (collapseMotion == value) return;
                collapseMotion = value;
                OnPropertyChanged(nameof(CollapseMotion));
            }
        }

        ADCollapsePanel collapsePanel = ADCollapsePanel.None;
        /// <summary>
        /// 点击后收起的面板（兼容旧版，配合 SplitterPanel.Collapsible 使用：true 时在滑块中显示箭头，直接点击滑块即可折叠/展开，不再显示悬浮折叠按钮）
        /// </summary>
        [Description("点击后收起的面板（开启后在滑块中直接点击折叠/展开，需对应 SplitterPanel.Collapsible = true）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(ADCollapsePanel.None)]
        public ADCollapsePanel CollapsePanel
        {
            get => collapsePanel;
            set
            {
                if (collapsePanel == value) return;
                collapsePanel = value;
                inlinePressed = false;
                inlinePressBar = -1;
                hoverBar = -1;
                UpdateLayout();
                if (IsHandleCreated && inlineBar >= 0) WarmupCollapseIcon();
                InvalidateAll();
                OnPropertyChanged(nameof(CollapsePanel));
            }
        }

        #region 颜色

        Color? barBack;
        /// <summary>
        /// 分割线颜色
        /// </summary>
        [Description("分割线颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BarBack
        {
            get => barBack;
            set
            {
                if (barBack == value) return;
                barBack = value;
                Invalidate();
                OnPropertyChanged(nameof(BarBack));
            }
        }

        Color? barBackHover;
        /// <summary>
        /// 分割线悬浮颜色
        /// </summary>
        [Description("分割线悬浮颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BarBackHover
        {
            get => barBackHover;
            set
            {
                if (barBackHover == value) return;
                barBackHover = value;
                Invalidate();
                OnPropertyChanged(nameof(BarBackHover));
            }
        }

        Color? barBackActive;
        /// <summary>
        /// 分割线激活颜色
        /// </summary>
        [Description("分割线激活颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BarBackActive
        {
            get => barBackActive;
            set
            {
                if (barBackActive == value) return;
                barBackActive = value;
                Invalidate();
                OnPropertyChanged(nameof(BarBackActive));
            }
        }

        Color? draggerBack;
        /// <summary>
        /// 拖拽标识颜色
        /// </summary>
        [Description("拖拽标识颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? DraggerBack
        {
            get => draggerBack;
            set
            {
                if (draggerBack == value) return;
                draggerBack = value;
                Invalidate();
                OnPropertyChanged(nameof(DraggerBack));
            }
        }

        Color? draggerBackHover;
        /// <summary>
        /// 拖拽标识悬浮颜色
        /// </summary>
        [Description("拖拽标识悬浮颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? DraggerBackHover
        {
            get => draggerBackHover;
            set
            {
                if (draggerBackHover == value) return;
                draggerBackHover = value;
                Invalidate();
                OnPropertyChanged(nameof(DraggerBackHover));
            }
        }

        Color? previewBack;
        /// <summary>
        /// 延迟模式预览条颜色
        /// </summary>
        [Description("延迟模式预览条颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? PreviewBack
        {
            get => previewBack;
            set
            {
                if (previewBack == value) return;
                previewBack = value;
                Invalidate();
                OnPropertyChanged(nameof(PreviewBack));
            }
        }

        Color? collapseBack;
        /// <summary>
        /// 折叠按钮背景色
        /// </summary>
        [Description("折叠按钮背景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? CollapseBack
        {
            get => collapseBack;
            set
            {
                if (collapseBack == value) return;
                collapseBack = value;
                InvalidateAll();
                OnPropertyChanged(nameof(CollapseBack));
            }
        }

        Color? collapseBackHover;
        /// <summary>
        /// 折叠按钮悬浮背景色
        /// </summary>
        [Description("折叠按钮悬浮背景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? CollapseBackHover
        {
            get => collapseBackHover;
            set
            {
                if (collapseBackHover == value) return;
                collapseBackHover = value;
                InvalidateAll();
                OnPropertyChanged(nameof(CollapseBackHover));
            }
        }

        Color? collapseIconColor;
        /// <summary>
        /// 折叠图标颜色
        /// </summary>
        [Description("折叠图标颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? CollapseIconColor
        {
            get => collapseIconColor;
            set
            {
                if (collapseIconColor == value) return;
                collapseIconColor = value;
                InvalidateAll();
                OnPropertyChanged(nameof(CollapseIconColor));
            }
        }

        Color? collapseIconHoverColor;
        /// <summary>
        /// 折叠图标悬浮颜色
        /// </summary>
        [Description("折叠图标悬浮颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? CollapseIconHoverColor
        {
            get => collapseIconHoverColor;
            set
            {
                if (collapseIconHoverColor == value) return;
                collapseIconHoverColor = value;
                InvalidateAll();
                OnPropertyChanged(nameof(CollapseIconHoverColor));
            }
        }

        #endregion

        /// <summary>
        /// 面板集合
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SplitterPanelCollection Panels => panelsCollection;

        #region 隐藏

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text => base.Text;

        #endregion

        #region 过时

        /// <summary>
        /// 滑块大小（已过时）
        /// </summary>
        [Obsolete("已过时，请使用 DraggerSize 替代"), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SplitterSize => DraggerSize;

        /// <summary>
        /// 滑块背景（已过时）
        /// </summary>
        [Obsolete("已过时，请使用 DraggerBack 替代"), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? SplitterBack => DraggerBack;

        /// <summary>
        /// 滑块移动背景（已过时）
        /// </summary>
        [Obsolete("已过时，请使用 DraggerBackHover 替代"), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color? SplitterBackMove => DraggerBackHover;

        /// <summary>
        /// 确定拆分器的粗细（已过时）
        /// </summary>
        [Obsolete("已过时，请使用 BarSize 替代"), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SplitterWidth => BarSize;

        /// <summary>
        /// 拆分器与左边缘或上边缘的距离，像素（已过时）
        /// </summary>
        [Obsolete("已过时，请使用 SplitterPanel.PanelSize 替代"), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SplitterDistance
        {
            get
            {
                if (panels.Count > 0 && currentPx.Length == panels.Count) return currentPx[0];
                return 0;
            }
            set
            {
                if (panels.Count == 0) return;
                if (value < 0) value = 0;
                panels[0].PanelSize = value.ToString(CultureInfo.InvariantCulture);
            }
        }

        #endregion

        #endregion

        #region 方法

        /// <summary>
        /// 获取当前各面板像素大小
        /// </summary>
        public int[] GetSizes()
        {
            if (currentPx.Length == panels.Count) return (int[])currentPx.Clone();
            return new int[panels.Count];
        }

        /// <summary>
        /// 折叠/展开指定分割条一侧的面板
        /// </summary>
        /// <param name="barIndex">分割条索引（0 到 Panels.Count - 2）</param>
        /// <param name="start">true 折叠前一个面板，false 折叠后一个面板</param>
        public void Collapse(int barIndex, bool start) => PerformCollapse(barIndex, start);

        /// <summary>
        /// 折叠指定面板
        /// </summary>
        /// <param name="panelIndex">面板索引</param>
        public void CollapsePanelAt(int panelIndex)
        {
            if (panelIndex < 0 || panelIndex >= panels.Count || panels.Count < 2) return;
            if (IsPanelCollapsed(panelIndex)) return;
            SetPanelCollapsedCore(panelIndex);
        }

        /// <summary>
        /// 展开指定面板
        /// </summary>
        /// <param name="panelIndex">面板索引</param>
        public void ExpandPanel(int panelIndex)
        {
            if (panelIndex < 0 || panelIndex >= panels.Count || panels.Count < 2) return;
            if (!IsPanelCollapsed(panelIndex)) return;
            SetPanelCollapsedCore(panelIndex);
        }

        bool IsPanelCollapsed(int panelIndex)
        {
            if (panelIndex < 0 || panelIndex >= panels.Count) return false;
            if (currentPx.Length == panels.Count && !animating) return currentPx[panelIndex] == 0;
            return panels[panelIndex].collapsed;
        }

        void SetPanelCollapsedCore(int panelIndex)
        {
            int barIndex = panelIndex < panels.Count - 1 ? panelIndex : panelIndex - 1;
            bool start = panelIndex < panels.Count - 1;
            PerformCollapse(barIndex, start);
        }

        #endregion

        #region 事件

        /// <summary>
        /// 开始拖拽前发生，可通过 Cancel 取消本次拖拽
        /// </summary>
        [Description("开始拖拽前发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event SplitterResizeEventHandler? ResizeStarted;

        protected virtual bool OnResizeStarted(int[] sizes, int index)
        {
            if (ResizeStarted == null) return false;
            var args = new SplitterResizeEventArgs((int[])sizes.Clone(), GetPercents(sizes), index);
            ResizeStarted(this, args);
            return args.Cancel;
        }

        /// <summary>
        /// 拖拽调整大小时发生，可通过 Cancel 拒绝本次移动
        /// </summary>
        [Description("拖拽调整大小时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event SplitterResizeEventHandler? Resizing;

        protected virtual bool OnResizing(int[] sizes, int index)
        {
            if (Resizing == null) return false;
            var args = new SplitterResizeEventArgs((int[])sizes.Clone(), GetPercents(sizes), index);
            Resizing(this, args);
            return args.Cancel;
        }

        /// <summary>
        /// 拖拽结束时发生
        /// </summary>
        [Description("拖拽结束时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event SplitterResizeEventHandler? ResizeEnded;

        protected virtual void OnResizeEnded(int[] sizes, int index) => ResizeEnded?.Invoke(this, new SplitterResizeEventArgs((int[])sizes.Clone(), GetPercents(sizes), index));

        /// <summary>
        /// 展开/收起时发生
        /// </summary>
        [Description("展开/收起时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event SplitterCollapseEventHandler? CollapseChanged;

        protected virtual void OnCollapseChanged(bool[] collapsed, int[] sizes) => CollapseChanged?.Invoke(this, new SplitterCollapseEventArgs(collapsed, (int[])sizes.Clone()));

        /// <summary>
        /// 双击拖拽条时发生，Value 为分割条索引
        /// </summary>
        [Description("双击拖拽条时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event IntEventHandler? DraggerDoubleClick;

        protected virtual void OnDraggerDoubleClick(int index) => DraggerDoubleClick?.Invoke(this, new IntEventArgs(index));

        float[] GetPercents(int[] sizes)
        {
            var result = new float[sizes.Length];
            double total = 0;
            for (int i = 0; i < sizes.Length; i++) total += sizes[i];
            if (total <= 0) return result;
            for (int i = 0; i < sizes.Length; i++) result[i] = (float)(sizes[i] / total);
            return result;
        }

        Point GetSplitterPoint(int[] px, int barIndex)
        {
            int pos = vertical ? layoutContent.Y : layoutContent.X;
            for (int i = 0; i <= barIndex && i < px.Length; i++)
            {
                pos += px[i];
                if (i < barIndex) pos += layoutTrigger;
            }
            pos += layoutTrigger / 2;
            return vertical ? new Point(0, pos) : new Point(pos, 0);
        }

        #region 过时

        /// <summary>
        /// 拖拽移动分隔条时发生，可通过 Cancel 取消本次移动（已过时，请使用 Resizing）
        /// </summary>
        [Obsolete("use Resizing"), Description("拖拽移动分隔条时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event SplitterCancelEventHandler? SplitterMoving;

        protected virtual bool OnSplitterMoving(Point pt, int[] px, int barIndex)
        {
            if (SplitterMoving == null) return false;
            var split = GetSplitterPoint(px, barIndex);
            var args = new SplitterCancelEventArgs(pt.X, pt.Y, split.X, split.Y);
            SplitterMoving(this, args);
            return args.Cancel;
        }

        /// <summary>
        /// 拖拽移动分隔条结束时发生（已过时，请使用 ResizeEnded）
        /// </summary>
        [Obsolete("use ResizeEnded"), Description("拖拽移动分隔条结束时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event SplitterEventHandler? SplitterMoved;

        protected virtual void OnSplitterMoved(Point pt, int[] px, int barIndex)
        {
            if (SplitterMoved == null) return;
            var split = GetSplitterPoint(px, barIndex);
            SplitterMoved(this, new SplitterEventArgs(pt.X, pt.Y, split.X, split.Y));
        }

        #endregion

        #endregion

        #region 布局

        bool inLayout = false, isDisposing = false;
        int[] currentPx = new int[0];
        int currentAvailable = 0;
        Rectangle[] barRects = new Rectangle[0];
        BarInfo[] barInfos = new BarInfo[0];
        Rectangle layoutContent;
        int layoutTrigger = 16;
        int layoutHitPad = 0;
        double[]? collapsedCache;
        SplitterCollapseButton? startButton, endButton;
        int hoverBar = -1, inlineBar = -1;
        bool inlinePressed = false;
        int inlinePressBar = -1;
        bool animating = false;
        AnimationTask? collapseAnim;
        int[]? collapseFromPx, collapseToPx;
        double[]? collapseAnimPx;
        Bitmap?[]? collapseBitmaps;
        bool[]? collapseWasVisible;
        int collapseGen = 0;

        internal class BarInfo
        {
            public bool Resizable;
            public bool StartCollapsible;
            public bool EndCollapsible;
            public SplitterIconMode ShowStartIcon;
            public SplitterIconMode ShowEndIcon;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            if (!inLayout && !dragging) UpdateLayout();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (!inLayout && !dragging) UpdateLayout();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateLayout();
            UpdateMessageFilter();
            if (inlineBar >= 0) WarmupCollapseIcon();
        }

        static bool collapseIconWarmed = false;
        static readonly object collapseIconWarmLock = new object();
        static void WarmupCollapseIcon()
        {
            if (collapseIconWarmed) return;
            lock (collapseIconWarmLock)
            {
                if (collapseIconWarmed) return;
                try
                {
                    // 首次加载 SvgDb 及解析图标耗时较长，提前在窗口显示前完成，
                    // 避免首次 OnPaint 在 SvgDb 初始化时阻塞导致窗口闪白底
                    using (var bmp = SvgExtend.SvgToBmp("LeftOutlined", 8, 8, Color.Black)) { }
                }
                finally { collapseIconWarmed = true; }
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            UpdateMessageFilter();
            base.OnHandleDestroyed(e);
        }

        protected override void OnDpiChanged()
        {
            base.OnDpiChanged();
            UpdateLayout();
            InvalidateAll();
        }

        protected override void OnColorSchemeChanged(EventArgs e)
        {
            base.OnColorSchemeChanged(e);
            InvalidateAll();
        }

        int Scale(int value) => (int)Math.Round(value * Dpi);

        void UpdateLayout()
        {
            if (inLayout || dragging || isDisposing || animating) return;
            inLayout = true;
            try { LayoutCore(); }
            finally { inLayout = false; }
        }

        void LayoutCore()
        {
            int count = panels.Count;
            var content = ClientRectangle.DeflateRect(Padding);
            if (content.Width < 0) content.Width = 0;
            if (content.Height < 0) content.Height = 0;
            layoutContent = content;
            int lineW = Math.Max(1, Scale(barSize));
            int triggerPx = Math.Max(1, Scale(triggerSize));
            // ReserveTrigger 时按 TriggerSize 预留边距（且不窄于分割线宽度），否则仅按 BarSize 预留分割线宽度
            layoutTrigger = reserveTrigger ? Math.Max(triggerPx, lineW) : lineW;
            layoutHitPad = triggerPx > layoutTrigger ? (triggerPx - layoutTrigger + 1) / 2 : 0;
            int totalLen = vertical ? content.Height : content.Width;
            if (count == 0)
            {
                currentPx = new int[0];
                currentAvailable = totalLen;
                barRects = new Rectangle[0];
                barInfos = new BarInfo[0];
                inlineBar = -1;
                UpdateButtons();
                return;
            }
            if (count == 1)
            {
                var p = panels[0];
                var r = vertical ? new Rectangle(content.X, content.Y, content.Width, totalLen) : new Rectangle(content.X, content.Y, totalLen, content.Height);
                if (p.Bounds != r) p.Bounds = r;
                currentPx = new int[] { totalLen };
                currentAvailable = totalLen;
                barRects = new Rectangle[0];
                barInfos = new BarInfo[0];
                inlineBar = -1;
                UpdateButtons();
                return;
            }
            int barSpace = (count - 1) * layoutTrigger;
            int available = totalLen - barSpace;
            if (available < 0) available = 0;
            currentAvailable = available;
            double[] pxSizes = ComputePxSizes(available);
            int[] px = RoundSizes(pxSizes, available);
            currentPx = px;
            barRects = new Rectangle[count - 1];
            barInfos = new BarInfo[count - 1];
            inlineBar = -1;
            if (collapsePanel != ADCollapsePanel.None)
            {
                int bar = collapsePanel == ADCollapsePanel.Panel1 ? 0 : count - 2;
                int targetPanel = collapsePanel == ADCollapsePanel.Panel1 ? 0 : count - 1;
                if (panels[targetPanel].Collapsible) inlineBar = bar;
            }
            LayoutPanels(px);
            for (int i = 0; i < count - 1; i++) barInfos[i] = GetBarInfo(i, px);
            UpdateButtons();
        }

        bool GetInlineCollapse(int barIndex, out bool start, out bool collapsed)
        {
            start = false;
            collapsed = false;
            if (barIndex < 0 || barIndex != inlineBar || panels.Count < 2) return false;
            start = collapsePanel == ADCollapsePanel.Panel1;
            int target = start ? 0 : panels.Count - 1;
            collapsed = currentPx.Length == panels.Count ? currentPx[target] == 0 : panels[target].collapsed;
            return true;
        }

        Rectangle GetInlineHandleRect(int barIndex)
        {
            if (barIndex < 0 || barIndex >= barRects.Length) return Rectangle.Empty;
            var bar = barRects[barIndex];
            if (bar.Width <= 0 || bar.Height <= 0) return Rectangle.Empty;
            int thick = Math.Max(layoutTrigger, Scale(14));
            int len = Math.Max(Scale(draggerSize), Scale(20));
            int cx = bar.X + bar.Width / 2, cy = bar.Y + bar.Height / 2;
            Rectangle rect = vertical
                ? new Rectangle(cx - len / 2, cy - thick / 2, len, thick)
                : new Rectangle(cx - thick / 2, cy - len / 2, thick, len);
            var bounds = ClientRectangle;
            if (rect.Width > bounds.Width) rect.Width = bounds.Width;
            if (rect.Height > bounds.Height) rect.Height = bounds.Height;
            if (rect.X < bounds.X) rect.X = bounds.X;
            if (rect.Y < bounds.Y) rect.Y = bounds.Y;
            if (rect.Right > bounds.Right) rect.X = Math.Max(bounds.X, bounds.Right - rect.Width);
            if (rect.Bottom > bounds.Bottom) rect.Y = Math.Max(bounds.Y, bounds.Bottom - rect.Height);
            return rect;
        }

        int HitInlineHandle(Point pt)
        {
            if (inlineBar < 0) return -1;
            if (!GetInlineCollapse(inlineBar, out _, out _)) return -1;
            return GetInlineHandleRect(inlineBar).Contains(pt) ? inlineBar : -1;
        }

        void ToggleInlineCollapse(int barIndex)
        {
            if (!GetInlineCollapse(barIndex, out bool start, out _)) return;
            PerformCollapse(barIndex, start);
        }

        void LayoutPanels(int[] px)
        {
            int count = panels.Count;
            int pos = vertical ? layoutContent.Y : layoutContent.X;
            for (int i = 0; i < count; i++)
            {
                int len = Math.Max(0, px[i]);
                var r = vertical ? new Rectangle(layoutContent.X, pos, layoutContent.Width, len) : new Rectangle(pos, layoutContent.Y, len, layoutContent.Height);
                var p = panels[i];
                if (p.Bounds != r) p.Bounds = r;
                pos += len;
                if (i < count - 1)
                {
                    var br = vertical ? new Rectangle(layoutContent.X, pos, layoutContent.Width, layoutTrigger) : new Rectangle(pos, layoutContent.Y, layoutTrigger, layoutContent.Height);
                    if (i < barRects.Length) barRects[i] = br;
                    pos += layoutTrigger;
                }
            }
        }

        Rectangle[] GetPanelRects(double[] px)
        {
            int count = panels.Count;
            var rects = new Rectangle[count];
            int pos = vertical ? layoutContent.Y : layoutContent.X;
            for (int i = 0; i < count; i++)
            {
                int len = (int)Math.Round(px[i]);
                if (len < 0) len = 0;
                rects[i] = vertical ? new Rectangle(layoutContent.X, pos, layoutContent.Width, len) : new Rectangle(pos, layoutContent.Y, len, layoutContent.Height);
                pos += len + layoutTrigger;
            }
            return rects;
        }

        Rectangle[] GetBarRects(double[] px)
        {
            int count = panels.Count;
            var rects = new Rectangle[Math.Max(0, count - 1)];
            int pos = vertical ? layoutContent.Y : layoutContent.X;
            for (int i = 0; i < count - 1; i++)
            {
                int len = (int)Math.Round(px[i]);
                if (len < 0) len = 0;
                pos += len;
                rects[i] = vertical ? new Rectangle(layoutContent.X, pos, layoutContent.Width, layoutTrigger) : new Rectangle(pos, layoutContent.Y, layoutTrigger, layoutContent.Height);
                pos += layoutTrigger;
            }
            return rects;
        }

        double[] ComputePxSizes(int available)
        {
            int count = panels.Count;
            bool controlled = false;
            for (int i = 0; i < count; i++)
            {
                if (!string.IsNullOrEmpty(panels[i].PanelSize)) { controlled = true; break; }
            }
            var ptg = new double?[count];
            var minPtg = new double[count];
            var maxPtg = new double[count];
            for (int i = 0; i < count; i++)
            {
                var p = panels[i];
                string? s;
                if (controlled) s = p.PanelSize;
                else s = i < innerSizes.Count ? innerSizes[i] : p.DefaultSize;
                if (TryParseSize(s, available, out double v)) ptg[i] = v;
                minPtg[i] = TryParseSize(p.MinSize, available, out double mn) ? mn : 0;
                maxPtg[i] = TryParseSize(p.MaxSize, available, out double mx) ? mx : 1;
                if (p.collapsed)
                {
                    ptg[i] = 0;
                    minPtg[i] = 0;
                    maxPtg[i] = 0;
                }
            }
            double[] result = AutoPtgSizes(ptg, minPtg, maxPtg);
            for (int i = 0; i < count; i++) if (panels[i].collapsed) result[i] = 0;
            var px = new double[count];
            for (int i = 0; i < count; i++) px[i] = result[i] * available;
            return px;
        }

        BarInfo GetBarInfo(int i, int[] px)
        {
            var prev = panels[i];
            var next = panels[i + 1];
            double prevSize = px[i], nextSize = px[i + 1];
            bool prevMin = !string.IsNullOrEmpty(prev.MinSize), nextMin = !string.IsNullOrEmpty(next.MinSize);
            bool prevEndCollapsible = prev.Collapsible && prevSize > 0, nextStartExpandable = next.Collapsible && nextSize == 0 && prevSize > 0;
            bool nextStartCollapsible = next.Collapsible && nextSize > 0, prevEndExpandable = prev.Collapsible && prevSize == 0 && nextSize > 0;
            var info = new BarInfo
            {
                Resizable = prev.Resizable && next.Resizable && (prevSize != 0 || !prevMin) && (nextSize != 0 || !nextMin),
                StartCollapsible = prevEndCollapsible || nextStartExpandable,
                EndCollapsible = nextStartCollapsible || prevEndExpandable,
                ShowStartIcon = GetShowCollapsibleIcon(prevEndCollapsible, prev.ShowCollapsibleIcon, nextStartExpandable, next.ShowCollapsibleIcon),
                ShowEndIcon = GetShowCollapsibleIcon(nextStartCollapsible, next.ShowCollapsibleIcon, prevEndExpandable, prev.ShowCollapsibleIcon)
            };
            if (i == inlineBar)
            {
                // 开启内嵌滑块折叠模式时，不再显示悬浮折叠图标，改为直接在滑块内点击
                info.ShowStartIcon = SplitterIconMode.Hidden;
                info.ShowEndIcon = SplitterIconMode.Hidden;
            }
            return info;
        }

        static SplitterIconMode GetShowCollapsibleIcon(bool prevCollapsible, SplitterIconMode prevMode, bool nextCollapsible, SplitterIconMode nextMode)
        {
            if (prevCollapsible && nextCollapsible)
            {
                if (prevMode == SplitterIconMode.Visible || nextMode == SplitterIconMode.Visible) return SplitterIconMode.Visible;
                if (prevMode == SplitterIconMode.Auto || nextMode == SplitterIconMode.Auto) return SplitterIconMode.Auto;
                return SplitterIconMode.Hidden;
            }
            if (prevCollapsible) return prevMode;
            if (nextCollapsible) return nextMode;
            return SplitterIconMode.Hidden;
        }

        #endregion

        #region 尺寸算法

        static bool TryParseSize(string? text, double container, out double ptg)
        {
            ptg = 0;
            if (string.IsNullOrEmpty(text)) return false;
            text = text!.Trim();
            if (text.Length == 0) return false;
            if (text[text.Length - 1] == '%')
            {
                if (double.TryParse(text.Substring(0, text.Length - 1), NumberStyles.Float, CultureInfo.InvariantCulture, out double pct))
                {
                    ptg = pct / 100.0;
                    return true;
                }
                return false;
            }
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double px))
            {
                if (container <= 0) { ptg = 0; return true; }
                ptg = px / container;
                return true;
            }
            return false;
        }

        static string FormatPercent(double ptg) => (ptg * 100).ToString("0.####", CultureInfo.InvariantCulture) + "%";

        static double[] AutoPtgSizes(double?[] ptgSizes, double[] minPtg, double[] maxPtg)
        {
            int n = ptgSizes.Length;
            double currentTotal = 0;
            var undefined = new List<int>();
            for (int i = 0; i < n; i++)
            {
                if (ptgSizes[i].HasValue) currentTotal += ptgSizes[i]!.Value;
                else undefined.Add(i);
            }
            double rest = 1 - currentTotal;
            int undefCount = undefined.Count;
            if (n > 0 && undefCount == 0 && Math.Abs(currentTotal - 1) > 1e-9)
            {
                if (Math.Abs(currentTotal) < 1e-9)
                {
                    double avg = 1.0 / n;
                    var r0 = new double[n];
                    for (int i = 0; i < n; i++) r0[i] = avg;
                    return r0;
                }
                double scale = 1 / currentTotal;
                var scaled = new double[n];
                for (int i = 0; i < n; i++) scaled[i] = ptgSizes[i]!.Value * scale;
                return FitPtgSizes(scaled, minPtg, maxPtg);
            }
            if (rest < 0)
            {
                double scale = 1 / currentTotal;
                var r1 = new double[n];
                for (int i = 0; i < n; i++) r1[i] = ptgSizes[i].HasValue ? ptgSizes[i]!.Value * scale : 0;
                return r1;
            }
            if (undefCount == 0)
            {
                var r2 = new double[n];
                for (int i = 0; i < n; i++) r2[i] = ptgSizes[i]!.Value;
                return r2;
            }
            double sumMin = 0, sumMax = 0, limitMin = 0, limitMax = 1;
            for (int k = 0; k < undefCount; k++)
            {
                int idx = undefined[k];
                double min = minPtg[idx] > 0 ? minPtg[idx] : 0;
                double max = maxPtg[idx] > 0 ? maxPtg[idx] : 1;
                sumMin += min; sumMax += max;
                if (min > limitMin) limitMin = min;
                if (max < limitMax) limitMax = max;
            }
            if (sumMin > 1 && sumMax < 1)
            {
                double avg = 1.0 / undefCount;
                var r3 = new double[n];
                for (int i = 0; i < n; i++) r3[i] = ptgSizes[i].HasValue ? ptgSizes[i]!.Value : avg;
                return r3;
            }
            double restAvg = rest / undefCount;
            if (limitMin <= restAvg && restAvg <= limitMax)
            {
                var r4 = new double[n];
                for (int i = 0; i < n; i++) r4[i] = ptgSizes[i].HasValue ? ptgSizes[i]!.Value : restAvg;
                return r4;
            }
            var result = new double[n];
            for (int i = 0; i < n; i++) result[i] = ptgSizes[i].HasValue ? ptgSizes[i]!.Value : 0;
            double remain = rest - sumMin;
            for (int k = 0; k < undefCount; k++)
            {
                int idx = undefined[k];
                double min = minPtg[idx] > 0 ? minPtg[idx] : 0;
                double max = maxPtg[idx] > 0 ? maxPtg[idx] : 1;
                result[idx] = min;
                double canAdd = max - min;
                double add = canAdd < remain ? canAdd : remain;
                if (add < 0) add = 0;
                result[idx] += add;
                remain -= add;
            }
            return result;
        }

        static double[] FitPtgSizes(double[] sizes, double[] minSizes, double[] maxSizes)
        {
            int n = sizes.Length;
            var mergedMin = new double[n];
            var mergedMax = new double[n];
            bool invalid = false;
            double totalMin = 0, totalMax = 0;
            for (int i = 0; i < n; i++)
            {
                mergedMin[i] = sizes[i] == 0 ? 0 : minSizes[i];
                mergedMax[i] = sizes[i] == 0 ? 0 : maxSizes[i];
                if (mergedMin[i] > mergedMax[i]) invalid = true;
                totalMin += mergedMin[i];
                totalMax += mergedMax[i];
            }
            if (invalid || totalMin > 1 || totalMax < 1) return sizes;
            var result = new double[n];
            double total = 0;
            for (int i = 0; i < n; i++)
            {
                double v = sizes[i];
                if (v < mergedMin[i]) v = mergedMin[i];
                if (v > mergedMax[i]) v = mergedMax[i];
                result[i] = v;
                total += v;
            }
            if (Math.Abs(total - 1) < 1e-9) return result;
            bool grow = total < 1;
            double totalSpace = 0;
            var spaces = new double[n];
            for (int i = 0; i < n; i++)
            {
                double s = grow ? mergedMax[i] - result[i] : result[i] - mergedMin[i];
                if (s < 0) s = 0;
                spaces[i] = s;
                totalSpace += s;
            }
            if (totalSpace <= 0) return result;
            double rest = 1 - total;
            for (int i = 0; i < n; i++) result[i] += rest * (spaces[i] / totalSpace);
            return result;
        }

        static int[] RoundSizes(double[] px, int available)
        {
            int n = px.Length;
            var result = new int[n];
            double cum = 0;
            int prev = 0;
            for (int i = 0; i < n; i++)
            {
                cum += px[i];
                int c = (int)Math.Round(cum);
                if (c < prev) c = prev;
                if (c > available) c = available;
                result[i] = c - prev;
                prev = c;
            }
            if (n > 0)
            {
                int sum = 0;
                for (int i = 0; i < n; i++) sum += result[i];
                int diff = available - sum;
                if (diff != 0)
                {
                    for (int i = n - 1; i >= 0; i--)
                    {
                        if (result[i] > 0 || i == 0)
                        {
                            result[i] = Math.Max(0, result[i] + diff);
                            break;
                        }
                    }
                }
            }
            return result;
        }

        void SetInnerSizesFromPx(int[] px)
        {
            double total = 0;
            for (int i = 0; i < px.Length; i++) total += px[i];
            if (total <= 0) return;
            while (innerSizes.Count < panels.Count) innerSizes.Add(null);
            for (int i = 0; i < px.Length && i < innerSizes.Count; i++)
                innerSizes[i] = FormatPercent(px[i] / total);
        }

        double GetLimitPx(string? text, double defaultPx, double available)
        {
            if (string.IsNullOrEmpty(text)) return defaultPx;
            if (TryParseSize(text, available, out double ptg)) return ptg * available;
            return defaultPx;
        }

        #endregion

        #region 面板变更

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            var ctrl = e.Control;
            if (ctrl == null) return;
            if (ctrl is SplitterPanel sp)
            {
                if (sp.Dock != DockStyle.None) sp.Dock = DockStyle.None;
                if (!panels.Contains(sp))
                {
                    panels.Add(sp);
                    innerSizes.Add(sp.DefaultSize);
                    collapsedCache = null;
                    if (!inLayout && !isDisposing) UpdateLayout();
                    InvalidateAll();
                }
            }
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);
            if (isDisposing) return;
            if (e.Control is SplitterPanel sp)
            {
                int idx = panels.IndexOf(sp);
                if (idx >= 0)
                {
                    panels.RemoveAt(idx);
                    if (idx < innerSizes.Count) innerSizes.RemoveAt(idx);
                    collapsedCache = null;
                    if (!inLayout) UpdateLayout();
                    InvalidateAll();
                }
            }
        }

        internal void OnPanelDefaultSizeChanged(SplitterPanel panel)
        {
            int idx = panels.IndexOf(panel);
            if (idx >= 0 && idx < innerSizes.Count) innerSizes[idx] = panel.DefaultSize;
            UpdateLayout();
            InvalidateAll();
        }

        internal void OnPanelChanged(bool layout)
        {
            if (layout) UpdateLayout();
            InvalidateAll();
        }

        internal void OnPanelCollapsedChanged(SplitterPanel panel)
        {
            int idx = panels.IndexOf(panel);
            if (idx < 0) return;
            if (!isDisposing && !dragging && !animating && panels.Count >= 2)
            {
                bool actual = currentPx.Length == panels.Count ? currentPx[idx] == 0 : panel.collapsed;
                if (panel.collapsed != actual)
                {
                    SetPanelCollapsedCore(idx);
                    return;
                }
            }
            UpdateLayout();
            InvalidateAll();
        }

        #endregion

        #region 折叠按钮

        void DisposeButtons()
        {
            startButton?.IClose(true);
            startButton = null;
            endButton?.IClose(true);
            endButton = null;
        }

        void HideButton(ref SplitterCollapseButton? btn)
        {
            btn?.IClose();
            btn = null;
        }

        void HideButtons()
        {
            HideButton(ref startButton);
            HideButton(ref endButton);
        }

        void InvalidateButtons()
        {
            if (startButton != null && startButton.Visible) startButton.Print();
            if (endButton != null && endButton.Visible) endButton.Print();
        }

        void UpdateButtons()
        {
            if (DesignMode || isDisposing || dragging || animating || !useMessageFilter || hoverBar < 0 || hoverBar >= barInfos.Length || hoverBar >= barRects.Length)
            {
                HideButtons();
                return;
            }
            var info = barInfos[hoverBar];
            int bw, bh;
            if (vertical)
            {
                bw = Scale(collapseButtonSize.Width);
                bh = Scale(collapseButtonSize.Height);
            }
            else
            {
                bw = Scale(collapseButtonSize.Height);
                bh = Scale(collapseButtonSize.Width);
            }
            var bar = barRects[hoverBar];
            int cx = bar.X + bar.Width / 2, cy = bar.Y + bar.Height / 2;
            int gap = Scale(collapseButtonGap);
            if (info.StartCollapsible && info.ShowStartIcon != SplitterIconMode.Hidden)
            {
                Rectangle r = vertical ? new Rectangle(cx - bw / 2, bar.Y - gap - bh, bw, bh) : new Rectangle(bar.X - gap - bw, cy - bh / 2, bw, bh);
                ShowButton(ref startButton, hoverBar, true, r);
            }
            else HideButton(ref startButton);
            if (info.EndCollapsible && info.ShowEndIcon != SplitterIconMode.Hidden)
            {
                Rectangle r = vertical ? new Rectangle(cx - bw / 2, bar.Bottom + gap, bw, bh) : new Rectangle(bar.Right + gap, cy - bh / 2, bw, bh);
                ShowButton(ref endButton, hoverBar, false, r);
            }
            else HideButton(ref endButton);
        }

        void ShowButton(ref SplitterCollapseButton? btn, int barIndex, bool isStart, Rectangle rect)
        {
            if (!useMessageFilter || !IsHandleCreated || !Visible)
            {
                HideButton(ref btn);
                return;
            }
            var screenRect = new Rectangle(PointToScreen(rect.Location), rect.Size);
            if (btn == null)
            {
                btn = new SplitterCollapseButton(this, barIndex, isStart, screenRect);
                btn.Show(this);
            }
            else
            {
                btn.SetTarget(barIndex, isStart, screenRect);
                btn.Show(this);
            }
        }

        internal void OnButtonHoverChanged(SplitterCollapseButton btn)
        {
            if (dragging || isDisposing) return;
            RefreshHover();
        }

        SplitterCollapseButton? FindButtonAtScreen(Point screen)
        {
            if (IsInButtonZone(startButton, screen)) return startButton;
            if (IsInButtonZone(endButton, screen)) return endButton;
            return null;
        }

        bool IsInButtonZone(SplitterCollapseButton? btn, Point screen)
        {
            if (btn == null || !btn.Visible) return false;
            var rect = btn.TargetRect;
            if (rect.Contains(screen)) return true;
            // 按钮与分割线之间存在 CollapseButtonGap 的间距，将按钮命中区域向分割线方向延伸，
            // 避免鼠标从分割线移向按钮经过间距时丢失悬浮状态导致按钮关闭
            int gap = Scale(collapseButtonGap);
            if (gap <= 0) return false;
            if (vertical)
            {
                if (btn.IsStart) rect.Height += gap;
                else { rect.Y -= gap; rect.Height += gap; }
            }
            else
            {
                if (btn.IsStart) rect.Width += gap;
                else { rect.X -= gap; rect.Width += gap; }
            }
            return rect.Contains(screen);
        }

        SplitterCollapseButton? FindButtonAtClient(Point pt)
        {
            if (!IsHandleCreated) return null;
            return FindButtonAtScreen(PointToScreen(pt));
        }

        internal void PerformCollapse(int barIndex, bool start)
        {
            if (dragging || isDisposing) return;
            if (barIndex < 0 || barIndex >= panels.Count - 1) return;
            // 动画中逻辑状态（innerSizes）已经是上一帧动画的目标，直接以目标作为基准计算；
            // 视觉上则从当前中间帧继续，支持打断衔接。
            int[] basePx;
            if (animating && collapseToPx != null && collapseToPx.Length == panels.Count) basePx = collapseToPx;
            else
            {
                if (currentPx.Length != panels.Count) UpdateLayout();
                if (currentPx.Length != panels.Count) return;
                basePx = currentPx;
            }
            hoverBar = -1;
            inlinePressed = false;
            inlinePressBar = -1;
            HideButtons();
            var sizes = new double[panels.Count];
            for (int i = 0; i < panels.Count; i++) sizes[i] = basePx[i];
            int currentIndex = start ? barIndex : barIndex + 1;
            int targetIndex = start ? barIndex + 1 : barIndex;
            double currentSize = sizes[currentIndex], targetSize = sizes[targetIndex];
            int available = currentAvailable;
            if (collapsedCache == null || collapsedCache.Length != panels.Count - 1)
                collapsedCache = new double[Math.Max(0, panels.Count - 1)];
            if (currentSize != 0 && targetSize != 0)
            {
                sizes[currentIndex] = 0;
                sizes[targetIndex] += currentSize;
                collapsedCache[barIndex] = currentSize;
            }
            else
            {
                double totalSize = currentSize + targetSize;
                double curMin = GetLimitPx(panels[currentIndex].MinSize, 0, available);
                double curMax = GetLimitPx(panels[currentIndex].MaxSize, available, available);
                double tarMin = GetLimitPx(panels[targetIndex].MinSize, 0, available);
                double tarMax = GetLimitPx(panels[targetIndex].MaxSize, available, available);
                bool currentCollapsed = currentSize <= 0;
                double colMin, colMax, expMin, expMax, want = currentCollapsed ? collapsedCache[barIndex] : 0;

                if (currentCollapsed)
                {
                    colMin = curMin;
                    colMax = curMax;
                    expMin = tarMin;
                    expMax = tarMax;
                    want = collapsedCache[barIndex];
                }
                else
                {
                    colMin = tarMin;
                    colMax = tarMax;
                    expMin = curMin;
                    expMax = curMax;
                    want = 0;
                }
                if (want <= 0 || want < colMin || want > colMax || totalSize - want < expMin || totalSize - want > expMax)
                    want = totalSize / 2;
                if (want < colMin) want = colMin;
                if (want > colMax) want = colMax;
                if (totalSize - want < expMin) want = totalSize - expMin;
                if (totalSize - want > expMax) want = totalSize - expMax;
                if (want < 0) want = 0;
                if (want > totalSize) want = totalSize;
                if (currentCollapsed)
                {
                    sizes[currentIndex] = want;
                    sizes[targetIndex] = totalSize - want;
                }
                else
                {
                    sizes[targetIndex] = want;
                    sizes[currentIndex] = totalSize - want;
                }
            }
            int[] px = RoundSizes(sizes, available);
            if (OnResizing(px, barIndex))
            {
                RefreshHover();
                return;
            }
            for (int i = 0; i < panels.Count; i++) panels[i].SetCollapsedSilent(px[i] == 0);
            bool animate = collapseMotion && Config.Animation && IsHandleCreated && currentPx.Length == panels.Count;
            int[]? fromPx = animate ? (int[])currentPx.Clone() : null;
            SetInnerSizesFromPx(px);
            if (animate) StartCollapseAnimation(fromPx!, px);
            var collapsed = new bool[panels.Count];
            for (int i = 0; i < panels.Count; i++) collapsed[i] = px[i] == 0;
            OnResizeEnded(px, barIndex);
            OnCollapseChanged(collapsed, px);
            if (!animate)
            {
                UpdateLayout();
                InvalidateAll();
            }
        }

        void StartCollapseAnimation(int[] fromPx, int[] toPx)
        {
            bool reuseCache = useCache && animating && collapseBitmaps != null && collapseBitmaps.Length == panels.Count;
            CancelCollapseAnimation(false);
            collapseFromPx = fromPx;
            collapseToPx = toPx;
            collapseAnimPx = new double[fromPx.Length];
            for (int i = 0; i < fromPx.Length; i++) collapseAnimPx[i] = fromPx[i];
            animating = true;
            if (!reuseCache)
            {
                ClearCollapseCache(true);
                if (useCache) CaptureCollapseCache(toPx);
            }
            int gen = collapseGen;
            int interval = 10, totalFrames = Animation.TotalFrames(interval, 200);
            collapseAnim = new AnimationTask(new AnimationFixed2Config((i, val) => CollapseAnimFrame(gen, i, val, totalFrames), interval, totalFrames, null, true));
        }

        void CaptureCollapseCache(int[] toPx)
        {
            int count = panels.Count;
            if (count == 0) return;
            var bitmaps = new Bitmap?[count];
            var wasVisible = new bool[count];
            Rectangle[]? toRects = null;
            for (int i = 0; i < count; i++)
            {
                var p = panels[i];
                wasVisible[i] = p.Visible;
                if (p.Width > 0 && p.Height > 0)
                {
                    bitmaps[i] = p.CaptureControl();
                    continue;
                }
                // 从折叠状态展开时面板当前尺寸为 0 无法截图，临时按目标矩形布局截图后还原
                if (toPx.Length != count || toPx[i] <= 0) continue;
                if (toRects == null)
                {
                    var pxd = new double[count];
                    for (int j = 0; j < count; j++) pxd[j] = toPx[j];
                    toRects = GetPanelRects(pxd);
                }
                var target = toRects[i];
                if (target.Width <= 0 || target.Height <= 0) continue;
                var old = p.Bounds;
                try
                {
                    p.Bounds = target;
                    p.PerformLayout();
                    bitmaps[i] = p.CaptureControl();
                }
                finally
                {
                    p.Bounds = old;
                    p.PerformLayout();
                }
            }
            collapseBitmaps = bitmaps;
            collapseWasVisible = wasVisible;
            for (int i = 0; i < count; i++) panels[i].Visible = false;
        }

        void ClearCollapseCache(bool restoreVisibility)
        {
            var bitmaps = collapseBitmaps;
            collapseBitmaps = null;
            var wasVisible = collapseWasVisible;
            collapseWasVisible = null;
            if (bitmaps != null)
            {
                for (int i = 0; i < bitmaps.Length; i++)
                {
                    bitmaps[i]?.Dispose();
                    bitmaps[i] = null;
                }
            }
            if (restoreVisibility && wasVisible != null)
            {
                for (int i = 0; i < panels.Count && i < wasVisible.Length; i++)
                {
                    if (panels[i].Visible != wasVisible[i]) panels[i].Visible = wasVisible[i];
                }
            }
        }

        void CollapseAnimFrame(int gen, int frame, float val, int totalFrames)
        {
            if (gen != collapseGen || isDisposing) return;
            if (InvokeRequired)
            {
                try { Invoke(() => ApplyCollapseFrame(gen, frame, val, totalFrames)); }
                catch { }
                return;
            }
            ApplyCollapseFrame(gen, frame, val, totalFrames);
        }

        void ApplyCollapseFrame(int gen, int frame, float val, int totalFrames)
        {
            if (gen != collapseGen || isDisposing || !animating || collapseFromPx == null || collapseToPx == null) return;
            bool last = frame >= totalFrames;
            var from = collapseFromPx;
            var to = collapseToPx;
            double[] pxd = new double[to.Length];
            int[] px = new int[to.Length];
            if (last)
            {
                for (int i = 0; i < to.Length; i++)
                {
                    pxd[i] = to[i];
                    px[i] = to[i];
                }
            }
            else
            {
                for (int i = 0; i < to.Length; i++)
                {
                    double v = from[i] + (to[i] - from[i]) * val;
                    pxd[i] = v;
                    px[i] = (int)Math.Round(v);
                }
            }
            collapseAnimPx = pxd;
            currentPx = px;
            if (collapseBitmaps != null)
            {
                // 缓存位图模式：不修改面板 Bounds，只记录插值尺寸用于重绘位图和分割条
                barRects = GetBarRects(pxd);
                if (last) FinishCollapseAnimation(px, true);
                else
                {
                    UpdateButtons();
                    Invalidate();
                }
                return;
            }
            LayoutPanels(px);
            if (last) FinishCollapseAnimation(px, false);
            else
            {
                UpdateButtons();
                Invalidate();
            }
        }

        void FinishCollapseAnimation(int[] finalPx, bool hadCache)
        {
            animating = false;
            collapseFromPx = null;
            collapseToPx = null;
            collapseAnimPx = null;
            collapseAnim = null;
            currentPx = finalPx;
            if (hadCache)
            {
                // 面板仍处于隐藏状态时完成最终布局，再恢复显示，避免先显示旧尺寸面板再重排导致的闪烁
                inLayout = true;
                try
                {
                    LayoutCore();
                    ClearCollapseCache(true);
                }
                finally { inLayout = false; }
                for (int i = 0; i < panels.Count; i++) ForceChildLayout(panels[i]);
            }
            else UpdateLayout();
            InvalidateAll();
        }

        void CancelCollapseAnimation(bool clearCache = true)
        {
            collapseGen++;
            var task = collapseAnim;
            collapseAnim = null;
            animating = false;
            collapseFromPx = null;
            collapseToPx = null;
            collapseAnimPx = null;
            task?.Dispose();
            if (clearCache) ClearCollapseCache(true);
        }

        void StopCollapseAnimation(bool commit)
        {
            if (!animating) return;
            var to = collapseToPx;
            bool hadCache = collapseBitmaps != null;
            CancelCollapseAnimation(false);
            if (commit && to != null) SetInnerSizesFromPx(to);
            if (hadCache)
            {
                inLayout = true;
                try
                {
                    LayoutCore();
                    ClearCollapseCache(true);
                }
                finally { inLayout = false; }
                for (int i = 0; i < panels.Count; i++) ForceChildLayout(panels[i]);
            }
            else UpdateLayout();
            InvalidateAll();
        }

        #endregion

        #region 消息过滤

        bool filterAdded = false;

        void UpdateMessageFilter()
        {
            bool need = useMessageFilter && !isDisposing && IsHandleCreated && !DesignMode;
            if (need)
            {
                if (!filterAdded)
                {
                    Application.AddMessageFilter(this);
                    filterAdded = true;
                }
            }
            else if (filterAdded)
            {
                Application.RemoveMessageFilter(this);
                filterAdded = false;
            }
        }

        public bool PreFilterMessage(ref System.Windows.Forms.Message m)
        {
            if (isDisposing || !useMessageFilter || dragging || !IsHandleCreated || !Visible || !Enabled) return false;
            switch (m.Msg)
            {
                case 0x0200: // WM_MOUSEMOVE
                case 0x0201: // WM_LBUTTONDOWN
                case 0x0202: // WM_LBUTTONUP
                case 0x0203: // WM_LBUTTONDBLCLK
                case 0x02A3: // WM_MOUSELEAVE
                    break;
                default: return false;
            }
            var hwnd = m.HWnd;
            Control? ctrl = hwnd == Handle ? this : Control.FromHandle(hwnd);
            bool own = false;
            if (ctrl != null)
            {
                var parent = ctrl;
                while (parent != null)
                {
                    if (parent == this) { own = true; break; }
                    parent = parent.Parent;
                }
            }
            if (!own)
            {
                if (m.Msg == 0x0202 && inlinePressed)
                {
                    inlinePressed = false;
                    inlinePressBar = -1;
                }
                if (hoverBar >= 0) RefreshHover();
                return false;
            }
            int msg = m.Msg;
            if (ctrl == this)
            {
                if (msg == 0x02A3 && hoverBar >= 0) RefreshHover();
                return false;
            }
            if (msg == 0x02A3)
            {
                if (hoverBar >= 0) RefreshHover();
                return false;
            }
            Point pt = TranslatePoint(ctrl!, m.LParam);
            int hit = HitBar(pt);
            int inlineHit = HitInlineHandle(pt);
            if (msg == 0x0201)
            {
                if (inlineHit >= 0)
                {
                    hoverBar = inlineHit;
                    inlinePressed = true;
                    inlinePressBar = inlineHit;
                    Invalidate();
                    return true;
                }
                if (hit >= 0 && hit < barInfos.Length && barInfos[hit].Resizable)
                {
                    hoverBar = hit;
                    StartDrag(hit, pt);
                    return true;
                }
                return false;
            }
            if (msg == 0x0203)
            {
                if (inlineHit >= 0) return true;
                if (hit >= 0)
                {
                    OnDraggerDoubleClick(hit);
                    return true;
                }
                return false;
            }
            if (msg == 0x0202)
            {
                if (inlinePressed)
                {
                    bool toggle = inlineHit == inlinePressBar;
                    int bar = inlinePressBar;
                    inlinePressed = false;
                    inlinePressBar = -1;
                    if (toggle) ToggleInlineCollapse(bar);
                    Invalidate();
                    return true;
                }
                return false;
            }
            // WM_MOUSEMOVE：在子控件上补齐 TriggerSize 触发区域的悬浮/光标
            int hover = inlineHit >= 0 ? inlineHit : (hit >= 0 ? hit : FindButtonAtClient(pt)?.BarIndex ?? -1);
            bool changed = false;
            if (hover != hoverBar)
            {
                hoverBar = hover;
                UpdateButtons();
                Invalidate();
                changed = true;
            }
            if (inlineHit >= 0)
            {
                SetCursor(CursorType.Hand);
                Cursor.Current = Cursors.Hand;
            }
            else if (hit >= 0 && hit < barInfos.Length && barInfos[hit].Resizable)
            {
                SetCursor(vertical ? CursorType.HSplit : CursorType.VSplit);
                Cursor.Current = vertical ? Cursors.HSplit : Cursors.VSplit;
            }
            else if (changed) SetCursor(CursorType.Default);
            return false;
        }

        Point TranslatePoint(Control ctrl, IntPtr lParam)
        {
            int lp = unchecked((int)(long)lParam);
            var pt = new Point((short)(lp & 0xFFFF), (short)((lp >> 16) & 0xFFFF));
            return PointToClient(ctrl.PointToScreen(pt));
        }

        #endregion

        #region 拖拽

        bool dragging = false;
        int dragBarIndex = -1, dragMergedIndex = -1;
        bool dragConfirmed = false;
        Point dragStartPoint;
        double[]? dragCacheSizes, dragSizes;
        Bitmap?[]? dragBitmaps;
        Rectangle[]? dragRects;
        bool[]? dragWasVisible;
        int[]? lastEventPx, dragStartPx;

        void StartDrag(int barIndex, Point pt)
        {
            if (animating) StopCollapseAnimation(true);
            int[] startSizes = currentPx.Length == panels.Count ? (int[])currentPx.Clone() : GetSizes();
            if (OnResizeStarted(startSizes, barIndex)) return;
            dragging = true;
            dragBarIndex = barIndex;
            dragMergedIndex = barIndex;
            dragConfirmed = false;
            dragStartPoint = pt;
            lastEventPx = null;
            dragStartPx = (int[])startSizes.Clone();
            dragCacheSizes = new double[panels.Count];
            for (int i = 0; i < panels.Count; i++) dragCacheSizes[i] = i < currentPx.Length ? currentPx[i] : 0;
            dragSizes = (double[])dragCacheSizes.Clone();
            hoverBar = -1;
            HideButtons();
            if (useCache || lazy)
            {
                int count = panels.Count;
                dragBitmaps = new Bitmap?[count];
                dragRects = new Rectangle[count];
                dragWasVisible = new bool[count];
                for (int i = 0; i < count; i++)
                {
                    var p = panels[i];
                    dragWasVisible[i] = p.Visible;
                    dragRects[i] = p.Bounds;
                    dragBitmaps[i] = p.CaptureControl();
                }
                for (int i = 0; i < count; i++) panels[i].Visible = false;
            }
            SetCursor(vertical ? CursorType.HSplit : CursorType.VSplit);
            Capture = true;
            Invalidate();
        }

        void DragMove(Point pt)
        {
            if (!dragging || dragCacheSizes == null || dragSizes == null) return;
            int offset = vertical ? pt.Y - dragStartPoint.Y : pt.X - dragStartPoint.X;
            if (!dragConfirmed && offset != 0)
            {
                if (offset > 0)
                {
                    dragMergedIndex = dragBarIndex;
                    dragConfirmed = true;
                }
                else
                {
                    for (int i = dragBarIndex; i >= 0; i--)
                    {
                        if (dragCacheSizes[i] > 0 && i < barInfos.Length && barInfos[i].Resizable)
                        {
                            dragMergedIndex = i;
                            dragConfirmed = true;
                            break;
                        }
                    }
                }
            }
            int merged = dragMergedIndex;
            int next = merged + 1;
            if (merged < 0 || next >= panels.Count) return;
            var num = (double[])dragCacheSizes.Clone();
            double available = currentAvailable;
            double startMin = GetLimitPx(panels[merged].MinSize, 0, available);
            double endMin = GetLimitPx(panels[next].MinSize, 0, available);
            double startMax = GetLimitPx(panels[merged].MaxSize, available, available);
            double endMax = GetLimitPx(panels[next].MaxSize, available, available);
            double mo = offset;
            if (num[merged] + mo < startMin) mo = startMin - num[merged];
            if (num[next] - mo < endMin) mo = num[next] - endMin;
            if (num[merged] + mo > startMax) mo = startMax - num[merged];
            if (num[next] - mo > endMax) mo = num[next] - endMax;
            num[merged] += mo;
            num[next] -= mo;
            if (num[merged] < 0) num[merged] = 0;
            if (num[next] < 0) num[next] = 0;
            int[] eventPx = RoundSizes(num, currentAvailable);
            if (!IsSamePx(lastEventPx, eventPx))
            {
                bool cancel = false;
                if (!lazy) cancel = OnResizing(eventPx, merged);
                if (OnSplitterMoving(pt, eventPx, merged)) cancel = true;
                if (cancel) return;
                lastEventPx = (int[])eventPx.Clone();
            }
            dragSizes = num;
            if (!lazy)
            {
                if (useCache)
                {
                    Invalidate();
                }
                else
                {
                    currentPx = eventPx;
                    LayoutPanels(eventPx);
                    Invalidate();
                }
            }
            else Invalidate();
        }

        static bool IsSamePx(int[]? a, int[] b)
        {
            if (a == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }

        void EndDrag(Point pt)
        {
            if (!dragging) return;
            DragMove(pt);
            int barIndex = dragMergedIndex >= 0 ? dragMergedIndex : dragBarIndex;
            int[] finalPx = dragSizes != null ? RoundSizes(dragSizes, currentAvailable) : (int[])currentPx.Clone();
            if (lazy)
            {
                if (OnResizing(finalPx, barIndex) && dragStartPx != null && dragStartPx.Length == panels.Count) finalPx = (int[])dragStartPx.Clone();
            }
            var bitmaps = dragBitmaps;
            var wasVisible = dragWasVisible;
            dragBitmaps = null;
            dragRects = null;
            dragWasVisible = null;
            dragCacheSizes = null;
            dragSizes = null;
            dragStartPx = null;
            dragging = false;
            dragBarIndex = -1;
            dragMergedIndex = -1;
            lastEventPx = null;
            Capture = false;
            for (int i = 0; i < panels.Count && i < finalPx.Length; i++) panels[i].SetCollapsedSilent(finalPx[i] == 0);
            SetInnerSizesFromPx(finalPx);
            // 面板仍处于隐藏状态时先完成新布局（更新 Bounds），再恢复显示，
            // 避免先显示旧尺寸面板再重排导致的闪烁
            inLayout = true;
            try
            {
                LayoutCore();
                if (bitmaps != null)
                {
                    for (int i = 0; i < bitmaps.Length; i++)
                    {
                        bitmaps[i]?.Dispose();
                        bitmaps[i] = null;
                    }
                }
                SuspendLayout();
                try
                {
                    if (wasVisible != null)
                    {
                        for (int i = 0; i < panels.Count && i < wasVisible.Length; i++)
                        {
                            if (panels[i].Visible != wasVisible[i]) panels[i].Visible = wasVisible[i];
                        }
                    }
                }
                finally { ResumeLayout(false); }
            }
            finally { inLayout = false; }
            // 拖拽期间面板被隐藏，AntdUI 布局容器（如 GridPanel）依赖子控件 Visible 时不会更新内部布局，
            // 恢复显示后递归强制执行一次布局，确保内部控件同步到最终尺寸
            if (bitmaps != null)
            {
                for (int i = 0; i < panels.Count; i++) ForceChildLayout(panels[i]);
            }
            OnResizeEnded(finalPx, barIndex);
            OnSplitterMoved(pt, finalPx, barIndex);
            RefreshHover();
            InvalidateAll();
        }

        static void ForceChildLayout(Control parent)
        {
            if (!parent.HasChildren) return;
            parent.PerformLayout();
            foreach (Control child in parent.Controls)
            {
                if (child.HasChildren) ForceChildLayout(child);
            }
        }

        void RefreshHover()
        {
            if (dragging) return;
            Point screen = Control.MousePosition;
            Point client = PointToClient(screen);
            int inlineHit = HitInlineHandle(client);
            int bar = inlineHit >= 0 ? inlineHit : HitBar(client);
            if (bar < 0)
            {
                var b = FindButtonAtScreen(screen);
                if (b != null) bar = b.BarIndex;
            }
            if (hoverBar != bar)
            {
                hoverBar = bar;
                UpdateButtons();
                Invalidate();
            }
            if (inlineHit >= 0) SetCursor(CursorType.Hand);
            else if (bar < 0) SetCursor(CursorType.Default);
        }

        int HitBar(Point pt)
        {
            for (int i = 0; i < barRects.Length; i++)
            {
                if (GetHitRect(barRects[i]).Contains(pt)) return i;
            }
            return -1;
        }

        Rectangle GetHitRect(Rectangle r)
        {
            if (layoutHitPad <= 0) return r;
            if (vertical) return new Rectangle(r.X, r.Y - layoutHitPad, r.Width, r.Height + layoutHitPad * 2);
            return new Rectangle(r.X - layoutHitPad, r.Y, r.Width + layoutHitPad * 2, r.Height);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (DesignMode) return;
            if (dragging)
            {
                DragMove(e.Location);
                return;
            }
            int inlineHit = HitInlineHandle(e.Location);
            int hit = HitBar(e.Location);
            int hover = inlineHit >= 0 ? inlineHit : (hit >= 0 ? hit : FindButtonAtClient(e.Location)?.BarIndex ?? -1);
            if (hover != hoverBar)
            {
                hoverBar = hover;
                UpdateButtons();
                Invalidate();
            }
            if (inlineHit >= 0)
            {
                SetCursor(CursorType.Hand);
            }
            else if (hit >= 0 && hit < barInfos.Length)
            {
                if (barInfos[hit].Resizable)
                    SetCursor(vertical ? CursorType.HSplit : CursorType.VSplit);
                else SetCursor(CursorType.Default);
            }
            else SetCursor(CursorType.Default);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (DesignMode) return;
            if (!dragging)
            {
                inlinePressed = false;
                inlinePressBar = -1;
                RefreshHover();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (DesignMode) return;
            if (e.Button != MouseButtons.Left || e.Clicks > 1 || dragging) return;
            int inlineHit = HitInlineHandle(e.Location);
            if (inlineHit >= 0)
            {
                hoverBar = inlineHit;
                inlinePressed = true;
                inlinePressBar = inlineHit;
                Invalidate();
                return;
            }
            int hit = HitBar(e.Location);
            if (hit < 0 || hit >= barInfos.Length) return;
            if (!barInfos[hit].Resizable) return;
            StartDrag(hit, e.Location);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (DesignMode) return;
            if (e.Button == MouseButtons.Left && inlinePressed)
            {
                bool toggle = HitInlineHandle(e.Location) == inlinePressBar;
                int bar = inlinePressBar;
                inlinePressed = false;
                inlinePressBar = -1;
                if (toggle) ToggleInlineCollapse(bar);
                Invalidate();
                return;
            }
            if (dragging && e.Button == MouseButtons.Left) EndDrag(e.Location);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (DesignMode) return;
            if (e.Button != MouseButtons.Left) return;
            if (HitInlineHandle(e.Location) >= 0) return;
            int hit = HitBar(e.Location);
            if (hit >= 0) OnDraggerDoubleClick(hit);
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (dragging && !Capture) EndDrag(PointToClient(Control.MousePosition));
        }

        #endregion

        #region 渲染

        protected override void OnDraw(DrawEventArgs e)
        {
            var g = e.Canvas;
            if (animating && collapseBitmaps != null && collapseAnimPx != null)
            {
                var rects = GetPanelRects(collapseAnimPx);
                for (int i = 0; i < collapseBitmaps.Length && i < rects.Length; i++)
                {
                    var bmp = collapseBitmaps[i];
                    var r = rects[i];
                    if (bmp != null && r.Width > 0 && r.Height > 0) g.Image(bmp, r, 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, StretchAttr);
                }
                PaintBars(g, barRects);
            }
            else if (dragging && (useCache || lazy))
            {
                if (dragBitmaps != null)
                {
                    if (lazy)
                    {
                        for (int i = 0; i < dragBitmaps.Length; i++)
                        {
                            var bmp = dragBitmaps[i];
                            if (bmp != null && dragRects != null && i < dragRects.Length) g.Image(bmp, dragRects[i], 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, StretchAttr);
                        }
                        PaintBars(g, barRects);
                        PaintBarPreview(g);
                    }
                    else if (dragSizes != null)
                    {
                        var rects = GetPanelRects(dragSizes);
                        for (int i = 0; i < dragBitmaps.Length && i < rects.Length; i++)
                        {
                            var bmp = dragBitmaps[i];
                            if (bmp != null) g.Image(bmp, rects[i], 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, StretchAttr);
                        }
                        PaintBars(g, GetBarRects(dragSizes));
                    }
                }
                else if (lazy)
                {
                    PaintBars(g, barRects);
                    PaintBarPreview(g);
                }
                else PaintBars(g, barRects);
            }
            else PaintBars(g, barRects);
            base.OnDraw(e);
        }

        static readonly ImageAttributes StretchAttr = CreateStretchAttr();
        static ImageAttributes CreateStretchAttr()
        {
            var ia = new ImageAttributes();
            ia.SetWrapMode(WrapMode.TileFlipXY);   // 边界采样不使用位图外的"透明"
            return ia;
        }

        void PaintBars(Canvas g, Rectangle[] rects)
        {
            int lineW = Math.Max(1, Scale(barSize)), handleLen = Scale(draggerSize);
            for (int i = 0; i < rects.Length; i++)
            {
                var r = rects[i];
                if (r.Width <= 0 || r.Height <= 0) continue;
                bool resizable = i < barInfos.Length && barInfos[i] != null && barInfos[i].Resizable;
                bool active = dragging && dragMergedIndex == i;
                bool hover = !dragging && hoverBar == i;
                Color lineColor;
                if (active) lineColor = barBackActive ?? Colour.PrimaryBorder.Get(ColorScheme, nameof(Splitter), Name);
                else if (hover) lineColor = barBackHover ?? Colour.FillSecondary.Get(ColorScheme, nameof(Splitter), Name);
                else lineColor = barBack ?? Colour.Split.Get(ColorScheme, nameof(Splitter), Name);
                if (i == inlineBar && !dragging)
                {
                    if (PaintInlineCollapse(g, i, hoverBar == i || (inlinePressed && inlinePressBar == i))) return;
                }
                if (vertical)
                {
                    int y = r.Y + CenterOffset(r.Height, lineW);
                    g.Fill(lineColor, new Rectangle(r.X, y, r.Width, lineW));
                    if (showDragger && resizable)
                    {
                        Color handleColor = active || hover
                            ? (draggerBackHover ?? Colour.Primary.Get(ColorScheme, nameof(Splitter), Name))
                            : (draggerBack ?? Colour.Fill.Get(ColorScheme, nameof(Splitter), Name));
                        int cx = r.X + r.Width / 2;
                        var hr = new Rectangle(cx - handleLen / 2, y, handleLen, lineW);
                        g.Fill(handleColor, hr);
                    }
                }
                else
                {
                    int x = r.X + CenterOffset(r.Width, lineW);
                    g.Fill(lineColor, new Rectangle(x, r.Y, lineW, r.Height));
                    if (showDragger && resizable)
                    {
                        Color handleColor = active || hover
                            ? (draggerBackHover ?? Colour.Primary.Get(ColorScheme, nameof(Splitter), Name))
                            : (draggerBack ?? Colour.Fill.Get(ColorScheme, nameof(Splitter), Name));
                        int cy = r.Y + r.Height / 2;
                        var hr = new Rectangle(x, cy - handleLen / 2, lineW, handleLen);
                        g.Fill(handleColor, hr);
                    }
                }
            }
        }

        bool PaintInlineCollapse(Canvas g, int barIndex, bool hot)
        {
            if (!GetInlineCollapse(barIndex, out _, out bool collapsed)) return false;
            var rect = GetInlineHandleRect(barIndex);
            if (rect.Width <= 0 || rect.Height <= 0) return false;
            int slant = Math.Min(Scale(4), Math.Min(rect.Width, rect.Height) / 2);
            if (slant < 1) slant = 1;
            Point[] pts;
            if (vertical)
            {
                int l = rect.Left, r = rect.Right, t = rect.Top, b = rect.Bottom;
                pts = new Point[] { new Point(l + slant, t), new Point(r - slant, t), new Point(r, b), new Point(l, b) };
            }
            else
            {
                int l = rect.Left, r = rect.Right, t = rect.Top, b = rect.Bottom;
                pts = new Point[] { new Point(l, t), new Point(l, b), new Point(r, b - slant), new Point(r, t + slant) };
            }
            Color back = hot ? (collapseBackHover ?? Colour.Primary.Get(ColorScheme, nameof(Splitter), Name))
                             : (collapseBack ?? Colour.PrimaryBg.Get(ColorScheme, nameof(Splitter), Name));
            g.FillPolygon(back, pts);
            Color fore = hot ? (collapseIconHoverColor ?? Colour.PrimaryColor.Get(ColorScheme, nameof(Splitter), Name))
                             : (collapseIconColor ?? Colour.PrimaryBorder.Get(ColorScheme, nameof(Splitter), Name));
            string svg;
            bool first = collapsePanel == ADCollapsePanel.Panel1;
            if (vertical)
            {
                bool up = first ? !collapsed : collapsed;
                svg = up ? "UpOutlined" : "DownOutlined";
            }
            else
            {
                bool left = first ? !collapsed : collapsed;
                svg = left ? "LeftOutlined" : "RightOutlined";
            }
            int size = Math.Min(rect.Width, rect.Height) - Scale(3);
            if (size < 5) size = Math.Max(4, Math.Min(rect.Width, rect.Height));
            var iconRect = new Rectangle(rect.X + (rect.Width - size) / 2, rect.Y + (rect.Height - size) / 2, size, size);
            g.Svg(svg, iconRect, fore);
            return true;
        }

        static int CenterOffset(int outer, int inner) => (int)Math.Round((outer - inner) / 2.0, MidpointRounding.AwayFromZero);

        void PaintBarPreview(Canvas g)
        {
            if (dragSizes == null || dragMergedIndex < 0 || dragMergedIndex >= panels.Count) return;
            int pos = vertical ? layoutContent.Y : layoutContent.X;
            for (int i = 0; i <= dragMergedIndex && i < panels.Count; i++)
            {
                pos += (int)Math.Round(dragSizes[i]);
                if (i < dragMergedIndex) pos += layoutTrigger;
            }
            pos += layoutTrigger / 2;
            int thick = Math.Max(1, Scale(barSize));
            Color baseColor = previewBack ?? Colour.Primary.Get(ColorScheme, nameof(Splitter), Name);
            Color color = Color.FromArgb(51, baseColor.R, baseColor.G, baseColor.B);
            if (vertical) g.Fill(color, new Rectangle(layoutContent.X, pos - thick / 2, layoutContent.Width, thick));
            else g.Fill(color, new Rectangle(pos - thick / 2, layoutContent.Y, thick, layoutContent.Height));
        }

        void InvalidateAll()
        {
            Invalidate();
            InvalidateButtons();
        }

        #endregion

        #region 释放

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                isDisposing = true;
                UpdateMessageFilter();
                if (dragBitmaps != null)
                {
                    for (int i = 0; i < dragBitmaps.Length; i++)
                    {
                        dragBitmaps[i]?.Dispose();
                        dragBitmaps[i] = null;
                    }
                    dragBitmaps = null;
                }
                DisposeButtons();
                CancelCollapseAnimation(false);
                ClearCollapseCache(false);
            }
            base.Dispose(disposing);
        }

        #endregion
    }

    /// <summary>
    /// Splitter 面板
    /// </summary>
    [Description("Splitter 面板")]
    [ToolboxItem(true)]
    [Designer(typeof(IControlDesigner))]
    public class SplitterPanel : ScrollableControl
    {
        public SplitterPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor, true);
            UpdateStyles();
        }

        internal Splitter? Owner => Parent as Splitter;

        #region 属性

        string? defaultSize;
        /// <summary>
        /// 默认大小，支持像素（如 200）或百分比（如 40%）
        /// </summary>
        [Description("默认大小，支持像素（如 200）或百分比（如 40%）"), Category(nameof(CategoryAttribute.Layout)), DefaultValue(null)]
        public new string? DefaultSize
        {
            get => defaultSize;
            set
            {
                if (defaultSize == value) return;
                defaultSize = value;
                Owner?.OnPanelDefaultSizeChanged(this);
            }
        }

        string? panelSize;
        /// <summary>
        /// 受控面板大小，设置后由外部控制，支持像素或百分比
        /// </summary>
        [Description("受控面板大小，支持像素或百分比"), Category(nameof(CategoryAttribute.Layout)), DefaultValue(null)]
        public string? PanelSize
        {
            get => panelSize;
            set
            {
                if (panelSize == value) return;
                panelSize = value;
                if (collapsed && !string.IsNullOrEmpty(value)) collapsed = false;
                Owner?.OnPanelChanged(true);
            }
        }

        string? minSize;
        /// <summary>
        /// 最小大小，支持像素或百分比
        /// </summary>
        [Description("最小大小，支持像素或百分比"), Category(nameof(CategoryAttribute.Layout)), DefaultValue(null)]
        public string? MinSize
        {
            get => minSize;
            set
            {
                if (minSize == value) return;
                minSize = value;
                Owner?.OnPanelChanged(true);
            }
        }

        string? maxSize;
        /// <summary>
        /// 最大大小，支持像素或百分比
        /// </summary>
        [Description("最大大小，支持像素或百分比"), Category(nameof(CategoryAttribute.Layout)), DefaultValue(null)]
        public string? MaxSize
        {
            get => maxSize;
            set
            {
                if (maxSize == value) return;
                maxSize = value;
                Owner?.OnPanelChanged(true);
            }
        }

        bool resizable = true;
        /// <summary>
        /// 是否允许拖拽伸缩
        /// </summary>
        [Description("是否允许拖拽伸缩"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool Resizable
        {
            get => resizable;
            set
            {
                if (resizable == value) return;
                resizable = value;
                Owner?.OnPanelChanged(true);
            }
        }

        bool collapsible = false;
        /// <summary>
        /// 是否可快速折叠（两侧）
        /// </summary>
        [Description("是否可快速折叠（两侧）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Collapsible
        {
            get => collapsible;
            set
            {
                if (collapsible == value) return;
                collapsible = value;
                Owner?.OnPanelChanged(true);
            }
        }

        internal bool collapsed = false;
        /// <summary>
        /// 是否折叠（设计器可配置默认折叠状态）
        /// </summary>
        [Description("是否折叠（设计器可配置默认折叠状态）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Collapsed
        {
            get => collapsed;
            set
            {
                if (collapsed == value) return;
                collapsed = value;
                Owner?.OnPanelCollapsedChanged(this);
            }
        }

        internal void SetCollapsedSilent(bool value) => collapsed = value;

        SplitterIconMode showCollapsibleIcon = SplitterIconMode.Auto;
        /// <summary>
        /// 折叠图标显示方式（仅在悬浮分割线时显示，Hidden 时始终不显示）
        /// </summary>
        [Description("折叠图标显示方式（仅在悬浮分割线时显示）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(SplitterIconMode.Auto)]
        public SplitterIconMode ShowCollapsibleIcon
        {
            get => showCollapsibleIcon;
            set
            {
                if (showCollapsibleIcon == value) return;
                showCollapsibleIcon = value;
                Owner?.OnPanelChanged(true);
            }
        }

        #region 隐藏

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text => base.Text;

        #endregion

        #endregion
    }

    /// <summary>
    /// Splitter 面板集合
    /// </summary>
    public class SplitterPanelCollection : IEnumerable
    {
        readonly Splitter owner;
        internal SplitterPanelCollection(Splitter owner) { this.owner = owner; }

        public int Count => owner.panels.Count;

        public SplitterPanel this[int index] => owner.panels[index];

        /// <summary>
        /// 新增面板
        /// </summary>
        public SplitterPanel Add()
        {
            var panel = new SplitterPanel();
            owner.Controls.Add(panel);
            return panel;
        }

        /// <summary>
        /// 新增面板
        /// </summary>
        public void Add(SplitterPanel panel) => owner.Controls.Add(panel);

        public void Remove(SplitterPanel panel) => owner.Controls.Remove(panel);

        public void Clear()
        {
            for (int i = owner.panels.Count - 1; i >= 0; i--) owner.Controls.Remove(owner.panels[i]);
        }

        public bool Contains(SplitterPanel panel) => owner.panels.Contains(panel);

        public int IndexOf(SplitterPanel panel) => owner.panels.IndexOf(panel);

        public IEnumerator GetEnumerator() => ((IEnumerable)owner.panels).GetEnumerator();
    }

    internal class SplitterCollapseButton : ILayeredFormOpacity
    {
        readonly Splitter owner;
        bool hover, pressed;

        public int BarIndex { get; private set; }
        public bool IsStart { get; private set; }

        public bool Hover => hover;

        public SplitterCollapseButton(Splitter _owner, int barIndex, bool isStart, Rectangle rect) : base(255)
        {
            owner = _owner;
            BarIndex = barIndex;
            IsStart = isStart;
            SetDpi(_owner);
            SetRect(rect);
            Cursor = Cursors.Hand;
        }

        public override string name => nameof(Splitter);

        /// <summary>
        /// 更新按钮绑定的分割条与屏幕区域
        /// </summary>
        public void SetTarget(int barIndex, bool isStart, Rectangle rect)
        {
            if (BarIndex != barIndex || IsStart != isStart)
            {
                hover = pressed = false;
                BarIndex = barIndex;
                IsStart = isStart;
            }
            SetRect(rect);
        }

        public void HoverReset() => hover = pressed = false;

        int Scale(int value) => (int)Math.Round(value * Dpi);

        public override Bitmap? PrintBit()
        {
            var rect = TargetRectXY;
            if (rect.Width <= 0 || rect.Height <= 0) return null;
            Bitmap bmp = new Bitmap(rect.Width, rect.Height);
            using (var g = Graphics.FromImage(bmp).High(Dpi))
            {
                var r = new RectangleF(0, 0, rect.Width, rect.Height);
                Color back;
                if (pressed) back = owner.CollapseBackHover ?? Colour.PrimaryBgHover.Get(owner.ColorScheme, nameof(Splitter), owner.Name);
                else if (hover) back = owner.CollapseBackHover ?? Colour.PrimaryBg.Get(owner.ColorScheme, nameof(Splitter), owner.Name);
                else back = owner.CollapseBack ?? Colour.FillTertiary.Get(owner.ColorScheme, nameof(Splitter), owner.Name);
                using (var path = r.RoundPath(Scale(2))) g.Fill(back, path);
                Color fore = hover || pressed
                    ? (owner.CollapseIconHoverColor ?? Colour.Text.Get(owner.ColorScheme, nameof(Splitter), owner.Name))
                    : (owner.CollapseIconColor ?? Colour.Text.Get(owner.ColorScheme, nameof(Splitter), owner.Name));
                int size = Math.Min(rect.Width, rect.Height) - Scale(2);
                if (size < 4) size = Math.Max(4, Math.Min(rect.Width, rect.Height) - 1);
                var iconRect = new Rectangle((rect.Width - size) / 2, (rect.Height - size) / 2, size, size);
                string svg = owner.Vertical ? (IsStart ? "UpOutlined" : "DownOutlined") : (IsStart ? "LeftOutlined" : "RightOutlined");
                g.Svg(svg, iconRect, fore);
            }
            return bmp;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (hover) return;
            hover = true;
            owner.OnButtonHoverChanged(this);
            Print();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (!hover) return;
            hover = pressed = false;
            if (Visible)
            {
                owner.OnButtonHoverChanged(this);
                if (Visible) Print();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                pressed = true;
                Print();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            bool click = e.Button == MouseButtons.Left && pressed && TargetRectXY.Contains(e.Location);
            pressed = false;
            if (click) owner.PerformCollapse(BarIndex, IsStart);
            else if (Visible) Print();
        }
    }

    /// <summary>
    /// 折叠图标显示方式
    /// </summary>
    public enum SplitterIconMode
    {
        /// <summary>
        /// 自动（悬浮分割线时显示）
        /// </summary>
        Auto = 0,
        /// <summary>
        /// 显示（悬浮分割线时显示）
        /// </summary>
        Visible = 1,
        /// <summary>
        /// 始终隐藏
        /// </summary>
        Hidden = 2
    }

    /// <summary>
    /// 旧版点击折叠面板枚举
    /// </summary>
    public enum ADCollapsePanel
    {
        None = 0,
        Panel1 = 1,
        Panel2 = 2,
    }

    /// <summary>
    /// Splitter 设计器：拖入时默认插入两个面板，提供默认布局
    /// </summary>
    internal class SplitterDesigner : System.Windows.Forms.Design.ParentControlDesigner
    {
        public new Splitter Control => (Splitter)base.Control;

        public override void Initialize(System.ComponentModel.IComponent component)
        {
            base.Initialize(component);
            if (Control.panels.Count > 0 || Control.Site == null || !Control.Site.DesignMode) return;
            var host = GetService(typeof(System.ComponentModel.Design.IDesignerHost)) as System.ComponentModel.Design.IDesignerHost;
            if (host == null || host.Loading) return;
            AddDefaultPanel(host);
            AddDefaultPanel(host);
        }

        void AddDefaultPanel(System.ComponentModel.Design.IDesignerHost host)
        {
            var panel = (SplitterPanel)host.CreateComponent(typeof(SplitterPanel));
            Control.Controls.Add(panel);
        }
    }
}