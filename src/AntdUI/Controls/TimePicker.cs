// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// TimePicker 时间选择框
    /// </summary>
    /// <seealso cref="Input"/>
    /// <remarks>输入或选择时间的控件。</remarks>
    [Description("TimePicker 时间选择框")]
    [ToolboxItem(true)]
    [DefaultProperty("Value")]
    [DefaultEvent("ValueChanged")]
    public class TimePicker : Input, SubLayeredForm
    {
        #region 属性

        /// <summary>
        /// 格式化
        /// </summary>
        [Description("格式化"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue("HH:mm:ss")]
        public string Format { get; set; } = "HH:mm:ss";

        TimeSpan? _value;
        /// <summary>
        /// 控件当前日期
        /// </summary>
        [Description("控件当前日期"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public TimeSpan? Value
        {
            get => _value;
            set
            {
                _value = value;
                SetText(value);
                OnValueChanged(value);
                OnPropertyChanged(nameof(Value));
            }
        }

        public string? ValueToString() => _value.HasValue ? new DateTime(1997, 1, 1, _value.Value.Hours, _value.Value.Minutes, _value.Value.Seconds).ToString(Format) : null;

        void SetText(TimeSpan? value) => Text = value.HasValue ? new DateTime(1997, 1, 1, value.Value.Hours, value.Value.Minutes, value.Value.Seconds).ToString(Format) : string.Empty;

        /// <summary>
        /// 菜单弹出位置
        /// </summary>
        [Description("菜单弹出位置"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(TAlignFrom.BL)]
        public TAlignFrom Placement { get; set; } = TAlignFrom.BL;

        /// <summary>
        /// 时间值水平对齐
        /// </summary>
        [Description("时间值水平对齐"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool ValueTimeHorizontal { get; set; }

        /// <summary>
        /// 下拉箭头是否显示
        /// </summary>
        [Description("下拉箭头是否显示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool DropDownArrow { get; set; }

        /// <summary>
        /// 是否仅点击图标显示下拉
        /// </summary>
        [Description("是否仅点击图标显示"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ClickIcon { get; set; }

        /// <summary>
        /// 显示此刻
        /// </summary>
        [Description("显示此刻"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool ShowButtonNow { get; set; } = true;

        /// <summary>
        /// 文本改变时是否更新Value值
        /// </summary>
        [Description("文本改变时是否更新Value值"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool EnabledValueTextChange { get; set; }

        #region 隐藏

        /// <summary>
        /// 是否显示滚动条
        /// </summary>
        [Browsable(false), Description("是否显示滚动条"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public override bool AutoScroll => false;

        /// <summary>
        /// 多行文本
        /// </summary>
        [Browsable(false), Description("多行文本"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public override bool Multiline => false;

        /// <summary>
        /// 自动换行
        /// </summary>
        [Browsable(false), Description("自动换行"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public override bool WordWrap => false;

        /// <summary>
        /// 使用密码框
        /// </summary>
        [Browsable(false), Description("使用密码框"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public override bool UseSystemPasswordChar => false;

        /// <summary>
        /// 自定义密码字符
        /// </summary>
        [Browsable(false), Description("自定义密码字符"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue((char)0)]
        public override char PasswordChar => base.PasswordChar;

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text => base.Text;

        #endregion

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetText(_value);
            if (expandDrop) OpenSubForm();
        }

        #region 自带图标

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
            if (showicon) g.Svg(SvgDb.IcoTime, rect_r, Colour.TextQuaternary.Get(ColorScheme, nameof(TimePicker), Name));
        }

        #endregion

        #endregion

        #region 事件

        public event TimeSpanEventHandler? ValueChanged;

        protected virtual void OnValueChanged(TimeSpan? e) => ValueChanged?.Invoke(this, new TimeSpanEventArgs(e));

        /// <summary>
        /// 下拉展开 属性值更改时发生
        /// </summary>
        [Description("下拉展开 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event BoolEventHandler? ExpandDropChanged;

        protected virtual void OnExpandDropChanged(bool e) => ExpandDropChanged?.Invoke(this, new BoolEventArgs(e));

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
                OnExpandDropChanged(value);
            }
        }

        void CloseSubForm(bool close)
        {
            if (close) subForm?.IClose();
            subForm = null;
            ExpandDrop = false;
            if (change > 0)
            {
                change = 0;
                SetText(_value);
            }
        }
        void OpenSubForm()
        {
            if (ReadOnly)
            {
                CloseSubForm(true);
                return;
            }
            if (subForm == null)
            {
                try
                {
                    subForm = new LayeredFormTimePicker(this, _value, date => Value = date);
                    subForm.Disposed += (a, b) => CloseSubForm(false);
                    subForm.Show(this);
                }
                catch
                {
                    CloseSubForm(true);
                }
            }
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            if (LostFocusClose) ExpandDrop = false;
            if (IsTextEmpty)
            {
                Value = null;
                return;
            }
            if (DateTime.TryParse("1997-1-1 " + Text, out var _d)) Value = new TimeSpan(_d.Hour, _d.Minute, _d.Second);
            SetText(_value);
        }

        bool LostFocusClose
        {
            get
            {
                if (OS.Win7OrLower && (subForm?.Focused ?? false)) return false;
                return true;
            }
        }

        #region 动画

        ILayeredForm? subForm;
        public ILayeredForm? SubForm() => subForm;

        #endregion

        #endregion

        #region 鼠标

        protected override void OnClearValue() => Value = null;

        protected override void OnClickContent(MouseEventArgs e)
        {
            if (HasFocus)
            {
                if (ClickIcon || expandDrop) return;
                if (e.Button == MouseButtons.Left) ExpandDrop = !expandDrop;
                else ExpandDrop = false;
            }
            else Focus();
        }

        protected override bool OnSuffixMouse(int x, int y)
        {
            if (ClickIcon) return rect_r.Contains(x, y);
            return base.OnSuffixMouse(x, y);
        }

        protected override void OnSuffixClick(MouseEventArgs e)
        {
            if (ClickIcon)
            {
                if (e.Button == MouseButtons.Left) ExpandDrop = !expandDrop;
                return;
            }
            base.OnSuffixClick(e);
        }

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) ExpandDrop = false;
            else if (keyData == Keys.Down) ExpandDrop = true;
            else if (keyData == Keys.Enter && DateTime.TryParse("1997-1-1 " + Text, out var _d))
            {
                PValue(_d);
                ExpandDrop = false;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        int change = 0;
        protected override void OnSetText(string text, bool isempty)
        {
            if (isempty) return;
            if (EnabledValueTextChange)
            {
                if (DateTime.TryParseExact(text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var _d)) PValue(_d);
            }
            else
            {
                if (subForm == null)
                {
                    if (HasFocus && !ClickIcon) ExpandDrop = true;
                    return;
                }
                if (subForm is LayeredFormTimePicker _SubForm && DateTime.TryParseExact(text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var _d))
                {
                    change++;
                    _SubForm.SelDate = new TimeSpan(_d.Hour, _d.Minute, _d.Second);
                    _SubForm.ScrollTime();
                }
            }
        }

        void PValue(DateTime value)
        {
            Value = new TimeSpan(value.Hour, value.Minute, value.Second);
            if (subForm is LayeredFormTimePicker _SubForm)
            {
                _SubForm.SelDate = Value;
                _SubForm.ScrollTime();
            }
        }

        #endregion
    }
}