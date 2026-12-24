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
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Tree 树形控件
    /// </summary>
    /// <remarks>多层次的结构列表。</remarks>
    [Description("Tree 树形控件")]
    [ToolboxItem(true)]
    [DefaultProperty("Items")]
    [DefaultEvent("SelectChanged")]
    public class Tree : IControl, IEventListener, IScrollBar
    {
        #region 属性

        /// <summary>
        /// 悬停背景颜色
        /// </summary>
        [Description("悬停背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BackHover { get; set; }

        /// <summary>
        /// 激活背景颜色
        /// </summary>
        [Description("激活背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BackActive { get; set; }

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
            }
        }

        /// <summary>
        /// 激活字体颜色
        /// </summary>
        [Description("激活字体颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ForeActive { get; set; }

        float iconratio = 1F;
        /// <summary>
        /// 图标比例
        /// </summary>
        [Description("图标比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(1F)]
        public float IconRatio
        {
            get => iconratio;
            set
            {
                if (iconratio == value) return;
                iconratio = value;
                ChangeList(true);
            }
        }

        int radius = 6;
        /// <summary>
        /// 圆角
        /// </summary>
        [Description("圆角"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(6)]
        public int Radius
        {
            get => radius;
            set
            {
                if (radius == value) return;
                radius = value;
                Invalidate();
            }
        }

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
                ChangeList(true);
            }
        }

        /// <summary>
        /// 间距缩进
        /// </summary>
        [Description("间距缩进"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? GapIndent { get; set; }

        bool round = false;
        /// <summary>
        /// 圆角样式
        /// </summary>
        [Description("圆角样式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Round
        {
            get => round;
            set
            {
                if (round == value) return;
                round = value;
                Invalidate();
            }
        }

        bool checkable = false;
        /// <summary>
        /// 节点前添加 Checkbox 复选框
        /// </summary>
        [Description("节点前添加 Checkbox 复选框"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Checkable
        {
            get => checkable;
            set
            {
                if (checkable == value) return;
                checkable = value;
                ChangeList(true);
            }
        }

        /// <summary>
        /// Checkable 状态下节点选择完全受控（父子节点选中状态不再关联）
        /// </summary>
        [Description("Checkable 状态下节点选择完全受控（父子节点选中状态不再关联）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool CheckStrictly { get; set; } = true;

        bool blockNode = false;
        /// <summary>
        /// 节点占据一行
        /// </summary>
        [Description("节点占据一行"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool BlockNode
        {
            get => blockNode;
            set
            {
                if (blockNode == value) return;
                blockNode = value;
                ChangeList(true);
            }
        }

        bool subTitleRightAlign = false;
        /// <summary>
        /// 子标题靠右对齐
        /// </summary>
        [Description("子标题靠右对齐"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool SubTitleRightAlign
        {
            get => subTitleRightAlign;
            set
            {
                if (subTitleRightAlign == value) return;
                subTitleRightAlign = value;
                ChangeList(true);
            }
        }

        /// <summary>
        /// 支持点选多个节点
        /// </summary>
        [Description("支持点选多个节点"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Multiple { get; set; }

        /// <summary>
        /// 节点可拖拽排序
        /// </summary>
        [Description("节点可拖拽"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Draggable { get; set; } = false;

        bool dragHandleVisible = true;
        /// <summary>
        /// 拖拽手柄可见（仅 Draggable=true 时生效）
        /// </summary>
        [Description("拖拽手柄可见"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool DragHandleVisible
        {
            get => dragHandleVisible;
            set
            {
                if (dragHandleVisible == value) return;
                dragHandleVisible = value;
                if (Draggable) ChangeList(true);
            }
        }

        /// <summary>
        /// 拖拽手柄图标大小
        /// </summary>
        [Description("拖拽手柄图标大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(14)]
        public int DragHandleIconSize { get; set; } = 14;

        /// <summary>
        /// 拖拽悬停自动展开延时（毫秒，0=禁用）
        /// </summary>
        [Description("拖拽悬停自动展开延时（毫秒，0=禁用）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(1000)]
        public int DragAutoExpandDelay { get; set; } = 1000;

        TreeItemCollection? items;
        /// <summary>
        /// 集合
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("集合"), Category(nameof(CategoryAttribute.Data))]
        public TreeItemCollection Items
        {
            get
            {
                items ??= new TreeItemCollection(this);
                return items;
            }
            set => items = value.BindData(this);
        }

        TreeItem? selectItem;
        /// <summary>
        /// 选择项
        /// </summary>
        [Browsable(false), Description("选择项"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public TreeItem? SelectItem
        {
            get => selectItem;
            set
            {
                if (selectItem == value) return;
                if (value == null) USelect(false);
                else Select(value, false);
            }
        }

        bool pauseLayout = false;
        [Browsable(false), Description("暂停布局"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool PauseLayout
        {
            get => pauseLayout;
            set
            {
                if (pauseLayout == value) return;
                pauseLayout = value;
                if (!value) ChangeList(true, true);
                OnPropertyChanged(nameof(PauseLayout));
            }
        }

        #region 滚动条

        /// <summary>
        /// 滚动条
        /// </summary>
        [Browsable(false)]
        public ScrollBar ScrollBar;

        /// <summary>
        /// 滚动条真实宽度（仅虚拟模式）
        /// </summary>
        public int ScrollBarRealY => ScrollBar.ValueY - virtualMode_Y;

        internal int virtualMode_Y = 0;

        #endregion

        bool empty = true;
        [Description("是否显示空样式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool Empty
        {
            get => empty;
            set
            {
                if (empty == value) return;
                empty = value;
                Invalidate();
                OnPropertyChanged(nameof(Empty));
            }
        }

        string? emptyText;
        [Description("数据为空显示文字"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Localizable(true)]
        public string? EmptyText
        {
            get => emptyText;
            set
            {
                if (emptyText == value) return;
                emptyText = value;
                Invalidate();
                OnPropertyChanged(nameof(EmptyText));
            }
        }

        [Description("数据为空显示图片"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? EmptyImage { get; set; }

        bool virtualMode = false;
        /// <summary>
        /// 虚拟模式（大数据量时仅渲染可见行）
        /// </summary>
        [Description("虚拟模式"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool VirtualMode
        {
            get => virtualMode;
            set
            {
                if (virtualMode == value) return;
                virtualMode = value;
                _flatList = null;
                ChangeList(true);
            }
        }

        #region 隐藏

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text => base.Text;

        #endregion

        #endregion

        #region 事件

        /// <summary>
        /// Select 属性值更改时发生
        /// </summary>
        [Description("Select 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeSelectEventHandler? SelectChanged;

        /// <summary>
        /// Expand 更改前发生
        /// </summary>
        [Description("Expand 更改前发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeExpandEventHandler? BeforeExpand;

        /// <summary>
        /// Expand 更改后发生
        /// </summary>
        [Description("Expand 更改后发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeCheckedEventHandler? AfterExpand;

        /// <summary>
        /// Checked 属性值更改时发生
        /// </summary>
        [Description("Checked 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeCheckedEventHandler? CheckedChanged;

        /// <summary>
        /// 点击项事件
        /// </summary>
        [Description("点击项事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeSelectEventHandler? NodeMouseClick;

        /// <summary>
        /// 双击项事件
        /// </summary>
        [Description("双击项事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeSelectEventHandler? NodeMouseDoubleClick;

        /// <summary>
        /// 点击空白项事件
        /// </summary>
        [Description("点击空白项事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event MouseEventHandler? NonNodeMouseClick;

        /// <summary>
        /// 双击空白项事件
        /// </summary>
        [Description("双击空白项事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event MouseEventHandler? NonNodeMouseDoubleClick;

        /// <summary>
        /// 鼠标按下事件
        /// </summary>
        [Description("鼠标按下事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeSelectEventHandler? NodeMouseDown;

        /// <summary>
        /// 鼠标松开事件
        /// </summary>
        [Description("鼠标松开事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeSelectEventHandler? NodeMouseUp;

        /// <summary>
        /// 移动项事件
        /// </summary>
        [Description("移动项事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeHoverEventHandler? NodeMouseMove;

        /// <summary>
        /// 节点拖拽完成前发生（可取消）
        /// </summary>
        [Description("节点拖拽完成前发生（可取消）"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeDropEventHandler? Drop;

        /// <summary>
        /// 节点拖拽完成后发生
        /// </summary>
        [Description("节点拖拽完成后发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeDropDoneEventHandler? DropDone;

        #region 重写

        protected virtual void OnSelectChanged(TreeItem item, Rectangle rect, TreeCType type, MouseEventArgs args) => SelectChanged?.Invoke(this, new TreeSelectEventArgs(item, rect, type, args));
        protected virtual void OnNodeMouseClick(TreeItem item, Rectangle rect, TreeCType type, MouseEventArgs args) => NodeMouseClick?.Invoke(this, new TreeSelectEventArgs(item, rect, type, args));
        protected virtual void OnNodeMouseDoubleClick(TreeItem item, Rectangle rect, TreeCType type, MouseEventArgs args) => NodeMouseDoubleClick?.Invoke(this, new TreeSelectEventArgs(item, rect, type, args));
        protected virtual void OnNonNodeMouseClick(MouseEventArgs args) => NonNodeMouseClick?.Invoke(this, args);
        protected virtual void OnNonNodeMouseDoubleClick(MouseEventArgs args) => NonNodeMouseDoubleClick?.Invoke(this, args);
        protected virtual void OnNodeMouseDown(TreeItem item, Rectangle rect, TreeCType type, MouseEventArgs args) => NodeMouseDown?.Invoke(this, new TreeSelectEventArgs(item, rect, type, args));
        protected virtual void OnNodeMouseUp(TreeItem item, Rectangle rect, TreeCType type, MouseEventArgs args) => NodeMouseUp?.Invoke(this, new TreeSelectEventArgs(item, rect, type, args));
        protected virtual void OnNodeMouseMove(TreeItem item, Rectangle rect, bool hover) => NodeMouseMove?.Invoke(this, new TreeHoverEventArgs(item, rect, hover));
        protected virtual void OnCheckedChanged(TreeItem item, bool value) => CheckedChanged?.Invoke(this, new TreeCheckedEventArgs(item, value));
        protected virtual bool OnBeforeExpand(TreeItem item, bool value)
        {
            if (BeforeExpand == null) return true;
            else
            {
                var arge = new TreeExpandEventArgs(item, value);
                BeforeExpand(this, arge);
                return arge.CanExpand;
            }
        }
        protected virtual void OnAfterExpand(TreeItem item, bool value) => AfterExpand?.Invoke(this, new TreeCheckedEventArgs(item, value));
        protected virtual bool OnDrop(TreeItem item, TreeItem? targetParent, int targetIndex, TreeDropMode mode)
        {
            if (Drop == null) return true;
            var arge = new TreeDropEventArgs(item, targetParent, targetIndex, mode);
            Drop.Invoke(this, arge);
            return !arge.Cancel;
        }
        protected virtual void OnDropDone(TreeItem item, TreeItem? targetParent, int targetIndex, TreeDropMode mode) => DropDone?.Invoke(this, new TreeDropDoneEventArgs(item, targetParent, targetIndex, mode));

        internal void OnNodeMouseMove(TreeItem item, bool hover) => OnNodeMouseMove(item, item.Rect("Text", ScrollBar.ValueX, ScrollBarRealY), hover);
        internal void OnICheckedChanged(TreeItem item, bool value) => OnCheckedChanged(item, value);
        internal bool OnIBeforeExpand(TreeItem item, bool value) => OnBeforeExpand(item, value);
        internal void OnIAfterExpand(TreeItem item, bool value) => OnAfterExpand(item, value);

        #endregion

        #endregion

        #region 布局

        protected override void OnSizeChanged(EventArgs e)
        {
            ChangeList();
            base.OnSizeChanged(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ChangeList();
            this.AddListener();
        }

        public void HandleEvent(EventType id, object? tag)
        {
            switch (id)
            {
                case EventType.LANG:
                    ChangeList();
                    break;
            }
        }

        bool CanLayout(out bool canPrint)
        {
            if (IsHandleCreated)
            {
                var rect = ClientRectangle;
                if (pauseLayout || rect.Width == 0 || rect.Height == 0)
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
        internal void ChangeList(bool print = false, bool rdata = false)
        {
            if (CanLayout(out var canPrint))
            {
                virtualMode_Y = 0;
                var rect = ClientRectangle;
                int x = 0, y = 0;
                bool has = HasSub(items!);
                this.GDI(g =>
                {
                    var size = g.MeasureString(Config.NullText, Font);
                    int icon_size = (int)(size.Height * iconratio), depth_gap = GapIndent.HasValue ? (int)(GapIndent.Value * Dpi) : icon_size, gap = (int)(_gap * Dpi), gapI = gap / 2, sort_ico_size = (int)(DragHandleIconSize * Dpi);
                    check_radius = icon_size * .2F;
                    if (CheckStrictly && has && items![0].PARENT == null && items[0].ParentItem == null)
                    {
                        //新数据
                        var dir = new List<TreeItem>(items.Count);
                        TestSub(ref dir, items);
                        dir.Reverse();
                        foreach (var item in dir)
                        {
                            if (item.items == null) item.CheckState = CheckState.Unchecked;
                            else
                            {
                                int count = 0, check_count = 0;
                                foreach (var sub in item.items)
                                {
                                    if (sub.Checkable)
                                    {
                                        count++;
                                        if (sub.CheckState == CheckState.Checked || sub.CheckState == CheckState.Indeterminate) check_count++;
                                    }
                                }
                                if (check_count > 0) item.CheckState = check_count == count ? CheckState.Checked : CheckState.Indeterminate;
                                else item.CheckState = CheckState.Unchecked;
                            }
                        }
                    }
                    if (virtualMode)
                    {
                        _virtualRowHeight = size.Height + gap + gapI;
                        if (rdata) _flatListT = BuildFlatList(null, items, 0);
                        else if (_flatListT == null) _flatListT = BuildFlatList(null, items, 0);
                        int totalRows = _flatListT!.Count;
                        y = totalRows * _virtualRowHeight;

                        int sy = ScrollBar.ValueY,
                        visibleRowCount = (int)Math.Ceiling((double)rect.Height / _virtualRowHeight) + 2,
                        start = (int)Math.Floor((double)sy / _virtualRowHeight),
                         end = Math.Min(start + visibleRowCount, _flatListT.Count);
                        _flatList = new List<TreeItem>(visibleRowCount);
                        virtualMode_Y = start * _virtualRowHeight;
                        int index = 0;
                        for (int i = start; i < end; i++)
                        {
                            var it = _flatListT[i];
                            it.SetRect(g, Font, it.Depth, checkable, blockNode, has, 0, index * _virtualRowHeight, rect.Width, depth_gap, icon_size, size.Height, gap, sort_ico_size);
                            if (it.subtxt_rect.Right > x) x = it.subtxt_rect.Right;
                            else if (it.txt_rect.Right > x) x = it.txt_rect.Right;
                            _flatList.Add(it);
                            if (it.Loading && it.ThreadLoading == null) it.StartLoading(this);
                            index++;
                        }
                    }
                    else ChangeList(g, rect, null, items, has, ref x, ref y, depth_gap, icon_size, gap, gapI, 0, sort_ico_size, true);
                });
                ScrollBar.SetVrSize(x, y, rect);
            }
            if (print && canPrint) Invalidate();
        }

        bool HasSub(TreeItemCollection? items)
        {
            if (items == null) return false;
            foreach (var it in items)
            {
                if (it.CanExpand) return true;
            }
            return false;
        }
        void TestSub(ref List<TreeItem> dir, TreeItemCollection? items)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                if (it.CanExpand)
                {
                    dir.Add(it);
                    TestSub(ref dir, it.items);
                }
            }
        }

        void ChangeList(Canvas g, Rectangle rect, TreeItem? Parent, TreeItemCollection? items, bool has_sub, ref int x, ref int y, int depth_gap, int icon_size, int gap, int gapI, int depth, int sort_ico_size, bool expand)
        {
            if (items == null) return;
            int i = 0;
            foreach (var it in items)
            {
                it.Index = i;
                i++;
                it.PARENT = this;
                it.ParentItem = Parent;
                if (it.Visible)
                {
                    it.SetRect(g, Font, depth, checkable, blockNode, has_sub, 0, y, rect.Width, depth_gap, icon_size, gap, sort_ico_size);
                    if (expand)
                    {
                        if (it.subtxt_rect.Right > x) x = it.subtxt_rect.Right;
                        else if (it.txt_rect.Right > x) x = it.txt_rect.Right;
                    }
                    y += it.txt_rect.Height + gapI;
                    if (it.CanExpand)
                    {
                        if (it.ExpandThread && it.ExpandProg > 0)
                        {
                            if (it.ExpandHeightTMP.HasValue)
                            {
                                it.ExpandRHeight = (int)(it.ExpandHeightTMP.Value * it.ExpandProg);
                                y += it.ExpandRHeight;
                            }
                            else
                            {
                                int y_item = y;
                                ChangeList(g, rect, it, it.items, has_sub, ref x, ref y, depth_gap, icon_size, gap, gapI, depth + 1, sort_ico_size, expand && it.Expand);
                                it.SubY = y_item - gapI / 2;
                                it.SubHeight = y - y_item;
                                it.ExpandHeightTMP = it.ExpandHeight = y - y_item;
                                it.ExpandRHeight = (int)(it.ExpandHeight * it.ExpandProg);
                                y = y_item + it.ExpandRHeight;
                            }
                        }
                        else if (it.Expand)
                        {
                            int y_item = y;
                            ChangeList(g, rect, it, it.items, has_sub, ref x, ref y, depth_gap, icon_size, gap, gapI, depth + 1, sort_ico_size, expand && it.Expand);
                            it.SubY = y_item - gapI / 2;
                            it.SubHeight = y - y_item;
                            it.ExpandHeight = y - y_item;
                            it.ExpandRHeight = it.ExpandHeight;
                            y = y_item + it.ExpandRHeight;
                        }
                    }
                    if (it.Loading && it.ThreadLoading == null) it.StartLoading(this);
                }
            }
        }

        #region 虚拟行

        List<TreeItem>? _flatListT;
        List<TreeItem>? _flatList;
        int _virtualRowHeight;
        List<TreeItem>? BuildFlatList(TreeItem? parent, TreeItemCollection? items, int depth)
        {
            if (items == null) return null;
            int i = 0;
            var list = new List<TreeItem>(items.Count);
            foreach (var it in items)
            {
                it.PARENT = this;
                it.ParentItem = parent;
                it.Index = i++;
                if (it.Visible)
                {
                    it.show = true;
                    it.Depth = depth;
                    list.Add(it);
                    if (it.CanExpand && (it.Expand || it.ExpandThread))
                    {
                        var list_tmp = BuildFlatList(it, it.items, depth + 1);
                        if (list_tmp == null) continue;
                        list.AddRange(list_tmp);
                    }
                }
            }
            return list;
        }

        public virtual void OnShowXChanged(bool value) { }
        public virtual void OnShowYChanged(bool value) { }
        public virtual void OnValueXChanged(int value) { }
        public virtual void OnValueYChanged(int value)
        {
            if (virtualMode) ChangeList(true);
        }

        #endregion

        #endregion

        #region 渲染

        float check_radius = 0F;
        public Tree()
        {
            ScrollBar = new ScrollBar(this, true, true);
        }

        protected override void OnDraw(DrawEventArgs e)
        {
            if (items == null || items.Count == 0)
            {
                if (Empty) e.Canvas.PaintEmpty(e.Rect, Font, fore ?? Colour.Text.GetSymbol(ColorScheme, "emptyFore", nameof(Tree), Name), EmptyText, EmptyImage, 0);
                base.OnDraw(e);
                return;
            }
            var g = e.Canvas;
            int sx = ScrollBar.ValueX, sy = ScrollBarRealY;
            g.TranslateTransform(-sx, -sy);
            bool enable = Enabled;
            float _radius = radius * Dpi;
            using (var brush_fore = new SolidBrush(fore ?? Colour.TextBase.Get(ColorScheme, nameof(Tree), Name)))
            using (var brush_fore_active = new SolidBrush(ForeActive ?? Colour.Primary.Get(ColorScheme, nameof(Tree), Name)))
            using (var brush_hover = new SolidBrush(BackHover ?? Colour.FillSecondary.Get(ColorScheme, nameof(Tree), Name)))
            using (var brush_active = new SolidBrush(BackActive ?? Colour.PrimaryBg.Get(ColorScheme, nameof(Tree), Name)))
            using (var brush_TextTertiary = new SolidBrush(Colour.TextTertiary.GetSymbol(ColorScheme, "subFore", nameof(Tree), Name)))
            {
                if (virtualMode)
                {
                    if (_flatList == null) return;
                    SetShowItem(e.Rect, sx, sy, _flatList, true);
                    int tx = -sx, ty = -sy;
                    foreach (var it in _flatList) PaintItem(g, it, tx, ty, brush_fore, brush_fore_active, brush_hover, brush_active, brush_TextTertiary, _radius, sx, sy, enable);
                }
                else
                {
                    SetShowItem(e.Rect, sx, sy, items, true);
                    PaintItem(g, e.Rect, -sx, -sy, sx, sy, items, brush_fore, brush_fore_active, brush_hover, brush_active, brush_TextTertiary, _radius, enable);
                }
                if (IsDragging && dragBody != null) PaintDragFeedback(g, dragBody, _radius);
            }
            g.ResetTransform();
            ScrollBar.Paint(g, ColorScheme);
            base.OnDraw(e);
        }
        bool SetShowItem(Rectangle rect, int sx, int sy, IList<TreeItem> items, bool def)
        {
            int count = 0;
            foreach (var it in items)
            {
                if (it.items != null && it.items.Count > 0) it.showExpand = SetShowItem(rect, sx, sy, it.items, it.Expand || it.ExpandThread);
                if (it.Visible)
                {
                    it.show = def && rect.IsItemVisibleExpand(sx, sy, it.rect_all, it.Expand, it.SubHeight);
                    if (it.show) count++;
                }
                else it.show = it.showExpand = false;
            }
            return count > 0;
        }

        bool PaintItem(Canvas g, Rectangle rect, int tx, int ty, int sx, int sy, TreeItemCollection items, SolidBrush fore, SolidBrush fore_active, SolidBrush hover, SolidBrush active, SolidBrush brushTextTertiary, float radius, bool enable)
        {
            int count = 0;
            foreach (var it in items)
            {
                if (it.show)
                {
                    count++;
                    PaintItem(g, it, tx, ty, fore, fore_active, hover, active, brushTextTertiary, radius, sx, sy, enable);
                    PaintItemExpand(g, rect, tx, ty, sx, sy, it, fore, fore_active, hover, active, brushTextTertiary, radius, enable);
                }
                else if (it.showExpand) PaintItemExpand(g, rect, tx, ty, sx, sy, it, fore, fore_active, hover, active, brushTextTertiary, radius, enable);
            }
            return count == 0;
        }
        void PaintItemExpand(Canvas g, Rectangle rect, int tx, int ty, int sx, int sy, TreeItem it, SolidBrush fore, SolidBrush fore_active, SolidBrush hover, SolidBrush active, SolidBrush brushTextTertiary, float radius, bool enable)
        {
            if ((it.Expand || it.ExpandThread) && it.items != null && it.items.Count > 0)
            {
                if (it.ExpandThread)
                {
                    if (it.ExpandTemp == null)
                    {
                        if (it.ExpandHeight == 0) return;
                        it.ExpandTemp = new Bitmap(rect.Width, it.ExpandHeight);
                        using (var g2 = Graphics.FromImage(it.ExpandTemp).HighLay(Dpi, true))
                        {
                            g2.TranslateTransform(tx, -it.rect.Bottom);
                            if (PaintItem(g2, rect, tx, -it.rect.Bottom, sx, sy, it.items, fore, fore_active, hover, active, brushTextTertiary, radius, enable))
                            {
                                it.ExpandTemp.Dispose();
                                it.ExpandTemp = null;
                            }
                        }
                    }
                    if (it.ExpandTemp == null) return;
                    g.Image(it.ExpandTemp, new Rectangle(rect.X + sx, it.rect.Bottom, it.ExpandTemp.Width, it.ExpandRHeight), it.ExpandTemp.Width, it.ExpandRHeight, it.ExpandProg);
                }
                else PaintItem(g, rect, tx, ty, sx, sy, it.items, fore, fore_active, hover, active, brushTextTertiary, radius, enable);
            }
        }

        readonly FormatFlags s_c = FormatFlags.Center | FormatFlags.EllipsisCharacter;
        void PaintItem(Canvas g, TreeItem item, int tx, int ty, SolidBrush fore, SolidBrush fore_active, SolidBrush hover, SolidBrush active, SolidBrush brushTextTertiary, float radius, int sx, int sy, bool enable)
        {
            if (item.Select)
            {
                PaintBack(g, active, item.rect, radius);
                if (item.CanExpand) PaintArrow(g, item, tx, ty, fore_active, sx, sy);
                PaintItemText(g, item, fore_active, brushTextTertiary);
            }
            else
            {
                if (item.Back.HasValue)
                {
                    using (var brush = new SolidBrush(item.Back.Value))
                    {
                        PaintBack(g, brush, item.rect, radius);
                    }
                }

                if (item.AnimationHover)
                {
                    using (var brush = new SolidBrush(Helper.ToColorN(item.AnimationHoverValue, hover.Color)))
                    {
                        PaintBack(g, brush, item.rect, radius);
                    }
                }
                else if (item.Hover && !IsDragging) PaintBack(g, hover, item.rect, radius);
                if (item.CanExpand) PaintArrow(g, item, tx, ty, fore, sx, sy);
                if (enable && item.Enabled) PaintItemText(g, item, fore, brushTextTertiary);
                else
                {
                    using (var brush = new SolidBrush(Colour.TextQuaternary.Get(ColorScheme, nameof(Tree), Name)))
                    {
                        PaintItemText(g, item, brush, brushTextTertiary);
                    }
                }
            }
            if (Draggable && DragHandleVisible && item.handle_rect.Width > 0 && enable && item.Enabled) g.Svg(SvgDb.IcoTableColumnSort, item.handle_rect, fore.Color);
            if (checkable && item.Checkable)
            {
                using (var path_check = Helper.RoundPath(item.check_rect, check_radius))
                {
                    var bor2 = 2F * Dpi;
                    if (enable && item.Enabled)
                    {
                        if (item.AnimationCheck)
                        {
                            var alpha = 255 * item.AnimationCheckValue;

                            if (item.CheckState == CheckState.Indeterminate || (item.checkStateOld == CheckState.Indeterminate && !item.Checked))
                            {
                                g.Draw(Colour.BorderColor.Get(ColorScheme, nameof(Tree), Name), bor2, path_check);
                                g.Fill(Helper.ToColor(alpha, Colour.Primary.Get(ColorScheme, nameof(Tree), Name)), Checkbox.PaintBlock(item.check_rect));
                            }
                            else
                            {
                                float dot = item.check_rect.Width * 0.3F;

                                g.Fill(Helper.ToColor(alpha, Colour.Primary.Get(ColorScheme, nameof(Tree), Name)), path_check);
                                g.DrawLines(Helper.ToColor(alpha, Colour.BgBase.Get(ColorScheme, nameof(Tree), Name)), 3F * Dpi, PaintArrow(item.check_rect));

                                if (item.Checked)
                                {
                                    float max = item.check_rect.Height + item.check_rect.Height * item.AnimationCheckValue, alpha2 = 100 * (1F - item.AnimationCheckValue);
                                    using (var brush = new SolidBrush(Helper.ToColor(alpha2, Colour.Primary.Get(ColorScheme, nameof(Tree), Name))))
                                    {
                                        g.FillEllipse(brush, new RectangleF(item.check_rect.X + (item.check_rect.Width - max) / 2F, item.check_rect.Y + (item.check_rect.Height - max) / 2F, max, max));
                                    }
                                }
                                g.Draw(Colour.Primary.Get(ColorScheme, nameof(Tree), Name), 2F * Dpi, path_check);
                            }
                        }
                        else if (item.CheckState == CheckState.Indeterminate)
                        {
                            g.Draw(Colour.BorderColor.Get(ColorScheme, nameof(Tree), Name), bor2, path_check);
                            g.Fill(Colour.Primary.Get(ColorScheme, nameof(Tree), Name), Checkbox.PaintBlock(item.check_rect));
                        }
                        else if (item.Checked)
                        {
                            g.Fill(Colour.Primary.Get(ColorScheme, nameof(Tree), Name), path_check);
                            g.DrawLines(Colour.BgBase.Get(ColorScheme, nameof(Tree), Name), bor2, PaintArrow(item.check_rect));
                        }
                        else g.Draw(Colour.BorderColor.Get(ColorScheme, nameof(Tree), Name), bor2, path_check);
                    }
                    else
                    {
                        g.Fill(Colour.FillQuaternary.GetSymbol(ColorScheme, "bgDisabled", nameof(Tree), Name), path_check);
                        if (item.CheckState == CheckState.Indeterminate) g.Fill(Colour.TextQuaternary.GetSymbol(ColorScheme, "foreDisabled", nameof(Tree), Name), Checkbox.PaintBlock(item.check_rect));
                        else if (item.Checked) g.DrawLines(Colour.TextQuaternary.GetSymbol(ColorScheme, "foreDisabled", nameof(Tree), Name), bor2, PaintArrow(item.check_rect));
                        g.Draw(Colour.BorderColorDisable.GetSymbol(ColorScheme, "borderColorDisabled", nameof(Tree), Name), bor2, path_check);
                    }
                }
            }
            item.PaintBadge(Font, item.rect, g, ColorScheme, Name);
        }
        void PaintItemText(Canvas g, TreeItem item, SolidBrush fore, SolidBrush brushTextTertiary)
        {
            Color color = fore.Color;
            if (item.Fore.HasValue)
            {
                color = item.Fore.Value;
                g.DrawText(item.Text, Font, color, item.txt_rect, s_c);
            }
            else g.DrawText(item.Text, Font, fore, item.txt_rect, s_c);
            if (item.SubTitle != null)
            {
                if (item.ForeSub.HasValue) g.DrawText(item.SubTitle, Font, item.ForeSub.Value, item.subtxt_rect, s_c);
                else g.DrawText(item.SubTitle, Font, brushTextTertiary, item.subtxt_rect, s_c);
            }
            if (item.Loading)
            {
                if (item.ico_rect.Height > 0)
                {
                    float loading_size = item.ico_rect.Height * .14F;
                    var bor3 = 3F * Dpi;
                    g.DrawEllipse(Colour.Fill.Get(nameof(Tree), Name), bor3, item.ico_rect);
                    using (var pen = new Pen(color, loading_size))
                    {
                        pen.StartCap = pen.EndCap = LineCap.Round;
                        g.DrawArc(pen, item.ico_rect, item.AnimationLoadingValue, 100);
                    }
                }
            }
            else
            {
                if (item.Icon != null) g.Image(item.Icon, item.ico_rect);
                if (item.IconSvg != null) g.Svg(item.IconSvg, item.ico_rect, color);
            }

        }

        internal PointF[] PaintArrow(RectangleF rect)
        {
            float size = rect.Height * 0.15F, size2 = rect.Height * 0.2F, size3 = rect.Height * 0.26F;
            return new PointF[] {
                new PointF(rect.X+size,rect.Y+rect.Height/2),
                new PointF(rect.X+rect.Width*0.4F,rect.Y+(rect.Height-size3)),
                new PointF(rect.X+rect.Width-size2,rect.Y+size2),
            };
        }

        void PaintArrow(Canvas g, TreeItem item, int tx, int ty, SolidBrush color, int sx, int sy)
        {
            using (var pen = new Pen(color, 2F))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;

                if (item.ExpandThread) PaintArrow(g, item, tx, ty, pen, sx, sy, -90F + (90F * item.ExpandProg));
                else if (item.Expand) g.DrawLines(pen, item.arrow_rect.TriangleLinesVertical(-1, .4F));
                else PaintArrow(g, item, tx, ty, pen, sx, sy, -90F);
            }
        }

        void PaintArrow(Canvas g, TreeItem item, int tx, int ty, Pen pen, int sx, int sy, float rotate)
        {
            int size_arrow = item.arrow_rect.Width / 2;
            g.TranslateTransform(item.arrow_rect.X + size_arrow, item.arrow_rect.Y + size_arrow);
            g.RotateTransform(rotate);
            g.DrawLines(pen, new Rectangle(-size_arrow, -size_arrow, item.arrow_rect.Width, item.arrow_rect.Height).TriangleLinesVertical(-1, .4F));
            g.ResetTransform();
            g.TranslateTransform(tx, ty);
        }

        void PaintBack(Canvas g, SolidBrush brush, Rectangle rect, float radius)
        {
            if (round || radius > 0)
            {
                using (var path = rect.RoundPath(radius, round))
                {
                    g.Fill(brush, path);
                }
            }
            else g.Fill(brush, rect);
        }

        /// <summary>
        /// 拖拽视觉反馈：源节点高亮 + 目标插入指示线 / 包含提示（由单一 Mode 驱动，分支互斥）
        /// </summary>
        void PaintDragFeedback(Canvas g, TreeDragHeader dragBody, float radius)
        {
            using (var brush_drag = new SolidBrush(Colour.FillSecondary.Get(ColorScheme, nameof(Tree), Name)))
            {
                g.Fill(brush_drag, dragBody.Item.rect);
            }
            var target = dragBody.Target;
            if (target == null || !dragBody.Mode.HasValue) return;
            if (dragBody.Mode == TreeDropMode.Into)
            {
                using (var brush = new SolidBrush(Colour.FillSecondary.Get(ColorScheme, nameof(Tree), Name)))
                {
                    g.Fill(brush, new Rectangle(0, target.rect.Y, ClientRectangle.Width, target.rect.Height));
                }
            }
            else
            {
                int sp = (int)(2 * Dpi);
                int y = dragBody.Mode == TreeDropMode.Before ? target.rect.Y - sp : target.rect.Bottom - sp;
                using (var brush_split = new SolidBrush(Colour.BorderColor.Get(ColorScheme, nameof(Tree), Name)))
                {
                    g.Fill(brush_split, new Rectangle(0, y, ClientRectangle.Width, sp * 2));
                }
            }
        }

        #endregion

        #region 鼠标

        TreeItem? MDown;
        TreeDragHeader? dragBody;
        AnimationTask? ThreadDragExpand;
        int mouseClicks = 0;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            mouseClicks = e.Clicks;
            MDown = null;
            dragBody = null;
            if (ScrollBar.MouseDownY(e.X, e.Y) && ScrollBar.MouseDownX(e.X, e.Y))
            {
                if (items == null || items.Count == 0) return;
                bool doubleClick = mouseClicks > 1;
                OnTouchDown(e.X, e.Y);
                if (virtualMode && _flatList != null)
                {
                    int sx = e.X + ScrollBar.ValueX, sy = e.Y + ScrollBarRealY;
                    foreach (var it in _flatList)
                    {
                        if (IMouseDown(e, it, sx, sy, false, doubleClick)) return;
                    }
                }
                else
                {
                    int sx = e.X + ScrollBar.ValueX, sy = e.Y + ScrollBar.ValueY;
                    foreach (var it in items)
                    {
                        if (IMouseDown(e, it, sx, sy, true, doubleClick)) return;
                    }
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (dragBody != null && dragBody.Hand)
            {
                var drag = dragBody;
                dragBody = null;
                MDown = null;
                ScrollBar.MouseUpY();
                ScrollBar.MouseUpX();
                OnTouchUp();
                if (Capture) Capture = false;
                SetCursor(false);
                DragUp(drag, e);
                return;
            }
            dragBody = null;
            if (ScrollBar.MouseUpY() && ScrollBar.MouseUpX() && OnTouchUp())
            {
                bool doubleClick = mouseClicks > 1;
                if (items == null || items.Count == 0 || MDown == null)
                {
                    if (doubleClick) OnNonNodeMouseDoubleClick(e);
                    else OnNonNodeMouseClick(e);
                    return;
                }
                if (virtualMode && _flatList != null)
                {
                    int sx = e.X + ScrollBar.ValueX, sy = e.Y + ScrollBarRealY;
                    foreach (var it in _flatList)
                    {
                        if (IMouseUp(e, it, MDown, sx, sy, false, doubleClick)) return;
                    }
                    if (doubleClick) OnNonNodeMouseDoubleClick(e);
                    else OnNonNodeMouseClick(e);
                }
                else
                {
                    int sx = e.X + ScrollBar.ValueX, sy = e.Y + ScrollBar.ValueY;
                    foreach (var it in items)
                    {
                        if (IMouseUp(e, it, MDown, sx, sy, true, doubleClick)) return;
                    }
                    if (doubleClick) OnNonNodeMouseDoubleClick(e);
                    else OnNonNodeMouseClick(e);
                }
            }
        }

        bool IMouseDown(MouseEventArgs e, TreeItem item, int x, int y, bool forsub, bool doubleClick)
        {
            try
            {
                var down = item.Contains(x, y, checkable, blockNode);
                if (down > 0)
                {
                    MDown = item;
                    if (Draggable && !doubleClick && e.Button == MouseButtons.Left && down == TreeCType.Item) dragBody = new TreeDragHeader(e.X, e.Y, item);
                    OnNodeMouseDown(item, item.Rect("Text", ScrollBar.ValueX, ScrollBarRealY), down, e);
                    return true;
                }
                if (forsub && item.CanExpand && item.Expand)
                {
                    foreach (var sub in item.items!)
                    {
                        if (IMouseDown(e, sub, x, y, forsub, doubleClick)) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        bool _multiple = false;
        TreeItem? shift_index;
        bool IMouseUp(MouseEventArgs e, TreeItem item, TreeItem MDown, int x, int y, bool forsub, bool doubleClick)
        {
            try
            {
                bool can = item.CanExpand;
                if (MDown == item)
                {
                    var down = item.Contains(x, y, checkable, blockNode);
                    if (down > 0)
                    {
                        if (e.Button == MouseButtons.Left)
                        {
                            if (down == TreeCType.Check && item.Enabled)
                            {
                                if (CheckStrictly)
                                {
                                    bool targetChecked = ShouldCheckTarget(item);
                                    item.CheckState = SetCheck(item, targetChecked);
                                    SetCheckStrictly(item.ParentItem);
                                }
                                else item.Checked = !item.Checked;
                            }
                            else if (down == TreeCType.Arrow && can) item.Expand = !item.Expand;
                            else
                            {
                                if (doubleClick && can) item.Expand = !item.Expand;
                                else
                                {
                                    selectItem = item;
                                    if (Multiple && ModifierKeys.HasFlag(Keys.Shift))
                                    {
                                        _multiple = true;
                                        if (shift_index == null) item.SetSelect();
                                        else
                                        {
                                            if (item == shift_index) item.SetSelect();
                                            else if (shift_index.rect.Y > item.rect.Y) SetSelects(items!, item, shift_index);
                                            else SetSelects(items!, shift_index, item);
                                        }
                                    }
                                    else if (Multiple && ModifierKeys.HasFlag(Keys.Control))
                                    {
                                        _multiple = true;
                                        item.SetSelect();
                                    }
                                    else
                                    {
                                        if (_multiple)
                                        {
                                            _multiple = false;
                                            if (item.Select) USelect(false);
                                            item.Select = true;
                                        }
                                        else item.Select = true;
                                    }
                                    shift_index = item;
                                    OnSelectChanged(item, item.Rect("Text", ScrollBar.ValueX, ScrollBarRealY), down, e);
                                    Invalidate();
                                }
                            }
                        }
                        OnNodeMouseUp(item, item.Rect("Text", ScrollBar.ValueX, ScrollBarRealY), down, e);
                        if (doubleClick) OnNodeMouseDoubleClick(item, item.Rect("Text", ScrollBar.ValueX, ScrollBarRealY), down, e);
                        else OnNodeMouseClick(item, item.Rect("Text", ScrollBar.ValueX, ScrollBarRealY), down, e);
                    }
                    return true;
                }
                if (forsub && can && item.Expand)
                {
                    foreach (var sub in item.items!)
                    {
                        if (IMouseUp(e, sub, MDown, x, y, forsub, doubleClick)) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        bool SetSelects(TreeItemCollection items, TreeItem first, TreeItem last)
        {
            bool start = false;
            return SetSelects(items, first, last, ref start);
        }
        bool SetSelects(TreeItemCollection items, TreeItem first, TreeItem last, ref bool start)
        {
            foreach (var it in items)
            {
                if (last == it)
                {
                    it.SetSelect();
                    return true;
                }
                else if (first == it) start = true;
                if (start) it.SetSelect();
                if (it.items != null && it.items.Count > 0)
                {
                    if (SetSelects(it.items, first, last, ref start)) return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 获取当前节点是否该被选中
        /// </summary>
        bool ShouldCheckTarget(TreeItem item)
        {
            if (item.items == null || item.items.Count == 0) return !item.Checked;
            bool hasUncheckedItem = false;
            foreach (var sub in item.items)
            {
                if (sub.items != null && sub.items.Count > 0) return ShouldCheckTarget(sub);
                if (sub.Enabled)
                {
                    if (!sub.Checked)
                    {
                        hasUncheckedItem = true;
                        return true;
                    }
                }
            }
            return hasUncheckedItem;
        }

        /// <summary>
        /// 反选节点
        /// </summary>
        CheckState ReverseCheck(TreeItem item)
        {
            // 处理叶子节点
            if (item.items == null || item.items.Count == 0)
            {
                item.Checked = !item.Checked;
                return item.CheckState;
            }

            // 处理子节点
            foreach (var sub in item.items)
            {
                // 递归处理子节点
                if (sub.items != null && sub.items.Count > 0) sub.CheckState = ReverseCheck(sub);
                // 对于叶子节点，切换选中状态
                else if (sub.Enabled) sub.Checked = !sub.Checked;
            }

            // 检查所有子节点最终状态是否一致
            CheckState? firstState = null;
            bool allSame = true;
            foreach (var sub in item.items)
            {
                if (!firstState.HasValue) firstState = sub.CheckState;
                else if (sub.CheckState != firstState.Value)
                {
                    allSame = false;
                    break;
                }
            }

            if (allSame) return firstState ?? CheckState.Unchecked;
            return CheckState.Indeterminate;
        }

        public CheckState SetCheck(TreeItem item, bool value)
        {
            bool hasDisabledNodes = false;
            if (item.items != null && item.items.Count > 0)
            {
                bool disabledCheckChanged = false;
                CheckState? lastDisabledState = null;
                int itemCount = item.items.Count;
                foreach (var it in item.items)
                {
                    if (it.Enabled)
                    {
                        // 启用节点：设置状态并递归
                        var childResult = SetCheck(it, value);
                        it.CheckState = childResult;
                        if (childResult == CheckState.Indeterminate) hasDisabledNodes = true;
                    }
                    else
                    {
                        itemCount--;
                        // 检查状态是否发生变化
                        if (lastDisabledState.HasValue)
                        {
                            if (it.CheckState != lastDisabledState.Value) disabledCheckChanged = true;
                        }
                        else lastDisabledState = it.CheckState;

                        // 当前为禁用节点，检查其当前状态是否与目标一致
                        if ((value && !it.Checked) || (!value && it.Checked)) hasDisabledNodes = true;
                    }
                }
                if (itemCount == 0 && lastDisabledState.HasValue) return disabledCheckChanged ? CheckState.Indeterminate : lastDisabledState.Value;
            }
            return hasDisabledNodes ? CheckState.Indeterminate : (value ? CheckState.Checked : CheckState.Unchecked);
        }

        public void SetCheckStrictly(TreeItem? item)
        {
            if (item == null) return;
            if (item.items == null)
            {
                item.CheckState = CheckState.Unchecked;
                SetCheckStrictly(item.ParentItem);
                return;
            }
            int count = 0, check_all_count = 0, check_count = 0;
            foreach (var sub in item.items)
            {
                if (sub.Checkable)
                {
                    count++;
                    if (sub.CheckState == CheckState.Checked)
                    {
                        check_count++;
                        check_all_count++;
                    }
                    else if (sub.CheckState == CheckState.Indeterminate) check_all_count++;
                }
            }
            if (check_all_count > 0) item.CheckState = check_count == count ? CheckState.Checked : CheckState.Indeterminate;
            else item.CheckState = CheckState.Unchecked;
            SetCheckStrictly(item.ParentItem);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (Draggable && dragBody != null)
            {
                if (dragBody.Hand)
                {
                    DragMove(e.X, e.Y, dragBody);
                    SetCursor(CursorType.SizeAll);
                    return;
                }
                else
                {
                    int cx = e.X - dragBody.Ox, cy = e.Y - dragBody.Oy;
                    int threshold = (int)(Config.TouchThreshold * Dpi);
                    if (Math.Abs(cx) > threshold || Math.Abs(cy) > threshold)
                    {
                        if (CanDragNode(dragBody.Item))
                        {
                            dragBody.Hand = true;
                            Capture = true;
                            SetCursor(CursorType.SizeAll);
                            DragMove(e.X, e.Y, dragBody);
                            Invalidate();
                            return;
                        }
                        else dragBody = null;
                    }
                }
            }
            if (ScrollBar.MouseMoveY(e.X, e.Y) && ScrollBar.MouseMoveX(e.X, e.Y))
            {
                if (items == null || items.Count == 0) return;
                if (OnTouchMove(e.X, e.Y))
                {
                    try
                    {
                        int hand = 0;
                        bool onHandle = false;
                        if (virtualMode && _flatList != null)
                        {
                            int sx = e.X + ScrollBar.ValueX, sy = e.Y + ScrollBarRealY;
                            foreach (var it in _flatList) IMouseMove(it, true, sx, sy, ref hand, ref onHandle, false);
                        }
                        else
                        {
                            int sx = e.X + ScrollBar.ValueX, sy = e.Y + ScrollBar.ValueY;
                            foreach (var it in items) IMouseMove(it, true, sx, sy, ref hand, ref onHandle, true);
                        }
                        if (onHandle) SetCursor(CursorType.SizeAll);
                        else SetCursor(hand > 0);
                    }
                    catch { }
                }
            }
            else ILeave();
        }

        void IMouseMove(TreeItem item, bool expend, int x, int y, ref int hand, ref bool onHandle, bool forsub)
        {
            if (item.show)
            {
                if (expend && item.Contains(x, y, checkable, blockNode) > 0) hand++;
                if (item.handle_rect.Width > 0 && item.handle_rect.Contains(x, y) && item.Enabled) onHandle = true;
                try
                {
                    if (forsub && item.items != null)
                    {
                        foreach (var sub in item.items.Safe)
                        {
                            IMouseMove(sub, item.Expand, x, y, ref hand, ref onHandle, forsub);
                        }
                    }
                }
                catch { }
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            ScrollBar.Leave();
            ILeave();
        }
        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            ScrollBar.Leave();
            ILeave();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            ScrollBar.MouseWheel(e);
            base.OnMouseWheel(e);
        }
        protected override bool OnTouchScrollX(int x, int y, int value) => ScrollBar.MouseWheelXCore(value);
        protected override bool OnTouchScrollY(int x, int y, int value) => ScrollBar.MouseWheelYCore(value);

        void ILeave()
        {
            SetCursor(false);
            if (items == null || items.Count == 0) return;
            try
            {
                int count = 0;
                foreach (var it in items)
                {
                    ILeave(it, ref count);
                }
                if (count > 0) Invalidate();
            }
            catch { }
        }
        void ILeave(TreeItem item, ref int count)
        {
            if (item.Hover) count++;
            item.Hover = false;
            if (item.items == null) return;
            foreach (var sub in item.items) ILeave(sub, ref count);
        }
        void IUSelect(TreeItem item)
        {
            item.Select = false;
            if (item.items == null) return;
            foreach (var sub in item.items) IUSelect(sub);
        }

        #region 拖拽

        internal bool IsDragging => Draggable && dragBody != null && dragBody.Hand;

        /// <summary>
        /// 源节点准入校验：禁用或不可见节点不可作为拖拽源
        /// </summary>
        internal bool CanDragNode(TreeItem item)
        {
            if (!item.Visible) return false;
            if (!item.Enabled) return false;
            return true;
        }

        /// <summary>
        /// 拖拽中目标三态命中：行高三等分划分 Before / After / Into
        /// </summary>
        void DragMove(int x, int y, TreeDragHeader dragBody)
        {
            if (x < 0 || x > Width || y < 0 || y > Height)
            {
                ClearDragTarget(dragBody);
                return;
            }
            int sx = x + ScrollBar.ValueX, sy = y + (virtualMode ? ScrollBarRealY : ScrollBar.ValueY);
            var hit = FindDragTarget(sy);
            if (hit == null || !CanDropOn(dragBody.Item, hit))
            {
                ClearDragTarget(dragBody);
                return;
            }
            int h = hit.rect.Height;
            if (h < 3) h = 3;
            int oneThird = h / 3;
            TreeDropMode mode;
            if (sy < hit.rect.Y + oneThird) mode = TreeDropMode.Before;
            else if (sy > hit.rect.Bottom - oneThird) mode = TreeDropMode.After;
            else mode = TreeDropMode.Into;

            // 归一化：相邻节点同父时，间隙处 After(上一节点) 与 Before(下一节点) 是同一插入位置，统一为 Before(下一节点)，消除等价双命中态；
            // 不同父时（如子节点后接主节点）保留 After / Before 两个独立命中态，便于放入上一节点之后
            if (mode == TreeDropMode.After)
            {
                var next = FindNextVisibleSibling(hit);
                if (next != null && CanDropOn(dragBody.Item, next) && ReferenceEquals(next.ParentItem, hit.ParentItem))
                {
                    hit = next;
                    mode = TreeDropMode.Before;
                }
            }

            if (dragBody.Target == hit && dragBody.Mode == mode) return;
            dragBody.Target = hit;
            dragBody.Mode = mode;
            Invalidate();
            UpdateDragExpandTimer(dragBody);
        }

        void ClearDragTarget(TreeDragHeader dragBody)
        {
            if (dragBody.Target != null || dragBody.Mode.HasValue)
            {
                ThreadDragExpand?.Dispose();
                ThreadDragExpand = null;
                dragBody.Target = null;
                dragBody.Mode = null;
                Invalidate();
            }
        }

        void UpdateDragExpandTimer(TreeDragHeader dragBody)
        {
            ThreadDragExpand?.Dispose();
            ThreadDragExpand = null;
            if (DragAutoExpandDelay > 0 && dragBody.Target != null && dragBody.Target.CanExpand && !dragBody.Target.Expand)
            {
                ThreadDragExpand = new AnimationTask(this, () =>
                {
                    if (dragBody == null || !dragBody.Hand) return false;
                    var target = dragBody.Target;
                    if (target == null || items == null) return false;
                    if (!ContainsItem(items, target)) return false;
                    if (!target.CanExpand || target.Expand) return false;
                    target.Expand = true;
                    return false;
                }, 1000, null, DragAutoExpandDelay);
            }
        }

        TreeItem? FindDragTarget(int sy)
        {
            TreeItem? hit = null;
            int minDist = int.MaxValue;
            if (virtualMode && _flatList != null)
            {
                foreach (var it in _flatList)
                {
                    if (!it.show || !it.Visible) continue;
                    int cy = it.rect.Y + it.rect.Height / 2;
                    int dist = Math.Abs(sy - cy);
                    if (dist < minDist)
                    {
                        minDist = dist;
                        hit = it;
                    }
                }
            }
            else if (items != null) FindDragTarget(items, sy, ref hit, ref minDist);
            if (hit != null && minDist > hit.rect.Height) return null;
            return hit;
        }

        void FindDragTarget(TreeItemCollection collection, int sy, ref TreeItem? hit, ref int minDist)
        {
            foreach (var it in collection)
            {
                if (!it.show || !it.Visible) continue;
                int cy = it.rect.Y + it.rect.Height / 2;
                int dist = Math.Abs(sy - cy);
                if (dist < minDist)
                {
                    minDist = dist;
                    hit = it;
                }
                if (it.CanExpand && it.Expand && it.items != null && it.items.Count > 0) FindDragTarget(it.items, sy, ref hit, ref minDist);
            }
        }

        /// <summary>
        /// 返回视觉顺序中 item 同级（含逐级向上回溯）的下一个可见节点，用于合并相邻间隙处的 After/Before 等价命中
        /// </summary>
        TreeItem? FindNextVisibleSibling(TreeItem item)
        {
            var cur = item;
            while (true)
            {
                var parent = cur.ParentItem;
                TreeItemCollection? list = parent != null ? parent.items : items;
                if (list != null)
                {
                    int i = list.IndexOf(cur);
                    for (int j = i + 1; j < list.Count; j++)
                    {
                        if (list[j].Visible) return list[j];
                    }
                }
                if (parent == null) return null;
                cur = parent;
            }
        }

        /// <summary>
        /// 目标合法性校验：不得为源节点自身，且祖先链不得包含源节点（防循环引用）
        /// </summary>
        bool CanDropOn(TreeItem source, TreeItem target)
        {
            if (target == source) return false;
            var p = target.ParentItem;
            while (p != null)
            {
                if (p == source) return false;
                p = p.ParentItem;
            }
            return true;
        }

        bool ContainsItem(TreeItemCollection? collection, TreeItem target)
        {
            if (collection == null) return false;
            foreach (var it in collection)
            {
                if (it == target) return true;
                if (it.items != null && it.items.Count > 0 && ContainsItem(it.items, target)) return true;
            }
            return false;
        }

        /// <summary>
        /// 松开处理：有效目标走 Commit（前置事件→迁移→完成事件），否则走 Cancel 恢复原状
        /// </summary>
        void DragUp(TreeDragHeader dragBody, MouseEventArgs e)
        {
            ThreadDragExpand?.Dispose();
            ThreadDragExpand = null;
            var item = dragBody.Item;
            var target = dragBody.Target;
            var mode = dragBody.Mode;
            dragBody.Target = null;
            dragBody.Mode = null;
            if (items == null || target == null || mode == null || item.PARENT != this || !ContainsItem(item.ParentItem != null ? item.ParentItem.items : items, item))
            {
                Invalidate();
                return;
            }

            // 逻辑位置（与视觉反馈一致）
            TreeItem? targetParent;
            TreeItemCollection targetCollection;
            if (mode == TreeDropMode.Into)
            {
                targetParent = target;
                targetCollection = target.Sub;
            }
            else
            {
                targetParent = target.ParentItem;
                if (targetParent != null)
                {
                    if (targetParent.items == null)
                    {
                        Invalidate();
                        return;
                    }
                    targetCollection = targetParent.items;
                }
                else targetCollection = items;
            }
            int targetIndex;
            if (mode == TreeDropMode.Before) targetIndex = targetCollection.IndexOf(target);
            else if (mode == TreeDropMode.After) targetIndex = targetCollection.IndexOf(target) + 1;
            else targetIndex = targetCollection.Count;

            // 前置事件（可取消），无人订阅时视为确认
            if (!OnDrop(item, targetParent, targetIndex, mode.Value))
            {
                Invalidate();
                return;
            }

            // 迁移（先移除 → 再定位目标当前索引 → 后插入）
            if (MoveDragNode(item, target, mode.Value, targetCollection, out int finalIndex))
            {
                ChangeList(true, true);
                OnDropDone(item, targetParent, finalIndex, mode.Value);
            }
            else Invalidate();
        }

        /// <summary>
        /// 迁移执行器：源节点及其后代整体迁移，状态（Expand/CheckState/Tag 等）随节点对象保持不变
        /// </summary>
        bool MoveDragNode(TreeItem item, TreeItem target, TreeDropMode mode, TreeItemCollection targetCollection, out int targetIndex)
        {
            targetIndex = -1;
            try
            {
                TreeItemCollection? sourceCollection;
                if (item.ParentItem != null) sourceCollection = item.ParentItem.items;
                else sourceCollection = items;
                if (sourceCollection == null || !sourceCollection.Contains(item)) return false;
                if (mode != TreeDropMode.Into && !targetCollection.Contains(target)) return false;

                // 先移除
                sourceCollection.Remove(item);

                // 再定位目标当前索引
                int d;
                if (mode == TreeDropMode.Into) d = targetCollection.Count;
                else
                {
                    d = targetCollection.IndexOf(target);
                    if (d < 0)
                    {
                        // 目标失效，尽力恢复源节点
                        int old = item.Index;
                        if (old > sourceCollection.Count) old = sourceCollection.Count;
                        sourceCollection.Insert(old, item);
                        return false;
                    }
                    if (mode == TreeDropMode.After) d += 1;
                }

                // 后插入
                targetCollection.Insert(d, item);
                targetIndex = d;
                return true;
            }
            catch { return false; }
        }

        #endregion

        #endregion

        #region 键盘

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            var r = base.ProcessCmdKey(ref msg, keyData);
            switch (keyData)
            {
                case Keys.Up:
                    if (selectItem == null)
                    {
                        if (items != null)
                        {
                            Select(items[0]);
                            return true;
                        }
                    }
                    else if (FindUp(selectItem)) return true;
                    break;
                case Keys.Down:
                    if (selectItem == null)
                    {
                        if (items != null)
                        {
                            Select(items[items.Count - 1]);
                            return true;
                        }
                    }
                    else if (FindDown(selectItem)) return true;
                    break;
                case Keys.Left:
                    if (selectItem != null && FindLeft(selectItem)) return true;
                    break;
                case Keys.Right:
                    if (selectItem != null && FindRight(selectItem)) return true;
                    break;
                case Keys.Enter:
                    if (selectItem != null)
                    {
                        var item = selectItem;
                        if (item.CanExpand) item.Expand = !item.Expand;
                        else Select(item);
                    }
                    break;
            }
            return r;
        }

        bool FindUp(TreeItem item)
        {
            var p1 = item.ParentItem;
            if (p1 == null)
            {
                int index = items!.IndexOf(item) - 1;
                if (index >= 0)
                {
                    Select(items[index]);
                    return true;
                }
            }
            else
            {
                int index = p1.items!.IndexOf(item) - 1;
                if (index >= 0) Select(FindUpExpand(p1.items[index]));
                else Select(p1);
                return true;
            }
            return false;
        }
        TreeItem FindUpExpand(TreeItem it)
        {
            if (it.CanExpand && it.Expand) return FindUpExpand(it.items![it.items.Count - 1]);
            return it;
        }
        bool FindDown(TreeItem item, bool canex = true)
        {
            if (canex && item.CanExpand && item.Expand)
            {
                Select(item.items![0]);
                return true;
            }
            var p1 = item.ParentItem;
            if (p1 == null)
            {
                int index = items!.IndexOf(item) + 1;
                if (index < items.Count)
                {
                    Select(items[index]);
                    return true;
                }
            }
            else
            {
                int index = p1.items!.IndexOf(item) + 1;
                if (index < p1.items.Count)
                {
                    Select(p1.items[index]);
                    return true;
                }
                else
                {
                    if (p1.ParentItem == null)
                    {
                        var sub = items!;
                        int index2 = sub.Count + 1;
                        if (index2 < sub.Count)
                        {
                            var r = FindDown(sub[sub.Count + 1]);
                            if (r) return true;
                        }
                        else
                        {
                            var r = FindDown(p1, false);
                            if (r) return true;
                        }
                    }
                    else
                    {
                        var sub = p1.ParentItem.items!;
                        int index2 = sub.Count + 1;
                        if (index2 < sub.Count)
                        {
                            var r = FindDown(sub[index2]);
                            if (r) return true;
                        }
                        else
                        {
                            var r = FindDown(p1, false);
                            if (r) return true;
                        }
                    }
                }
            }
            return false;
        }

        bool FindLeft(TreeItem item)
        {
            if (item.CanExpand && item.Expand) item.Expand = false;
            return true;
        }
        bool FindRight(TreeItem item)
        {
            if (item.CanExpand && !item.Expand) item.Expand = true;
            return true;
        }

        #endregion

        #region 方法

        #region 选择指定项

        /// <summary>
        /// 选择指定项
        /// </summary>
        public bool Select(TreeItem item, bool focus = true) => Select(items, item, null, focus);

        bool Select(TreeItemCollection? items, TreeItem item, List<TreeItem>? list, bool focus)
        {
            if (items == null || items.Count == 0) return false;
            if (list == null)
            {
                foreach (var it in items)
                {
                    if (it == item)
                    {
                        Select(it, list, focus);
                        return true;
                    }
                    if (it.Expand)
                    {
                        if (Select(it.items, item, null, focus)) return true;
                    }
                    else
                    {
                        if (Select(it.items, item, new List<TreeItem>() { it }, focus)) return true;
                    }
                }
            }
            else
            {
                foreach (var it in items)
                {
                    if (it == item)
                    {
                        Select(it, list, focus);
                        return true;
                    }
                    var list_nb = new List<TreeItem>(list);
                    if (!it.Expand) list_nb.Add(it);
                    if (Select(it.items, item, list_nb, focus)) return true;
                }
            }
            return false;
        }
        void Select(TreeItem it, List<TreeItem>? list, bool focus)
        {
            if (selectItem == it)
            {
                if (focus) Focus(it);
                return;
            }
            int count = 0, excount = 0;
            if (list != null)
            {
                foreach (var sub in list)
                {
                    if (sub.ISetExpand(true))
                    {
                        count++;
                        excount++;
                    }
                }
            }
            selectItem = it;
            it.SetSelectNR(true);
            if (count > 0) ChangeList(true, excount > 0);
            else Invalidate();
            OnSelectChanged(it, it.Rect("Text", ScrollBar.ValueX, ScrollBarRealY), TreeCType.None, new MouseEventArgs(MouseButtons.None, 0, 0, 0, 0));
            if (focus) Focus(it);
        }

        /// <summary>
        /// 选择指定项（ID）
        /// </summary>
        public bool SelectID(string id, bool focus = true) => SelectID(items, id, null, focus);

        bool SelectID(TreeItemCollection? items, string id, List<TreeItem>? list, bool focus)
        {
            if (items == null || items.Count == 0) return false;
            if (list == null)
            {
                foreach (var it in items)
                {
                    if (it.ID == id)
                    {
                        Select(it, list, focus);
                        return true;
                    }
                    if (it.Expand)
                    {
                        if (SelectID(it.items, id, null, focus)) return true;
                    }
                    else
                    {
                        if (SelectID(it.items, id, new List<TreeItem>() { it }, focus)) return true;
                    }
                }
            }
            else
            {
                foreach (var it in items)
                {
                    if (it.ID == id)
                    {
                        Select(it, list, focus);
                        return true;
                    }
                    var list_nb = new List<TreeItem>(list);
                    if (!it.Expand) list_nb.Add(it);
                    if (SelectID(it.items, id, list_nb, focus)) return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 选择指定项（Name）
        /// </summary>
        public bool SelectName(string name, bool focus = true) => SelectName(items, name, null, focus);

        bool SelectName(TreeItemCollection? items, string name, List<TreeItem>? list, bool focus)
        {
            if (items == null || items.Count == 0) return false;
            if (list == null)
            {
                foreach (var it in items)
                {
                    if (it.Name == name)
                    {
                        Select(it, list, focus);
                        return true;
                    }
                    if (it.Expand)
                    {
                        if (SelectName(it.items, name, null, focus)) return true;
                    }
                    else
                    {
                        if (SelectName(it.items, name, new List<TreeItem>() { it }, focus)) return true;
                    }
                }
            }
            else
            {
                foreach (var it in items)
                {
                    if (it.Name == name)
                    {
                        Select(it, list, focus);
                        return true;
                    }
                    var list_nb = new List<TreeItem>(list);
                    if (!it.Expand) list_nb.Add(it);
                    if (SelectName(it.items, name, list_nb, focus)) return true;
                }
            }
            return false;
        }

        #endregion

        /// <summary>
        /// 设置全部 Visible
        /// </summary>
        public void VisibleAll(bool value = true) => VisibleAll(value, items);
        public void VisibleAll(bool value, TreeItemCollection? items)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                it.Visible = value;
                VisibleAll(value, it.items);
            }
        }

        /// <summary>
        /// 取消全部选择
        /// </summary>
        public void USelect(bool clear = true)
        {
            if (clear) selectItem = null;
            if (items == null || items.Count == 0) return;
            foreach (var it in items) IUSelect(it);
        }

        /// <summary>
        /// 移除菜单
        /// </summary>
        /// <param name="item">项</param>
        public void Remove(TreeItem item) => Remove(item, items);
        void Remove(TreeItem item, TreeItemCollection? items)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                if (it == item)
                {
                    items.Remove(it);
                    return;
                }
                Remove(item, it.items);
            }
        }

        #region 集合操作

        /// <summary>
        /// 展开全部
        /// </summary>
        /// <param name="value">true 展开、false 收起</param>
        public void ExpandAll(bool value = true)
        {
            if (ExpandAllCore(items, value)) ChangeList(true, true);
        }

        public void ExpandAll(TreeItemCollection? items, bool value = true)
        {
            if (ExpandAllCore(items, value)) ChangeList(true, true);
        }

        internal bool ExpandAllCore(TreeItemCollection? items, bool value = true)
        {
            if (items == null) return false;
            int count = 0;
            foreach (var it in items)
            {
                if (it.ISetExpand(value)) count++;
                if (ExpandAllCore(it.items, value)) count++;
            }
            return count > 0;
        }

        /// <summary>
        /// 反选节点项
        /// </summary>
        public void ReverseCheckItem(TreeItem item)
        {
            if (Checkable) item.CheckState = ReverseCheck(item);
        }

        #region 获取项

        /// <summary>
        /// 获取所有选择项
        /// </summary>
        public List<TreeItem> GetSelects()
        {
            if (items == null) return new List<TreeItem>(0);
            return GetSelects(items);
        }

        List<TreeItem> GetSelects(TreeItemCollection items)
        {
            var list = new List<TreeItem>(items.Count);
            foreach (var it in items)
            {
                if (it.Select) list.Add(it);
                if (it.items != null && it.items.Count > 0)
                {
                    var list_sub = GetSelects(it.items);
                    if (list_sub.Count > 0) list.AddRange(list_sub);
                }
            }
            return list;
        }

        /// <summary>
        /// 获取所有选中项
        /// </summary>
        /// <param name="Indeterminate">是否包含 Indeterminate</param>
        public List<TreeItem> GetCheckeds(bool Indeterminate = true)
        {
            if (items == null) return new List<TreeItem>(0);
            return GetCheckeds(items, Indeterminate);
        }
        List<TreeItem> GetCheckeds(TreeItemCollection items, bool Indeterminate)
        {
            var list = new List<TreeItem>(items.Count);
            if (Indeterminate)
            {
                foreach (var it in items)
                {
                    if (it.CheckState != CheckState.Unchecked) list.Add(it);
                    if (it.items != null && it.items.Count > 0)
                    {
                        var list_sub = GetCheckeds(it.items, Indeterminate);
                        if (list_sub.Count > 0) list.AddRange(list_sub);
                    }
                }
            }
            else
            {
                foreach (var it in items)
                {
                    if (it.Checked) list.Add(it);
                    if (it.items != null && it.items.Count > 0)
                    {
                        var list_sub = GetCheckeds(it.items, Indeterminate);
                        if (list_sub.Count > 0) list.AddRange(list_sub);
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 全选/全不选
        /// </summary>
        public void SetCheckeds()
        {
            if (items == null) return;
            var list = GetCheckeds();
            SetCheckeds(list.Count == 0);
        }

        /// <summary>
        /// 全选/全不选
        /// </summary>
        public void SetCheckeds(bool check) => SetCheckeds(items, check);
        public void SetCheckeds(TreeItemCollection? items, bool check)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                it.Checked = check;
                SetCheckeds(it.items, check);
            }
        }

        public void Focus(TreeItem item, int gap = 0, bool force = false)
        {
            if (ScrollBar.ShowY && (force || !item.show))
            {
                if (virtualMode && _flatList != null && _virtualRowHeight > 0)
                {
                    int idx = _flatList.FindIndex(fi => fi == item);
                    if (idx >= 0) ScrollBar.ValueY = Math.Max(0, idx * _virtualRowHeight - gap - (int)(_gap * Dpi));
                }
                else ScrollBar.ValueY = item.rect.Y - gap - (int)(_gap * Dpi);
            }
        }

        #endregion

        #endregion

        #region 查找

        /// <summary>
        /// 根据节点id查询节点
        /// </summary>
        public TreeItem? FindID(string id) => FindID(items, id);

        TreeItem? FindID(TreeItemCollection? items, string id)
        {
            if (items == null) return null;
            foreach (var sub in items)
            {
                if (sub.ID == id) return sub;
                var preItem = FindID(sub.items, id);
                if (preItem != null) return preItem;
            }
            return null;
        }

        /// <summary>
        /// 根据节点name查询节点
        /// </summary>
        public TreeItem? FindName(string id) => FindName(items, id);

        TreeItem? FindName(TreeItemCollection? items, string id)
        {
            if (items == null) return null;
            foreach (var sub in items)
            {
                if (sub.Name == id) return sub;
                var preItem = FindName(sub.items, id);
                if (preItem != null) return preItem;
            }
            return null;
        }

        #endregion

        #region 搜索

        /// <summary>
        /// 搜索筛选
        /// </summary>
        /// <param name="search">搜索文本</param>
        public void Search(string? search)
        {
            var old = pauseLayout;
            PauseLayout = true;
            if (search == null || string.IsNullOrWhiteSpace(search)) FunSearch(items);
            else FunSearch(items, search);
            PauseLayout = old;
        }
        void FunSearch(TreeItemCollection? items)
        {
            if (items == null) return;
            foreach (var item in items)
            {
                FunSearch(item.items);
                item.Visible = true;
            }
        }
        int FunSearch(TreeItemCollection? items, string search)
        {
            if (items == null) return 0;
            int total = 0;
            foreach (var item in items)
            {
                int count = FunSearch(item.items, search);
                total += count;
                var pinyin = item.Text;
                if (pinyin == null) item.Visible = count > 0;
                else
                {
                    if (item.PY == null)
                    {
                        item.PY = new string[] {
                            pinyin.ToLower(),
                            Pinyin.GetPinyin(pinyin).ToLower(),
                            Pinyin.GetInitials(pinyin).ToLower()
                        };
                    }
                    int score = Helper.SearchContains(search, pinyin, item.PY, out _);
                    if (score > 0)
                    {
                        item.Visible = true;
                        total++;
                    }
                    else item.Visible = count > 0;
                }
            }
            return total;
        }

        #endregion

        public TreeItem? HitTest(int x, int y, out TreeCType type)
        {
            if (items == null || items.Count == 0)
            {
                type = TreeCType.None;
                return null;
            }
            foreach (var it in items)
            {
                if (IHitTest(x, y, it, out var md, out type)) return md;
            }
            type = TreeCType.None;
            return null;
        }
        bool IHitTest(int x, int y, TreeItem item, out TreeItem? mdown, out TreeCType down)
        {
            down = item.Contains(x + ScrollBar.ValueX, y + ScrollBarRealY, checkable, blockNode);
            if (down > 0)
            {
                mdown = item;
                return true;
            }
            if (item.CanExpand && item.Expand)
            {
                foreach (var sub in item.items!)
                {
                    if (IHitTest(x, y, sub, out mdown, out down)) return true;
                }
            }
            mdown = null;
            return false;
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            ScrollBar.Dispose();
            ThreadDragExpand?.Dispose();
            ThreadDragExpand = null;
            base.Dispose(disposing);
        }
    }

    public class TreeItemCollection : iCollection<TreeItem>
    {
        public TreeItemCollection(Tree it)
        {
            BindData(it);
        }
        public TreeItemCollection(TreeItem it)
        {
            BindData(it);
        }

        internal TreeItemCollection BindData(Tree it)
        {
            action = render =>
            {
                if (render) it.ChangeList(true);
                else it.Invalidate();
            };
            return this;
        }

        internal TreeItemCollection BindData(TreeItem it)
        {
            action = render =>
            {
                if (it.PARENT == null) return;
                if (it.items != null)
                {
                    foreach (var item in it.items) item.PARENT = it.PARENT;
                }
                if (render) it.PARENT.ChangeList(true);
                else it.PARENT.Invalidate();
            };
            return this;
        }
    }

    public class TreeItem : BadgeConfig
    {
        public TreeItem() { }
        public TreeItem(string text)
        {
            Text = text;
        }
        public TreeItem(string text, Image? icon)
        {
            Text = text;
            Icon = icon;
        }

        /// <summary>
        /// 序号
        /// </summary>
        public int Index { get; internal set; }

        /// <summary>
        /// ID
        /// </summary>
        [Description("ID"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Description("名称"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? Name { get; set; }

        Image? icon;
        /// <summary>
        /// 图标
        /// </summary>
        [Description("图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? Icon
        {
            get => icon;
            set
            {
                if (icon == value) return;
                icon = value;
                Invalidates();
            }
        }

        string? iconSvg;
        /// <summary>
        /// 图标
        /// </summary>
        [Description("图标SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? IconSvg
        {
            get => iconSvg;
            set
            {
                if (iconSvg == value) return;
                iconSvg = value;
                Invalidates();
            }
        }

        /// <summary>
        /// 是否包含图片
        /// </summary>
        internal bool HasIcon => iconSvg != null || Icon != null || loading;

        string? text;
        /// <summary>
        /// 文本
        /// </summary>
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? Text
        {
            get => Localization.GetLangI(LocalizationText, text, new string?[] { "{id}", ID });
            set
            {
                if (text == value) return;
                text = value;
                Invalidates();
            }
        }

        [Description("文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationText { get; set; }

        string? subTitle;
        /// <summary>
        /// 子标题
        /// </summary>
        [Description("子标题"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? SubTitle
        {
            get => Localization.GetLangI(LocalizationSubTitle, subTitle, new string?[] { "{id}", ID });
            set
            {
                if (string.IsNullOrEmpty(value)) value = null;
                if (subTitle == value) return;
                subTitle = value;
                Invalidates();
            }
        }

        [Description("子标题"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationSubTitle { get; set; }

        bool visible = true;
        /// <summary>
        /// 是否显示
        /// </summary>
        [Description("是否显示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool Visible
        {
            get => visible;
            set
            {
                if (visible == value) return;
                visible = value;
                Invalidates();
            }
        }

        #region 加载动画

        internal AnimationTask? ThreadLoading;
        bool loading = false;
        public float AnimationLoadingValue = 0;
        float AnimationLoadingWaveValue = 0;
        /// <summary>
        /// 加载状态
        /// </summary>
        [Description("加载状态"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Loading
        {
            get => loading;
            set
            {
                if (loading == value) return;
                loading = value;
                ThreadLoading?.Dispose();
                if (PARENT == null) return;
                if (loading) StartLoading(PARENT);
                else PARENT.Invalidate();
            }
        }

        internal void StartLoading(Tree tree)
        {
            ThreadLoading = new AnimationTask(new AnimationLinearConfig(tree, i =>
            {
                AnimationLoadingWaveValue += 1;
                if (AnimationLoadingWaveValue > 100) AnimationLoadingWaveValue = 0;
                AnimationLoadingValue = i;
                Invalidate();
                return loading;
            }, 10, 360, 10).SetEnd(Invalidate));
        }

        #endregion

        /// <summary>
        /// 用户定义数据
        /// </summary>
        [Description("用户定义数据"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? Tag { get; set; }

        internal TreeItemCollection? items;
        /// <summary>
        /// 获取列表中所有列表项的集合
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("子集合"), Category(nameof(CategoryAttribute.Appearance))]
        public TreeItemCollection Sub
        {
            get
            {
                items ??= new TreeItemCollection(this);
                return items;
            }
            set => items = value.BindData(this);
        }

        public TreeItem SetSubData(IList<TreeItem> list, Action<TreeItem>? callok = null)
        {
            ThreadLoading?.Dispose();
            loading = false;
            if (list.Count == 0) ICanExpand = false;
            else
            {
                callok?.Invoke(this);
                items ??= new TreeItemCollection(this);
                items.AddRange(list);
                Expand = true;
            }
            return this;
        }

        #region 禁用

        bool enabled = true;
        /// <summary>
        /// 禁掉响应
        /// </summary>
        [Description("禁掉响应"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool Enabled
        {
            get => enabled;
            set
            {
                if (enabled == value) return;
                enabled = value;
                Invalidate();
            }
        }

        #endregion

        #region 展开

        AnimationTask? ThreadExpand;
        bool expand = false;
        /// <summary>
        /// 展开
        /// </summary>
        [Description("展开"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Expand
        {
            get => expand;
            set
            {
                if (expand == value) return;
                if (PARENT == null)
                {
                    expand = value;
                    ExpandHeightTMP = null;
                }
                else
                {
                    if (PARENT.OnIBeforeExpand(this, value))
                    {
                        expand = value;
                        PARENT.OnIAfterExpand(this, value);
                        ExpandHeightTMP = null;
                        if (!PARENT.VirtualMode && items != null && items.Count > 0 && PARENT.IsHandleCreated && Config.HasAnimation(nameof(Tree)))
                        {
                            ExpandAnimation(value);
                            return;
                        }
                    }
                }
                ExpandProg = 1F;
                PARENT?.ChangeList(true, true);
            }
        }

        void ExpandAnimation(bool value)
        {
            ThreadExpand?.Dispose();
            ExpandTemp?.Dispose();
            ExpandTemp = null;
            var oldval = ThreadExpand?.Tag;
            ExpandThread = true;
            int t = Animation.TotalFrames(10, 200);
            ThreadExpand = new AnimationTask(new AnimationFixed2Config((i, val) =>
            {
                ExpandProg = val;
                Invalidates();
            }, 10, t, oldval, value).SetEnd(() =>
            {
                ExpandProg = 1F;
                ExpandThread = false;
                ExpandTemp?.Dispose();
                ExpandTemp = null;
                Invalidates();
            }));
        }

        internal bool ISetExpand(bool value)
        {
            if (expand == value) return false;
            if (PARENT?.OnIBeforeExpand(this, value) ?? true)
            {
                expand = value;
                PARENT?.OnIAfterExpand(this, value);
                ExpandHeightTMP = null;
                ThreadExpand?.Dispose();
                ExpandTemp?.Dispose();
                ThreadExpand = null;
                ExpandTemp = null;
                return true;
            }
            return false;
        }

        [Description("是否可以展开"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool CanExpand => ICanExpand ?? visible && items != null && items.Count > 0;

        internal bool? ICanExpand { get; set; }

        #endregion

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
                Invalidate();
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
                Invalidate();
            }
        }

        public bool HasBadge => badge != null || badgeSvg != null;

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
                if (HasBadge) Invalidate();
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
                if (HasBadge) Invalidate();
            }
        }

        bool? badgeMode;
        /// <summary>
        /// 徽标模式（镂空）
        /// </summary>
        [Description("徽标模式（镂空）"), Category("徽标"), DefaultValue(null)]
        public bool? BadgeMode
        {
            get => badgeMode;
            set
            {
                if (badgeMode == value) return;
                badgeMode = value;
                if (HasBadge) Invalidate();
            }
        }

        Color? badgeFore;
        /// <summary>
        /// 徽标前景颜色
        /// </summary>
        [Description("徽标前景颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeFore
        {
            get => badgeFore;
            set
            {
                if (badgeFore == value) return;
                badgeFore = value;
                if (HasBadge) Invalidate();
            }
        }

        Color? badgeBack;
        /// <summary>
        /// 徽标背景颜色
        /// </summary>
        [Description("徽标背景颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeBack
        {
            get => badgeBack;
            set
            {
                if (badgeBack == value) return;
                badgeBack = value;
                if (HasBadge) Invalidate();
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
                if (HasBadge) Invalidate();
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
                if (HasBadge) Invalidate();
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
                if (HasBadge) Invalidate();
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
                if (HasBadge) Invalidate();
            }
        }

        #endregion

        #region 选中状态

        bool checkable = true;
        /// <summary>
        /// 节点前添加 Checkbox 复选框
        /// </summary>
        [Description("节点前添加 Checkbox 复选框"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool Checkable
        {
            get => checkable;
            set
            {
                if (checkable == value) return;
                checkable = value;
                Invalidates();
            }
        }

        internal bool AnimationCheck = false;
        internal float AnimationCheckValue = 0;

        AnimationTask? ThreadCheck;

        bool _checked = false;
        [Description("选中状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked == value) return;
                _checked = value;
                PARENT?.OnICheckedChanged(this, value);
                OnCheck();
                CheckState = value ? CheckState.Checked : CheckState.Unchecked;
            }
        }

        internal CheckState checkStateOld = CheckState.Unchecked;
        CheckState checkState = CheckState.Unchecked;
        [Description("选中状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(CheckState.Unchecked)]
        public CheckState CheckState
        {
            get => checkState;
            set
            {
                if (checkState == value) return;
                checkState = value;
                bool __checked = value == CheckState.Checked;
                if (_checked != __checked)
                {
                    _checked = __checked;
                    PARENT?.OnICheckedChanged(this, __checked);
                    OnCheck();
                }
                if (value != CheckState.Unchecked) checkStateOld = value;
            }
        }

        void OnCheck()
        {
            ThreadCheck?.Dispose();
            ThreadCheck = null;
            if (PARENT != null && PARENT.IsHandleCreated && (ParentItem == null || ParentItem.expand) && show && Config.HasAnimation(nameof(Tree)))
            {
                if (!_checked && checkStateOld == CheckState.Checked && CheckState == CheckState.Indeterminate)
                {
                    AnimationCheckValue = 1F;
                    Invalidate();
                }
                else
                {
                    AnimationCheck = true;
                    ThreadCheck = new AnimationTask(new AnimationLinearFConfig(PARENT, i =>
                    {
                        AnimationCheckValue = i;
                        PARENT.Invalidate();
                        return true;
                    }, 20).SetValue(AnimationCheckValue, _checked, 0.2F).SetEnd(() => AnimationCheck = false));
                }
            }
            else
            {
                AnimationCheckValue = _checked ? 1F : 0F;
                Invalidate();
            }
        }

        public void CheckedStrictly(bool value = true, bool handsub = true)
        {
            if (PARENT == null) return;
            Checked = value;
            if (handsub) PARENT.SetCheck(this, value);
            PARENT.SetCheckStrictly(ParentItem);
        }

        #endregion

        #region 样式

        Color? fore;
        /// <summary>
        /// 文本颜色
        /// </summary>
        [Description("文本颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? Fore
        {
            get => fore;
            set
            {
                if (fore == value) return;
                fore = value;
                Invalidate();
            }
        }

        Color? foreSub;
        /// <summary>
        /// 子文本颜色
        /// </summary>
        [Description("子文本颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? ForeSub
        {
            get => foreSub;
            set
            {
                if (foreSub == value) return;
                foreSub = value;
                Invalidate();
            }
        }

        Color? back;
        /// <summary>
        /// 背景颜色
        /// </summary>
        [Description("背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? Back
        {
            get => back;
            set
            {
                if (back == value) return;
                back = value;
                Invalidate();
            }
        }

        #endregion

        #region 方法

        public void Remove()
        {
            if (ParentItem == null) PARENT?.Items.Remove(this);
            else ParentItem.items?.Remove(this);
        }

        #endregion

        #region 悬浮态

        bool hover = false;
        /// <summary>
        /// 是否悬浮
        /// </summary>
        internal bool Hover
        {
            get => hover;
            set
            {
                if (hover == value) return;
                hover = value;
                PARENT?.OnNodeMouseMove(this, value);
                if (Config.HasAnimation(nameof(Tree)))
                {
                    ThreadHover?.Dispose();
                    AnimationHover = true;
                    ThreadHover = new AnimationTask(new AnimationFixedConfig(i =>
                    {
                        AnimationHoverValue = i;
                        Invalidate();
                    }, 20, Animation.TotalFrames(20, 200), value, AnimationType.Ball).SetEnd(() => AnimationHover = false));
                }
                else Invalidate();
            }
        }

        #endregion

        #region 激活态

        bool select = false;
        [Description("激活状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Select
        {
            get => select;
            set
            {
                if (select == value) return;
                if (value && PARENT != null)
                {
                    PARENT.USelect(false);
                    PARENT.SelectItem = this;
                }
                select = value;
                Invalidate();
            }
        }

        internal void SetSelectNR(bool value = true)
        {
            if (select == value) return;
            if (value && PARENT != null)
            {
                PARENT.USelect(false);
                PARENT.SelectItem = this;
            }
            select = value;
        }

        internal void SetSelect(bool value = true)
        {
            if (select == value) return;
            select = value;
            Invalidate();
        }

        #endregion

        public int Depth { get; internal set; }

        public TreeItem? ParentItem { get; internal set; }

        #region 内部

        internal Tree? PARENT { get; set; }

        #region 布局

        internal void SetRect(Canvas g, Font font, int depth, bool _checkable, bool blockNode, bool has_sub, int _x, int _y, int _w, int depth_gap, int icon_size, int gap, int sort_ico_size)
        {
            Depth = depth;
            var size = g.MeasureText(Text, font);
            int x = _x + gap + (depth_gap * depth), tmpx = x, usew = 0, y = _y + (size.Height + gap - icon_size) / 2, ui = icon_size + gap, ui_sort = sort_ico_size + gap;
            bool showHandle = PARENT != null && PARENT.Draggable && PARENT.DragHandleVisible && Visible && Enabled;
            if (showHandle)
            {
                int sort_ico_sp = (icon_size - sort_ico_size) / 2;
                handle_rect = new Rectangle(x + sort_ico_sp, y + sort_ico_sp, sort_ico_size, sort_ico_size);
                x += ui_sort;
                usew += ui_sort;
            }
            if (has_sub)
            {
                arrow_rect = new Rectangle(x, y, icon_size, icon_size);
                usew += ui;
                x += ui;
            }

            if (_checkable && checkable)
            {
                check_rect = new Rectangle(x, y, icon_size, icon_size);
                usew += ui;
                x += ui;
            }

            if (HasIcon)
            {
                ico_rect = new Rectangle(x, y, icon_size, icon_size);
                usew += ui;
                x += ui;
            }

            int txt_w = size.Width + gap, txt_h = size.Height + gap, txt_y = _y;
            if (subTitle == null)
            {
                usew += txt_w;
                if (blockNode)
                {
                    int rw = _w - x - gap;
                    txt_rect = new Rectangle(x, txt_y, txt_w, txt_h);
                    if (rw < txt_w) rw = txt_w;
                    rect = new Rectangle(x, txt_rect.Y, rw, txt_rect.Height);
                }
                else
                {
                    txt_rect = new Rectangle(x, txt_y, txt_w, txt_h);
                    rect = txt_rect;
                }
            }
            else
            {
                var sizesub = g.MeasureText(SubTitle, font);
                int txt_sub_w = sizesub.Width + gap;
                usew += txt_w + txt_sub_w + gap;
                if (PARENT?.SubTitleRightAlign == true)
                {
                    int right = _w - gap;
                    int sub_x = right - txt_sub_w;
                    if (sub_x < x)
                    {
                        sub_x = x;
                        right = sub_x + txt_sub_w;
                    }
                    var txtRect = new Rectangle(x, txt_y, txt_w, txt_h);
                    int max_txt_w = sub_x - gap - x;
                    if (max_txt_w < txt_w) txtRect.Width = Math.Max(0, max_txt_w);
                    txt_rect = txtRect;
                    subtxt_rect = new Rectangle(sub_x, txt_y, txt_sub_w, txt_h);
                    int rw = right - x, content_w = txt_rect.Width + txt_sub_w + gap;
                    if (rw < content_w) rw = content_w;
                    rect = new Rectangle(x, txt_y, rw, txt_h);
                    usew = Math.Max(usew, rect.Right - tmpx);
                }
                else if (blockNode)
                {
                    int rw = _w - x - gap;
                    txt_rect = new Rectangle(x, txt_y, txt_w, txt_h);
                    subtxt_rect = new Rectangle(txt_rect.Right, txt_rect.Y, txt_sub_w, txt_rect.Height);
                    txt_w += txt_sub_w;
                    if (rw < txt_w) rw = txt_w;
                    rect = new Rectangle(x, txt_rect.Y, rw, txt_rect.Height);
                }
                else
                {
                    txt_rect = new Rectangle(x, txt_y, txt_w, txt_h);
                    subtxt_rect = new Rectangle(txt_rect.Right, txt_y, txt_sub_w, txt_h);
                    rect = new Rectangle(x, txt_y, txt_w + txt_sub_w, txt_h);
                }
            }
            rect_all = new Rectangle(tmpx, rect.Y, usew, rect.Height);
        }
        internal void SetRect(Canvas g, Font font, int depth, bool _checkable, bool blockNode, bool has_sub, int _x, int _y, int _w, int depth_gap, int icon_size, int text_height, int gap, int sort_ico_size)
        {
            Depth = depth;
            var txt_width = g.MeasureText(Text, font).Width;
            int x = _x + gap + (depth_gap * depth), tmpx = x, usew = 0, y = _y + (text_height + gap - icon_size) / 2, ui = icon_size + gap, ui_sort = sort_ico_size + gap;
            bool showHandle = PARENT != null && PARENT.Draggable && PARENT.DragHandleVisible && Visible && Enabled;
            if (showHandle)
            {
                int sort_ico_sp = (icon_size - sort_ico_size) / 2;
                handle_rect = new Rectangle(x + sort_ico_sp, y + sort_ico_sp, sort_ico_size, sort_ico_size);
                x += ui_sort;
                usew += ui_sort;
            }
            if (has_sub)
            {
                arrow_rect = new Rectangle(x, y, icon_size, icon_size);
                usew += ui;
                x += ui;
            }

            if (_checkable && checkable)
            {
                check_rect = new Rectangle(x, y, icon_size, icon_size);
                usew += ui;
                x += ui;
            }

            if (HasIcon)
            {
                ico_rect = new Rectangle(x, y, icon_size, icon_size);
                usew += ui;
                x += ui;
            }

            int txt_w = txt_width + gap, txt_h = text_height + gap, txt_y = _y;
            if (subTitle == null)
            {
                usew += txt_w;
                if (blockNode)
                {
                    int rw = _w - x - gap;
                    txt_rect = new Rectangle(x, txt_y, txt_w, txt_h);
                    if (rw < txt_w) rw = txt_w;
                    rect = new Rectangle(x, txt_rect.Y, rw, txt_rect.Height);
                }
                else
                {
                    txt_rect = new Rectangle(x, txt_y, txt_w, txt_h);
                    rect = txt_rect;
                }
            }
            else
            {
                var sizesub = g.MeasureText(SubTitle, font);
                usew += txt_w + sizesub.Width + gap;
                if (PARENT?.SubTitleRightAlign == true)
                {
                    int right = _w - gap;
                    int sub_x = right - sizesub.Width;
                    if (sub_x < x)
                    {
                        sub_x = x;
                        right = sub_x + sizesub.Width;
                    }
                    var txtRect = new Rectangle(x, txt_y, txt_w, txt_h);
                    int max_txt_w = sub_x - gap - x;
                    if (max_txt_w < txt_w) txtRect.Width = Math.Max(0, max_txt_w);
                    txt_rect = txtRect;
                    subtxt_rect = new Rectangle(sub_x, txt_y, sizesub.Width, txt_h);
                    int rw = right - x, content_w = txt_rect.Width + sizesub.Width + gap;
                    if (rw < content_w) rw = content_w;
                    rect = new Rectangle(x, txt_y, rw, txt_h);
                    usew = Math.Max(usew, rect.Right - tmpx);
                }
                else if (blockNode)
                {
                    int rw = _w - x - gap;
                    txt_rect = new Rectangle(x, txt_y, txt_w, txt_h);
                    subtxt_rect = new Rectangle(txt_rect.Right, txt_rect.Y, sizesub.Width, txt_rect.Height);
                    txt_w += sizesub.Width;
                    if (rw < txt_w) rw = txt_w;
                    rect = new Rectangle(x, txt_rect.Y, rw, txt_rect.Height);
                }
                else
                {
                    txt_rect = new Rectangle(x, txt_y, txt_w, txt_h);
                    subtxt_rect = new Rectangle(txt_rect.Right, txt_rect.Y, sizesub.Width, txt_rect.Height);
                    rect = new Rectangle(x, txt_y, txt_w + sizesub.Width, txt_h);
                }
            }
            rect_all = new Rectangle(tmpx, rect.Y, usew, rect.Height);
        }
        internal Rectangle rect_all { get; set; }
        internal Rectangle rect { get; set; }
        internal Rectangle arrow_rect { get; set; }
        internal Rectangle handle_rect { get; set; }

        internal TreeCType Contains(int x, int y, bool _checkable, bool blockNode)
        {
            if (visible && enabled)
            {
                if (arrow_rect.Contains(x, y) && CanExpand)
                {
                    Hover = true;
                    return TreeCType.Arrow;
                }
                else if (_checkable && checkable && check_rect.Contains(x, y))
                {
                    Hover = true;
                    return TreeCType.Check;
                }
                else if (rect_all.Contains(x, y) || rect.Contains(x, y))
                {
                    Hover = true;
                    return TreeCType.Item;
                }
            }
            Hover = false;
            return TreeCType.None;
        }

        internal float AnimationHoverValue = 0;
        internal bool AnimationHover = false;
        AnimationTask? ThreadHover;

        internal Rectangle check_rect { get; set; }
        internal Rectangle txt_rect { get; set; }
        internal Rectangle subtxt_rect { get; set; }
        internal Rectangle ico_rect { get; set; }

        public Rectangle Rect(string type = "", bool actual = true)
        {
            if (actual || PARENT == null) return Rect(type, 0, 0);
            else return Rect(type, PARENT.ScrollBar.ValueX, PARENT.ScrollBarRealY);
        }
        public Rectangle Rect(int x, int y) => Rect("", x, y);
        public Rectangle Rect(string type, int x = 0, int y = 0)
        {
            if (x > 0 || y > 0)
            {
                switch (type)
                {
                    case "Text":
                        return new Rectangle(txt_rect.X - x, txt_rect.Y - y, txt_rect.Width, txt_rect.Height);
                    case "SubTitle":
                        return new Rectangle(subtxt_rect.X - x, subtxt_rect.Y - y, subtxt_rect.Width, subtxt_rect.Height);
                    case "Checked":
                        return new Rectangle(check_rect.X - x, check_rect.Y - y, check_rect.Width, check_rect.Height);
                    case "Icon":
                        return new Rectangle(ico_rect.X - x, ico_rect.Y - y, ico_rect.Width, ico_rect.Height);
                    case "Arrow":
                        return new Rectangle(arrow_rect.X - x, arrow_rect.Y - y, arrow_rect.Width, arrow_rect.Height);
                    default:
                        return new Rectangle(rect.X - x, rect.Y - y, rect.Width, rect.Height);
                }
            }
            switch (type)
            {
                case "Text":
                    return txt_rect;
                case "SubTitle":
                    return subtxt_rect;
                case "Checked":
                    return check_rect;
                case "Icon":
                    return ico_rect;
                case "Arrow":
                    return arrow_rect;
                default:
                    return rect;
            }
        }

        #endregion

        internal int SubY { get; set; }
        internal int SubHeight { get; set; }
        internal int? ExpandHeightTMP { get; set; }
        internal int ExpandHeight { get; set; }
        internal int ExpandRHeight { get; set; }
        internal float ExpandProg { get; set; }
        internal bool ExpandThread { get; set; }
        internal Bitmap? ExpandTemp { get; set; }
        internal bool show { get; set; }
        internal bool showExpand { get; set; }

        void Invalidate() => PARENT?.Invalidate();
        void Invalidates() => PARENT?.ChangeList(true);

        #endregion

        #region 设置

        public TreeItem SetFore(Color? value)
        {
            fore = value;
            return this;
        }
        public TreeItem SetBack(Color? value)
        {
            back = value;
            return this;
        }

        #region 图标

        public TreeItem SetIcon(Image? value)
        {
            icon = value;
            return this;
        }

        public TreeItem SetIcon(string? svg)
        {
            iconSvg = svg;
            return this;
        }

        public TreeItem SetIcon(Image? value, string? svg)
        {
            icon = value;
            iconSvg = svg;
            return this;
        }

        #endregion

        public TreeItem SetID(string? value)
        {
            ID = value;
            return this;
        }

        public TreeItem SetName(string? value)
        {
            Name = value;
            return this;
        }

        public TreeItem SetText(string? value, string? localization = null)
        {
            text = value;
            LocalizationText = localization;
            return this;
        }

        public TreeItem SetSubTitle(string? value, string? localization = null)
        {
            subTitle = value;
            LocalizationSubTitle = localization;
            return this;
        }

        public TreeItem SetVisible(bool value = false)
        {
            visible = value;
            return this;
        }

        public TreeItem SetEnabled(bool value = false)
        {
            enabled = value;
            return this;
        }

        public TreeItem SetLoading(bool value = true)
        {
            loading = value;
            return this;
        }

        public TreeItem SetChecked(bool value = true)
        {
            Checked = value;
            return this;
        }

        public TreeItem SetChecked(CheckState value)
        {
            CheckState = value;
            return this;
        }

        public TreeItem SetCheckable(bool value = false)
        {
            checkable = value;
            return this;
        }

        public TreeItem SetCanExpand(bool value = true)
        {
            ICanExpand = value;
            return this;
        }

        public TreeItem SetExpand(bool value = true)
        {
            expand = value;
            return this;
        }

        public TreeItem SetSub(TreeItem value)
        {
            Sub.Add(value);
            return this;
        }

        public TreeItem SetSub(params TreeItem[] value)
        {
            Sub.AddRange(value);
            return this;
        }

        public TreeItem SetSub(IList<TreeItem> value)
        {
            Sub.AddRange(value);
            return this;
        }

        public TreeItem SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #region 徽标

        public TreeItem SetBadge(string? value = " ", TAlign align = TAlign.TR)
        {
            badge = value;
            badgeAlign = align;
            return this;
        }
        public TreeItem SetBadgeSvg(string? value, TAlign align = TAlign.TR)
        {
            badgeSvg = value;
            badgeAlign = align;
            return this;
        }
        public TreeItem SetBadgeAlign(TAlign value)
        {
            badgeAlign = value;
            return this;
        }
        public TreeItem SetBadgeOffset(int x, int y)
        {
            badgeOffsetX = x;
            badgeOffsetY = y;
            return this;
        }
        public TreeItem SetBadgeSize(float value)
        {
            badgeSize = value;
            return this;
        }
        public TreeItem SetBadgeMode(bool? value = true)
        {
            badgeMode = value;
            return this;
        }
        public TreeItem SetBadgeFore(Color? value)
        {
            badgeFore = value;
            return this;
        }
        public TreeItem SetBadgeBack(Color? value)
        {
            badgeBack = value;
            return this;
        }
        public TreeItem SetBadgeBorderColor(Color? value)
        {
            badgeBorderColor = value;
            return this;
        }
        public TreeItem SetBadgeBorderWidth(float? value)
        {
            badgeBorderWidth = value;
            return this;
        }
        public TreeItem SetBadgeBorder(float value, Color color)
        {
            badgeBorderWidth = value;
            badgeBorderColor = color;
            return this;
        }

        #endregion

        internal string[]? PY { get; set; }
        public string[]? GetPinyin() => PY;
        public TreeItem SetPinyin(string? value)
        {
            if (value == null) PY = new string[0];
            else
            {
                PY = new string[] {
                    value.ToLower(),
                    Pinyin.GetPinyin(value).ToLower(),
                    Pinyin.GetInitials(value).ToLower()
                };
            }
            return this;
        }

        #endregion

        public string FullPath(string PathSeparator = "/")
        {
            var list = new List<string?>(Depth + 1) { Text };
            var parent = ParentItem;
            while (parent != null)
            {
                list.Insert(0, parent.Text);
                parent = parent.ParentItem;
            }
            return string.Join(PathSeparator, list);
        }

        public string FullID(string PathSeparator = "/")
        {
            var list = new List<string?>(Depth + 1) { ID };
            var parent = ParentItem;
            while (parent != null)
            {
                list.Insert(0, parent.ID);
                parent = parent.ParentItem;
            }
            return string.Join(PathSeparator, list);
        }

        public string FullName(string PathSeparator = "/")
        {
            var list = new List<string?>(Depth + 1) { Name };
            var parent = ParentItem;
            while (parent != null)
            {
                list.Insert(0, parent.Name);
                parent = parent.ParentItem;
            }
            return string.Join(PathSeparator, list);
        }

        public override string? ToString() => Text;
    }

    internal class TreeDragHeader
    {
        public TreeDragHeader(int ox, int oy, TreeItem _i)
        {
            Ox = ox;
            Oy = oy;
            Item = _i;
        }
        /// <summary>
        /// 按下起点坐标
        /// </summary>
        public int Ox { get; set; }
        public int Oy { get; set; }
        /// <summary>
        /// 拖拽源节点
        /// </summary>
        public TreeItem Item { get; set; }
        /// <summary>
        /// 是否已激活拖拽（Pending 与 Dragging 两态区分）
        /// </summary>
        public bool Hand { get; set; }
        /// <summary>
        /// 当前目标节点（可空）
        /// </summary>
        public TreeItem? Target { get; set; }
        /// <summary>
        /// 当前插入模式（可空）
        /// </summary>
        public TreeDropMode? Mode { get; set; }
    }
}