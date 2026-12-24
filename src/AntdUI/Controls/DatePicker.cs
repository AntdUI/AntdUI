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
using System.Globalization;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// DatePicker 日期选择框
    /// </summary>
    /// <seealso cref="Input"/>
    /// <remarks>输入或选择日期的控件。</remarks>
    [Description("DatePicker 日期选择框")]
    [ToolboxItem(true)]
    [DefaultProperty("Value")]
    [DefaultEvent("ValueChanged")]
    public class DatePicker : Input, SubLayeredForm
    {
        #region 属性

        string dateFormat = "yyyy-MM-dd";

        /// <summary>
        /// 格式化
        /// </summary>
        [Description("格式化"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue("yyyy-MM-dd")]
        public string Format
        {
            get => dateFormat;
            set
            {
                if (dateFormat == value) return;
                dateFormat = value;
                SetText(_value);
                OnPropertyChanged(nameof(Format));
            }
        }

        DateTime? _value;
        /// <summary>
        /// 控件当前日期
        /// </summary>
        [Description("控件当前日期"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public DateTime? Value
        {
            get => _value;
            set
            {
                if (_value == value) return;
                _value = value;
                SetText(value);
                OnValueChanged(value);
                OnPropertyChanged(nameof(Value));
            }
        }

        public string? ValueToString() => _value.HasValue ? _value.Value.ToString(Format) : null;

        void SetText(DateTime? value) => Text = value.HasValue ? value.Value.ToString(Format) : string.Empty;

        /// <summary>
        /// 最小日期
        /// </summary>
        [Description("最小日期"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public DateTime? MinDate { get; set; }

        /// <summary>
        /// 最大日期
        /// </summary>
        [Description("最大日期"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public DateTime? MaxDate { get; set; }

        /// <summary>
        /// 日期徽标回调
        /// </summary>
        public Func<DateTime[], List<DateBadge>?>? BadgeAction;

        BaseCollection? items;
        /// <summary>
        /// 预置
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor", typeof(UITypeEditor))]
        [Description("预置"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public BaseCollection Presets
        {
            get
            {
                items ??= new BaseCollection();
                return items;
            }
            set => items = value;
        }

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
        /// 显示今天
        /// </summary>
        [Description("显示今天"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool ShowButtonToDay { get; set; } = true;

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
        /// 选择器类型
        /// </summary>
        [Description("选择器类型"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TDatePicker.Date)]
        public TDatePicker Picker { get; set; } = TDatePicker.Date;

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
            if (showicon) g.Svg(SvgDb.IcoDate, rect_r, Colour.TextQuaternary.Get(ColorScheme, nameof(DatePicker), Name));
        }

        #endregion

        #endregion

        #region 事件

        public event DateTimeNEventHandler? ValueChanged;

        protected virtual void OnValueChanged(DateTime? e) => ValueChanged?.Invoke(this, new DateTimeNEventArgs(e));

        /// <summary>
        /// 预置点击时发生
        /// </summary>
        [Description("预置点击时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event ObjectNEventHandler? PresetsClickChanged;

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
                    subForm = new LayeredFormDatePicker(this, date => Value = date, btn => PresetsClickChanged?.Invoke(this, new ObjectNEventArgs(btn)), BadgeAction);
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
            if (IsTextEmpty) Value = null;
            else if (DateTime.TryParseExact(Text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var _d)) PValue(_d);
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

        LayeredFormDatePicker? subForm;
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
            else if (keyData == Keys.Enter && DateTime.TryParse(Text, out var _d))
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
                if (DateTime.TryParseExact(text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var _d))
                {
                    change++;
                    subForm.SelDate = subForm.Date = _d;
                    subForm.Print();
                }
            }
        }

        void PValue(DateTime value)
        {
            Value = value;
            if (subForm == null) return;
            subForm.SelDate = subForm.Date = value;
            subForm.Print();
        }

        #endregion
    }

    /// <summary>
    /// 日期上徽标
    /// </summary>
    public class DateBadge
    {
        public DateBadge(string date)
        {
            Date = date;
        }
        public DateBadge(string date, string content)
        {
            Date = date;
            Content = content;
        }
        public DateBadge(string date, int count)
        {
            Date = date;
            if (count > 0)
            {
                if (count == 999) Content = "999";
                else if (count >= 10000) Content = Math.Round(count / 10000.0, 1) + "W";// 转换为万(W)
                else if (count >= 1000) Content = Math.Round(count / 1000.0, 1) + "K";// 转换为千(K)
                else if (count > 99) Content = "99+";
                else Content = count.ToString();
            }
        }
        public DateBadge(string date, int count, Color back) : this(date, count)
        {
            Back = back;
        }
        public DateBadge(string date, string content, Color back) : this(date, content)
        {
            Back = back;
        }

        /// <summary>
        /// 日期 yyyy-MM-dd
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// 徽标内容（空字符串是点）
        /// </summary>
        public string? Content { get; set; }

        /// <summary>
        /// 徽标SVG
        /// </summary>
        public string? Svg { get; set; }

        /// <summary>
        /// 徽标方向
        /// </summary>
        public TAlign Align { get; set; } = TAlign.TR;

        /// <summary>
        /// 徽标比例
        /// </summary>
        public float Size { get; set; } = .6F;

        /// <summary>
        /// 徽标模式（镂空）
        /// </summary>
        public bool? Mode { get; set; }

        /// <summary>
        /// 徽标前景颜色
        /// </summary>
        public Color? Fore { get; set; }

        /// <summary>
        /// 填充颜色
        /// </summary>
        public Color? Back { get; set; }

        /// <summary>
        /// 填充颜色
        /// </summary>
        [Obsolete("use Back")]
        public Color? Fill => Back;

        /// <summary>
        /// 徽标偏移X
        /// </summary>
        public int OffsetX { get; set; } = 2;

        /// <summary>
        /// 徽标偏移Y
        /// </summary>
        public int OffsetY { get; set; } = 2;

        /// <summary>
        /// 徽标边框颜色
        /// </summary>
        public Color? BorderColor { get; set; }

        /// <summary>
        /// 徽标边框宽度
        /// </summary>
        public float? BorderWidth { get; set; }

        #region 设置

        public DateBadge Set(string? value = " ", TAlign align = TAlign.TR)
        {
            Content = value;
            Align = align;
            return this;
        }
        public DateBadge SetSvg(string? value, TAlign align = TAlign.TR)
        {
            Svg = value;
            Align = align;
            return this;
        }
        public DateBadge SetAlign(TAlign value)
        {
            Align = value;
            return this;
        }
        public DateBadge SetOffset(int x, int y)
        {
            OffsetX = x;
            OffsetY = y;
            return this;
        }
        public DateBadge SetSize(float value)
        {
            Size = value;
            return this;
        }
        public DateBadge SetFore(Color? value)
        {
            Fore = value;
            return this;
        }
        public DateBadge SetBack(Color? value)
        {
            Back = value;
            return this;
        }
        public DateBadge SetMode(bool? value = true)
        {
            Mode = value;
            return this;
        }
        public DateBadge SetBorderColor(Color? value)
        {
            BorderColor = value;
            return this;
        }
        public DateBadge SetBorderWidth(float? value)
        {
            BorderWidth = value;
            return this;
        }
        public DateBadge SetBorder(float value, Color color)
        {
            BorderWidth = value;
            BorderColor = color;
            return this;
        }

        #endregion
    }
}