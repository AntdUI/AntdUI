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
    /// Select 多选器
    /// </summary>
    /// <seealso cref="Input"/>
    /// <remarks>下拉多选器。</remarks>
    [Description("Select 多选器")]
    [ToolboxItem(true)]
    [DefaultEvent("SelectedValueChanged")]
    public partial class SelectMultiple : Input, SubLayeredForm
    {
        public SelectMultiple()
        {
            hover_close = new ITaskOpacity(nameof(SelectMultiple), this) { MaxValue = 100 };
        }

        #region 属性

        protected override bool BanInput => _list;

        bool _list = false;
        /// <summary>
        /// 是否列表样式
        /// </summary>
        [Description("是否列表样式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool List
        {
            get => _list;
            set
            {
                if (_list == value) return;
                _list = value;
                CaretInfo.ReadShow = value;
                if (value) CaretInfo.Show = false;
                CalculateRect();
                Invalidate();
            }
        }

        /// <summary>
        /// 复选框模式
        /// </summary>
        [Description("复选框模式"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool CheckMode { get; set; }

        bool autoHeight = false;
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

        bool canDelete = true;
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

        /// <summary>
        /// 菜单弹出位置
        /// </summary>
        [Description("菜单弹出位置"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(TAlignFrom.BL)]
        public TAlignFrom Placement { get; set; } = TAlignFrom.BL;

        /// <summary>
        /// 是否列表自动宽度
        /// </summary>
        [Description("是否列表自动宽度"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ListAutoWidth { get; set; }

        /// <summary>
        /// 列表最多显示条数
        /// </summary>
        [Description("列表最多显示条数"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(4)]
        public int MaxCount { get; set; } = 4;

        /// <summary>
        /// 最大选中数量
        /// </summary>
        [Description("最大选中数量"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(0)]
        public int MaxChoiceCount { get; set; }

        /// <summary>
        /// 下拉箭头是否显示
        /// </summary>
        [Description("下拉箭头是否显示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool DropDownArrow { get; set; }

        /// <summary>
        /// 下拉边距
        /// </summary>
        [Description("下拉边距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Size), "12, 5")]
        public Size DropDownPadding { get; set; } = new Size(12, 5);

        int dropDownItemGap = 0;
        /// <summary>
        /// 下拉每项间隔
        /// </summary>
        [Description("下拉每项间隔"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0)]
        public int DropDownItemGap
        {
            get => dropDownItemGap;
            set
            {
                if (dropDownItemGap == value) return;
                dropDownItemGap = value;
                OnPropertyChanged(nameof(DropDownItemGap));
            }
        }

        /// <summary>
        /// 下拉文本方向
        /// </summary>
        [Description("下拉文本方向"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TAlign.Left)]
        public TAlign DropDownTextAlign { get; set; } = TAlign.Left;

        /// <summary>
        /// 下拉为空关闭
        /// </summary>
        [Description("下拉为空关闭"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool DropDownEmptyClose { get; set; }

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
        /// 为空依旧下拉
        /// </summary>
        [Description("为空依旧下拉"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Empty { get; set; }

        #region 隐藏

        [Browsable(false)]
        public override string Text => base.Text;

        #endregion

        #endregion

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

        Color? tagBorderColor;
        /// <summary>
        /// 标签边框颜色
        /// </summary>
        [Description("标签边框颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? TagBorderColor
        {
            get => tagBorderColor;
            set
            {
                if (tagBorderColor == value) return;
                tagBorderColor = value;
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
        }

        #endregion

        #region 数据

        BaseCollection? items;
        /// <summary>
        /// 数据
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor", typeof(UITypeEditor))]
        [Description("集合"), Category(nameof(CategoryAttribute.Data))]
        public BaseCollection Items
        {
            get
            {
                if (items == null)
                {
                    items = new BaseCollection();
                    items.action = ItemsChanged;
                }
                return items;
            }
            set
            {
                if (items == value) return;
                items = value;
                if (items != null) items.action = ItemsChanged;
                TagChanged();
            }
        }

        void ItemsChanged(bool change)
        {
            if (!IsHandleCreated) return;
            if (InvokeRequired)
            {
                BeginInvoke(() => ItemsChanged(change));
                return;
            }
            TagChanged();
        }

        #endregion

        #region 操作值

        protected override bool HasValue => selectedValue.Length > 0;

        object[] selectedValue = new object[0];
        /// <summary>
        /// 选中值
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object[] SelectedValue
        {
            get => selectedValue;
            set
            {
                if (SelectedValueEquals(selectedValue, value)) return;
                selectedValue = value ?? new object[0];
                if (tag_hover >= selectedValue.Length) tag_hover = -1;
                if (tag_del >= selectedValue.Length) tag_del = -1;
                CalculateRect();
                Invalidate();
                // 重置搜索文本时不主动弹出下拉
                resettingText = true;
                try { Text = string.Empty; }
                finally { resettingText = false; }
                if (expandDrop) subForm?.SetValues(selectedValue);
                // 文本可能未变（原本就是空），这里补一次清除图标状态刷新
                RefreshClearState();
                OnSelectedValueChanged(selectedValue);
            }
        }

        static bool SelectedValueEquals(object[]? a, object[]? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a == null || b == null) return false;
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (!object.Equals(a[i], b[i])) return false;
            }
            return true;
        }

        protected override bool ShowPlaceholder => selectedValue.Length == 0;

        /// <summary>
        /// 全选项目
        /// </summary>
        public void SelectAllItems()
        {
            if (items == null || items.Count == 0) return;
            var values = new List<object>(items.Count);
            foreach (var it in items)
            {
                if (it is DividerSelectItem) continue;
                else if (it is SelectItem item)
                {
                    if (item.Enable && item.Tag != null) values.Add(item.Tag);
                }
                else if (it is GroupSelectItem) continue;
                else values.Add(it);
            }
            if (values.Count == 0) return;
            if (MaxChoiceCount > 0 && values.Count > MaxChoiceCount) values.RemoveRange(MaxChoiceCount, values.Count - MaxChoiceCount);
            if (SelectedValueEquals(selectedValue, values.ToArray())) return;
            SelectedValue = values.ToArray();
        }

        /// <summary>
        /// 清空选中
        /// </summary>
        public void ClearSelect()
        {
            SelectedValue = new object[0];
            base.OnClearValue();
        }

        void RemoveTagAt(int index)
        {
            if (index < 0 || index >= selectedValue.Length) return;
            var tmp = new List<object>(selectedValue.Length);
            tmp.AddRange(selectedValue);
            tmp.RemoveAt(index);
            SelectedValue = tmp.ToArray();
        }

        protected override void IBackSpaceKey()
        {
            if (selectedValue.Length > 0) RemoveTagAt(selectedValue.Length - 1);
        }

        /// <summary>
        /// SelectedValue 属性值更改时发生
        /// </summary>
        [Description("SelectedValue 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event ObjectsEventHandler? SelectedValueChanged;

        protected virtual void OnSelectedValueChanged(object[] e) => SelectedValueChanged?.Invoke(this, new ObjectsEventArgs(e));

        string? filtertext;
        bool resettingText;
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (HasFocus)
            {
                var searchText = Text.Trim();
                if (filtertext == searchText) return;
                filtertext = searchText;
                if (expandDrop) subForm?.TextChange(searchText);
                else if (!resettingText) ExpandDrop = true;
            }
        }

        #endregion

        #region 渲染

        bool showicon = true;
        /// <summary>
        /// 是否显示图标
        /// </summary>
        [Description("是否显示图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool ShowIcon
        {
            get => showicon;
            set
            {
                if (showicon == value) return;
                showicon = value;
                CalculateRect();
                Invalidate();
            }
        }

        public override bool HasSuffix => showicon;

        protected override void PaintRIcon(Canvas g, Rectangle rect_r)
        {
            if (showicon)
            {
                using (var pen = new Pen(Colour.TextQuaternary.Get(ColorScheme, nameof(SelectMultiple), Name), 2F))
                {
                    pen.StartCap = pen.EndCap = LineCap.Round;
                    g.DrawLines(pen, rect_r.TriangleLinesVertical(ArrowProg));
                }
            }
        }

        #endregion

        #region 事件

        /// <summary>
        /// 子项外部渲染前触发
        /// </summary>
        [Description("子项外部渲染前触发"), Category(nameof(CategoryAttribute.Appearance))]
        public event DrawItemEventHandler? DrawItem;

        public virtual bool OnDrawItem(Canvas canvas, Rectangle rect, SelectItemDraw itme, bool select, out Color? fore, out Color? foreSub, out Font? font)
        {
            if (DrawItem == null)
            {
                fore = foreSub = null;
                font = null;
                return false;
            }
            var args = new DrawItemEventArgs(canvas, rect, itme, select);
            DrawItem(this, args);
            fore = args.Fore;
            foreSub = args.ForeSub;
            font = args.Font;
            return args.Handled;
        }

        /// <summary>
        /// 标签外部渲染前触发
        /// </summary>
        [Description("标签外部渲染前触发"), Category(nameof(CategoryAttribute.Appearance))]
        public event TagDrawEventHandler? DrawTag;

        public virtual bool OnDrawTag(Canvas canvas, SelectTagItem item, out Color? fore, out Color? back, out Font? font)
        {
            if (DrawTag == null)
            {
                fore = back = null;
                font = null;
                return false;
            }
            var args = new TagDrawEventArgs(canvas, item);
            DrawTag(this, args);
            fore = args.Fore;
            back = args.Back;
            font = args.Font;
            return args.Handled;
        }

        #endregion

        #region 动画

        ISelectMultiple? subForm;
        public ILayeredForm? SubForm() => subForm;

        AnimationTask? ThreadExpand;
        float ArrowProg = -1F;
        bool expand = false;
        /// <summary>
        /// 箭头是否展开(UI)
        /// </summary>
        [Browsable(false)]
        [Description("箭头是否展开(UI)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Expand
        {
            get => expand;
            set
            {
                if (expand == value) return;
                expand = value;
                if (Config.HasAnimation(nameof(SelectMultiple)))
                {
                    ThreadExpand?.Dispose();
                    ThreadExpand = new AnimationTask(new AnimationFixedConfig(i =>
                    {
                        ArrowProg = i;
                        Invalidate();
                    }, 10, Animation.TotalFrames(10, 100), value, AnimationType.Ball).SetArrow());
                }
                else ArrowProg = value ? 1F : -1F;
            }
        }

        #endregion

        #region 焦点

        bool expandDrop = false;
        /// <summary>
        /// 展开下拉菜单
        /// </summary>
        [Browsable(false)]
        [Description("展开下拉菜单"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ExpandDrop
        {
            get => expandDrop;
            set
            {
                if (expandDrop == value) return;
                expandDrop = value;
                if (IsHandleCreated)
                {
                    if (value) OpenSubForm();
                    else CloseSubForm(true);
                }
                else if (!value) filtertext = "";
                OnExpandDropChanged(value);
            }
        }

        void CloseSubForm(bool close)
        {
            if (close) subForm?.IClose();
            subForm = null;
            ExpandDrop = false;
            filtertext = "";
        }
        void OpenSubForm()
        {
            if (ReadOnly || items == null || items.Count == 0)
            {
                if (Empty && subForm == null) ShowLayeredForm(new List<object>(0));
                else CloseSubForm(true);
            }
            else
            {
                if (subForm == null)
                {
                    var objs = new List<object>(items.Count);
                    foreach (var it in items) objs.Add(it);
                    ShowLayeredForm(objs);
                }
            }
        }
        void ShowLayeredForm(IList<object> list)
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(() => ShowLayeredForm(list));
                    return;
                }
                Expand = true;
                if (CheckMode) subForm = new LayeredFormSelectMultipleCheck(this, list, filtertext);
                else subForm = new LayeredFormSelectMultiple(this, list, filtertext);
                subForm.Disposed += (a, b) =>
                {
                    Expand = false;
                    CloseSubForm(false);
                };
                subForm.Show(this);
            }
            catch
            {
                CloseSubForm(true);
            }
        }

        /// <summary>
        /// 下拉展开 属性值更改时发生
        /// </summary>
        [Description("下拉展开 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event BoolEventHandler? ExpandDropChanged;

        protected virtual void OnExpandDropChanged(bool e) => ExpandDropChanged?.Invoke(this, new BoolEventArgs(e));

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            var r = base.ProcessCmdKey(ref msg, keyData);
            switch (keyData)
            {
                case Keys.Down:
                    ExpandDrop = true;
                    return true;
                case Keys.Enter:
                    ExpandDrop = true;
                    break;
            }
            return r;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (expandDrop) OpenSubForm();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            if (OS.Win7OrLower && (subForm?.Focused ?? false)) return;
            ExpandDrop = false;
        }

        #endregion

        #region 鼠标

        protected override void OnClearValue() => ClearSelect();

        protected override void OnClickContent(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) ExpandDrop = !expandDrop;
            else ExpandDrop = false;
        }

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
                var fore = Colour.Text.Get(ColorScheme, nameof(SelectMultiple), Name);
                var base_color = Colour.TextTertiary.Get(ColorScheme, nameof(SelectMultiple), Name);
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
            if (index < 0 || index >= selectedValue.Length) return false;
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

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            TagChanged();
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            ThreadExpand?.Dispose();
            hover_close?.Dispose();
            base.Dispose(disposing);
        }
    }
}
