// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;

namespace AntdUI
{
    /// <summary>
    /// Label 文本
    /// </summary>
    /// <remarks>显示一段文本。</remarks>
    [Description("Label 文本")]
    [ToolboxItem(true)]
    [DefaultProperty("Text")]
    public class Label : IControl, ShadowConfig, IEventListener, IAutoSizeControl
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

        string? colorExtend;
        /// <summary>
        /// 文字渐变色
        /// </summary>
        [Description("文字渐变色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? ColorExtend
        {
            get => colorExtend;
            set
            {
                if (colorExtend == value) return;
                colorExtend = value;
                Invalidate();
                OnPropertyChanged(nameof(ColorExtend));
            }
        }

        #region 文本

        string? text;
        /// <summary>
        /// 文本
        /// </summary>
        [Editor(typeof(System.ComponentModel.Design.MultilineStringEditor), typeof(UITypeEditor))]
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public override string? Text
        {
#pragma warning disable CS8764, CS8766
            get => this.GetLangI(LocalizationText, text);
#pragma warning restore CS8764, CS8766
            set
            {
                if (text == value) return;
                text = value;
                if (BeforeAutoSize()) Invalidate();
                OnTextChanged(EventArgs.Empty);
                OnPropertyChanged(nameof(Text));
            }
        }

        [Description("文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationText { get; set; }

        FormatFlags sf_wrap = FormatFlags.Center | FormatFlags.NoWrap, sf = FormatFlags.Left | FormatFlags.VerticalCenter;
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
                Invalidate();
                OnPropertyChanged(nameof(TextAlign));
            }
        }

        bool autoEllipsis = false;
        /// <summary>
        /// 文本超出自动处理
        /// </summary>
        [Description("文本超出自动处理"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool AutoEllipsis
        {
            get => autoEllipsis;
            set
            {
                if (autoEllipsis == value) return;
                autoEllipsis = value;
                if (value) sf |= FormatFlags.EllipsisCharacter;
                else sf &= ~FormatFlags.EllipsisCharacter;
                Invalidate();
                OnPropertyChanged(nameof(AutoEllipsis));
            }
        }

        bool textMultiLine = true;
        /// <summary>
        /// 是否多行
        /// </summary>
        [Description("是否多行"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool TextMultiLine
        {
            get => textMultiLine;
            set
            {
                if (textMultiLine == value) return;
                textMultiLine = value;
                if (value) sf &= ~FormatFlags.NoWrap;
                else sf |= FormatFlags.NoWrap;
                Invalidate();
                OnPropertyChanged(nameof(TextMultiLine));
            }
        }

        float iconratio = .7F;
        /// <summary>
        /// 图标比例
        /// </summary>
        [Description("图标比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(.7F)]
        public float IconRatio
        {
            get => iconratio;
            set
            {
                if (iconratio == value) return;
                iconratio = value;
                IOnSizeChanged();
                Invalidate();
                OnPropertyChanged(nameof(IconRatio));
            }
        }

        int iconGap = 0;
        /// <summary>
        /// 图标与文本间隔
        /// </summary>
        [Description("图标与文本间隔"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0)]
        public int IconGap
        {
            get => iconGap;
            set
            {
                if (iconGap == value) return;
                iconGap = value;
                IOnSizeChanged();
                Invalidate();
                OnPropertyChanged(nameof(IconGap));
            }
        }

        string? prefix;
        /// <summary>
        /// 前缀
        /// </summary>
        [Description("前缀"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Localizable(true)]
        public string? Prefix
        {
            get => this.GetLangI(LocalizationPrefix, prefix);
            set
            {
                if (prefix == value) return;
                prefix = value;
                IOnSizeChanged();
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(Prefix));
            }
        }

        [Description("前缀"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationPrefix { get; set; }

        Image? prefixIcon;
        /// <summary>
        /// 前缀图标
        /// </summary>
        [Description("前缀图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? PrefixIcon
        {
            get => prefixIcon;
            set
            {
                if (prefixIcon == value) return;
                prefixIcon = value;
                IOnSizeChanged();
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(PrefixIcon));
            }
        }

        string? prefixSvg;
        /// <summary>
        /// 前缀SVG
        /// </summary>
        [Description("前缀SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? PrefixSvg
        {
            get => prefixSvg;
            set
            {
                if (prefixSvg == value) return;
                prefixSvg = value;
                IOnSizeChanged();
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(PrefixSvg));
            }
        }

        /// <summary>
        /// 前缀颜色
        /// </summary>
        [Description("前缀颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? PrefixColor { get; set; }

        /// <summary>
        /// 前缀颜色枚举
        /// </summary>
        [Description("前缀颜色枚举"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Colour? PrefixColour { get; set; }

        /// <summary>
        /// 是否包含前缀
        /// </summary>
        public bool HasPrefix => prefixSvg != null || Prefix != null || prefixIcon != null;

        string? suffix;
        /// <summary>
        /// 后缀
        /// </summary>
        [Description("后缀"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Localizable(true)]
        public string? Suffix
        {
            get => this.GetLangI(LocalizationSuffix, suffix);
            set
            {
                if (suffix == value) return;
                suffix = value;
                IOnSizeChanged();
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(Suffix));
            }
        }

        [Description("后缀"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationSuffix { get; set; }

        Image? suffixIcon;
        /// <summary>
        /// 后缀图标
        /// </summary>
        [Description("后缀图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? SuffixIcon
        {
            get => suffixIcon;
            set
            {
                if (suffixIcon == value) return;
                suffixIcon = value;
                IOnSizeChanged();
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(SuffixIcon));
            }
        }

        string? suffixSvg;
        /// <summary>
        /// 后缀SVG
        /// </summary>
        [Description("后缀SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? SuffixSvg
        {
            get => suffixSvg;
            set
            {
                if (suffixSvg == value) return;
                suffixSvg = value;
                IOnSizeChanged();
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(SuffixSvg));
            }
        }

        /// <summary>
        /// 后缀颜色
        /// </summary>
        [Description("后缀颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? SuffixColor { get; set; }

        /// <summary>
        /// 后缀颜色枚举
        /// </summary>
        [Description("后缀颜色枚举"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Colour? SuffixColour { get; set; }

        /// <summary>
        /// 缀标完全展示
        /// </summary>
        [Description("缀标完全展示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool Highlight { get; set; } = true;

        /// <summary>
        /// 是否包含后缀
        /// </summary>
        public bool HasSuffix => suffixSvg != null || Suffix != null || suffixIcon != null;

        /// <summary>
        /// 超出文字显示 Tooltip
        /// </summary>
        [Description("超出文字显示 Tooltip"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool ShowTooltip { get; set; } = true;

        /// <summary>
        /// 超出文字提示配置
        /// </summary>
        [Browsable(false)]
        [Description("超出文字提示配置"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(null)]
        public TooltipConfig? TooltipConfig { get; set; }

        TRotate rotate = TRotate.None;
        /// <summary>
        /// 旋转
        /// </summary>
        [Description("旋转"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TRotate.None)]
        public TRotate Rotate
        {
            get => rotate;
            set
            {
                if (rotate == value) return;
                rotate = value;
                IOnSizeChanged();
                if (BeforeAutoSize()) Invalidate();
            }
        }

        #endregion

        #region 边框

        float borderWidth = 0F;
        /// <summary>
        /// 边框宽度
        /// </summary>
        [Description("边框宽度（需设置边框颜色）"), Category("边框"), DefaultValue(0F)]
        public float BorderWidth
        {
            get => borderWidth;
            set
            {
                if (borderWidth == value) return;
                borderWidth = value;
                Invalidate();
                OnPropertyChanged(nameof(BorderWidth));
            }
        }

        Color? borderColor;
        /// <summary>
        /// 边框颜色
        /// </summary>
        [Description("边框颜色"), Category("边框"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BorderColor
        {
            get => borderColor;
            set
            {
                if (borderColor == value) return;
                borderColor = value;
                if (borderWidth > 0) Invalidate();
                OnPropertyChanged(nameof(BorderColor));
            }
        }

        TAlignBorder borderAlign = TAlignBorder.ALL;
        /// <summary>
        /// 边框方向
        /// </summary>
        [Description("边框方向"), Category("边框"), DefaultValue(TAlignBorder.ALL)]
        public TAlignBorder BorderAlign
        {
            get => borderAlign;
            set
            {
                if (borderAlign == value) return;
                borderAlign = value;
                Invalidate();
                OnPropertyChanged(nameof(BorderAlign));
            }
        }

        int radius = 0;
        /// <summary>
        /// 圆角
        /// </summary>
        [Description("圆角"), Category("边框"), DefaultValue(0)]
        public int Radius
        {
            get => radius;
            set
            {
                if (radius == value) return;
                radius = value < 0 ? 0 : value;
                Invalidate();
                OnPropertyChanged(nameof(Radius));
            }
        }

        int? borderTextGap;
        /// <summary>
        /// 边框距文本区域距离
        /// </summary>
        [Description("边框距文本区域距离（null 按控件区域渲染）"), Category("边框"), DefaultValue(null)]
        public int? BorderTextGap
        {
            get => borderTextGap;
            set
            {
                if (borderTextGap == value) return;
                borderTextGap = value;
                Invalidate();
                OnPropertyChanged(nameof(BorderTextGap));
            }
        }

        #endregion

        #region 阴影

        int shadow = 0;
        /// <summary>
        /// 阴影大小
        /// </summary>
        [Description("阴影大小"), Category("阴影"), DefaultValue(0)]
        public int Shadow
        {
            get => shadow;
            set
            {
                if (shadow == value) return;
                shadow = value;
                Invalidate();
                OnPropertyChanged(nameof(Shadow));
            }
        }

        /// <summary>
        /// 阴影颜色
        /// </summary>
        [Description("阴影颜色"), Category("阴影"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ShadowColor { get; set; }

        float shadowOpacity = 0.3F;
        /// <summary>
        /// 阴影透明度
        /// </summary>
        [Description("阴影透明度"), Category("阴影"), DefaultValue(0.3F)]
        public float ShadowOpacity
        {
            get => shadowOpacity;
            set
            {
                if (shadowOpacity == value) return;
                if (value < 0) value = 0;
                else if (value > 1) value = 1;
                shadowOpacity = value;
                Invalidate();
                OnPropertyChanged(nameof(ShadowOpacity));
            }
        }

        int shadowOffsetX = 0;
        /// <summary>
        /// 阴影偏移X
        /// </summary>
        [Description("阴影偏移X"), Category("阴影"), DefaultValue(0)]
        public int ShadowOffsetX
        {
            get => shadowOffsetX;
            set
            {
                if (shadowOffsetX == value) return;
                shadowOffsetX = value;
                Invalidate();
                OnPropertyChanged(nameof(ShadowOffsetX));
            }
        }

        int shadowOffsetY = 0;
        /// <summary>
        /// 阴影偏移Y
        /// </summary>
        [Description("阴影偏移Y"), Category("阴影"), DefaultValue(0)]
        public int ShadowOffsetY
        {
            get => shadowOffsetY;
            set
            {
                if (shadowOffsetY == value) return;
                shadowOffsetY = value;
                Invalidate();
                OnPropertyChanged(nameof(ShadowOffsetY));
            }
        }

        #endregion

        #endregion

        #region 渲染

        protected override void OnDraw(DrawEventArgs e)
        {
            var g = e.Canvas;
            var rect_read = ReadRectangle;
            if (rect_read.Width == 0 || rect_read.Height == 0) return;
            if (rotate == TRotate.Clockwise_90)
            {
                using (var rotationMatrix = new Matrix())
                {
                    rotationMatrix.RotateAt(90, new PointF(Width / 2, Height / 2));
                    e.Graphics!.Transform = rotationMatrix;
                }
            }
            else if (rotate == TRotate.CounterClockwise_90)
            {
                using (var rotationMatrix = new Matrix())
                {
                    rotationMatrix.RotateAt(-90, new PointF(Width / 2, Height / 2));
                    e.Graphics!.Transform = rotationMatrix;
                }
            }

            Color _fore = Colour.DefaultColor.Get(ColorScheme, nameof(Label), Name);
            if (fore.HasValue) _fore = fore.Value;
            if (shadow > 0)
            {
                using (var bmp = new Bitmap(Width, Height))
                {
                    using (var g2 = Graphics.FromImage(bmp).HighLay(Dpi, true))
                    {
                        PaintText(g2, Text, ShadowColor ?? _fore, rect_read);
                    }
                    Helper.Blur(bmp, shadow);
                    g.Image(bmp, new Rectangle(shadowOffsetX, shadowOffsetY, bmp.Width, bmp.Height), shadowOpacity);
                }
            }
            PaintText(g, Text, _fore, rect_read);
            if (borderWidth > 0) PaintBorder(g, rect_read);
            base.OnDraw(e);
        }

        void PaintPrefix(Canvas g, Rectangle rect, Color color)
        {
            if (prefixIcon != null) g.Image(prefixIcon, rect);
            if (prefixSvg != null) g.Svg(prefixSvg, rect, PrefixColor.HandColor(PrefixColour, color));
        }

        void PaintSuffix(Canvas g, Rectangle rect, Color color)
        {
            if (suffixIcon != null) g.Image(suffixIcon, rect);
            if (suffixSvg != null) g.Svg(suffixSvg, rect, SuffixColor.HandColor(SuffixColour, color));
        }

        #region 渲染帮助

        bool ellipsis = false;
        void PaintText(Canvas g, string? text, Color color, Rectangle rect_read)
        {
            if (!string.IsNullOrEmpty(text))
            {
                Rectangle rec;
                var font_size = g.MeasureText(text, Font);
                bool has_prefixText = Prefix != null, has_suffixText = Suffix != null, has_prefix = prefixSvg != null || prefixIcon != null, has_suffix = suffixSvg != null || suffixIcon != null;
                if (has_prefixText || has_suffixText || has_prefix || has_suffix)
                {
                    switch (textAlign)
                    {
                        case ContentAlignment.TopLeft:
                        case ContentAlignment.MiddleLeft:
                        case ContentAlignment.BottomLeft:
                            rec = PaintTextLeft(g, color, rect_read, font_size, has_prefixText, has_suffixText, has_prefix, has_suffix);
                            break;
                        case ContentAlignment.TopRight:
                        case ContentAlignment.MiddleRight:
                        case ContentAlignment.BottomRight:
                            rec = PaintTextRight(g, color, rect_read, font_size, has_prefixText, has_suffixText, has_prefix, has_suffix);
                            break;
                        default:
                            rec = PaintTextCenter(g, color, rect_read, font_size, has_prefixText, has_suffixText, has_prefix, has_suffix);
                            break;
                    }
                }
                else rec = rect_read;

                switch (rotate)
                {
                    case TRotate.Clockwise_90:
                    case TRotate.CounterClockwise_90:
                        if (autoEllipsis)
                        {
                            bool wrap = sf.HasFlag(FormatFlags.NoWrap);
                            if (wrap) ellipsis = rec.Height < font_size.Width;
                            else if (rec.Height < font_size.Width)
                            {
                                var line = (int)Math.Ceiling(font_size.Width * 1F / rec.Height);
                                int height = font_size.Height * line;
                                ellipsis = rec.Width < height;
                            }
                            else ellipsis = false;
                        }
                        else ellipsis = false;
                        int off = (rec.Width - rec.Height) / 2, tmp = rec.Width, tmpx = rec.X;
                        rec.X = rec.Y + off;
                        rec.Width = rec.Height;
                        rec.Height = tmp;
                        rec.Y = tmpx - off;
                        break;
                    default:
                        if (autoEllipsis)
                        {
                            bool wrap = sf.HasFlag(FormatFlags.NoWrap);
                            if (wrap) ellipsis = rec.Width < font_size.Width;
                            else if (rec.Width < font_size.Width)
                            {
                                var line = (int)Math.Ceiling(font_size.Width * 1F / rec.Width);
                                int height = font_size.Height * line;
                                ellipsis = rec.Height < height;
                            }
                            else ellipsis = false;
                        }
                        else ellipsis = false;
                        break;
                }

                using (var brush = colorExtend.BrushEx(rec, color))
                {
                    g.DrawText(text, Font, brush, rec, sf);
                }
            }
        }

        Rectangle PaintTextLeft(Canvas g, Color color, Rectangle rect_read, Size font_size, bool has_prefixText, bool has_suffixText, bool has_prefix, bool has_suffix)
        {
            int gap = (int)(iconGap * Dpi);
            int text_width = font_size.Width;
            int xOffset = rect_read.X;

            if (Highlight)
            {
                // 处理前缀
                if (has_prefix)
                {
                    int icon_size = (int)(font_size.Height * iconratio);
                    var rect_l = RecFixAuto(xOffset, icon_size, rect_read, font_size);
                    PaintPrefix(g, rect_l, color);
                    xOffset += icon_size + gap;
                }
                else if (has_prefixText)
                {
                    var font_size_prefix = g.MeasureText(Prefix, Font, 0, sf_wrap);
                    var rect_l = RecFixAuto(xOffset, font_size_prefix.Width, rect_read, font_size);
                    g.DrawText(Prefix, Font, PrefixColor.HandColor(PrefixColour, color), rect_l, sf_wrap);
                    xOffset += font_size_prefix.Width + gap;
                }

                // 计算可用宽度
                int availableWidth = rect_read.Width;
                if (has_suffix || has_suffixText) availableWidth -= gap; // 为后缀留出间隙

                if (has_suffix) availableWidth -= (int)(font_size.Height * iconratio);
                else if (has_suffixText) availableWidth -= g.MeasureText(Suffix, Font, 0, sf_wrap).Width;

                if (text_width > availableWidth) text_width = availableWidth;

                Rectangle textRect = new Rectangle(xOffset, rect_read.Y, text_width, rect_read.Height);

                // 处理后缀
                if (has_suffix || has_suffixText)
                {
                    int suffixX = xOffset + text_width + gap;

                    if (has_suffix)
                    {
                        int icon_size = (int)(font_size.Height * iconratio);
                        var rect_r = RecFixAuto(suffixX, icon_size, rect_read, font_size);
                        PaintSuffix(g, rect_r, color);
                    }
                    else if (has_suffixText)
                    {
                        var font_size_suffix = g.MeasureText(Suffix, Font, 0, sf_wrap);
                        var rect_r = RecFixAuto(suffixX, font_size_suffix.Width, rect_read, font_size);
                        g.DrawText(Suffix, Font, SuffixColor.HandColor(SuffixColour, color), rect_r, sf_wrap);
                    }
                }

                return textRect;
            }
            else
            {
                // Highlight 为 false 时，文本左对齐，但仍需渲染前后缀
                if (text_width > rect_read.Width) text_width = rect_read.Width;

                Rectangle textRect = new Rectangle(xOffset, rect_read.Y, text_width, rect_read.Height);

                // 渲染前缀（位置在文本左侧）
                if (has_prefix)
                {
                    int icon_size = (int)(font_size.Height * iconratio);
                    Rectangle rect_l = RecFixAuto(xOffset - icon_size - gap, icon_size, rect_read, font_size);
                    PaintPrefix(g, rect_l, color);
                }
                else if (has_prefixText)
                {
                    var font_size_prefix = g.MeasureText(Prefix, Font, 0, sf_wrap);
                    Rectangle rect_l = RecFixAuto(xOffset - font_size_prefix.Width - gap, font_size_prefix.Width, rect_read, font_size);
                    g.DrawText(Prefix, Font, PrefixColor.HandColor(PrefixColour, color), rect_l, sf_wrap);
                }

                // 渲染后缀（位置在文本右侧）
                if (has_suffix)
                {
                    int icon_size = (int)(font_size.Height * iconratio);
                    Rectangle rect_r = RecFixAuto(xOffset + text_width + gap, icon_size, rect_read, font_size);
                    PaintSuffix(g, rect_r, color);
                }
                else if (has_suffixText)
                {
                    var font_size_suffix = g.MeasureText(Suffix, Font, 0, sf_wrap);
                    Rectangle rect_r = RecFixAuto(xOffset + text_width + gap, font_size_suffix.Width, rect_read, font_size);
                    g.DrawText(Suffix, Font, SuffixColor.HandColor(SuffixColour, color), rect_r, sf_wrap);
                }

                return textRect;
            }
        }
        Rectangle PaintTextRight(Canvas g, Color color, Rectangle rect_read, Size font_size, bool has_prefixText, bool has_suffixText, bool has_prefix, bool has_suffix)
        {
            int gap = (int)(iconGap * Dpi);
            int text_width = font_size.Width;
            int rightEdge = rect_read.Right;

            if (Highlight)
            {
                // 处理后缀
                if (has_suffix)
                {
                    int icon_size = (int)(font_size.Height * iconratio);
                    int suffixX = rightEdge - icon_size;
                    var rect_r = RecFixAuto(suffixX, icon_size, rect_read, font_size);
                    PaintSuffix(g, rect_r, color);
                    rightEdge -= icon_size + gap;
                }
                else if (has_suffixText)
                {
                    var suffix = Suffix;
                    var font_size_suffix = g.MeasureText(suffix, Font, 0, sf_wrap);
                    int suffixX = rightEdge - font_size_suffix.Width;
                    var rect_r = RecFixAuto(suffixX, font_size_suffix.Width, rect_read, font_size);
                    g.DrawText(suffix, Font, SuffixColor.HandColor(SuffixColour, color), rect_r, sf_wrap);
                    rightEdge -= font_size_suffix.Width + gap;
                }

                // 计算可用宽度
                int availableWidth = rightEdge - rect_read.X;
                if (has_prefix || has_prefixText) availableWidth -= gap; // 为前缀留出间隙

                if (has_prefix) availableWidth -= (int)(font_size.Height * iconratio);
                else if (has_prefixText) availableWidth -= g.MeasureText(Prefix, Font, 0, sf_wrap).Width;

                if (text_width > availableWidth) text_width = availableWidth;

                int textX = rightEdge - text_width;
                Rectangle textRect = new Rectangle(textX, rect_read.Y, text_width, rect_read.Height);

                // 处理前缀
                if (has_prefix || has_prefixText)
                {
                    int prefixX = textX - gap;

                    if (has_prefix)
                    {
                        int icon_size = (int)(font_size.Height * iconratio);
                        prefixX -= icon_size;
                        var rect_l = RecFixAuto(prefixX, icon_size, rect_read, font_size);
                        PaintPrefix(g, rect_l, color);
                    }
                    else if (has_prefixText)
                    {
                        var font_size_prefix = g.MeasureText(Prefix, Font, 0, sf_wrap);
                        prefixX -= font_size_prefix.Width;
                        var rect_l = RecFixAuto(prefixX, font_size_prefix.Width, rect_read, font_size);
                        g.DrawText(Prefix, Font, PrefixColor.HandColor(PrefixColour, color), rect_l, sf_wrap);
                    }
                }

                return textRect;
            }
            else
            {
                // Highlight 为 false 时，文本右对齐，但仍需渲染前后缀
                if (text_width > rect_read.Width) text_width = rect_read.Width;

                int textX = rect_read.Right - text_width;
                Rectangle textRect = new Rectangle(textX, rect_read.Y, text_width, rect_read.Height);

                // 渲染前缀（位置在文本左侧）
                if (has_prefix)
                {
                    int icon_size = (int)(font_size.Height * iconratio);
                    Rectangle rect_l = RecFixAuto(textX - icon_size - gap, icon_size, rect_read, font_size);
                    PaintPrefix(g, rect_l, color);
                }
                else if (has_prefixText)
                {
                    var font_size_prefix = g.MeasureText(Prefix, Font, 0, sf_wrap);
                    Rectangle rect_l = RecFixAuto(textX - font_size_prefix.Width - gap, font_size_prefix.Width, rect_read, font_size);
                    g.DrawText(Prefix, Font, PrefixColor.HandColor(PrefixColour, color), rect_l, sf_wrap);
                }

                // 渲染后缀（位置在文本右侧）
                if (has_suffix)
                {
                    int icon_size = (int)(font_size.Height * iconratio);
                    Rectangle rect_r = RecFixAuto(textX + text_width + gap, icon_size, rect_read, font_size);
                    PaintSuffix(g, rect_r, color);
                }
                else if (has_suffixText)
                {
                    var font_size_suffix = g.MeasureText(Suffix, Font, 0, sf_wrap);
                    Rectangle rect_r = RecFixAuto(textX + text_width + gap, font_size_suffix.Width, rect_read, font_size);
                    g.DrawText(Suffix, Font, SuffixColor.HandColor(SuffixColour, color), rect_r, sf_wrap);
                }

                return textRect;
            }
        }
        Rectangle PaintTextCenter(Canvas g, Color color, Rectangle rect_read, Size font_size, bool has_prefixText, bool has_suffixText, bool has_prefix, bool has_suffix)
        {
            int gap = (int)(iconGap * Dpi);
            int text_width = font_size.Width;

            if (Highlight)
            {
                // 计算前缀宽度
                int prefixWidth = 0;
                if (has_prefix) prefixWidth = (int)(font_size.Height * iconratio) + gap;
                else if (has_prefixText) prefixWidth = g.MeasureText(Prefix, Font, 0, sf_wrap).Width + gap;

                // 计算后缀宽度
                int suffixWidth = 0;
                if (has_suffix) suffixWidth = (int)(font_size.Height * iconratio) + gap;

                else if (has_suffixText) suffixWidth = g.MeasureText(Suffix, Font, 0, sf_wrap).Width + gap;

                // 计算总宽度
                int totalWidth = text_width + prefixWidth + suffixWidth;
                int cex = rect_read.X + (rect_read.Width - totalWidth) / 2;

                // 绘制前缀
                if (has_prefix)
                {
                    int icon_size = (int)(font_size.Height * iconratio);
                    Rectangle rect_l = RecFixAuto(cex, icon_size, rect_read, font_size);
                    PaintPrefix(g, rect_l, color);
                    cex += icon_size + gap;
                }
                else if (has_prefixText)
                {
                    var font_size_prefix = g.MeasureText(Prefix, Font, 0, sf_wrap);
                    Rectangle rect_l = RecFixAuto(cex, font_size_prefix.Width, rect_read, font_size);
                    g.DrawText(Prefix, Font, PrefixColor.HandColor(PrefixColour, color), rect_l, sf_wrap);
                    cex += font_size_prefix.Width + gap;
                }

                // 调整文本宽度以适应可用空间
                int availableWidth = rect_read.Width - prefixWidth - suffixWidth;
                if (text_width > availableWidth) text_width = availableWidth;

                Rectangle textRect = new Rectangle(cex, rect_read.Y, text_width, rect_read.Height);

                // 绘制后缀
                if (has_suffix)
                {
                    int icon_size = (int)(font_size.Height * iconratio);
                    int suffixX = cex + text_width + gap;
                    Rectangle rect_r = RecFixAuto(suffixX, icon_size, rect_read, font_size);
                    PaintSuffix(g, rect_r, color);
                }
                else if (has_suffixText)
                {
                    var font_size_suffix = g.MeasureText(Suffix, Font, 0, sf_wrap);
                    int suffixX = cex + text_width + gap;
                    Rectangle rect_r = RecFixAuto(suffixX, font_size_suffix.Width, rect_read, font_size);
                    g.DrawText(Suffix, Font, SuffixColor.HandColor(SuffixColour, color), rect_r, sf_wrap);
                }

                return textRect;
            }
            else
            {
                // Highlight 为 false 时，文本居中，但仍需渲染前后缀
                if (text_width > rect_read.Width) text_width = rect_read.Width;

                int cex = rect_read.X + (rect_read.Width - text_width) / 2;

                // 渲染前缀（位置相对于文本）
                if (has_prefix)
                {
                    int icon_size = (int)(font_size.Height * iconratio);
                    Rectangle rect_l = RecFixAuto(cex - icon_size - gap, icon_size, rect_read, font_size);
                    PaintPrefix(g, rect_l, color);
                }
                else if (has_prefixText)
                {
                    var font_size_prefix = g.MeasureText(Prefix, Font, 0, sf_wrap);
                    Rectangle rect_l = RecFixAuto(cex - font_size_prefix.Width - gap, font_size_prefix.Width, rect_read, font_size);
                    g.DrawText(Prefix, Font, PrefixColor.HandColor(PrefixColour, color), rect_l, sf_wrap);
                }

                // 渲染后缀（位置相对于文本）
                if (has_suffix)
                {
                    int icon_size = (int)(font_size.Height * iconratio);
                    Rectangle rect_r = RecFixAuto(cex + text_width + gap, icon_size, rect_read, font_size);
                    PaintSuffix(g, rect_r, color);
                }
                else if (has_suffixText)
                {
                    var font_size_suffix = g.MeasureText(Suffix, Font, 0, sf_wrap);
                    Rectangle rect_r = RecFixAuto(cex + text_width + gap, font_size_suffix.Width, rect_read, font_size);
                    g.DrawText(Suffix, Font, SuffixColor.HandColor(SuffixColour, color), rect_r, sf_wrap);
                }

                return new Rectangle(cex, rect_read.Y, text_width, rect_read.Height);
            }
        }

        Rectangle RecFixAuto(int x, int w, Rectangle rect_read, Size font_size)
        {
            switch (textAlign)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.TopRight:
                case ContentAlignment.TopCenter:
                    return RecFixT(x, w, rect_read, font_size);
                case ContentAlignment.BottomLeft:
                case ContentAlignment.BottomCenter:
                case ContentAlignment.BottomRight:
                    return RecFixB(x, w, rect_read, font_size);
                default: return RecFix(x, w, rect_read);
            }
        }
        Rectangle RecFix(int x, int w, Rectangle rect_read) => new Rectangle(x, rect_read.Y, w, rect_read.Height);
        Rectangle RecFixT(int x, int w, Rectangle rect_read, Size font_size) => new Rectangle(x, rect_read.Y, w, font_size.Height);
        Rectangle RecFixB(int x, int w, Rectangle rect_read, Size font_size) => new Rectangle(x, rect_read.Bottom - font_size.Height, w, font_size.Height);

        #endregion

        #region 边框渲染

        void PaintBorder(Canvas g, Rectangle rect_read)
        {
            int gap = borderTextGap.HasValue ? (int)Math.Round(borderTextGap.Value * Dpi) : 0;
            bool has_text = !string.IsNullOrEmpty(Text);
            Rectangle rect;
            if (has_text && (borderAlign == TAlignBorder.TopNoIcon || borderAlign == TAlignBorder.BottomNoIcon))
            {
                // 排除 Prefix+Suffix 的宽度
                var text_rect = ContentRect(g, rect_read, true);
                rect = new Rectangle(text_rect.X - gap, rect_read.Y, text_rect.Width + gap * 2, rect_read.Height);
            }
            else if (has_text && borderTextGap.HasValue)
            {
                // 依据文本实际区域渲染
                var content_rect = ContentRect(g, rect_read, false);
                rect = new Rectangle(content_rect.X - gap, content_rect.Y - gap, content_rect.Width + gap * 2, content_rect.Height + gap * 2);
            }
            else rect = rect_read;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            float width = borderWidth * Dpi, half = width / 2F;
            var rect_paint = new RectangleF(rect.X + half, rect.Y + half, rect.Width - width, rect.Height - width);
            if (rect_paint.Width <= 0F || rect_paint.Height <= 0F) return;

            using (var pen = new Pen(borderColor ?? Colour.BorderColor.Get(ColorScheme, nameof(Label), Name), width))
            using (var path = BorderPath(rect_paint, radius * Dpi))
            {
                pen.LineJoin = LineJoin.Round;
                g.DrawBorder(pen, path);
            }
        }

        /// <summary>
        /// 文本实际区域
        /// </summary>
        /// <param name="g">画布</param>
        /// <param name="rect_read">可用区域</param>
        /// <param name="textOnly">仅文本（排除 Prefix+Suffix）</param>
        Rectangle ContentRect(Canvas g, Rectangle rect_read, bool textOnly)
        {
            var font_size = g.MeasureText(Text ?? "", Font, textMultiLine ? rect_read.Width : 0);
            int text_width = Math.Min(font_size.Width, rect_read.Width), text_height = Math.Min(font_size.Height, rect_read.Height);

            int gap = (int)(iconGap * Dpi), prefix = 0, suffix = 0;
            if (prefixSvg != null || prefixIcon != null) prefix = (int)(font_size.Height * iconratio) + gap;
            else if (Prefix != null) prefix = g.MeasureText(Prefix, Font, 0, sf_wrap).Width + gap;
            if (suffixSvg != null || suffixIcon != null) suffix = (int)(font_size.Height * iconratio) + gap;
            else if (Suffix != null) suffix = g.MeasureText(Suffix, Font, 0, sf_wrap).Width + gap;

            int total = Math.Min(text_width + prefix + suffix, rect_read.Width), x;
            switch (textAlign)
            {
                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    x = rect_read.Right - total;
                    break;
                case ContentAlignment.TopCenter:
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.BottomCenter:
                    x = rect_read.X + (rect_read.Width - total) / 2;
                    break;
                default:
                    x = rect_read.X;
                    break;
            }
            int y;
            switch (textAlign)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.TopCenter:
                case ContentAlignment.TopRight:
                    y = rect_read.Y;
                    break;
                case ContentAlignment.BottomLeft:
                case ContentAlignment.BottomCenter:
                case ContentAlignment.BottomRight:
                    y = rect_read.Bottom - text_height;
                    break;
                default:
                    y = rect_read.Y + (rect_read.Height - text_height) / 2;
                    break;
            }
            if (textOnly) return new Rectangle(x + prefix, y, text_width, text_height);
            return new Rectangle(x, y, total, text_height);
        }

        GraphicsPath BorderPath(RectangleF rect, float r)
        {
            float x = rect.X, y = rect.Y, right = rect.Right, bottom = rect.Bottom, d = r * 2F;
            if (r > 0F)
            {
                float max = Math.Min(rect.Width / 2F, rect.Height / 2F);
                if (r > max)
                {
                    r = max;
                    d = r * 2F;
                }
            }
            switch (borderAlign)
            {
                case TAlignBorder.Top:
                case TAlignBorder.TopNoIcon:
                    {
                        var path = new GraphicsPath();
                        if (r <= 0F) path.AddLine(x, y, right, y);
                        else
                        {
                            path.AddArc(x, y, d, d, 180, 90);
                            path.AddLine(x + r, y, right - r, y);
                            path.AddArc(right - d, y, d, d, 270, 90);
                        }
                        return path;
                    }
                case TAlignBorder.Right:
                    {
                        var path = new GraphicsPath();
                        if (r <= 0F) path.AddLine(right, y, right, bottom);
                        else
                        {
                            path.AddArc(right - d, y, d, d, 270, 90);
                            path.AddLine(right, y + r, right, bottom - r);
                            path.AddArc(right - d, bottom - d, d, d, 0, 90);
                        }
                        return path;
                    }
                case TAlignBorder.Bottom:
                case TAlignBorder.BottomNoIcon:
                    {
                        var path = new GraphicsPath();
                        if (r <= 0F) path.AddLine(x, bottom, right, bottom);
                        else
                        {
                            path.AddArc(x, bottom - d, d, d, 180, -90);
                            path.AddLine(x + r, bottom, right - r, bottom);
                            path.AddArc(right - d, bottom - d, d, d, 90, -90);
                        }
                        return path;
                    }
                case TAlignBorder.Left:
                    {
                        var path = new GraphicsPath();
                        if (r <= 0F) path.AddLine(x, y, x, bottom);
                        else
                        {
                            path.AddArc(x, y, d, d, 270, -90);
                            path.AddLine(x, y + r, x, bottom - r);
                            path.AddArc(x, bottom - d, d, d, 180, -90);
                        }
                        return path;
                    }
                default:
                    return rect.RoundPath(r);
            }
        }

        #endregion

        TooltipForm? tooltipForm;
        protected override void OnMouseHover(EventArgs e)
        {
            tooltipForm?.Close();
            tooltipForm = null;
            if (ellipsis && ShowTooltip && Text != null)
            {
                if (tooltipForm == null)
                {
                    tooltipForm = new TooltipForm(this, Text, TooltipConfig ?? new TooltipConfig
                    {
                        Font = Font,
                        ArrowAlign = TAlign.Top,
                    });
                    tooltipForm.Show(this);
                }
            }
            base.OnMouseHover(e);
        }

        public override Rectangle ReadRectangle => ClientRectangle.PaddingRect(Padding);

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

        /// <summary>
        /// 自动大小填充边距（仅 MiddleCenter）
        /// </summary>
        [Description("自动大小填充边距（仅 MiddleCenter）"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool AutoSizePadding { get; set; }

        protected override void OnFontChanged(EventArgs e)
        {
            BeforeAutoSize();
            base.OnFontChanged(e);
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

        public virtual Size PSize
        {
            get
            {
                bool has_prefixText = Prefix != null, has_suffixText = Suffix != null, has_prefix = prefixSvg != null || prefixIcon != null, has_suffix = suffixSvg != null || suffixIcon != null;
                return this.GDI(g =>
                {
                    var font_size = g.MeasureText(Text ?? Config.NullText, Font, textMultiLine && autoSize == TAutoSize.Height ? Width : 0);
                    if (string.IsNullOrWhiteSpace(Text)) font_size.Width = 0;
                    if (has_prefixText || has_suffixText || has_prefix || has_suffix)
                    {
                        float add = 0;
                        if (has_prefix) add += (int)(font_size.Height * iconratio);
                        else if (has_prefixText)
                        {
                            var font_size_prefix = g.MeasureText(Prefix, Font).Width;
                            add += font_size_prefix;
                        }
                        if (has_suffix) add += (int)(font_size.Height * iconratio);
                        else if (has_suffixText)
                        {
                            var font_size_suffix = g.MeasureText(Suffix, Font).Width;
                            add += font_size_suffix;
                        }
                        if (AutoSizePadding && textAlign == ContentAlignment.MiddleCenter) font_size = font_size.SizeEm(Font);
                        var tmp = font_size.SizeEm(Font).DeflateSize(Padding);
                        return new Size((int)Math.Ceiling(tmp.Width + add), tmp.Height);
                    }
                    else if (AutoSizePadding && textAlign == ContentAlignment.MiddleCenter) return font_size.SizeEm(Font).DeflateSize(Padding);
                    else return font_size.DeflateSize(Padding);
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

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.AddListener();
        }

        public void HandleEvent(EventType id, object? tag)
        {
            switch (id)
            {
                case EventType.LANG:
                    BeforeAutoSize();
                    break;
            }
        }

        #endregion
    }
}