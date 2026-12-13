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
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// HyperlinkLabel 超链接文本
    /// </summary>
    /// <remarks>超链接文本 <a></remarks>
    [Description("HyperlinkLabel 超链接文本")]
    [ToolboxItem(true)]
    [DefaultProperty("Text")]
    [DefaultEvent("LinkClicked")]
    [Designer(typeof(IControlDesigner))]
    public class HyperlinkLabel : IControl, IAutoSizeControl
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
                ParseText();
                if (BeforeAutoSize()) Invalidate();
                OnTextChanged(EventArgs.Empty);
                OnPropertyChanged(nameof(Text));
            }
        }

        [Description("文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationText { get; set; }

        #endregion

        #region 文本对齐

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
                Invalidate();
                OnPropertyChanged(nameof(TextAlign));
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
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(TextMultiLine));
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

        LinkAppearance? normalStyle;
        /// <summary>
        /// 常规状态下链接的样式
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Description("常规状态下链接的样式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public LinkAppearance? NormalStyle
        {
            get
            {
                normalStyle ??= new LinkAppearance();
                return normalStyle;
            }
            set
            {
                if (normalStyle == value) return;
                normalStyle = value;
                Invalidate();
                OnPropertyChanged(nameof(NormalStyle));
            }
        }

        private bool ShouldSerializeNormalStyle() => normalStyle != null && !normalStyle.IsDefault();

        private void ResetNormalStyle() => normalStyle = null;

        LinkAppearance? hoverStyle;
        /// <summary>
        /// 鼠标悬停时链接的样式
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Description("鼠标悬停时链接的样式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public LinkAppearance? HoverStyle
        {
            get
            {
                hoverStyle ??= new LinkAppearance();
                return hoverStyle;
            }
            set
            {
                if (hoverStyle == value) return;
                hoverStyle = value;
                Invalidate();
                OnPropertyChanged(nameof(HoverStyle));
            }
        }

        private bool ShouldSerializeHoverStyle() => hoverStyle != null && !hoverStyle.IsDefault();

        private void ResetHoverStyle() => hoverStyle = null;

        Padding _linkPadding = new(2, 0, 2, 0);
        /// <summary>
        /// 链接与周围字符之间的距离
        /// </summary>
        [Description("链接与周围字符之间的距离"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Padding), "2, 0, 2, 0")]
        public Padding LinkPadding
        {
            get => _linkPadding;
            set
            {
                _linkPadding = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 自动调用默认浏览器打开超链接
        /// </summary>
        [Description("自动调用默认浏览器打开超链接"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(typeof(bool), "False")]
        public bool LinkAutoNavigation { get; set; }

        #endregion

        #region 渲染

        static readonly FormatFlags TextFlags = FormatFlags.Center | FormatFlags.NoWrap;

        protected override void OnDraw(DrawEventArgs e)
        {
            base.OnDraw(e);

            if (_linkParts.Length == 0)
            {
                _renderSegments = new LayoutSegment[0];
                return;
            }

            var g = e.Canvas;
            var rect = ReadRectangle;

            Color _fore = fore ?? Style.Get(Colour.Text, nameof(HyperlinkLabel), Name);
            var linkPadding = Helper.SetPadding(Dpi, _linkPadding);

            var lines = BuildLayoutLines(g, rect.Width, linkPadding, textMultiLine);
            ArrangeLayoutLines(lines, rect);

            if (shadow > 0 && Width > 0 && Height > 0)
            {
                using (var bmp = new Bitmap(Width, Height))
                {
                    using (var g2 = Graphics.FromImage(bmp).HighLay(Dpi, true))
                    {
                        PaintText(g2, ShadowColor ?? _fore, lines, linkPadding);
                    }
                    Helper.Blur(bmp, shadow);
                    g.Image(bmp, new Rectangle(shadowOffsetX, shadowOffsetY, bmp.Width, bmp.Height), shadowOpacity);
                }
            }
            PaintText(g, _fore, lines, linkPadding);
        }

        void PaintText(Canvas g, Color color, List<LayoutLine> lines, Padding linkPadding)
        {
            foreach (var line in lines)
            {
                foreach (var seg in line.Segments)
                {
                    var part = seg.Part;
                    if (part.Href == null) g.DrawText(seg.Text, Font, color, seg.Bounds, TextFlags);
                    else
                    {
                        if (part.Hover)
                        {
                            if (hoverStyle == null)
                            {
                                var colorlink = Style.Get(Colour.PrimaryActive, nameof(HyperlinkLabel), Name);
                                g.DrawText(seg.Text, Font, colorlink, seg.Bounds, TextFlags);
                                PaintText(g, 1, colorlink, seg.Bounds, linkPadding);
                            }
                            else
                            {
                                var colorlink = hoverStyle.LinkColor ?? Style.Get(Colour.PrimaryActive, nameof(HyperlinkLabel), Name);
                                using (var font = new Font(Font, hoverStyle.LinkStyle & ~FontStyle.Underline))
                                {
                                    g.DrawText(seg.Text, font, colorlink, seg.Bounds, TextFlags);
                                }
                                PaintText(g, hoverStyle.UnderlineThickness, hoverStyle.UnderlineColor ?? colorlink, seg.Bounds, linkPadding);
                            }
                        }
                        else
                        {
                            if (normalStyle == null)
                            {
                                var colorlink = Style.Get(Colour.Primary, nameof(HyperlinkLabel), Name);
                                g.DrawText(seg.Text, Font, colorlink, seg.Bounds, TextFlags);
                                PaintText(g, 1, colorlink, seg.Bounds, linkPadding);
                            }
                            else
                            {
                                var colorlink = normalStyle.LinkColor ?? Style.Get(Colour.Primary, nameof(HyperlinkLabel), Name);
                                using (var font = new Font(Font, normalStyle.LinkStyle & ~FontStyle.Underline))
                                {
                                    g.DrawText(seg.Text, font, colorlink, seg.Bounds, TextFlags);
                                }
                                PaintText(g, normalStyle.UnderlineThickness, normalStyle.UnderlineColor ?? colorlink, seg.Bounds, linkPadding);
                            }
                        }
                    }
                }
            }
        }
        void PaintText(Canvas g, int underlineThickness, Color color, Rectangle rect, Padding linkPadding)
        {
            if (underlineThickness > 0)
            {
                using var pen = new Pen(color, underlineThickness * Dpi);
                int y = rect.Bottom;
                g.DrawLine(pen, rect.Left + linkPadding.Left, y, rect.Right - linkPadding.Right, y);
            }
        }

        List<LayoutLine> BuildLayoutLines(Canvas g, int maxWidth, Padding linkPadding, bool wrap)
        {
            var lines = new List<LayoutLine>();
            if (_linkParts.Length == 0) return lines;

            bool bold = HasBoldFont();
            int defaultLineHeight = Math.Max(1, g.MeasureText(Config.NullText, Font).DeflateSize(linkPadding).Height);
            var currentLine = new LayoutLine();
            bool pendingEmptyLine = false;

            foreach (var part in _linkParts)
            {
                Font? customFont = CreateMeasureFont(part, bold);
                var measureFont = customFont ?? Font;
                try
                {
                    var subLines = SplitExplicitLines(part.Text);
                    for (int s = 0; s < subLines.Count; s++)
                    {
                        if (s > 0)
                        {
                            if (currentLine.Height <= 0) currentLine.Height = defaultLineHeight;
                            lines.Add(currentLine);
                            currentLine = new LayoutLine();
                            pendingEmptyLine = true;
                        }

                        string sub = subLines[s];
                        if (sub.Length == 0) continue;

                        var fullSize = MeasureSegment(g, sub, measureFont, linkPadding);
                        if (!wrap || maxWidth <= 0 || currentLine.Width + fullSize.Width <= maxWidth)
                        {
                            currentLine.Add(new LayoutSegment(part, sub, fullSize.Width, fullSize.Height));
                            pendingEmptyLine = false;
                            continue;
                        }

                        var tokens = TokenizeLine(sub);
                        int tokenIndex = 0;
                        bool softWrapped = false;

                        while (tokenIndex < tokens.Count)
                        {
                            // 软换行行首跳过空白字符
                            if (softWrapped && currentLine.Segments.Count == 0 && tokens[tokenIndex].IsSpace)
                            {
                                tokenIndex++;
                                continue;
                            }

                            int availWidth = maxWidth - currentLine.Width;
                            if (availWidth <= 0)
                            {
                                if (currentLine.Height <= 0) currentLine.Height = defaultLineHeight;
                                lines.Add(currentLine);
                                currentLine = new LayoutLine();
                                pendingEmptyLine = false;
                                softWrapped = true;
                                continue;
                            }

                            int fitEnd = FindFittingTokenEnd(g, sub, tokens, tokenIndex, measureFont, linkPadding, availWidth, out Size fitSize);
                            if (fitEnd > tokenIndex)
                            {
                                int nextIndex = fitEnd;
                                // 软换行行尾若以空白结束且后续仍有内容，去除尾部空白以保证居中/右对齐准确
                                if (nextIndex < tokens.Count && tokens[fitEnd - 1].IsSpace)
                                {
                                    int trimmedEnd = fitEnd;
                                    while (trimmedEnd > tokenIndex && tokens[trimmedEnd - 1].IsSpace) trimmedEnd--;
                                    if (trimmedEnd > tokenIndex)
                                    {
                                        int trimStart = tokens[tokenIndex].Start;
                                        int trimLen = tokens[trimmedEnd - 1].End - trimStart;
                                        string trimText = sub.Substring(trimStart, trimLen);
                                        var trimSize = MeasureSegment(g, trimText, measureFont, linkPadding);
                                        currentLine.Add(new LayoutSegment(part, trimText, trimSize.Width, trimSize.Height));
                                        pendingEmptyLine = false;
                                    }
                                }
                                else
                                {
                                    int sliceStart = tokens[tokenIndex].Start;
                                    int sliceLen = tokens[fitEnd - 1].End - sliceStart;
                                    string sliceText = sub.Substring(sliceStart, sliceLen);
                                    currentLine.Add(new LayoutSegment(part, sliceText, fitSize.Width, fitSize.Height));
                                    pendingEmptyLine = false;
                                }

                                tokenIndex = nextIndex;
                                if (tokenIndex < tokens.Count)
                                {
                                    if (currentLine.Height <= 0) currentLine.Height = defaultLineHeight;
                                    lines.Add(currentLine);
                                    currentLine = new LayoutLine();
                                    pendingEmptyLine = false;
                                    softWrapped = true;
                                }
                            }
                            else
                            {
                                // 当前行放不下该 token：若当前行已有内容则先换行再试
                                if (currentLine.Segments.Count > 0)
                                {
                                    if (currentLine.Height <= 0) currentLine.Height = defaultLineHeight;
                                    lines.Add(currentLine);
                                    currentLine = new LayoutLine();
                                    pendingEmptyLine = false;
                                    softWrapped = true;
                                    continue;
                                }

                                // 单个超长 token（如长 URL / 英文长词）超过整行宽度，按字素簇拆分
                                var token = tokens[tokenIndex];
                                string tokenText = sub.Substring(token.Start, token.Length);
                                WrapOverlongToken(g, part, tokenText, measureFont, linkPadding, maxWidth, defaultLineHeight, lines, ref currentLine);
                                pendingEmptyLine = false;
                                tokenIndex++;
                                softWrapped = true;
                            }
                        }
                    }
                }
                finally
                {
                    customFont?.Dispose();
                }
            }

            if (currentLine.Segments.Count > 0 || pendingEmptyLine)
            {
                if (currentLine.Height <= 0) currentLine.Height = defaultLineHeight;
                lines.Add(currentLine);
            }

            return lines;
        }

        void ArrangeLayoutLines(List<LayoutLine> lines, Rectangle rect)
        {
            foreach (var part in _linkParts)
            {
                part.Bounds = Rectangle.Empty;
                part.Width = 0;
                part.Height = 0;
            }

            if (lines.Count == 0)
            {
                _renderSegments = new LayoutSegment[0];
                return;
            }

            int totalHeight = 0;
            foreach (var line in lines) totalHeight += line.Height;

            int startY;
            switch (textAlign)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.TopCenter:
                case ContentAlignment.TopRight:
                    startY = rect.Y;
                    break;
                case ContentAlignment.BottomLeft:
                case ContentAlignment.BottomCenter:
                case ContentAlignment.BottomRight:
                    startY = rect.Bottom - totalHeight;
                    break;
                default:
                    startY = rect.Y + (rect.Height - totalHeight) / 2;
                    break;
            }

            var renderSegments = new List<LayoutSegment>();
            int usey = startY;
            foreach (var line in lines)
            {
                int usex;
                switch (textAlign)
                {
                    case ContentAlignment.TopCenter:
                    case ContentAlignment.MiddleCenter:
                    case ContentAlignment.BottomCenter:
                        usex = rect.X + (rect.Width - line.Width) / 2;
                        break;
                    case ContentAlignment.TopRight:
                    case ContentAlignment.MiddleRight:
                    case ContentAlignment.BottomRight:
                        usex = rect.Right - line.Width;
                        break;
                    default:
                        usex = rect.X;
                        break;
                }

                foreach (var seg in line.Segments)
                {
                    int segY = usey + (line.Height - seg.Height) / 2;
                    seg.Bounds = new Rectangle(usex, segY, seg.Width, seg.Height);
                    usex += seg.Width;
                    renderSegments.Add(seg);

                    if (seg.Part.Bounds.IsEmpty) seg.Part.Bounds = seg.Bounds;
                    else seg.Part.Bounds = Rectangle.Union(seg.Part.Bounds, seg.Bounds);
                    seg.Part.Width = seg.Part.Bounds.Width;
                    seg.Part.Height = seg.Part.Bounds.Height;
                }

                usey += line.Height;
            }

            _renderSegments = renderSegments.ToArray();
        }

        static Size CalculateLayoutSize(List<LayoutLine> lines)
        {
            int maxWidth = 0, totalHeight = 0;
            foreach (var line in lines)
            {
                if (line.Width > maxWidth) maxWidth = line.Width;
                totalHeight += line.Height;
            }
            return new Size(maxWidth, totalHeight);
        }

        Font? CreateMeasureFont(LinkPart part, bool bold)
        {
            if (part.Href == null) return null;
            var appearance = part.Hover ? hoverStyle : normalStyle;
            if (appearance == null) return null;
            var style = appearance.LinkStyle & ~FontStyle.Underline;
            if (bold) style |= FontStyle.Bold;
            return new Font(Font, style);
        }

        static Size MeasureSegment(Canvas g, string text, Font font, Padding linkPadding) => g.MeasureText(text, font).DeflateSize(linkPadding);

        static List<string> SplitExplicitLines(string text)
        {
            var result = new List<string>();
            int start = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '\r')
                {
                    result.Add(text.Substring(start, i - start));
                    if (i + 1 < text.Length && text[i + 1] == '\n') i++;
                    start = i + 1;
                }
                else if (c == '\n')
                {
                    result.Add(text.Substring(start, i - start));
                    start = i + 1;
                }
            }
            result.Add(text.Substring(start));
            return result;
        }

        static List<TextToken> TokenizeLine(string text)
        {
            var tokens = new List<TextToken>();
            int curStart = -1, curLen = 0, curKind = 0; // 0=none, 1=space, 2=word
            GraphemeSplitter.Each(text, (str, start, len, type) =>
            {
                char c = str[start];
                if (len == 1 && (c == ' ' || c == '\t'))
                {
                    if (curKind == 1) curLen += len;
                    else
                    {
                        if (curKind != 0) tokens.Add(new TextToken(curStart, curLen, curKind == 1));
                        curStart = start;
                        curLen = len;
                        curKind = 1;
                    }
                }
                else if (len > 1 || IsBreakChar(c))
                {
                    if (curKind != 0)
                    {
                        tokens.Add(new TextToken(curStart, curLen, curKind == 1));
                        curKind = 0;
                    }
                    tokens.Add(new TextToken(start, len, false));
                }
                else
                {
                    if (curKind == 2) curLen += len;
                    else
                    {
                        if (curKind != 0) tokens.Add(new TextToken(curStart, curLen, curKind == 1));
                        curStart = start;
                        curLen = len;
                        curKind = 2;
                    }
                }
            });
            if (curKind != 0) tokens.Add(new TextToken(curStart, curLen, curKind == 1));
            return tokens;
        }

        static bool IsBreakChar(char c) => c >= 0x2E80 && !char.IsSurrogate(c);

        static int FindFittingTokenEnd(Canvas g, string text, List<TextToken> tokens, int startIndex, Font font, Padding linkPadding, int maxWidth, out Size bestSize)
        {
            bestSize = Size.Empty;
            int low = startIndex + 1, high = tokens.Count, best = startIndex;
            int sliceStart = tokens[startIndex].Start;

            while (low <= high)
            {
                int mid = low + (high - low) / 2;
                int sliceLen = tokens[mid - 1].End - sliceStart;
                var size = MeasureSegment(g, text.Substring(sliceStart, sliceLen), font, linkPadding);
                if (size.Width <= maxWidth)
                {
                    best = mid;
                    bestSize = size;
                    low = mid + 1;
                }
                else high = mid - 1;
            }
            return best;
        }

        static void WrapOverlongToken(Canvas g, LinkPart part, string tokenText, Font font, Padding linkPadding, int maxWidth, int defaultLineHeight, List<LayoutLine> lines, ref LayoutLine currentLine)
        {
            var graphemes = new List<TextToken>();
            GraphemeSplitter.Each(tokenText, (str, start, len, type) =>
            {
                graphemes.Add(new TextToken(start, len, false));
            });

            int idx = 0;
            while (idx < graphemes.Count)
            {
                int availWidth = Math.Max(0, maxWidth - currentLine.Width);
                int fitEnd = FindFittingTokenEnd(g, tokenText, graphemes, idx, font, linkPadding, availWidth, out Size fitSize);
                if (fitEnd <= idx)
                {
                    // 至少放入一个字素簇，避免极窄宽度下死循环
                    fitEnd = idx + 1;
                    var single = graphemes[idx];
                    fitSize = MeasureSegment(g, tokenText.Substring(single.Start, single.Length), font, linkPadding);
                }

                int sliceStart = graphemes[idx].Start;
                int sliceLen = graphemes[fitEnd - 1].End - sliceStart;
                currentLine.Add(new LayoutSegment(part, tokenText.Substring(sliceStart, sliceLen), fitSize.Width, fitSize.Height));
                idx = fitEnd;

                if (idx < graphemes.Count)
                {
                    if (currentLine.Height <= 0) currentLine.Height = defaultLineHeight;
                    lines.Add(currentLine);
                    currentLine = new LayoutLine();
                }
            }
        }

        bool HasBoldFont()
        {
            if (hoverStyle != null)
            {
                if (hoverStyle.LinkStyle.HasFlag(FontStyle.Bold)) return true;
            }
            if (normalStyle != null)
            {
                if (normalStyle.LinkStyle.HasFlag(FontStyle.Bold)) return true;
            }
            return false;
        }

        public override Rectangle ReadRectangle => ClientRectangle.PaddingRect(Padding);

        #endregion

        #region 事件

        public event LinkClickedEventHandler? LinkClicked;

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
                return this.GDI(g =>
                {
                    var font_size = g.MeasureString(Config.NullText, Font);
                    var linkPadding = Helper.SetPadding(Dpi, _linkPadding);
                    if (string.IsNullOrWhiteSpace(Text)) return new Size(font_size.Height, font_size.Height).DeflateSize(Padding);
                    bool wrap = textMultiLine && autoSize == TAutoSize.Height;
                    int maxWidth = wrap ? Math.Max(0, Width - Padding.Horizontal) : 0;
                    var lines = BuildLayoutLines(g, maxWidth, linkPadding, wrap);
                    return CalculateLayoutSize(lines).DeflateSize(Padding);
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

        #region 私有方法

        LinkPart[] _linkParts = new LinkPart[0];
        LayoutSegment[] _renderSegments = new LayoutSegment[0];
        private void ParseText()
        {
            _renderSegments = new LayoutSegment[0];
            var src = Text;
            if (string.IsNullOrEmpty(src))
            {
                _linkParts = new LinkPart[0];
                return;
            }
            var linkParts = new List<LinkPart>();
            string pattern = @"<a\s+[^>]*href=[""']?([^""'\s>]+)[""']?[^>]*>([^<]+)</a>";

            var matches = Regex.Matches(src, pattern);
            int lastIndex = 0;

            foreach (Match match in matches)
            {
                // 添加普通文本
                if (match.Index > lastIndex)
                {
                    string plainText = src!.Substring(lastIndex, match.Index - lastIndex);
                    linkParts.Add(new LinkPart(plainText, null));
                }

                // 添加链接
                string href = match.Groups[1].Value, linkText = match.Groups[2].Value;
                linkParts.Add(new LinkPart(linkText, href));

                lastIndex = match.Index + match.Length;
            }

            // 添加尾部普通文本
            if (lastIndex < src!.Length)
            {
                string plainText = src.Substring(lastIndex);
                linkParts.Add(new LinkPart(plainText, null));
            }
            _linkParts = linkParts.ToArray();
        }

        #endregion

        #region 事件重写

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ParseText();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            LinkPart? hoveredPart = null;
            foreach (var seg in _renderSegments)
            {
                if (seg.Part.Href != null && seg.Bounds.Contains(e.X, e.Y))
                {
                    hoveredPart = seg.Part;
                    break;
                }
            }
            int count = 0;
            foreach (var part in _linkParts)
            {
                if (part.Href == null) continue;
                bool hover = ReferenceEquals(part, hoveredPart);
                if (part.Hover != hover)
                {
                    part.Hover = hover;
                    count++;
                }
            }
            SetCursor(hoveredPart != null);
            if (count > 0) Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            foreach (var seg in _renderSegments)
            {
                if (seg.Part.Href != null && seg.Bounds.Contains(e.Location))
                {
                    OnLinkClicked(seg.Part.Href, seg.Part.Text, seg.Bounds);
                    return;
                }
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            int count = 0;
            foreach (var part in _linkParts)
            {
                if (part.Href == null) continue;
                if (part.Hover)
                {
                    count++;
                    part.Hover = false;
                }
            }
            if (count > 0) Invalidate();
        }

        protected virtual void OnLinkClicked(string href, string text, Rectangle rect)
        {
            if (LinkAutoNavigation && Uri.TryCreate(href, UriKind.Absolute, out _))
            {
                if (href.ProcessShellOpen()) return;
            }
            LinkClicked?.Invoke(this, new LinkClickedEventArgs(href, text, rect));
        }

        #endregion

        #region 类

        public class LinkClickedEventArgs : EventArgs
        {
            public string Href { get; private set; }
            public string Text { get; private set; }
            public Rectangle Rect { get; private set; }
            public LinkClickedEventArgs(string href, string text, Rectangle rect)
            {
                Href = href;
                Text = text;
                Rect = rect;
            }
        }

        // 定义事件委托
        public delegate void LinkClickedEventHandler(object sender, LinkClickedEventArgs e);

        struct TextToken
        {
            public int Start;
            public int Length;
            public bool IsSpace;
            public int End => Start + Length;

            public TextToken(int start, int length, bool isSpace)
            {
                Start = start;
                Length = length;
                IsSpace = isSpace;
            }
        }

        class LayoutSegment
        {
            public LinkPart Part;
            public string Text;
            public int Width;
            public int Height;
            public Rectangle Bounds;

            public LayoutSegment(LinkPart part, string text, int width, int height)
            {
                Part = part;
                Text = text;
                Width = width;
                Height = height;
            }
        }

        class LayoutLine
        {
            public readonly List<LayoutSegment> Segments = new List<LayoutSegment>();
            public int Width;
            public int Height;

            public void Add(LayoutSegment seg)
            {
                Segments.Add(seg);
                Width += seg.Width;
                if (seg.Height > Height) Height = seg.Height;
            }
        }

        public class LinkPart
        {
            public LinkPart(string text, string? href)
            {
                Text = text;
                Href = href;
            }

            public string Text { get; set; }

            public string? Href { get; set; }

            public bool Hover { get; set; }

            // 用于点击检测
            public Rectangle Bounds { get; set; }

            public int Width { get; set; }
            public int Height { get; set; }
        }

        [TypeConverter(typeof(ExpandableObjectConverter))]
        public class LinkAppearance
        {
            [Description("链接呈现的文本颜色"), DefaultValue(null)]
            public Color? LinkColor { get; set; }

            [Description("链接的字体样式"), DefaultValue(FontStyle.Regular)]
            public FontStyle LinkStyle { get; set; } = FontStyle.Regular;

            [Description("下划线颜色"), DefaultValue(null)]
            public Color? UnderlineColor { get; set; }

            [Description("下划线厚度（0为不显示下划线）"), DefaultValue(1)]
            public int UnderlineThickness { get; set; } = 1;

            internal bool IsDefault()
            {
                return LinkColor == null
                       && LinkStyle == FontStyle.Regular
                       && UnderlineColor == null
                       && UnderlineThickness == 1;
            }

            public override string ToString() => "LinkAppearance";
        }

        #endregion
    }
}