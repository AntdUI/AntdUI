// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Alert 警告提示
    /// </summary>
    /// <remarks>警告提示，展现需要关注的信息。</remarks>
    [Description("Alert 警告提示")]
    [ToolboxItem(true)]
    [DefaultProperty("Text")]
    [Designer(typeof(IControlDesigner))]
    public class Alert : IControl, IEventListener, IAutoSizeControl
    {
        public Alert()
        {
            hover_close = new ITaskOpacity(nameof(Alert), this);
        }

        #region 属性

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
                OnPropertyChanged(nameof(Radius));
            }
        }

        float borWidth = 0F;
        /// <summary>
        /// 边框宽度
        /// </summary>
        [Description("边框宽度"), Category("边框"), DefaultValue(0F)]
        public float BorderWidth
        {
            get => borWidth;
            set
            {
                if (borWidth == value) return;
                borWidth = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(BorderWidth));
            }
        }

        string? text;
        /// <summary>
        /// 文本
        /// </summary>
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public override string? Text
        {
#pragma warning disable CS8764, CS8766
            get => this.GetLangI(LocalizationText, text);
#pragma warning restore CS8764, CS8766
            set
            {
                if (text == value) return;
                if (loop && string.IsNullOrEmpty(value))
                {
                    task?.Dispose();
                    task = null;
                }
                text = value;
                ClearFont();
                OnTextChanged(EventArgs.Empty);
                OnPropertyChanged(nameof(Text));
                if (BeforeAutoSize()) Invalidate();
            }
        }

        [Description("文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationText { get; set; }

        ContentAlignment textAlign = ContentAlignment.MiddleLeft;
        /// <summary>
        /// 文本位置
        /// </summary>
        [Description("文本位置"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(ContentAlignment.MiddleLeft)]
        public ContentAlignment TextAlign
        {
            get => textAlign;
            set
            {
                if (textAlign == value) return;
                textAlign = value;
                sf = textAlign.SetAlignment(sf);
                sc = Helper.SetVerticalAlignment(sf, sc);
                Invalidate();
                OnPropertyChanged(nameof(TextAlign));
            }
        }

        string? textTitle;
        /// <summary>
        /// 标题
        /// </summary>
        [Description("标题"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Localizable(true)]
        public string? TextTitle
        {
            get => this.GetLangI(LocalizationTextTitle, textTitle);
            set
            {
                if (textTitle == value) return;
                textTitle = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(TextTitle));
            }
        }

        [Description("标题"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationTextTitle { get; set; }

        Color? textColor;
        /// <summary>
        /// 文本的自定义颜色
        /// </summary>
        [Description("文本的自定义颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? TextColor
        {
            get => textColor;
            set
            {
                if (textColor == value) return;
                textColor = value;
                Invalidate();
                OnPropertyChanged(nameof(TextColor));
            }
        }

        Color? textTitleColor;
        /// <summary>
        /// 标题的自定义颜色
        /// </summary>
        [Description("标题的自定义颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? TextTitleColor
        {
            get => textTitleColor;
            set
            {
                if (textTitleColor == value) return;
                textTitleColor = value;
                Invalidate();
                OnPropertyChanged(nameof(TextTitleColor));
            }
        }

        TType icon = TType.None;
        /// <summary>
        /// 样式
        /// </summary>
        [Description("样式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TType.None)]
        public TType Icon
        {
            get => icon;
            set
            {
                if (icon == value) return;
                icon = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(Icon));
            }
        }

        #region 图标

        string? iconSvg;
        /// <summary>
        /// 自定义图标SVG
        /// </summary>
        [Description("自定义图标SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? IconSvg
        {
            get => iconSvg;
            set
            {
                if (iconSvg == value) return;
                iconSvg = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(IconSvg));
            }
        }

        Image? iconCustom;
        /// <summary>
        /// 自定义图标
        /// </summary>
        [Description("自定义图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? IconCustom
        {
            get => iconCustom;
            set
            {
                if (iconCustom == value) return;
                iconCustom = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(IconCustom));
            }
        }

        bool closeIcon = false;
        /// <summary>
        /// 是否显示关闭图标
        /// </summary>
        [Description("是否显示关闭图标"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool CloseIcon
        {
            get => closeIcon;
            set
            {
                if (closeIcon == value) return;
                closeIcon = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(CloseIcon));
            }
        }

        float? iconratio;
        /// <summary>
        /// 图标比例
        /// </summary>
        [Description("图标比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public float? IconRatio
        {
            get => iconratio;
            set
            {
                if (iconratio == value) return;
                iconratio = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(IconRatio));
            }
        }

        float? icongap;
        /// <summary>
        /// 图标与文字间距比例
        /// </summary>
        [Description("图标与文字间距比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public float? IconGap
        {
            get => icongap;
            set
            {
                if (icongap == value) return;
                icongap = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(IconGap));
            }
        }

        /// <summary>
        /// 是否包含自定义图标
        /// </summary>
        public bool HasIcon => iconSvg != null || iconCustom != null;

        #endregion

        bool loop = false, loopState = false;
        /// <summary>
        /// 文本轮播
        /// </summary>
        [Description("文本轮播"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Loop
        {
            get => loop;
            set
            {
                if (loop == value) return;
                loop = value;
                if (IsHandleCreated) StartTask();
                OnPropertyChanged(nameof(Loop));
            }
        }

        /// <summary>
        /// 溢出轮播
        /// </summary>
        [Description("溢出轮播"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool LoopOverflow { get; set; }

        /// <summary>
        /// 轮播文本无尽
        /// </summary>
        [Description("轮播文本无尽"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool LoopInfinite { get; set; } = true;

        /// <summary>
        /// 鼠标移入时暂停轮播
        /// </summary>
        [Description("鼠标移入时暂停轮播"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool LoopPauseOnMouseEnter { get; set; } = true;

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.AddListener();
            val = icon == TType.None ? 0 : -Height;
            if (loop) StartTask();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            ClearFont();
            BeforeAutoSize();
            base.OnFontChanged(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            ClearFont();
            base.OnSizeChanged(e);
        }

        void ClearFont()
        {
            font_size = null;
            if (IsHandleCreated && loop && task == null) StartTask();
        }

        int loopSpeed = 10;
        /// <summary>
        /// 文本轮播速率
        /// </summary>
        [Description("文本轮播速率"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(10)]
        public int LoopSpeed
        {
            get => loopSpeed;
            set
            {
                if (value < 1) value = 1;
                loopSpeed = value;
            }
        }

        #region 动画

        AnimationTask? task;
        void StartTask()
        {
            task?.Dispose();
            if (loop) task = new AnimationTask(new AnimationLoopConfig(this, TextAnimation, LoopSpeed).SetEnd(EndTask));
            else Invalidate();
        }

        void EndTask()
        {
            task = null;
            Invalidate();
        }

        bool TextAnimation()
        {
            if (font_size.HasValue && font_size.Value.Width > 0)
            {
                if (LoopOverflow && font_size.Value.Width < DisplayRectangle.Width)
                {
                    loopState = true;
                    val = 0;
                    return false;
                }
                else loopState = false;
                val += 1;
                if (val > font_size.Value.Width)
                {
                    if (LoopInfinite)
                    {
                        if (Width > font_size.Value.Width) val = 0;
                        else val = -(Width - Padding.Horizontal);
                    }
                    else val = -(Width - Padding.Horizontal);
                }
                Invalidate();
            }
            else System.Threading.Thread.Sleep(1000);
            return loop;
        }

        #endregion

        #region 参数

        int val;
        Size? font_size;

        #endregion

        /// <summary>
        /// 显示区域（容器）
        /// </summary>
        public override Rectangle DisplayRectangle => ClientRectangle.PaddingRect(Padding, Dpi, borWidth / 2F);

        #endregion

        #region 事件

        /// <summary>
        /// Close时发生
        /// </summary>
        [Description("Close时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event RBoolEventHandler? CloseChanged;

        protected virtual bool OnCloseChanged() => CloseChanged == null || CloseChanged(this, EventArgs.Empty);

        #endregion

        #region 鼠标

        ITaskOpacity hover_close;
        RectangleF rect_close;
        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && closeIcon && rect_close.Contains(e.X, e.Y))
            {
                if (OnCloseChanged()) Dispose();
                return;
            }
            base.OnMouseClick(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (closeIcon)
            {
                hover_close.MaxValue = Colour.Text.Get(ColorScheme, nameof(Alert), Name).A - Colour.TextQuaternary.Get(ColorScheme, nameof(Alert), Name).A;
                hover_close.Switch = rect_close.Contains(e.X, e.Y);
                SetCursor(hover_close.Switch);
            }
            else SetCursor(false);
            base.OnMouseMove(e);
        }

        #endregion

        #region 渲染

        protected override void OnDraw(DrawEventArgs e)
        {
            var rect = DisplayRectangle;
            var g = e.Canvas;
            bool hasText = string.IsNullOrEmpty(Text);
            if (icon == TType.None && !HasIcon)
            {
                if (loop)
                {
                    if (font_size == null && !hasText) font_size = g.MeasureText(Text, Font);
                    if (font_size.HasValue)
                    {
                        g.SetClip(rect);
                        PaintText(g, rect, font_size.Value);
                        g.ResetClip();
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(TextTitle))
                    {
                        if (!hasText)
                        {
                            var size = g.MeasureText(Text, Font);
                            font_size = size;
                            int icon_size = (int)(size.Height * .86F), gap = (int)(icon_size * .4F);
                            var rect_txt = new Rectangle(rect.X + gap, rect.Y, rect.Width - gap * 2, rect.Height);
                            g.DrawText(Text, Font, textColor ?? ForeColor, rect_txt, sf);
                        }
                    }
                    else
                    {
                        using (var font_title = Font.GetFont(1.14F))
                        {
                            var size_title = g.MeasureText(TextTitle, font_title);
                            int icon_size = (int)(size_title.Height * 1.2F), gap = (int)(icon_size * .5F);
                            using (var brush = new SolidBrush(textColor ?? ForeColor))
                            using (var brushTitle = new SolidBrush(textTitleColor ?? ForeColor))
                            {
                                var rect_txt = new Rectangle(rect.X + gap, rect.Y + gap, rect.Width - (gap * 2), size_title.Height);
                                g.DrawText(TextTitle, font_title, brushTitle, rect_txt, sf);

                                int desc_y = rect_txt.Bottom + (int)(icon_size * .33F);
                                var rect_txt_desc = new Rectangle(rect_txt.X, desc_y, rect_txt.Width, rect.Height - (desc_y + gap));
                                g.DrawText(Text, Font, brush, rect_txt_desc, sEllipsis);
                            }
                        }
                    }
                }
            }
            else
            {
                float _radius = radius * Dpi;
                Color back, bor_color, color = Colour.Text.Get(ColorScheme, nameof(Alert), Name);
                switch (icon)
                {
                    case TType.Success:
                        back = Colour.SuccessBg.Get(ColorScheme, nameof(Alert), Name);
                        bor_color = Colour.SuccessBorder.Get(ColorScheme, nameof(Alert), Name);
                        break;
                    case TType.Info:
                        back = Colour.InfoBg.Get(ColorScheme, nameof(Alert), Name);
                        bor_color = Colour.InfoBorder.Get(ColorScheme, nameof(Alert), Name);
                        break;
                    case TType.Warn:
                        back = Colour.WarningBg.Get(ColorScheme, nameof(Alert), Name);
                        bor_color = Colour.WarningBorder.Get(ColorScheme, nameof(Alert), Name);
                        break;
                    case TType.Error:
                        back = Colour.ErrorBg.Get(ColorScheme, nameof(Alert), Name);
                        bor_color = Colour.ErrorBorder.Get(ColorScheme, nameof(Alert), Name);
                        break;
                    default:
                        back = Colour.SuccessBg.Get(ColorScheme, nameof(Alert), Name);
                        bor_color = Colour.SuccessBorder.Get(ColorScheme, nameof(Alert), Name);
                        break;
                }
                using (var path = rect.RoundPath(_radius))
                {
                    var sizeT = g.MeasureString(Config.NullText, Font);
                    g.Fill(back, path);
                    if (loop)
                    {
                        if (font_size == null && !hasText) font_size = g.MeasureText(Text, Font);
                        if (font_size.HasValue)
                        {
                            int icon_size = (int)(sizeT.Height * (iconratio ?? .86F)), gap = (int)(icon_size * (icongap ?? .4F));
                            var rect_icon = new Rectangle(gap, rect.Y + (rect.Height - icon_size) / 2, icon_size, icon_size);
                            PaintText(g, rect, rect_icon, font_size.Value, color, back, _radius);
                            g.ResetClip();
                            if (iconCustom == null) g.PaintIcons(icon, iconSvg, rect_icon, Colour.BgBase, nameof(Alert), ColorScheme, Name);
                            else g.Image(iconCustom, rect_icon);
                        }
                    }
                    else
                    {
                        if (!hasText)
                        {
                            var size = g.MeasureText(Text, Font);
                            font_size = size;
                        }
                        if (string.IsNullOrEmpty(TextTitle))
                        {
                            int icon_size = (int)(sizeT.Height * (iconratio ?? .86F)), gap = (int)(icon_size * (icongap ?? .4F));
                            var rect_icon = new Rectangle(rect.X + gap, rect.Y + (rect.Height - icon_size) / 2, icon_size, icon_size);
                            if (iconCustom == null) g.PaintIcons(icon, iconSvg, rect_icon, Colour.BgBase, nameof(Alert), ColorScheme, Name);
                            else g.Image(iconCustom, rect_icon);
                            var rect_txt = new Rectangle(rect_icon.X + rect_icon.Width + gap, rect.Y, rect.Width - (rect_icon.Width + gap * 3), rect.Height);
                            g.DrawText(Text, Font, textColor ?? color, rect_txt, sf);
                            PaintCloseIcon(g, rect_txt, .4F);
                        }
                        else
                        {
                            using (var font_title = Font.GetFont(1.14F))
                            {
                                int icon_size = (int)(sizeT.Height * (iconratio ?? 1.2F)), gap = (int)(icon_size * (icongap ?? .5F));

                                var rect_icon = new Rectangle(rect.X + gap, rect.Y + gap, icon_size, icon_size);
                                if (iconCustom == null) g.PaintIcons(icon, iconSvg, rect_icon, Colour.BgBase, nameof(Alert), ColorScheme, Name);
                                else g.Image(iconCustom, rect_icon);

                                using (var brush = new SolidBrush(textColor ?? color))
                                using (var brushTitle = new SolidBrush(textTitleColor ?? color))
                                {
                                    var rect_txt = new Rectangle(rect_icon.X + rect_icon.Width + icon_size / 2, rect_icon.Y, rect.Width - (rect_icon.Width + gap * 3), rect_icon.Height);
                                    g.DrawText(TextTitle, font_title, brushTitle, rect_txt, sf);

                                    var desc_y = rect_txt.Bottom + (int)(icon_size * .2F);
                                    var rect_txt_desc = new Rectangle(rect_txt.X, desc_y, rect_txt.Width, rect.Height - (desc_y + gap));
                                    g.DrawText(Text, Font, brush, rect_txt_desc, sEllipsis);
                                    PaintCloseIcon(g, rect_txt, .7F);
                                }
                            }
                        }
                    }
                    if (borWidth > 0) g.DrawBorder(bor_color, borWidth * Dpi, path);
                }
            }
            base.OnDraw(e);
        }

        #region 渲染帮助

        readonly FormatFlags sEllipsis = FormatFlags.Left | FormatFlags.Top | FormatFlags.EllipsisCharacter;
        FormatFlags sc = FormatFlags.Center | FormatFlags.NoWrap, sf = FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.NoWrapEllipsis;

        /// <summary>
        /// 渲染文字
        /// </summary>
        /// <param name="g">GDI</param>
        /// <param name="rect">区域</param>
        /// <param name="size">文字大小</param>
        /// <param name="fore">文字颜色</param>
        void PaintText(Canvas g, Rectangle rect, Size size)
        {
            using (var brush = new SolidBrush(textColor ?? ForeColor))
            using (var brushTitle = new SolidBrush(textTitleColor ?? ForeColor))
            {
                if (string.IsNullOrEmpty(TextTitle))
                {
                    bool c = rect.Width > size.Width;
                    if (loopState && c) g.DrawText(Text, Font, brush, rect, sf);
                    else
                    {
                        var rect_txt = new Rectangle(rect.X - val, rect.Y, size.Width, rect.Height);
                        g.DrawText(Text, Font, brush, rect_txt, sc);
                        if (LoopInfinite && c)
                        {
                            g.DrawText(Text, Font, brush, rect_txt, sc);
                            var maxw = rect.Width + rect_txt.Width / 2;
                            var rect_txt2 = new Rectangle(rect_txt.Right, rect_txt.Y, rect_txt.Width, rect_txt.Height);
                            while (rect_txt2.X < maxw)
                            {
                                g.DrawText(Text, Font, brush, rect_txt2, sc);
                                rect_txt2.X = rect_txt2.Right;
                            }
                        }
                    }
                }
                else
                {
                    var size_title = g.MeasureText(TextTitle, Font);
                    var rect_txt = new Rectangle(rect.X + size_title.Width - val, rect.Y, size.Width, rect.Height);
                    g.DrawText(Text, Font, brush, rect_txt, sc);
                    if (LoopInfinite && rect.Width > size.Width)
                    {
                        var maxw = rect.Width + rect_txt.Width / 2;
                        var rect_txt2 = new Rectangle(rect_txt.Right, rect_txt.Y, rect_txt.Width, rect_txt.Height);
                        while (rect_txt2.X < maxw)
                        {
                            g.DrawText(Text, Font, brush, rect_txt2, sc);
                            rect_txt2.X = rect_txt2.Right;
                        }
                    }

                    var rect_icon_l = new Rectangle(rect.X, rect.Y, (size.Height + size_title.Width) * 2, rect.Height);
                    using (var brush2 = new LinearGradientBrush(rect_icon_l, BackColor, Color.Transparent, 0F))
                    {
                        g.Fill(brush2, rect_icon_l);
                        g.Fill(brush2, rect_icon_l);
                    }
                    g.DrawText(TextTitle, Font, brushTitle, new Rectangle(rect.X, rect.Y, size_title.Width, rect.Height), sc);
                }
            }
        }

        /// <summary>
        /// 渲染文字（渐变遮罩）
        /// </summary>
        /// <param name="g">GDI</param>
        /// <param name="rect">区域</param>
        /// <param name="size">文字大小</param>
        /// <param name="fore">文字颜色</param>
        /// <param name="back">背景颜色</param>
        void PaintText(Canvas g, Rectangle rect, Rectangle rect_icon, Size size, Color fore, Color back, float radius)
        {
            using (var brushFore = new SolidBrush(textColor ?? fore))
            using (var brushTitle = new SolidBrush(textTitleColor ?? fore))
            {
                var rect_txt = new Rectangle(rect.X - val, rect.Y, size.Width, rect.Height);

                g.SetClip(new Rectangle(rect.X, rect_txt.Y + ((rect.Height - size.Height) / 2), rect.Width, size.Height));

                g.DrawText(Text, Font, brushFore, rect_txt, sc);
                if (LoopInfinite && rect.Width > size.Width)
                {
                    var maxw = rect.Width + rect_txt.Width / 2;
                    var rect_txt2 = new Rectangle(rect_txt.Right, rect_txt.Y, rect_txt.Width, rect_txt.Height);
                    while (rect_txt2.X < maxw)
                    {
                        g.DrawText(Text, Font, brushFore, rect_txt2, sc);
                        rect_txt2.X = rect_txt2.Right;
                    }
                }

                Rectangle rect_icon_l;
                if (string.IsNullOrEmpty(TextTitle))
                {
                    rect_icon_l = new Rectangle(rect.X, rect.Y, size.Height * 2, rect.Height);
                    using (var brush = new LinearGradientBrush(rect_icon_l, back, Color.Transparent, 0F))
                    {
                        rect_icon_l.Width -= 1;
                        g.Fill(brush, rect_icon_l);
                        g.Fill(brush, rect_icon_l);
                    }
                }
                else
                {
                    var size_title = g.MeasureText(TextTitle, Font);
                    rect_icon_l = new Rectangle(rect.X, rect.Y, (size.Height + size_title.Width) * 2, rect.Height);
                    using (var brush = new LinearGradientBrush(rect_icon_l, back, Color.Transparent, 0F))
                    {
                        g.Fill(brush, rect_icon_l);
                        g.Fill(brush, rect_icon_l);
                    }
                    g.DrawText(TextTitle, Font, brushTitle, new Rectangle(rect_icon.Right, rect.Y, size_title.Width, rect.Height), sc);
                }
                var rect_icon_r = new Rectangle(rect.Right - rect_icon_l.Width, rect_icon_l.Y, rect_icon_l.Width, rect_icon_l.Height);
                using (var brush = new LinearGradientBrush(rect_icon_r, Color.Transparent, back, 0F))
                {
                    rect_icon_r.X += 1;
                    rect_icon_r.Width -= 1;
                    g.Fill(brush, rect_icon_r);
                    g.Fill(brush, rect_icon_r);
                }
            }
        }

        void PaintCloseIcon(Canvas g, Rectangle rect, float ratio)
        {
            if (closeIcon)
            {
                int size = (int)(rect.Height * ratio);
                var rect_arrow = new Rectangle(rect.Right - size, rect.Y + (rect.Height - size) / 2, size, size);
                rect_close = rect_arrow;
                if (hover_close.Animation) g.Svg(SvgDb.IcoErrorGhost, rect_arrow, Helper.ToColor(hover_close.Value + Colour.TextQuaternary.Get(ColorScheme, nameof(Alert), Name).A, Colour.Text.Get(ColorScheme, nameof(Alert), Name)));
                else if (hover_close.Switch) g.Svg(SvgDb.IcoErrorGhost, rect_arrow, Colour.Text.Get(ColorScheme, nameof(Alert), Name));
                else g.Svg(SvgDb.IcoErrorGhost, rect_arrow, Colour.TextQuaternary.Get(ColorScheme, nameof(Alert), Name));
            }
        }

        #endregion

        public override Rectangle ReadRectangle => DisplayRectangle;

        public override GraphicsPath RenderRegion => DisplayRectangle.RoundPath(radius * Dpi);

        #endregion

        #region 事件

        protected override void OnMouseEnter(EventArgs e)
        {
            if (LoopPauseOnMouseEnter) task?.Dispose();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (LoopPauseOnMouseEnter && loop) StartTask();
            base.OnMouseLeave(e);
        }

        #endregion

        #region 自动大小

        /// <summary>
        /// 自动大小
        /// </summary>
        [Browsable(true)]
        [Description("自动大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public override bool AutoSize
        {
            get => base.AutoSize;
            set
            {
                if (base.AutoSize == value) return;
                base.AutoSize = value;
                if (value)
                {
                    if (autoSize == TAutoSize.None) autoSize = TAutoSize.Auto;
                }
                else autoSize = TAutoSize.None;
                BeforeAutoSize();
            }
        }

        TAutoSize autoSize = TAutoSize.None;
        /// <summary>
        /// 自动大小模式
        /// </summary>
        [Description("自动大小模式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TAutoSize.None)]
        public TAutoSize AutoSizeMode
        {
            get => autoSize;
            set
            {
                if (autoSize == value) return;
                autoSize = value;
                base.AutoSize = autoSize != TAutoSize.None;
                BeforeAutoSize();
            }
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            BeforeAutoSize();
            Invalidate();
            base.OnPaddingChanged(e);
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            switch (autoSize)
            {
                case TAutoSize.None: return base.GetPreferredSize(proposedSize);
                case TAutoSize.Width: return new Size(PSize.Width, base.GetPreferredSize(proposedSize).Height);
                case TAutoSize.Height: return new Size(base.GetPreferredSize(proposedSize).Width, PSize.Height);
                default: return PSize;
            }
        }

        /// <summary>
        /// 自动大小尺寸（Text / TextTitle + Icon + CloseIcon 一起参与计算）
        /// </summary>
        [Browsable(false)]
        public virtual Size PSize
        {
            get
            {
                int pr = borWidth > 0 ? (int)Math.Ceiling(borWidth / 2F * Dpi) : 0, pr2 = pr * 2;
                return this.GDI(g =>
                {
                    var txt = Text;
                    var sizeT = g.MeasureString(Config.NullText, Font);
                    int width, height;
                    if (icon == TType.None && !HasIcon)
                    {
                        #region 无图标

                        if (string.IsNullOrEmpty(TextTitle))
                        {
                            var size = g.MeasureText(txt, Font);
                            int icon_size = (int)(size.Height * .86F), gap = (int)(icon_size * .4F);
                            width = size.Width + gap * 2;
                            height = size.Height;
                        }
                        else
                        {
                            using (var font_title = Font.GetFont(1.14F))
                            {
                                var size_title = g.MeasureText(TextTitle, font_title);
                                var size = g.MeasureText(txt, Font);
                                int icon_size = (int)(size_title.Height * 1.2F), gap = (int)(icon_size * .5F);
                                width = Math.Max(size_title.Width, size.Width) + gap * 2;
                                height = gap + size_title.Height + (int)(icon_size * .33F) + size.Height + gap;
                            }
                        }

                        #endregion
                    }
                    else
                    {
                        #region 图标

                        int close = closeIcon ? (int)(sizeT.Height * .86F) : 0;
                        if (string.IsNullOrEmpty(TextTitle))
                        {
                            var size = g.MeasureText(txt, Font);
                            int icon_size = (int)(sizeT.Height * (iconratio ?? .86F)), gap = (int)(icon_size * (icongap ?? .4F));
                            width = icon_size + gap * 3 + size.Width + close;
                            height = Math.Max(icon_size, size.Height);
                        }
                        else
                        {
                            using (var font_title = Font.GetFont(1.14F))
                            {
                                var size_title = g.MeasureText(TextTitle, font_title);
                                var size = g.MeasureText(txt, Font);
                                int icon_size = (int)(sizeT.Height * (iconratio ?? 1.2F)), gap = (int)(icon_size * (icongap ?? .5F));
                                width = gap + icon_size + icon_size / 2 + Math.Max(size_title.Width, size.Width) + icon_size / 2 + gap + close;
                                height = gap + icon_size + (int)(icon_size * .2F) + size.Height + gap;
                            }
                        }

                        #endregion
                    }
                    return new Size(width + Padding.Horizontal + pr2, height + Padding.Vertical + pr2);
                });
            }
        }

        protected override void OnResize(EventArgs e)
        {
            BeforeAutoSize();
            base.OnResize(e);
        }

        bool BeforeAutoSize()
        {
            if (autoSize == TAutoSize.None) return true;
            if (InvokeRequired) return ITask.Invoke(this, BeforeAutoSize);
            return this.SetAutoSize(autoSize, PSize);
        }

        #endregion

        #region 语言变化

        public void HandleEvent(EventType id, object? tag)
        {
            switch (id)
            {
                case EventType.LANG:
                    ClearFont();
                    BeforeAutoSize();
                    break;
            }
        }

        #endregion
    }
}