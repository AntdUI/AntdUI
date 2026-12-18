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
using System.Linq;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Transfer 穿梭框
    /// </summary>
    /// <remarks>双栏穿梭选择框，用于在两个区域之间移动元素。</remarks>
    [Description("Transfer 穿梭框")]
    [ToolboxItem(true)]
    [DefaultEvent("TransferChanged")]
    [Designer(typeof(IControlDesigner))]
    public class Transfer : IControl, IScrollBar
    {
        #region 属性

        /// <summary>
        /// 左侧列表标题
        /// </summary>
        [Description("左侧列表标题"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null), Localizable(true)]
        public string? SourceTitle { get; set; }

        /// <summary>
        /// 右侧列表标题
        /// </summary>
        [Description("右侧列表标题"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null), Localizable(true)]
        public string? TargetTitle { get; set; }

        #region 搜索框

        bool showSearch = false;
        /// <summary>
        /// 是否显示搜索框
        /// </summary>
        [Description("是否显示搜索框"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ShowSearch
        {
            get => showSearch;
            set
            {
                if (showSearch == value) return;
                showSearch = value;
                LoadLayout();
            }
        }

        string? placeholderSource, placeholderTarget;
        /// <summary>
        /// 搜索的水印文本
        /// </summary>
        [Description("搜索的水印文本 源"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(null)]
        [Localizable(true)]
        public string? SearchPlaceholderSource
        {
            get => placeholderSource;
            set
            {
                if (placeholderSource == value) return;
                placeholderSource = value;
                if (input_source == null) return;
                input_source.LocalizationPlaceholderText = placeholderSourceLocalization;
                input_source.PlaceholderText = placeholderSource;
            }
        }

        /// <summary>
        /// 搜索的水印文本
        /// </summary>
        [Description("搜索的水印文本 目标"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(null)]
        [Localizable(true)]
        public string? SearchPlaceholderTarget
        {
            get => placeholderTarget;
            set
            {
                if (placeholderTarget == value) return;
                placeholderTarget = value;
                if (input_target == null) return;
                input_target.LocalizationPlaceholderText = placeholderTargetLocalization;
                input_target.PlaceholderText = placeholderTarget;
            }
        }

        string? placeholderSourceLocalization, placeholderTargetLocalization;
        /// <summary>
        /// 搜索的水印文本 源
        /// </summary>
        [Description("搜索的水印文本 源"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationSearchPlaceholderSource
        {
            get => placeholderSourceLocalization;
            set
            {
                if (placeholderSourceLocalization == value) return;
                placeholderSourceLocalization = value;
                if (input_source == null) return;
                input_source.LocalizationPlaceholderText = placeholderSourceLocalization;
                input_source.PlaceholderText = placeholderSource;
            }
        }

        /// <summary>
        /// 搜索的水印文本 目标
        /// </summary>
        [Description("搜索的水印文本 目标"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationSearchPlaceholderTarget
        {
            get => placeholderTargetLocalization;
            set
            {
                if (placeholderTargetLocalization == value) return;
                placeholderTargetLocalization = value;
                if (input_target == null) return;
                input_target.LocalizationPlaceholderText = placeholderTargetLocalization;
                input_target.PlaceholderText = placeholderTarget;
            }
        }

        #endregion

        /// <summary>
        /// 是否显示全选勾选框
        /// </summary>
        [Description("是否显示全选勾选框"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool ShowSelectAll { get; set; } = true;

        /// <summary>
        /// 是否单向模式（只能从左到右）
        /// </summary>
        [Description("是否单向模式（只能从左到右）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool OneWay { get; set; }

        /// <summary>
        /// 改变后到最下面
        /// </summary>
        [Description("改变后到最下面"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ChangeToBottom { get; set; }

        /// <summary>
        /// 列表项高度
        /// </summary>
        [Description("列表项高度"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? ItemHeight { get; set; }

        /// <summary>
        /// 拖拽排序
        /// </summary>
        [Description("拖拽排序"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool DragSort { get; set; }

        /// <summary>
        /// Checkable 状态下节点选择完全受控（父子节点选中状态不再关联）
        /// </summary>
        [Description("Checkable 状态下节点选择完全受控（父子节点选中状态不再关联）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool CheckStrictly
        {
            get => checkStrictly;
            set
            {
                if (checkStrictly == value) return;
                checkStrictly = value;
                LoadLayout(true);
            }
        }
        bool checkStrictly = true;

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
                LoadLayout(true);
            }
        }

        /// <summary>
        /// 列表框圆角
        /// </summary>
        [Description("列表框圆角"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(6)]
        public int PanelRadius { get; set; } = 6;

        /// <summary>
        /// 列表框背景颜色
        /// </summary>
        [Description("列表框背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? PanelBack { get; set; }

        /// <summary>
        /// 列表框边框颜色
        /// </summary>
        [Description("列表框边框颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BorderColor { get; set; }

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

        /// <summary>
        /// 文字颜色
        /// </summary>
        [Description("文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public new Color? ForeColor { get; set; }

        /// <summary>
        /// 激活文字颜色
        /// </summary>
        [Description("激活文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ForeActive { get; set; }

        /// <summary>
        /// 按钮文字颜色
        /// </summary>
        [Description("按钮文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ButtonForeColor { get; set; }

        /// <summary>
        /// 按钮背景颜色
        /// </summary>
        [Description("按钮背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ButtonBackColor { get; set; }

        /// <summary>
        /// 按钮悬停背景颜色
        /// </summary>
        [Description("按钮悬停背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ButtonBackHover { get; set; }

        /// <summary>
        /// 按钮激活背景颜色
        /// </summary>
        [Description("按钮激活背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ButtonBackActive { get; set; }

        /// <summary>
        /// 按钮禁用背景颜色
        /// </summary>
        [Description("按钮禁用背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ButtonBackDisable { get; set; }

        TransferItemCollection? items;
        /// <summary>
        /// 数据源
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("数据源"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public TransferItemCollection Items
        {
            get
            {
                items ??= new TransferItemCollection(this);
                return items;
            }
            set => items = value.BindData(this);
        }

        #region 隐藏

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text => base.Text;

        #endregion

        #endregion

        #region 布局

        public override Rectangle DisplayRectangle => ClientRectangle.DeflateRect(Padding);

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            InitializeItems();
            LoadLayout(false);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            LoadLayout(false);
            base.OnFontChanged(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            LoadLayout(false);
            base.OnSizeChanged(e);
        }

        bool CanLayout()
        {
            if (IsHandleCreated)
            {
                var rect = ClientRectangle;
                if (rect.Width == 0 || rect.Height == 0) return false;
                return true;
            }
            return false;
        }

        Rectangle rect_source, rect_source_com, rect_source_input, rect_sourceTitle, rect_sourceCheckbox, rect_sourceCheckboxText, rect_toRight;
        Rectangle rect_target, rect_target_com, rect_target_input, rect_targetTitle, rect_targetCheckbox, rect_targetCheckboxText, rect_toLeft;
        Point[]? rect_source_line, rect_target_line;
        Input? input_source, input_target;
        List<TransferItem>? sourceRows, targetRows, sourceWindow, targetWindow;
        bool hasTree, layouting, layoutPending, layoutPendingScrollOnly;

        public virtual void OnShowXChanged(bool value) { }
        public virtual void OnShowYChanged(bool value) { }
        public virtual void OnValueXChanged(int value) { }
        public virtual void OnValueYChanged(int value)
        {
            if (virtualMode && IsHandleCreated) LoadLayout(true, true);
        }

        internal void LoadLayout(bool print = true, bool scrollOnly = false)
        {
            if (pause) return;
            if (layouting)
            {
                if (!layoutPending)
                {
                    layoutPending = true;
                    layoutPendingScrollOnly = scrollOnly;
                }
                else if (!scrollOnly) layoutPendingScrollOnly = false;
                return;
            }
            layouting = true;
            try
            {
                if (CanLayout())
                {
                    var rect = DisplayRectangle;
                    int buttonWidth = (int)(80 * Dpi), buttonSize = (int)(36 * Dpi), buttonGap = (int)(10 * Dpi),
                        buttonY = rect.Y + (rect.Height - (buttonSize * 2 + buttonGap)) / 2, buttonX = rect.X + (rect.Width - buttonSize) / 2,
                        panelWidth = (rect.Width - buttonWidth) / 2;

                    // 列表区域
                    rect_source = new Rectangle(rect.X, rect.Y, panelWidth, rect.Height);
                    rect_target = new Rectangle(rect.Right - panelWidth, rect.Y, panelWidth, rect.Height);

                    // 操作按钮区域
                    rect_toRight = new Rectangle(buttonX, buttonY, buttonSize, buttonSize);
                    rect_toLeft = new Rectangle(buttonX, buttonY + buttonSize + buttonGap, buttonSize, buttonSize);

                    this.GDI(g =>
                    {
                        int useY = rect.Y, txt_height = g.MeasureString(Config.NullText, Font).Height, check_size = (int)(txt_height * 0.8F), gap = (int)(txt_height * 0.4F), gap2 = gap * 2;
                        int gapx = (int)(txt_height * 0.6F), gapx2 = gapx * 2;
                        int head_height = txt_height * 2, item_height = (int)(txt_height * 1.6F);

                        #region 头部

                        if (ShowSelectAll)
                        {
                            int yi = useY + (head_height - check_size) / 2;
                            rect_sourceCheckbox = new Rectangle(rect_source.X + gapx, yi, check_size, check_size);
                            rect_targetCheckbox = new Rectangle(rect_target.X + gapx, yi, check_size, check_size);
                            int ux = gapx2 + check_size, ux2 = ux + gapx;
                            rect_sourceCheckboxText = new Rectangle(rect_source.X + ux, useY, rect_source.Width - ux2, head_height);
                            rect_targetCheckboxText = new Rectangle(rect_target.X + ux, useY, rect_target.Width - ux2, head_height);

                            rect_sourceTitle = new Rectangle(rect_source.X + ux, useY, rect_source.Width - ux2, head_height);
                            rect_targetTitle = new Rectangle(rect_target.X + ux, useY, rect_target.Width - ux2, head_height);
                        }
                        else
                        {
                            rect_sourceTitle = new Rectangle(rect_source.X + gapx, useY, rect_source.Width - gapx2, head_height);
                            rect_targetTitle = new Rectangle(rect_target.X + gapx, useY, rect_target.Width - gapx2, head_height);
                        }

                        rect_source_line = new Point[] { new Point(rect_source.X, rect_sourceTitle.Bottom), new Point(rect_source.Right, rect_sourceTitle.Bottom) };
                        rect_target_line = new Point[] { new Point(rect_target.X, rect_targetTitle.Bottom), new Point(rect_target.Right, rect_targetTitle.Bottom) };

                        useY += head_height;

                        #endregion

                        #region 搜索栏

                        if (showSearch)
                        {
                            int h = head_height;
                            rect_source_input = new Rectangle(rect_source.X + gap, useY + gap, rect_source.Width - gap2, h);
                            rect_target_input = new Rectangle(rect_target.X + gap, useY + gap, rect_target.Width - gap2, h);
                            if (input_source == null)
                            {
                                input_source = new Input
                                {
                                    PrefixSvg = "SearchOutlined",
                                    LocalizationPlaceholderText = placeholderSourceLocalization,
                                    PlaceholderText = placeholderSource,
                                    Bounds = rect_source_input,
                                    Text = sourceSearchText
                                };
                                OnInputStyle(input_source, true);
                                Controls.Add(input_source);
                                input_source.TextChanged += input_source_TextChanged;
                            }
                            else input_source.Bounds = rect_source_input;
                            if (input_target == null)
                            {
                                input_target = new Input
                                {
                                    PrefixSvg = "SearchOutlined",
                                    LocalizationPlaceholderText = placeholderTargetLocalization,
                                    PlaceholderText = placeholderTarget,
                                    Bounds = rect_target_input,
                                    Text = targetSearchText
                                };
                                OnInputStyle(input_target, false);
                                Controls.Add(input_target);
                                input_target.TextChanged += input_target_TextChanged;
                            }
                            else input_target.Bounds = rect_target_input;
                            useY += h + gap2;
                        }
                        else
                        {
                            input_source?.Dispose();
                            input_target?.Dispose();
                            input_source = input_target = null;
                        }

                        #endregion

                        int listHeight = rect_source.Height - useY + rect.Y, lh;
                        if (ItemHeight.HasValue) lh = (int)(ItemHeight.Value * Dpi);
                        else lh = item_height;

                        rect_source_com = new Rectangle(rect_source.X, useY, rect_source.Width, listHeight);
                        rect_target_com = new Rectangle(rect_target.X, useY, rect_target.Width, listHeight);

                        if (items == null)
                        {
                            sourceRows = targetRows = sourceWindow = targetWindow = null;
                            return;
                        }
                        if (scrollOnly && sourceRows != null && targetRows != null && sourceWindow != null && targetWindow != null)
                        {
                            sourceWindow.Clear();
                            targetWindow.Clear();
                        }
                        else
                        {
                            if (CheckStrictly) RecalculateCheckStates(items);
                            hasTree = false;
                            BindTree(items, null);
                            sourceRows = new List<TransferItem>();
                            targetRows = new List<TransferItem>();
                            sourceWindow = new List<TransferItem>();
                            targetWindow = new List<TransferItem>();
                            CollectRows(items, 0, false, sourceRows);
                            CollectRows(items, 0, true, targetRows);
                        }

                        int indent = (int)(txt_height * 1.2F), arrow_size = check_size;
                        int y1 = LayoutRows(sourceRows, rect_source_com, lh, gapx, check_size, arrow_size, indent, ScrollBarSource, sourceWindow);
                        int y2 = LayoutRows(targetRows, rect_target_com, lh, gapx, check_size, arrow_size, indent, ScrollBarTarget, targetWindow);

                        ScrollBarSource.SetVrSize(y1, rect_source_com);
                        ScrollBarTarget.SetVrSize(y2, rect_target_com);
                    });

                    if (print) Invalidate();
                }
            }
            finally
            {
                layouting = false;
            }
            if (layoutPending)
            {
                bool so = layoutPendingScrollOnly;
                layoutPending = false;
                layoutPendingScrollOnly = false;
                LoadLayout(print, so);
            }
        }

        void BindTree(TransferItemCollection? coll, TransferItem? parent)
        {
            if (coll == null) return;
            foreach (var it in coll)
            {
                it.PARENT = this;
                it.ParentItem = parent;
                if (it.subItems != null && it.subItems.Count > 0)
                {
                    hasTree = true;
                    BindTree(it.subItems, it);
                }
            }
        }

        void CollectRows(TransferItemCollection? coll, int depth, bool isTarget, List<TransferItem> rows)
        {
            if (coll == null) return;
            foreach (var it in coll)
            {
                if (!it.Visible) continue;
                if (it.IsTarget == isTarget)
                {
                    it.Depth = depth;
                    rows.Add(it);
                    if (it.CanExpand && (it.Expand || it.forceExpand))
                        CollectRows(it.subItems, depth + 1, isTarget, rows);
                }
                else CollectRows(it.subItems, depth, isTarget, rows);
            }
        }

        int LayoutRows(List<TransferItem> rows, Rectangle rect, int rh, int gapx, int check_size, int arrow_size, int indent, ScrollBar scroll, List<TransferItem> window)
        {
            int total = rows.Count * rh;
            if (rows.Count == 0) return 0;
            int start = 0, end = rows.Count;
            if (virtualMode && rh > 0)
            {
                int sy = scroll.ValueY;
                start = Math.Max(0, sy / rh - 1);
                end = Math.Min(rows.Count, (sy + rect.Height) / rh + 2);
            }
            for (int i = start; i < end; i++)
            {
                var it = rows[i];
                int y = rect.Y + i * rh;
                it.rect = new Rectangle(rect.X, y, rect.Width, rh);
                int x = rect.X + gapx + indent * it.Depth;
                if (it.CanExpand)
                {
                    it.rect_arrow = new Rectangle(x, y + (rh - arrow_size) / 2, arrow_size, arrow_size);
                    x += arrow_size + gapx / 2;
                }
                else it.rect_arrow = Rectangle.Empty;
                it.rect_check = new Rectangle(x, y + (rh - check_size) / 2, check_size, check_size);
                int ux = x + check_size + gapx;
                it.rect_text = new Rectangle(ux, y, Math.Max(0, rect.Right - ux - gapx), rh);
                it.show = true;
                window.Add(it);
            }
            return total;
        }

        void RecalculateCheckStates(TransferItemCollection? coll)
        {
            if (coll == null) return;
            foreach (var it in coll)
            {
                if (it.subItems != null && it.subItems.Count > 0)
                {
                    RecalculateCheckStates(it.subItems);
                    int count = 0, check_count = 0, check_all_count = 0;
                    foreach (var sub in it.subItems)
                    {
                        count++;
                        if (sub.checkState == CheckState.Checked)
                        {
                            check_count++;
                            check_all_count++;
                        }
                        else if (sub.checkState == CheckState.Indeterminate) check_all_count++;
                    }
                    if (check_all_count > 0) it.SetCheckStateDirect(check_count == count ? CheckState.Checked : CheckState.Indeterminate);
                    else it.SetCheckStateDirect(CheckState.Unchecked);
                }
            }
        }

        CheckState SetCheck(TransferItem item, bool value)
        {
            bool hasDisabledNodes = false;
            if (item.subItems != null && item.subItems.Count > 0)
            {
                bool disabledCheckChanged = false;
                CheckState? lastDisabledState = null;
                int itemCount = item.subItems.Count;
                foreach (var it in item.subItems)
                {
                    if (it.Enabled)
                    {
                        var childResult = SetCheck(it, value);
                        it.SetCheckStateDirect(childResult);
                        if (childResult == CheckState.Indeterminate) hasDisabledNodes = true;
                    }
                    else
                    {
                        itemCount--;
                        if (lastDisabledState.HasValue)
                        {
                            if (it.checkState != lastDisabledState.Value) disabledCheckChanged = true;
                        }
                        else lastDisabledState = it.checkState;
                        if ((value && it.checkState != CheckState.Checked) || (!value && it.checkState == CheckState.Checked)) hasDisabledNodes = true;
                    }
                }
                if (itemCount == 0 && lastDisabledState.HasValue) return disabledCheckChanged ? CheckState.Indeterminate : lastDisabledState.Value;
            }
            return hasDisabledNodes ? CheckState.Indeterminate : (value ? CheckState.Checked : CheckState.Unchecked);
        }

        void SetCheckStrictly(TransferItem? item)
        {
            while (item != null)
            {
                if (item.subItems != null && item.subItems.Count > 0)
                {
                    int count = 0, check_all_count = 0, check_count = 0;
                    foreach (var sub in item.subItems)
                    {
                        count++;
                        if (sub.checkState == CheckState.Checked)
                        {
                            check_count++;
                            check_all_count++;
                        }
                        else if (sub.checkState == CheckState.Indeterminate) check_all_count++;
                    }
                    if (check_all_count > 0) item.SetCheckStateDirect(check_count == count ? CheckState.Checked : CheckState.Indeterminate);
                    else item.SetCheckStateDirect(CheckState.Unchecked);
                }
                item = item.ParentItem;
            }
        }

        void UpdateSelectAllState()
        {
            int sourceCount = 0, sourceChecked = 0, targetCount = 0, targetChecked = 0;
            CountNodes(items, ref sourceCount, ref sourceChecked, ref targetCount, ref targetChecked);
            if (sourceCount > 0) sourceSelectAll = sourceChecked == 0 ? CheckState.Unchecked : (sourceChecked >= sourceCount ? CheckState.Checked : CheckState.Indeterminate);
            else sourceSelectAll = CheckState.Unchecked;
            if (targetCount > 0) targetSelectAll = targetChecked == 0 ? CheckState.Unchecked : (targetChecked >= targetCount ? CheckState.Checked : CheckState.Indeterminate);
            else targetSelectAll = CheckState.Unchecked;
            hover_to_right.Enable = sourceChecked > 0;
            hover_to_left.Enable = !OneWay && targetChecked > 0;
        }

        void CountNodes(TransferItemCollection? coll, ref int sourceCount, ref int sourceChecked, ref int targetCount, ref int targetChecked)
        {
            if (coll == null) return;
            foreach (var it in coll)
            {
                if (!it.Visible) continue;
                if (it.Enabled)
                {
                    if (it.IsTarget)
                    {
                        targetCount++;
                        if (it.selected) targetChecked++;
                    }
                    else
                    {
                        sourceCount++;
                        if (it.selected) sourceChecked++;
                    }
                }
                CountNodes(it.subItems, ref sourceCount, ref sourceChecked, ref targetCount, ref targetChecked);
            }
        }

        #endregion

        #region 渲染

        Bitmap? tmp;
        protected override void OnDraw(DrawEventArgs e)
        {
            base.OnDraw(e);
            if (searching)
            {
                if (tmp == null)
                {
                    tmp = new Bitmap(e.Rect.Width, e.Rect.Height);
                    using (var g = Graphics.FromImage(tmp).HighLay(Dpi))
                    {
                        PaintMain(g);
                    }
                }
                e.Canvas.Image(tmp, e.Rect);
            }
            else PaintMain(e.Canvas);
        }

        void PaintMain(Canvas g)
        {
            // 绘制源列表
            PaintListPanel(g, rect_source, rect_source_com, rect_sourceTitle, rect_sourceCheckbox, rect_source_line, SourceTitle ?? Localization.Get("Transfer.Source", "源列表"), ScrollBarSource, sourceSelectAll, false);

            // 绘制目标列表
            PaintListPanel(g, rect_target, rect_target_com, rect_targetTitle, rect_targetCheckbox, rect_target_line, TargetTitle ?? Localization.Get("Transfer.Target", "目标列表"), ScrollBarTarget, targetSelectAll, true);

            // 绘制操作按钮
            PaintOperationButtons(g);
        }

        readonly FormatFlags sf = FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.NoWrapEllipsis, sfL = FormatFlags.Left | FormatFlags.VerticalCenter, sfR = FormatFlags.Right | FormatFlags.VerticalCenter;
        private void PaintListPanel(Canvas g, Rectangle rect, Rectangle rect_com, Rectangle rect_title, Rectangle rect_checkbox, Point[]? rect_line, string title, ScrollBar scroll, CheckState selectAll, bool isTarget)
        {
            // 绘制面板边框和背景
            var panelRadius = (int)(PanelRadius * Dpi);
            using (var path = rect.RoundPath(panelRadius))
            {
                ScrollBarSource.Radius = ScrollBarTarget.Radius = panelRadius;
                using (var brush = new SolidBrush(PanelBack ?? Colour.BgContainer.Get(ColorScheme, nameof(Transfer), Name)))
                {
                    g.Fill(brush, path);
                }

                PaintListItems(g, rect_com, rect_title, title, scroll, isTarget, panelRadius);

                using (var pen = new Pen(BorderColor ?? Colour.BorderColor.Get(ColorScheme, nameof(Transfer), Name), Dpi))
                {
                    g.DrawBorder(pen, path);
                    g.DrawLines(pen, rect_line!);
                }
            }

            // 绘制全选复选框
            if (ShowSelectAll) PaintCheck(g, rect_checkbox, selectAll);
        }

        private void PaintListItems(Canvas g, Rectangle rect_com, Rectangle rect_title, string title, ScrollBar scroll, bool isTarget, int panelRadius)
        {
            if (items == null) return;
            var rows = isTarget ? targetRows : sourceRows;
            var window = isTarget ? targetWindow : sourceWindow;
            if (rows == null || window == null) return;
            int count = rows.Count, selectedCount = 0;
            foreach (var it in rows)
            {
                if (it.selected) selectedCount++;
            }
            var state = g.Save();
            if (scroll.ShowY)
            {
                using (var path = rect_com.RoundPath(panelRadius, false, false, true, true))
                {
                    g.SetClip(path);
                }
            }
            else g.SetClip(rect_com);
            int sy = scroll.ValueY;
            g.TranslateTransform(0, -sy);
            bool enable = Enabled;
            var name = nameof(Transfer);
            using (var fore = new SolidBrush(ForeColor ?? Colour.Text.Get(ColorScheme, name, Name)))
            using (var foreActive = new SolidBrush(ForeActive ?? Colour.Text.Get(ColorScheme, name, Name)))
            {
                foreach (var it in window)
                {
                    if (!it.show) continue;
                    it.show = rect_com.IsItemVisible(sy + rect_com.Y, it.rect);
                    if (!it.show) continue;
                    if (it.selected)
                    {
                        using (var brush = new SolidBrush(BackActive ?? Colour.PrimaryBg.Get(ColorScheme, name, Name)))
                        {
                            g.Fill(brush, it.rect);
                        }
                    }
                    if (it.Hover)
                    {
                        using (var brush = new SolidBrush(BackHover ?? Colour.FillTertiary.Get(ColorScheme, name, Name)))
                        {
                            g.Fill(brush, it.rect);
                        }
                    }
                    if (dragBody != null)
                    {
                        if (dragBody.i == it) g.Fill(Colour.FillSecondary.Get(ColorScheme, name, Name), it.rect);
                        if (dragBody.hand && dragBody.im == it)
                        {
                            using (var brush_split = new SolidBrush(Colour.BorderColor.Get(ColorScheme, name, Name)))
                            {
                                int sp = (int)(2 * Dpi);
                                if (dragBody.last) g.Fill(brush_split, new Rectangle(it.rect.X, it.rect.Bottom - sp, it.rect.Width, sp * 2));
                                else g.Fill(brush_split, new Rectangle(it.rect.X, it.rect.Y - sp, it.rect.Width, sp * 2));
                            }
                        }
                    }
                    PaintItem(g, it, name, fore, foreActive, enable);
                }
                g.Restore(state);

                // 绘制标题/数量
                string countText = $"{selectedCount}/{count}";

                g.String(title, Font, fore, rect_title, sfL);
                g.String(countText, Font, fore, rect_title, sfR);
            }

            // 绘制滚动条
            if (scroll.Show) scroll.Paint(g, ColorScheme);
        }

        private void PaintItem(Canvas g, TransferItem it, string name, SolidBrush fore, SolidBrush foreActive, bool enable)
        {
            if (it.CanExpand) PaintItemArrow(g, it, name, fore, enable);
            PaintItemCheck(g, it, name, enable);
            // 绘制项文本
            if (enable && it.Enabled) g.String(it.Text, Font, it.selected ? foreActive : fore, it.rect_text, sf);
            else g.String(it.Text, Font, Colour.TextQuaternary.Get(ColorScheme, name, Name), it.rect_text, sf);
        }

        private void PaintItemArrow(Canvas g, TransferItem it, string name, SolidBrush fore, bool enable)
        {
            Color color = enable && it.Enabled ? fore.Color : Colour.TextQuaternary.Get(ColorScheme, name, Name);
            using (var pen = new Pen(color, 2F * Dpi))
            {
                pen.StartCap = pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                if (it.Expand || it.forceExpand) g.DrawLines(pen, it.rect_arrow.TriangleLinesVertical(-1, .4F));
                else
                {
                    var st = g.Save();
                    int size_arrow = it.rect_arrow.Width / 2;
                    g.TranslateTransform(it.rect_arrow.X + size_arrow, it.rect_arrow.Y + size_arrow);
                    g.RotateTransform(-90F);
                    g.DrawLines(pen, new Rectangle(-size_arrow, -size_arrow, it.rect_arrow.Width, it.rect_arrow.Height).TriangleLinesVertical(-1, .4F));
                    g.Restore(st);
                }
            }
        }

        private void PaintCheck(Canvas g, Rectangle rect_checkbox, CheckState state)
        {
            using (var path = rect_checkbox.RoundPath(rect_checkbox.Height * .2F))
            {
                switch (state)
                {
                    case CheckState.Checked:
                        g.Fill(Colour.Primary.Get(ColorScheme, nameof(Transfer), Name), path);
                        g.DrawLines(Colour.BgBase.Get(ColorScheme, nameof(Transfer), Name), 2.6F * Dpi, rect_checkbox.CheckArrow());
                        break;
                    case CheckState.Indeterminate:
                        g.DrawBorder(Colour.BorderColor.Get(ColorScheme, nameof(Transfer), Name), 2F * Dpi, path);
                        g.Fill(Colour.Primary.Get(ColorScheme, nameof(Transfer), Name), Checkbox.PaintBlock(rect_checkbox));
                        break;
                    case CheckState.Unchecked:
                        g.DrawBorder(Colour.BorderColor.Get(ColorScheme, nameof(Transfer), Name), 2F * Dpi, path);
                        break;
                }
            }
        }

        private void PaintItemCheck(Canvas g, TransferItem it, string name, bool enable)
        {
            using (var path = it.rect_check.RoundPath(it.rect_check.Height * .2F))
            {
                if (enable && it.Enabled)
                {
                    if (it.checkState == CheckState.Indeterminate)
                    {
                        g.DrawBorder(Colour.BorderColor.Get(ColorScheme, name, Name), 2F * Dpi, path);
                        g.Fill(Colour.Primary.Get(ColorScheme, name, Name), Checkbox.PaintBlock(it.rect_check));
                    }
                    else if (it.checkState == CheckState.Checked)
                    {
                        g.Fill(Colour.Primary.Get(ColorScheme, name, Name), path);
                        g.DrawLines(Colour.BgBase.Get(ColorScheme, name, Name), 2.6F * Dpi, it.rect_check.CheckArrow());
                    }
                    else g.DrawBorder(Colour.BorderColor.Get(ColorScheme, name, Name), 2F * Dpi, path);
                }
                else
                {
                    g.Fill(Colour.FillQuaternary.Get(ColorScheme, name, Name), path);
                    if (it.checkState == CheckState.Indeterminate) g.Fill(Colour.TextQuaternary.Get(ColorScheme, name, Name), Checkbox.PaintBlock(it.rect_check));
                    else if (it.checkState == CheckState.Checked) g.DrawLines(Colour.TextQuaternary.Get(ColorScheme, name, Name), 2.6F * Dpi, it.rect_check.CheckArrow());
                    g.DrawBorder(Colour.BorderColorDisable.Get(ColorScheme, name, Name), 2F * Dpi, path);
                }
            }
        }

        private void PaintOperationButtons(Canvas g)
        {
            // 获取颜色
            var buttonForeColor = ButtonForeColor ?? Colour.Text.Get(ColorScheme, nameof(Transfer), Name);
            var buttonBackColor = ButtonBackColor ?? Colour.FillTertiary.Get(ColorScheme, nameof(Transfer), Name);
            var buttonBackHover = ButtonBackHover ?? Colour.Primary.Get(ColorScheme, nameof(Transfer), Name);
            var buttonBackActive = ButtonBackActive ?? Colour.PrimaryActive.Get(ColorScheme, nameof(Transfer), Name);
            var buttonBackDisable = ButtonBackDisable ?? Colour.FillTertiary.Get(ColorScheme, nameof(Transfer), Name);

            // 绘制向右按钮
            PaintOperationButton(g, rect_toRight, "RightOutlined", hover_to_right, buttonForeColor, buttonBackColor, buttonBackHover, buttonBackActive, buttonBackDisable);

            // 绘制向左按钮
            PaintOperationButton(g, rect_toLeft, "LeftOutlined", hover_to_left, buttonForeColor, buttonBackColor, buttonBackHover, buttonBackActive, buttonBackDisable);
        }

        private void PaintOperationButton(Canvas g, Rectangle rect, string icon, ITaskOpacity hove, Color foreColor, Color backColor, Color backHover, Color backActive, Color backDisable)
        {
            int gap = (int)(8 * Dpi), gap2 = gap * 2;
            var iconRect = new Rectangle(rect.X + gap, rect.Y + gap, rect.Width - gap2, rect.Height - gap2);
            if (hove.Animation)
            {
                g.FillEllipse(backColor, rect);
                g.FillEllipse(backColor.BlendColors(hove.Value, backHover), rect);
                DrawSvg(g, icon, iconRect, Colour.PrimaryColor.Get(ColorScheme, nameof(Transfer), Name));
            }
            else if (hove.Down)
            {
                g.FillEllipse(backActive, rect);
                DrawSvg(g, icon, iconRect, Colour.PrimaryColor.Get(ColorScheme, nameof(Transfer), Name));
            }
            else if (hove.Switch)
            {
                g.FillEllipse(backHover, rect);
                DrawSvg(g, icon, iconRect, Colour.PrimaryColor.Get(ColorScheme, nameof(Transfer), Name));
            }
            else if (hove.Enable)
            {
                g.FillEllipse(backColor, rect);
                DrawSvg(g, icon, iconRect, foreColor);
            }
            else
            {
                g.FillEllipse(backDisable, rect);
                DrawSvg(g, icon, iconRect, Colour.TextQuaternary.Get(ColorScheme, nameof(Transfer), Name));
            }
        }

        /// <summary>
        /// 绘制SVG图标
        /// </summary>
        /// <param name="g">图形</param>
        /// <param name="icon">图标名称</param>
        /// <param name="rect">矩形</param>
        /// <param name="color">颜色</param>
        void DrawSvg(Canvas g, string icon, Rectangle rect, Color color) => g.Svg(icon, rect, color);

        #endregion

        #region 鼠标

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (ScrollBarSource.MouseMoveY(e.X, e.Y) && ScrollBarTarget.MouseMoveY(e.X, e.Y))
            {
                if (DragSort && mdown is TransferItem item)
                {
                    if (dragBody != null)
                    {
                        if (dragBody.hand)
                        {
                            DropItem(e.X, e.Y, dragBody);
                            SetCursor(CursorType.SizeAll);
                            Invalidate();
                            base.OnMouseMove(e);
                            return;
                        }
                        else
                        {
                            int cx = e.X - dragBody._ox, cy = e.Y - dragBody._oy;
                            int threshold = (int)(Config.TouchThreshold * Dpi);
                            if (Math.Abs(cx) > threshold || Math.Abs(cy) > threshold)
                            {
                                SetCursor(CursorType.SizeAll);
                                dragBody.hand = true;
                                DropItem(e.X, e.Y, dragBody);
                                base.OnMouseMove(e);
                                return;
                            }
                        }
                    }
                }
                if (OnTouchMove(e.X, e.Y))
                {
                    base.OnMouseMove(e);
                    hover_to_left.Switch = rect_toLeft.Contains(e.X, e.Y);
                    hover_to_right.Switch = rect_toRight.Contains(e.X, e.Y);
                    if (hover_to_left.Switch || hover_to_right.Switch)
                    {
                        SetCursor(true);
                        return;
                    }
                    if (ShowSelectAll)
                    {
                        if (rect_sourceCheckbox.Contains(e.X, e.Y) || rect_sourceCheckboxText.Contains(e.X, e.Y))
                        {
                            SetCursor(true);
                            return;
                        }
                        if (rect_targetCheckbox.Contains(e.X, e.Y) || rect_targetCheckboxText.Contains(e.X, e.Y))
                        {
                            SetCursor(true);
                            return;
                        }
                    }
                    if (items == null) return;
                    int count = 0;
                    int sy1 = ScrollBarSource.ValueY, sy2 = ScrollBarTarget.ValueY;
                    count += UpdateHover(sourceWindow, e.X, e.Y, sy1, ref hoverSource);
                    count += UpdateHover(targetWindow, e.X, e.Y, sy2, ref hoverTarget);
                    SetCursor(count > 0);
                }
            }
        }

        TransferItem? hoverSource, hoverTarget;
        int UpdateHover(List<TransferItem>? window, int x, int y, int sy, ref TransferItem? current)
        {
            TransferItem? hit = null;
            if (window != null)
            {
                foreach (var it in window)
                {
                    if (it.show && it.Enabled && it.rect.Contains(x, y + sy))
                    {
                        hit = it;
                        break;
                    }
                }
            }
            if (current != hit)
            {
                if (current != null) current.Hover = false;
                current = hit;
                if (hit != null) hit.Hover = true;
            }
            return hit != null ? 1 : 0;
        }

        void DropItem(int x, int y, DragHeader dragBody)
        {
            foreach (var it in items!)
            {
                if (it.Visible && it.Enabled && it.IsTarget == dragBody.i.IsTarget)
                {
                    if (it == dragBody.i) continue;
                    dragBody.last = y > dragBody._oy;
                    var scrollBar = it.IsTarget ? ScrollBarTarget : ScrollBarSource;
                    bool hover = it.rect.Contains(x, y + scrollBar.ValueY);
                    if (hover)
                    {
                        dragBody.im = it;
                        if (scrollBar.ShowY)
                        {
                            scrollItem = it;
                            if (!it.show && taskItem == null)
                            {
                                if (y > rect_source_com.Y) scrollValue = (int)(60 * Dpi);
                                else scrollValue = -(int)(60 * Dpi);
                                taskItem = new AnimationTask(this, () =>
                                {
                                    if (scrollItem == null) return false;
                                    if (scrollItem.show || !scrollItem.Visible) return false;
                                    var old = scrollBar.ValueY;
                                    scrollBar.ValueY += scrollValue;
                                    if (scrollBar.ValueY == old) return false;
                                    return true;
                                }, 10, () => taskItem = null);
                            }
                            return;
                        }
                        Invalidate();
                        return;
                    }
                }
            }
        }

        object? mdown;
        DragHeader? dragBody;
        AnimationTask? taskItem;
        TransferItem? scrollItem;
        int scrollValue;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (showSearch) Focus();
            mdown = null;
            dragBody = null;
            scrollItem = null;
            if (ScrollBarSource.MouseDownY(e.X, e.Y) && ScrollBarTarget.MouseDownY(e.X, e.Y))
            {
                base.OnMouseDown(e);
                OnTouchDown(e.X, e.Y);
                if (e.Button == MouseButtons.Left)
                {
                    if (items == null) return;
                    if (ShowSelectAll)
                    {
                        if (rect_sourceCheckbox.Contains(e.X, e.Y) || rect_sourceCheckboxText.Contains(e.X, e.Y))
                        {
                            mdown = "sourceCheckbox";
                            return;
                        }
                        if (rect_targetCheckbox.Contains(e.X, e.Y) || rect_targetCheckboxText.Contains(e.X, e.Y))
                        {
                            mdown = "targetCheckbox";
                            return;
                        }
                    }
                    if (rect_toRight.Contains(e.X, e.Y))
                    {
                        mdown = "toRight";
                        return;
                    }
                    if (rect_toLeft.Contains(e.X, e.Y) && !OneWay)
                    {
                        mdown = "toLeft";
                        return;
                    }
                    // 处理源列表项点击
                    if (rect_source.Contains(e.X, e.Y))
                    {
                        int sy = ScrollBarSource.ValueY;
                        if (sourceWindow != null)
                        {
                            foreach (var it in sourceWindow)
                            {
                                if (!it.show) continue;
                                int y = e.Y + sy;
                                if (it.rect.Contains(e.X, y) && (it.Enabled || it.rect_arrow.Contains(e.X, y)))
                                {
                                    mdown = it;
                                    if (DragSort && !hasTree && !virtualMode) dragBody = new DragHeader(e.X, e.Y, it);
                                    return;
                                }
                            }
                        }
                    }

                    // 处理目标列表项点击
                    if (rect_target.Contains(e.X, e.Y))
                    {
                        int sy = ScrollBarTarget.ValueY;
                        if (targetWindow != null)
                        {
                            foreach (var it in targetWindow)
                            {
                                if (!it.show) continue;
                                int y = e.Y + sy;
                                if (it.rect.Contains(e.X, y) && (it.Enabled || it.rect_arrow.Contains(e.X, y)))
                                {
                                    mdown = it;
                                    if (DragSort && !hasTree && !virtualMode) dragBody = new DragHeader(e.X, e.Y, it);
                                    return;
                                }
                            }
                        }
                    }

                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            scrollItem = null;
            if (dragBody != null)
            {
                taskItem?.Dispose();
                taskItem = null;
                if (dragBody.hand)
                {
                    var dir = new Dictionary<int, TransferItem>(items!.Count);
                    int i = 0, dim = -1, di = -1;
                    foreach (var it in items)
                    {
                        if (it.IsTarget == dragBody.i.IsTarget)
                        {
                            dir.Add(i, it);
                            if (it == dragBody.i) di = i;
                            if (it == dragBody.im) dim = i;
                        }
                        i++;
                    }
                    if (dim > -1 && di > -1 && dim != di)
                    {
                        try
                        {
                            int newIndex = dim > di ? (dragBody.last ? dim : dim - 1) : (dragBody.last ? dim + 1 : dim);
                            items.InsertAntRemove(newIndex, dragBody.i);
                        }
                        catch { }
                    }
                    dragBody = null;
                    Invalidate();
                    return;
                }
            }
            dragBody = null;
            if (ScrollBarSource.MouseUp() && ScrollBarTarget.MouseUp() && OnTouchUp())
            {
                base.OnMouseUp(e);
                if (mdown == null) return;
                if (mdown is TransferItem it)
                {
                    int sy = (it.IsTarget ? ScrollBarTarget : ScrollBarSource).ValueY;
                    int y = e.Y + sy;
                    if (it.rect.Contains(e.X, y))
                    {
                        if (it.CanExpand && it.rect_arrow.Contains(e.X, y)) it.Expand = !it.Expand;
                        else if (it.Enabled)
                        {
                            if (it.IsTarget) ClickTarget(it);
                            else ClickSource(it);
                        }
                    }
                }
                else if (mdown is string code)
                {
                    switch (code)
                    {
                        case "sourceCheckbox":
                            if (rect_sourceCheckbox.Contains(e.X, e.Y) || rect_sourceCheckboxText.Contains(e.X, e.Y)) CheckAllSource();
                            break;
                        case "targetCheckbox":
                            if (rect_targetCheckbox.Contains(e.X, e.Y) || rect_targetCheckboxText.Contains(e.X, e.Y)) CheckAllTarget();
                            break;
                        case "toRight":
                            if (rect_toRight.Contains(e.X, e.Y)) MoveSelectedItemsToRight();
                            break;
                        case "toLeft":
                            if (rect_toLeft.Contains(e.X, e.Y) && !OneWay) MoveSelectedItemsToLeft();
                            break;
                    }
                }
            }
        }

        void CheckAllSource() => CheckAll(false);
        void CheckAllTarget() => CheckAll(true);
        void CheckAll(bool isTarget)
        {
            if (items == null) return;
            var current = isTarget ? targetSelectAll : sourceSelectAll;
            bool newState = current == CheckState.Unchecked;
            if (SetAllCheck(items, isTarget, newState) > 0)
            {
                LoadLayout();
                UpdateSelectAllState();
            }
        }
        int SetAllCheck(TransferItemCollection? coll, bool isTarget, bool value)
        {
            if (coll == null) return 0;
            int count = 0;
            foreach (var it in coll)
            {
                if (!it.Visible) continue;
                if (it.IsTarget == isTarget && it.Enabled)
                {
                    it.SetCheckStateDirect(value ? CheckState.Checked : CheckState.Unchecked);
                    count++;
                }
                count += SetAllCheck(it.subItems, isTarget, value);
            }
            return count;
        }
        void ClickSource(TransferItem item) => ToggleCheck(item);
        void ClickTarget(TransferItem item) => ToggleCheck(item);
        void ToggleCheck(TransferItem item)
        {
            if (CheckStrictly)
            {
                bool target = item.checkState != CheckState.Checked;
                item.SetCheckStateDirect(SetCheck(item, target));
                SetCheckStrictly(item.ParentItem);
            }
            else item.SetCheckStateDirect(item.checkState == CheckState.Checked ? CheckState.Unchecked : CheckState.Checked);
            UpdateSelectAllState();
            Invalidate();
        }

        internal class DragHeader
        {
            public DragHeader(int ox, int oy, TransferItem _i)
            {
                _ox = ox;
                _oy = oy;
                i = _i;
            }
            public int _ox { get; set; }
            public int _oy { get; set; }
            public void SetEnable(int x, int y)
            {
                if (x == _ox && y == _oy) return;
                enable = true;
            }

            public bool enable { get; set; }
            public TransferItem i { get; set; }
            public TransferItem? im { get; set; }
            public bool last { get; set; }
            public bool hand { get; set; }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (rect_source.Contains(e.X, e.Y)) ScrollBarSource.MouseWheel(e);
            else if (rect_target.Contains(e.X, e.Y)) ScrollBarTarget.MouseWheel(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hover_to_left.Switch = false;
            hover_to_right.Switch = false;
            if (hoverSource != null) { hoverSource.Hover = false; hoverSource = null; }
            if (hoverTarget != null) { hoverTarget.Hover = false; hoverTarget = null; }
        }

        protected override bool OnTouchScrollY(int x, int y, int value)
        {
            if (rect_source.Contains(x, y)) return ScrollBarSource.MouseWheelYCore(value);
            else if (rect_target.Contains(x, y)) return ScrollBarTarget.MouseWheelYCore(value);
            return false;
        }

        #endregion

        #region 事件

        /// <summary>
        /// 穿梭框选项变化事件参数
        /// </summary>
        public class TransferEventArgs : EventArgs
        {
            /// <summary>
            /// 源列表项
            /// </summary>
            public List<TransferItem> SourceItems { get; }

            /// <summary>
            /// 目标列表项
            /// </summary>
            public List<TransferItem> TargetItems { get; }

            /// <summary>
            /// 构造函数
            /// </summary>
            /// <param name="sourceItems">源列表项</param>
            /// <param name="targetItems">目标列表项</param>
            public TransferEventArgs(List<TransferItem> sourceItems, List<TransferItem> targetItems)
            {
                SourceItems = sourceItems;
                TargetItems = targetItems;
            }
        }

        /// <summary>
        /// 穿梭框选项变化事件
        /// </summary>
        [Description("穿梭框选项变化事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event EventHandler<TransferEventArgs>? TransferChanged;

        /// <summary>
        /// 触发穿梭框选项变化事件
        /// </summary>
        /// <param name="sourceItems">源列表项</param>
        /// <param name="targetItems">目标列表项</param>
        protected virtual void OnTransferChanged(List<TransferItem> sourceItems, List<TransferItem> targetItems) => TransferChanged?.Invoke(this, new TransferEventArgs(sourceItems, targetItems));

        /// <summary>
        /// 搜索事件参数
        /// </summary>
        public class SearchEventArgs : EventArgs
        {
            /// <summary>
            /// 搜索文本
            /// </summary>
            public string SearchText { get; }

            /// <summary>
            /// 是否为源列表搜索
            /// </summary>
            public bool IsSource { get; }

            /// <summary>
            /// 构造函数
            /// </summary>
            /// <param name="searchText">搜索文本</param>
            /// <param name="isSource">是否为源列表搜索</param>
            public SearchEventArgs(string searchText, bool isSource)
            {
                SearchText = searchText;
                IsSource = isSource;
            }
        }

        /// <summary>
        /// 搜索事件
        /// </summary>
        [Description("搜索事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event EventHandler<SearchEventArgs>? Search;

        /// <summary>
        /// 触发搜索事件
        /// </summary>
        /// <param name="searchText">搜索文本</param>
        /// <param name="isSource">是否为源列表搜索</param>
        protected virtual void OnSearch(string searchText, bool isSource) => Search?.Invoke(this, new SearchEventArgs(searchText, isSource));

        /// <summary>
        /// 输入样式事件参数
        /// </summary>
        public class InputStyleEventArgs : EventArgs
        {
            /// <summary>
            /// 文本框
            /// </summary>
            public Input Input { get; }

            /// <summary>
            /// 是否为源列表样式
            /// </summary>
            public bool IsSource { get; }

            public InputStyleEventArgs(Input input, bool isSource)
            {
                Input = input;
                IsSource = isSource;
            }
        }

        /// <summary>
        /// 输入样式事件
        /// </summary>
        [Description("输入样式事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event EventHandler<InputStyleEventArgs>? InputStyle;

        /// <summary>
        /// 触发搜索事件
        /// </summary>
        /// <param name="e">事件参数</param>
        protected virtual void OnInputStyle(Input input, bool isSource) => InputStyle?.Invoke(this, new InputStyleEventArgs(input, isSource));

        #endregion

        #region 构造函数

        ScrollBar ScrollBarSource, ScrollBarTarget;
        public Transfer()
        {
            hover_to_right = new ITaskOpacity(nameof(Transfer), this);
            hover_to_left = new ITaskOpacity(nameof(Transfer), this);
            ScrollBarSource = new ScrollBar(this);
            ScrollBarTarget = new ScrollBar(this);
            ScrollBarSource.Back = ScrollBarTarget.Back = false;
            ScrollBarSource.RT = ScrollBarTarget.RT = false;
            ScrollBarSource.RB = ScrollBarTarget.RB = true;
        }

        #endregion

        #region 私有变量

        private string sourceSearchText = string.Empty, targetSearchText = string.Empty;

        private CheckState sourceSelectAll = CheckState.Unchecked, targetSelectAll = CheckState.Unchecked;

        private ITaskOpacity hover_to_right, hover_to_left;

        #endregion

        #region 私有方法

        private void InitializeItems()
        {
            sourceSelectAll = targetSelectAll = CheckState.Unchecked;
            // 应用过滤
            ApplyFilter();
        }

        private bool ApplyFilter()
        {
            if (items == null)
            {
                sourceRows = targetRows = sourceWindow = targetWindow = null;
                hover_to_right.Enable = hover_to_left.Enable = false;
                return true;
            }
            if (CheckStrictly) RecalculateCheckStates(items);
            searching = true;
            int check_source = 0, check_target = 0;
            string sourceSearch = sourceSearchText, targetSearch = targetSearchText;
            bool es = string.IsNullOrEmpty(sourceSearch), et = string.IsNullOrEmpty(targetSearch);
            bool oldPause = pause;
            pause = true;
            try
            {
                foreach (var it in items)
                {
                    if (sourceSearchText != sourceSearch || targetSearchText != targetSearch) return false;
                    FilterItem(it, sourceSearch, targetSearch, es, et, ref check_source, ref check_target);
                }
                ScrollBarSource.ValueY = ScrollBarTarget.ValueY = 0;
            }
            finally { pause = oldPause; }
            searching = false;
            tmp?.Dispose();
            tmp = null;
            hover_to_right.Enable = check_source > 0;
            hover_to_left.Enable = !OneWay && check_target > 0;
            LoadLayout();
            return true;
        }

        bool FilterItem(TransferItem it, string sourceSearch, string targetSearch, bool es, bool et, ref int check_source, ref int check_target)
        {
            string search;
            bool empty;
            if (it.IsTarget)
            {
                search = targetSearch;
                empty = et;
            }
            else
            {
                search = sourceSearch;
                empty = es;
            }
            bool selfMatch = empty || MatchSearch(it, search);
            bool childMatch = false;
            if (it.subItems != null)
            {
                foreach (var sub in it.subItems)
                    if (FilterItem(sub, sourceSearch, targetSearch, es, et, ref check_source, ref check_target)) childMatch = true;
            }
            bool vis = selfMatch || childMatch;
            it.SetVisible(vis);
            it.forceExpand = !empty && childMatch;
            if (vis && it.Enabled && it.selected)
            {
                if (it.IsTarget) check_target++;
                else check_source++;
            }
            return vis;
        }

        bool MatchSearch(TransferItem it, string search)
        {
            var pinyin = it.Text;
            if (pinyin == null) return false;
            if (it.PY == null)
            {
                it.PY = new string[] {
                    pinyin.ToLower(),
                    Pinyin.GetPinyin(pinyin).ToLower(),
                    Pinyin.GetInitials(pinyin).ToLower()
                };
            }
            return Helper.SearchContains(search, pinyin, it.PY, out _) > 0;
        }

        bool pause = false;
        private void MoveSelectedItemsToRight() => MoveSelected(false);
        private void MoveSelectedItemsToLeft()
        {
            if (OneWay) return;
            MoveSelected(true);
        }

        void MoveSelected(bool fromTarget)
        {
            if (items == null) return;
            sourceSelectAll = targetSelectAll = CheckState.Unchecked;
            var changed = new List<KeyValuePair<TransferItemCollection, TransferItem>>();
            MoveSelectedRecursive(items, fromTarget, !fromTarget, changed);
            if (changed.Count == 0) return;
            if (ChangeToBottom)
            {
                pause = true;
                foreach (var pair in changed)
                {
                    var coll = pair.Key;
                    var item = pair.Value;
                    if (coll.Contains(item))
                    {
                        coll.Remove(item);
                        coll.Add(item);
                    }
                }
                pause = false;
            }
            if (CheckStrictly) RecalculateCheckStates(items);
            var sourceItems = GetPanelItems(false);
            var targetItems = GetPanelItems(true);
            ApplyFilter();
            OnTransferChanged(sourceItems, targetItems);
        }

        void MoveSelectedRecursive(TransferItemCollection? coll, bool fromTarget, bool toTarget, List<KeyValuePair<TransferItemCollection, TransferItem>> changed)
        {
            if (coll == null) return;
            foreach (var it in coll.ToArray())
            {
                if (!it.Visible) continue;
                if (it.IsTarget == fromTarget)
                {
                    if (it.Enabled && it.selected)
                    {
                        changed.Add(new KeyValuePair<TransferItemCollection, TransferItem>(coll, it));
                        SetTargetRecursive(it, toTarget);
                    }
                    else MoveSelectedRecursive(it.subItems, fromTarget, toTarget, changed);
                }
                else MoveSelectedRecursive(it.subItems, fromTarget, toTarget, changed);
            }
        }

        void SetTargetRecursive(TransferItem item, bool value)
        {
            item.IsTarget = value;
            item.SetCheckStateDirect(CheckState.Unchecked);
            if (item.subItems != null)
            {
                foreach (var sub in item.subItems) SetTargetRecursive(sub, value);
            }
        }

        #endregion

        #region 资源释放

        protected override void Dispose(bool disposing)
        {
            hover_to_right.Dispose();
            hover_to_left.Dispose();
            input_source?.Dispose();
            input_target?.Dispose();
            base.Dispose(disposing);
        }

        #endregion

        #region 公共方法

        /// <summary>
        /// 重新加载数据
        /// </summary>
        public void Reload()
        {
            InitializeItems();
            LoadLayout();
        }

        /// <summary>
        /// 获取源列表项
        /// </summary>
        /// <returns>源列表项</returns>
        public List<TransferItem> GetSourceItems() => GetPanelItems(false);

        /// <summary>
        /// 获取目标列表项
        /// </summary>
        /// <returns>目标列表项</returns>
        public List<TransferItem> GetTargetItems() => GetPanelItems(true);

        List<TransferItem> GetPanelItems(bool isTarget)
        {
            var list = new List<TransferItem>();
            if (items == null) return list;
            CollectPanelItems(items, isTarget, list);
            return list;
        }
        void CollectPanelItems(TransferItemCollection? coll, bool isTarget, List<TransferItem> list)
        {
            if (coll == null) return;
            foreach (var it in coll)
            {
                if (!it.Visible) continue;
                if (it.Enabled && it.IsTarget == isTarget) list.Add(it);
                CollectPanelItems(it.subItems, isTarget, list);
            }
        }

        List<TransferItem> GetAllItems()
        {
            var list = new List<TransferItem>();
            CollectAllItems(items, list);
            return list;
        }
        void CollectAllItems(TransferItemCollection? coll, List<TransferItem> list)
        {
            if (coll == null) return;
            foreach (var it in coll)
            {
                list.Add(it);
                CollectAllItems(it.subItems, list);
            }
        }

        /// <summary>
        /// 设置源列表搜索文本
        /// </summary>
        /// <param name="text">搜索文本</param>
        public void SetSourceSearchText(string text)
        {
            if (input_source == null) SetSourceSearchTextCore(text.Trim());
            else input_source.Text = text;
        }

        /// <summary>
        /// 设置目标列表搜索文本
        /// </summary>
        /// <param name="text">搜索文本</param>
        public void SetTargetSearchText(string text)
        {
            if (input_target == null) SetTargetSearchTextCore(text.Trim());
            else input_target.Text = text;
        }

        bool SetSourceSearchTextCore(string text)
        {
            if (sourceSearchText == text) return false;
            sourceSearchText = text;
            OnSearch(text, true);
            return ApplyFilter();
        }
        bool SetTargetSearchTextCore(string text)
        {
            if (targetSearchText == text) return false;
            targetSearchText = text;
            OnSearch(text, false);
            return ApplyFilter();
        }

        /// <summary>
        /// 按指定顺序设置目标项（通过TransferItem引用）
        /// </summary>
        /// <param name="targetItems">目标项集合，按顺序排列</param>
        public void SetTargetItems(IEnumerable<TransferItem> targetItems)
        {
            if (items == null) return;
            ApplyTargets(targetItems);
        }

        /// <summary>
        /// 按指定顺序设置目标项（通过ID匹配）
        /// </summary>
        /// <param name="targetIds">目标项ID集合，按顺序排列</param>
        public void SetTargetItemsById(IEnumerable<string> targetIds)
        {
            if (items == null) return;
            var all = GetAllItems();
            var targets = new List<TransferItem>();
            foreach (var targetId in targetIds)
            {
                var item = all.FirstOrDefault(it => it.ID == targetId);
                if (item != null) targets.Add(item);
            }
            ApplyTargets(targets);
        }

        /// <summary>
        /// 按指定顺序设置目标项（通过Value匹配）
        /// </summary>
        /// <param name="targetValues">目标项Value集合，按顺序排列</param>
        public void SetTargetItemsByValue(IEnumerable<object> targetValues)
        {
            if (items == null) return;
            var all = GetAllItems();
            var targets = new List<TransferItem>();
            foreach (var targetValue in targetValues)
            {
                var item = all.FirstOrDefault(it => Equals(it.Value, targetValue));
                if (item != null) targets.Add(item);
            }
            ApplyTargets(targets);
        }

        void ApplyTargets(IEnumerable<TransferItem> targetItems)
        {
            if (items == null) return;
            pause = true;
            var all = GetAllItems();
            var lookup = new HashSet<TransferItem>(all);
            foreach (var it in all) it.IsTarget = false;
            var targetList = new List<TransferItem>();
            foreach (var targetItem in targetItems)
            {
                if (lookup.Contains(targetItem))
                {
                    targetItem.IsTarget = true;
                    if (!targetList.Contains(targetItem)) targetList.Add(targetItem);
                }
            }
            var sourceItems = new List<TransferItem>();
            foreach (var root in items) if (!root.IsTarget) sourceItems.Add(root);
            var targetRoots = new List<TransferItem>();
            foreach (var targetItem in targetList) if (items.Contains(targetItem)) targetRoots.Add(targetItem);
            items.Dispose();
            foreach (var it in sourceItems) items.Add(it);
            foreach (var it in targetRoots) items.Add(it);
            pause = false;
            ApplyFilter();
        }

        bool searching = false;
        private void input_source_TextChanged(object? sender, EventArgs e)
        {
            if (sender is Input input)
            {
                input.Loading = searching = true;
                ITask.Run(() =>
                {
                    if (SetSourceSearchTextCore(input.Text.Trim())) input.Loading = false;
                });
            }
        }

        private void input_target_TextChanged(object? sender, EventArgs e)
        {
            if (sender is Input input)
            {
                input.Loading = searching = true;
                ITask.Run(() =>
                {
                    if (SetTargetSearchTextCore(input.Text.Trim())) input.Loading = false;
                });
            }
        }

        #endregion
    }

    public class TransferItemCollection : iCollection<TransferItem>
    {
        public TransferItemCollection(Transfer it)
        {
            BindData(it);
        }
        public TransferItemCollection(TransferItem it)
        {
            BindData(it);
        }

        internal TransferItemCollection BindData(Transfer it)
        {
            action = render =>
            {
                if (render) it.LoadLayout(true);
                else it.Invalidate();
            };
            return this;
        }

        internal TransferItemCollection BindData(TransferItem it)
        {
            action = render =>
            {
                if (it.PARENT == null) return;
                if (it.subItems != null)
                {
                    foreach (var item in it.subItems) BindChildren(item, it.PARENT, it);
                }
                if (render) it.PARENT.LoadLayout(true);
                else it.PARENT.Invalidate();
            };
            return this;
        }

        static void BindChildren(TransferItem item, Transfer parent, TransferItem parentItem)
        {
            item.PARENT = parent;
            item.ParentItem = parentItem;
            if (item.subItems != null)
            {
                foreach (var sub in item.subItems) BindChildren(sub, parent, item);
            }
        }
    }

    /// <summary>
    /// 穿梭框项
    /// </summary>
    public class TransferItem
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public TransferItem()
        {
            Text = string.Empty;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="text">文本</param>
        public TransferItem(string text)
        {
            Text = text;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="text">文本</param>
        /// <param name="value">值</param>
        public TransferItem(string text, object value)
        {
            Text = text;
            Value = value;
        }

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

        string? text;
        /// <summary>
        /// 文本
        /// </summary>
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null), Localizable(true)]
        public string? Text
        {
            get => Localization.GetLangI(LocalizationText, text, new string?[] { "{id}", ID });
            set
            {
                if (text == value) return;
                text = value;
                PARENT?.Invalidate();
            }
        }

        [Description("文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationText { get; set; }

        /// <summary>
        /// 值
        /// </summary>
        public object? Value { get; set; }

        internal bool selected = false;
        /// <summary>
        /// 是否选中
        /// </summary>
        public bool Selected
        {
            get => selected;
            set
            {
                var state = value ? CheckState.Checked : CheckState.Unchecked;
                if (selected == value && checkState == state) return;
                selected = value;
                checkState = state;
                PARENT?.Invalidate();
            }
        }

        internal CheckState checkState = CheckState.Unchecked;
        /// <summary>
        /// 选中状态
        /// </summary>
        [Description("选中状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(CheckState.Unchecked)]
        public CheckState CheckState
        {
            get => checkState;
            set
            {
                if (checkState == value) return;
                checkState = value;
                selected = value == CheckState.Checked;
                PARENT?.Invalidate();
            }
        }
        internal void SetCheckStateDirect(CheckState value)
        {
            checkState = value;
            selected = value == CheckState.Checked;
        }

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
                PARENT?.Invalidate();
            }
        }

        #endregion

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
                PARENT?.LoadLayout();
            }
        }

        #region 禁用

        bool enabled = true;
        /// <summary>
        /// 禁用状态
        /// </summary>
        [Description("禁用状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool Enabled
        {
            get => enabled;
            set
            {
                if (enabled == value) return;
                enabled = value;
                PARENT?.Invalidate();
            }
        }

        #endregion

        /// <summary>
        /// 是否在目标列表
        /// </summary>
        public bool IsTarget { get; set; }

        public object? Tag { get; set; }

        internal TransferItemCollection? subItems;
        /// <summary>
        /// 子集合
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("子集合"), Category(nameof(CategoryAttribute.Appearance))]
        public TransferItemCollection Sub
        {
            get
            {
                subItems ??= new TransferItemCollection(this);
                return subItems;
            }
            set => subItems = value.BindData(this);
        }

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
                expand = value;
                PARENT?.LoadLayout(true);
            }
        }
        internal bool forceExpand { get; set; }
        /// <summary>
        /// 是否可以展开
        /// </summary>
        [Description("是否可以展开"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool CanExpand => visible && subItems != null && subItems.Count > 0;

        /// <summary>
        /// 层级深度
        /// </summary>
        public int Depth { get; internal set; }

        /// <summary>
        /// 父节点
        /// </summary>
        public TransferItem? ParentItem { get; internal set; }

        #region 内部

        internal bool show { get; set; }
        internal Transfer? PARENT { get; set; }
        internal Rectangle rect { get; set; }
        internal Rectangle rect_text { get; set; }
        internal Rectangle rect_check { get; set; }
        internal Rectangle rect_arrow { get; set; }

        #endregion

        #region 设置

        public TransferItem SetID(string? value)
        {
            ID = value;
            return this;
        }

        public TransferItem SetName(string? value)
        {
            Name = value;
            return this;
        }

        public TransferItem SetText(string? value, string? localization = null)
        {
            text = value;
            LocalizationText = localization;
            return this;
        }

        public TransferItem SetVisible(bool value = false)
        {
            visible = value;
            return this;
        }

        public TransferItem SetEnabled(bool value = false)
        {
            enabled = value;
            return this;
        }

        public TransferItem SetSelected(bool value = true)
        {
            SetCheckStateDirect(value ? CheckState.Checked : CheckState.Unchecked);
            return this;
        }

        public TransferItem SetChecked(bool value = true)
        {
            SetCheckStateDirect(value ? CheckState.Checked : CheckState.Unchecked);
            return this;
        }

        public TransferItem SetChecked(CheckState value)
        {
            SetCheckStateDirect(value);
            return this;
        }

        public TransferItem SetExpand(bool value = true)
        {
            expand = value;
            return this;
        }

        public TransferItem SetSub(TransferItem value)
        {
            Sub.Add(value);
            return this;
        }

        public TransferItem SetSub(params TransferItem[] value)
        {
            Sub.AddRange(value);
            return this;
        }

        public TransferItem SetSub(IList<TransferItem> value)
        {
            Sub.AddRange(value);
            return this;
        }

        public TransferItem SetTarget(bool value = true)
        {
            IsTarget = value;
            return this;
        }

        public TransferItem SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        internal string[]? PY { get; set; }
        public string[]? GetPinyin() => PY;
        public TransferItem SetPinyin(string? value)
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
    }
}