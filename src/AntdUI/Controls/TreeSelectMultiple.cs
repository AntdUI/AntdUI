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
    /// TreeSelect 多选器
    /// </summary>
    /// <seealso cref="TreeSelect"/>
    /// <remarks>树型结构的多选控件。</remarks>
    [Description("TreeSelect 多选器")]
    [ToolboxItem(true)]
    [DefaultEvent("SelectedValuesChanged")]
    public class TreeSelectMultiple : TreeSelect
    {
        public TreeSelectMultiple()
        {
            hover_close = new ITaskOpacity(nameof(TreeSelectMultiple), this) { MaxValue = 100 };
        }

        #region 属性

        /// <summary>
        /// 是否为多选
        /// </summary>
        [Browsable(false)]
        public override bool Multiple => true;

        /// <summary>
        /// 是否以复选框方式展示选中
        /// </summary>
        [Browsable(false)]
        public override bool CheckMode => true;

        bool checkStrictly = false;
        /// <summary>
        /// 父子节点选中状态不再关联
        /// </summary>
        [Description("父子节点选中状态不再关联"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool CheckStrictly
        {
            get => checkStrictly;
            set
            {
                if (checkStrictly == value) return;
                checkStrictly = value;
                subForm?.ItemChanged();
                OnPropertyChanged(nameof(CheckStrictly));
            }
        }

        /// <summary>
        /// 最大选中数量
        /// </summary>
        [Description("最大选中数量"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(0)]
        public int MaxChoiceCount { get; set; }

        /// <summary>
        /// 是否可以删除
        /// </summary>
        [Description("是否可以删除"), Category(nameof(CategoryAttribute.Action)), DefaultValue(true)]
        public bool CanDelete
        {
            get => canDelete;
            set
            {
                if (canDelete == value) return;
                canDelete = value;
                CalculateRect();
                Invalidate();
            }
        }
        bool canDelete = true;

        /// <summary>
        /// 间距
        /// </summary>
        [Description("间距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(4)]
        public int Gap
        {
            get => gap;
            set
            {
                if (gap == value) return;
                gap = value;
                TagChanged();
            }
        }
        int gap = 4;

        /// <summary>
        /// 自动高度
        /// </summary>
        [Description("自动高度"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool AutoHeight
        {
            get => autoHeight;
            set
            {
                if (autoHeight == value) return;
                autoHeight = value;
                CalculateRect();
                Invalidate();
            }
        }
        bool autoHeight = false;

        #region 标签

        int? tagHeight;
        /// <summary>
        /// 标签高度
        /// </summary>
        [Description("标签高度 `0 自适应`"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? TagHeight
        {
            get => tagHeight;
            set
            {
                if (tagHeight == value) return;
                tagHeight = value;
                TagChanged();
            }
        }

        int tagRadius = 4;
        /// <summary>
        /// 标签圆角
        /// </summary>
        [Description("标签圆角 `-1 半圆`"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(4)]
        public int TagRadius
        {
            get => tagRadius;
            set
            {
                if (tagRadius == value) return;
                tagRadius = value;
                Invalidate();
            }
        }

        int tagPadding = 8;
        /// <summary>
        /// 标签内边距
        /// </summary>
        [Description("标签内边距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(8)]
        public int TagPadding
        {
            get => tagPadding;
            set
            {
                if (tagPadding == value) return;
                tagPadding = value;
                TagChanged();
            }
        }

        Color? tagBack;
        /// <summary>
        /// 标签背景颜色
        /// </summary>
        [Description("标签背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? TagBack
        {
            get => tagBack;
            set
            {
                if (tagBack == value) return;
                tagBack = value;
                Invalidate();
            }
        }

        Color? tagFore;
        /// <summary>
        /// 标签文字颜色
        /// </summary>
        [Description("标签文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? TagFore
        {
            get => tagFore;
            set
            {
                if (tagFore == value) return;
                tagFore = value;
                Invalidate();
            }
        }

        bool tagBordered = false;
        /// <summary>
        /// 是否显示勾选项的边框
        /// </summary>
        [Description("是否显示勾选项的边框"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool TagBordered
        {
            get => tagBordered;
            set
            {
                if (tagBordered == value) return;
                tagBordered = value;
                Invalidate();
            }
        }

        string? tagCloseSvg;
        /// <summary>
        /// 标签关闭图标
        /// </summary>
        [Description("标签关闭图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? TagCloseSvg
        {
            get => tagCloseSvg;
            set
            {
                if (tagCloseSvg == value) return;
                tagCloseSvg = value;
                Invalidate();
            }
        }

        int maxTagCount = 0;
        /// <summary>
        /// 标签最多显示数量
        /// </summary>
        [Description("标签最多显示数量 `0 不限制`"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(0)]
        public int MaxTagCount
        {
            get => maxTagCount;
            set
            {
                if (maxTagCount == value) return;
                maxTagCount = value;
                TagChanged();
            }
        }

        int maxTagTextLength = 0;
        /// <summary>
        /// 标签文本最大长度
        /// </summary>
        [Description("标签文本最大长度 `0 不限制`"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(0)]
        public int MaxTagTextLength
        {
            get => maxTagTextLength;
            set
            {
                if (maxTagTextLength == value) return;
                maxTagTextLength = value;
                TagChanged();
            }
        }

        string tagPlaceholder = "+{0}";
        /// <summary>
        /// 标签溢出占位
        /// </summary>
        [Description("标签溢出占位 `{0} 隐藏数量`"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue("+{0}")]
        public string TagPlaceholder
        {
            get => tagPlaceholder;
            set
            {
                if (tagPlaceholder == value) return;
                tagPlaceholder = value ?? string.Empty;
                TagChanged();
            }
        }

        void TagChanged()
        {
            CalculateRect();
            Invalidate();
            subForm?.SizeChange();
        }

        #endregion

        #endregion

        #region 操作值

        /// <summary>
        /// 选中值
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Description("选中值"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public new object[] SelectedValue
        {
            get
            {
                var items = SelectedItems;
                if (items.Length == 0) return new object[0];
                var values = new List<object>(items.Length);
                foreach (var it in items)
                {
                    if (it.Value != null) values.Add(it.Value);
                }
                return values.ToArray();
            }
            set
            {
                var values = value ?? new object[0];
                var set = new HashSet<object>();
                foreach (var it in values)
                {
                    if (it != null) set.Add(it);
                }
                BeginUpdate();
                try
                {
                    SetCheckByValue(Items, set);
                    if (!CheckStrictly) RefreshAggregation(Items);
                }
                finally { EndUpdate(); }
                RefreshAll();
            }
        }

        /// <summary>
        /// 选中项
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Description("选中项"), Category(nameof(CategoryAttribute.Data))]
        public TreeSelectItem[] SelectedItems
        {
            get
            {
                var list = new List<TreeSelectItem>(4);
                CollectChecked(Items, list);
                return list.ToArray();
            }
        }

        /// <summary>
        /// 选中文本
        /// </summary>
        [Browsable(false)]
        [Description("选中文本"), Category(nameof(CategoryAttribute.Data))]
        public string[] SelectedTexts
        {
            get
            {
                var items = SelectedItems;
                var texts = new string[items.Length];
                for (int i = 0; i < items.Length; i++) texts[i] = items[i].Text ?? string.Empty;
                return texts;
            }
        }

        void CollectChecked(TreeSelectItemCollection? items, List<TreeSelectItem> list)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                if (!it.Visible) continue;
                if (it.CheckState == CheckState.Checked) list.Add(it);
                CollectChecked(it.Items, list);
            }
        }

        /// <summary>
        /// 按值设置勾选状态
        /// </summary>
        /// <param name="items">节点集合</param>
        /// <param name="values">值集合</param>
        /// <remarks>先处理子节点再处理自身，命中时非严格模式下向子节点级联勾选</remarks>
        void SetCheckByValue(TreeSelectItemCollection? items, HashSet<object> values)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                if (!it.Visible) continue;
                SetCheckByValue(it.Items, values);
                bool hit = it.Value != null && values.Contains(it.Value);
                if (hit)
                {
                    it.CheckState = CheckState.Checked;
                    if (!CheckStrictly) SetSubState(it, CheckState.Checked);
                }
                else it.CheckState = CheckState.Unchecked;
            }
        }

        /// <summary>
        /// 全选项目
        /// </summary>
        public void SelectAllItems()
        {
            if (Items == null || Items.Count == 0) return;
            var list = new List<TreeSelectItem>(8);
            CollectAll(Items, list);
            if (list.Count == 0) return;
            if (MaxChoiceCount > 0 && list.Count > MaxChoiceCount)
            {
                list.RemoveRange(MaxChoiceCount, list.Count - MaxChoiceCount);
            }
            BeginUpdate();
            try
            {
                foreach (var it in list) it.CheckState = CheckState.Checked;
            }
            finally { EndUpdate(); }
            RefreshAll();
        }

        void CollectAll(TreeSelectItemCollection items, List<TreeSelectItem> list)
        {
            foreach (var it in items)
            {
                if (!it.Visible || !it.Enable) continue;
                list.Add(it);
                if (it.Items != null) CollectAll(it.Items, list);
            }
        }

        /// <summary>
        /// 清空选中
        /// </summary>
        public void ClearSelect()
        {
            BeginUpdate();
            try { SetCheckState(Items, CheckState.Unchecked); }
            finally { EndUpdate(); }
            RefreshAll();
        }

        void SetCheckState(TreeSelectItemCollection? items, CheckState state)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                it.CheckState = state;
                SetCheckState(it.Items, state);
            }
        }

        void RefreshAll()
        {
            RefreshText();
            // 选中项变化后必须重排标签（点击/清空/删除标签都会走到这里）
            CalculateRect();
            RefreshClearState();
            subForm?.SelectionChanged();
            Invalidate();
            OnPropertyChanged(nameof(SelectedValue));
            OnSelectedValuesChanged(SelectedValue);
        }

        internal override bool HasSelected => Items != null && Items.Count > 0 && SelectedItems.Length > 0;

        protected override bool HasValue => HasSelected;

        protected override bool ShowPlaceholder => SelectedItems.Length == 0 && IsTextEmpty;

        public override bool IsSelected(TreeSelectItem item) => item.CheckState == CheckState.Checked;

        internal override CheckState GetCheckState(TreeSelectItem item)
        {
            if (item.Enable && item.CheckState == CheckState.Unchecked && !CheckStrictly && item.CanExpand) return Aggregation(item);
            return item.CheckState;
        }

        static CheckState Aggregation(TreeSelectItem item)
        {
            int count = 0, check = 0, half = 0;
            if (item.Items != null)
            {
                foreach (var sub in item.Items)
                {
                    if (!sub.Enable) continue;
                    count++;
                    if (sub.CheckState == CheckState.Checked)
                    {
                        check++;
                        half++;
                    }
                    else if (sub.CheckState == CheckState.Indeterminate) half++;
                }
            }
            if (half == 0) return CheckState.Unchecked;
            return check == count ? CheckState.Checked : CheckState.Indeterminate;
        }

        internal override void ToggleItem(TreeSelectItem item, bool? check = null)
        {
            if (!item.Enable) return;
            var state = check.HasValue
                ? (check.Value ? CheckState.Checked : CheckState.Unchecked)
                : (GetCheckState(item) == CheckState.Checked ? CheckState.Unchecked : CheckState.Checked);

            if (state == CheckState.Checked && MaxChoiceCount > 0 && SelectedItems.Length >= MaxChoiceCount) return;

            BeginUpdate();
            try
            {
                item.CheckState = state;
                if (!CheckStrictly)
                {
                    SetSubState(item, state);
                    UpdateParents(item.ParentItem);
                }
            }
            finally { EndUpdate(); }
            RefreshAll();
        }

        void RefreshAggregation(TreeSelectItemCollection? items)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                if (it.Items == null || it.Items.Count == 0) continue;
                RefreshAggregation(it.Items);
                it.CheckState = Aggregation(it);
            }
        }

        void SetSubState(TreeSelectItem item, CheckState state)
        {
            if (item.Items == null) return;
            foreach (var sub in item.Items)
            {
                if (!sub.Enable) continue;
                sub.CheckState = state;
                SetSubState(sub, state);
            }
        }

        void UpdateParents(TreeSelectItem? parent)
        {
            while (parent != null)
            {
                parent.CheckState = Aggregation(parent);
                parent = parent.ParentItem;
            }
        }

        /// <summary>
        /// 移除选中项
        /// </summary>
        public void RemoveItem(TreeSelectItem item)
        {
            if (item == null) return;
            item.CheckState = CheckState.Unchecked;
            if (!CheckStrictly)
            {
                SetSubState(item, CheckState.Unchecked);
                UpdateParents(item.ParentItem);
            }
            RefreshAll();
        }

        void RemoveTagAt(int index)
        {
            var items = SelectedItems;
            if (index < 0 || index >= items.Length) return;
            RemoveItem(items[index]);
        }

        protected override void IBackSpaceKey()
        {
            var items = SelectedItems;
            if (items.Length > 0) RemoveItem(items[items.Length - 1]);
        }

        /// <summary>
        /// SelectedValue 属性值更改时发生
        /// </summary>
        [Description("SelectedValue 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event ObjectsEventHandler? SelectedValuesChanged;

        protected virtual void OnSelectedValuesChanged(object[] e) => SelectedValuesChanged?.Invoke(this, new ObjectsEventArgs(e));

        internal override void RefreshText()
        {
            // 多选以标签展示，文本仅用于搜索
        }

        internal override void ResetInputText() => ChangeText(string.Empty);

        protected override void OnClearValue() => ClearSelect();

        #endregion

        #region 标签布局

        readonly FormatFlags sf_tag = FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.NoWrap,
            sf_tag_ellipsis = FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.NoWrapEllipsis;

        readonly List<SelectTagItem> tag_items = new List<SelectTagItem>(8);
        readonly ITaskOpacity hover_close;
        SelectTagItem? tag_overflow;
        int tag_rows = 1, tag_del = -1, tag_hover = -1;
        Rectangle tag_box;
        int tag_gap, tag_height, tag_padx, tag_close, tag_closegap = 2, tag_anchor = int.MinValue;
        float tag_radius;

        void GetTagMetrics(int font_height, int box_height)
        {
            if (font_height < Font.Height) font_height = Font.Height;
            tag_gap = (int)Math.Round(Math.Max(1, gap) * Dpi);
            int pad = Math.Max(1, (int)Math.Round(tag_gap * .75F));
            int height = tagHeight.HasValue && tagHeight.Value > 0 ? (int)Math.Round(tagHeight.Value * Dpi) : font_height + pad * 2;
            if (height < font_height) height = font_height;
            if (box_height > 2 && height > box_height - 2) height = box_height - 2;
            if (height < 1) height = 1;
            tag_height = height;
            tag_padx = (int)Math.Round(Math.Max(0, tagPadding) * Dpi);
            tag_close = (int)Math.Round(height / 2F);
            if (tag_close < (int)Math.Round(6 * Dpi)) tag_close = (int)Math.Round(6 * Dpi);
            tag_closegap = Math.Max(2, (int)Math.Round(tag_gap / 2F));
            tag_radius = tagRadius < 0 ? height / 2F : Math.Min(tagRadius * Dpi, height / 2F);
        }

        SelectTagItem? HitTagClose(int x, int y)
        {
            foreach (var it in tag_items)
            {
                if (it.Deletable && it.RectClose.Width > 0 && it.RectClose.Height > 0 && it.RectClose.Contains(x, y)) return it;
            }
            return null;
        }

        protected override bool HasLeft() => true;

        protected override int[] UseLeft(Rectangle rect, int font_height)
        {
            tag_box = rect;
            if (SelectedItems.Length == 0)
            {
                tag_items.Clear();
                tag_overflow = null;
                tag_rows = 0;
                tag_anchor = rect_r.Width > 0 ? rect_r.Left : rect.Right;
                GetTagMetrics(font_height, 0);
                SyncAutoHeight();
                return new int[] { 0, 0 };
            }
            return this.GDI(g => LayoutTags(g, rect, font_height));
        }

        int[] LayoutTags(Canvas g, Rectangle rect, int font_height)
        {
            tag_items.Clear();
            tag_overflow = null;
            tag_rows = 1;
            if (tag_hover >= SelectedItems.Length) tag_hover = -1;

            GetTagMetrics(font_height, AutoHeight ? 0 : rect.Height);
            int mh = tag_height, mgap = tag_gap;
            if (mh <= 0 || rect.Width <= 0 || rect.Height <= 0)
            {
                tag_anchor = rect_r.Width > 0 ? rect_r.Left : rect.Right;
                return new int[] { 0, 0 };
            }

            bool has_icon = rect_r.Width > 0 && rect_r.Height > 0;
            int icon_gap = (int)(font_height * IconGap), icon_pad = (int)(font_height * PaddGap);
            int right = has_icon ? rect_r.Left - mgap : rect.Right - mgap;
            tag_anchor = has_icon ? rect_r.Left : rect.Right;
            int left = rect.X + mgap;
            if (right - left < mh)
            {
                right = rect.Right;
                tag_anchor = rect.Right;
            }
            int avail = right - left;
            if (avail <= 0) return new int[] { 0, 0 };

            var selected = SelectedItems;
            int total = selected.Length,
                limit = MaxTagCount > 0 && MaxTagCount < total ? MaxTagCount : total,
                hidden = total - limit,
                max_rows = AutoHeight ? int.MaxValue : Math.Max(1, (rect.Height + mgap) / (mh + mgap)),
                row_h = mh + mgap;

            int x = left, row = 0;
            for (int i = 0; i < limit; i++)
            {
                var it = selected[i];
                string text = it.Text ?? it.Value?.ToString() ?? string.Empty;
                if (MaxTagTextLength > 0 && text.Length > MaxTagTextLength) text = text.Substring(0, MaxTagTextLength) + "…";
                bool deletable = CanDelete && Enabled && !ReadOnly && it.Enable;

                int chrome = tag_padx * 2 + (deletable ? tag_close + tag_closegap : 0),
                    text_width = g.MeasureString(text, Font).Width,
                    width = text_width + chrome;

                if (x + width > right && x > left)
                {
                    if (row + 1 < max_rows)
                    {
                        row++;
                        x = left;
                    }
                    else
                    {
                        hidden = total - i;
                        break;
                    }
                }
                bool ellipsis = false;
                if (width > avail)
                {
                    text_width = Math.Max(0, avail - chrome);
                    width = avail;
                    ellipsis = true;
                }
                var item = new SelectTagItem(i, it.Value, text, null, deletable)
                {
                    Row = row,
                    Ellipsis = ellipsis,
                    Rect = new Rectangle(x, row * row_h, width, mh)
                };
                SetTagRects(item, text_width, deletable);
                tag_items.Add(item);
                x += width + mgap;
            }

            if (hidden > 0)
            {
                string text = TagPlaceholder.Replace("{0}", hidden.ToString());
                int width = g.MeasureString(text, Font).Width + tag_padx * 2;
                while (x + width > right && x > left && tag_items.Count > 1 && tag_items[tag_items.Count - 1].Row == row)
                {
                    var last = tag_items[tag_items.Count - 1];
                    tag_items.RemoveAt(tag_items.Count - 1);
                    hidden++;
                    x = last.Rect.X;
                    text = TagPlaceholder.Replace("{0}", hidden.ToString());
                    width = g.MeasureString(text, Font).Width + tag_padx * 2;
                }
                // 仍然放不下：压缩当前行最后一个标签让位（保留整行标签被清空）
                if (x + width > right && tag_items.Count > 0 && tag_items[tag_items.Count - 1].Row == row)
                {
                    var last = tag_items[tag_items.Count - 1];
                    int target = last.Rect.Width - (x + width - right);
                    if (target >= mh)
                    {
                        bool last_del = last.Deletable;
                        int chrome = tag_padx * 2 + (last_del ? tag_close + tag_closegap : 0);
                        last.Rect = new Rectangle(last.Rect.X, last.Rect.Y, target, mh);
                        last.Ellipsis = true;
                        SetTagRects(last, Math.Max(0, target - chrome), last_del);
                        x = last.Rect.X + target + mgap;
                    }
                }
                bool ellipsis = false;
                if (width > right - x)
                {
                    width = Math.Max(0, right - x);
                    ellipsis = true;
                }
                tag_overflow = new SelectTagItem(-1, null, text, null, false)
                {
                    OverflowCount = hidden,
                    Row = row,
                    Ellipsis = ellipsis,
                    Rect = new Rectangle(x, row * row_h, width, mh)
                };
                SetTagRects(tag_overflow, Math.Max(0, width - tag_padx * 2), false);
                x += width + mgap;
            }

            tag_rows = row + 1;
            int block_height = tag_rows * mh + (tag_rows - 1) * mgap;
            int y0 = rect.Y + Math.Max(0, (rect.Height - block_height) / 2);
            if (y0 != 0)
            {
                foreach (var it in tag_items) OffsetTag(it, y0);
                if (tag_overflow != null) OffsetTag(tag_overflow, y0);
            }

            int ux = x - rect.X, uy = (tag_rows - 1) * row_h;
            if (ux > 0)
            {
                int text_inset = (HasPrefix || PrefixText != null) ? 0 : (int)(CaretInfo.Height * PaddGap);
                ux -= text_inset;
            }
            if (ux < 0) ux = 0;
            if (uy < 0) uy = 0;
            return new int[] { ux, uy };
        }

        void SetTagRects(SelectTagItem item, int text_width, bool deletable)
        {
            var rect = item.Rect;
            item.RectText = new Rectangle(rect.X + tag_padx, rect.Y, text_width, tag_height);
            item.RectClose = deletable
                ? new Rectangle(rect.X + tag_padx + text_width + tag_closegap, rect.Y + (tag_height - tag_close) / 2, tag_close, tag_close)
                : Rectangle.Empty;
        }

        static void OffsetTag(SelectTagItem item, int y)
        {
            if (y == 0) return;
            item.Rect = new Rectangle(item.Rect.X, item.Rect.Y + y, item.Rect.Width, item.Rect.Height);
            item.RectText = new Rectangle(item.RectText.X, item.RectText.Y + y, item.RectText.Width, item.RectText.Height);
            if (item.RectClose.Height > 0) item.RectClose = new Rectangle(item.RectClose.X, item.RectClose.Y + y, item.RectClose.Width, item.RectClose.Height);
        }

        protected override void UseLeftAutoHeight(int height, int y) => SyncAutoHeight();

        void SyncAutoHeight()
        {
            if (!AutoHeight) return;
            int rows = tag_rows > 0 ? tag_rows : 1;
            int need = rows * (tag_height + tag_gap) + tag_gap;
            int chrome = Height - tag_box.Height;
            if (chrome < 0) chrome = 0;
            int h = need + chrome;
            if (Height == h) return;
            Height = h;
            subForm?.SizeChange();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (SelectedItems.Length > 0)
            {
                int anchor = rect_r.Width > 0 ? rect_r.Left : tag_box.Right;
                if (anchor != tag_anchor) CalculateRect();
            }
            base.OnPaint(e);
        }

        #endregion

        #region 标签绘制

        protected override void PaintOtherBor(Canvas g, Rectangle rect_read, float radius, Color back, Color borderColor, Color borderActive)
        {
            if (tag_items.Count == 0 && tag_overflow == null) return;
            Color fore, tag_back, tag_border;
            if (Enabled)
            {
                fore = TagFore ?? Colour.Text.Get(ColorScheme, nameof(TreeSelectMultiple), Name);
                tag_back = TagBack ?? Colour.FillSecondary.Get(ColorScheme, nameof(TreeSelectMultiple), Name);
                tag_border = Colour.BorderColor.Get(ColorScheme, nameof(TreeSelectMultiple), Name);
            }
            else
            {
                fore = Colour.TextQuaternary.Get(ColorScheme, nameof(TreeSelectMultiple), Name);
                tag_back = Colour.FillTertiary.Get(ColorScheme, nameof(TreeSelectMultiple), Name);
                tag_border = Colour.BorderColorDisable.Get(ColorScheme, nameof(TreeSelectMultiple), Name);
            }
            string close_svg = TagCloseSvg ?? SvgDb.IcoErrorGhost;
            foreach (var it in tag_items) PaintTag(g, it, fore, tag_back, tag_border, close_svg);
            if (tag_overflow != null) PaintTag(g, tag_overflow, fore, tag_back, tag_border, close_svg);
        }

        void PaintTag(Canvas g, SelectTagItem it, Color fore, Color tag_back, Color tag_border, string close_svg)
        {
            using (var path = it.Rect.RoundPath(tag_radius))
            {
                g.Fill(tag_back, path);
                if (TagBordered) g.DrawBorder(tag_border, 1F * Dpi, path);
            }
            if (it.Deletable && it.RectClose.Width > 0 && it.RectClose.Height > 0)
            {
                g.PaintIconCore(it.RectClose, close_svg, GetCloseColor(it.Index), .82F);
            }
            g.String(it.Text, Font, fore, it.RectText, it.Ellipsis ? sf_tag_ellipsis : sf_tag);
        }

        Color GetCloseColor(int index)
        {
            if (!Enabled) return Colour.TextQuaternary.Get(ColorScheme, nameof(TreeSelectMultiple), Name);
            var base_color = Colour.TextTertiary.Get(ColorScheme, nameof(TreeSelectMultiple), Name);
            if (index != tag_hover) return base_color;
            var value = hover_close.Value;
            if (value <= 0) return base_color;
            return Helper.ToColor(base_color.A + value, Colour.Text.Get(ColorScheme, nameof(TreeSelectMultiple), Name));
        }

        #endregion

        #region 鼠标

        protected override bool IMouseDown(int x, int y)
        {
            tag_del = -1;
            var hit = HitTagClose(x, y);
            if (hit == null) return false;
            tag_del = hit.Index;
            return true;
        }

        protected override bool IMouseMove(int x, int y)
        {
            var hit = HitTagClose(x, y);
            int index = hit == null ? -1 : hit.Index;
            if (tag_hover != index)
            {
                tag_hover = index;
                Invalidate();
            }
            if (Enabled)
            {
                var fore = Colour.Text.Get(ColorScheme, nameof(TreeSelectMultiple), Name);
                var base_color = Colour.TextTertiary.Get(ColorScheme, nameof(TreeSelectMultiple), Name);
                hover_close.MaxValue = Math.Max(1, fore.A - base_color.A);
                hover_close.Switch = index > -1;
            }
            return index > -1;
        }

        protected override bool IMouseUp(int x, int y)
        {
            if (tag_del < 0) return false;
            int index = tag_del;
            tag_del = -1;
            var hit = HitTagClose(x, y);
            if (hit == null || hit.Index != index) return true;
            RemoveTagAt(index);
            return true;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (tag_hover > -1)
            {
                tag_hover = -1;
                Invalidate();
            }
            hover_close.Switch = false;
            base.OnMouseLeave(e);
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            hover_close?.Dispose();
            base.Dispose(disposing);
        }
    }
}
