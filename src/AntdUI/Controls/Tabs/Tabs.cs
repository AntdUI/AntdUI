// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Tabs 标签页
    /// </summary>
    /// <remarks>选项卡切换组件。</remarks>
    [Description("Tabs 标签页")]
    [ToolboxItem(true)]
    [DefaultEvent("SelectedIndexChanged")]
    [DefaultProperty("Pages")]
    [Designer(typeof(TabControlDesigner))]
    public partial class Tabs : IControl, IEventListener
    {
        public Tabs() { style = SetType(type); }

        #region 属性

        Color? fore;
        /// <summary>
        /// 文字颜色
        /// </summary>
        [Description("文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public new Color? ForeColor
        {
            get => fore;
            set
            {
                if (fore == value) return;
                fore = value;
                Invalidate();
                OnPropertyChanged(nameof(ForeColor));
            }
        }

        Color? fill;
        /// <summary>
        /// 颜色
        /// </summary>
        [Description("颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? Fill
        {
            get => fill;
            set
            {
                if (fill == value) return;
                fill = value;
                Invalidate();
                OnPropertyChanged(nameof(Fill));
            }
        }

        /// <summary>
        /// 悬停颜色
        /// </summary>
        [Description("悬停颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? FillHover { get; set; }

        /// <summary>
        /// 激活颜色
        /// </summary>
        [Description("激活颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? FillActive { get; set; }

        TabAlignment alignment = TabAlignment.Top;
        /// <summary>
        /// 位置
        /// </summary>
        [Description("位置"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TabAlignment.Top)]
        public TabAlignment Alignment
        {
            get => alignment;
            set
            {
                if (alignment == value) return;
                alignment = value;
                SetIsRotate();
                LoadLayout(true);
                OnPropertyChanged(nameof(Alignment));
            }
        }

        bool centered = false;
        /// <summary>
        /// 标签居中展示
        /// </summary>
        [Description("标签居中展示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Centered
        {
            get => centered;
            set
            {
                if (centered == value) return;
                centered = value;
                LoadLayout(true);
                OnPropertyChanged(nameof(Centered));
            }
        }

        bool textCenter = false;
        /// <summary>
        /// 文本是否居中对齐（仅在Left/Right方向生效）
        /// </summary>
        [Description("文本是否居中对齐（仅在Left/Right方向生效）"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool TextCenter
        {
            get => textCenter;
            set
            {
                if (textCenter == value) return;
                textCenter = value;
                LoadLayout(true);
                OnPropertyChanged(nameof(TextCenter));
            }
        }

        TabTypExceed typExceed = TabTypExceed.Button;
        /// <summary>
        /// 超出UI类型
        /// </summary>
        [Description("超出UI类型"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TabTypExceed.Button)]
        public TabTypExceed TypExceed
        {
            get => typExceed;
            set
            {
                if (typExceed == value) return;
                typExceed = value;
                bitblock_l?.Dispose();
                bitblock_r?.Dispose();
                bitblock_l = bitblock_r = null;
                LoadLayout(true);
                OnPropertyChanged(nameof(TypExceed));
            }
        }

        /// <summary>
        /// 切换使能
        /// </summary>
        [Description("切换使能"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool EnableSwitch { get; set; } = true;

        /// <summary>
        /// 鼠标滚轮切换焦点页使能
        /// </summary>
        [Description("鼠标滚轮切换焦点页使能"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool EnablePageScrolling { get; set; } = true;

        /// <summary>
        /// 鼠标中键关闭使能
        /// </summary>
        [Description("鼠标中键关闭使能"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool EnablePageCloseByMouseMiddle { get; set; } = true;

        /// <summary>
        /// 鼠标双击关闭使能
        /// </summary>
        [Description("鼠标双击关闭使能"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool EnablePageCloseByMouseDoubleClick { get; set; } = true;

        /// <summary>
        /// 关闭页面后释放
        /// </summary>
        [Description("关闭页面后释放"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool CloseDisposePage { get; set; }

        Color? scrollback;
        /// <summary>
        /// 滚动条颜色
        /// </summary>
        [Description("滚动条颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ScrollBack
        {
            get => scrollback;
            set
            {
                if (scrollback == value) return;
                scrollback = value;
                bitblock_l?.Dispose();
                bitblock_r?.Dispose();
                bitblock_l = bitblock_r = null;
                Invalidate();
                OnPropertyChanged(nameof(ScrollBack));
            }
        }

        Color? scrollfore;
        /// <summary>
        /// 滚动条文本颜色
        /// </summary>
        [Description("滚动条文本颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ScrollFore
        {
            get => scrollfore;
            set
            {
                if (scrollfore == value) return;
                scrollfore = value;
                Invalidate();
                OnPropertyChanged(nameof(ScrollFore));
            }
        }

        /// <summary>
        /// 滚动条悬停文本颜色
        /// </summary>
        [Description("滚动条悬停文本颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ScrollForeHover { get; set; }

        /// <summary>
        /// 滚动条悬停颜色
        /// </summary>
        [Description("滚动条悬停颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ScrollBackHover { get; set; }

        #region 样式

        IStyle style;
        /// <summary>
        /// 样式
        /// </summary>
        [Description("样式"), Category(nameof(CategoryAttribute.Appearance))]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public IStyle Style
        {
            get => style;
            set => style = value;
        }

        TabType type = TabType.Line;
        /// <summary>
        /// 样式类型
        /// </summary>
        [Description("样式类型"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TabType.Line)]
        public TabType Type
        {
            get => type;
            set
            {
                if (type == value) return;
                type = value;
                style = SetType(value);
                LoadLayout(true);
                OnPropertyChanged(nameof(Type));
            }
        }

        IStyle SetType(TabType type)
        {
            switch (type)
            {
                case TabType.Card:
                    if (style is StyleCard stylec) return stylec;
                    return new StyleCard(this);
                case TabType.Card2:
                    if (style is StyleCard2 stylec2) return stylec2;
                    return new StyleCard2(this);
                case TabType.Line:
                default:
                    if (style is StyleLine stylel) return stylel;
                    return new StyleLine(this);
            }
        }

        #endregion

        int _gap = 8;
        /// <summary>
        /// 间距
        /// </summary>
        [Description("间距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(8)]
        public int Gap
        {
            get => _gap;
            set
            {
                if (_gap == value) return;
                _gap = value;
                LoadLayout(true);
                OnPropertyChanged(nameof(Gap));
            }
        }

        float iconratio = .7F;
        /// <summary>
        /// 图标比例
        /// </summary>
        [Description("图标比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(.7F)]
        public float IconRatio
        {
            get => iconratio;
            set
            {
                if (iconratio == value) return;
                iconratio = value;
                LoadLayout(true);
                OnPropertyChanged(nameof(IconRatio));
            }
        }

        float icongap = .25F;
        /// <summary>
        /// 图标与文字间距比例
        /// </summary>
        [Description("图标与文字间距比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(.25F)]
        public float IconGap
        {
            get => icongap;
            set
            {
                if (icongap == value) return;
                icongap = value;
                Invalidate();
                OnPropertyChanged(nameof(IconGap));
            }
        }

        bool _tabMenuVisible = true;
        [Description("是否显示头"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool TabMenuVisible
        {
            get => _tabMenuVisible;
            set
            {
                _tabMenuVisible = value;
                LoadLayout(true);
                OnPropertyChanged(nameof(TabMenuVisible));
            }
        }

        int? _itemSize;
        /// <summary>
        /// 自定义项宽度
        /// </summary>
        [Description("自定义项大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? ItemSize
        {
            get => _itemSize;
            set
            {
                if (_itemSize == value) return;
                _itemSize = value;
                LoadLayout(true);
                OnPropertyChanged(nameof(ItemSize));
            }
        }

        /// <summary>
        /// 拖动顺序
        /// </summary>
        [Description("拖动顺序"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool DragOrder { get; set; }

        internal Dictionary<TabPage, Size> HandItemSize(Dictionary<TabPage, Size> rect_dir, ref int sizewh)
        {
            if (_itemSize.HasValue)
            {
                int Size = (int)Math.Ceiling(_itemSize.Value * Dpi);
                var rect_dirtmp = new Dictionary<TabPage, Size>(rect_dir.Count);
                foreach (var it in rect_dir) rect_dirtmp.Add(it.Key, new Size(Size, it.Value.Height));
                if (alignment == TabAlignment.Left || alignment == TabAlignment.Right) sizewh = Size;
                return rect_dirtmp;
            }
            return rect_dir;
        }

        TRotate rotate = TRotate.None;
        /// <summary>
        /// 旋转（用于 Left/Right 时竖排显示）
        /// </summary>
        [Description("旋转（用于 Left/Right 时竖排显示）"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TRotate.None)]
        public TRotate Rotate
        {
            get => rotate;
            set
            {
                if (rotate == value) return;
                rotate = value;
                SetIsRotate();
                LoadLayout(true); // 重新布局
                OnPropertyChanged(nameof(Rotate));
            }
        }

        internal bool IsRotate = false;
        void SetIsRotate() => IsRotate = (alignment == TabAlignment.Left || alignment == TabAlignment.Right) && rotate != TRotate.None;

        public override Rectangle DisplayRectangle => ClientRectangle.PaddingRect(Padding, _padding);

        #region 数据

        TabCollection? items;
        /// <summary>
        /// 数据
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("集合"), Category(nameof(CategoryAttribute.Data))]
        public TabCollection Pages
        {
            get
            {
                items ??= new TabCollection(this);
                return items;
            }
            set
            {
                items?.Clear();
                items = value.BindData(this);
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TabPage? SelectedTab
        {
            get
            {
                if (items == null || items.Count <= _select || _select < 0) return null;
                return items[_select];
            }
            set
            {
                if (items == null || value == null) return;
                var index = items.IndexOf(value);
                SelectedIndex = index;
                OnPropertyChanged(nameof(SelectedTab));
            }
        }

        public void SelectTab(string tabPageName)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                if (it.Name == tabPageName)
                {
                    SelectedTab = it;
                    return;
                }
            }
        }

        public void SelectTab(TabPage tabPage) => SelectedTab = tabPage;

        public void SelectTab(int index) => SelectedIndex = index;

        /// <summary>
        /// 添加页面并设置激活
        /// </summary>
        public void AddTabSelect(TabPage page)
        {
            if (items == null) items = new TabCollection(this);
            int index = _select = items.Count;
            items.Add(page);
            if (IsHandleCreated) ShowPage(index);
        }

        #region 动画

        int _select = 0;
        [Description("选中序号"), Category(nameof(CategoryAttribute.Data)), DefaultValue(0)]
        public int SelectedIndex
        {
            get => _select;
            set
            {
                if (_select == value) return;
                if (OnSelectedIndexChanging(value))
                {
                    int old = _select;
                    _select = value;
                    style.SelectedIndexChanged(value, old);
                    Invalidate();
                    ShowPage(_select);
                    OnSelectedIndexChanged(value);
                    OnPropertyChanged(nameof(SelectedIndex));
                }
            }
        }

        internal void ShowPage(int index)
        {
            if (showok)
            {
                if (items == null) return;
                try
                {
                    BeginInvoke(() =>
                    {
                        if (items.Count <= index || index < 0) return;
                        for (int i = 0; i < items.Count; i++)
                        {
                            var page = items[i];
                            bool show = i == index;
                            page.Showed = show;
                        }
                    });
                }
                catch { }
            }
        }

        protected override void Dispose(bool disposing)
        {
            style.Dispose();
            bitblock_l?.Dispose();
            bitblock_r?.Dispose();
            items?.Dispose();
            base.Dispose(disposing);
        }

        #endregion

        #endregion

        #endregion

        #region 布局

        bool showok = false;
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.AddListener();
            LoadLayout();
            showok = true;
            ShowPage(_select);
        }

        protected override void OnMarginChanged(EventArgs e)
        {
            LoadLayout();
            base.OnMarginChanged(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            LoadLayout();
            base.OnFontChanged(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            LoadLayout();
            base.OnSizeChanged(e);
        }

        Padding _padding = new Padding(0);
        bool SetPadding(int x, int y, int r, int b)
        {
            if (_padding.Left == x && _padding.Top == y && _padding.Right == r && _padding.Bottom == b) return true;
            _padding.Left = x;
            _padding.Top = y;
            _padding.Right = r;
            _padding.Bottom = b;
            base.OnSizeChanged(EventArgs.Empty);
            return false;
        }

        bool CanLayout(out bool canPrint)
        {
            if (IsHandleCreated)
            {
                var rect = ClientRectangle;
                if (rect.Width == 0 || rect.Height == 0)
                {
                    canPrint = false;
                    return false;
                }
                canPrint = true;
                if (items == null || items.Count == 0) return false;
                return true;
            }
            canPrint = false;
            return false;
        }
        internal void LoadLayout(bool print = false)
        {
            if (CanLayout(out var canPrint))
            {
                if (_tabMenuVisible) style.LoadLayout(this, ClientRectangle.DeflateRect(Margin), items!);
                else SetPadding(0, 0, 0, 0);
            }
            if (print && canPrint) Invalidate();
        }

        #endregion

        #region 渲染

        readonly FormatFlags s_c = FormatFlags.Center | FormatFlags.NoWrapEllipsis, s_f = FormatFlags.Center | FormatFlags.NoWrap;
        protected override void OnDraw(DrawEventArgs e)
        {
            if (items == null || items.Count == 0 || !_tabMenuVisible) return;
            var g = e.Canvas;
            style.Paint(this, g, items);
            base.OnDraw(e);
        }

        #endregion

        #region 鼠标

        int clicks = 1;
        protected override void OnMouseDown(MouseEventArgs e)
        {
            pageDown = pageMove = null;
            offsetx = offsety = 0;
            base.OnMouseDown(e);
            clicks = e.Clicks;
            if (items == null || MouseDownPre(e.X, e.Y)) return;
            if (_tabMenuVisible && EnableSwitch)
            {
                int i = 0, x = e.X + scroll_x, y = e.Y + scroll_y;
                foreach (var it in items)
                {
                    if (it.Visible && it.Contains(x, y))
                    {
                        if (it.Enabled)
                        {
                            pageDown = it;
                            Invalidate();
                        }
                        return;
                    }
                    i++;
                }
            }
        }

        TabPage? pageDown, pageMove;
        int oldXY, offsetx = 0, offsety = 0;
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (items == null) return;
            if (pageMove != null)
            {
                if (alignment == TabAlignment.Top || alignment == TabAlignment.Bottom)
                {
                    int moveXY = oldXY - e.X;
                    offsetx += moveXY;
                    Invalidate();
                    oldXY = e.X;
                }
                else
                {
                    int moveXY = oldXY - e.Y;
                    offsety += moveXY;
                    Invalidate();
                    oldXY = e.Y;
                }
                return;
            }
            if (DragOrder && pageDown != null)
            {
                if (alignment == TabAlignment.Top || alignment == TabAlignment.Bottom)
                {
                    int moveXY = oldXY - e.X, moveXYa = Math.Abs(moveXY), threshold = (int)(Config.TouchThreshold * Dpi);
                    if (moveXYa > threshold)
                    {
                        oldXY = e.X;
                        pageMove = pageDown;
                        return;
                    }
                }
                else
                {
                    int moveXY = oldXY - e.Y, moveXYa = Math.Abs(moveXY), threshold = (int)(Config.TouchThreshold * Dpi);
                    if (moveXYa > threshold)
                    {
                        oldXY = e.Y;
                        pageMove = pageDown;
                        return;
                    }
                }
            }
            if (MouseMovePre(e.X, e.Y))
            {
                Hover_i = -1;
                SetCursor(true);
                return;
            }
            int i = 0, x = e.X + scroll_x, y = e.Y + scroll_y;
            foreach (var it in items)
            {
                if (it.Visible && it.Contains(x, y))
                {
                    if (it.Enabled && EnableSwitch)
                    {
                        SetCursor(true);
                        Hover_i = i;
                        style.MouseMove(x, y);
                    }
                    else SetCursor(false);
                    return;
                }
                i++;
            }
            style.MouseMove(x, y);
            SetCursor(false);
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            TabPage? _pageDown = pageDown, _pageMove = pageMove;
            pageDown = pageMove = null;
            base.OnMouseUp(e);
            if (items == null) return;
            Helper.GenerateMouseEventArgs(ref e, clicks);
            if (_tabMenuVisible)
            {
                if (_pageMove != null)
                {
                    Rectangle rect;
                    if (alignment == TabAlignment.Top || alignment == TabAlignment.Bottom) rect = _pageMove.GetRect(scroll_x - offsetx, 0);
                    else rect = _pageMove.GetRect(0, scroll_y - offsety);
                    var page = FindNearestPage(rect, items, _pageMove);
                    if (page != _pageMove)
                    {
                        int old = items.IndexOf(_pageMove);
                        int index = items.IndexOf(page);
                        items.InsertAntRemove(index, _pageMove);
                        if (_select == index) SelectedIndex = old;
                        else if (_select == old) SelectedIndex = index;
                        return;
                    }
                    Invalidate();
                }
                if (_pageDown == null) OnNonTabClick(e);
                else
                {
                    int i = 0, x = e.X + scroll_x, y = e.Y + scroll_y;
                    foreach (var it in items)
                    {
                        if (it == _pageDown)
                        {
                            if (_pageDown.Contains(x, y))
                            {
                                if (style.MouseClick(_pageDown, i, x, y)) return;
                                if (OnTabClick(_pageDown, i, style, e)) return;
                            }
                            else Invalidate();
                            return;
                        }
                        i++;
                    }
                }
            }
        }

        TabPage FindNearestPage(Rectangle currentRect, TabCollection items, TabPage page)
        {
            double minDistance = int.MaxValue;
            TabPage? result = null;
            foreach (var it in items)
            {
                double distance = CalculateDistance(currentRect, it.Rect);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    result = it;
                }
            }
            return result ?? page;
        }

        double CalculateDistance(Rectangle rect1, Rectangle rect2)
        {
            int dx = (rect1.X + rect1.Width / 2) - (rect2.X + rect2.Width / 2), dy = (rect1.Y + rect1.Height / 2) - (rect2.Y + rect2.Height / 2);
            return Math.Sqrt(dx * dx + dy * dy);
        }

        int hover_i = -1;
        int Hover_i
        {
            get => hover_i;
            set
            {
                if (hover_i == value) return;
                hover_i = value;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            style.MouseLeave();
            Hover_l = Hover_r = false;
            Hover_i = -1;
            SetCursor(false);
            base.OnMouseLeave(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            MouseWheelCore(e);
            base.OnMouseWheel(e);
        }

        void MouseWheelCore(MouseEventArgs e)
        {
            if (!scroll_show && EnablePageScrolling)
            {
                if (ContainsTabPage(e.X, e.Y) != null)
                {
                    int index = SelectedIndex + (e.Delta > 0 ? -1 : 1);
                    if (index > -1 && index < Pages.Count)
                    {
                        SelectedIndex = index;
                        return;
                    }
                }
            }

            if (MouseWheelCore(e.Delta) && e is HandledMouseEventArgs handled) handled.Handled = true;
        }
        bool MouseWheelCore(int delta)
        {
            if (scroll_show)
            {
                if (delta == 0) return false;
                switch (alignment)
                {
                    case TabAlignment.Left:
                    case TabAlignment.Right:
                        int oldy = _scroll_y;
                        scroll_x = 0;
                        scroll_y -= delta;
                        if (oldy == _scroll_y) return false;
                        return true;
                    case TabAlignment.Top:
                    case TabAlignment.Bottom:
                    default:
                        int oldx = _scroll_x;
                        scroll_y = 0;
                        scroll_x -= delta;
                        if (oldx == _scroll_x) return false;
                        return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 判断鼠标在不在标签上
        /// </summary>
        public TabPage? ContainsTabPage(int x, int y)
        {
            if (items == null) return null;
            int rx = x + scroll_x, ry = y + scroll_y;
            foreach (var item in items)
            {
                if (item.Visible && item.Contains(rx, ry)) return item;
            }
            return null;
        }

        #endregion

        #region 滚动条

        internal bool scroll_show = false;

        int _scroll_x = 0, _scroll_y = 0, scroll_max = 0;
        int scroll_x
        {
            get => _scroll_x;
            set
            {
                if (value < 0) value = 0;
                else if (scroll_max > 0 && value > scroll_max) value = scroll_max;
                if (value == _scroll_x) return;
                _scroll_x = value;
                Invalidate();
            }
        }

        int scroll_y
        {
            get => _scroll_y;
            set
            {
                if (value < 0) value = 0;
                else if (scroll_max > 0 && value > scroll_max) value = scroll_max;
                if (value == _scroll_y) return;
                _scroll_y = value;
                Invalidate();
            }
        }

        bool TabFocusMove(TabPageRect oldTab, TabPageRect newTab, int value, int max)
        {
            if (scroll_show)
            {
                switch (alignment)
                {
                    case TabAlignment.Left:
                    case TabAlignment.Right:
                        int sy = scroll_y;
                        bool showy = newTab.Rect.Y > sy && newTab.Rect.Bottom < sy + ClientRectangle.Height;
                        if (showy) return false;
                        if (value == 0) scroll_y = 0;
                        else if (value == max - 1) scroll_y = scroll_max;
                        else scroll_y = newTab.Rect.Y;
                        return true;
                    case TabAlignment.Top:
                    case TabAlignment.Bottom:
                    default:
                        int sx = scroll_x;
                        bool showx = newTab.Rect.X > sx && newTab.Rect.Right < sx + ClientRectangle.Width;
                        if (showx) return false;
                        if (value == 0) scroll_x = 0;
                        else if (value == max - 1) scroll_x = scroll_max;
                        else scroll_x = newTab.Rect.X;
                        return true;
                }
            }
            return false;
        }

        #region 超出

        LayeredFormSelectDown? subForm;
        bool MouseMovePre(int x, int y)
        {
            if (items == null) return false;
            switch (typExceed)
            {
                case TabTypExceed.Button:
                    if (scroll_show && rect_r.Contains(x, y))
                    {
                        if (subForm == null)
                        {
                            var objs = new List<SelectItem>(items.Count);
                            foreach (var item in items) objs.Add(new SelectItem(item.Text, item));
                            subForm = new LayeredFormSelectDown(this, objs.ToArray(), 6, SelectedTab, rect_r);
                            subForm.Disposed += (a, b) => subForm = null;
                            subForm.MouseLeave += (a, b) =>
                            {
                                if (a is LayeredFormSelectDown form) form.IClose();
                            };
                            subForm.Leave += (a, b) =>
                            {
                                if (a is LayeredFormSelectDown form) form.IClose();
                            };
                            subForm.Show(this);
                        }
                        return true;
                    }
                    else
                    {
                        subForm?.IClose();
                        subForm = null;
                    }
                    break;
                case TabTypExceed.LR:
                case TabTypExceed.LR_Shadow:
                    if (scroll_show)
                    {
                        if (MouseDownLRL(x, y, out bool lr))
                        {
                            Hover_l = true;
                            return true;
                        }
                        else Hover_l = false;
                        if (MouseDownLRR(x, y, out _))
                        {
                            Hover_r = true;
                            return true;
                        }
                        else Hover_r = false;
                    }
                    break;
            }
            return false;
        }
        bool MouseDownPre(int x, int y)
        {
            if (items == null) return false;
            if (scroll_show && (typExceed == TabTypExceed.LR || typExceed == TabTypExceed.LR_Shadow))
            {
                if (MouseDownLRL(x, y, out bool lr))
                {
                    if (lr) scroll_y -= 120;
                    else scroll_x -= 120;
                    return true;
                }
                else if (MouseDownLRR(x, y, out bool lr2))
                {
                    if (lr2) scroll_y += 120;
                    else scroll_x += 120;
                    return true;
                }
            }
            return false;
        }

        bool MouseDownLRL(int x, int y, out bool lr)
        {
            switch (alignment)
            {
                case TabAlignment.Left:
                case TabAlignment.Right:
                    lr = true;
                    if (scroll_y > 0 && rect_l.Contains(x, y)) return true;
                    return false;
                case TabAlignment.Top:
                case TabAlignment.Bottom:
                default:
                    lr = false;
                    if (scroll_x > 0 && rect_l.Contains(x, y)) return true;
                    return false;
            }
        }
        bool MouseDownLRR(int x, int y, out bool lr)
        {
            switch (alignment)
            {
                case TabAlignment.Left:
                case TabAlignment.Right:
                    lr = true;
                    if (scroll_max != scroll_y && rect_r.Contains(x, y)) return true;
                    return false;
                case TabAlignment.Top:
                case TabAlignment.Bottom:
                default:
                    lr = false;
                    if (scroll_max != scroll_x && rect_r.Contains(x, y)) return true;
                    return false;
            }
        }

        #region 绘制超出部分

        public virtual int SizeExceed(Rectangle rect, Rectangle first, Rectangle last)
        {
            switch (typExceed)
            {
                case TabTypExceed.Button:
                    int size = last.Height;
                    switch (alignment)
                    {
                        case TabAlignment.Left:
                        case TabAlignment.Right:
                            if (IsRotate) size = last.Width;
                            rect_r = new Rectangle(last.X, rect.Bottom - size, last.Width, size);
                            break;
                        case TabAlignment.Top:
                        case TabAlignment.Bottom:
                        default:
                            rect_r = new Rectangle(rect.Right - size, last.Y, size, size);
                            break;
                    }
                    return size;
                case TabTypExceed.None:
                default:
                    rect_r = Rectangle.Empty;
                    return 0;
            }
        }

        public virtual Rectangle PaintExceedPre(Rectangle rect, Rectangle rect_btn)
        {
            int size = IsRotate ? rect_btn.Width : rect_btn.Height;
            switch (typExceed)
            {
                case TabTypExceed.Button:
                    switch (alignment)
                    {
                        case TabAlignment.Left:
                        case TabAlignment.Right:
                            if (scroll_max != scroll_y) return new Rectangle(rect.X, rect.Y, rect.Width, rect.Height - size);
                            else return rect;
                        case TabAlignment.Top:
                        case TabAlignment.Bottom:
                        default:
                            if (scroll_max != scroll_x) return new Rectangle(rect.X, rect.Y, rect.Width - size, rect.Height);
                            else return rect;
                    }
                case TabTypExceed.LR:
                case TabTypExceed.LR_Shadow:
                    switch (alignment)
                    {
                        case TabAlignment.Left:
                        case TabAlignment.Right:
                            int sizeLR2 = (int)(size * 0.6F);
                            if (scroll_max != scroll_y)
                            {
                                if (scroll_y > 0) return new Rectangle(rect.X, rect.Y + sizeLR2, rect.Width, rect.Height - sizeLR2 * 2);
                                else return new Rectangle(rect.X, rect.Y, rect.Width, rect.Height - sizeLR2);
                            }
                            else if (scroll_y > 0) return new Rectangle(rect.X, rect.Y + sizeLR2, rect.Width, rect.Height - sizeLR2);
                            else return rect;
                        case TabAlignment.Top:
                        case TabAlignment.Bottom:
                        default:
                            int sizeLR = (int)(size * .6F);
                            if (scroll_max != scroll_x)
                            {
                                if (scroll_x > 0) return new Rectangle(rect.X + sizeLR, rect.Y, rect.Width - sizeLR * 2, rect.Height);
                                else return new Rectangle(rect.X, rect.Y, rect.Width - sizeLR, rect.Height);
                            }
                            else if (scroll_x > 0) return new Rectangle(rect.X + sizeLR, rect.Y, rect.Width - sizeLR, rect.Height);
                            else return rect;
                    }
                case TabTypExceed.None:
                default:
                    return rect;
            }
        }

        Bitmap? bitblock_l, bitblock_r;
        public virtual void PaintExceed(Canvas g, Color color, int radius, Rectangle rect, Rectangle first, Rectangle last, bool full)
        {
            switch (typExceed)
            {
                case TabTypExceed.Button:
                    PaintExceedButton(g, color, radius, rect, first, last, full);
                    break;
                case TabTypExceed.LR:
                    PaintExceedLR(g, color, radius, rect, first, last, full);
                    break;
                case TabTypExceed.LR_Shadow:
                    PaintExceedLR_Shadow(g, color, radius, rect, first, last, full);
                    break;
                case TabTypExceed.None:
                default:
                    break;
            }
        }

        public virtual void PaintExceedButton(Canvas g, Color color, int radius, Rectangle rect, Rectangle first, Rectangle last, bool full)
        {
            g.ResetClip();
            g.ResetTransform();
            switch (alignment)
            {
                case TabAlignment.Left:
                case TabAlignment.Right:
                    if (scroll_y > 0 || scroll_max != scroll_y)
                    {
                        int gap = (int)(_gap * Dpi), gap2 = gap * 2;
                        int size = IsRotate ? last.Width : last.Height, icosize = (int)(size * 0.4F);
                        var rect_cr = new Rectangle(last.X, rect.Bottom - size, last.Width, size);
                        if (scroll_y > 0)
                        {
                            var rect_l = new Rectangle(first.X, first.Y, rect_cr.Width, gap2);
                            if (full) rect_l.Y = 0;
                            if (bitblock_l == null || bitblock_l.Width != rect_l.Width || bitblock_l.Height != rect_l.Height)
                            {
                                bitblock_l?.Dispose();
                                bitblock_l = new Bitmap(rect_l.Width, rect_l.Height);
                                using (var g_bmp = Graphics.FromImage(bitblock_l).HighLay(Dpi))
                                {
                                    using (var brush = new SolidBrush(color))
                                    {
                                        using (var path = new Rectangle(0, 0, bitblock_l.Width, gap).RoundPath(gap, false, false, true, true))
                                        {
                                            g_bmp.Fill(brush, path);
                                        }
                                    }
                                }
                                Helper.Blur(bitblock_l, gap);
                            }
                            g.Image(bitblock_l, rect_l, .1F);
                        }
                        if (scroll_max != scroll_y)
                        {
                            var rect_r = new Rectangle(rect_cr.X, rect_cr.Y - gap2, rect_cr.Width, gap2);
                            if (bitblock_r == null || bitblock_r.Width != rect_r.Width || bitblock_r.Height != rect_r.Height)
                            {
                                bitblock_r?.Dispose();
                                bitblock_r = new Bitmap(rect_r.Width, rect_r.Height);
                                using (var g_bmp = Graphics.FromImage(bitblock_r).HighLay(Dpi))
                                {
                                    using (var brush = new SolidBrush(color))
                                    {
                                        using (var path = new Rectangle(0, gap, bitblock_r.Width, gap).RoundPath(gap, true, true, false, false))
                                        {
                                            g_bmp.Fill(brush, path);
                                        }
                                    }
                                }
                                Helper.Blur(bitblock_r, gap);
                            }
                            g.Image(bitblock_r, rect_r, .1F);
                        }
                        var rect_ico = new Rectangle(rect_cr.X + (rect_cr.Width - icosize) / 2, rect_cr.Y + (rect_cr.Height - icosize) / 2, icosize, icosize);
                        g.Svg(SvgDb.IcoMore, rect_ico, color);
                    }
                    break;
                case TabAlignment.Top:
                case TabAlignment.Bottom:
                default:
                    if (scroll_x > 0 || scroll_max != scroll_x)
                    {
                        int gap = (int)(_gap * Dpi), gap2 = gap * 2;
                        int size = last.Height, icosize = (int)(size * 0.4F);
                        var rect_cr = new Rectangle(rect.Right - size, last.Y, size, size);
                        if (scroll_x > 0)
                        {
                            var rect_l = new Rectangle(first.X, first.Y, gap2, size);
                            if (full) rect_l.X = 0;
                            if (bitblock_l == null || bitblock_l.Width != rect_l.Width || bitblock_l.Height != rect_l.Height)
                            {
                                bitblock_l?.Dispose();
                                bitblock_l = new Bitmap(rect_l.Width, rect_l.Height);
                                using (var g_bmp = Graphics.FromImage(bitblock_l).HighLay(Dpi))
                                {
                                    using (var brush = new SolidBrush(color))
                                    {
                                        using (var path = new Rectangle(0, 0, gap, bitblock_l.Height).RoundPath(gap, false, true, true, false))
                                        {
                                            g_bmp.Fill(brush, path);
                                        }
                                    }
                                }
                                Helper.Blur(bitblock_l, gap);
                            }
                            g.Image(bitblock_l, rect_l, .1F);
                        }
                        if (scroll_max != scroll_x)
                        {
                            var rect_r = new Rectangle(rect_cr.X - gap2, rect_cr.Y, gap2, size);
                            if (bitblock_r == null || bitblock_r.Width != rect_r.Width || bitblock_r.Height != rect_r.Height)
                            {
                                bitblock_r?.Dispose();
                                bitblock_r = new Bitmap(rect_r.Width, rect_r.Height);
                                using (var g_bmp = Graphics.FromImage(bitblock_r).HighLay(Dpi))
                                {
                                    using (var brush = new SolidBrush(color))
                                    {
                                        using (var path = new Rectangle(gap, 0, gap, bitblock_r.Height).RoundPath(gap, true, false, false, true))
                                        {
                                            g_bmp.Fill(brush, path);
                                        }
                                    }
                                }
                                Helper.Blur(bitblock_r, gap);
                            }
                            g.Image(bitblock_r, rect_r, .1F);
                        }
                        var rect_ico = new Rectangle(rect_cr.X + (rect_cr.Width - icosize) / 2, rect_cr.Y + (rect_cr.Height - icosize) / 2, icosize, icosize);
                        g.Svg(SvgDb.IcoMore, rect_ico, color);
                    }
                    break;
            }
        }
        public virtual void PaintExceedLR(Canvas g, Color color, int radius, Rectangle rect, Rectangle first, Rectangle last, bool full)
        {
            g.ResetClip();
            g.ResetTransform();
            switch (alignment)
            {
                case TabAlignment.Left:
                case TabAlignment.Right:
                    if (scroll_y > 0 || scroll_max != scroll_y)
                    {
                        int size = (int)((IsRotate ? last.Width : last.Height) * .6F);
                        using (var brush = new SolidBrush(scrollback ?? Colour.FillSecondary.Get(ColorScheme, nameof(Tabs), Name)))
                        using (var brush_hover = new SolidBrush(ScrollBackHover ?? Colour.Primary.Get(ColorScheme, nameof(Tabs), Name)))
                        using (var pen = new Pen(scrollfore ?? color, 2F * Dpi))
                        using (var pen_hover = new Pen(ScrollForeHover ?? Colour.PrimaryColor.Get(ColorScheme, nameof(Tabs), Name), 2F * Dpi))
                        {
                            if (scroll_y > 0)
                            {
                                rect_l = new Rectangle(last.X, rect.Y, last.Width, size);
                                using (var path = Helper.RoundPath(rect_l, radius))
                                {
                                    if (hover_l)
                                    {
                                        g.Fill(brush_hover, path);
                                        g.DrawLines(pen_hover, TAlignMini.Top.TriangleLines(rect_l, .5F));
                                    }
                                    else
                                    {
                                        g.Fill(brush, path);
                                        g.DrawLines(pen, TAlignMini.Top.TriangleLines(rect_l, .5F));
                                    }
                                }
                            }
                            if (scroll_max != scroll_y)
                            {
                                rect_r = new Rectangle(last.X, rect.Y + rect.Height - size, last.Width, size);
                                using (var path = Helper.RoundPath(rect_r, radius))
                                {
                                    if (hover_r)
                                    {
                                        g.Fill(brush_hover, path);
                                        g.DrawLines(pen_hover, TAlignMini.Bottom.TriangleLines(rect_r, .5F));
                                    }
                                    else
                                    {
                                        g.Fill(brush, path);
                                        g.DrawLines(pen, TAlignMini.Bottom.TriangleLines(rect_r, .5F));
                                    }
                                }
                            }
                        }
                    }
                    break;
                case TabAlignment.Top:
                case TabAlignment.Bottom:
                default:
                    if (scroll_x > 0 || scroll_max != scroll_x)
                    {
                        int size = (int)(last.Height * .6F);
                        using (var brush = new SolidBrush(scrollback ?? Colour.FillSecondary.Get(ColorScheme, nameof(Tabs), Name)))
                        using (var brush_hover = new SolidBrush(ScrollBackHover ?? Colour.Primary.Get(ColorScheme, nameof(Tabs), Name)))
                        using (var pen = new Pen(scrollfore ?? color, 2F * Dpi))
                        using (var pen_hover = new Pen(ScrollForeHover ?? Colour.PrimaryColor.Get(ColorScheme, nameof(Tabs), Name), 2F * Dpi))
                        {
                            if (scroll_x > 0)
                            {
                                rect_l = new Rectangle(rect.X, last.Y, size, last.Height);
                                using (var path = Helper.RoundPath(rect_l, radius))
                                {
                                    if (hover_l)
                                    {
                                        g.Fill(brush_hover, path);
                                        g.DrawLines(pen_hover, TAlignMini.Left.TriangleLines(rect_l, .5F));
                                    }
                                    else
                                    {
                                        g.Fill(brush, path);
                                        g.DrawLines(pen, TAlignMini.Left.TriangleLines(rect_l, .5F));
                                    }
                                }
                            }
                            if (scroll_max != scroll_x)
                            {
                                rect_r = new Rectangle(rect.X + rect.Width - size, last.Y, size, last.Height);
                                using (var path = Helper.RoundPath(rect_r, radius))
                                {
                                    if (hover_r)
                                    {
                                        g.Fill(brush_hover, path);
                                        g.DrawLines(pen_hover, TAlignMini.Right.TriangleLines(rect_r, .5F));
                                    }
                                    else
                                    {
                                        g.Fill(brush, path);
                                        g.DrawLines(pen, TAlignMini.Right.TriangleLines(rect_r, .5F));
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
        }
        public virtual void PaintExceedLR_Shadow(Canvas g, Color color, int radius, Rectangle rect, Rectangle first, Rectangle last, bool full)
        {
            g.ResetClip();
            g.ResetTransform();
            switch (alignment)
            {
                case TabAlignment.Left:
                case TabAlignment.Right:
                    if (scroll_y > 0 || scroll_max != scroll_y)
                    {
                        int gap = (int)(_gap * Dpi), gap2 = gap * 2, size = (int)((IsRotate ? last.Width : last.Height) * .6F);
                        using (var brush = new SolidBrush(scrollback ?? Colour.FillSecondary.Get(ColorScheme, nameof(Tabs), Name)))
                        using (var brush_hover = new SolidBrush(ScrollBackHover ?? Colour.Primary.Get(ColorScheme, nameof(Tabs), Name)))
                        using (var pen = new Pen(scrollfore ?? color, 2F * Dpi))
                        using (var pen_hover = new Pen(ScrollForeHover ?? Colour.PrimaryColor.Get(ColorScheme, nameof(Tabs), Name), 2F * Dpi))
                        {
                            if (scroll_y > 0)
                            {
                                rect_l = new Rectangle(last.X, rect.Y, last.Width, size);

                                var Rect_l = new Rectangle(rect_l.X, rect_l.Bottom, rect_l.Width, gap2);
                                if (bitblock_l == null || bitblock_l.Width != Rect_l.Width || bitblock_l.Height != Rect_l.Height)
                                {
                                    bitblock_l?.Dispose();
                                    bitblock_l = new Bitmap(Rect_l.Width, Rect_l.Height);
                                    using (var g_bmp = Graphics.FromImage(bitblock_l).HighLay(Dpi))
                                    {
                                        using (var path = new Rectangle(0, 0, bitblock_l.Width, gap).RoundPath(gap, false, false, true, true))
                                        {
                                            g_bmp.Fill(brush, path);
                                        }
                                    }
                                    Helper.Blur(bitblock_l, gap);
                                }
                                g.Image(bitblock_l, Rect_l, .1F);

                                using (var path = Helper.RoundPath(rect_l, radius, true, true, false, false))
                                {
                                    if (hover_l)
                                    {
                                        g.Fill(brush_hover, path);
                                        g.DrawLines(pen_hover, TAlignMini.Top.TriangleLines(rect_l, .5F));
                                    }
                                    else
                                    {
                                        g.Fill(brush, path);
                                        g.DrawLines(pen, TAlignMini.Top.TriangleLines(rect_l, .5F));
                                    }
                                }
                            }
                            if (scroll_max != scroll_y)
                            {
                                rect_r = new Rectangle(last.X, rect.Y + rect.Height - size, last.Width, size);

                                var Rect_r = new Rectangle(rect_r.X, rect_r.Y - gap2, rect_r.Width, gap2);
                                if (bitblock_r == null || bitblock_r.Width != Rect_r.Width || bitblock_r.Height != Rect_r.Height)
                                {
                                    bitblock_r?.Dispose();
                                    bitblock_r = new Bitmap(Rect_r.Width, Rect_r.Height);
                                    using (var g_bmp = Graphics.FromImage(bitblock_r).HighLay(Dpi))
                                    {
                                        using (var path = new Rectangle(0, gap, bitblock_r.Width, gap).RoundPath(gap, true, true, false, false))
                                        {
                                            g_bmp.Fill(brush, path);
                                        }
                                    }
                                    Helper.Blur(bitblock_r, gap);
                                }
                                g.Image(bitblock_r, Rect_r, .1F);

                                using (var path = Helper.RoundPath(rect_r, radius, false, false, true, true))
                                {
                                    if (hover_r)
                                    {
                                        g.Fill(brush_hover, path);
                                        g.DrawLines(pen_hover, TAlignMini.Bottom.TriangleLines(rect_r, .5F));
                                    }
                                    else
                                    {
                                        g.Fill(brush, path);
                                        g.DrawLines(pen, TAlignMini.Bottom.TriangleLines(rect_r, .5F));
                                    }
                                }
                            }
                        }
                    }
                    break;
                case TabAlignment.Top:
                case TabAlignment.Bottom:
                default:
                    if (scroll_x > 0 || scroll_max != scroll_x)
                    {
                        int gap = (int)(_gap * Dpi), gap2 = gap * 2, size = (int)(last.Height * .6F);
                        using (var brush = new SolidBrush(scrollback ?? Colour.FillSecondary.Get(ColorScheme, nameof(Tabs), Name)))
                        using (var brush_hover = new SolidBrush(ScrollBackHover ?? Colour.Primary.Get(ColorScheme, nameof(Tabs), Name)))
                        using (var pen = new Pen(scrollfore ?? color, 2F * Dpi))
                        using (var pen_hover = new Pen(ScrollForeHover ?? Colour.PrimaryColor.Get(ColorScheme, nameof(Tabs), Name), 2F * Dpi))
                        {
                            if (scroll_x > 0)
                            {
                                rect_l = new Rectangle(rect.X, last.Y, size, last.Height);

                                var Rect_l = new Rectangle(rect_l.Right, rect_l.Y, gap2, rect_l.Height);
                                if (bitblock_l == null || bitblock_l.Width != Rect_l.Width || bitblock_l.Height != Rect_l.Height)
                                {
                                    bitblock_l?.Dispose();
                                    bitblock_l = new Bitmap(Rect_l.Width, Rect_l.Height);
                                    using (var g_bmp = Graphics.FromImage(bitblock_l).HighLay(Dpi))
                                    {
                                        using (var path = new Rectangle(0, 0, gap, bitblock_l.Height).RoundPath(gap, false, true, true, false))
                                        {
                                            g_bmp.Fill(brush, path);
                                        }
                                    }
                                    Helper.Blur(bitblock_l, gap);
                                }
                                g.Image(bitblock_l, Rect_l, .1F);

                                using (var path = Helper.RoundPath(rect_l, radius, true, false, false, true))
                                {
                                    if (hover_l)
                                    {
                                        g.Fill(brush_hover, path);
                                        g.DrawLines(pen_hover, TAlignMini.Left.TriangleLines(rect_l, .5F));
                                    }
                                    else
                                    {
                                        g.Fill(brush, path);
                                        g.DrawLines(pen, TAlignMini.Left.TriangleLines(rect_l, .5F));
                                    }
                                }
                            }
                            if (scroll_max != scroll_x)
                            {
                                rect_r = new Rectangle(rect.X + rect.Width - size, last.Y, size, last.Height);

                                var Rect_r = new Rectangle(rect_r.X - gap2, rect_r.Y, gap2, rect_r.Height);
                                if (bitblock_r == null || bitblock_r.Width != Rect_r.Width || bitblock_r.Height != Rect_r.Height)
                                {
                                    bitblock_r?.Dispose();
                                    bitblock_r = new Bitmap(Rect_r.Width, Rect_r.Height);
                                    using (var g_bmp = Graphics.FromImage(bitblock_r).HighLay(Dpi))
                                    {
                                        using (var path = new Rectangle(gap, 0, gap, bitblock_r.Height).RoundPath(gap, true, false, false, true))
                                        {
                                            g_bmp.Fill(brush, path);
                                        }
                                    }
                                    Helper.Blur(bitblock_r, gap);
                                }
                                g.Image(bitblock_r, Rect_r, .1F);

                                using (var path = Helper.RoundPath(rect_r, radius, false, true, true, false))
                                {
                                    if (hover_r)
                                    {
                                        g.Fill(brush_hover, path);
                                        g.DrawLines(pen_hover, TAlignMini.Right.TriangleLines(rect_r, .5F));
                                    }
                                    else
                                    {
                                        g.Fill(brush, path);
                                        g.DrawLines(pen, TAlignMini.Right.TriangleLines(rect_r, .5F));
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
        }

        Rectangle rect_l, rect_r;
        bool hover_l, hover_r = false;
        bool Hover_l
        {
            get => hover_l;
            set
            {
                if (hover_l == value) return;
                hover_l = value;
                Invalidate();
            }
        }
        bool Hover_r
        {
            get => hover_r;
            set
            {
                if (hover_r == value) return;
                hover_r = value;
                Invalidate();
            }
        }

        #endregion

        #endregion

        #endregion

        #region 事件

        /// <summary>
        /// SelectedIndex 属性值更改时发生
        /// </summary>
        [Description("SelectedIndex 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event IntEventHandler? SelectedIndexChanged;

        /// <summary>
        /// SelectedIndex 属性值更改前发生
        /// </summary>
        [Description("SelectedIndex 属性值更改前发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event TabsIndexChangingEventHandler? SelectedIndexChanging;

        protected virtual void OnSelectedIndexChanged(int e) => SelectedIndexChanged?.Invoke(this, new IntEventArgs(e));
        protected virtual bool OnSelectedIndexChanging(int e)
        {
            if (SelectedIndexChanging == null) return true;
            var args = new TabsIndexChangingEventArgs(e);
            SelectedIndexChanging(this, args);
            if (args.Cancel) return false;
            return true;
        }

        internal void MouseChangeIndex(TabPage page)
        {
            if (items == null) return;
            int index = items.IndexOf(page);
            if (OnTabClick(items[index], index, style, new MouseEventArgs(MouseButtons.None, 0, 0, 0, 0))) return;
        }

        /// <summary>
        /// 关闭页面前发生
        /// </summary>
        [Description("关闭页面前发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event ClosingPageEventHandler? ClosingPage;

        protected virtual bool OnClosingPage(TabPage item)
        {
            if (ClosingPage == null) return true;
            var args = new ClosingPageEventArgs(item);
            return ClosingPage(this, args);
        }

        internal bool IOnClosingPage(TabPage item) => OnClosingPage(item);

        /// <summary>
        /// 点击标签时发生
        /// </summary>
        [Description("点击标签时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event TabsItemEventHandler? TabClick;

        protected virtual bool OnTabClick(TabPage item, int index, IStyle style, MouseEventArgs e)
        {
            if (TabClick == null)
            {
                RunTabClick(item, index, style, e);
                return true;
            }
            var args = new TabsItemEventArgs(item, index, style, e);
            TabClick(this, args);
            if (args.Cancel) return false;
            RunTabClick(item, index, style, e);
            return true;
        }
        void RunTabClick(TabPage item, int index, IStyle style, MouseEventArgs e)
        {
            if (((EnablePageCloseByMouseMiddle && e.Button == MouseButtons.Middle) || (EnablePageCloseByMouseDoubleClick && e.Button == MouseButtons.Left && e.Clicks > 1)) && CanClose(item, style))
            {
                items!.Remove(item);
                if (CloseDisposePage) item.Dispose();
                return;
            }
            SelectedIndex = index;
        }
        bool CanClose(TabPage item, IStyle style)
        {
            if (item.ReadOnly) return false;
            bool flag = false;
            if (style is StyleLine line)
            {
                if (line.Closable) flag = true;
            }
            else if (style is StyleCard card)
            {
                if (card.Closable) flag = true;
            }
            else if (style is StyleCard2 card2)
            {
                if (card2.Closable != StyleCard2.CloseType.none) flag = true;
            }
            return flag && OnClosingPage(item);
        }

        /// <summary>
        /// 点击空白标签时发生
        /// </summary>
        [Description("点击空白标签时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event MouseEventHandler? NonTabClick;

        protected virtual void OnNonTabClick(MouseEventArgs e) => NonTabClick?.Invoke(this, e);

        #endregion

        #region 本地化

        public void HandleEvent(EventType id, object? tag)
        {
            switch (id)
            {
                case EventType.LANG:
                    LoadLayout(true);
                    break;
            }
        }

        #endregion
    }

    public class TabCollection : iCollection<TabPage>
    {
        public TabCollection(Tabs it)
        {
            BindData(it);
        }

        internal TabCollection BindData(Tabs it)
        {
            action = render =>
            {
                if (render) it.LoadLayout(true);
                else it.Invalidate();
            };
            action_add = item =>
            {
                item.PARENT = it;
                if (it.SelectedIndex == 0 && Count == 1)
                {
                    if (it.InvokeRequired)
                    {
                        it.Invoke(() =>
                        {
                            it.Controls.Add(item);
                            item.Showed = true;
                        });
                    }
                    else
                    {
                        it.Controls.Add(item);
                        item.Showed = true;
                    }
                }
                else
                {
                    if (it.InvokeRequired) it.Invoke(() => it.Controls.Add(item));
                    else it.Controls.Add(item);
                }
            };
            action_del = obj =>
            {
                if (obj is int obj_int && obj_int == -1)
                {
                    it.SelectedIndex = 0;
                    if (it.CloseDisposePage)
                    {
                        foreach (Control control in it.Controls) control.Dispose();
                    }
                    it.Controls.Clear();
                }
                else if (obj is object[] objs && objs[0] is TabPage item && objs[1] is int index)
                {
                    if (index == -1) it.SelectedIndex = 0;
                    else
                    {
                        int old = it.SelectedIndex;
                        if (old == index)
                        {
                            if (index == 0) it.ShowPage(index);
                            else
                            {
                                int _new = index - 1;
                                if (_new > -1) it.SelectedIndex = _new;
                                else it.ShowPage(_new);
                            }
                        }
                        else if (old > index) it.SelectedIndex = old - 1;
                    }
                    if (it.CloseDisposePage) item.Dispose();
                    it.Controls.Remove(item);
                }
                else if (obj is IList<TabPage> list)
                {
                    if (it.CloseDisposePage)
                    {
                        foreach (var control in list) control.Dispose();
                    }
                    foreach (var control in list) it.Controls.Remove(control);
                }
            };
            return this;
        }
    }

    [ToolboxItem(false)]
    [Designer(typeof(IControlDesigner))]
    public class TabPage : ScrollableControl, BadgeConfig
    {
        public TabPage()
        {
            SetStyle(
               ControlStyles.AllPaintingInWmPaint |
               ControlStyles.OptimizedDoubleBuffer |
               ControlStyles.ResizeRedraw |
               ControlStyles.SupportsTransparentBackColor |
               ControlStyles.ContainerControl |
               ControlStyles.UserPaint, true);
            UpdateStyles();
        }

        #region 属性

        Image? icon;
        /// <summary>
        /// 图标
        /// </summary>
        [Category(nameof(CategoryAttribute.Appearance)), Description("图标"), DefaultValue(null)]
        public Image? Icon
        {
            get => icon;
            set
            {
                if (icon == value) return;
                icon = value;
                PARENT?.LoadLayout(true);
            }
        }

        string? iconSvg;
        /// <summary>
        /// 图标
        /// </summary>
        [Category(nameof(CategoryAttribute.Appearance)), Description("图标SVG"), DefaultValue(null)]
        public string? IconSvg
        {
            get => iconSvg;
            set
            {
                if (iconSvg == value) return;
                iconSvg = value;
                PARENT?.LoadLayout(true);
            }
        }

        /// <summary>
        /// 是否包含图标
        /// </summary>
        public bool HasIcon => iconSvg != null || icon != null;

        bool readOnly = false;
        /// <summary>
        /// 只读
        /// </summary>
        [Description("只读"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ReadOnly
        {
            get => readOnly;
            set
            {
                if (readOnly == value) return;
                readOnly = value;
                PARENT?.LoadLayout(true);
            }
        }

        #region 徽标

        string? badge;
        /// <summary>
        /// 徽标内容
        /// </summary>
        [Description("徽标内容"), Category("徽标"), DefaultValue(null), Localizable(true)]
        public string? Badge
        {
            get => badge;
            set
            {
                if (badge == value) return;
                badge = value;
                PARENT?.Invalidate();
            }
        }

        string? badgeSvg;
        /// <summary>
        /// 徽标SVG
        /// </summary>
        [Description("徽标SVG"), Category("徽标"), DefaultValue(null)]
        public string? BadgeSvg
        {
            get => badgeSvg;
            set
            {
                if (badgeSvg == value) return;
                badgeSvg = value;
                PARENT?.Invalidate();
            }
        }

        TAlign badgeAlign = TAlign.Right;
        /// <summary>
        /// 徽标方向
        /// </summary>
        [Description("徽标方向"), Category("徽标"), DefaultValue(TAlign.Right)]
        public TAlign BadgeAlign
        {
            get => badgeAlign;
            set
            {
                if (badgeAlign == value) return;
                badgeAlign = value;
                if (badge != null || badgeSvg != null) PARENT?.Invalidate();
            }
        }

        float badgeSize = .6F;
        /// <summary>
        /// 徽标比例
        /// </summary>
        [Description("徽标比例"), Category("徽标"), DefaultValue(.6F)]
        public float BadgeSize
        {
            get => badgeSize;
            set
            {
                if (badgeSize == value) return;
                badgeSize = value;
                if (badge != null || badgeSvg != null) PARENT?.Invalidate();
            }
        }

        bool badgeMode = false;
        /// <summary>
        /// 徽标模式（镂空）
        /// </summary>
        [Description("徽标模式（镂空）"), Category("徽标"), DefaultValue(false)]
        public bool BadgeMode
        {
            get => badgeMode;
            set
            {
                if (badgeMode == value) return;
                badgeMode = value;
                if (badge != null || badgeSvg != null) PARENT?.Invalidate();
            }
        }

        Color? badgefore;
        /// <summary>
        /// 徽标前景颜色
        /// </summary>
        [Description("徽标前景颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeFore
        {
            get => badgefore;
            set
            {
                if (badgefore == value) return;
                badgefore = value;
                if (badge != null || badgeSvg != null) PARENT?.Invalidate();
            }
        }

        Color? badgeback;
        /// <summary>
        /// 徽标背景颜色
        /// </summary>
        [Description("徽标背景颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeBack
        {
            get => badgeback;
            set
            {
                if (badgeback == value) return;
                badgeback = value;
                if (badge != null || badgeSvg != null) PARENT?.Invalidate();
            }
        }

        Color? badgeBorderColor;
        /// <summary>
        /// 徽标边框颜色
        /// </summary>
        [Description("徽标边框颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeBorderColor
        {
            get => badgeBorderColor;
            set
            {
                if (badgeBorderColor == value) return;
                badgeBorderColor = value;
                if (badge != null || badgeSvg != null) PARENT?.Invalidate();
            }
        }

        float? badgeBorderWidth;
        /// <summary>
        /// 徽标边框宽度
        /// </summary>
        [Description("徽标边框宽度"), Category("徽标"), DefaultValue(null)]
        public float? BadgeBorderWidth
        {
            get => badgeBorderWidth;
            set
            {
                if (badgeBorderWidth == value) return;
                badgeBorderWidth = value;
                if (badge != null || badgeSvg != null) PARENT?.Invalidate();
            }
        }

        int badgeOffsetX = 1, badgeOffsetY = 1;
        /// <summary>
        /// 徽标偏移X
        /// </summary>
        [Description("徽标偏移X"), Category("徽标"), DefaultValue(1)]
        public int BadgeOffsetX
        {
            get => badgeOffsetX;
            set
            {
                if (badgeOffsetX == value) return;
                badgeOffsetX = value;
                if (badge != null || badgeSvg != null) PARENT?.Invalidate();
            }
        }

        /// <summary>
        /// 徽标偏移Y
        /// </summary>
        [Description("徽标偏移Y"), Category("徽标"), DefaultValue(1)]
        public int BadgeOffsetY
        {
            get => badgeOffsetY;
            set
            {
                if (badgeOffsetY == value) return;
                badgeOffsetY = value;
                if (badge != null || badgeSvg != null) PARENT?.Invalidate();
            }
        }

        #endregion

        #region 国际化

        string text = "";
        /// <summary>
        /// 文本
        /// </summary>
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue("")]
        public override string Text
        {
            get => this.GetLangIN(LocalizationText, text);
#pragma warning disable CS8765
            set
#pragma warning restore CS8765
            {
                if (text == value) return;
                base.Text = text = value;
                PARENT?.LoadLayout(true);
            }
        }

        [Description("文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationText { get; set; }

        #endregion

        #endregion

        #region 坐标

        internal Rectangle Rect = new Rectangle(-10, -10, 0, 0);
        internal bool Contains(int x, int y) => Rect.Contains(x, y);
        internal Rectangle GetRect(int offsetx, int offsety) => new Rectangle(Rect.X + offsetx, Rect.Y + offsety, Rect.Width, Rect.Height);
        internal Rectangle SetRect(Rectangle rect)
        {
            Rect = rect;
            return Rect;
        }
        internal Rectangle SetOffset(int x, int y)
        {
            Rect.Offset(x, y);
            return Rect;
        }

        #endregion

        #region 变更

        internal Tabs? PARENT;
        protected override void OnTextChanged(EventArgs e)
        {
            PARENT?.LoadLayout(true);
            base.OnTextChanged(e);
        }
        protected override void OnVisibleChanged(EventArgs e)
        {
            PARENT?.LoadLayout(true);
            base.OnVisibleChanged(e);
        }

        #endregion

        #region 隐藏显示

        DockStyle olddock = DockStyle.Fill;
        /// <summary>
        /// 定义要绑定到容器的控件边框
        /// </summary>
        [Category(nameof(CategoryAttribute.Layout)), Description("定义要绑定到容器的控件边框"), DefaultValue(DockStyle.Fill)]
        public new DockStyle Dock
        {
            get => olddock;
            set
            {
                if (olddock == value) return;
                olddock = value;
                if (Showed) base.Dock = value;
            }
        }

        bool? showed;
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Description("显示的"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Showed
        {
            get => showed ?? false;
            internal set
            {
                if (showed == value) return;
                showed = value;
                if (value)
                {
                    base.Dock = olddock;
                    BringToFront();
                }
                else
                {
                    int w = Width, h = Height;
                    base.Dock = DockStyle.None;
                    Bounds = new Rectangle(-w * 2, -h * 2, w, h);
                }
                ShowedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public event EventHandler? ShowedChanged;

        #endregion

#if NET40 || NET46 || NET48

        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public IAsyncResult BeginInvoke(Action method) => BeginInvoke(method, null);

        public void Invoke(Action method) => _ = Invoke(method, null);
        public T Invoke<T>(Func<T> method) => (T)Invoke(method, null);

#endif

        public override string ToString() => Text;
    }
}