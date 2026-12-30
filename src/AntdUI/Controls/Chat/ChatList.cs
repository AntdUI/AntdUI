// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AntdUI.Chat
{
    /// <summary>
    /// ChatList 气泡聊天列表
    /// </summary>
    /// <remarks>气泡聊天列表。</remarks>
    [Description("ChatList 气泡聊天列表")]
    [ToolboxItem(true)]
    public partial class ChatList : IControl
    {
        #region 属性

        ChatItemCollection? items;
        /// <summary>
        /// 数据集合
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("数据集合"), Category(nameof(CategoryAttribute.Data))]
        public ChatItemCollection Items
        {
            get
            {
                items ??= new ChatItemCollection(this);
                return items;
            }
            set => items = value.BindData(this);
        }

        /// <summary>
        /// Emoji字体
        /// </summary>
        [Description("Emoji字体"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? EmojiFont { get; set; }

        /// <summary>
        /// 表情图标比例
        /// </summary>
        [Description("表情图标比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(1F)]
        public float EmojiRatio { get; set; } = 1F;

        /// <summary>
        /// 滚动条
        /// </summary>
        [Browsable(false)]
        public ScrollBar ScrollBar;

        #region 主题

        /// <summary>
        /// 选中颜色
        /// </summary>
        [Description("选中颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? SelectionColor { get; set; }

        /// <summary>
        /// 选中颜色(我)
        /// </summary>
        [Description("选中颜色(我)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? SelectionColorMe { get; set; }

        /// <summary>
        /// 气泡文本颜色(对方)
        /// </summary>
        [Description("气泡文本颜色(对方)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? ForeBubble { get; set; }

        /// <summary>
        /// 气泡背景色(对方)
        /// </summary>
        [Description("气泡背景色(对方)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? BackBubble { get; set; }

        /// <summary>
        /// 气泡激活背景色(对方)
        /// </summary>
        [Description("气泡激活背景色(对方)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? BackActiveBubble { get; set; }

        /// <summary>
        /// 气泡文本颜色(我)
        /// </summary>
        [Description("气泡文本颜色(我)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? ForeBubbleMe { get; set; }

        /// <summary>
        /// 气泡背景色(我)
        /// </summary>
        [Description("气泡背景色(我)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? BackBubbleMe { get; set; }

        /// <summary>
        /// 气泡激活背景色(我)
        /// </summary>
        [Description("气泡激活背景色(我)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? BackActiveBubbleMe { get; set; }

        #endregion

        /// <summary>
        /// 隐藏图标
        /// </summary>
        [Description("隐藏图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool IconLess { get; set; }

        /// <summary>
        /// 每项之间的间隙
        /// </summary>
        [Description("每项之间的间隙"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0)]
        public int ItemGap { get; set; }

        /// <summary>
        /// 气泡间隙
        /// </summary>
        [Description("气泡间隙"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(.75F)]
        public float BubbleGap { get; set; } = .75F;

        /// <summary>
        /// 点击图片使能
        /// </summary>
        [Description("点击图片使能"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool EnabledClickImage { get; set; }

        /// <summary>
        /// 仅焦点项才显示时间
        /// </summary>
        [Description("仅焦点项才显示时间"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ShowTimeFocused { get; set; }

        /// <summary>
        /// 焦点消息项
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IChatItem? FocusedChatItem { get; protected set; }

        #endregion

        #region 方法

        public bool AddToBottom(IChatItem it, bool force = false)
        {
            if (force)
            {
                Items.Add(it);
                ToBottom();
                return true;
            }
            else
            {
                bool isbutt = IsBottom;
                Items.Add(it);
                if (isbutt) ToBottom();
                return isbutt;
            }
        }

        public bool IsBottom
        {
            get
            {
                if (ScrollBar.Show) return ScrollBar.Value == ScrollBar.VrValueI;
                else return true;
            }
        }

        public void ToBottom() => ScrollBar.Value = ScrollBar.VrValueI;

        /// <summary>
        /// 滚动到指定行
        /// </summary>
        /// <param name="i">行</param>
        /// <param name="force">是否强制滚动</param>
        /// <returns>返回滚动量</returns>
        public int ScrollLine(int i, bool force = false)
        {
            if (items == null || !ScrollBar.ShowY) return 0;
            return ScrollLine(i, items, force);
        }

        int ScrollLine(int i, ChatItemCollection items, bool force = false)
        {
            if (!ScrollBar.ShowY) return 0;
            var selectRow = items[i];
            int sy = ScrollBar.ValueY;
            if (force)
            {
                ScrollBar.ValueY = items[i].rect.Y;
                return sy - ScrollBar.ValueY;
            }
            else
            {
                if (selectRow.rect.Y < sy || selectRow.rect.Bottom > sy + Height)
                {
                    ScrollBar.ValueY = items[i].rect.Y;
                    return sy - ScrollBar.ValueY;
                }
            }
            return 0;
        }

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
            int sy = ScrollBar.Value, radius = (int)(Dpi * 8F);
            g.TranslateTransform(0, -sy);
            var name = nameof(ChatList);
            using (var foreBubble = new SolidBrush(ForeBubble ?? Colour.Text.Get(ColorScheme, name, Name)))
            using (var bgBubble = new SolidBrush(BackBubble ?? Colour.BgBase.Get(ColorScheme, name, Name)))
            using (var bgActiveBubble = new SolidBrush(BackActiveBubble ?? Colour.FillQuaternary.Get(ColorScheme, name, Name)))

            using (var foreBubbleme = new SolidBrush(ForeBubbleMe ?? Colour.PrimaryColor.Get(ColorScheme, name, Name)))
            using (var bgBubbleme = new SolidBrush(BackBubbleMe ?? Colour.Primary.Get(ColorScheme, name, Name)))
            using (var bgActiveBubbleme = new SolidBrush(BackActiveBubbleMe ?? Colour.PrimaryActive.Get(ColorScheme, name, Name)))
            {
                foreach (var it in items) PaintItem(g, it, e.Rect, sy, radius, foreBubble, bgBubble, bgActiveBubble, foreBubbleme, bgBubbleme, bgActiveBubbleme, name);
            }
            g.ResetTransform();
            ScrollBar.Paint(g, ColorScheme);
            base.OnDraw(e);
        }

        readonly FormatFlags SFL = FormatFlags.Top | FormatFlags.HorizontalCenter;

        void PaintItem(Canvas g, IChatItem it, Rectangle rect, int sy, float radius, SolidBrush forebubble, SolidBrush bgbubble, SolidBrush bgActiveBubble, SolidBrush forebubbleme, SolidBrush bgbubbleme, SolidBrush bgActiveBubbleme, string name)
        {
            it.show = rect.IsItemVisible(sy, it.rect);
            if (it.show)
            {
                if (it is TextChatItem text)
                {
                    using (var path = text.rect_read.RoundPath(radius))
                    {
                        using (var brush = new SolidBrush(Colour.TextTertiary.Get(ColorScheme, name, Name)))
                        {
                            g.String(text.Name, Font, brush, text.rect_name, SFL);
                            if (ShowTimeFocused && FocusedChatItem == it && text.Time != null) g.String(text.Time, Font, brush, text.rect_time, SFL);
                        }
                        if (text.Me)
                        {
                            g.Fill(bgbubbleme, path);
                            if (text.selectionLength > 0) g.Fill(bgActiveBubbleme, path);
                            PaintItemText(g, text, forebubbleme);
                        }
                        else
                        {
                            g.Fill(bgbubble, path);
                            if (text.selectionLength > 0) g.Fill(bgActiveBubble, path);
                            PaintItemText(g, text, forebubble);
                        }
                    }
                    if (IconLess) return;
                    if (text.Icon != null) g.Image(text.rect_icon, text.Icon, TFit.Cover, 0, true);
                }
                else if (it is ImageChatItem image)
                {
                    using (var brush = new SolidBrush(Colour.TextTertiary.Get(ColorScheme, name, Name)))
                    {
                        g.String(image.Name, Font, brush, image.rect_name, SFL);
                    }
                    if (image.Image != null)
                    {
                        g.Image(image.rect_content, image.Image, TFit.Contain, 0, false);
                        if (image.IsGIF && Helper.GIFCanPlay(image.Image)) Helper.GIFPlay(image.Image, value => image.show, Invalidate);
                    }
                    else if (image.Loading)
                    {
                        int prog_size = g.MeasureText(Config.NullText, Font).Height;
                        int rprog_size = (int)(prog_size * 1.6F), size = (int)(prog_size * .2F), size2 = rprog_size / 2;
                        var rect_prog = new Rectangle(image.rect_content.X + (image.rect_content.Width - rprog_size) / 2, image.rect_content.Y + (image.rect_content.Height - rprog_size) / 2, rprog_size, rprog_size);
                        g.DrawEllipse(Colour.Fill.Get(name, Name), size, rect_prog);
                        using (var brush = new Pen(Colour.Primary.Get(name, Name), size))
                        {
                            brush.StartCap = brush.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                            //if (config.Value.HasValue)
                            //{
                            //    g.DrawArc(brush, rect_prog, LineAngle, config.Value.Value * 360F);
                            //}
                            g.DrawArc(brush, rect_prog, image.LineAngle, image.LineWidth * 3.6F);
                        }
                    }
                    if (IconLess) return;
                    if (image.Icon != null) g.Image(image.rect_icon, image.Icon, TFit.Cover, 0, true);
                }
                else if (it is TipChatItem tip)
                {
                    if (tip.Hover)
                    {
                        using (var path = tip.rect_text.RoundPath(radius))
                        {
                            g.Fill(Colour.FillQuaternary.Get(ColorScheme, name, Name), path);
                        }
                    }
                    using (var brush = new SolidBrush(tip.Fore ?? Colour.TextTertiary.Get(ColorScheme, name, Name)))
                    {
                        g.DrawText(tip.TextTmp, Font, brush, tip.rect_text);
                    }
                }
                else if (it is MdChatItem md)
                {
                    PaintMdItem(g, md, sy, radius, forebubble, bgbubble, bgActiveBubble, forebubbleme, bgbubbleme, bgActiveBubbleme, name);
                    if (IconLess) return;
                    if (md.Icon != null) g.Image(md.rect_icon, md.Icon, TFit.Cover, 0, true);
                }
            }
        }

        void PaintTextSelected(Canvas g, TextChatItem text)
        {
            if (text.selectionLength > 0 && text.cache_font.Length > text.selectionStartTemp)
            {
                try
                {
                    int start = text.selectionStartTemp, end = start + text.selectionLength - 1;
                    if (end > text.cache_font.Length - 1) end = text.cache_font.Length - 1;
                    var first = text.cache_font[start];
                    using (var brush = new SolidBrush(text.Me ? (SelectionColorMe ?? Colour.Fill.Get(ColorScheme, nameof(ChatList), Name)) : (SelectionColor ?? Color.FromArgb(102, 0, 127, 255))))
                    {
                        var list = new Dictionary<int, CacheFont>(6);
                        for (int i = start; i <= end; i++)
                        {
                            var it = text.cache_font[i];
                            if (it.ret) list.Add(it.line + 1, it);
                            else
                            {
                                if (list.ContainsKey(it.line)) list.Remove(it.line);
                                g.Fill(brush, it.rect);
                            }
                        }
                        foreach (var it in list) g.Fill(brush, it.Value.rect.X, it.Value.rect.Y, it.Value.width, it.Value.rect.Height);
                    }
                }
                catch { }
            }
        }
        void PaintItemText(Canvas g, TextChatItem text, SolidBrush fore)
        {
            PaintTextSelected(g, text);
            if (text.HasEmoji)
            {
                using (var font = Font.GetFont(EmojiFont ?? Config.EmojiFont))
                {
                    foreach (var it in text.cache_font)
                    {
                        switch (it.type)
                        {
                            case GraphemeSplitter.STRE_TYPE.STR:
                                if (it.emoji)
                                {
                                    if (SvgDb.Emoji.TryGetValue(it.text, out var svg)) PaintItemTextEmoji(g, fore, it, svg);
                                    else g.String(it.text, font, fore, it.rect, FormatFlags.Center | FormatFlags.NoWrap);
                                }
                                else g.String(it.text, Font, fore, it.rect);
                                break;
                            case GraphemeSplitter.STRE_TYPE.SVG:
                                PaintItemTextSvg(g, text, fore, it);
                                break;
                            case GraphemeSplitter.STRE_TYPE.BASE64IMG:
                                PaintItemTextBasee64(g, text, fore, it);
                                break;
                        }
                    }
                }
            }
            else
            {
                foreach (var it in text.cache_font)
                {
                    switch (it.type)
                    {
                        case GraphemeSplitter.STRE_TYPE.STR:
                            g.String(it.text, Font, fore, it.rect);
                            break;
                        case GraphemeSplitter.STRE_TYPE.SVG:
                            PaintItemTextSvg(g, text, fore, it);
                            break;
                        case GraphemeSplitter.STRE_TYPE.BASE64IMG:
                            PaintItemTextBasee64(g, text, fore, it);
                            break;
                    }
                }
            }

            if (text.showlinedot)
            {
                int size = (int)(2 * Dpi), w = size * 3;
                using (var brush = new SolidBrush(Colour.Primary.Get(ColorScheme, nameof(ChatList), Name)))
                {
                    if (text.cache_font.Length > 0)
                    {
                        var rect = text.cache_font[text.cache_font.Length - 1].rect;
                        g.Fill(brush, new Rectangle(rect.Right - w / 2, rect.Bottom - size, w, size));
                    }
                    else g.Fill(brush, new Rectangle(text.rect_read.X + (text.rect_read.Width - w) / 2, text.rect_read.Bottom - size, w, size));
                }
            }
        }

        #region 绘制图片

        ConcurrentDictionary<string, Image> image_cache = new ConcurrentDictionary<string, Image>();
        void DisposeCache()
        {
            if (image_cache.Count == 0) return;
            foreach (var it in image_cache.Keys)
            {
                if (image_cache.TryRemove(it, out var bmp)) bmp.Dispose();
            }
        }

        void PaintItemTextEmoji(Canvas g, SolidBrush fore, CacheFont it, string svg)
        {
            if (image_cache.TryGetValue(it.text, out var bmp)) g.Image(bmp, it.rect);
            else
            {
                var bmp_svg = SvgExtend.SvgToBmp(svg, it.rect.Width, it.rect.Height, fore.Color);
                if (bmp_svg == null) return;
                g.Image(bmp_svg, it.rect);
                if (!image_cache.TryAdd(it.text, bmp_svg)) bmp_svg.Dispose();
            }
        }
        void PaintItemTextSvg(Canvas g, TextChatItem text, SolidBrush fore, CacheFont it)
        {
            var id = it.i.ToString() + it.text.Length;
            if (text.image_cache.TryGetValue(id, out var bmp)) g.Image(it.rect, bmp, TFit.Cover, 0, false);
            else
            {
                var bmp_svg = SvgExtend.SvgToBmp(it.text, g);
                if (bmp_svg == null) return;
                g.Image(it.rect, bmp_svg, TFit.Cover, 0, false);
                if (!text.image_cache.TryAdd(id, bmp_svg)) bmp_svg.Dispose();
            }
        }
        void PaintItemTextBasee64(Canvas g, TextChatItem text, SolidBrush fore, CacheFont it)
        {
            var id = it.i.ToString() + it.text.Length;
            if (text.image_cache.TryGetValue(id, out var bmp)) g.Image(it.rect, bmp, TFit.Contain, 0, false);
            else
            {
                using (var ms = new MemoryStream(Convert.FromBase64String(it.text.Substring(it.text.IndexOf(";base64,") + 8))))
                {
                    var bmp_base64 = Image.FromStream(ms);
                    g.Image(it.rect, bmp_base64, TFit.Contain, 0, false);
                    if (!text.image_cache.TryAdd(id, bmp_base64)) bmp_base64.Dispose();
                }
            }
        }

        #endregion

        public ChatList() { ScrollBar = new ScrollBar(this); }

        protected override void Dispose(bool disposing)
        {
            ScrollBar.Dispose();
            if (items != null)
            {
                foreach (var it in items) it.Dispose();
            }
            DisposeCache();
            fix_cache_font.Dispose();
            base.Dispose(disposing);
        }

        #endregion

        #region 鼠标

        IChatItem? mouseDown;
        int mouseDT = 0;
        Point oldMouseDown;
        bool tipShowFull = false;
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (ScrollBar.MouseDown(e.X, e.Y))
            {
                if (items == null || items.Count == 0) return;
                Focus();
                int scrolly = ScrollBar.Value;
                foreach (IChatItem it in Items)
                {
                    if (it.show && it.Contains(e.Location, 0, scrolly))
                    {
                        mouseDT = 0;
                        mouseDown = it;
                        if (it is TextChatItem text)
                        {
                            text.SelectionLength = 0;
                            if (text.ContainsReadIcon(e.X, e.Y, 0, scrolly)) mouseDT = 2;
                            else if (text.ContainsRead(e.X, e.Y, 0, scrolly))
                            {
                                mouseDownMove = false;
                                mouseDT = 1;
                                oldMouseDown = e.Location;
                                text.SelectionStart = GetCaretPostion(text, e.X, e.Y + scrolly);
                            }
                        }
                        else if (it is TipChatItem tip)
                        {
                            if (tip.ContainsRead(e.X, e.Y, 0, scrolly))
                            {
                                tipShowFull = !tipShowFull;
                                LoadLayout(true);
                            }
                        }
                        else if (it is MdChatItem md)
                        {
                            if (md.ContainsReadIcon(e.X, e.Y, 0, scrolly)) mouseDT = 2;
                            else if (md.SelectDown(e.X, e.Y, 0, scrolly))
                            {
                                mouseDownMove = false;
                                mouseDT = 3;
                                oldMouseDown = e.Location;
                                Invalidate();
                            }
                        }
                        OnItemClick(it, e);
                    }
                    else
                    {
                        if (it is TextChatItem text) text.SelectionLength = 0;
                        else if (it is MdChatItem md) md.ClearSelection();
                    }
                }
            }
        }

        bool mouseDownMove = false;
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int scrolly = ScrollBar.Value;
            if (mouseDT == 1 && mouseDown is TextChatItem textChatItem)
            {
                FocusedChatItem = textChatItem;
                if (ShowTimeFocused) Invalidate(textChatItem.rect);
                int cx = e.X - oldMouseDown.X, cy = e.Y - oldMouseDown.Y;
                if (mouseDownMove) OnTextChatItemMove(textChatItem, oldMouseDown.X + cx, oldMouseDown.Y + scrolly + cy, false);
                else if (e.Button == MouseButtons.Left)
                {
                    int threshold = (int)(Config.TouchThreshold * Dpi);
                    if (Math.Abs(cx) > threshold || Math.Abs(cy) > threshold)
                    {
                        OnTextChatItemMove(textChatItem, oldMouseDown.X + cx, oldMouseDown.Y + scrolly + cy, false);
                        mouseDownMove = true;
                    }
                    else return;
                }
                SetCursor(CursorType.IBeam);
            }
            else if (mouseDT == 3 && mouseDown is MdChatItem mdChatItem)
            {
                FocusedChatItem = mdChatItem;
                if (ShowTimeFocused) Invalidate(mdChatItem.rect);
                int cx = e.X - oldMouseDown.X, cy = e.Y - oldMouseDown.Y;
                if (!mouseDownMove && e.Button == MouseButtons.Left)
                {
                    int threshold = (int)(Config.TouchThreshold * Dpi);
                    if (Math.Abs(cx) > threshold || Math.Abs(cy) > threshold) mouseDownMove = true;
                }
                if (mouseDownMove) mdChatItem.SelectMove(e.X, e.Y, 0, scrolly);
                SetCursor(CursorType.IBeam);
            }
            else if (ScrollBar.MouseMove(e.X, e.Y))
            {
                if (items == null || items.Count == 0) return;
                int count = 0, hand = 0, ibeam = 0;
                foreach (IChatItem it in Items)
                {
                    if (it.show)
                    {
                        bool hover = it.Contains(e.Location, 0, scrolly);
                        if (hover) count++;
                        if (it is TextChatItem text)
                        {
                            FocusedChatItem = text;
                            if (text.ContainsReadIcon(e.X, e.Y, 0, scrolly)) hand++;
                            else if (text.ContainsRead(e.X, e.Y, 0, scrolly))
                            {
                                if (EnabledClickImage)
                                {
                                    var bmp = text.ContainsReadImage(e.X, e.Y, 0, scrolly);
                                    if (bmp == null) ibeam++;
                                    else hand++;
                                }
                                else ibeam++;
                            }
                        }
                        else if (it is TipChatItem tip)
                        {
                            if (hover)
                            {
                                if (tip.SetHover(tip.ContainsRead(e.X, e.Y, 0, scrolly))) count++;
                            }
                            else
                            {
                                if (tip.SetHover(false)) count++;
                            }
                        }
                        else if (it is MdChatItem md)
                        {
                            FocusedChatItem = md;
                            bool link = md.UpdateHover(e.X, e.Y, 0, scrolly);
                            if (link) hand++;
                            else if (md.ContainsRead(e.X, e.Y, 0, scrolly)) ibeam++;
                        }
                    }
                }
                if (hand > 0) SetCursor(true);
                else if (ibeam > 0) SetCursor(CursorType.IBeam);
                else SetCursor(false);
                if (count > 0) Invalidate();
            }
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            ScrollBar.MouseUp();
            if (mouseDown == null)
            {
                mouseDownMove = false;
                mouseDT = 0;
                return;
            }
            if (mouseDown is TextChatItem text) OnTextChatItemClick(e, text, e.X, e.Y);
            else if (mouseDown is MdChatItem md)
            {
                if (mouseDT == 3)
                {
                    int scrolly = ScrollBar.Value;
                    if (mouseDownMove) md.SelectMove(e.X, e.Y, 0, scrolly);
                    md.SelectUp();
                    if (!mouseDownMove) md.Click(e.X, e.Y, 0, scrolly);
                }
                else if (mouseDT == 2 && md.ContainsReadIcon(e.X, e.Y, 0, ScrollBar.Value)) OnItemIconClick(md, e);
                Invalidate();
            }
            mouseDown = null;
            mouseDownMove = false;
            mouseDT = 0;
        }

        #region 鼠标交互

        protected virtual void OnTextChatItemMove(TextChatItem text, int x, int y, bool end)
        {
            var index = GetCaretPostion(text, x, y);
            if (end)
            {
                if (text.selectionStart == index) text.SelectionLength = 0;
                else if (index > text.selectionStart)
                {
                    if (text.SetSelectionLength(Math.Abs(index - text.selectionStart))) Invalidate();
                }
                else
                {
                    bool set_e = text.SetSelectionLength(Math.Abs(index - text.selectionStart)), set_s = text.SetSelectionStart(index);
                    if (set_s || set_e) Invalidate();
                }
            }
            else
            {
                bool set_e = text.SetSelectionLength(Math.Abs(index - text.selectionStart));
                if (index > text.selectionStart) text.selectionStartTemp = text.selectionStart;
                else text.selectionStartTemp = index;
                Invalidate();
            }
        }
        protected virtual void OnTextChatItemClick(MouseEventArgs e, TextChatItem text, int x, int y)
        {
            int scrolly = ScrollBar.Value;
            if (mouseDownMove) OnTextChatItemMove(text, x, y + scrolly, true);
            else if (mouseDT == 2)
            {
                if (text.ContainsReadIcon(e.X, e.Y, 0, scrolly)) OnItemIconClick(text, e);
            }
            else if (EnabledClickImage && mouseDT == 1)
            {
                var bmp = text.ContainsReadImage(x, y, 0, scrolly);
                if (bmp == null) return;
                var id = bmp.i.ToString() + bmp.text.Length;
                if (text.image_cache.TryGetValue(id, out var img))
                {
                    var bmpup = OnItemImageClick(text, e, img);
                    if (bmpup != null)
                    {
                        text.image_cache[id].Dispose();
                        text.image_cache[id] = bmpup;
                        Invalidate();
                    }
                    return;
                }
            }
        }

        #endregion

        protected override void OnMouseLeave(EventArgs e)
        {
            ScrollBar.Leave();
            SetCursor(false);
            base.OnMouseLeave(e);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            if (items == null || items.Count == 0) return;
            var pos = PointToClient(MousePosition);
            int scrolly = ScrollBar.Value;
            foreach (IChatItem it in Items)
            {
                if (!it.show) continue;
                if (it is MdChatItem md && md.SelectWord(pos.X, pos.Y, 0, scrolly))
                {
                    Invalidate();
                    return;
                }
            }
        }

        protected override void OnLostFocus(EventArgs e)
        {
            ILeave();
            base.OnLostFocus(e);
        }

        protected override void OnLeave(EventArgs e)
        {
            ILeave();
            base.OnLeave(e);
        }

        void ILeave()
        {
            ScrollBar.Leave();
            SetCursor(false);
            if (items == null || items.Count == 0) return;
            int count = 0;
            foreach (IChatItem it in Items)
            {
                if (it is TextChatItem text) text.SelectionLength = 0;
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
        /// 单击时发生
        /// </summary>
        [Description("单击时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event ClickEventHandler? ItemClick;

        /// <summary>
        /// 消息头像单击时发生
        /// </summary>
        [Description("消息头像单击时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event ClickEventHandler? ItemIconClick;

        /// <summary>
        /// 消息图片单击时发生
        /// </summary>
        [Description("消息图片单击时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event ClickImageEventHandler? ItemImageClick;

        protected virtual void OnItemClick(IChatItem item, MouseEventArgs e) => ItemClick?.Invoke(this, new ChatItemEventArgs(item, e));
        protected virtual void OnItemIconClick(IChatItem item, MouseEventArgs e) => ItemIconClick?.Invoke(this, new ChatItemEventArgs(item, e));
        protected virtual Image? OnItemImageClick(IChatItem item, MouseEventArgs e, Image img)
        {
            if (ItemImageClick == null) return null;
            var arge = new ChatItemImageClickEventArgs(item, e, img);
            ItemImageClick(this, new ChatItemImageClickEventArgs(item, e, img));
            return arge.ImageUpdated;
        }

        #endregion

        #region 键盘

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Control | Keys.A:
                    SelectAll();
                    break;
                case Keys.Control | Keys.C:
                    Copy();
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        void SelectAll()
        {
            foreach (IChatItem it in Items)
            {
                if (it is TextChatItem text && text.SelectionLength > 0)
                {
                    mouseDownMove = false;
                    bool set_s = text.SetSelectionStart(0), set_e = text.SetSelectionLength(text.cache_font.Length);
                    if (set_s || set_e) Invalidate();
                    return;
                }
                if (it is MdChatItem md && md.HasSelection)
                {
                    mouseDownMove = false;
                    md.SelectAll();
                    Invalidate();
                    return;
                }
            }
        }

        void Copy()
        {
            foreach (IChatItem it in Items)
            {
                if (it is TextChatItem text && text.SelectionLength > 0)
                {
                    var _text = GetSelectionText(text);
                    if (_text == null) return;
                    this.ClipboardSetText(_text);
                    return;
                }
                if (it is MdChatItem md && md.HasSelection)
                {
                    string value = md.GetSelectedText(true);
                    if (value.Length == 0) return;
                    this.ClipboardSetText(value);
                    return;
                }
            }
        }
        string? GetSelectionText(TextChatItem text)
        {
            if (text.cache_font == null) return null;
            else
            {
                if (text.selectionLength > 0)
                {
                    int start = text.selectionStart, end = text.selectionLength;
                    int end_temp = start + end;
                    var texts = new List<string>(end);
                    foreach (var it in text.cache_font)
                    {
                        if (it.i >= start && end_temp > it.i) texts.Add(it.text);
                    }
                    return string.Join("", texts);
                }
                return null;
            }
        }

        #endregion

        #region 文本

        /// <summary>
        /// 通过坐标系查找光标位置
        /// </summary>
        int GetCaretPostion(TextChatItem item, int x, int y)
        {
            foreach (var it in item.cache_font)
            {
                if (it.rect.X <= x && it.rect.Right >= x && it.rect.Y <= y && it.rect.Bottom >= y)
                {
                    if (x > it.rect.X + it.rect.Width / 2) return it.i + 1;
                    else return it.i;
                }
            }
            var nearest = FindNearestFont(x, y, item.cache_font);
            if (nearest == null)
            {
                if (x > item.cache_font[item.cache_font.Length - 1].rect.Right) return item.cache_font.Length;
                else return 0;
            }
            else
            {
                if (x > nearest.rect.X + nearest.rect.Width / 2) return nearest.i + 1;
                else return nearest.i;
            }
        }

        /// <summary>
        /// 寻找最近的矩形和距离的辅助方法
        /// </summary>
        CacheFont? FindNearestFont(int x, int y, CacheFont[] cache_font)
        {
            CacheFont first = cache_font[0], last = cache_font[cache_font.Length - 1];
            if (x < first.rect.X && y < first.rect.Y) return first;
            else if (x > last.rect.X && y > last.rect.Y) return last;
            double minDistance = int.MaxValue;
            CacheFont? result = null;
            for (int i = 0; i < cache_font.Length; i++)
            {
                var it = cache_font[i];
                // 计算点到矩形四个边的最近距离，取最小值作为当前矩形的最近距离
                int distanceToLeft = Math.Abs(x - (it.rect.Left + it.rect.Width / 2)),
                    distanceToTop = Math.Abs(y - (it.rect.Top + it.rect.Height / 2));
                double currentMinDistance = new int[] { distanceToLeft, distanceToTop }.Average();

                // 如果当前矩形的最近距离比之前找到的最近距离小，更新最近距离和最近矩形信息
                if (currentMinDistance < minDistance)
                {
                    minDistance = currentMinDistance;
                    result = it;
                }
            }
            return result;
        }

        #endregion

        #region 布局

        protected override void OnFontChanged(EventArgs e)
        {
            fix_cache_font.Clear();
            base.OnFontChanged(e);
            LoadLayout();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            LoadLayout();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            LoadLayout();
        }

        bool CanLayout(out bool canPrint)
        {
            if (IsHandleCreated)
            {
                var rect = ClientRectangle;
                if (rect.Width == 0 || rect.Height == 0)
                {
                    canPrint = false;
                    return false;
                }
                canPrint = true;
                if (items == null || items.Count == 0) return false;
                return true;
            }
            canPrint = false;
            return false;
        }

        int oldy = 0;
        internal void LoadLayout(bool print = false)
        {
            if (CanLayout(out var canPrint))
            {
                var rect = ClientRectangle;
                int y = this.GDI(g =>
                {
                    int y = 0;
                    var size = g.MeasureString(Config.NullText, Font).Height;
                    int item_height = (int)Math.Ceiling(size * 1.714),
                        gap = (int)Math.Round(item_height * BubbleGap),
                        itemGap = (int)(ItemGap * Dpi),
                        spilt = item_height - gap, spilt2 = spilt * 2, max_width = (int)(rect.Width * .8F) - item_height, gapYH = gap + itemGap;
                    y = spilt;
                    foreach (var it in items!)
                    {
                        it.PARENT = this;
                        y += SetItemRect(g, it, rect, y, size, item_height, spilt, spilt2, max_width) + gapYH;
                    }
                    return y;
                });
                oldy = y;
                ScrollBar.SetVrSize(y, rect);
            }
            if (print && canPrint) Invalidate();
        }
        /// <summary>
        /// 计算单项的位置与高度（按类型分派）
        /// </summary>
        int SetItemRect(Canvas g, IChatItem it, Rectangle rect, int y, int size, int item_height, int spilt, int spilt2, int max_width)
        {
            if (it is TextChatItem text)
            {
                int h = text.SetRect(rect, y, g, Font, FixFontWidth(g, Font, text, max_width, spilt2), size, spilt, spilt2, item_height, IconLess);
                text.InitLoading();
                return h;
            }
            if (it is ImageChatItem image)
            {
                int imgWidth = image.Width, imgHeight = image.Height;
                if (imgWidth > max_width)
                {
                    float scaleRatio = (float)max_width / imgWidth;
                    imgWidth = max_width;
                    imgHeight = (int)(imgHeight * scaleRatio);
                }
                int h = image.SetRect(rect, y, g, Font, new Size(imgWidth + spilt, imgHeight + spilt), size, spilt, spilt2, item_height, IconLess);
                image.InitLoading();
                return h;
            }
            if (it is TipChatItem tip) return tip.SetRect(rect, y, g, Font, item_height, spilt, tipShowFull);
            if (it is MdChatItem md)
            {
                int h = md.SetRect(rect, y, g, Font, max_width, size, spilt, spilt2, item_height, IconLess, Dpi, ColorScheme, nameof(ChatList));
                md.InitLoading();
                return h;
            }
            return 0;
        }

        internal void LoadLayout(IChatItem chatItem, bool print = false)
        {
            if (CanLayout(out var canPrint))
            {
                int index = items!.IndexOf(chatItem);
                if (index == items.Count - 1)
                {
                    var rect = ClientRectangle;
                    int old = chatItem.rect.Height;
                    this.GDI(g =>
                    {
                        var size = g.MeasureString(Config.NullText, Font).Height;
                        int item_height = (int)Math.Ceiling(size * 1.714),
                            gap = (int)Math.Round(item_height * BubbleGap),
                            itemGap = (int)(ItemGap * Dpi),
                            spilt = item_height - gap, spilt2 = spilt * 2, max_width = (int)(rect.Width * .8F) - item_height;

                        int newh = SetItemRect(g, chatItem, rect, chatItem.rect.Y, size, item_height, spilt, spilt2, max_width);
                        if (old == newh) return;
                        else
                        {
                            int y = oldy + (newh - old);
                            oldy = y;
                            ScrollBar.SetVrSize(y);
                        }
                    });
                }
                else
                {
                    LoadLayout(print);
                    return;
                }
            }
            if (print && canPrint) Invalidate();
        }

        #region 字体

        TFixFont fix_cache_font = new TFixFont();

        internal Size FixFontWidth(Canvas g, Font font, TextChatItem item, int max_width, int spilt)
        {
            item.HasEmoji = false;
            int font_height = fix_cache_font.Height(g, font);
            var font_widths = new List<CacheFont>(item.Text.Length);
            int index = 0;
            GraphemeSplitter.EachT(item.Text, 0, (str, type, start, len, ntype) =>
            {
                string txt = str.Substring(start, len);
                switch (type)
                {
                    case GraphemeSplitter.STRE_TYPE.BASE64IMG:
                        try
                        {
                            var id_base64 = start.ToString() + len;
                            if (item.image_cache.TryGetValue(id_base64, out var bmp_base64))
                            {
                                int imgWidth = bmp_base64.Width, imgHeight = bmp_base64.Height;
                                if (imgWidth > max_width)
                                {
                                    float scaleRatio = (float)max_width / imgWidth;
                                    imgWidth = max_width;
                                    imgHeight = (int)(imgHeight * scaleRatio);
                                }
                                font_widths.Add(new CacheFont(index, txt, false, imgWidth, type).SetImageHeight(imgHeight));
                                index++;
                            }
                            else
                            {
                                using (var ms = new MemoryStream(Convert.FromBase64String(txt.Substring(txt.IndexOf(";base64,") + 8))))
                                {
                                    var image = Image.FromStream(ms);
                                    int imgWidth = image.Width, imgHeight = image.Height;
                                    if (imgWidth > max_width)
                                    {
                                        float scaleRatio = (float)max_width / imgWidth;
                                        imgWidth = max_width;
                                        imgHeight = (int)(imgHeight * scaleRatio);
                                    }
                                    font_widths.Add(new CacheFont(index, txt, false, imgWidth, type).SetImageHeight(imgHeight));
                                    if (!item.image_cache.TryAdd(id_base64, image)) image.Dispose();
                                    index++;
                                }
                            }
                        }
                        catch { }
                        break;
                    case GraphemeSplitter.STRE_TYPE.SVG:
                        try
                        {
                            var id_svg = start.ToString() + len;
                            if (item.image_cache.TryGetValue(id_svg, out var bmp_svg))
                            {
                                int svgWidth = bmp_svg.Width, svgHeight = bmp_svg.Height;
                                font_widths.Add(new CacheFont(index, txt, false, svgWidth, type).SetImageHeight(svgHeight));
                                index++;
                            }
                            else
                            {
                                var svgImage = SvgExtend.SvgToBmp(txt, font_height, font_height, null);
                                if (svgImage != null)
                                {
                                    int svgWidth = svgImage.Width, svgHeight = svgImage.Height;
                                    font_widths.Add(new CacheFont(index, txt, false, svgWidth, type).SetImageHeight(svgHeight));
                                    if (!item.image_cache.TryAdd(id_svg, svgImage)) svgImage.Dispose();
                                    index++;
                                }
                            }
                        }
                        catch { }
                        break;
                    default:
                        if (GraphemeSplitter.IsEmoji(ntype, txt))
                        {
                            item.HasEmoji = true;
                            font_widths.Add(new CacheFont(index, txt, true, 0, type));
                        }
                        else font_widths.Add(new CacheFont(index, txt, false, fix_cache_font.Width(g, font, txt), type));
                        index++;
                        break;
                }
            });

            int usex = 0, usey = 0, line = 0, maxx = 0, maxy = 0, tmp_emoji_size = item.HasEmoji ? (int)(font_height * EmojiRatio.GetDpi(SizeMode)) : font_height, max_line_height = font_height, max_emoji_height = font_height;

            item.cache_font = font_widths.ToArray();

            var cache_fonts = new List<CacheFont>(font_widths.Count);
            foreach (var it in item.cache_font)
            {
                if (it.ret)
                {
                    it.ret = true;
                    it.line = line;
                    line++;
                    HandNewLine(font_height, ref usex, ref usey, ref max_emoji_height, ref max_line_height, ref cache_fonts);
                    continue;
                }
                else if (it.hide)
                {
                    it.ret = true;
                    it.line = line;
                    continue;
                }
                else if (usex + it.width > max_width)
                {
                    HandNewLine(font_height, ref usex, ref usey, ref max_emoji_height, ref max_line_height, ref cache_fonts);
                    line++;
                }
                it.line = line;
                if (it.imageHeight.HasValue)
                {
                    if (max_line_height < it.imageHeight.Value) max_line_height = it.imageHeight.Value;
                    it.rect = new Rectangle(usex, usey, it.width, it.imageHeight.Value);
                }
                else if (it.emoji)
                {
                    it.width = tmp_emoji_size;
                    if (max_emoji_height < it.width) max_emoji_height = it.width;
                    if (max_line_height < it.width) max_line_height = it.width;
                    it.rect = new Rectangle(usex, usey, it.width, it.width);
                }
                else
                {
                    cache_fonts.Add(it);
                    it.rect = new Rectangle(usex, usey, it.width, font_height);
                }
                if (maxx < it.rect.Right) maxx = it.rect.Right;
                if (maxy < it.rect.Bottom) maxy = it.rect.Bottom;
                usex += it.width;
            }
            if (max_line_height != font_height && cache_fonts.Count > 0) HandNewLineCore(font_height, ref max_emoji_height, cache_fonts);
            cache_fonts.Clear();
            return new Size(maxx + spilt, maxy + spilt);
        }

        void HandNewLine(int font_height, ref int usex, ref int usey, ref int max_emoji_height, ref int max_line_height, ref List<CacheFont> cache_fonts)
        {
            if (max_line_height == font_height) usey += font_height;
            else
            {
                usey += max_line_height;
                HandNewLineCore(font_height, ref max_emoji_height, cache_fonts);
                max_line_height = font_height;
            }
            usex = 0;
            cache_fonts.Clear();
        }
        void HandNewLineCore(int font_height, ref int max_emoji_height, List<CacheFont> cache_fonts)
        {
            int tmp_emoji_oy = (max_emoji_height - font_height) / 2;
            foreach (var cfont in cache_fonts) cfont.SetOffset(0, tmp_emoji_oy);
            max_emoji_height = font_height;
        }

        #endregion

        #endregion
    }

    public class ChatItemCollection : iCollection<IChatItem>
    {
        public ChatItemCollection(ChatList it)
        {
            BindData(it);
        }

        internal ChatItemCollection BindData(ChatList it)
        {
            action = render =>
            {
                if (render) it.LoadLayout(true);
                else it.Invalidate();
            };
            return this;
        }
    }

    public class TextChatItem : IChatItem
    {
        public TextChatItem(string text)
        {
            _text = text;
        }
        public TextChatItem(string text, Image? icon)
        {
            _text = text;
            _icon = icon;
        }
        public TextChatItem(string text, Image? icon, string name)
        {
            _text = text;
            _name = name;
            _icon = icon;
        }

        /// <summary>
        /// ID
        /// </summary>
        [Description("ID"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? ID { get; set; }

        /// <summary>
        /// 本人
        /// </summary>
        [Description("本人"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Me { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Description("时间"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? Time { get; set; }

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
                Invalidates();
            }
        }

        string _text;
        /// <summary>
        /// 文本
        /// </summary>
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance))]
        public string Text
        {
            get => _text;
            set
            {
                if (_text == value) return;
                _text = value;
                DisposeCache();
                if (loading) PARENT?.LoadLayout(this, true);
                else Invalidates();
            }
        }

        AnimationTask? task;
        internal bool showlinedot = false;
        bool loading;
        public bool Loading
        {
            get => loading;
            set
            {
                if (loading == value) return;
                loading = value;
                task?.Dispose();
                task = null;
                showlinedot = false;
                if (PARENT == null) return;
                if (value)
                {
                    task = new AnimationTask(new AnimationLoopConfig(PARENT, () =>
                    {
                        showlinedot = !showlinedot;
                        Invalidate();
                        return loading;
                    }, 200).SetPriority());
                }
                else PARENT.Invalidate();
            }
        }

        internal void InitLoading()
        {
            if (loading && task == null)
            {
                if (PARENT == null) return;
                task = new AnimationTask(new AnimationLoopConfig(PARENT, () =>
                {
                    showlinedot = !showlinedot;
                    Invalidate();
                    return loading;
                }, 200).SetPriority());
            }
        }

        #region 布局

        internal int SetRect(Rectangle _rect, int y, Canvas g, Font font, Size msglen, int gap, int spilt, int spilt2, int image_size, bool iconLess = false)
        {
            if (string.IsNullOrEmpty(_name))
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height);
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_icon.Y, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, msglen.Width, msglen.Height);
                }
            }
            else
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height + gap);
                var size_name = g.MeasureString(_name, font).Width;
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.X - spilt - msglen.Width + msglen.Width - size_name, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_name.Bottom, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_name.X, rect_name.Bottom, msglen.Width, msglen.Height);
                }
            }
            rect_text = new Rectangle(rect_read.X + spilt, rect_read.Y + spilt, msglen.Width - spilt2, msglen.Height - spilt2);

            foreach (var it in cache_font) it.SetOffset(rect_text.X, rect_text.Y);
            var timeText = Time;
            if (timeText != null)
            {
                var size_time = g.MeasureString(timeText, font);
                rect_time = new Rectangle(Me ? rect_read.Left : rect_read.Right - size_time.Width, rect_name.Top, size_time.Width, size_time.Height);
            }

            return rect.Height;
        }

        internal Rectangle rect_read { get; set; }
        internal Rectangle rect_name { get; set; }
        internal Rectangle rect_text { get; set; }
        internal Rectangle rect_icon { get; set; }
        internal Rectangle rect_time { get; set; }

        internal bool ContainsRead(int x, int y, int sx, int sy) => rect_text.Contains(new Point(x + sx, y + sy));
        internal bool ContainsReadIcon(int x, int y, int sx, int sy) => rect_icon.Contains(new Point(x + sx, y + sy));
        internal CacheFont? ContainsReadImage(int x, int y, int sx, int sy)
        {
            foreach (var it in cache_font)
            {
                switch (it.type)
                {
                    case GraphemeSplitter.STRE_TYPE.STR:
                        continue;
                    case GraphemeSplitter.STRE_TYPE.SVG:
                    case GraphemeSplitter.STRE_TYPE.BASE64IMG:
                        if (it.rect.Contains(new Point(x + sx, y + sy))) return it;
                        break;
                }
            }
            return null;
        }

        #endregion

        #region 字体相关

        internal bool HasEmoji = false;
        internal CacheFont[] cache_font = new CacheFont[0];
        internal int selectionStart = 0, selectionStartTemp = 0, selectionLength = 0;
        /// <summary>
        /// 所选文本的起点
        /// </summary>
        [Browsable(false), DefaultValue(0)]
        public int SelectionStart
        {
            get => selectionStart;
            set
            {
                if (SetSelectionStart(value)) Invalidate();
            }
        }

        internal bool SetSelectionStart(int value)
        {
            bool r = false;
            if (value < 0) value = 0;
            else if (value > 0)
            {
                if (cache_font == null) value = 0;
                else if (value > cache_font.Length) value = cache_font.Length;
            }
            if (selectionStart == value) return false;

            selectionStart = selectionStartTemp = value;
            return r;
        }

        /// <summary>
        /// 所选文本的长度
        /// </summary>
        [Browsable(false), DefaultValue(0)]
        public int SelectionLength
        {
            get => selectionLength;
            set
            {
                if (SetSelectionLength(value)) Invalidate();
            }
        }

        internal bool SetSelectionLength(int value)
        {
            if (selectionLength == value) return false;
            selectionLength = value;
            return true;
        }

        #endregion

        internal ConcurrentDictionary<string, Image> image_cache = new ConcurrentDictionary<string, Image>();

        #region 设置

        public TextChatItem SetID(string? value)
        {
            ID = value;
            return this;
        }

        public TextChatItem SetName(string? value)
        {
            _name = value;
            return this;
        }

        public TextChatItem SetIcon(Image? img)
        {
            _icon = img;
            return this;
        }

        public TextChatItem SetLoading(bool value = true)
        {
            loading = value;
            return this;
        }

        public TextChatItem SetMe(bool value = true)
        {
            Me = value;
            return this;
        }

        public TextChatItem SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        public TextChatItem SetTime(DateTime value)
        {
            if (value.ToString("yyyyMMdd") == DateTime.Now.ToString("yyyyMMdd")) Time = value.ToString("HH:mm:ss");
            else Time = value.ToString("yyyy-MM-dd HH:mm:ss");
            return this;
        }
        public TextChatItem SetTime(string? value)
        {
            Time = value;
            return this;
        }

        #endregion

        public void DisposeCache()
        {
            if (image_cache.Count == 0) return;
            foreach (var it in image_cache.Keys)
            {
                if (image_cache.TryRemove(it, out var bmp)) bmp.Dispose();
            }
        }

        public override void Dispose()
        {
            DisposeCache();
            base.Dispose();
        }
    }
    public class ImageChatItem : IChatItem
    {
        public ImageChatItem(int w, int h)
        {
            Width = w;
            Height = h;
        }
        public ImageChatItem(Image image)
        {
            _image = image;
            Width = image.Width;
            Height = image.Height;
            IsGIF = Helper.IsGIF(image);
        }
        public ImageChatItem(int w, int h, Image icon, string name) : this(w, h)
        {
            _name = name;
            _icon = icon;
        }
        public ImageChatItem(Image image, Image icon, string name) : this(image)
        {
            _name = name;
            _icon = icon;
        }

        /// <summary>
        /// ID
        /// </summary>
        [Description("ID"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? ID { get; set; }

        /// <summary>
        /// 本人
        /// </summary>
        [Description("本人"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Me { get; set; }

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

        #region 内容

        Image? _image;
        /// <summary>
        /// 图片
        /// </summary>
        [Description("图片"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? Image
        {
            get => _image;
            set
            {
                if (_image == value) return;
                _image = value;
                IsGIF = Helper.IsGIF(value);
                Invalidates();
            }
        }

        /// <summary>
        /// 图片宽度
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// 图片高度
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// 是否是GIF
        /// </summary>
        public bool IsGIF { get; private set; }

        #endregion

        AnimationTask? task;
        bool loading;
        internal float LineWidth = 6, LineAngle = 0;
        public bool Loading
        {
            get => loading;
            set
            {
                if (loading == value) return;
                loading = value;
                task?.Dispose();
                task = null;
                if (PARENT == null) return;
                if (value)
                {
                    bool ProgState = false;
                    task = new AnimationTask(PARENT, () =>
                    {
                        Animation(ref ProgState);
                        Invalidate();
                        return true;
                    }, 10);
                }
                else PARENT.Invalidate();
            }
        }

        internal void InitLoading()
        {
            if (loading && task == null)
            {
                if (PARENT == null) return;
                bool ProgState = false;
                task = new AnimationTask(PARENT, () =>
                {
                    Animation(ref ProgState);
                    Invalidate();
                    return true;
                }, 10);
            }
        }

        void Animation(ref bool ProgState)
        {
            if (ProgState)
            {
                LineAngle = LineAngle.Calculate(9F);
                LineWidth = LineWidth.Calculate(0.6F);
                if (LineWidth > 75) ProgState = false;
            }
            else
            {
                LineAngle = LineAngle.Calculate(9.6F);
                LineWidth = LineWidth.Calculate(-0.6F);
                if (LineWidth < 6) ProgState = true;
            }
            if (LineAngle >= 360) LineAngle = 0;
        }

        #region 布局

        internal int SetRect(Rectangle _rect, int y, Canvas g, Font font, Size msglen, int gap, int spilt, int spilt2, int image_size, bool iconLess = false)
        {
            if (string.IsNullOrEmpty(_name))
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height);
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_icon.Y, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_read = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, msglen.Width, msglen.Height);
                }
            }
            else
            {
                rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, msglen.Height + gap);
                var size_name = g.MeasureString(_name, font).Width;
                if (Me)
                {
                    if (iconLess) rect_icon = new Rectangle(rect.Right, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.Right - gap - image_size, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.X - spilt - msglen.Width + msglen.Width - size_name, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_icon.X - spilt - msglen.Width, rect_name.Bottom, msglen.Width, msglen.Height);
                }
                else
                {
                    if (iconLess) rect_icon = new Rectangle(0, rect.Y, 0, 0);
                    else rect_icon = new Rectangle(rect.X + gap, rect.Y, image_size, image_size);
                    rect_name = new Rectangle(rect_icon.Right + spilt, rect_icon.Y, size_name, gap);
                    rect_read = new Rectangle(rect_name.X, rect_name.Bottom, msglen.Width, msglen.Height);
                }
            }
            rect_content = new Rectangle(rect_read.X + spilt, rect_read.Y + spilt, msglen.Width - spilt2, msglen.Height - spilt2);
            return rect.Height;
        }

        internal Rectangle rect_read { get; set; }
        internal Rectangle rect_name { get; set; }
        internal Rectangle rect_content { get; set; }
        internal Rectangle rect_icon { get; set; }

        #endregion

        #region 设置

        public ImageChatItem SetID(string? value)
        {
            ID = value;
            return this;
        }

        public ImageChatItem SetName(string? value)
        {
            _name = value;
            return this;
        }

        public ImageChatItem SetIcon(Image? img)
        {
            _icon = img;
            return this;
        }

        public ImageChatItem SetLoading(bool value = true)
        {
            loading = value;
            return this;
        }

        public ImageChatItem SetMe(bool value = true)
        {
            Me = value;
            return this;
        }

        public ImageChatItem SetImage(Image? value)
        {
            _image = value;
            IsGIF = Helper.IsGIF(value);
            if (_image == null) return this;
            Width = _image.Width;
            Height = _image.Height;
            return this;
        }

        public ImageChatItem SetSize(int w, int h)
        {
            Width = w;
            Height = h;
            return this;
        }

        public ImageChatItem SetSizeRatio(float value)
        {
            Width = (int)(Width * value);
            Height = (int)(Height * value);
            return this;
        }

        public ImageChatItem SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #endregion
    }
    public class TipChatItem : IChatItem
    {
        public TipChatItem(DateTime time)
        {
            _text = time.ToString("HH:mm");
            TextFull = time.ToString(Localization.Get("Chat.TipDateFormat", "yyyy年M月d日 dddd HH:mm"));
            TextTmp = _text;
        }
        public TipChatItem(DateTime time, string f)
        {
            _text = time.ToString(f);
            TextTmp = _text;
        }
        public TipChatItem(DateTime time, string f, string f_full)
        {
            _text = time.ToString(f);
            TextFull = time.ToString(f_full);
            TextTmp = _text;
        }
        public TipChatItem(string text)
        {
            _text = text;
            TextTmp = _text;
        }
        public TipChatItem(string text, string textFull)
        {
            _text = text;
            TextFull = textFull;
            TextTmp = _text;
        }

        /// <summary>
        /// ID
        /// </summary>
        [Description("ID"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? ID { get; set; }

        string _text;
        /// <summary>
        /// 文本
        /// </summary>
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance))]
        public string Text
        {
            get => _text;
            set
            {
                if (_text == value) return;
                _text = value;
                Invalidates();
            }
        }

        /// <summary>
        /// 完整文本
        /// </summary>
        [Description("完整文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? TextFull { get; set; }

        /// <summary>
        /// 文本颜色
        /// </summary>
        [Description("文本颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? Fore { get; set; }

        /// <summary>
        /// 悬浮态
        /// </summary>
        internal bool Hover { get; set; }

        internal bool SetHover(bool value)
        {
            if (Hover == value) return false;
            Hover = value;
            return true;
        }

        internal string TextTmp { get; set; }

        #region 布局

        internal int SetRect(Rectangle _rect, int y, Canvas g, Font font, int h, int spilt, bool showFull)
        {
            TextTmp = showFull ? (TextFull ?? Text) : Text;
            var size = g.MeasureText(TextTmp, font);
            int sw = size.Width + spilt, sh = size.Height + spilt;
            rect = new Rectangle(_rect.X, _rect.Y + y, _rect.Width, h);
            rect_text = new Rectangle(rect.X + (rect.Width - sw) / 2, rect.Y + (rect.Height - sh) / 2, sw, sh);
            return rect.Height;
        }

        internal Rectangle rect_text { get; set; }

        internal bool ContainsRead(int x, int y, int sx, int sy) => TextFull != null && rect_text.Contains(new Point(x + sx, y + sy));

        #endregion

        #region 设置

        public TipChatItem SetID(string? value)
        {
            ID = value;
            return this;
        }

        public TipChatItem SetText(string value)
        {
            _text = value;
            return this;
        }

        public TipChatItem SetFore(Color? value)
        {
            Fore = value;
            return this;
        }

        public TipChatItem SetTextFull(string value)
        {
            TextFull = value;
            return this;
        }

        public TipChatItem SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #endregion
    }

    public abstract class IChatItem : IDisposable
    {
        public IChatItem() { }

        /// <summary>
        /// 用户定义数据
        /// </summary>
        [Description("用户定义数据"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? Tag { get; set; }

        public void Invalidate() => PARENT?.Invalidate();
        public void Invalidates() => PARENT?.LoadLayout(true);

        internal bool show { get; set; }

        public ChatList? PARENT { get; set; }

        public Rectangle rect { get; set; }

        public bool Contains(Point point, int x, int y) => rect.Contains(new Point(point.X + x, point.Y + y));

        public virtual void Dispose()
        {
        }
    }

    internal class CacheFont
    {
        public CacheFont(int index, string _text, bool _emoji, int _width, GraphemeSplitter.STRE_TYPE Type)
        {
            i = index;
            text = _text;
            emoji = _emoji;
            width = _width;
            type = Type;
            if (text == "\n" || text == "\r\n")
            {
                ret = true;
                hide = true;
            }
            else if (text == " " || text == "\t") space = true;
            else if (text == "\r") hide = true;
        }
        public int i { get; set; }
        public int line { get; set; }
        public string text { get; set; }

        Rectangle _rect;
        public Rectangle rect
        {
            get => _rect;
            set { _rect = value; }
        }
        internal void SetOffset(int x, int y) => _rect.Offset(x, y);

        public bool ret { get; set; }
        public bool hide { get; set; }
        public bool space { get; set; }

        public bool emoji { get; set; }
        public int width { get; set; }

        public override string ToString() => text;

        public GraphemeSplitter.STRE_TYPE type { get; set; }
        public int? imageHeight { get; set; }

        public CacheFont SetImageHeight(int? value)
        {
            imageHeight = value;
            return this;
        }
    }
}