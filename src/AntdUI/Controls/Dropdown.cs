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
    /// Dropdown 选择器
    /// </summary>
    /// <seealso cref="Button"/>
    /// <remarks>向下弹出的列表。</remarks>
    [Description("Dropdown 下拉菜单")]
    [ToolboxItem(true)]
    [DefaultEvent("SelectedValueChanged")]
    public class Dropdown : Button, SubLayeredForm
    {
        #region 属性

        /// <summary>
        /// 列表自动宽度
        /// </summary>
        [Description("列表自动宽度"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool ListAutoWidth { get; set; } = true;

        /// <summary>
        /// 触发下拉的行为
        /// </summary>
        [Description("触发下拉的行为"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(Trigger.Click)]
        public Trigger Trigger { get; set; } = Trigger.Click;

        /// <summary>
        /// 菜单弹出位置
        /// </summary>
        [Description("菜单弹出位置"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(TAlignFrom.BL)]
        public TAlignFrom Placement { get; set; } = TAlignFrom.BL;

        /// <summary>
        /// 列表最多显示条数
        /// </summary>
        [Description("列表最多显示条数"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(4)]
        public int MaxCount { get; set; } = 4;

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
        /// 点击到最里层（无节点才能点击）
        /// </summary>
        [Description("点击到最里层（无节点才能点击）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ClickEnd { get; set; }

        /// <summary>
        /// 为空依旧下拉
        /// </summary>
        [Description("为空依旧下拉"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Empty { get; set; }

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
                items ??= new BaseCollection();
                return items;
            }
            set => items = value;
        }

        /// <summary>
        /// 选中值
        /// </summary>
        [Browsable(false)]
        [Description("选中值"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? SelectedValue { get; set; }

        internal void DropDownChange(object? value)
        {
            if (SelectedValue == value) OnItemClick(value);
            else
            {
                SelectedValue = value;
                OnItemClick(value);
                OnSelectedValueChanged(value);
            }
            subForm = null;
        }

        #endregion

        #endregion

        #region 动画

        LayeredFormSelectDown? subForm;
        public ILayeredForm? SubForm() => subForm;

        AnimationTask? ThreadExpand;
        bool expand = false;
        bool Expand
        {
            get => expand;
            set
            {
                if (expand == value) return;
                expand = value;
                if (ShowArrow && Config.HasAnimation(nameof(Dropdown), Name))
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

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (Trigger == Trigger.Click)
            {
                ClickDown();
                return;
            }
            base.OnMouseClick(e);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            if (Trigger == Trigger.DoubleClick)
            {
                ClickDown();
                return;
            }
            base.OnMouseDoubleClick(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            if (Trigger == Trigger.Hover && subForm == null) ClickDown();
            base.OnMouseEnter(e);
        }

        void ClickDown()
        {
            if (items != null && items.Count > 0 || Empty)
            {
                if (subForm == null)
                {
                    List<object> objs;
                    if (items != null && items.Count > 0)
                    {
                        objs = new List<object>(items.Count);
                        foreach (var it in items) objs.Add(it);
                    }
                    else objs = new List<object>(0);
                    Expand = true;
                    subForm = new LayeredFormSelectDown(this, objs);
                    subForm.Disposed += (a, b) =>
                    {
                        subForm = null;
                        Expand = false;
                    };
                    subForm.Show(this);
                }
                else subForm?.IClose();
            }
            else subForm?.IClose();
        }

        #endregion

        #region 事件

        /// <summary>
        /// SelectedValue 属性值更改时发生
        /// </summary>
        [Description("SelectedValue 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event ObjectNEventHandler? SelectedValueChanged;

        protected virtual void OnSelectedValueChanged(object? e) => SelectedValueChanged?.Invoke(this, new ObjectNEventArgs(e));

        /// <summary>
        /// 点击项时发生
        /// </summary>
        [Description("点击项时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event ObjectNEventHandler? ItemClick;

        protected virtual void OnItemClick(object? e) => ItemClick?.Invoke(this, new ObjectNEventArgs(e));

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

        #endregion
    }
}