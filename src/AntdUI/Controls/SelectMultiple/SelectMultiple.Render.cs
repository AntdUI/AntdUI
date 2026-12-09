// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// SelectMultiple 标签信息
    /// </summary>
    public class SelectTagItem
    {
        internal SelectTagItem(int index, object? value, string text, SelectItem? style, bool deletable)
        {
            Index = index;
            Value = value;
            Text = text;
            Style = style;
            Deletable = deletable;
        }

        /// <summary>
        /// 序号 (溢出占位为 -1)
        /// </summary>
        public int Index { get; private set; }

        /// <summary>
        /// 数值
        /// </summary>
        public object? Value { get; private set; }

        /// <summary>
        /// 显示文本
        /// </summary>
        public string Text { get; internal set; }

        /// <summary>
        /// 是否溢出占位
        /// </summary>
        public bool IsOverflow => Index < 0;

        /// <summary>
        /// 溢出的隐藏数量
        /// </summary>
        public int OverflowCount { get; internal set; }

        /// <summary>
        /// 是否可删除
        /// </summary>
        public bool Deletable { get; internal set; }

        /// <summary>
        /// 标签区域
        /// </summary>
        public Rectangle Rect { get; internal set; }

        /// <summary>
        /// 文本区域
        /// </summary>
        public Rectangle RectText { get; internal set; }

        /// <summary>
        /// 关闭图标区域
        /// </summary>
        public Rectangle RectClose { get; internal set; }

        /// <summary>
        /// 对应下拉选项样式
        /// </summary>
        public SelectItem? Style { get; private set; }

        internal int Row { get; set; }

        internal bool Ellipsis { get; set; }
    }

    /// <summary>
    /// 标签渲染事件参数
    /// </summary>
    public class TagDrawEventArgs : DrawEventArgs
    {
        public TagDrawEventArgs(Canvas canvas, SelectTagItem item) : base(canvas, item.Rect)
        {
            Item = item;
        }

        /// <summary>
        /// 标签信息
        /// </summary>
        public SelectTagItem Item { get; private set; }

        /// <summary>
        /// 文字颜色
        /// </summary>
        public Color? Fore { get; set; }

        /// <summary>
        /// 背景颜色
        /// </summary>
        public Color? Back { get; set; }

        /// <summary>
        /// 字体
        /// </summary>
        public Font? Font { get; set; }

        /// <summary>
        /// 是否已外部处理渲染
        /// </summary>
        public bool Handled { get; set; }

        #region 设置

        public TagDrawEventArgs SetHandled(bool value = true)
        {
            Handled = value;
            return this;
        }
        public TagDrawEventArgs SetFore(Color? value)
        {
            Fore = value;
            return this;
        }
        public TagDrawEventArgs SetBack(Color? value)
        {
            Back = value;
            return this;
        }
        public TagDrawEventArgs SetFont(Font? value)
        {
            Font = value;
            return this;
        }

        #endregion
    }

    public delegate void TagDrawEventHandler(object sender, TagDrawEventArgs e);

    partial class SelectMultiple
    {
        #region 标签渲染

        readonly FormatFlags sf_tag = FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.NoWrap,
            sf_tag_ellipsis = FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.NoWrapEllipsis;

        /// <summary>
        /// 标签尺寸
        /// </summary>
        internal struct TagMetrics
        {
            /// <summary>
            /// 标签之间间距
            /// </summary>
            public int Gap;
            /// <summary>
            /// 标签高度
            /// </summary>
            public int Height;
            /// <summary>
            /// 文本左右内边距
            /// </summary>
            public int PadX;
            /// <summary>
            /// 关闭图标与文本的间距
            /// </summary>
            public int PadClose;
            /// <summary>
            /// 关闭图标大小
            /// </summary>
            public int CloseSize;
            /// <summary>
            /// 圆角
            /// </summary>
            public float Radius;

            public bool IsEmpty => Height <= 0;
        }

        readonly List<SelectTagItem> tag_items = new List<SelectTagItem>(8);
        readonly ITaskOpacity hover_close;
        SelectTagItem? tag_overflow;
        TagMetrics tag_metrics;
        int tag_rows = 1;
        int tag_del = -1;
        int tag_hover = -1;

        TagMetrics GetTagMetrics(int font_height, int box_height, int max_height = 0)
        {
            var dpi = Dpi;
            var m = new TagMetrics();
            m.Gap = (int)Math.Round(Math.Max(1, Gap) * dpi);
            // 默认标签高 = 文本高 + 上下各 (间距 * .75)，在 40 高的输入框内正好留出一个间距的上下边距
            int pad = Math.Max(1, (int)Math.Round(m.Gap * .75F));
            int height = tagHeight.HasValue && tagHeight.Value > 0 ? (int)Math.Round(tagHeight.Value * dpi) : font_height + pad * 2;
            if (height < font_height) height = font_height;
            if (max_height > 0 && height > max_height) height = Math.Max(font_height, max_height);
            // 不能撑满整个内容区，至少保留 1px 边距
            if (box_height > 2 && height > box_height - 2) height = box_height - 2;
            if (height < 1) height = 1;
            m.Height = height;
            m.PadX = (int)Math.Round(Math.Max(0, tagPadding) * dpi);
            m.PadClose = Math.Max(1, (int)Math.Round(m.PadX / 2F));
            int close = (int)Math.Round(height / 2F);
            if (close > height) close = height;
            if (close < (int)Math.Round(6 * dpi)) close = (int)Math.Round(6 * dpi);
            m.CloseSize = close;
            m.Radius = tagRadius < 0 ? height / 2F : Math.Min(tagRadius * dpi, height / 2F);
            return m;
        }

        /// <summary>
        /// 命中关闭图标
        /// </summary>
        SelectTagItem? HitTagClose(int x, int y)
        {
            foreach (var it in tag_items)
            {
                if (it.Deletable && it.RectClose.Width > 0 && it.RectClose.Height > 0 && it.RectClose.Contains(x, y)) return it;
            }
            return null;
        }

        #endregion

        #region 标签布局

        /// <summary>
        /// 本次的标签内容区（Input 传入的可用区域）
        /// </summary>
        Rectangle tag_box;
        /// <summary>
        /// 布局时使用的右边界锚点（图标左边缘或内容区右边缘），用于校验是否需要重排
        /// </summary>
        int tag_anchor = int.MinValue;
        /// <summary>
        /// 搜索文本是否独占一行
        /// </summary>
        bool text_own_row;

        // 始终参与布局：选中值清空时也要清理旧的标签缓存
        protected override bool HasLeft() => true;

        protected override int[] UseLeft(Rectangle rect, int font_height)
        {
            tag_box = rect;
            if (selectedValue.Length == 0)
            {
                tag_items.Clear();
                tag_overflow = null;
                tag_rows = 0;
                text_own_row = false;
                tag_anchor = rect_r.Width > 0 ? rect_r.Left : rect.Right;
                tag_metrics = GetTagMetrics(font_height, 0);
                // 空值时也要复位高度，否则清空标签后会留下多行时的高个子
                SyncAutoHeight();
                return new int[] { 0, 0 };
            }
            return this.GDI(g => LayoutTags(g, rect, font_height));
        }

        int[] LayoutTags(Canvas g, Rectangle rect, int font_height)
        {
            tag_items.Clear();
            tag_overflow = null;
            tag_rows = 1;
            text_own_row = false;
            if (tag_hover >= selectedValue.Length) tag_hover = -1;

            // AutoHeight 的高度由标签撑开，标签高不随当前内容区收缩（否则单行时标签会被压扁）
            var m = tag_metrics = GetTagMetrics(font_height, AutoHeight ? 0 : rect.Height);
            int gap = m.Gap;
            if (m.IsEmpty || rect.Width <= 0 || rect.Height <= 0)
            {
                tag_anchor = rect_r.Width > 0 ? rect_r.Left : rect.Right;
                return new int[] { 0, 0 };
            }
            // 为搜索光标预留的最小宽度（禁止输入时不预留）
            // AutoHeight 只需能容下光标本身，否则一整行标签明明放得下也会被挤出一行空白
            int min_text = BanInput
                ? 0
                : (AutoHeight ? Math.Max(gap * 2, (int)Math.Round(font_height * .5F)) : (int)Math.Round(font_height * 1.5F));

            #region 计算左右边界

            // 右侧图标（下拉箭头 / 清除）的位置由 Input 在 UseLeft 之后才确定，
            // 这里优先采用上一次布局得到的图标位置；首次布局先估算，绘制前会自动校正重排
            bool has_icon = rect_r.Width > 0 && rect_r.Height > 0;
            int icon_size = (int)(font_height * (IconRatioRight ?? IconRatio)),
                icon_gap = (int)(font_height * IconGap),
                icon_pad = (int)(font_height * PaddGap);
            int right = has_icon ? rect_r.Left - gap : rect.Right - gap;
            tag_anchor = has_icon ? rect_r.Left : rect.Right;
            if (!has_icon && HasSuffix && (AllowClear || ShowIcon))
            {
                // 估算：图标右边缘距内容区右边 icon_pad，图标前再留一个 gap
                int estimate = rect.Right + icon_gap - icon_pad - icon_size;
                if (estimate < right) right = estimate - gap;
                tag_anchor = estimate;
            }
            bool has_prefix = HasPrefix || PrefixText != null;
            int left = rect.X + (has_prefix ? 0 : gap);
            if (right - left < m.Height)
            {
                right = rect.Right;
                tag_anchor = rect.Right;
            }
            int avail = right - left;
            if (avail <= 0) return new int[] { 0, 0 };

            #endregion

            int total = selectedValue.Length,
                limit = MaxTagCount > 0 && MaxTagCount < total ? MaxTagCount : total,
                hidden = total - limit,
                max_rows = AutoHeight ? int.MaxValue : Math.Max(1, (rect.Height + gap) / (m.Height + gap));
            // 固定高度多行时收敛标签高度，保证每行上下都留出一个间距
            if (!AutoHeight && (!tagHeight.HasValue || tagHeight.Value <= 0) && max_rows > 1)
            {
                int cap = (rect.Height - (max_rows + 1) * gap) / max_rows;
                if (cap < m.Height) m = tag_metrics = GetTagMetrics(font_height, rect.Height, cap);
            }
            int row_h = m.Height + gap;
            var styles = BuildStyles();
            int x = left, row = 0;

            for (int i = 0; i < limit; i++)
            {
                var value = selectedValue[i];
                SelectItem? style = null;
                if (value != null) styles.TryGetValue(value, out style);

                string text = style == null ? (value?.ToString() ?? string.Empty) : style.Text;
                if (MaxTagTextLength > 0 && text.Length > MaxTagTextLength) text = text.Substring(0, MaxTagTextLength) + "…";
                bool deletable = CanDelete && Enabled && !ReadOnly && (style == null || style.Enable);

                int chrome = deletable ? m.PadX + m.PadClose + m.CloseSize + m.PadClose : m.PadX * 2,
                    text_width = g.MeasureString(text, Font).Width,
                    width = text_width + chrome;

                if (x + width > right && x > left)
                {
                    // 放不下：换行或折叠
                    if (row + 1 < max_rows)
                    {
                        row++;
                        x = left;
                    }
                    else
                    {
                        hidden = total - i;
                        break;
                    }
                }

                // 单个标签超出可用宽度：压缩文本
                bool ellipsis = false;
                if (width > avail)
                {
                    // 行内只有它一个且空间允许时，再让出一段给搜索光标（含标签后的间距）
                    int max_width = avail;
                    if (min_text > 0 && x == left && avail - min_text - gap >= chrome + font_height * 2) max_width = avail - min_text - gap;
                    text_width = Math.Max(0, max_width - chrome);
                    width = max_width;
                    ellipsis = true;
                }

                var item = new SelectTagItem(i, value, text, style, deletable)
                {
                    Row = row,
                    Ellipsis = ellipsis,
                    Rect = new Rectangle(x, row * row_h, width, m.Height)
                };
                SetTagRects(item, m, text_width, deletable);
                tag_items.Add(item);
                x += width + gap;
            }

            #region 溢出占位与输入预留

            PlaceOverflow(ref hidden, ref x, row, left, right, avail, gap, m, g);

            if (min_text > 0 && right - x < min_text)
            {
                if (AutoHeight || row + 1 < max_rows)
                {
                    // 还有行可用：文本独占一行，不再折叠标签
                    text_own_row = true;
                }
                else
                {
                    // 固定高度：回收当前行标签直到能放下光标；至少保留一个可见标签
                    int lastRowCount = 0;
                    foreach (var it in tag_items) if (it.Row == row) lastRowCount++;
                    while (right - x < min_text && (tag_overflow != null || lastRowCount > 1) && lastRowCount > 0)
                    {
                        var last = tag_items[tag_items.Count - 1];
                        if (last.Row != row) break;
                        tag_items.RemoveAt(tag_items.Count - 1);
                        hidden++;
                        lastRowCount--;
                        x = last.Rect.X;
                        PlaceOverflow(ref hidden, ref x, row, left, right, avail, gap, m, g);
                    }
                }
            }

            #endregion

            #region 垂直居中

            tag_rows = row + 1;
            // 光标独占一行时也算一整行，保证每增加一行的高度差恒定 = 标签高 + 间距
            int block_height = tag_rows * m.Height + (tag_rows - 1) * gap;
            if (text_own_row) block_height += row_h;
            int y0 = rect.Y + Math.Max(0, (rect.Height - block_height) / 2);
            foreach (var it in tag_items) OffsetTag(it, y0);
            if (tag_overflow != null) OffsetTag(tag_overflow, y0);

            int ux = x - rect.X, uy;
            if (text_own_row)
            {
                // 文本独占一行：输入框落在标签块下方那一行的垂直中心
                ux = 0;
                int center = y0 + tag_rows * row_h + m.Height / 2;
                uy = center * 2 - rect.Y * 2 - rect.Height;
            }
            else
            {
                // 与最后一行标签垂直对齐
                uy = (tag_rows - 1) * row_h;
            }
            // Input 在应用 ux 之后还会再补一段文本内边距（有前缀时已包含在 hasx 里），
            // 这里先扣掉，保证光标紧贴最后一个标签，间距与标签之间保持一致
            if (ux > 0)
            {
                int text_inset = (HasPrefix || PrefixText != null) ? 0 : (int)(CaretInfo.Height * PaddGap);
                ux -= text_inset;
            }
            if (ux < 0) ux = 0;
            if (uy < 0) uy = 0;
            return new int[] { ux, uy };

            #endregion
        }

        /// <summary>
        /// 放置（或重排）溢出占位 +N，放不下时继续回收当前行标签
        /// </summary>
        void PlaceOverflow(ref int hidden, ref int x, int row, int left, int right, int avail, int gap, TagMetrics m, Canvas g)
        {
            if (hidden <= 0)
            {
                tag_overflow = null;
                return;
            }
            string text = FormatTagPlaceholder(hidden);
            int width = g.MeasureString(text, Font).Width + m.PadX * 2;
            while (x + width > right && x > left && tag_items.Count > 0 && tag_items[tag_items.Count - 1].Row == row)
            {
                var last = tag_items[tag_items.Count - 1];
                tag_items.RemoveAt(tag_items.Count - 1);
                hidden++;
                x = last.Rect.X;
                text = FormatTagPlaceholder(hidden);
                width = g.MeasureString(text, Font).Width + m.PadX * 2;
            }
            bool ellipsis = false;
            if (width > right - x)
            {
                width = Math.Max(0, right - x);
                ellipsis = true;
            }
            if (width > avail) width = avail;
            tag_overflow = new SelectTagItem(-1, null, text, null, false)
            {
                OverflowCount = hidden,
                Row = row,
                Ellipsis = ellipsis,
                Rect = new Rectangle(x, row * (m.Height + gap), width, m.Height)
            };
            SetTagRects(tag_overflow, m, Math.Max(0, width - m.PadX * 2), false);
            x += width + gap;
        }

        static void SetTagRects(SelectTagItem item, TagMetrics m, int text_width, bool deletable)
        {
            var rect = item.Rect;
            item.RectText = new Rectangle(rect.X + m.PadX, rect.Y, text_width, m.Height);
            item.RectClose = deletable
                ? new Rectangle(rect.X + m.PadX + text_width + m.PadClose, rect.Y + (m.Height - m.CloseSize) / 2, m.CloseSize, m.CloseSize)
                : Rectangle.Empty;
        }

        static void OffsetTag(SelectTagItem item, int y)
        {
            if (y == 0) return;
            item.Rect = new Rectangle(item.Rect.X, item.Rect.Y + y, item.Rect.Width, item.Rect.Height);
            item.RectText = new Rectangle(item.RectText.X, item.RectText.Y + y, item.RectText.Width, item.RectText.Height);
            if (item.RectClose.Height > 0) item.RectClose = new Rectangle(item.RectClose.X, item.RectClose.Y + y, item.RectClose.Width, item.RectClose.Height);
        }

        string FormatTagPlaceholder(int count)
        {
            var format = TagPlaceholder;
            if (string.IsNullOrEmpty(format)) return "+" + count;
            return format.Replace("{0}", count.ToString());
        }

        /// <summary>
        /// 已选值对应的下拉选项样式
        /// </summary>
        Dictionary<object, SelectItem> BuildStyles()
        {
            var result = new Dictionary<object, SelectItem>(selectedValue.Length);
            if (items == null || items.Count == 0) return result;
            var selected = new HashSet<object>();
            foreach (var it in selectedValue)
            {
                if (it != null) selected.Add(it);
            }
            if (selected.Count == 0) return result;
            foreach (var it in items)
            {
                if (it is SelectItem item && item.Tag != null && selected.Contains(item.Tag)) result[item.Tag] = item;
            }
            return result;
        }

        protected override void UseLeftAutoHeight(int height, int y) => SyncAutoHeight();

        /// <summary>
        /// 按标签行数同步控件高度（仅 AutoHeight）
        /// </summary>
        void SyncAutoHeight()
        {
            if (!AutoHeight || tag_metrics.IsEmpty) return;
            int gap = tag_metrics.Gap, tag_h = tag_metrics.Height;
            // 空值也按一行算，避免选中第一个标签时高度跳变
            int rows = tag_rows > 0 ? tag_rows : 1;
            // 内容高 = 上下各一个间距 + 各行标签高 + 行间距；光标独占一行时再多一整行
            // 上下留的间距与横向标签间距一致（Gap），保证 x/y 边距视觉统一
            int need = rows * tag_h + (rows + 1) * gap;
            if (text_own_row) need += tag_h + gap;
            // 边框 / 内边距占用与高度无关，单行时不应被撑高
            int chrome = Height - tag_box.Height;
            if (chrome < 0) chrome = 0;
            int h = need + chrome;
            if (Height == h) return;
            Height = h;
            subForm?.SizeChange();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // 右侧图标的最终位置在布局之后才确定，若与布局时的锚点不一致则重排一次
            if (selectedValue.Length > 0)
            {
                int anchor = rect_r.Width > 0 ? rect_r.Left : tag_box.Right;
                if (anchor != tag_anchor) CalculateRect();
            }
            base.OnPaint(e);
        }

        #endregion

        #region 标签绘制

        protected override void PaintOtherBor(Canvas g, Rectangle rect_read, float radius, Color back, Color borderColor, Color borderActive)
        {
            if (tag_items.Count == 0 && tag_overflow == null) return;
            var m = tag_metrics;
            if (m.IsEmpty) return;

            Color fore, tag_back, tag_border;
            if (Enabled)
            {
                fore = TagFore ?? Colour.Text.Get(ColorScheme, nameof(SelectMultiple), Name);
                tag_back = TagBack ?? Colour.FillSecondary.Get(ColorScheme, nameof(SelectMultiple), Name);
                tag_border = TagBorderColor ?? Colour.BorderColor.Get(ColorScheme, nameof(SelectMultiple), Name);
            }
            else
            {
                fore = Colour.TextQuaternary.Get(ColorScheme, nameof(SelectMultiple), Name);
                tag_back = Colour.FillTertiary.Get(ColorScheme, nameof(SelectMultiple), Name);
                tag_border = Colour.BorderColorDisable.Get(ColorScheme, nameof(SelectMultiple), Name);
            }

            string close_svg = TagCloseSvg ?? SvgDb.IcoErrorGhost;

            foreach (var it in tag_items) PaintTag(g, it, m, fore, tag_back, tag_border, close_svg);
            if (tag_overflow != null) PaintTag(g, tag_overflow, m, fore, tag_back, tag_border, close_svg);
        }

        void PaintTag(Canvas g, SelectTagItem it, TagMetrics m, Color fore, Color tag_back, Color tag_border, string close_svg)
        {
            Color? _fore = null, _back = null;
            Font? _font = null;
            var style = it.Style;
            if (style != null)
            {
                if (style.TagFore.HasValue) _fore = style.TagFore.Value;
                if (style.TagBack.HasValue) _back = style.TagBack.Value;
            }

            if (OnDrawTag(g, it, out var out_fore, out var out_back, out var out_font)) return;
            if (out_fore.HasValue) _fore = out_fore.Value;
            if (out_back.HasValue) _back = out_back.Value;
            _font = out_font;

            var color_fore = _fore ?? fore;
            var color_back = _back ?? tag_back;
            var font = _font ?? Font;

            using (var path = it.Rect.RoundPath(m.Radius))
            {
                if (style != null && style.TagBackExtend != null)
                {
                    using (var brush = style.TagBackExtend.BrushEx(it.Rect, color_back)) g.Fill(brush, path);
                }
                else g.Fill(color_back, path);

                if (TagBordered)
                {
                    using (var brush = new SolidBrush(TagBorderColor ?? _fore ?? tag_border))
                    {
                        g.DrawBorder(brush, Dpi, path);
                    }
                }
            }

            if (it.Deletable && it.RectClose.Width > 0 && it.RectClose.Height > 0)
            {
                g.PaintIconCore(it.RectClose, close_svg, GetCloseColor(it.Index), .82F);
            }

            g.String(it.Text, font, color_fore, it.RectText, it.Ellipsis ? sf_tag_ellipsis : sf_tag);
        }

        Color GetCloseColor(int index)
        {
            if (!Enabled) return Colour.TextQuaternary.Get(ColorScheme, nameof(SelectMultiple), Name);
            var base_color = Colour.TextTertiary.Get(ColorScheme, nameof(SelectMultiple), Name);
            if (index != tag_hover) return base_color;
            var value = hover_close.Value;
            if (value <= 0) return base_color;
            return Helper.ToColor(base_color.A + value, Colour.Text.Get(ColorScheme, nameof(SelectMultiple), Name));
        }

        #endregion
    }
}
