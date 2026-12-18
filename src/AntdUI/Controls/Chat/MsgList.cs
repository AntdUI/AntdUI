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

namespace AntdUI.Chat
{
    /// <summary>
    /// MsgList 好友消息列表
    /// </summary>
    /// <remarks>好友消息列表。</remarks>
    [Description("MsgList 好友消息列表")]
    [ToolboxItem(true)]
    public class MsgList : IControl
    {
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

        /// <summary>
        /// 悬停背景色
        /// </summary>
        [Description("悬停背景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BackHover { get; set; }

        /// <summary>
        /// 激活背景颜色
        /// </summary>
        [Description("激活背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BackActive { get; set; }

        /// <summary>
        /// 激活文字颜色
        /// </summary>
        [Description("激活文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ForeActive { get; set; }

        /// <summary>
        /// 头像圆角
        /// </summary>
        [Description("头像圆角"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(6)]
        public int IconRadius { get; set; } = 6;

        /// <summary>
        /// 圆形头像
        /// </summary>
        [Description("圆形头像"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool IconRound { get; set; } = true;

        /// <summary>
        /// 圆形布局
        /// </summary>
        [Description("圆形布局"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TFit.Cover)]
        public TFit IconFit { get; set; } = TFit.Cover;

        float? iconRatio;
        /// <summary>
        /// 图标比例（相对Item高度）
        /// </summary>
        [Description("图标比例（相对Item高度）"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public float? IconRatio
        {
            get => iconRatio;
            set
            {
                if (iconRatio == value) return;
                iconRatio = value;
                ChangeList();
                Invalidate();
                OnPropertyChanged(nameof(IconRatio));
            }
        }

        float? iconGap;
        /// <summary>
        /// 图标与文本间距比例（相对Item高度）
        /// </summary>
        [Description("图标与文本间距比例（相对Item高度）"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public float? IconGap
        {
            get => iconGap;
            set
            {
                if (iconGap == value) return;
                iconGap = value;
                ChangeList();
                Invalidate();
                OnPropertyChanged(nameof(IconGap));
            }
        }

        float? buttonRatio;
        /// <summary>
        /// 按钮大小比例（相对Item高度，null为自动）
        /// </summary>
        [Description("按钮大小比例（相对Item高度，null为自动）"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public float? ButtonRatio
        {
            get => buttonRatio;
            set
            {
                if (buttonRatio == value) return;
                buttonRatio = value;
                ChangeList();
                Invalidate();
                OnPropertyChanged(nameof(ButtonRatio));
            }
        }

        float? buttonGap;
        /// <summary>
        /// 按钮间距比例（相对Item高度，null为自动）
        /// </summary>
        [Description("按钮间距比例（相对Item高度，null为自动）"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public float? ButtonGap
        {
            get => buttonGap;
            set
            {
                if (buttonGap == value) return;
                buttonGap = value;
                ChangeList();
                Invalidate();
                OnPropertyChanged(nameof(ButtonGap));
            }
        }

        /// <summary>
        /// 时间垂直居中
        /// </summary>
        [Description("时间垂直居中"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool TimeVerticalCenter { get; set; }

        int? itemHeight;
        /// <summary>
        /// 项高度（为null时根据字体自动计算）
        /// </summary>
        [Description("项高度"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? ItemHeight
        {
            get => itemHeight;
            set
            {
                if (itemHeight == value) return;
                itemHeight = value;
                ChangeList();
                Invalidate();
                OnPropertyChanged(nameof(ItemHeight));
            }
        }

        MsgItemCollection? items;
        /// <summary>
        /// 数据集合
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("数据集合"), Category(nameof(CategoryAttribute.Data))]
        public MsgItemCollection Items
        {
            get
            {
                items ??= new MsgItemCollection(this);
                return items;
            }
            set => items = value.BindData(this);
        }

        /// <summary>
        /// 滚动条
        /// </summary>
        [Browsable(false)]
        public ScrollBar ScrollBar;

        #endregion

        #region 渲染

        protected override void OnDraw(DrawEventArgs e)
        {
            if (items == null || items.Count == 0)
            {
                base.OnDraw(e);
                return;
            }
            var g = e.Canvas;
            int sy = ScrollBar.Value, radius = (int)Math.Ceiling(IconRadius * Dpi);
            g.TranslateTransform(0, -sy);
            using (var font_text = Font.GetFont(.9F))
            using (var font_time = Font.GetFont(.82F))
            {
                foreach (var it in items) PaintItem(g, it, e.Rect, sy, font_text, font_time, radius);
            }
            g.ResetTransform();
            ScrollBar.Paint(g, ColorScheme);
            base.OnDraw(e);
        }

        readonly FormatFlags SFL = FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.NoWrapEllipsis,
             SFR = FormatFlags.Right | FormatFlags.VerticalCenter | FormatFlags.NoWrapEllipsis;
        void PaintItem(Canvas g, MsgItem it, Rectangle rect, int sy, Font font_text, Font font_time, int radius)
        {
            it.show = it.Show && it.Visible && rect.IsItemVisible(sy, it.rect);
            if (it.show)
            {
                Color foreColor, foreHover;
                if (it.Select)
                {
                    foreColor = ForeActive ?? Colour.PrimaryColor.Get(ColorScheme, nameof(MsgList), Name);
                    foreHover = foreColor;
                    g.Fill(BackActive ?? Colour.Primary.Get(ColorScheme, nameof(MsgList), Name), it.rect);
                    using (var brush = new SolidBrush(foreColor))
                    {
                        try
                        {
                            g.String(it.Name, Font, brush, it.rect_name, SFL);
                            g.DrawText(it.Text, it.TextFont ?? font_text, brush, it.rect_text, it.TextFormat ?? SFL);
                            g.String(it.Time, it.TimeFont ?? font_time, brush, it.rect_time, SFR);
                        }
                        catch { }
                    }
                }
                else
                {
                    foreColor = fore ?? Colour.Text.Get(ColorScheme, nameof(MsgList), Name);
                    foreHover = Colour.Primary.Get(ColorScheme, nameof(MsgList), Name);
                    if (it.Hover) g.Fill(BackHover ?? Colour.FillTertiary.Get(ColorScheme, nameof(MsgList), Name), it.rect);
                    using (var brush = new SolidBrush(foreColor))
                    {
                        try
                        {
                            g.String(it.Name, Font, brush, it.rect_name, SFL);
                            g.DrawText(it.Text, it.TextFont ?? font_text, it.TextColor, brush, it.rect_text, it.TextFormat ?? SFL);
                            g.String(it.Time, it.TimeFont ?? font_time, it.TimeColor, brush, it.rect_time, SFR);
                        }
                        catch { }
                    }
                }
                if (PaintIcon(g, it, foreColor, radius))
                {
                    if (it.Badge != null)
                    {
                        var color = it.BadgeBack ?? Colour.Error.Get(ColorScheme, nameof(MsgList), Name);
                        if (string.IsNullOrEmpty(it.Badge))
                        {
                            int badge_size = it.rect_name.Height / 2, xy = badge_size / 3;
                            var rect_badge = new Rectangle(it.rect_icon.Right - badge_size + xy, it.rect_icon.Y - xy, badge_size, badge_size);
                            g.FillEllipse(color, rect_badge);
                        }
                        else
                        {
                            var badgesize = g.MeasureString(it.Badge, font_time).Size(g, 4, 2);
                            Rectangle rect_badge;
                            if (badgesize.Width > badgesize.Height)
                            {
                                rect_badge = new Rectangle(it.rect_icon.Right - badgesize.Width + badgesize.Width / 3, it.rect_icon.Y - badgesize.Height / 3, badgesize.Width, badgesize.Height);
                                using (var path = rect_badge.RoundPath(6 * Dpi))
                                {
                                    g.Fill(color, path);
                                }
                            }
                            else
                            {
                                int badge_size = badgesize.Width > badgesize.Height ? badgesize.Width : badgesize.Height, xy = badge_size / 3;
                                rect_badge = new Rectangle(it.rect_icon.Right - badge_size + xy, it.rect_icon.Y - xy, badge_size, badge_size);
                                g.FillEllipse(color, rect_badge);
                            }
                            g.String(it.Badge, font_time, it.BadgeFore ?? Colour.ErrorColor.Get(ColorScheme, nameof(MsgList), Name), rect_badge);
                        }
                    }
                }
                if (it.button != null && it.button.Count > 0)
                {
                    Color foreDisabled = Colour.TextQuaternary.Get(ColorScheme, nameof(MsgList), Name);
                    foreach (var btn in it.button)
                    {
                        if (!btn.Visible) continue;
                        if (btn.HoverShow && !it.Hover) continue;
                        PaintButton(g, it, btn, foreColor, foreHover, foreDisabled);
                    }
                }
            }
        }

        bool PaintIcon(Canvas g, MsgItem it, Color fore, float radius)
        {
            int count = 0;
            if (it.Icon != null)
            {
                g.Image(it.rect_icon, it.Icon, IconFit, radius, IconRound);
                count++;
            }
            if (it.IconSvg != null && g.Svg(it.IconSvg, it.rect_icon, fore)) count++;
            return count > 0;
        }
        void PaintButton(Canvas g, MsgItem it, MsgItemButton btn, Color fore, Color foreHover, Color foreDisabled)
        {
            Color color = !btn.Enabled ? foreDisabled : (btn.Hover ? foreHover : fore);
            if (btn.Hover)
            {
                if (btn.IconActive != null) g.Image(btn.IconActive, btn.rect);
                else if (btn.Icon != null) g.Image(btn.Icon, btn.rect);
                else if (!string.IsNullOrEmpty(btn.IconActiveSvg)) g.Svg(btn.IconActiveSvg, btn.rect, color);
                else if (!string.IsNullOrEmpty(btn.IconSvg)) g.Svg(btn.IconSvg, btn.rect, color);
            }
            else
            {
                if (btn.Icon != null) g.Image(btn.Icon, btn.rect);
                else if (!string.IsNullOrEmpty(btn.IconSvg)) g.Svg(btn.IconSvg, btn.rect, color);
            }
            btn.PaintBadge(Font, btn.rect, g, ColorScheme, Name);
        }

        public MsgList() { ScrollBar = new ScrollBar(this); }

        protected override void Dispose(bool disposing)
        {
            ScrollBar.Dispose();
            base.Dispose(disposing);
        }

        #endregion

        #region 鼠标

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (ScrollBar.MouseDown(e.X, e.Y))
            {
                if (items == null || items.Count == 0)
                {
                    ItemMouseClick(e, null);
                    return;
                }
                foreach (MsgItem it in Items)
                {
                    if (it.Visible && it.Contains(e.Location, 0, ScrollBar.Value, out _))
                    {
                        if (e.Button == MouseButtons.Left)
                        {
                            var btn = it.HitButton(e.Location, 0, ScrollBar.Value);
                            if (btn != null)
                            {
                                if (btn.Enabled) OnButtonClick(it, btn, e);
                                Invalidate();
                                return;
                            }
                            // 左键点击
                            it.Select = true;
                            OnItemSelected(it);
                        }
                        ItemMouseClick(e, it);
                        return;
                    }
                }
                ItemMouseClick(e, null);
            }
        }

        void ItemMouseClick(MouseEventArgs e, MsgItem? it)
        {
            int mouseClicks = e.Clicks;
            bool doubleClick = mouseClicks > 1;
            if (it == null)
            {
                if (doubleClick) OnNonItemDoubleClick(e.GenerateMouseEventArgs(mouseClicks));
                else OnNonItemClick(e.GenerateMouseEventArgs(mouseClicks));
            }
            else
            {
                if (doubleClick) OnItemDoubleClick(it, e.GenerateMouseEventArgs(mouseClicks));
                else OnItemClick(it, e.GenerateMouseEventArgs(mouseClicks));
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (ScrollBar.MouseMove(e.X, e.Y))
            {
                if (items == null || items.Count == 0) return;
                int count = 0, hand = 0;
                foreach (MsgItem it in Items)
                {
                    if (it.show)
                    {
                        if (it.Contains(e.Location, 0, ScrollBar.Value, out var change)) hand++;
                        if (change) count++;
                    }
                }
                SetCursor(hand > 0);
                if (count > 0) Invalidate();
            }
            else ILeave();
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

        void ILeave()
        {
            SetCursor(false);
            if (items == null || items.Count == 0) return;
            int count = 0;
            foreach (MsgItem it in Items)
            {
                if (it.ResetHover()) count++;
            }
            if (count > 0) Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            ScrollBar.MouseWheel(e);
            base.OnMouseWheel(e);
        }

        #endregion

        #region 事件

        /// <summary>
        /// 项目选中事件
        /// </summary>
        [Description("项目选中事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event ItemSelectedEventHandler? ItemSelected;

        /// <summary>
        /// 项目点击事件（包含鼠标信息）
        /// </summary>
        [Description("项目点击事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event ItemClickEventHandler? ItemClick;

        /// <summary>
        /// 自定义按钮点击事件
        /// </summary>
        [Description("自定义按钮点击事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event MsgItemButtonEventHandler? ButtonClick;

        /// <summary>
        /// 项目双击事件
        /// </summary>
        [Description("项目双击事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event ItemClickEventHandler? ItemDoubleClick;

        /// <summary>
        /// 空白项目点击事件（包含鼠标信息）
        /// </summary>
        [Description("空白项目点击事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event MouseEventHandler? NonItemClick;

        /// <summary>
        /// 空白项目双击事件
        /// </summary>
        [Description("空白项目双击事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event MouseEventHandler? NonItemDoubleClick;

        protected virtual void OnItemSelected(MsgItem item) => ItemSelected?.Invoke(this, new MsgItemEventArgs(item));

        protected virtual void OnItemClick(MsgItem item, MouseEventArgs e) => ItemClick?.Invoke(this, new MsgItemClickEventArgs(item, e));

        protected virtual void OnButtonClick(MsgItem item, MsgItemButton button, MouseEventArgs e) => ButtonClick?.Invoke(this, new MsgItemButtonEventArgs(item, button, e));

        protected virtual void OnItemDoubleClick(MsgItem item, MouseEventArgs e) => ItemDoubleClick?.Invoke(this, new MsgItemClickEventArgs(item, e));

        protected virtual void OnNonItemClick(MouseEventArgs e) => NonItemClick?.Invoke(this, e);

        protected virtual void OnNonItemDoubleClick(MouseEventArgs e) => NonItemDoubleClick?.Invoke(this, e);

        #endregion

        #region 布局

        protected override void OnFontChanged(EventArgs e)
        {
            ChangeList();
            base.OnFontChanged(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            ChangeList();
            base.OnSizeChanged(e);
        }
        internal void ChangeList()
        {
            var rect = ClientRectangle;
            if (items == null || items.Count == 0 || (rect.Width == 0 || rect.Height == 0)) return;
            int y = 0;
            this.GDI(g =>
            {
                var size = g.MeasureString(Config.NullText, Font).Height;
                int item_height = itemHeight.HasValue ? (int)Math.Round(itemHeight.Value * Dpi) : (int)Math.Ceiling(size * 3.856),
                gap = (int)Math.Round(item_height * .212),
                    spilt = (int)Math.Round(gap * .478),
                    gap_name = (int)Math.Round(gap * .304),
                    gap_desc = (int)Math.Round(gap * .217),
                    name_height = (int)Math.Round(item_height * .185),
                    desc_height = (int)Math.Round(item_height * .157),
                    icon_size = IconRatio.HasValue ? (int)Math.Round(item_height * IconRatio.Value) : (item_height - gap * 2),
                    icon_gap = IconGap.HasValue ? (int)Math.Round(item_height * IconGap.Value) : spilt,
                    btn_size = ButtonRatio.HasValue ? (int)Math.Round(item_height * ButtonRatio.Value) : (int)Math.Round(item_height * .3),
                    btn_gap = ButtonGap.HasValue ? (int)Math.Round(item_height * ButtonGap.Value) : spilt;

                using (var font_time = Font.GetFont(.82F))
                {
                    foreach (MsgItem it in items)
                    {
                        it.PARENT = this;
                        int time_width = 0;
                        if (!string.IsNullOrEmpty(it.Time)) time_width = g.MeasureString(it.Time, font_time).Width;

                        it.SetRect(new Rectangle(rect.X, rect.Y + y, rect.Width, item_height), time_width, gap, spilt, gap_name, gap_desc, icon_size, icon_gap, btn_size, btn_gap, name_height, desc_height, TimeVerticalCenter);
                        if (it.Visible) y += item_height;
                    }
                }
            });
            ScrollBar.SetVrSize(y, rect);
        }

        #endregion
    }

    public class MsgItemCollection : iCollection<MsgItem>
    {
        public MsgItemCollection(MsgList it)
        {
            BindData(it);
        }

        internal MsgItemCollection BindData(MsgList it)
        {
            action = render =>
            {
                if (render) it.ChangeList();
                it.Invalidate();
            };
            return this;
        }
    }

    public class MsgItem
    {
        public MsgItem() { }
        public MsgItem(string name)
        {
            _name = name;
        }
        public MsgItem(string name, Image? icon)
        {
            _name = name;
            _icon = icon;
        }

        /// <summary>
        /// ID
        /// </summary>
        [Description("ID"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? ID { get; set; }

        Image? _icon;
        /// <summary>
        /// 图标
        /// </summary>
        [Description("图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? Icon
        {
            get => _icon;
            set
            {
                if (_icon == value) return;
                _icon = value;
                Invalidates();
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
                Invalidate();
            }
        }

        string? _name;
        /// <summary>
        /// 名称
        /// </summary>
        [Description("名称"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? Name
        {
            get => _name;
            set
            {
                if (_name == value) return;
                _name = value;
                Invalidate();
            }
        }

        #region 文本

        string? _text;
        /// <summary>
        /// 文本
        /// </summary>
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? Text
        {
            get => _text;
            set
            {
                if (_text == value) return;
                _text = value;
                Invalidate();
            }
        }

        FormatFlags? _textFormat;
        /// <summary>
        /// 文本对齐方式
        /// </summary>
        [Description("文本对齐方式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public FormatFlags? TextFormat
        {
            get => _textFormat;
            set
            {
                if (_textFormat == value) return;
                _textFormat = value;
                Invalidate();
            }
        }

        Font? _textFont;
        /// <summary>
        /// 文本字体
        /// </summary>
        [Description("文本字体"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Font? TextFont
        {
            get => _textFont;
            set
            {
                if (_textFont == value) return;
                _textFont = value;
                Invalidates();
            }
        }

        Color? _textColor;
        /// <summary>
        /// 消息文本颜色
        /// </summary>
        [Description("消息文本颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? TextColor
        {
            get => _textColor;
            set
            {
                if (_textColor == value) return;
                _textColor = value;
                Invalidate();
            }
        }

        #endregion

        #region 徽标

        int count = 0;
        /// <summary>
        /// 消息数量
        /// </summary>
        [Description("消息数量"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0)]
        public int Count
        {
            get => count;
            set
            {
                count = value;
                if (value > 0)
                {
                    if (value > 99) Badge = "99+";
                    else if (value > 1) Badge = value.ToString();
                    else Badge = "";
                }
                else Badge = null;
            }
        }

        string? badge;
        /// <summary>
        /// 徽标
        /// </summary>
        [Description("徽标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? Badge
        {
            get => badge;
            set
            {
                if (badge == value) return;
                badge = value;
                Invalidates();
            }
        }

        Color? badgeBack;
        /// <summary>
        /// 徽标背景色
        /// </summary>
        [Description("徽标背景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? BadgeBack
        {
            get => badgeBack;
            set
            {
                if (badgeBack == value) return;
                badgeBack = value;
                Invalidate();
            }
        }

        Color? badgeFore;
        /// <summary>
        /// 徽标文本色
        /// </summary>
        [Description("徽标文本色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? BadgeFore
        {
            get => badgeFore;
            set
            {
                if (badgeFore == value) return;
                badgeFore = value;
                Invalidate();
            }
        }

        #endregion

        #region 时间

        string? time;
        /// <summary>
        /// 时间
        /// </summary>
        [Description("时间"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? Time
        {
            get => time;
            set
            {
                if (time == value) return;
                time = value;
                Invalidates();
            }
        }

        Color? _timeColor;
        /// <summary>
        /// 时间文本颜色
        /// </summary>
        [Description("时间文本颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? TimeColor
        {
            get => _timeColor;
            set
            {
                if (_timeColor == value) return;
                _timeColor = value;
                Invalidate();
            }
        }

        Font? _timeFont;
        /// <summary>
        /// 时间字体
        /// </summary>
        [Description("时间字体"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Font? TimeFont
        {
            get => _timeFont;
            set
            {
                if (_timeFont == value) return;
                _timeFont = value;
                Invalidates();
            }
        }

        #endregion

        #region 自定义按钮

        internal List<MsgItemButton>? button;
        /// <summary>
        /// 自定义按钮的集合
        /// </summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Description("自定义按钮的集合"), Category(nameof(CategoryAttribute.Appearance))]
        public List<MsgItemButton>? Button
        {
            get => button;
            set
            {
                if (button == value) return;
                button = value;
                Invalidates();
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
                Invalidates();
            }
        }

        /// <summary>
        /// 用户定义数据
        /// </summary>
        [Description("用户定义数据"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? Tag { get; set; }

        void Invalidate() => PARENT?.Invalidate();
        void Invalidates()
        {
            if (PARENT == null) return;
            PARENT.ChangeList();
            PARENT.Invalidate();
        }

        internal bool show { get; set; }
        internal bool Show { get; set; }

        /// <summary>
        /// 是否移动
        /// </summary>
        internal bool Hover = false;

        internal bool select = false;
        [Description("是否选中"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Select
        {
            get => select;
            set
            {
                if (select == value) return;
                select = value;
                if (value && PARENT != null)
                {
                    foreach (MsgItem it in PARENT.Items)
                    {
                        if (it != this) it.select = false;
                    }
                }
                Invalidate();
            }
        }

        internal MsgList? PARENT { get; set; }
        internal void SetRect(Rectangle _rect, int time_width, int gap, int spilt, int gap_name, int gap_desc, int icon_size, int icon_gap, int btn_size, int btn_gap, int name_height, int desc_height, bool timeVerticalCenter)
        {
            rect = _rect;
            int item_height = _rect.Height;
            int right_pad = spilt * 2, content_right = _rect.Right - right_pad;

            // 自定义按钮始终占据右侧空间（不显示也侵占）
            if (button != null && button.Count > 0)
            {
                if (btn_size < 1) btn_size = 1;
                int btn_y = _rect.Y + (item_height - btn_size) / 2;
                int ur = _rect.Right - right_pad;
                foreach (var btn in button)
                {
                    btn.PARENT = PARENT;
                    ur -= btn_size;
                    btn.rect = new Rectangle(ur, btn_y, btn_size, btn_size);
                    ur -= btn_gap;
                }
                content_right = ur;
            }

            rect_icon = new Rectangle(_rect.X + gap, _rect.Y + (item_height - icon_size) / 2, icon_size, icon_size);

            int text_x = rect_icon.Right + icon_gap;
            int text_width = content_right - text_x;
            if (text_width < 0) text_width = 0;

            int name_y = _rect.Y + gap + gap_name - gap_desc;
            int name_h = name_height + gap_desc * 2;
            int text_y = _rect.Y + item_height - gap - desc_height - gap_desc * 2;
            int text_h = desc_height + gap_desc * 2;

            if (timeVerticalCenter)
            {
                rect_time = new Rectangle(content_right - time_width, _rect.Y, time_width, item_height);
                int width = text_width - time_width - (time_width > 0 ? spilt : 0);
                if (width < 0) width = 0;
                rect_name = new Rectangle(text_x, name_y, width, name_h);
                rect_text = new Rectangle(text_x, text_y, width, text_h);
            }
            else
            {
                int name_width = text_width - time_width;
                if (name_width < 0) name_width = 0;
                rect_name = new Rectangle(text_x, name_y, name_width, name_h);
                rect_time = new Rectangle(rect_name.Right, name_y, time_width, name_h);
                rect_text = new Rectangle(text_x, text_y, text_width, text_h);
            }

            Show = true;
        }

        internal Rectangle rect { get; set; }

        internal MsgItemButton? HitButton(Point point, int x, int y)
        {
            if (button == null || button.Count == 0) return null;
            var p = new Point(point.X + x, point.Y + y);
            foreach (var btn in button)
            {
                if (!btn.Visible) continue;
                if (btn.HoverShow && !Hover) continue;
                if (btn.rect.Contains(p)) return btn;
            }
            return null;
        }

        internal bool Contains(Point point, int x, int y, out bool change)
        {
            if (rect.Contains(new Point(point.X + x, point.Y + y)))
            {
                change = SetHover(true);
                var hit = HitButton(point, x, y);
                if (button != null)
                {
                    foreach (var btn in button)
                    {
                        if (btn.SetHover(btn == hit)) change = true;
                    }
                }
                return true;
            }
            else
            {
                change = SetHover(false);
                if (button != null)
                {
                    foreach (var btn in button)
                    {
                        if (btn.SetHover(false)) change = true;
                    }
                }
                return false;
            }
        }

        internal bool ResetHover()
        {
            bool change = SetHover(false);
            if (button != null)
            {
                foreach (var btn in button)
                {
                    if (btn.SetHover(false)) change = true;
                }
            }
            return change;
        }

        internal bool SetHover(bool val)
        {
            bool change = false;
            if (val)
            {
                if (!Hover) change = true;
                Hover = true;
            }
            else
            {
                if (Hover) change = true;
                Hover = false;
            }
            return change;
        }

        internal Rectangle rect_name { get; set; }
        internal Rectangle rect_time { get; set; }
        internal Rectangle rect_text { get; set; }
        internal Rectangle rect_icon { get; set; }
    }

    public class MsgItemButton : BadgeConfig
    {
        public MsgItemButton() { }
        public MsgItemButton(Image? icon)
        {
            Icon = icon;
        }
        public MsgItemButton(string? icon_svg)
        {
            IconSvg = icon_svg;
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

        #region 图标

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
                Invalidate();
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
                Invalidate();
            }
        }

        Image? iconActive;
        /// <summary>
        /// 图标激活
        /// </summary>
        [Description("图标激活"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? IconActive
        {
            get => iconActive;
            set
            {
                if (iconActive == value) return;
                iconActive = value;
                Invalidate();
            }
        }

        string? iconActiveSvg;
        /// <summary>
        /// 图标激活SVG
        /// </summary>
        [Description("图标激活SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? IconActiveSvg
        {
            get => iconActiveSvg;
            set
            {
                if (iconActiveSvg == value) return;
                iconActiveSvg = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 是否包含图标
        /// </summary>
        internal bool HasIcon => !string.IsNullOrWhiteSpace(iconSvg) || icon != null;

        #endregion

        bool visible = true;
        /// <summary>
        /// 是否显示（不显示也会占据空间）
        /// </summary>
        [Description("是否显示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool Visible
        {
            get => visible;
            set
            {
                if (visible == value) return;
                visible = value;
                Invalidate();
            }
        }

        bool hoverShow = false;
        /// <summary>
        /// 仅悬浮时显示
        /// </summary>
        [Description("仅悬浮时显示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool HoverShow
        {
            get => hoverShow;
            set
            {
                if (hoverShow == value) return;
                hoverShow = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 用户定义数据
        /// </summary>
        [Description("用户定义数据"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? Tag { get; set; }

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
                Invalidate();
            }
        }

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

        /// <summary>
        /// 是否包含徽标
        /// </summary>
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
                Invalidate();
            }
        }

        internal bool SetHover(bool val)
        {
            if (hover == val) return false;
            hover = val;
            Invalidate();
            return true;
        }

        #endregion

        #region 内部

        internal MsgList? PARENT { get; set; }
        internal Rectangle rect { get; set; }

        void Invalidate() => PARENT?.Invalidate();

        #endregion

        #region 设置

        public MsgItemButton SetIcon(Image? value)
        {
            icon = value;
            return this;
        }

        public MsgItemButton SetIcon(string? svg)
        {
            iconSvg = svg;
            return this;
        }

        public MsgItemButton SetIcon(Image? img, Image? hover)
        {
            icon = img;
            IconActive = hover;
            return this;
        }

        public MsgItemButton SetIcon(string? svg, string? hover)
        {
            iconSvg = svg;
            IconActiveSvg = hover;
            return this;
        }

        public MsgItemButton SetID(string? value)
        {
            ID = value;
            return this;
        }

        public MsgItemButton SetName(string? value)
        {
            Name = value;
            return this;
        }

        public MsgItemButton SetVisible(bool value = false)
        {
            visible = value;
            return this;
        }

        public MsgItemButton SetHoverShow(bool value = true)
        {
            hoverShow = value;
            return this;
        }

        public MsgItemButton SetEnabled(bool value = false)
        {
            enabled = value;
            return this;
        }

        #region 徽标

        public MsgItemButton SetBadge(string? value = " ", TAlign align = TAlign.TR)
        {
            badge = value;
            badgeAlign = align;
            return this;
        }
        public MsgItemButton SetBadgeSvg(string? value, TAlign align = TAlign.TR)
        {
            badgeSvg = value;
            badgeAlign = align;
            return this;
        }
        public MsgItemButton SetBadgeAlign(TAlign value)
        {
            badgeAlign = value;
            return this;
        }
        public MsgItemButton SetBadgeOffset(int x, int y)
        {
            badgeOffsetX = x;
            badgeOffsetY = y;
            return this;
        }
        public MsgItemButton SetBadgeSize(float value)
        {
            badgeSize = value;
            return this;
        }
        public MsgItemButton SetBadgeMode(bool? value = true)
        {
            badgeMode = value;
            return this;
        }
        public MsgItemButton SetBadgeFore(Color? value)
        {
            badgeFore = value;
            return this;
        }
        public MsgItemButton SetBadgeBack(Color? value)
        {
            badgeBack = value;
            return this;
        }
        public MsgItemButton SetBadgeBorderColor(Color? value)
        {
            badgeBorderColor = value;
            return this;
        }
        public MsgItemButton SetBadgeBorderWidth(float? value)
        {
            badgeBorderWidth = value;
            return this;
        }
        public MsgItemButton SetBadgeBorder(float value, Color color)
        {
            badgeBorderWidth = value;
            badgeBorderColor = color;
            return this;
        }

        #endregion

        public MsgItemButton SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #endregion
    }
}