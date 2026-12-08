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
    /// TreeSelect 树选择
    /// </summary>
    /// <seealso cref="Input"/>
    /// <remarks>树型结构的选择控件。</remarks>
    [Description("TreeSelect 树选择")]
    [ToolboxItem(true)]
    [DefaultEvent("SelectedValueChanged")]
    public class TreeSelect : Input, SubLayeredForm
    {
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
            }
        }

        /// <summary>
        /// 菜单弹出位置
        /// </summary>
        [Description("菜单弹出位置"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(TAlignFrom.BL)]
        public TAlignFrom Placement { get; set; } = TAlignFrom.BL;

        /// <summary>
        /// 列表最多显示条数
        /// </summary>
        [Description("列表最多显示条数 `0 不限制`"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(0)]
        public int MaxCount { get; set; } = 0;

        int dropDownMaxHeight = 400;
        /// <summary>
        /// 下拉最大高度（超出显示滚动条）
        /// </summary>
        [Description("下拉最大高度 `0 不限制`"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(400)]
        public int DropDownMaxHeight
        {
            get => dropDownMaxHeight;
            set
            {
                if (dropDownMaxHeight == value) return;
                dropDownMaxHeight = value;
                subForm?.ItemChanged();
                OnPropertyChanged(nameof(DropDownMaxHeight));
            }
        }

        /// <summary>
        /// 下拉圆角
        /// </summary>
        [Description("下拉圆角"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? DropDownRadius { get; set; }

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

        /// <summary>
        /// 是否列表自动宽度
        /// </summary>
        [Description("是否列表自动宽度"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ListAutoWidth { get; set; }

        /// <summary>
        /// 为空依旧下拉
        /// </summary>
        [Description("为空依旧下拉"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Empty { get; set; }

        /// <summary>
        /// 点击切换下拉
        /// </summary>
        [Description("点击切换下拉"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool ClickSwitchDropdown { get; set; } = true;

        bool defaultExpandAll = false;
        /// <summary>
        /// 默认展开全部节点
        /// </summary>
        [Description("默认展开全部节点"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool DefaultExpandAll
        {
            get => defaultExpandAll;
            set
            {
                if (defaultExpandAll == value) return;
                defaultExpandAll = value;
                if (value) ExpandAllItems(true);
                OnPropertyChanged(nameof(DefaultExpandAll));
            }
        }

        bool autoText = true;
        /// <summary>
        /// 自动设置文本
        /// </summary>
        [Description("自动设置文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool AutoText
        {
            get => autoText;
            set
            {
                if (autoText == value) return;
                autoText = value;
                RefreshText();
                OnPropertyChanged(nameof(AutoText));
            }
        }

        /// <summary>
        /// 是否为多选
        /// </summary>
        [Browsable(false)]
        [Description("是否为多选"), Category(nameof(CategoryAttribute.Data)), DefaultValue(false)]
        public virtual bool Multiple => false;

        /// <summary>
        /// 是否以复选框方式展示选中（仅 TreeSelectMultiple）
        /// </summary>
        [Browsable(false)]
        public virtual bool CheckMode => false;

        #region 隐藏

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text => base.Text;

        #endregion

        #endregion

        #region 数据

        TreeSelectItemCollection? items;
        /// <summary>
        /// 数据
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("集合"), Category(nameof(CategoryAttribute.Data))]
        public TreeSelectItemCollection Items
        {
            get
            {
                if (items == null)
                {
                    items = new TreeSelectItemCollection(this);
                    if (defaultExpandAll) ExpandAllItems(true);
                }
                return items;
            }
            set
            {
                if (items == value) return;
                items = value;
                if (items != null) items.BindData(this);
                if (defaultExpandAll) ExpandAllItems(true);
                RefreshItems();
            }
        }

        /// <summary>
        /// 刷新所有项（节点数据变化后调用）
        /// </summary>
        public void RefreshItems()
        {
            if (suspend) return;
            if (IsHandleCreated)
            {
                if (InvokeRequired)
                {
                    BeginInvoke(() => RefreshItems());
                    return;
                }
                subForm?.ItemChanged();
                Invalidate();
            }
        }

        internal bool suspend = false;

        internal void BeginUpdate()
        {
            suspend = true;
        }

        internal void EndUpdate()
        {
            suspend = false;
            RefreshItems();
        }

        /// <summary>
        /// 展开/收起全部节点
        /// </summary>
        /// <param name="value">展开</param>
        public void ExpandAllItems(bool value = true) => SetExpandAll(items, value);
        void SetExpandAll(TreeSelectItemCollection? items, bool value)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                if (it.Items == null || it.Items.Count == 0) continue;
                it.Expand = value;
                SetExpandAll(it.Items, value);
            }
        }

        #endregion

        #region 异步加载

        /// <summary>
        /// 异步加载子节点（节点 IsLeaf = false 且没有子节点时，展开触发）
        /// </summary>
        [Description("异步加载子节点"), Category(nameof(CategoryAttribute.Behavior))]
        public event TreeSelectLoadEventHandler? LoadData;

        protected virtual void OnLoadData(TreeSelectLoadEventArgs e) => LoadData?.Invoke(this, e);

        internal bool HasLoadData => LoadData != null;

        /// <summary>
        /// 请求加载子节点
        /// </summary>
        internal void RequestLoadData(TreeSelectItem item)
        {
            if (item.IsLoading || item.loadDone) return;
            item.IsLoading = true;
            try { OnLoadData(new TreeSelectLoadEventArgs(this, item)); }
            catch
            {
                item.IsLoading = false;
                throw;
            }
        }

        /// <summary>
        /// 设置子节点（线程安全，可在任意线程调用）
        /// </summary>
        /// <param name="item">父节点</param>
        /// <param name="children">子节点</param>
        public void SetChildItems(TreeSelectItem item, IEnumerable<TreeSelectItem>? children)
        {
            if (item == null) return;
            if (IsHandleCreated && InvokeRequired)
            {
                BeginInvoke(() => SetChildItems(item, children));
                return;
            }
            var list = new List<TreeSelectItem>();
            if (children != null)
            {
                foreach (var it in children) list.Add(it);
            }
            BeginUpdate();
            try
            {
                item.Items.Clear();
                foreach (var it in list) item.Items.Add(it);
                item.SetLeaf(list.Count == 0);
                item.loadDone = true;
            }
            finally { EndUpdate(); }
            item.IsLoading = false;
            if (list.Count > 0) item.Expand = true;
            RefreshItems();
        }

        /// <summary>
        /// 设置子节点（线程安全，可在任意线程调用）
        /// </summary>
        public void SetChildItems(TreeSelectItem item, params TreeSelectItem[] children) => SetChildItems(item, (IEnumerable<TreeSelectItem>)children);

        /// <summary>
        /// 加载失败（下次展开可重试）
        /// </summary>
        internal void LoadDataFailed(TreeSelectItem item)
        {
            item.loadDone = false;
            item.IsLoading = false;
        }

        #endregion

        #region 操作值

        TreeSelectItem? selectedItem;
        /// <summary>
        /// 选中项
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Description("选中项"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public TreeSelectItem? SelectedItem
        {
            get => selectedItem;
            set
            {
                if (selectedItem == value) return;
                filtertext = null;
                SetSelectedItem(value);
            }
        }

        /// <summary>
        /// 选中值
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Description("选中值"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? SelectedValue
        {
            get => selectedItem?.Value;
            set
            {
                filtertext = null;
                if (value == null)
                {
                    if (selectedItem != null) SetSelectedItem(null);
                    return;
                }
                var item = FindItem(items, value);
                if (item == null)
                {
                    if (selectedItem != null) SetSelectedItem(null);
                    return;
                }
                if (selectedItem == item) return;
                SetSelectedItem(item);
            }
        }

        internal void SetSelectedItem(TreeSelectItem? item)
        {
            selectedItem = item;
            if (item != null && item.PARENT == null) item.PARENT = this;
            RefreshText();
            RefreshClearState();
            subForm?.SelectionChanged();
            Invalidate();
            OnSelectedValueChanged(SelectedValue);
            OnPropertyChanged(nameof(SelectedItem));
            OnPropertyChanged(nameof(SelectedValue));
        }

        internal virtual bool HasSelected => selectedItem != null;
        protected override bool HasValue => HasSelected;

        /// <summary>
        /// 是否选中
        /// </summary>
        public virtual bool IsSelected(TreeSelectItem item) => item == selectedItem;

        /// <summary>
        /// 是否为子节点选中（复选框半选状态）
        /// </summary>
        internal virtual bool IsIndeterminate(TreeSelectItem item)
        {
            if (item.Items == null) return false;
            foreach (var sub in item.Items)
            {
                if (IsSelected(sub) || IsIndeterminate(sub)) return true;
            }
            return false;
        }

        /// <summary>
        /// 获取节点复选框状态
        /// </summary>
        internal virtual CheckState GetCheckState(TreeSelectItem item)
        {
            if (IsSelected(item)) return CheckState.Checked;
            if (IsIndeterminate(item)) return CheckState.Indeterminate;
            return CheckState.Unchecked;
        }

        internal TreeSelectItem? FindItem(TreeSelectItemCollection? items, object value)
        {
            if (items == null) return null;
            foreach (var it in items)
            {
                if (Equals(it.Value, value) || Equals(it, value)) return it;
                var tmp = FindItem(it.Items, value);
                if (tmp != null) return tmp;
            }
            return null;
        }

        bool disableText = false;
        internal void ChangeText(string? text)
        {
            disableText = true;
            try { Text = text ?? ""; }
            finally { disableText = false; }
        }

        internal virtual void RefreshText()
        {
            if (Multiple) return;
            if (autoText) ChangeText(selectedItem?.Text);
        }

        /// <summary>
        /// 还原输入框文本
        /// </summary>
        internal virtual void ResetInputText()
        {
            if (Multiple) ChangeText(string.Empty);
            else RefreshText();
        }

        /// <summary>
        /// SelectedValue 属性值更改时发生
        /// </summary>
        [Description("SelectedValue 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event ObjectNEventHandler? SelectedValueChanged;

        protected virtual void OnSelectedValueChanged(object? e) => SelectedValueChanged?.Invoke(this, new ObjectNEventArgs(e));

        #endregion

        #region 下拉菜单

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
        bool expandDrop = false;

        internal LayeredFormTreeSelect? subForm;
        public ILayeredForm? SubForm() => subForm;

        void CloseSubForm(bool close)
        {
            if (close) subForm?.IClose();
            subForm = null;
            expandDrop = false;
            filtertext = "";
        }

        void OpenSubForm()
        {
            if (ReadOnly || items == null || items.Count == 0)
            {
                if (Empty && subForm == null) ShowLayeredForm();
                else CloseSubForm(true);
                return;
            }
            if (subForm == null) ShowLayeredForm();
        }

        void ShowLayeredForm()
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(ShowLayeredForm);
                    return;
                }
                Expand = true;
                subForm = new LayeredFormTreeSelect(this);
                subForm.Show(this);
                subForm.Disposed += (a, b) =>
                {
                    Expand = false;
                    CloseSubForm(false);
                };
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

        /// <summary>
        /// 提交选中（单击节点文本）
        /// </summary>
        internal virtual void DropDownChange(TreeSelectItem item)
        {
            if (Multiple) ToggleItem(item);
            else
            {
                SetSelectedItem(item);
                ExpandDrop = false;
            }
        }

        /// <summary>
        /// 复选框点击
        /// </summary>
        internal virtual void DropDownCheck(TreeSelectItem item, bool check)
        {
            if (Multiple) ToggleItem(item, check);
            else
            {
                SetSelectedItem(check ? item : null);
                if (check) ExpandDrop = false;
            }
        }

        /// <summary>
        /// 切换选中状态（多选）
        /// </summary>
        internal virtual void ToggleItem(TreeSelectItem item, bool? check = null)
        {
            var state = check.HasValue ? (check.Value ? CheckState.Checked : CheckState.Unchecked) : (GetCheckState(item) == CheckState.Checked ? CheckState.Unchecked : CheckState.Checked);
            item.CheckState = state;
            if (item.PARENT != null) item.PARENT = this;
            subForm?.SelectionChanged();
            Invalidate();
            OnSelectedValueChanged(SelectedValue);
        }

        /// <summary>
        /// 下拉筛选
        /// </summary>
        internal void Filter(string? text)
        {
            if (filtertext == text) return;
            filtertext = text;
            subForm?.TextChange(text);
        }
        string? filtertext;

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
            if (!showicon) return;
            using (var pen = new Pen(Colour.TextQuaternary.Get(ColorScheme, nameof(TreeSelect), Name), 2F))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                g.DrawLines(pen, rect_r.TriangleLinesVertical(ArrowProg));
            }
        }

        #endregion

        #region 动画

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
                if (Config.HasAnimation(nameof(AntdUI.TreeSelect)))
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

        #region 鼠标

        protected override void OnClickContent(MouseEventArgs e)
        {
            if (ClickSwitchDropdown)
            {
                if (e.Button == MouseButtons.Left) ExpandDrop = !expandDrop;
                else ExpandDrop = false;
            }
            else
            {
                if (HasFocus)
                {
                    if (expandDrop) return;
                    if (e.Button == MouseButtons.Left) ExpandDrop = !expandDrop;
                    else ExpandDrop = false;
                }
                else Focus();
            }
        }

        protected override void OnClearValue()
        {
            if (!HasSelected) return;
            filtertext = null;
            SetSelectedItem(null);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (disableText) return;
            if (!HasFocus) return;
            var searchText = Text.Trim();
            if (filtertext == searchText) return;
            if (expandDrop) subForm?.TextChange(searchText);
            else
            {
                filtertext = searchText;
                ExpandDrop = true;
            }
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            if (OS.Win7OrLower && (subForm?.Focused ?? false)) return;
            ExpandDrop = false;
        }

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            var r = base.ProcessCmdKey(ref msg, keyData);
            switch (keyData)
            {
                case Keys.F4:
                case Keys.Alt | Keys.Down:
                    ExpandDrop = true;
                    return true;
                case Keys.Down:
                    if (!expandDrop)
                    {
                        ExpandDrop = true;
                        return true;
                    }
                    break;
                case Keys.Enter:
                    if (!expandDrop)
                    {
                        ExpandDrop = true;
                        return true;
                    }
                    break;
            }
            return r;
        }

        #endregion

        #region 语言

        protected override void OnHandleCreated(EventArgs e)
        {
            this.AddListener();
            base.OnHandleCreated(e);
            if (expandDrop) OpenSubForm();
        }

        public override void HandleEvent(EventType id, object? tag)
        {
            base.HandleEvent(id, tag);
            if (selectedItem == null) return;
            switch (id)
            {
                case EventType.LANG:
                    RefreshText();
                    break;
            }
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            ThreadExpand?.Dispose();
            // 下拉浮层已由父窗体托管（Owner），此处不再主动 Close，
            // 避免父窗体退出枚举时修改窗体集合
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// TreeSelect 异步加载参数
    /// </summary>
    public class TreeSelectLoadEventArgs : EventArgs
    {
        internal TreeSelectLoadEventArgs(TreeSelect owner, TreeSelectItem item)
        {
            Owner = owner;
            Item = item;
        }

        internal TreeSelect Owner { get; }

        /// <summary>
        /// 需要加载子节点的节点
        /// </summary>
        public TreeSelectItem Item { get; }

        /// <summary>
        /// 是否已设置结果
        /// </summary>
        public bool IsCompleted { get; private set; }

        /// <summary>
        /// 完成加载
        /// </summary>
        public void Complete(params TreeSelectItem[] children) => Complete((IEnumerable<TreeSelectItem>)children);

        /// <summary>
        /// 完成加载（线程安全）
        /// </summary>
        public void Complete(IEnumerable<TreeSelectItem> children)
        {
            IsCompleted = true;
            Owner.SetChildItems(Item, children);
        }

        /// <summary>
        /// 加载失败（下次展开重新尝试）
        /// </summary>
        public void Fail()
        {
            IsCompleted = true;
            Owner.LoadDataFailed(Item);
        }
    }

    /// <summary>
    /// TreeSelect 异步加载事件
    /// </summary>
    /// <param name="sender">控件</param>
    /// <param name="e">参数</param>
    public delegate void TreeSelectLoadEventHandler(object sender, TreeSelectLoadEventArgs e);

    /// <summary>
    /// TreeSelect 节点集合
    /// </summary>
    public class TreeSelectItemCollection : iCollection<TreeSelectItem>
    {
        public TreeSelectItemCollection(TreeSelect it) => BindData(it);
        public TreeSelectItemCollection(TreeSelectItem it) => BindData(it);

        internal TreeSelectItemCollection BindData(TreeSelect it)
        {
            action = render => it.RefreshItems();
            return this;
        }

        internal TreeSelectItemCollection BindData(TreeSelectItem it)
        {
            action = render =>
            {
                if (it.PARENT == null) return;
                if (it.items != null)
                {
                    foreach (var item in it.items) item.PARENT = it.PARENT;
                }
                it.PARENT.RefreshItems();
            };
            return this;
        }
    }

    /// <summary>
    /// TreeSelect 节点
    /// </summary>
    public class TreeSelectItem
    {
        public TreeSelectItem() { }
        public TreeSelectItem(string text)
        {
            Text = text;
            _value = text;
        }
        public TreeSelectItem(string text, object value)
        {
            Text = text;
            Value = value;
        }
        public TreeSelectItem(string text, Image? icon)
        {
            Text = text;
            _value = text;
            Icon = icon;
        }
        public TreeSelectItem(string text, object value, Image? icon) : this(text, value) => Icon = icon;
        public TreeSelectItem(string text, object value, string svg) : this(text, value) => IconSvg = svg;

        /// <summary>
        /// ID
        /// </summary>
        [Description("ID"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? ID { get; set; }

        /// <summary>
        /// 序号（布局时赋值）
        /// </summary>
        [Browsable(false)]
        public int Index { get; internal set; }

        string? text;
        /// <summary>
        /// 文本
        /// </summary>
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? Text
        {
            get => Localization.GetLangI(LocalizationText, text);
            set
            {
                if (text == value) return;
                text = value;
                Refresh();
            }
        }

        /// <summary>
        /// 国际化（文本）
        /// </summary>
        [Description("文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationText { get; set; }

        /// <summary>
        /// 标题（antd 命名，等同 Text）
        /// </summary>
        [Description("标题"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? Title
        {
            get => Text;
            set => Text = value;
        }

        object? _value;
        /// <summary>
        /// 值
        /// </summary>
        [Description("值"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? Value
        {
            get => _value ?? (text == null ? null : text);
            set => _value = value;
        }

        /// <summary>
        /// 值（等同 Value）
        /// </summary>
        [Description("值"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? Tag
        {
            get => Value;
            set => Value = value;
        }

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
                Refresh();
            }
        }

        string? iconSvg;
        /// <summary>
        /// 图标SVG
        /// </summary>
        [Description("图标SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? IconSvg
        {
            get => iconSvg;
            set
            {
                if (iconSvg == value) return;
                iconSvg = value;
                Refresh();
            }
        }

        /// <summary>
        /// 图标比例
        /// </summary>
        [Description("图标比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public float? IconRatio { get; set; }

        /// <summary>
        /// 是否包含图标
        /// </summary>
        internal bool HasIcon => iconSvg != null || icon != null;

        string? subTitle;
        /// <summary>
        /// 子文本
        /// </summary>
        [Description("子文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? SubTitle
        {
            get => Localization.GetLangI(LocalizationSubTitle, subTitle);
            set
            {
                if (subTitle == value) return;
                subTitle = value;
                Refresh();
            }
        }

        /// <summary>
        /// 国际化（子文本）
        /// </summary>
        [Description("子文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationSubTitle { get; set; }

        bool enable = true;
        /// <summary>
        /// 是否启用
        /// </summary>
        [Description("是否启用"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool Enable
        {
            get => enable;
            set
            {
                if (enable == value) return;
                enable = value;
                Refresh();
            }
        }

        /// <summary>
        /// 是否启用（等同 Enable）
        /// </summary>
        [Description("是否启用"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool Enabled
        {
            get => enable;
            set => Enable = value;
        }

        bool visible = true;
        /// <summary>
        /// 是否显示
        /// </summary>
        [Description("是否显示"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool Visible
        {
            get => visible;
            set
            {
                if (visible == value) return;
                visible = value;
                Refresh();
            }
        }

        bool expand = false;
        /// <summary>
        /// 是否展开
        /// </summary>
        [Description("是否展开"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Expand
        {
            get => expand;
            set
            {
                if (expand == value) return;
                expand = value;
                Refresh();
            }
        }

        bool? isLeaf;
        /// <summary>
        /// 是否叶子节点（null 自动判断；异步加载时设置为 false 以显示展开箭头）
        /// </summary>
        [Description("是否叶子节点 `null 自动判断`"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(null)]
        public bool? IsLeaf
        {
            get => isLeaf;
            set
            {
                if (isLeaf == value) return;
                isLeaf = value;
                Refresh();
            }
        }

        bool isLoading;
        /// <summary>
        /// 是否正在加载子节点
        /// </summary>
        [Browsable(false)]
        [Description("是否正在加载子节点"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool IsLoading
        {
            get => isLoading;
            internal set
            {
                if (isLoading == value) return;
                isLoading = value;
                Refresh();
            }
        }

        internal bool loadDone = false;

        /// <summary>
        /// 是否需要异步加载子节点
        /// </summary>
        [Browsable(false)]
        public bool NeedLoad => isLeaf == false && !loadDone && (items == null || items.Count == 0);

        /// <summary>
        /// 是否可以展开
        /// </summary>
        [Browsable(false)]
        public bool CanExpand => visible && (isLeaf != true) && ((items != null && items.Count > 0) || isLeaf == false);

        CheckState checkState = CheckState.Unchecked;
        /// <summary>
        /// 选中状态（多选/复选框）
        /// </summary>
        [Description("选中状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(CheckState.Unchecked)]
        public CheckState CheckState
        {
            get => checkState;
            set
            {
                if (checkState == value) return;
                checkState = value;
                Refresh();
            }
        }

        /// <summary>
        /// 是否选中（多选/复选框）
        /// </summary>
        [Description("是否选中"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Checked
        {
            get => checkState == CheckState.Checked;
            set => CheckState = value ? CheckState.Checked : CheckState.Unchecked;
        }

        #region 样式

        Color? fore;
        /// <summary>
        /// 文字颜色
        /// </summary>
        [Description("文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? Fore
        {
            get => fore;
            set
            {
                if (fore == value) return;
                fore = value;
                Refresh();
            }
        }

        Color? foreSub;
        /// <summary>
        /// 子文字颜色
        /// </summary>
        [Description("子文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ForeSub
        {
            get => foreSub;
            set
            {
                if (foreSub == value) return;
                foreSub = value;
                Refresh();
            }
        }

        Color? back;
        /// <summary>
        /// 背景颜色
        /// </summary>
        [Description("背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? Back
        {
            get => back;
            set
            {
                if (back == value) return;
                back = value;
                Refresh();
            }
        }

        #endregion

        #region 子节点

        internal TreeSelectItemCollection? items;
        /// <summary>
        /// 子节点
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("子节点"), Category(nameof(CategoryAttribute.Data))]
        public TreeSelectItemCollection Items
        {
            get
            {
                if (items == null)
                {
                    items = new TreeSelectItemCollection(this);
                }
                return items;
            }
            set
            {
                if (items == value) return;
                items = value;
                if (items != null) items.BindData(this);
                Refresh();
            }
        }

        #endregion

        #region 内部

        internal TreeSelectItem? ParentItem { get; set; }

        internal TreeSelect? PARENT { get; set; }

        internal int Depth { get; set; }

        internal Rectangle rect { get; set; }
        internal Rectangle rect_all { get; set; }
        internal Rectangle arrow_rect { get; set; }
        internal Rectangle check_rect { get; set; }
        internal Rectangle ico_rect { get; set; }
        internal Rectangle txt_rect { get; set; }
        internal Rectangle subtxt_rect { get; set; }

        void Refresh() => PARENT?.RefreshItems();

        /// <summary>
        /// 布局节点
        /// </summary>
        /// <remarks>
        /// x = 内边距，depth_gap = 每层缩进，icon_size + gap = 箭头/复选/图标占位。
        /// 叶子节点也保留箭头占位，保证同层节点文字左侧对齐。
        /// </remarks>
        internal void SetRect(Canvas g, Font font, int depth, bool checkable, int x, int y, int row_height, int depth_gap, int icon_size, int text_height, int gap)
        {
            Depth = depth;
            int slot = icon_size + gap;
            int text_width = g.MeasureText(Text, font).Width;

            int x0 = x + (depth_gap * depth), nx = x0 + slot;
            int ny = y + (row_height - icon_size) / 2;
            int txt_y = y + (row_height - (text_height + gap)) / 2;

            arrow_rect = new Rectangle(x0, ny, icon_size, icon_size);
            check_rect = Rectangle.Empty;
            ico_rect = Rectangle.Empty;
            subtxt_rect = Rectangle.Empty;

            if (checkable)
            {
                check_rect = new Rectangle(nx, ny, icon_size, icon_size);
                nx += slot;
            }
            if (HasIcon)
            {
                int ico_size = IconRatio.HasValue ? (int)(icon_size * IconRatio.Value) : icon_size;
                ico_rect = new Rectangle(nx + (icon_size - ico_size) / 2, ny + (icon_size - ico_size) / 2, ico_size, ico_size);
                nx += slot;
            }

            int txt_w = text_width + gap, txt_h = text_height + gap;
            if (subTitle == null)
            {
                txt_rect = new Rectangle(nx, txt_y, txt_w, txt_h);
                rect = txt_rect;
            }
            else
            {
                var sizesub = g.MeasureText(SubTitle, font);
                int sub_w = sizesub.Width + gap;
                txt_rect = new Rectangle(nx, txt_y, txt_w, txt_h);
                subtxt_rect = new Rectangle(txt_rect.Right, txt_y, sub_w, txt_h);
                rect = new Rectangle(nx, txt_y, txt_w + sub_w, txt_h);
            }
            rect_all = new Rectangle(x0, y, rect.Right - x0, row_height);
        }

        /// <summary>
        /// 命中检测
        /// </summary>
        internal TreeCType Contains(int x, int y, bool checkable)
        {
            if (!visible || !enable) return TreeCType.None;
            if (arrow_rect.Width > 0 && arrow_rect.Contains(x, y) && CanExpand) return TreeCType.Arrow;
            if (checkable && check_rect.Width > 0 && check_rect.Contains(x, y)) return TreeCType.Check;
            if (rect_all.Contains(x, y) || rect.Contains(x, y)) return TreeCType.Item;
            return TreeCType.None;
        }

        #endregion

        #region 设置

        public TreeSelectItem SetText(string? value, string? localization = null)
        {
            text = value;
            LocalizationText = localization;
            return this;
        }

        public TreeSelectItem SetValue(object? value)
        {
            Value = value;
            return this;
        }

        public TreeSelectItem SetSubTitle(string? value, string? localization = null)
        {
            subTitle = value;
            LocalizationSubTitle = localization;
            return this;
        }

        public TreeSelectItem SetIcon(Image? value)
        {
            icon = value;
            return this;
        }

        public TreeSelectItem SetIcon(string? svg)
        {
            iconSvg = svg;
            return this;
        }

        public TreeSelectItem SetEnable(bool value = false)
        {
            Enable = value;
            return this;
        }

        public TreeSelectItem SetVisible(bool value = true)
        {
            Visible = value;
            return this;
        }

        public TreeSelectItem SetExpand(bool value = true)
        {
            Expand = value;
            return this;
        }

        public TreeSelectItem SetLeaf(bool value = false)
        {
            IsLeaf = value;
            return this;
        }

        public TreeSelectItem SetLeaf(bool? value)
        {
            IsLeaf = value;
            return this;
        }

        public TreeSelectItem SetChecked(bool value = true)
        {
            Checked = value;
            return this;
        }

        public TreeSelectItem SetChecked(CheckState value)
        {
            CheckState = value;
            return this;
        }

        public TreeSelectItem SetFore(Color? value)
        {
            fore = value;
            return this;
        }

        public TreeSelectItem SetBack(Color? value)
        {
            back = value;
            return this;
        }

        #endregion
    }
}