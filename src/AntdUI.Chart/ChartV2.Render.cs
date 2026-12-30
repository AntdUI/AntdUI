// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AntdUI
{
    /// <summary>
    /// Chart V2 渲染：布局、标题、图例、提示框
    /// </summary>
    public partial class ChartV2
    {
        #region 布局与调度

        internal void RenderChart(Canvas g, Rectangle rect)
        {
            canvasRect = rect;
            if (option.Background.HasValue) g.Fill(option.Background.Value, rect);
            float anim = animProgress;
            var content = new RectangleF(rect.X + Padding.Left * Dpi, rect.Y + Padding.Top * Dpi,
                Math.Max(1, rect.Width - (Padding.Left + Padding.Right) * Dpi), Math.Max(1, rect.Height - (Padding.Top + Padding.Bottom) * Dpi));

            var cart = new List<ChartSeries>();
            var pies = new List<ChartSeries>();
            var funnels = new List<ChartSeries>();
            var radars = new List<ChartSeries>();
            var polars = new List<ChartSeries>();
            for (int i = 0; i < option.Series.Count; i++)
            {
                var s = option.Series[i];
                if (!s.Selected) continue;
                switch (s.Type)
                {
                    case ChartSeriesType.Line:
                    case ChartSeriesType.Scatter:
                        if (IsPolar(s, option)) polars.Add(s); else cart.Add(s);
                        break;
                    case ChartSeriesType.Bar:
                        if (IsPolar(s, option)) polars.Add(s); else cart.Add(s);
                        break;
                    case ChartSeriesType.Pie: pies.Add(s); break;
                    case ChartSeriesType.Funnel: funnels.Add(s); break;
                    case ChartSeriesType.Radar: radars.Add(s); break;
                }
            }

            // 标题
            if (option.Title != null && option.Title.Show && (!string.IsNullOrEmpty(option.Title.Text) || !string.IsNullOrEmpty(option.Title.Subtext)) && content.Height > 10)
            {
                float top, bottom;
                DrawTitle(g, option.Title, content, out top, out bottom);
                if (top > 0) { content.Y += top; content.Height = Math.Max(1, content.Height - top); }
                if (bottom > 0) content.Height = Math.Max(1, content.Height - bottom);
            }

            // 图例
            var legend = option.Legend;
            if (legend != null && legend.Show && option.Series.Count > 0) DrawLegendLayout(g, legend, ref content);

            // 各坐标系分配区域
            int families = (cart.Count > 0 ? 1 : 0) + (pies.Count > 0 ? 1 : 0) + (funnels.Count > 0 ? 1 : 0) + (radars.Count > 0 ? 1 : 0) + (polars.Count > 0 ? 1 : 0);
            if (families == 0)
            {
                if (option.Series.Count > 0)
                    DrawText(g, "无数据显示", new ChartTextStyle(12) { Color = Style.Get(Colour.TextQuaternary) }, content, ChartAlign.Center);
                return;
            }
            float w = content.Width / families;
            float x = content.X;
            if (cart.Count > 0)
            {
                RenderCartesian(g, new RectangleF(x, content.Y, w, content.Height), cart, anim);
                x += w;
            }
            if (pies.Count > 0) { RenderPie(g, new RectangleF(x, content.Y, w, content.Height), pies, anim); x += w; }
            if (funnels.Count > 0) { RenderFunnel(g, new RectangleF(x, content.Y, w, content.Height), funnels, anim); x += w; }
            if (radars.Count > 0) { RenderRadar(g, new RectangleF(x, content.Y, w, content.Height), radars, anim); x += w; }
            if (polars.Count > 0) RenderPolar(g, new RectangleF(x, content.Y, w, content.Height), polars, anim);

            // 滚动条（dataZoom slider）
            if (cart.Count == 0) ScrollBar.EnabledX = false;
            if (ScrollBar.EnabledX && ScrollBar.ShowX) ScrollBar.Paint(g);
        }

        #endregion

        #region 标题

        /// <summary>
        /// 绘制标题（默认水平居中置顶，padding 5），返回纵向占用空间
        /// </summary>
        void DrawTitle(Canvas g, ChartTitle title, RectangleF content, out float topConsumed, out float bottomConsumed)
        {
            topConsumed = 0F; bottomConsumed = 0F;
            float dpi = Dpi;
            bool hasText = !string.IsNullOrEmpty(title.Text), hasSub = !string.IsNullOrEmpty(title.Subtext);
            if (!hasText && !hasSub) return;
            float pad = title.Padding * dpi, gap = title.ItemGap * dpi;

            var textStyle = title.TextStyle;
            var subStyle = title.SubtextStyle;
            string[] textLines = hasText ? title.Text!.Split('\n') : new string[0];
            string[] subLines = hasSub ? title.Subtext!.Split('\n') : new string[0];
            float textLineH = textStyle.LineHeight > 0 ? textStyle.LineHeight * dpi : Math.Max(1F, MeasureText(g, "Ag", textStyle).Height);
            float subLineH = subStyle.LineHeight > 0 ? subStyle.LineHeight * dpi : Math.Max(1F, MeasureText(g, "Ag", subStyle).Height);

            float textW = 0F, subW = 0F;
            foreach (var line in textLines) textW = Math.Max(textW, MeasureText(g, line, textStyle).Width);
            foreach (var line in subLines) subW = Math.Max(subW, MeasureText(g, line, subStyle).Width);
            float innerW = Math.Max(textW, subW) + 4F;
            float innerH = textLines.Length * textLineH + subLines.Length * subLineH + (textLines.Length > 0 && subLines.Length > 0 ? gap : 0F);
            float boxW = Math.Max(1F, innerW + pad * 2), boxH = Math.Max(1F, innerH + pad * 2);

            // 水平定位
            float x = content.X + (content.Width - boxW) / 2F;
            ChartAlign hAlign = title.TextAlign;
            if (!title.Left.IsAuto)
            {
                switch (title.Left.Type)
                {
                    case ChartLengthType.Center:
                        x = content.X + (content.Width - boxW) / 2F;
                        if (hAlign == ChartAlign.Auto) hAlign = ChartAlign.Center;
                        break;
                    case ChartLengthType.Right:
                        x = content.Right - boxW;
                        if (hAlign == ChartAlign.Auto) hAlign = ChartAlign.Right;
                        break;
                    case ChartLengthType.Left:
                        x = content.X;
                        if (hAlign == ChartAlign.Auto) hAlign = ChartAlign.Left;
                        break;
                    default:
                        x = content.X + title.Left.Resolve(content.Width, dpi);
                        if (hAlign == ChartAlign.Auto) hAlign = ChartAlign.Left;
                        break;
                }
            }
            else if (!title.Right.IsAuto)
            {
                switch (title.Right.Type)
                {
                    case ChartLengthType.Left:
                        x = content.X;
                        if (hAlign == ChartAlign.Auto) hAlign = ChartAlign.Left;
                        break;
                    case ChartLengthType.Center:
                        x = content.X + (content.Width - boxW) / 2F;
                        if (hAlign == ChartAlign.Auto) hAlign = ChartAlign.Center;
                        break;
                    case ChartLengthType.Right:
                        x = content.Right - boxW;
                        if (hAlign == ChartAlign.Auto) hAlign = ChartAlign.Right;
                        break;
                    default:
                        x = content.Right - title.Right.Resolve(content.Width, dpi) - boxW;
                        if (hAlign == ChartAlign.Auto) hAlign = ChartAlign.Right;
                        break;
                }
            }
            else if (hAlign == ChartAlign.Auto) hAlign = ChartAlign.Center;
            if (hAlign != ChartAlign.Left && hAlign != ChartAlign.Right) hAlign = ChartAlign.Center;

            // 垂直定位
            float y = content.Y;
            bool dockTop = false, dockBottom = false;
            if (!title.Top.IsAuto)
            {
                switch (title.Top.Type)
                {
                    case ChartLengthType.Bottom:
                        y = content.Bottom - boxH; dockBottom = true; break;
                    case ChartLengthType.Middle:
                    case ChartLengthType.Center:
                        y = content.Y + (content.Height - boxH) / 2F; break;
                    case ChartLengthType.Top:
                        y = content.Y; dockTop = true; break;
                    default:
                        y = content.Y + title.Top.Resolve(content.Height, dpi); dockTop = true; break;
                }
            }
            else if (!title.Bottom.IsAuto)
            {
                switch (title.Bottom.Type)
                {
                    case ChartLengthType.Top:
                        y = content.Y; dockTop = true; break;
                    case ChartLengthType.Middle:
                    case ChartLengthType.Center:
                        y = content.Y + (content.Height - boxH) / 2F; break;
                    default:
                        y = content.Bottom - title.Bottom.Resolve(content.Height, dpi) - boxH; dockBottom = true; break;
                }
            }
            else dockTop = true;

            // 背景与边框
            if (title.BackgroundColor.HasValue || title.BorderWidth > 0)
            {
                using (var path = RoundedRect(new RectangleF(x, y, boxW, boxH), title.BorderRadius * dpi))
                {
                    if (title.BackgroundColor.HasValue) g.Fill(title.BackgroundColor.Value, path);
                    if (title.BorderWidth > 0)
                    {
                        using (var pen = CreatePen(title.BorderColor ?? Color.FromArgb(204, 204, 204), title.BorderWidth)) g.Draw(pen, path);
                    }
                }
            }

            // 文本（支持多行与主副标题间距）
            float ty = y + pad;
            if (textLines.Length > 0)
            {
                for (int i = 0; i < textLines.Length; i++)
                {
                    if (!string.IsNullOrEmpty(textLines[i])) DrawText(g, textLines[i], textStyle, new RectangleF(x + pad, ty, innerW, textLineH), hAlign, ChartAlign.Top);
                    ty += textLineH;
                }
                if (subLines.Length > 0) ty += gap;
            }
            if (subLines.Length > 0)
            {
                for (int i = 0; i < subLines.Length; i++)
                {
                    if (!string.IsNullOrEmpty(subLines[i])) DrawText(g, subLines[i], subStyle, new RectangleF(x + pad, ty, innerW, subLineH), hAlign, ChartAlign.Top);
                    ty += subLineH;
                }
            }

            if (dockTop) topConsumed = Math.Max(0F, y + boxH - content.Y);
            if (dockBottom) bottomConsumed = Math.Max(0F, content.Bottom - y);
        }

        #endregion

        #region 图例

        struct LegendItem
        {
            public ChartSeries Series;
            public int Index;
            /// <summary>数据项索引（饼图/漏斗图按数据项生成图例，-1 表示按系列）</summary>
            public int ItemIndex;
            public string Text;
            public SizeF Size;
            public Color Color;
            public bool Inactive;
        }

        List<LegendItem> legendItems = new List<LegendItem>();
        List<List<LegendItem>> legendRows = new List<List<LegendItem>>();
        float legendTotalW, legendPad, legendRowH, legendIconW, legendIconH, legendTextGap, legendRowGap;
        int legendPages = 1, legendPerPage = 0;
        ChartAlign legendItemAlign = ChartAlign.Center;
        float legendAlignGap = 0F;
        bool legendHasPage = false;

        static bool IsLegendCenter(ChartLength len) => len.Type == ChartLengthType.Center || len.Type == ChartLengthType.Middle;

        static ChartLegendPosition ResolveLegendSide(ChartLegend legend)
        {
            bool hasLeft = !legend.Left.IsAuto, hasRight = !legend.Right.IsAuto;
            // 垂直图例指定 left/right 时停靠左右（如 top: '5%', right: 10）
            if (legend.Orient == ChartOrient.Vertical)
            {
                if (hasRight && !IsLegendCenter(legend.Right)) return ChartLegendPosition.Right;
                if (hasLeft && !IsLegendCenter(legend.Left)) return ChartLegendPosition.Left;
            }
            if (!legend.Top.IsAuto) return legend.Top.Type == ChartLengthType.Bottom ? ChartLegendPosition.Bottom : ChartLegendPosition.Top;
            if (!legend.Bottom.IsAuto) return ChartLegendPosition.Bottom;
            if (hasLeft)
            {
                switch (legend.Left.Type)
                {
                    case ChartLengthType.Right: return ChartLegendPosition.Right;
                    case ChartLengthType.Left: return ChartLegendPosition.Left;
                    case ChartLengthType.Center: return ChartLegendPosition.Top;
                    default: return legend.Orient == ChartOrient.Vertical ? ChartLegendPosition.Left : ChartLegendPosition.Top;
                }
            }
            if (hasRight) return ChartLegendPosition.Right;
            return legend.Position;
        }

        /// <summary>
        /// 左右停靠图例的纵向偏移（支持 top/bottom 像素或百分比）
        /// </summary>
        static float LegendVerticalOffset(ChartLegend legend, float totalH, float boxH, float dpi)
        {
            if (!legend.Top.IsAuto)
            {
                switch (legend.Top.Type)
                {
                    case ChartLengthType.Pixel:
                    case ChartLengthType.Percent: return legend.Top.Resolve(totalH, dpi);
                    case ChartLengthType.Bottom: return Math.Max(0F, totalH - boxH);
                    case ChartLengthType.Middle:
                    case ChartLengthType.Center: return Math.Max(0F, (totalH - boxH) / 2F);
                }
                return 0F;
            }
            if (!legend.Bottom.IsAuto)
            {
                switch (legend.Bottom.Type)
                {
                    case ChartLengthType.Pixel:
                    case ChartLengthType.Percent: return Math.Max(0F, totalH - legend.Bottom.Resolve(totalH, dpi) - boxH);
                    case ChartLengthType.Middle:
                    case ChartLengthType.Center: return Math.Max(0F, (totalH - boxH) / 2F);
                }
            }
            return 0F;
        }

        static float LegendOffset(ChartLength len, float total, float dpi)
        {
            if (len.IsAuto) return 0F;
            switch (len.Type)
            {
                case ChartLengthType.Pixel:
                case ChartLengthType.Percent: return len.Resolve(total, dpi);
                default: return 0F;
            }
        }

        static void ResolveLegendAlign(ChartLegend legend, float totalW, float dpi, out ChartAlign align, out float gapPx)
        {
            align = legend.Align == ChartAlign.Auto ? ChartAlign.Center : legend.Align;
            if (align == ChartAlign.Top || align == ChartAlign.Bottom) align = ChartAlign.Center;
            gapPx = 0F;
            if (!legend.Left.IsAuto)
            {
                switch (legend.Left.Type)
                {
                    case ChartLengthType.Left: align = ChartAlign.Left; break;
                    case ChartLengthType.Center: align = ChartAlign.Center; break;
                    case ChartLengthType.Right: align = ChartAlign.Right; break;
                    case ChartLengthType.Pixel:
                    case ChartLengthType.Percent: align = ChartAlign.Left; gapPx = legend.Left.Resolve(totalW, dpi); break;
                }
            }
            else if (!legend.Right.IsAuto)
            {
                switch (legend.Right.Type)
                {
                    case ChartLengthType.Left: align = ChartAlign.Left; break;
                    case ChartLengthType.Center: align = ChartAlign.Center; break;
                    case ChartLengthType.Right: align = ChartAlign.Right; break;
                    case ChartLengthType.Pixel:
                    case ChartLengthType.Percent: align = ChartAlign.Right; gapPx = legend.Right.Resolve(totalW, dpi); break;
                }
            }
        }

        void DrawLegendLayout(Canvas g, ChartLegend legend, ref RectangleF content)
        {
            float dpi = Dpi;
            var side = ResolveLegendSide(legend);
            float availW = content.Width;
            if (!legend.Width.IsAuto) availW = Math.Min(availW, legend.Width.Resolve(content.Width, dpi));
            var size = LayoutLegend(g, legend, availW, side, content.Height);
            if (size.Width <= 0 || size.Height <= 0) return;

            ResolveLegendAlign(legend, content.Width, dpi, out legendItemAlign, out legendAlignGap);
            RectangleF area;
            if (side == ChartLegendPosition.Top)
            {
                float offset = LegendOffset(legend.Top, content.Height, dpi);
                area = new RectangleF(content.X, content.Y + offset, content.Width, size.Height);
                content.Y += offset + size.Height;
                content.Height = Math.Max(1F, content.Height - offset - size.Height);
            }
            else if (side == ChartLegendPosition.Bottom)
            {
                float offset = !legend.Top.IsAuto && legend.Top.Type == ChartLengthType.Bottom ? 0F : LegendOffset(legend.Bottom, content.Height, dpi);
                area = new RectangleF(content.X, content.Bottom - offset - size.Height, content.Width, size.Height);
                content.Height = Math.Max(1F, content.Height - offset - size.Height);
            }
            else if (side == ChartLegendPosition.Left)
            {
                float offset = LegendOffset(legend.Left, content.Width, dpi);
                float yOffset = LegendVerticalOffset(legend, content.Height, size.Height, dpi);
                area = new RectangleF(content.X + offset, content.Y + yOffset, size.Width, content.Height);
                content.X += offset + size.Width;
                content.Width = Math.Max(1F, content.Width - offset - size.Width);
            }
            else
            {
                float offset = LegendOffset(legend.Right, content.Width, dpi);
                float yOffset = LegendVerticalOffset(legend, content.Height, size.Height, dpi);
                area = new RectangleF(content.Right - offset - size.Width, content.Y + yOffset, size.Width, content.Height);
                content.Width = Math.Max(1F, content.Width - offset - size.Width);
            }
            DrawLegend(g, legend, area, size, side);
        }

        string FormatLegendPage(ChartLegend legend, int current, int total)
        {
            string fmt = legend.PageFormatter ?? "{current}/{total}";
            return fmt.Replace("{current}", current.ToString()).Replace("{total}", total.ToString());
        }

        ChartTextStyle LegendPageStyle(ChartLegend legend)
        {
            var src = legend.PageTextStyle;
            return new ChartTextStyle(src.FontSize, src.Color, src.Bold) { FontFamily = src.FontFamily };
        }

        int FitLegendCount(float avail, float gap)
        {
            float w = 0;
            int c = 0;
            foreach (var it in legendItems)
            {
                float iw = legendIconW + legendTextGap + it.Size.Width;
                if (c > 0 && w + gap + iw > avail) break;
                if (c > 0) w += gap;
                w += iw;
                c++;
            }
            return Math.Max(1, c);
        }

        int FitLegendRows(float availH, float rowH, float gap)
        {
            int c = 0; float h = 0;
            foreach (var it in legendItems)
            {
                if (c > 0 && h + gap + rowH > availH) break;
                if (c > 0) h += gap;
                h += rowH;
                c++;
            }
            return Math.Max(1, c);
        }

        SizeF LayoutLegend(Canvas g, ChartLegend legend, float availW, ChartLegendPosition side, float availH)
        {
            legendHits.Clear();
            prevRect = nextRect = RectangleF.Empty;
            legendItems = BuildLegend(g, legend);
            legendRows = new List<List<LegendItem>>();
            legendPages = 1; legendPerPage = 0; legendHasPage = false; legendTotalW = 0F;
            if (legendItems.Count == 0) return SizeF.Empty;
            float dpi = Dpi, gap = legend.ItemGap * dpi;
            legendPad = legend.Padding * dpi;
            legendRowGap = gap;
            legendIconW = legend.ItemWidth * dpi;
            legendIconH = legend.ItemHeight * dpi;
            legendTextGap = 5F * dpi;
            legendRowH = Math.Max(legendIconH, MeasureText(g, "Ag", legend.TextStyle).Height);
            float innerW = Math.Max(1F, availW - legendPad * 2);

            if (legend.Orient == ChartOrient.Vertical)
            {
                int nv = legendItems.Count;
                float w = 0;
                foreach (var it in legendItems) w = Math.Max(w, legendIconW + legendTextGap + it.Size.Width);
                legendTotalW = w;
                float boxW = Math.Min(availW, w + legendPad * 2);
                float innerH = Math.Max(1F, (availH > 0 ? availH : float.MaxValue) - legendPad * 2);
                if (legend.Type == ChartLegendType.Scroll)
                {
                    float btn = legend.PageIconSize * dpi, ctrlGap = legend.PageButtonItemGap * dpi, btnGap = legend.PageButtonGap * dpi;
                    float textH = MeasureText(g, FormatLegendPage(legend, 1, 1), LegendPageStyle(legend)).Height;
                    float controlsH = Math.Max(btn, textH);
                    float itemAvailH = Math.Max(1F, innerH - controlsH - btnGap);
                    int per = FitLegendRows(itemAvailH, legendRowH, gap);
                    int pages = Math.Max(1, (nv + per - 1) / per);
                    int maxPage = Math.Max(0, pages - 1);
                    if (legend.Page > maxPage) legend.Page = maxPage;
                    if (legend.Page < 0) legend.Page = 0;
                    int start = Math.Max(0, Math.Min(nv - 1, legend.ScrollDataIndex)) + legend.Page * per;
                    if (start >= nv) start = Math.Max(0, nv - per);
                    int end = Math.Min(nv, start + per);
                    for (int i = start; i < end; i++) legendRows.Add(new List<LegendItem> { legendItems[i] });
                    legendPerPage = per; legendPages = pages; legendHasPage = pages > 1;
                    float scrollH = legendPad * 2 + legendRows.Count * legendRowH + Math.Max(0, legendRows.Count - 1) * gap + (legendHasPage ? btnGap + controlsH : 0F);
                    return new SizeF(boxW, scrollH);
                }
                foreach (var it in legendItems) legendRows.Add(new List<LegendItem> { it });
                float totalH = legendPad * 2 + nv * legendRowH + Math.Max(0, nv - 1) * gap;
                return new SizeF(boxW, totalH);
            }

            int n = legendItems.Count;
            if (legend.Type == ChartLegendType.Scroll)
            {
                float btn = legend.PageIconSize * dpi, ctrlGap = legend.PageButtonItemGap * dpi, btnGap = legend.PageButtonGap * dpi;
                float pageTextW = MeasureText(g, FormatLegendPage(legend, 1, 1), LegendPageStyle(legend)).Width;
                float controlsW = btn * 2 + ctrlGap * 2 + pageTextW;
                float itemAvail = Math.Max(1F, innerW - controlsW - btnGap);
                int per = FitLegendCount(itemAvail, gap);
                int pages = Math.Max(1, (n + per - 1) / per);
                pageTextW = MeasureText(g, FormatLegendPage(legend, pages, pages), LegendPageStyle(legend)).Width;
                controlsW = btn * 2 + ctrlGap * 2 + pageTextW;
                itemAvail = Math.Max(1F, innerW - controlsW - btnGap);
                per = FitLegendCount(itemAvail, gap);
                pages = Math.Max(1, (n + per - 1) / per);
                legendPerPage = per; legendPages = pages; legendHasPage = pages > 1;
                int maxPage = Math.Max(0, pages - 1);
                if (legend.Page > maxPage) legend.Page = maxPage;
                if (legend.Page < 0) legend.Page = 0;
                int start = Math.Max(0, Math.Min(n - 1, legend.ScrollDataIndex)) + legend.Page * per;
                if (start >= n) start = Math.Max(0, n - per);
                int end = Math.Min(n, start + per);
                var row = new List<LegendItem>();
                float rowW = 0;
                for (int i = start; i < end; i++)
                {
                    var it = legendItems[i];
                    float iw = legendIconW + legendTextGap + it.Size.Width;
                    if (row.Count > 0) rowW += gap;
                    rowW += iw;
                    row.Add(it);
                }
                legendRows.Add(row);
                legendTotalW = Math.Min(rowW, itemAvail);
                float totalBoxW = pages > 1 ? rowW + btnGap + controlsW : rowW;
                return new SizeF(Math.Min(availW, totalBoxW + legendPad * 2), legendPad * 2 + legendRowH);
            }

            var rows = new List<List<LegendItem>>();
            var cur = new List<LegendItem>();
            float curW = 0, maxRowW = 0;
            foreach (var it in legendItems)
            {
                float iw = legendIconW + legendTextGap + it.Size.Width;
                if (cur.Count > 0 && curW + gap + iw > innerW)
                {
                    rows.Add(cur); maxRowW = Math.Max(maxRowW, curW);
                    cur = new List<LegendItem>(); curW = 0;
                }
                if (cur.Count > 0) curW += gap;
                curW += iw;
                cur.Add(it);
            }
            if (cur.Count > 0) { rows.Add(cur); maxRowW = Math.Max(maxRowW, curW); }
            legendRows = rows;
            legendTotalW = maxRowW;
            float h = legendPad * 2 + rows.Count * legendRowH + Math.Max(0, rows.Count - 1) * gap;
            return new SizeF(Math.Min(availW, maxRowW + legendPad * 2), h);
        }

        float LegendRowWidth(List<LegendItem> row, float gap)
        {
            float w = 0;
            for (int i = 0; i < row.Count; i++)
            {
                if (i > 0) w += gap;
                w += legendIconW + legendTextGap + row[i].Size.Width;
            }
            return w;
        }

        List<LegendItem> BuildLegend(Canvas g, ChartLegend legend)
        {
            var list = new List<LegendItem>();
            var seenFunnelItems = new HashSet<string>();
            for (int i = 0; i < option.Series.Count; i++)
            {
                var s = option.Series[i];
                bool itemLegend = s.Type == ChartSeriesType.Pie || s.Type == ChartSeriesType.Funnel;
                if (itemLegend)
                {
                    // 饼图/漏斗图：按数据项生成图例（legend.Data 存在时按其顺序与名称过滤）
                    var order = new List<int>();
                    if (legend.Data != null && legend.Data.Count > 0)
                    {
                        foreach (var name in legend.Data)
                        {
                            for (int k = 0; k < s.Data.Count; k++)
                            {
                                if (!order.Contains(k) && s.Data[k].Name == name) { order.Add(k); break; }
                            }
                        }
                    }
                    else
                    {
                        for (int k = 0; k < s.Data.Count; k++) order.Add(k);
                    }
                    foreach (int k in order)
                    {
                        var item = s.Data[k];
                        string raw = item.Name ?? ("series" + (i + 1));
                        // 多个漏斗系列重叠时，同名数据项只生成一个图例（取先出现的系列）
                        if (s.Type == ChartSeriesType.Funnel && !seenFunnelItems.Add(raw)) continue;
                        string text = legend.Formatter != null ? legend.Formatter(raw) : raw;
                        bool inactive = !item.Selected;
                        var style = LegendTextStyle(legend, inactive);
                        list.Add(new LegendItem { Series = s, Index = i, ItemIndex = k, Text = text, Size = MeasureText(g, text, style), Color = ItemColor(i, k, s, item), Inactive = inactive });
                    }
                    continue;
                }
                string rawName = s.Name ?? ("series" + (i + 1));
                if (legend.Data != null && legend.Data.Count > 0 && !legend.Data.Contains(rawName)) continue;
                string text2 = legend.Formatter != null ? legend.Formatter(rawName) : rawName;
                bool inactive2 = !s.Selected;
                var style2 = LegendTextStyle(legend, inactive2);
                list.Add(new LegendItem { Series = s, Index = i, ItemIndex = -1, Text = text2, Size = MeasureText(g, text2, style2), Color = SeriesColor(i, s), Inactive = inactive2 });
            }
            return list;
        }

        ChartTextStyle LegendTextStyle(ChartLegend legend, bool inactive)
        {
            var src = legend.TextStyle;
            if (inactive && legend.InactiveColor.HasValue) return new ChartTextStyle(src.FontSize, legend.InactiveColor, src.Bold) { FontFamily = src.FontFamily };
            return new ChartTextStyle(src.FontSize, src.Color, src.Bold) { FontFamily = src.FontFamily };
        }

        void DrawLegend(Canvas g, ChartLegend legend, RectangleF area, SizeF size, ChartLegendPosition side)
        {
            if (legendRows.Count == 0) return;
            float dpi = Dpi, pad = legendPad, gap = legendRowGap, rowH = legendRowH, boxW = size.Width, boxH = size.Height;
            float alignOffset;
            switch (legendItemAlign)
            {
                case ChartAlign.Left: alignOffset = legendAlignGap; break;
                case ChartAlign.Right: alignOffset = Math.Max(0F, area.Width - boxW - legendAlignGap); break;
                default: alignOffset = Math.Max(0F, (area.Width - boxW) / 2F); break;
            }
            if (side == ChartLegendPosition.Left || side == ChartLegendPosition.Right) alignOffset = 0F;
            var box = new RectangleF(area.X + alignOffset, area.Y, boxW, boxH);
            // 背景与边框
            if (legend.BackgroundColor.HasValue || legend.BorderWidth > 0)
            {
                using (var path = RoundedRect(box, legend.BorderRadius * dpi))
                {
                    if (legend.BackgroundColor.HasValue) g.Fill(legend.BackgroundColor.Value, path);
                    if (legend.BorderWidth > 0)
                    {
                        using (var pen = CreatePen(legend.BorderColor ?? Color.FromArgb(204, 204, 204), legend.BorderWidth)) g.Draw(pen, path);
                    }
                }
            }
            float innerX = box.X + pad, innerY = box.Y + pad, innerW = Math.Max(1F, box.Width - pad * 2);
            prevRect = nextRect = RectangleF.Empty;
            float itemsX = innerX, itemsY = innerY;
            if (legendHasPage)
            {
                float btn = legend.PageIconSize * dpi, cg = legend.PageButtonItemGap * dpi, btnGap = legend.PageButtonGap * dpi;
                string pageText = FormatLegendPage(legend, legend.Page + 1, legendPages);
                var pstyle = LegendPageStyle(legend);
                var ts = MeasureText(g, pageText, pstyle);
                bool atEnd = legend.PageButtonPosition == ChartLegendPagePosition.End;
                if (legend.Orient == ChartOrient.Vertical)
                {
                    float ctrlH = Math.Max(btn, ts.Height);
                    float ctrlY = atEnd ? box.Bottom - pad - ctrlH : innerY;
                    var prev = new RectangleF(innerX, ctrlY, btn, ctrlH);
                    var next = new RectangleF(innerX + innerW - btn, ctrlY, btn, ctrlH);
                    var tr = new RectangleF(innerX + btn + cg, ctrlY, Math.Max(0F, innerW - btn * 2 - cg * 2), ctrlH);
                    if (legend.Page > 0) prevRect = prev;
                    if (legend.Page < legendPages - 1) nextRect = next;
                    DrawLegendPageButton(g, legend, prev, false, legend.Page > 0);
                    DrawLegendPageButton(g, legend, next, true, legend.Page < legendPages - 1);
                    DrawText(g, pageText, pstyle, tr, ChartAlign.Center, ChartAlign.Center);
                    if (!atEnd) itemsY = ctrlY + ctrlH + btnGap;
                }
                else
                {
                    float ctrlW = btn * 2 + cg * 2 + ts.Width;
                    float ctrlX = atEnd ? innerX + innerW - ctrlW : innerX;
                    float btnY = box.Y + (box.Height - btn) / 2F;
                    var prev = new RectangleF(ctrlX, btnY, btn, btn);
                    var next = new RectangleF(ctrlX + btn + cg + ts.Width + cg, btnY, btn, btn);
                    var tr = new RectangleF(ctrlX + btn + cg, box.Y + (box.Height - ts.Height) / 2F, ts.Width + 2, ts.Height);
                    if (legend.Page > 0) prevRect = prev;
                    if (legend.Page < legendPages - 1) nextRect = next;
                    DrawLegendPageButton(g, legend, prev, false, legend.Page > 0);
                    DrawLegendPageButton(g, legend, next, true, legend.Page < legendPages - 1);
                    DrawText(g, pageText, pstyle, tr, ChartAlign.Left, ChartAlign.Center);
                    itemsX = atEnd ? innerX : ctrlX + ctrlW + btnGap;
                }
            }
            float rowY = itemsY;
            for (int ri = 0; ri < legendRows.Count; ri++)
            {
                var row = legendRows[ri];
                float x = itemsX;
                if (!legendHasPage && side != ChartLegendPosition.Left && side != ChartLegendPosition.Right)
                {
                    float rw = LegendRowWidth(row, gap);
                    if (legendItemAlign == ChartAlign.Center) x += Math.Max(0F, (innerW - rw) / 2F);
                    else if (legendItemAlign == ChartAlign.Right) x += Math.Max(0F, innerW - rw);
                }
                else if (side == ChartLegendPosition.Left || side == ChartLegendPosition.Right)
                {
                    float rw = LegendRowWidth(row, gap);
                    if (legend.Align == ChartAlign.Center) x += Math.Max(0F, (innerW - rw) / 2F);
                    else if (legend.Align == ChartAlign.Right) x += Math.Max(0F, innerW - rw);
                }
                foreach (var it in row)
                {
                    var icon = new RectangleF(x, rowY + (rowH - legendIconH) / 2F, legendIconW, legendIconH);
                    DrawLegendIcon(g, legend, it, icon, it.Inactive);
                    float tx = x + legendIconW + legendTextGap;
                    DrawText(g, it.Text, LegendTextStyle(legend, it.Inactive), new RectangleF(tx, rowY, it.Size.Width + 4 * dpi, rowH), ChartAlign.Left, ChartAlign.Center);
                    legendHits.Add(new ChartRectHit(new RectangleF(x, rowY, legendIconW + legendTextGap + it.Size.Width, rowH), it.Index, it.ItemIndex));
                    x = tx + it.Size.Width + gap;
                }
                rowY += rowH + gap;
            }
        }

        void DrawLegendPageButton(Canvas g, ChartLegend legend, RectangleF rect, bool right, bool enabled)
        {
            float dpi = Dpi;
            float size = legend.PageIconSize * dpi;
            var color = enabled ? legend.PageIconColor : legend.PageIconInactiveColor;
            float cx = rect.X + rect.Width / 2F, cy = rect.Y + rect.Height / 2F;
            float dx = size * .18F, dy = size * .26F;
            using (var pen = CreatePen(color, 1.6F))
            {
                if (right) { Line(g, pen, cx - dx, cy - dy, cx + dx, cy); Line(g, pen, cx + dx, cy, cx - dx, cy + dy); }
                else { Line(g, pen, cx + dx, cy - dy, cx - dx, cy); Line(g, pen, cx - dx, cy, cx + dx, cy + dy); }
            }
        }

        void DrawLegendIcon(Canvas g, ChartLegend legend, LegendItem it, RectangleF rect, bool inactive)
        {
            float dpi = Dpi;
            var inactiveColor = legend.InactiveColor ?? Style.Get(Colour.TextQuaternary);
            bool isLine = false, none = false;
            ChartSymbol symbol = ChartSymbol.Circle;
            string? icon = legend.Icon;
            if (!string.IsNullOrEmpty(icon))
            {
                switch (icon!.Trim().ToLowerInvariant())
                {
                    case "none": none = true; break;
                    case "line": isLine = true; break;
                    case "rect": symbol = ChartSymbol.Rect; break;
                    case "roundrect": symbol = ChartSymbol.RoundRect; break;
                    case "triangle": symbol = ChartSymbol.Triangle; break;
                    case "diamond": symbol = ChartSymbol.Diamond; break;
                    case "pin": symbol = ChartSymbol.Pin; break;
                    case "arrow": symbol = ChartSymbol.Arrow; break;
                    case "circle": symbol = ChartSymbol.Circle; break;
                    default: break;
                }
            }
            else
            {
                switch (it.Series.Type)
                {
                    case ChartSeriesType.Line: isLine = true; break;
                    case ChartSeriesType.Bar:
                    case ChartSeriesType.Pie:
                    case ChartSeriesType.Funnel: symbol = ChartSymbol.RoundRect; break;
                    default: symbol = ChartSymbol.Circle; break;
                }
            }
            if (none) return;
            var baseColor = legend.ItemStyle.Color ?? it.Color;
            if (baseColor.IsEmpty) baseColor = SeriesColor(option.Series.IndexOf(it.Series), it.Series);
            var fill = inactive ? inactiveColor : Alpha(baseColor, legend.ItemStyle.Opacity);
            Color? border = null;
            float borderW = 0F;
            if (inactive)
            {
                var ibc = legend.InactiveBorderColor ?? legend.InactiveColor;
                if (ibc.HasValue) { border = ibc.Value; borderW = legend.InactiveBorderWidth ?? legend.ItemStyle.BorderWidth; }
            }
            else if (legend.ItemStyle.BorderColor.HasValue && legend.ItemStyle.BorderWidth > 0)
            {
                border = legend.ItemStyle.BorderColor.Value;
                borderW = legend.ItemStyle.BorderWidth;
            }
            if (isLine)
            {
                // 折线图例：线 + 空心圆点（ECharts emptyCircle）
                var lcolor = inactive ? inactiveColor : Alpha(legend.LineStyle.Color ?? baseColor, legend.LineStyle.Opacity);
                using (var pen = CreatePen(lcolor, legend.LineStyle.Width, legend.LineStyle.Type))
                    Line(g, pen, rect.Left, rect.Y + rect.Height / 2F, rect.Right, rect.Y + rect.Height / 2F);
                float r = Math.Min(rect.Height * .4F, rect.Width * .25F);
                if (r > 0.5F)
                {
                    var c = new PointF(rect.X + rect.Width / 2F, rect.Y + rect.Height / 2F);
                    using (var path = new GraphicsPath())
                    {
                        path.AddEllipse(c.X - r, c.Y - r, r * 2, r * 2);
                        using (var b = new SolidBrush(Style.Get(Colour.BgContainer))) g.Fill(b, path);
                        using (var pen = CreatePen(lcolor, 2F)) g.Draw(pen, path);
                    }
                }
                return;
            }
            if (symbol == ChartSymbol.Circle)
            {
                float r = Math.Min(rect.Height, rect.Width) * .36F;
                var c = new PointF(rect.X + rect.Width / 2F, rect.Y + rect.Height / 2F);
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(c.X - r, c.Y - r, r * 2, r * 2);
                    using (var b = new SolidBrush(fill)) g.Fill(b, path);
                    if (border.HasValue && borderW > 0) using (var pen = CreatePen(border.Value, borderW)) g.Draw(pen, path);
                }
                return;
            }
            if (symbol == ChartSymbol.Rect || symbol == ChartSymbol.RoundRect)
            {
                var r2 = RectangleF.Inflate(rect, 0, -(rect.Height * .1F));
                using (var path = symbol == ChartSymbol.RoundRect ? RoundedRect(r2, 2F * dpi) : RoundedRect(r2, 0F))
                {
                    using (var b = new SolidBrush(fill)) g.Fill(b, path);
                    if (border.HasValue && borderW > 0) using (var pen = CreatePen(border.Value, borderW)) g.Draw(pen, path);
                }
                return;
            }
            float sr = Math.Min(rect.Height, rect.Width) * .45F;
            var center = new PointF(rect.X + rect.Width / 2F, rect.Y + rect.Height / 2F);
            using (var path = SymbolPath(symbol, center, sr))
            {
                if (path == null) return;
                using (var b = new SolidBrush(fill)) g.Fill(b, path);
                if (border.HasValue && borderW > 0) using (var pen = CreatePen(border.Value, borderW)) g.Draw(pen, path);
            }
        }

        #endregion

        #region 提示框与覆盖层

        sealed class TooltipLine
        {
            public string Text = "";
            public Color? Marker;
            public ChartTextStyle Style = new ChartTextStyle(12);
            public float Indent;
        }

        void DrawOverlay(Canvas g, Rectangle rect)
        {
            if (option.Series.Count == 0) return;
            if (hoverLegend >= 0)
            {
                foreach (var it in legendHits)
                {
                    if (it.Index == hoverLegend) { g.Fill(Alpha(Style.Get(Colour.Primary), .12F), it.Rect); break; }
                }
            }
            if (hoverPage != 0)
            {
                var btn = hoverPage < 0 ? prevRect : nextRect;
                if (!btn.IsEmpty) g.Fill(Alpha(Style.Get(Colour.Primary), .15F), btn);
            }
            var tooltip = option.TooltipValue;
            bool tooltipOn = option.TooltipConfigured && tooltip.Show;
            bool axisTip = tooltipOn && tooltip.Trigger == ChartTrigger.Axis && cartHit != null && hoverIndex >= 0 && !HasItemOnly(option);

            // 数据项强调（悬停高亮与提示框）
            if (hoverShape != null && hoverShape.SeriesIndex >= 0 && hoverShape.SeriesIndex < option.Series.Count)
            {
                var s = option.Series[hoverShape.SeriesIndex];
                if (s.Type == ChartSeriesType.Bar && hoverShape.Box.HasValue)
                {
                    // ECharts 强调：颜色提亮（liftColor）
                    var box = hoverShape.Box.Value;
                    Color lifted = LiftColor(hoverShape.BoxColor);
                    if (hoverShape.BoxRadius > 0)
                    {
                        using (var path = RoundedRect(box, hoverShape.BoxRadius))
                        {
                            using (var b = new SolidBrush(lifted)) g.Fill(b, path);
                            if (hoverShape.BoxBorder.HasValue && hoverShape.BoxBorderWidth > 0)
                                using (var pen = CreatePen(hoverShape.BoxBorder.Value, hoverShape.BoxBorderWidth)) g.Draw(pen, path);
                        }
                    }
                    else
                    {
                        g.Fill(lifted, box);
                        if (hoverShape.BoxBorder.HasValue && hoverShape.BoxBorderWidth > 0)
                            using (var pen = CreatePen(hoverShape.BoxBorder.Value, hoverShape.BoxBorderWidth)) g.Draw(pen, box);
                    }
                }
                else if (s.Type == ChartSeriesType.Scatter)
                {
                    float r = (hoverShape.Radius > 0 ? hoverShape.Radius : 4 * Dpi) * 1.1F;
                    using (var p = new GraphicsPath())
                    {
                        p.AddEllipse(hoverShape.Center.X - r, hoverShape.Center.Y - r, r * 2, r * 2);
                        g.Fill(LiftColor(ItemColor(hoverShape.SeriesIndex, hoverShape.ItemIndex, s, s.Data[hoverShape.ItemIndex])), p);
                        using (var pen = CreatePen(Color.White, 2F)) g.Draw(pen, p);
                    }
                }
                else
                {
                    using (var hl = HighlightPath(hoverShape))
                    {
                        if (hl != null) g.Fill(Color.FromArgb(40, Color.White), hl);
                    }
                }
                if (s.Type == ChartSeriesType.Pie)
                {
                    // 环形图中心高亮文本（label.position = center 且 label.show = false，或设置了 EmphasisLabel）
                    var el = s.EmphasisLabel ?? (s.Type == ChartSeriesType.Pie && !s.Label.Show && s.Label.Position == ChartLabelPosition.Center ? s.Label : null);
                    if (el != null && hoverItem >= 0 && hoverItem < s.Data.Count && hoverShape.R0 > 0)
                    {
                        var text = PieCenterText(el, s.Data[hoverItem], s);
                        if (!string.IsNullOrEmpty(text))
                        {
                            // 文本过宽或过高时按比例缩小字号以适配内圈
                            var lines = text!.Split('\n');
                            float maxW = 0;
                            foreach (var line in lines) maxW = Math.Max(maxW, MeasureText(g, line, el.Style).Width);
                            float limit = hoverShape.R0 * 2 * .84F;
                            float scaleW = maxW > limit ? limit / maxW : 1F;
                            float baseSize = el.Style.FontSize ?? Font.Size;
                            float fullH = GetFont(el.Style).Height * 1.2F * lines.Length;
                            float scaleH = fullH > limit ? limit / fullH : 1F;
                            float scale = Math.Min(scaleW, scaleH);
                            if (scale < 1F) el = new ChartLabel { Style = new ChartTextStyle(baseSize * scale, el.Style.Color, el.Style.Bold) };
                            float lh = GetFont(el.Style).Height * 1.2F, th = lh * lines.Length;
                            float y = hoverShape.Center.Y - th / 2;
                            foreach (var line in lines)
                            {
                                DrawText(g, line, el.Style, new RectangleF(hoverShape.Center.X - hoverShape.R0, y, hoverShape.R0 * 2, lh), ChartAlign.Center, ChartAlign.Center);
                                y += lh;
                            }
                        }
                    }
                }
                else if (s.Type == ChartSeriesType.Funnel)
                {
                    var el = s.EmphasisLabel ?? s.Label;
                    if (el != null && el.Show && hoverItem >= 0 && hoverItem < s.Data.Count)
                    {
                        double total = 0;
                        foreach (var d in s.Data) if (d.Value.HasValue) total += d.Value.Value;
                        double v = s.Data[hoverItem].Value ?? 0;
                        var text = LabelText(el, s.Data[hoverItem], s, total > 0 ? v / total * 100 : 0);
                        if (!string.IsNullOrEmpty(text))
                        {
                            var anchor = hoverShape.Anchor;
                            var style = el.Style.Color.HasValue ? el.Style : new ChartTextStyle(el.Style.FontSize, Color.White, el.Style.Bold);
                            DrawLabelLines(g, new PieLabel { Text = text!, Label = new ChartLabel { Style = style } }, anchor, ChartAlign.Center);
                        }
                    }
                }
                if (tooltipOn && !axisTip)
                {
                    DrawTooltip(g, BuildItemTooltip(hoverShape), rect);
                }
            }

            // 坐标轴指示与悬停点
            if (hoverIndex >= 0 && cartHit != null)
            {
                if (cartHit.Scale != null && cartHit.Scale.IsCategoryX && cartHit.Horizontal)
                {
                    // 横向类目轴（横向柱状图）指示器沿 Y 方向
                    float y = cartHit.XOf(hoverIndex);
                    if (y >= cartHit.Plot.Top - 1 && y <= cartHit.Plot.Bottom + 1)
                    {
                        if (axisTip)
                        {
                            if (tooltip.ShowPointer && tooltip.PointerType == ChartAxisPointerType.Shadow && cartHit.IsCategory)
                                g.Fill(Alpha(Style.Get(Colour.TextBase), .08F), new RectangleF(cartHit.Plot.Left, y - cartHit.Step / 2, cartHit.Plot.Width, cartHit.Step));
                            else if (tooltip.ShowPointer)
                                using (var pen = CreatePen(Alpha(Style.Get(Colour.TextBase), .35F), 1F, ChartLineType.Dashed)) Line(g, pen, cartHit.Plot.Left, y, cartHit.Plot.Right, y);
                        }
                    }
                }
                else
                {
                    float x = cartHit.XOf(hoverIndex);
                    if (x >= cartHit.Plot.Left - 1 && x <= cartHit.Plot.Right + 1)
                    {
                        if (axisTip)
                        {
                            if (tooltip.ShowPointer && tooltip.PointerType == ChartAxisPointerType.Shadow && cartHit.IsCategory)
                                g.Fill(Alpha(Style.Get(Colour.TextBase), .08F), new RectangleF(x - cartHit.Step / 2, cartHit.Plot.Top, cartHit.Step, cartHit.Plot.Height));
                            else if (tooltip.ShowPointer)
                                using (var pen = CreatePen(Alpha(Style.Get(Colour.TextBase), .35F), 1F, ChartLineType.Dashed)) Line(g, pen, x, cartHit.Plot.Top, x, cartHit.Plot.Bottom);
                        }
                    }
                }
                // 标记悬停点（高亮放大 + 白色描边，对应 ECharts emphasis.scale）
                FillHoverPoints(hoverIndex);
                foreach (var s in hoverPoints)
                {
                    float r = Math.Max(4.5F, s.Size * 1.4F) * Dpi;
                    using (var p = new GraphicsPath())
                    {
                        p.AddEllipse(s.Point.X - r, s.Point.Y - r, r * 2, r * 2);
                        g.Fill(s.Color, p);
                        using (var pen = CreatePen(Color.White, 2F)) g.Draw(pen, p);
                    }
                }
                if (axisTip) DrawTooltip(g, BuildAxisTooltip(hoverIndex), rect);
            }
        }

        /// <summary>强调提亮（与 zrender liftColor 一致：RGB × 1.1）</summary>
        internal static Color LiftColor(Color c)
            => Color.FromArgb(c.A, Math.Min(255, (int)(c.R * 1.1F)), Math.Min(255, (int)(c.G * 1.1F)), Math.Min(255, (int)(c.B * 1.1F)));

        /// <summary>
        /// 模板格式化（{a} 系列名、{b} 数据名、{c} 数值、{d} 百分比、&lt;br/&gt; 换行）
        /// </summary>
        internal static string FormatTemplate(string template, ChartSeries? series, ChartDataItem? item, double value, double percent = 0)
        {
            string text = template.Replace("<br/>", "\n").Replace("<br>", "\n").Replace("<br />", "\n");
            text = text.Replace("{a}", series?.Name ?? "")
                .Replace("{b}", item?.Name ?? "")
                .Replace("{c}", FormatNumber(value))
                .Replace("{d}", percent.ToString("0.##"));
            return text;
        }

        /// <summary>标签文本（Formatter 优先，其次 FormatterText 模板）</summary>
        internal static string? LabelText(ChartLabel label, ChartDataItem item, ChartSeries s, double percent = 0)
        {
            if (label.Formatter != null) return label.Formatter(item, s);
            if (!string.IsNullOrEmpty(label.FormatterText)) return FormatTemplate(label.FormatterText!, s, item, item.Value ?? 0, percent);
            return null;
        }


        GraphicsPath? HighlightPath(ChartHitShape s)
        {
            if (s.Polygon != null)
            {
                var path = new GraphicsPath();
                path.AddPolygon(s.Polygon);
                return path;
            }
            if (s.Radius > 0)
            {
                var path = new GraphicsPath();
                path.AddEllipse(s.Center.X - s.Radius, s.Center.Y - s.Radius, s.Radius * 2, s.Radius * 2);
                return path;
            }
            if (s.R1 > 0) return SectorPath(s.Center, s.R0, s.R1, s.A0, s.A1, 0);
            return null;
        }

        internal sealed class ChartHoverPoint
        {
            public PointF Point; public Color Color; public float Size;
            public ChartHoverPoint(PointF p, Color c, float s) { Point = p; Color = c; Size = s; }
        }
        internal List<ChartHoverPoint> hoverPoints = new List<ChartHoverPoint>();

        ChartTooltipInfo BuildItemTooltip(ChartHitShape shape)
        {
            var info = new ChartTooltipInfo { Index = shape.ItemIndex, Trigger = ChartTrigger.Item };
            if (shape.SeriesIndex < 0 || shape.SeriesIndex >= option.Series.Count) return info;
            var series = option.Series[shape.SeriesIndex];
            if (shape.ItemIndex < 0 || shape.ItemIndex >= series.Data.Count) return info;
            var d = series.Data[shape.ItemIndex];
            info.Name = d.Name;
            double v = d.Value ?? 0;
            var color = ItemColor(shape.SeriesIndex, shape.ItemIndex, series, d);
            if (series.Type == ChartSeriesType.Pie)
            {
                double total = 0;
                foreach (var it in series.Data) if (it.Value.HasValue && it.Value.Value > 0) total += it.Value.Value;
                var ti = new ChartTooltipItem(series, d, v, color);
                ti.Percent = total > 0 ? v / total * 100 : 0;
                info.Items.Add(ti);
            }
            else if (series.Type == ChartSeriesType.Radar)
            {
                var radar = RadarConfig;
                for (int k = 0; k < series.Data.Count; k++)
                {
                    if (radar != null && k >= radar.Indicators.Count) break;
                    var dd = series.Data[k];
                    var ti = new ChartTooltipItem(series, dd, dd.Value ?? 0, color) { Name = radar != null && k < radar.Indicators.Count ? radar.Indicators[k].Name : dd.Name };
                    info.Items.Add(ti);
                }
                info.Name = series.Name;
            }
            else if (series.Type == ChartSeriesType.Funnel)
            {
                double total = 0;
                foreach (var it in series.Data) if (it.Value.HasValue) total += it.Value.Value;
                var ti = new ChartTooltipItem(series, d, v, color);
                ti.Percent = total > 0 ? v / total * 100 : 0;
                info.Items.Add(ti);
            }
            else info.Items.Add(new ChartTooltipItem(series, d, v, color));
            return info;
        }

        ChartTooltipInfo BuildAxisTooltip(int index)
        {
            var info = new ChartTooltipInfo { Index = index, Trigger = ChartTrigger.Axis };
            if (cartHit == null) return info;
            if (cartHit.IsCategory) info.Name = CategoryAt(index);
            else if (cartHit.Xs != null && index >= 0 && index < cartHit.Xs.Length)
            {
                var xa = option.XAxis;
                if (cartHit.XValues != null && index >= 0 && index < cartHit.XValues.Length) info.Name = xa.AxisLabel.Formatter != null ? xa.AxisLabel.Formatter(cartHit.XValues[index], index) : FormatNumber(cartHit.XValues[index]);
            }
            for (int i = 0; i < option.Series.Count; i++)
            {
                var s = option.Series[i];
                if (!s.Selected || index < 0 || index >= s.Data.Count) continue;
                if (s.Type == ChartSeriesType.Pie || s.Type == ChartSeriesType.Funnel || s.Type == ChartSeriesType.Radar) continue;
                var d = s.Data[index];
                if (!d.Value.HasValue) continue;
                var ti = new ChartTooltipItem(s, d, d.Value.Value, SeriesColor(i, s));
                if (d.X.HasValue && s.Type == ChartSeriesType.Scatter) ti.Value = d.Value.Value;
                info.Items.Add(ti);
            }
            return info;
        }

        internal string CategoryAt(int index)
        {
            List<string> data = cartHit != null && cartHit.Horizontal && option.YAxes.Count > 0 ? option.YAxes[0].Data : option.XAxis.Data;
            if (index >= 0 && index < data.Count) return data[index];
            return index.ToString();
        }

        internal static string FormatNumber(double v)
        {
            if (double.IsNaN(v) || double.IsInfinity(v)) return "-";
            if (Math.Abs(v) >= 1e6 || (Math.Abs(v) < 1e-4 && v != 0)) return v.ToString("0.##e+0");
            return v.ToString("#,0.##");
        }

        void DrawTooltip(Canvas g, ChartTooltipInfo info, Rectangle rect)
        {
            if (info.Items.Count == 0) return;
            var tooltip = option.TooltipValue;
            var style = new ChartTextStyle(tooltip.FontSize);
            Color text = tooltip.TextColor ?? Style.Get(Colour.Text), border = tooltip.BorderColor ?? Style.Get(Colour.BorderColor), bg = tooltip.BackgroundColor ?? Style.Get(Colour.BgElevated);
            var lines = new List<TooltipLine>();
            bool hasName = !string.IsNullOrEmpty(info.Name) && (info.Trigger == ChartTrigger.Item && info.Items.Count > 1 || info.Trigger == ChartTrigger.Axis);
            if (hasName)
            {
                lines.Add(new TooltipLine { Text = info.Name!, Style = new ChartTextStyle(tooltip.FontSize, text, true), Indent = 0 });
            }
            if (tooltip.Formatter != null)
            {
                var custom = tooltip.Formatter(info);
                if (custom != null)
                {
                    foreach (var l in custom.Split('\n')) lines.Add(new TooltipLine { Text = l, Style = style });
                    info.Name = null;
                    if (lines.Count > 0 && hasName) lines[0].Style = style;
                }
            }
            else if (!string.IsNullOrEmpty(tooltip.FormatterText))
            {
                foreach (var it in info.Items)
                {
                    var custom = FormatTemplate(tooltip.FormatterText!, it.Series, it.Item, it.Value, it.Percent);
                    foreach (var l in custom.Split('\n'))
                        lines.Add(new TooltipLine { Text = l, Style = style, Marker = info.Items.Count > 1 ? it.Color : null, Indent = info.Items.Count > 1 ? 12 * Dpi : 0 });
                }
            }
            else
            {
                for (int i = 0; i < info.Items.Count; i++)
                {
                    var it = info.Items[i];
                    string line;
                    if (it.Series.Type == ChartSeriesType.Pie || it.Series.Type == ChartSeriesType.Funnel)
                    {
                        var item = info.Items[i];
                        line = (info.Trigger == ChartTrigger.Item && info.Items.Count == 1 ? (it.Item.Name ?? "") + " " : "") + FormatNumber(it.Value) + (it.Percent > 0 ? "  (" + it.Percent.ToString("0.##") + "%)" : "");
                    }
                    else if (it.Series.Type == ChartSeriesType.Radar)
                    {
                        line = (it.Name ?? "") + ": " + FormatNumber(it.Value);
                    }
                    else if (it.Item.X.HasValue && it.Series.Type == ChartSeriesType.Scatter)
                    {
                        line = (it.Series.Name != null && info.Items.Count > 1 ? it.Series.Name + ": " : "") + "(" + FormatNumber(it.Item.X.Value) + ", " + FormatNumber(it.Value) + ")";
                    }
                    else
                    {
                        string val = FormatNumber(it.Value);
                        if (it.Series.Stack != null && it.Series.Type == ChartSeriesType.Bar) { }
                        line = (it.Series.Name != null ? it.Series.Name + ": " : "") + val;
                    }
                    lines.Add(new TooltipLine { Text = line, Marker = it.Color, Style = style, Indent = 12 * Dpi });
                }
            }
            float dpi = Dpi, pad = tooltip.Padding * dpi;
            float lineH = GetFont(style).Height * 1.4F;
            float w = 0, h = pad * 2;
            for (int i = 0; i < lines.Count; i++)
            {
                var s = MeasureText(g, lines[i].Text, lines[i].Style);
                w = Math.Max(w, s.Width + lines[i].Indent);
                h += lineH;
            }
            float x = mousePoint.X + 15 * dpi, y = mousePoint.Y + 15 * dpi;
            float bw = w + pad * 2;
            if (tooltip.Confine)
            {
                if (x + bw > rect.Right - 2) x = mousePoint.X - 15 * dpi - bw;
                if (y + h > rect.Bottom - 2) y = mousePoint.Y - 15 * dpi - h;
                x = Math.Max(rect.X + 2, Math.Min(x, rect.Right - bw - 2));
                y = Math.Max(rect.Y + 2, Math.Min(y, rect.Bottom - h - 2));
            }
            var box = new RectangleF(x, y, bw, h);
            g.Fill(Alpha(bg, .96F), RoundedRect(box, 4 * dpi));
            using (var pen = CreatePen(border, tooltip.BorderWidth)) g.Draw(pen, RoundedRect(box, 4 * dpi));
            float cy = box.Y + pad;
            foreach (var l in lines)
            {
                float lx = box.X + pad + l.Indent;
                if (l.Marker.HasValue)
                {
                    using (var p = new GraphicsPath()) { p.AddEllipse(box.X + pad, cy + lineH / 2 - 4 * dpi, 8 * dpi, 8 * dpi); g.Fill(l.Marker.Value, p); }
                }
                DrawText(g, l.Text, l.Style, new RectangleF(lx, cy, box.Width - pad - l.Indent, lineH), ChartAlign.Left, ChartAlign.Center);
                cy += lineH;
            }
        }

        #endregion
    }
}
