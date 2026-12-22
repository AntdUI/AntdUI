// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace AntdUI
{
    partial class Table
    {
        protected override void OnDraw(DrawEventArgs e)
        {
            var g = e.Canvas;
            if (rows == null)
            {
                if (Empty) PaintEmpty(g, e.Rect, 0);
                base.OnDraw(e);
                return;
            }
            if (columnfont == null)
            {
                using (var column_font = Font.GetFontBold())
                {
                    PaintTable(g, rows.List, e.Rect, e.Rect.PaddingRect(Padding, Dpi, borderWidth / 2F), column_font);
                }
            }
            else PaintTable(g, rows.List, e.Rect, e.Rect.PaddingRect(Padding, Dpi, borderWidth / 2F), columnfont);
            if (emptyHeader && Empty && rows.Length == 1) PaintEmpty(g, e.Rect, rows.First.RECT.Height);
            ScrollBar.Paint(g, ColorScheme);
            base.OnDraw(e);
        }

        void PaintTable(Canvas g, RowTemplate[] rows, Rectangle rect, Rectangle rect_real, Font column_font)
        {
            float _radius = radius * Dpi;
            int sx = ScrollBar.ValueX, sy = ScrollBarRealY;
            using (var brush_fore = new SolidBrush(fore ?? Colour.Text.Get(ColorScheme, nameof(Table), Name)))
            using (var brush_foreEnable = new SolidBrush(fore ?? Colour.TextQuaternary.Get(ColorScheme, nameof(Table), Name)))
            using (var brush_forecolumn = new SolidBrush(columnfore ?? fore ?? Colour.TableHeaderColor.Get(ColorScheme, nameof(Table), Name)))
            {
                StyleRow[] shows, summarys;
                GraphicsPath? clipath = null;
                if (visibleHeader)
                {
                    if (_radius > 0)
                    {
                        clipath = Helper.RoundPath(rect_divider, _radius, true, true, false, false);
                        if (back.HasValue) g.Fill(back.Value, clipath);
                        g.SetClip(clipath);
                    }
                    else
                    {
                        if (back.HasValue) g.Fill(back.Value, rect_divider);
                        g.SetClip(rect_divider);
                    }
                    if (fixedHeader)
                    {
                        DirtyByVisibleHeaderFixedHeader(rows, sy, out shows, out summarys);

                        g.TranslateTransform(0, -sy);
                        foreach (var it in shows) PaintBgRowFront(g, it);

                        g.ResetTransform();
                        g.TranslateTransform(-sx, -sy);
                        foreach (var it in shows) PaintItemBgRowStyle(g, it.row);

                        g.ResetTransform();
                        g.TranslateTransform(0, -sy);
                        foreach (var it in shows) PaintBg(g, it.row);

                        g.TranslateTransform(-sx, 0);
                        foreach (var it in shows) PaintForeItem(g, it, brush_fore, brush_foreEnable);
                        g.ResetTransform();

                        g.TranslateTransform(0, -sy);
                        if (dividers.Length > 0) PaintBorder(g, dividers, 1);
                        g.ResetTransform();

                        PaintTableBgHeader(g, rows[0], _radius, sx);

                        g.TranslateTransform(-sx, 0);

                        PaintTableHeader(g, rows[0], brush_forecolumn, column_font, _radius);

                        if (dividers.Length > 0)
                        {
                            g.ResetTransform();
                            PaintBorder(g, dividers[0]);
                            g.ResetTransform();
                            g.TranslateTransform(-sx, 0);
                        }

                        if (dividerHs.Length > 0) PaintBorderH(g, dividerHs);
                    }
                    else
                    {
                        DirtyByVisibleHeader(rows, sy, out shows, out summarys);

                        g.TranslateTransform(0, -sy);
                        var showsNoColumn = new List<StyleRow>(shows.Length);
                        foreach (var it in shows)
                        {
                            if (it.row.IsOther)
                            {
                                showsNoColumn.Add(it);
                                PaintBgRowFront(g, it);
                            }
                        }
                        g.TranslateTransform(-sx, 0);
                        foreach (var it in showsNoColumn) PaintItemBgRowStyle(g, it.row);

                        g.ResetTransform();
                        g.TranslateTransform(0, -sy);
                        foreach (var it in shows)
                        {
                            if (it.row.IsColumn) PaintTableBgHeader(g, it.row, _radius, sx);
                            else PaintBg(g, it.row);
                        }

                        g.TranslateTransform(-sx, 0);
                        foreach (var it in shows)
                        {
                            if (it.row.IsColumn) PaintTableHeader(g, it.row, brush_forecolumn, column_font, _radius);
                            else PaintForeItem(g, it, brush_fore, brush_foreEnable);
                        }

                        #region 边框

                        g.ResetTransform();
                        g.TranslateTransform(0, -sy);
                        if (dividers.Length > 0) PaintBorder(g, dividers);

                        g.ResetTransform();
                        if (bordered) g.TranslateTransform(-sx, 0);
                        else g.TranslateTransform(-sx, -sy);

                        if (dividerHs.Length > 0) PaintBorderH(g, dividerHs);

                        #endregion
                    }
                }
                else
                {
                    if (_radius > 0)
                    {
                        clipath = Helper.RoundPath(rect_divider, _radius);
                        if (back.HasValue) g.Fill(back.Value, clipath);
                        g.SetClip(clipath);
                    }
                    else
                    {
                        if (back.HasValue) g.Fill(back.Value, rect_divider);
                        g.SetClip(rect_divider);
                    }
                    DirtyByNone(rows, sy, out shows, out summarys);

                    g.TranslateTransform(0, -sy);
                    foreach (var it in shows) PaintBgRowFront(g, it);

                    g.ResetTransform();
                    g.TranslateTransform(-sx, -sy);
                    foreach (var it in shows) PaintItemBgRow(g, it.row);

                    g.ResetTransform();
                    g.TranslateTransform(0, -sy);
                    foreach (var it in shows) PaintBg(g, it.row);

                    g.TranslateTransform(-sx, 0);
                    foreach (var it in shows) PaintForeItem(g, it, brush_fore, brush_foreEnable);

                    #region 边框

                    g.ResetTransform();
                    g.TranslateTransform(0, -sy);
                    if (dividers.Length > 0) PaintBorder(g, dividers);

                    g.ResetTransform();
                    if (bordered) g.TranslateTransform(-sx, 0);
                    else g.TranslateTransform(0, -sy);
                    if (dividerHs.Length > 0) PaintBorderH(g, dividerHs);

                    #endregion
                }

                g.ResetClip();
                g.ResetTransform();

                PaintMergeCells(g, rows, sx, sy, brush_fore, brush_foreEnable);

                #region 渲染浮动列

                if (shows.Length > 0 && ScrollBar.ShowX && (fixedColumnL != null || fixedColumnR != null))
                {
                    PaintFixedColumnL(g, rect, rect_read, rows, shows, brush_fore, brush_foreEnable, brush_forecolumn, column_font, sx, sy, _radius);
                    PaintFixedColumnR(g, rect, rect_read, rows, shows, brush_fore, brush_foreEnable, brush_forecolumn, column_font, sx, sy, _radius);
                }
                else showFixedColumnL = showFixedColumnR = false;

                if (summarys.Length > 0) sFixedB = PaintFixedSummary(g, rect, rect_read, summarys, brush_fore, brush_foreEnable, brush_forecolumn, column_font, sx, sy, _radius);
                else sFixedB = -1;

                #endregion
                PaintFlashFocus(g, shows, sy);
                if (bordered)
                {
                    g.ResetClip();
                    var color = borderColor ?? Colour.BorderColor.Get(ColorScheme, nameof(Table), Name);
                    if (clipath == null) g.DrawBorder(color, borderWidth * Dpi, rect_divider);
                    else g.DrawBorder(color, borderWidth * Dpi, clipath);
                }

                clipath?.Dispose();
            }
        }
        /// <summary>
        /// 渲染行呼吸焦点
        /// </summary>
        void PaintFlashFocus(Canvas g, StyleRow[] shows, int sy)
        {
            if (flashIndex == null || rowFlashBorderThickness <= 0F) return;
            int index = flashIndex.Value;
            foreach (var it in shows)
            {
                var row = it.row;
                if (row.Type != RowType.None || row.INDEX != index) continue;
                var rect = row.RECT;
                rect.Offset(0, -sy);
                PaintFlashFocus(g, rect);
                return;
            }
        }

        void PaintFlashFocus(Canvas g, Rectangle rect)
        {
            float width = rowFlashBorderThickness * Dpi;
            if (width <= 0F) return;
            var color = rowFlashBorderColor ?? Colour.Primary.Get(ColorScheme, nameof(Table), Name);
            //呼吸透明度 0.35~1
            float alpha = 0.35F + flashValue * 0.65F;
            float radius = 0F * Dpi;
            var state = g.Save();
            g.ResetTransform();
            g.SetClip(rect_divider);

            //外发光
            if (width > 1F)
            {
                using (var path = rect.RoundPath(radius))
                    g.Draw(Helper.ToColorN(alpha * 0.3F, color), width * 2.5F, path);
            }

            //焦点边框：内缩半个线宽，保证完整显示在行内
            float inset = width / 2F;
            var rect_read = new RectangleF(rect.X + inset, rect.Y + inset, rect.Width - width, rect.Height - width);
            if (rect_read.Width > 0 && rect_read.Height > 0)
            {
                using (var path = rect_read.RoundPath(radius))
                    g.Draw(Helper.ToColorN(alpha, color), width, path);
            }

            g.Restore(state);
        }
        #region 脏渲染

        void DirtyByVisibleHeaderFixedHeader(RowTemplate[] rows, int sy, out StyleRow[] d_shows, out StyleRow[] d_summarys)
        {
            int showIndex = 0;
            List<StyleRow> shows = new List<StyleRow>(rows.Length), summarys = new List<StyleRow>(1);
            foreach (var it in rows)
            {
                if (it.Type == RowType.Summary)
                {
                    it.SHOW = true;
                    var item = new StyleRow(it, OnSetRowStyle(it.RECORD, it.Type, it.INDEX, showIndex));
                    shows.Add(item);
                    summarys.Add(item);
                }
                else
                {
                    it.SHOW = it.Type == RowType.None && rect_read.IsItemVisible(sy, it.RECT);
                    if (it.SHOW) shows.Add(new StyleRow(it, OnSetRowStyle(it.RECORD, it.Type, it.INDEX, showIndex)));
                }
                showIndex++;
            }
            d_shows = shows.ToArray();
            d_summarys = summarys.ToArray();
        }
        void DirtyByVisibleHeader(RowTemplate[] rows, int sy, out StyleRow[] d_shows, out StyleRow[] d_summarys)
        {
            int showIndex = 0;
            List<StyleRow> shows = new List<StyleRow>(rows.Length), summarys = new List<StyleRow>(1);
            foreach (var it in rows)
            {
                if (it.Type == RowType.Summary)
                {
                    it.SHOW = true;
                    var item = new StyleRow(it, OnSetRowStyle(it.RECORD, it.Type, it.INDEX, showIndex));
                    shows.Add(item);
                    summarys.Add(item);
                }
                else
                {
                    it.SHOW = (it.Type == RowType.None || it.Type == RowType.Column) && rect_read.IsItemVisible(sy, it.RECT);
                    if (it.SHOW) shows.Add(new StyleRow(it, OnSetRowStyle(it.RECORD, it.Type, it.INDEX, showIndex)));
                }
                showIndex++;
            }
            d_shows = shows.ToArray();
            d_summarys = summarys.ToArray();
        }
        void DirtyByNone(RowTemplate[] rows, int sy, out StyleRow[] d_shows, out StyleRow[] d_summarys)
        {
            int showIndex = 0;
            rows[0].SHOW = false;
            List<StyleRow> shows = new List<StyleRow>(rows.Length), summarys = new List<StyleRow>(1);
            for (int i = 1; i < rows.Length; i++)
            {
                var it = rows[i];
                if (it.Type == RowType.Summary)
                {
                    it.SHOW = true;
                    var item = new StyleRow(it, OnSetRowStyle(it.RECORD, it.Type, it.INDEX, showIndex));
                    shows.Add(item);
                    summarys.Add(item);
                }
                else
                {
                    it.SHOW = rect_read.IsItemVisible(sy, it.RECT);
                    if (it.SHOW) shows.Add(new StyleRow(it, OnSetRowStyle(it.RECORD, it.Type, it.INDEX, showIndex)));
                }
                showIndex++;
            }
            d_shows = shows.ToArray();
            d_summarys = summarys.ToArray();
        }

        #endregion

        #region 表头

        void PaintTableBgHeader(Canvas g, RowTemplate row, float radius, int sx)
        {
            var save = g.Save();
            using (var brush = new SolidBrush(columnback ?? Colour.TableHeaderBg.Get(ColorScheme, nameof(Table), Name)))
            {
                if (radius > 0)
                {
                    using (var path = Helper.RoundPath(row.RECT, radius, true, true, false, false))
                    {
                        g.Fill(brush, path);
                        g.SetClip(path, CombineMode.Intersect);
                        g.TranslateTransform(-sx, 0);
                        foreach (var cel in row.cells)
                        {
                            if (cel.COLUMN.ColStyle != null && cel.COLUMN.ColStyle.BackColor.HasValue) g.Fill(cel.COLUMN.ColStyle.BackColor.Value, cel.RECT);
                        }
                    }
                }
                else
                {
                    g.Fill(brush, row.RECT);
                    g.TranslateTransform(-sx, 0);
                    foreach (var cel in row.cells)
                    {
                        if (cel.COLUMN.ColStyle != null && cel.COLUMN.ColStyle.BackColor.HasValue) g.Fill(cel.COLUMN.ColStyle.BackColor.Value, cel.RECT);
                    }
                }
            }
            g.Restore(save);
        }
        void PaintTableHeader(Canvas g, RowTemplate row, SolidBrush fore, Font column_font, float radius)
        {
            if (StackedHeaderRows == null)
            {
                foreach (TCellColumn column in row.cells) column.Print(g, ColorScheme, column_font, fore);
                if (dragHeader == null) return;
                if (dragHeader.enable)
                {
                    foreach (var column in row.cells)
                    {
                        int index = column.COLUMN.INDEX_REAL;
                        if (dragHeader.i == index)
                        {
                            using (var brush = new SolidBrush(Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name)))
                            {
                                if (radius > 0)
                                {
                                    if (column.INDEX == 0)
                                    {
                                        using (var path = Helper.RoundPath(column.RECT, radius, true, false, false, false))
                                        {
                                            g.Fill(brush, path);
                                        }
                                    }
                                    else if (column.INDEX == row.cells.Length - 1)
                                    {
                                        using (var path = Helper.RoundPath(column.RECT, radius, false, true, false, false))
                                        {
                                            g.Fill(brush, path);
                                        }
                                    }
                                    else g.Fill(brush, column.RECT);
                                }
                                else g.Fill(brush, column.RECT);
                            }
                        }
                        if (dragHeader.im == index)
                        {
                            using (var brush_split = new SolidBrush(Colour.BorderColor.Get(ColorScheme, nameof(Table), Name)))
                            {
                                int sp = (int)(2 * Dpi);
                                if (dragHeader.last) g.Fill(brush_split, new Rectangle(column.RECT.Right - sp, column.RECT.Y, sp * 2, column.RECT.Height));
                                else g.Fill(brush_split, new Rectangle(column.RECT.X - sp, column.RECT.Y, sp * 2, column.RECT.Height));
                            }
                        }
                    }
                }
            }
            else
            {
                int len = StackedHeaderRows.Length + 1;
                List<int> handkey = new List<int>(len), dskey = new List<int>(len);
                var state = g.Save();
                int rY = row.RECT.Y, rHeight = row.Height / len;
                int i = 0, gap = (int)(_gap.Width * Dpi), gap2 = gap * 2;
                foreach (var it in StackedHeaderRows)
                {
                    foreach (var item in it.StackedColumns) PaintTableHeaderStacked(g, row, fore, column_font, ref handkey, ref dskey, rY, rHeight, item);
                    rY += rHeight;
                }
                int sy = row.RECT.Y + (rHeight / 2 * (len - 1));
                foreach (TCellColumn column in row.cells)
                {
                    if (dskey.Contains(i))
                    {
                        if (dividerHs[i].h)
                        {
                            dividerHs[i].h = false;
                            if (bordered)
                            {
                                dividerHs[i].b = rY;
                                dividerHs[i].c = rHeight;
                            }
                            else
                            {
                                dividerHs[i].b = rY + gap;
                                dividerHs[i].c = rHeight - gap2;
                            }
                        }
                    }
                    if (handkey.Contains(column.INDEX))
                    {
                        column.offsety = sy;
                        g.TranslateTransform(0, sy);
                    }
                    column.Print(g, ColorScheme, column_font, fore);
                    g.Restore(state);
                    state = g.Save();
                    i++;
                }
                g.Restore(state);
                if (dragHeader == null) return;
                if (dragHeader.enable)
                {
                    foreach (var column in row.cells)
                    {
                        int index = column.COLUMN.INDEX_REAL;
                        if (dragHeader.i == index)
                        {
                            using (var brush = new SolidBrush(Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name)))
                            {
                                if (radius > 0)
                                {
                                    if (column.INDEX == 0)
                                    {
                                        using (var path = Helper.RoundPath(column.RECT, radius, true, false, false, false))
                                        {
                                            g.Fill(brush, path);
                                        }
                                    }
                                    else if (column.INDEX == row.cells.Length - 1)
                                    {
                                        using (var path = Helper.RoundPath(column.RECT, radius, false, true, false, false))
                                        {
                                            g.Fill(brush, path);
                                        }
                                    }
                                    else g.Fill(brush, column.RECT);
                                }
                                else g.Fill(brush, column.RECT);
                            }
                        }
                        if (dragHeader.im == index)
                        {
                            using (var brush_split = new SolidBrush(Colour.BorderColor.Get(ColorScheme, nameof(Table), Name)))
                            {
                                int sp = (int)(2 * Dpi);
                                if (dragHeader.last) g.Fill(brush_split, new Rectangle(column.RECT.Right - sp, column.RECT.Y, sp * 2, column.RECT.Height));
                                else g.Fill(brush_split, new Rectangle(column.RECT.X - sp, column.RECT.Y, sp * 2, column.RECT.Height));
                            }
                        }
                    }
                }
            }
        }
        void PaintTableHeaderStacked(Canvas g, RowTemplate row, SolidBrush fore, Font column_font, ref List<int> handkey, ref List<int> dskey, int rY, int rHeight, StackedColumn item)
        {
            if (item.ChildColumns.Length > 1)
            {
                CELL? first = null, last = null;
                int i = 0;
                foreach (var column in row.cells)
                {
                    if (column.COLUMN.Key == item.ChildColumns[0])
                    {
                        first = column;
                        dskey.Add(i);
                        handkey.Add(first.INDEX);
                        if (last == null) continue;
                        PaintTableHeaderStacked(g, fore, column_font, rY, rHeight, item, first, last);
                    }
                    else if (column.COLUMN.Key == item.ChildColumns[item.ChildColumns.Length - 1])
                    {
                        last = column;
                        if (first == null) return;
                        dskey.Add(i);
                        handkey.Add(last.INDEX);
                        PaintTableHeaderStacked(g, fore, column_font, rY, rHeight, item, first, last);
                        return;
                    }
                    else if (first != null)
                    {
                        dskey.Add(i);
                        handkey.Add(column.INDEX);
                    }
                    i++;
                }
            }
            else
            {
                string key = item.ChildColumns[0];
                int i = 0;
                foreach (var column in row.cells)
                {
                    if (column.COLUMN.Key == key)
                    {
                        handkey.Add(column.INDEX);
                        PaintTableHeaderStacked(g, fore, column_font, rY, rHeight, item, column);
                        return;
                    }
                    i++;
                }
            }
        }

        void PaintTableHeaderStacked(Canvas g, SolidBrush fore, Font column_font, int rY, int rHeight, StackedColumn item, CELL column)
        {
            var state = g.Save();
            var rect = new Rectangle(column.RECT_REAL.X, rY, column.RECT_REAL.Width, rHeight);
            if (column is TCellColumn cellColumn) rect.Width += cellColumn.SFWidth;
            if (bordered) PaintBorder(g, new DividerList(rect.Bottom, column.RECT.X, column.RECT.Width));
            g.DrawText(item.HeaderText, column_font, item.ForeColor, fore, rect, StringFormat(column.COLUMN, true));
            g.Restore(state);
        }

        void PaintTableHeaderStacked(Canvas g, SolidBrush fore, Font column_font, int rY, int rHeight, StackedColumn item, CELL first, CELL last)
        {
            var state = g.Save();
            var rect = new Rectangle(first.RECT.X, rY, last.RECT.Right - first.RECT.X, rHeight);
            if (bordered) PaintBorder(g, new DividerList(rect.Bottom, rect.X, rect.Width));
            g.DrawText(item.HeaderText, column_font, item.ForeColor, fore, rect, StringFormat(ColumnAlign.Center));
            g.Restore(state);
        }

        #endregion

        #region 表体

        /// <summary>
        /// 渲染背景行（前置）
        /// </summary>
        void PaintBgRowFront(Canvas g, StyleRow row)
        {
            if (row.style != null && row.style.BackColor.HasValue) g.Fill(row.style.BackColor.Value, row.row.RECT);
            PaintBgSelect(g, row.row, row.row.RECT);
        }

        /// <summary>
        /// 渲染背景行
        /// </summary>
        void PaintBg(Canvas g, RowTemplate row)
        {
            OnRowPaintBegin(g, row.RECT, row.RECORD, row.Type, row.INDEX);
            if (dragBody == null) PaintBgHover(g, row, row.RECT);
            else
            {
                if (dragBody.i == row.INDEX) g.Fill(Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name), row.RECT);
                else if (dragBody.im == row.INDEX)
                {
                    using (var brush_split = new SolidBrush(Colour.BorderColor.Get(ColorScheme, nameof(Table), Name)))
                    {
                        int sp = (int)(2 * Dpi);
                        if (dragBody.last) g.Fill(brush_split, new Rectangle(row.RECT.X, row.RECT.Bottom - sp, row.RECT.Width, sp * 2));
                        else g.Fill(brush_split, new Rectangle(row.RECT.X, row.RECT.Y - sp, row.RECT.Width, sp * 2));
                    }
                }
            }
            OnRowPaint(g, row.RECT, row.RECORD, row.Type, row.INDEX);
        }

        void PaintBgSelect(Canvas g, RowTemplate row, Rectangle rect)
        {
            if (row.Type == RowType.None)
            {
                if (row.INDEX == flashIndex) g.Fill(rowSelectedBg ?? Colour.PrimaryBg.Get(ColorScheme, nameof(Table), Name), rect);
                else if (selectedIndex.Contains(row.INDEX) || (row.Select && ShowCheckBg))
                {
                    if (selectedIndex.Contains(row.INDEX) && row.Select) g.Fill(Colour.PrimaryBgHover.Get(ColorScheme, nameof(Table), Name), rect);
                    else g.Fill(rowSelectedBg ?? Colour.PrimaryBg.Get(ColorScheme, nameof(Table), Name), rect);
                }
            }
        }

        void PaintBgHover(Canvas g, RowTemplate row, Rectangle rect)
        {
            if (row.AnimationHover) g.Fill(Helper.ToColorN(row.AnimationHoverValue, Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name)), rect);
            else if (row.Hover) g.Fill(rowHoverBg ?? Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name), rect);
        }

        #region 单元格

        /// <summary>
        /// 渲染单元格背景
        /// </summary>
        void PaintItemBgRowStyle(Canvas g, RowTemplate row)
        {
            foreach (var cel in row.cells)
            {
                if (cel.COLUMN.Style != null && cel.COLUMN.Style.BackColor.HasValue) g.Fill(cel.COLUMN.Style.BackColor.Value, cel.RECT);
                PaintItemBg(g, cel);
            }
        }
        /// <summary>
        /// 渲染单元格背景
        /// </summary>
        void PaintItemBgRow(Canvas g, RowTemplate row)
        {
            foreach (var cel in row.cells) PaintItemBg(g, cel);
        }

        /// <summary>
        /// 渲染单元格背景
        /// </summary>
        void PaintItemBg(Canvas g, CELL it)
        {
            if (it is Template obj)
            {
                foreach (var o in obj.Value) o.PaintBack(g);
            }
        }

        /// <summary>
        /// 渲染前景行
        /// </summary>
        void PaintForeItem(Canvas g, StyleRow row, SolidBrush fore, SolidBrush foreEnable)
        {
            if (selectedIndex.Contains(row.row.INDEX) && rowSelectedFore.HasValue)
            {
                using (var brush = new SolidBrush(rowSelectedFore.Value))
                {
                    for (int i = 0; i < row.row.cells.Length; i++) PaintItem(g, row.row.cells[i], row.row.ENABLE, brush);
                }
            }
            else if (row.style != null && row.style.ForeColor.HasValue)
            {
                using (var brush = new SolidBrush(row.style.ForeColor.Value))
                {
                    for (int i = 0; i < row.row.cells.Length; i++) PaintItem(g, row.row.cells[i], row.row.ENABLE, brush);
                }
            }
            else for (int i = 0; i < row.row.cells.Length; i++) PaintItem(g, row.row.cells[i], row.row.ENABLE, row.row.ENABLE ? fore : foreEnable);
        }

        #region 渲染单元格

        void PaintItem(Canvas g, CELL it, bool enable, SolidBrush fore)
        {
            if (it.COLUMN.Style == null || it.COLUMN.Style.ForeColor == null) PaintItem(g, it.INDEX, it, enable, fore);
            else
            {
                using (var brush = new SolidBrush(it.COLUMN.Style.ForeColor.Value))
                {
                    PaintItem(g, it.INDEX, it, enable, brush);
                }
            }
        }

        /// <summary>
        /// 渲染单元格（浮动）
        /// </summary>
        void PaintItemFixed(Canvas g, CELL it, bool enable, SolidBrush fore, CellStyleInfo? style)
        {
            if (selectedIndex.Contains(it.ROW.INDEX) && rowSelectedFore.HasValue)
            {
                using (var brush = new SolidBrush(rowSelectedFore.Value))
                {
                    PaintItem(g, it.INDEX, it, enable, brush);
                }
            }
            else if (style != null && style.ForeColor.HasValue)
            {
                using (var brush = new SolidBrush(style.ForeColor.Value))
                {
                    PaintItem(g, it.INDEX, it, enable, brush);
                }
            }
            else if (it.COLUMN.Style == null || it.COLUMN.Style.ForeColor == null) PaintItem(g, it.INDEX, it, enable, fore);
            else
            {
                using (var brush = new SolidBrush(it.COLUMN.Style.ForeColor.Value))
                {
                    PaintItem(g, it.INDEX, it, enable, brush);
                }
            }
        }

        void PaintItem(Canvas g, int columnIndex, CELL it, bool enable, SolidBrush fore)
        {
            var state = g.Save();
            try
            {
                if (OnCellPaintBegin(g, it.RECT, it.RECT_REAL, it.ROW.RECORD, it.ROW.Type, it.ROW.INDEX, columnIndex, it.COLUMN, out var CellFore, out var CellBack, out var CellFont))
                {
                    if (CellBack != null)
                    {
                        using (CellBack)
                        {
                            g.Fill(CellBack, it.RECT);
                        }
                    }
                    using (CellFont)
                    using (CellFore)
                    {
                        PaintItemCore(g, columnIndex, it, enable, CellFont ?? Font, CellFore ?? fore);
                    }
                }
                else if (it.ROW.CanExpand) PaintItemArrow(g, it, enable, fore);
                OnCellPaint(g, it.RECT, it.RECT_REAL, it.ROW.RECORD, it.ROW.Type, it.ROW.INDEX, columnIndex, it.COLUMN);
            }
            catch { }
            g.Restore(state);
        }

        void PaintItemCore(Canvas g, int columnIndex, CELL it, bool enable, Font font, SolidBrush fore)
        {
            PaintItemFocus(g, it, enable);
            if (it is TCellCheck check) check.Print(g, ColorScheme, font, fore, enable);
            else if (it is TCellRadio radio) radio.Print(g, ColorScheme, font, fore, enable);
            else if (it is TCellSwitch _switch) _switch.Print(g, ColorScheme, font, fore, enable);
            else if (it is TCellSelect select) select.Print(g, ColorScheme, font, fore, enable);
            else if (it is TCellSort sort) sort.Print(g, ColorScheme, font, fore, enable);
            else if (it is Template template)
            {
                g.SetClip(it.RECT, CombineMode.Intersect);
                foreach (var item in template.Value) item.Paint(g, font, enable, fore);
            }
            else if (it is TCellText text)
            {
                g.SetClip(it.RECT, CombineMode.Intersect);
                text.Print(g, ColorScheme, font, fore, enable);
            }
            if (dragHeader != null && dragHeader.enable && dragHeader.i == it.COLUMN.INDEX_REAL) g.Fill(Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name), it.RECT);
            if (it.ROW.CanExpand) PaintItemArrow(g, it, enable, fore);
        }
        void PaintItemFocus(Canvas g, CELL it, bool enable)
        {
            if (focusedxy == null) return;
            if (it.INDEX == focusedxy[0] && it.ROW.INDEX == focusedxy[1])
            {
                var style = CellFocusedStyle ?? Config.DefaultCellFocusedStyle;
                if (style == TableCellFocusedStyle.None) return;
                var state = g.Save();
                g.SetClip(it.RECT, CombineMode.Intersect);
                switch (style)
                {
                    case TableCellFocusedStyle.Solid:
                        g.Fill(CellFocusedBg ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), it.RECT);
                        using (var pen = PaintItemFocus(it, false, (int)(Dpi * 2)))
                        {
                            g.Draw(pen, it.RECT);
                        }
                        break;
                    case TableCellFocusedStyle.Dash:
                        using (var pen = PaintItemFocus(it, true, (int)Dpi))
                        {
                            g.Draw(pen, it.RECT);
                        }
                        break;
                }
                g.Restore(state);
            }
        }
        Pen PaintItemFocus(CELL it, bool dash, int bor)
        {
            var pen = new Pen(CellFocusedBorder ?? Colour.PrimaryActive.Get(ColorScheme, nameof(Table), Name), bor)
            {
                Alignment = PenAlignment.Inset
            };
            if (dash) pen.DashStyle = DashStyle.Dash;
            return pen;
        }
        void PaintItemArrow(Canvas g, CELL it, bool enable, SolidBrush fore)
        {
            switch (TreeArrowStyle)
            {
                case TableTreeStyle.Button:
                    using (var path_check = Helper.RoundPath(it.ROW.RectExpand, check_radius))
                    {
                        g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), path_check);
                        g.Draw(Colour.BorderColor.Get(ColorScheme, nameof(Table), Name), check_border, path_check);
                        PaintArrow(g, it.ROW, fore, it.ROW.Expand ? 90 : 0);
                    }
                    break;
                case TableTreeStyle.Arrow:
                    PaintArrow(g, it.ROW, fore, it.ROW.Expand ? 90 : 0);
                    break;
                case TableTreeStyle.ArrowFill:
                default:
                    PaintArrowFill(g, it.ROW, fore, it.ROW.Expand ? 90 : 0);
                    break;
            }
        }

        #endregion

        void PaintArrow(Canvas g, RowTemplate item, SolidBrush color, int ArrowProg)
        {
            var rect = PaintArrow(g, item, ArrowProg, out var state);
            using (var pen = new Pen(color, check_border * 2))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                g.DrawLines(pen, rect.TriangleLinesVertical(-1, .6F));
            }
            g.Restore(state);
        }
        void PaintArrowFill(Canvas g, RowTemplate item, SolidBrush brush, float ArrowProg)
        {
            g.FillPolygon(brush, PaintArrow(g, item, ArrowProg, out var state).TriangleLinesVertical(-1, 0.8F));
            g.Restore(state);
        }
        Rectangle PaintArrow(Canvas g, RowTemplate item, float ArrowProg, out GraphicsState state)
        {
            state = g.Save();
            int size_arrow = item.RectExpand.Width / 2;
            g.TranslateTransform(item.RectExpand.X + size_arrow, item.RectExpand.Y + size_arrow);
            g.RotateTransform(-90F + ArrowProg);
            return new Rectangle(-size_arrow, -size_arrow, item.RectExpand.Width, item.RectExpand.Height);
        }

        #endregion

        #endregion

        #region 浮动列

        Rectangle? rect_fixed_L, rect_fixed_R, rect_fixed_B;

        void PaintFixedColumnL(Canvas g, Rectangle rect, Rectangle rect_read, RowTemplate[] rows, StyleRow[] shows, SolidBrush fore, SolidBrush foreEnable, SolidBrush forecolumn, Font column_font, int sx, int sy, float radius)
        {
            if (fixedColumnL != null && sx > 0)
            {
                showFixedColumnL = true;
                var last = shows[shows.Length - 1].row.cells[fixedColumnL[fixedColumnL.Count - 1]];
                var rect_Fixed = new Rectangle(rect.X, rect_read.Y, last.RECT.Right, rect_read.Height);
                rect_fixed_L = rect_Fixed;
                GraphicsPath? clipath = null;

                #region 绘制阴影

                if (_gap.Width > 0)
                {
                    int gap = (int)(_gap.Width * Dpi);
                    var rect_show = new Rectangle(last.RECT.Right - gap, rect_Fixed.Y, gap * 2, rect_Fixed.Height);
                    using (var brush = new LinearGradientBrush(rect_show, Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name), Color.Transparent, 0F))
                    {
                        g.Fill(brush, rect_show);
                    }
                }
                if (radius > 0)
                {
                    clipath = Helper.RoundPath(rect_Fixed, radius, true, false, false, !visibleHeader);
                    g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), clipath);
                    g.SetClip(clipath);
                }
                else
                {
                    g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), rect_Fixed);
                    g.SetClip(rect_Fixed);
                }

                #endregion

                g.TranslateTransform(0, -sy);
                foreach (var row in shows)
                {
                    if (row.row.IsColumn)
                    {
                        PaintTableBgHeader(g, row.row, radius, 0);
                        PaintTableHeader(g, row.row, forecolumn, column_font, radius);
                    }
                    else
                    {
                        PaintBgRowFront(g, row);
                        PaintItemBgRowStyle(g, row.row);
                        PaintBg(g, row.row);
                    }
                }

                foreach (var row in shows)
                {
                    foreach (int fixedIndex in fixedColumnL)
                    {
                        if (row.row.IsOther) PaintItemFixed(g, row.row.cells[fixedIndex], row.row.ENABLE, row.row.ENABLE ? fore : foreEnable, row.style);
                    }
                }

                if (visibleHeader && fixedHeader)
                {
                    if (dividers.Length > 0) PaintBorder(g, dividers, 1);
                    g.ResetTransform();
                    PaintTableBgHeader(g, rows[0], radius, 0);
                    PaintTableHeader(g, rows[0], forecolumn, column_font, radius);
                    if (dividers.Length > 0)
                    {
                        g.ResetTransform();
                        PaintBorder(g, dividers[0]);
                    }
                }
                else
                {
                    if (dividers.Length > 0) PaintBorder(g, dividers);
                    g.ResetTransform();
                    g.TranslateTransform(0, bordered ? 0 : -sy);
                }
                if (dividerHs.Length > 0) PaintBorderH(g, dividerHs);
                g.ResetTransform();
                g.ResetClip();
                clipath?.Dispose();
            }
            else
            {
                rect_fixed_L = null;
                showFixedColumnL = false;
            }
        }

        void PaintFixedColumnR(Canvas g, Rectangle rect, Rectangle rect_read, RowTemplate[] rows, StyleRow[] shows, SolidBrush fore, SolidBrush foreEnable, SolidBrush forecolumn, Font column_font, int sx, int sy, float radius)
        {
            if (fixedColumnR != null)
            {
                try
                {
                    var lastrow = shows[shows.Length - 1];
                    int scrollBar = ScrollBar.ShowY ? ScrollBar.SIZE : 0, rectR = rect_read.Right - scrollBar;
                    CELL first = lastrow.row.cells[fixedColumnR[fixedColumnR.Count - 1]], last = lastrow.row.cells[fixedColumnR[0]];
                    if (sx + rectR < last.RECT.Right)
                    {
                        showFixedColumnR = true;
                        sFixedR = last.RECT.Right - rectR;
                        int w = last.RECT.Right - first.RECT.Left + scrollBar;

                        var rect_Fixed = new Rectangle(rect_read.Right - w, rect_read.Y, w, rect_read.Height);
                        rect_fixed_R = rect_Fixed;
                        GraphicsPath? clipath = null;

                        #region 绘制阴影

                        if (_gap.Width > 0)
                        {
                            int gap = (int)(_gap.Width * Dpi);
                            var rect_show = new Rectangle(rect_Fixed.X - gap, rect_Fixed.Y, gap * 2, rect_Fixed.Height);
                            using (var brush = new LinearGradientBrush(rect_show, Color.Transparent, Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name), 0F))
                            {
                                g.Fill(brush, rect_show);
                            }
                        }
                        if (radius > 0)
                        {
                            clipath = Helper.RoundPath(rect_Fixed, radius, false, true, !visibleHeader, false);
                            g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), clipath);
                            g.SetClip(clipath);
                        }
                        else
                        {
                            g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), rect_Fixed);
                            g.SetClip(rect_Fixed);
                        }

                        #endregion

                        foreach (var row in shows)
                        {
                            g.ResetTransform();
                            g.TranslateTransform(0, -sy);
                            if (row.row.IsColumn)
                            {
                                PaintTableBgHeader(g, row.row, radius, sFixedR);

                                g.ResetTransform();
                                g.TranslateTransform(-sFixedR, -sy);
                                PaintTableHeader(g, row.row, forecolumn, column_font, radius);
                            }
                            else
                            {
                                PaintBgRowFront(g, row);

                                g.ResetTransform();
                                g.TranslateTransform(-sFixedR, -sy);

                                PaintItemBgRowStyle(g, row.row);

                                g.ResetTransform();
                                g.TranslateTransform(0, -sy);
                                PaintBg(g, row.row);
                            }
                        }
                        g.ResetTransform();
                        g.TranslateTransform(-sFixedR, -sy);
                        foreach (var row in shows)
                        {
                            foreach (int fixedIndex in fixedColumnR)
                            {
                                if (row.row.IsOther)
                                {
                                    PaintItemBg(g, row.row.cells[fixedIndex]);
                                    PaintItemFixed(g, row.row.cells[fixedIndex], row.row.ENABLE, row.row.ENABLE ? fore : foreEnable, row.style);
                                }
                            }
                        }
                        g.ResetTransform();
                        g.TranslateTransform(0, -sy);

                        if (visibleHeader && fixedHeader)
                        {
                            if (dividers.Length > 0) PaintBorder(g, dividers, 1);
                            g.ResetTransform();

                            PaintTableBgHeader(g, rows[0], radius, sFixedR);
                            g.TranslateTransform(-sFixedR, 0);
                            PaintTableHeader(g, rows[0], forecolumn, column_font, radius);
                            if (dividers.Length > 0)
                            {
                                g.ResetTransform();
                                PaintBorder(g, dividers[0]);
                                g.TranslateTransform(-sFixedR, 0);
                            }
                        }
                        else
                        {
                            if (dividers.Length > 0) PaintBorder(g, dividers);
                            g.ResetTransform();
                            g.TranslateTransform(-sFixedR, bordered ? 0 : -sy);
                        }
                        if (dividerHs.Length > 0) PaintBorderH(g, dividerHs);
                        g.ResetTransform();
                        g.ResetClip();
                        clipath?.Dispose();
                    }
                    else showFixedColumnR = false;
                }
                catch { }
            }
            else
            {
                rect_fixed_R = null;
                showFixedColumnR = false;
            }
        }

        int sFixedB = -1;
        int PaintFixedSummary(Canvas g, Rectangle rect, Rectangle rect_read, StyleRow[] shows, SolidBrush fore, SolidBrush foreEnable, SolidBrush forecolumn, Font column_font, int sx, int sy, float radius)
        {
            if (ScrollBar.ShowY)
            {
                try
                {
                    var lastrow = shows[shows.Length - 1];
                    if (sy + rect_read.Height < lastrow.row.RECT.Bottom)
                    {
                        int scrollBar = ScrollBar.ShowX ? ScrollBar.SIZE : 0, h = lastrow.row.RECT.Bottom - shows[0].row.RECT.Y;
                        int sFixedB = lastrow.row.RECT.Bottom - rect_read.Bottom + scrollBar;

                        var rect_Fixed = new Rectangle(rect_read.X, rect_read.Bottom - h - scrollBar, rect_read.Width, h + scrollBar);
                        rect_fixed_B = rect_Fixed;
                        GraphicsPath? clipath = null;

                        #region 绘制阴影

                        if (_gap.Width > 0)
                        {
                            int gap = (int)(_gap.Width * Dpi);
                            var rect_show = new Rectangle(rect_Fixed.X, rect_Fixed.Y - gap, rect_Fixed.Width, gap * 2);
                            using (var brush = new LinearGradientBrush(rect_show, Color.Transparent, Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name), 90F))
                            {
                                g.Fill(brush, rect_show);
                            }
                        }
                        if (radius > 0 && !visibleHeader)
                        {
                            clipath = Helper.RoundPath(rect_Fixed, radius, false, false, true, true);
                            g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), clipath);
                            g.SetClip(clipath);
                        }
                        else
                        {
                            g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), rect_Fixed);
                            g.SetClip(rect_Fixed);
                        }

                        #endregion

                        g.TranslateTransform(0, -sFixedB);
                        foreach (var row in shows) PaintBgRowFront(g, row);

                        g.ResetTransform();
                        g.TranslateTransform(-sx, -sFixedB);
                        foreach (var row in shows) PaintItemBgRowStyle(g, row.row);

                        g.ResetTransform();
                        g.TranslateTransform(0, -sFixedB);

                        g.ResetTransform();
                        g.TranslateTransform(-sx, -sFixedB);
                        foreach (var row in shows) PaintForeItem(g, row, fore, foreEnable);

                        g.ResetTransform();

                        g.TranslateTransform(-sx, 0);

                        if (dividerHs.Length > 0) PaintBorderH(g, dividerHs);

                        g.ResetTransform();
                        if (fixedColumnL != null || fixedColumnR != null)
                        {
                            PaintFixedSummaryL(g, rect, rect_read, shows, fore, foreEnable, forecolumn, column_font, sx, sFixedB, radius);
                            PaintFixedSummaryR(g, rect, rect_read, shows, fore, foreEnable, forecolumn, column_font, sx, sFixedB, radius);
                        }
                        g.ResetClip();
                        clipath?.Dispose();

                        return sFixedB;
                    }
                    else rect_fixed_B = null;
                }
                catch { }
            }
            return -1;
        }

        void PaintFixedSummaryL(Canvas g, Rectangle rect, Rectangle rect_read, StyleRow[] shows, SolidBrush fore, SolidBrush foreEnable, SolidBrush forecolumn, Font column_font, int sx, int sy, float radius)
        {
            if (fixedColumnL != null && sx > 0)
            {
                var save = g.Save();
                try
                {
                    var last = shows[shows.Length - 1].row.cells[fixedColumnL[fixedColumnL.Count - 1]];
                    var rect_Fixed = new Rectangle(rect.X, rect.Y, last.RECT.Right, rect.Height);

                    GraphicsPath? clipath = null;

                    #region 绘制阴影

                    if (_gap.Width > 0)
                    {
                        int gap = (int)(_gap.Width * Dpi);
                        var rect_show = new Rectangle(rect.X + last.RECT.Right - gap, rect_Fixed.Y, gap * 2, rect_Fixed.Height);
                        using (var brush = new LinearGradientBrush(rect_show, Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name), Color.Transparent, 0F))
                        {
                            g.Fill(brush, rect_show);
                        }
                    }
                    if (radius > 0)
                    {
                        clipath = Helper.RoundPath(rect_Fixed, radius, true, false, false, !visibleHeader);
                        g.SetClip(clipath, CombineMode.Intersect);
                        g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), clipath);
                    }
                    else
                    {
                        g.SetClip(rect_Fixed, CombineMode.Intersect);
                        g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), rect_Fixed);
                    }

                    #endregion

                    g.TranslateTransform(0, -sy);
                    foreach (var row in shows)
                    {
                        PaintBgRowFront(g, row);
                        PaintItemBgRow(g, row.row);
                        foreach (int fixedIndex in fixedColumnL) PaintItemFixed(g, row.row.cells[fixedIndex], row.row.ENABLE, row.row.ENABLE ? fore : foreEnable, row.style);
                    }
                    g.ResetTransform();
                    if (!fixedHeader) g.TranslateTransform(0, bordered ? 0 : -sy);
                    if (dividerHs.Length > 0) PaintBorderH(g, dividerHs);

                    clipath?.Dispose();
                }
                catch { }
                g.Restore(save);
            }
        }
        void PaintFixedSummaryR(Canvas g, Rectangle rect, Rectangle rect_read, StyleRow[] shows, SolidBrush fore, SolidBrush foreEnable, SolidBrush forecolumn, Font column_font, int sx, int sy, float radius)
        {
            if (fixedColumnR != null && ScrollBar.ShowX)
            {
                var save = g.Save();
                try
                {
                    var lastrow = shows[shows.Length - 1];
                    int scrollBar = ScrollBar.ShowY ? ScrollBar.SIZE : 0, rectR = rect_read.Right - scrollBar;
                    CELL first = lastrow.row.cells[fixedColumnR[fixedColumnR.Count - 1]], last = lastrow.row.cells[fixedColumnR[0]];
                    if (sx + rectR < last.RECT.Right)
                    {
                        int sFixedR = last.RECT.Right - rectR;
                        int w = last.RECT.Right - first.RECT.Left + scrollBar;

                        var rect_Fixed = new Rectangle(rect_read.Right - w, rect_read.Y, w, rect_read.Height);

                        GraphicsPath? clipath = null;

                        #region 绘制阴影

                        if (_gap.Width > 0)
                        {
                            int gap = (int)(_gap.Width * Dpi);
                            var rect_show = new Rectangle(rect_Fixed.X - gap, rect_Fixed.Y, gap * 2, rect_Fixed.Height);
                            using (var brush = new LinearGradientBrush(rect_show, Color.Transparent, Colour.FillSecondary.Get(ColorScheme, nameof(Table), Name), 0F))
                            {
                                g.Fill(brush, rect_show);
                            }
                        }
                        if (radius > 0)
                        {
                            clipath = Helper.RoundPath(rect_Fixed, radius, false, true, !visibleHeader, false);
                            g.SetClip(clipath, CombineMode.Intersect);
                            g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), clipath);
                        }
                        else
                        {
                            g.SetClip(rect_Fixed, CombineMode.Intersect);
                            g.Fill(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name), rect_Fixed);
                        }

                        #endregion

                        g.TranslateTransform(0, -sy);
                        foreach (var row in shows) PaintBgRowFront(g, row);
                        g.ResetTransform();
                        g.TranslateTransform(-sFixedR, -sy);
                        foreach (var row in shows)
                        {
                            foreach (int fixedIndex in fixedColumnR)
                            {
                                PaintItemBg(g, row.row.cells[fixedIndex]);
                                PaintItemFixed(g, row.row.cells[fixedIndex], row.row.ENABLE, row.row.ENABLE ? fore : foreEnable, row.style);
                            }
                        }
                        g.ResetTransform();
                        g.TranslateTransform(0, -sy);
                        g.ResetTransform();

                        g.TranslateTransform(-sFixedR, 0);
                        if (dividerHs.Length > 0) PaintBorderH(g, dividerHs);

                        clipath?.Dispose();
                    }
                }
                catch { }

                g.Restore(save);
            }
        }

        #endregion

        #region 合并

        void PaintMergeCells(Canvas g, RowTemplate[] rows, int sx, int sy, SolidBrush fore, SolidBrush foreEnable)
        {
            if (CellRanges == null || CellRanges.Length == 0) return;
            var state = g.Save();
            if (visibleHeader && fixedHeader) g.SetClip(new Rectangle(rect_read.X, rect_read.Y + rows[0].Height, rect_read.Width, rect_read.Height));
            g.TranslateTransform(-sx, -sy);
            using (var bg = new SolidBrush(back ?? Colour.BgBase.Get(ColorScheme, nameof(Table), Name)))
            {
                foreach (var it in CellRanges) PaintMergeCells(g, rows, bg, fore, foreEnable, it);
            }
            g.Restore(state);
        }

        void PaintMergeCells(Canvas g, RowTemplate[] rows, SolidBrush bg, SolidBrush fore, SolidBrush foreEnable, CellRange range)
        {
            if (range.FirstRow == range.LastRow)
            {
                foreach (var item in rows)
                {
                    if (item.INDEX_REAL == range.FirstRow)
                    {
                        PaintMergeCells(g, bg, fore, foreEnable, item.cells[range.FirstColumn], item.cells[range.LastColumn]);
                        return;
                    }
                }
            }
            else
            {
                CELL? first = null, last = null;
                foreach (var item in rows)
                {
                    if (item.INDEX_REAL == range.FirstRow)
                    {
                        first = item.cells[range.FirstColumn];
                        if (last == null) continue;
                        PaintMergeCells(g, bg, fore, foreEnable, first, last);
                        return;
                    }
                    else if (item.INDEX_REAL == range.LastRow)
                    {
                        last = item.cells[range.LastColumn];
                        if (first == null) continue;
                        PaintMergeCells(g, bg, fore, foreEnable, first, last);
                        return;
                    }
                }
            }
        }

        void PaintMergeCells(Canvas g, SolidBrush bg, SolidBrush fore, SolidBrush foreEnable, CELL first, CELL last)
        {
            var state = g.Save();
            var rect = RectMergeCells(first, last, out bool fz);
            g.Fill(bg, rect);
            PaintBgSelect(g, first.ROW, rect);
            PaintBgHover(g, first.ROW, rect);

            PaintBorder(g, rect);

            #region 绘制内容

            if (first.mergeW != rect.Width)
            {
                first.mergeW = rect.Width;
                int ox = 0;
                if (first.COLUMN.EqualsKeyTree(TreeKey))
                {
                    int treesize = (int)(TreeButtonSize * Dpi), gapTree = (int)(_gapTree * Dpi);
                    ox = gapTree * first.ROW.Depth + (gapTree + treesize);
                }
                var gap = new TableGaps(_gap, Dpi);
                var font_size = g.MeasureString(Config.NullText, Font);
                var text_size = first.GetSize(g, Font, font_size, rect.Width, gap);
                first.SetSize(g, Font, text_size, rect, ox, gap);
            }
            PaintItem(g, first, first.ROW.ENABLE, first.ROW.ENABLE ? fore : foreEnable);

            #endregion

            g.Restore(state);
        }

        Rectangle RectMergeCells(CELL first, CELL last, out bool fz)
        {
            fz = false;
            if (last.RECT.X >= first.RECT.X && last.RECT.Y >= first.RECT.Y) return new Rectangle(first.RECT.X, first.RECT.Y, last.RECT.Right - first.RECT.X, last.RECT.Bottom - first.RECT.Y);
            else if (last.RECT.X >= first.RECT.X)
            {
                fz = true;
                return new Rectangle(first.RECT.X, last.RECT.Y, last.RECT.Right - first.RECT.X, first.RECT.Bottom - last.RECT.Y);
            }
            else return new Rectangle(last.RECT.X, last.RECT.Y, first.RECT.Right - last.RECT.X, first.RECT.Bottom - last.RECT.Y);
        }

        #endregion

        #region 复选/选择框

        internal static PointF[] PaintArrow(RectangleF rect)
        {
            float size = rect.Height * 0.15F, size2 = rect.Height * 0.2F, size3 = rect.Height * 0.26F;
            return new PointF[] {
                new PointF(rect.X+size,rect.Y+rect.Height/2),
                new PointF(rect.X+rect.Width*0.4F,rect.Y+(rect.Height-size3)),
                new PointF(rect.X+rect.Width-size2,rect.Y+size2),
            };
        }

        #endregion

        #region 边框

        void PaintBorder(Canvas g, DividerList[] dividers) => PaintBorder(g, dividers, 0);
        void PaintBorder(Canvas g, DividerList[] dividers, int s)
        {
            var color = borderColor ?? Colour.BorderColor.Get(ColorScheme, nameof(Table), Name);
            float border = BorderCellWidth * Dpi;
            switch (BorderRenderMode)
            {
                case TableBorderMode.None:
                    int sp = (int)border, sp2 = sp / 2;
                    for (int i = s; i < dividers.Length; i++)
                    {
                        var divider = dividers[i];
                        g.Fill(color, new Rectangle(divider.b, divider.a - sp2, divider.c, sp));
                    }
                    break;
                case TableBorderMode.Pen:
                    using (var pen = new Pen(color, border))
                    {
                        for (int i = s; i < dividers.Length; i++)
                        {
                            var divider = dividers[i];
                            g.DrawBorderLine(pen, divider.b, divider.a, divider.b + divider.c, divider.a);
                        }
                    }
                    break;
                case TableBorderMode.High:
                    var half = border / 2F;
                    for (int i = s; i < dividers.Length; i++)
                    {
                        var divider = dividers[i];
                        g.Fill(color, new RectangleF(divider.b, divider.a - half, divider.c, border));
                    }
                    break;
            }
        }
        void PaintBorder(Canvas g, DividerList it)
        {
            var color = borderColor ?? Colour.BorderColor.Get(ColorScheme, nameof(Table), Name);
            float border = BorderCellWidth * Dpi;
            switch (BorderRenderMode)
            {
                case TableBorderMode.None:
                    int sp = (int)border, sp2 = sp / 2;
                    g.Fill(color, new Rectangle(it.b, it.a - sp2, it.c, sp));
                    break;
                case TableBorderMode.Pen:
                    using (var pen = new Pen(color, border))
                    {
                        g.DrawBorderLine(pen, it.b, it.a, it.b + it.c, it.a);
                    }
                    break;
                case TableBorderMode.High:
                    var half = border / 2F;
                    g.Fill(color, new RectangleF(it.b, it.a - half, it.c, border));
                    break;
            }
        }
        void PaintBorderH(Canvas g, DividerList[] dividers)
        {
            var color = borderColor ?? Colour.BorderColor.Get(ColorScheme, nameof(Table), Name);
            float border = BorderCellWidth * Dpi;
            switch (BorderRenderMode)
            {
                case TableBorderMode.None:
                    int sp = (int)border, sp2 = sp / 2;
                    foreach (var it in dividers)
                    {
                        g.Fill(color, new RectangleF(it.a - sp2, it.b, sp, it.c));
                    }
                    break;
                case TableBorderMode.Pen:
                    using (var pen = new Pen(color, border))
                    {
                        foreach (var it in dividers) g.DrawBorderLine(pen, it.a, it.b, it.a, it.b + it.c);
                    }
                    break;
                case TableBorderMode.High:
                    var half = border / 2F;
                    foreach (var it in dividers) g.Fill(color, new RectangleF(it.a - half, it.b, border, it.c));
                    break;
            }
        }
        void PaintBorder(Canvas g, Rectangle rect)
        {
            var color = borderColor ?? Colour.BorderColor.Get(ColorScheme, nameof(Table), Name);
            float border = BorderCellWidth * Dpi;
            switch (BorderRenderMode)
            {
                case TableBorderMode.None:
                    int sp = (int)border, sp2 = sp / 2;
                    g.Fill(color, new RectangleF(rect.X, rect.Y - sp2, rect.Width, sp));// 上边
                    g.Fill(color, new RectangleF(rect.X, rect.Bottom - sp2, rect.Width, sp));// 下边
                    g.Fill(color, new RectangleF(rect.X - sp2, rect.Y, sp, rect.Height));// 左边
                    g.Fill(color, new RectangleF(rect.Right - sp2, rect.Y, sp, rect.Height));// 右边
                    break;
                case TableBorderMode.Pen:
                    using (var pen = new Pen(color, border))
                    {
                        g.Draw(pen, rect);
                    }
                    break;
                case TableBorderMode.High:
                    var half = border / 2F;
                    g.Fill(color, new RectangleF(rect.X, rect.Y - half, rect.Width, border));// 上边
                    g.Fill(color, new RectangleF(rect.X, rect.Bottom - half, rect.Width, border));// 下边
                    g.Fill(color, new RectangleF(rect.X - half, rect.Y, border, rect.Height));// 左边
                    g.Fill(color, new RectangleF(rect.Right - half, rect.Y, border, rect.Height));// 右边
                    break;
            }
        }

        #endregion

        void PaintEmpty(Canvas g, Rectangle rect, int offset) => g.PaintEmpty(rect, Font, fore ?? Colour.Text.GetSymbol(ColorScheme, "emptyFore", nameof(Table), Name), EmptyText, EmptyImage, offset, StringFormat(ColumnAlign.Center));

        public static FormatFlags StringFormat(Column column, bool isColumn) => isColumn ? StringFormat(column.ColAlign ?? column.Align, LineBreak: column.ColBreak) : StringFormat(column);

        public static FormatFlags StringFormat(Column column) => StringFormat(column.Align, column.Ellipsis, column.LineBreak);

        public static FormatFlags StringFormat(ColumnAlign Align, bool Ellipsis = false, bool LineBreak = false)
        {
            if (Ellipsis && LineBreak)
            {
                switch (Align)
                {
                    case ColumnAlign.Center:
                        return FormatFlags.Center | FormatFlags.NoWrapEllipsis;
                    case ColumnAlign.Left:
                        return FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.NoWrapEllipsis;
                    case ColumnAlign.Right:
                    default:
                        return FormatFlags.Right | FormatFlags.VerticalCenter | FormatFlags.NoWrapEllipsis;
                }
            }
            else if (Ellipsis)
            {
                switch (Align)
                {
                    case ColumnAlign.Center:
                        return FormatFlags.Center | FormatFlags.EllipsisCharacter;
                    case ColumnAlign.Left:
                        return FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.EllipsisCharacter;
                    case ColumnAlign.Right:
                    default:
                        return FormatFlags.Right | FormatFlags.VerticalCenter | FormatFlags.EllipsisCharacter;
                }
            }
            else if (LineBreak)
            {
                switch (Align)
                {
                    case ColumnAlign.Center:
                        return FormatFlags.Center;
                    case ColumnAlign.Left:
                        return FormatFlags.Left | FormatFlags.VerticalCenter;
                    case ColumnAlign.Right:
                    default:
                        return FormatFlags.Right | FormatFlags.VerticalCenter;
                }
            }
            else
            {
                switch (Align)
                {
                    case ColumnAlign.Center:
                        return FormatFlags.Center | FormatFlags.NoWrap;
                    case ColumnAlign.Left:
                        return FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.NoWrap;
                    case ColumnAlign.Right:
                    default:
                        return FormatFlags.Right | FormatFlags.VerticalCenter | FormatFlags.NoWrap;
                }
            }
        }

        public override Rectangle ReadRectangle => ClientRectangle.PaddingRect(Padding, Dpi, borderWidth / 2F);

        public override GraphicsPath RenderRegion
        {
            get
            {
                if (rows == null)
                {
                    var pathnull = new GraphicsPath();
                    pathnull.AddRectangle(ReadRectangle);
                    return pathnull;
                }
                if (radius > 0)
                {
                    if (visibleHeader) return Helper.RoundPath(rect_divider, radius * Dpi, true, true, false, false);
                    else return Helper.RoundPath(rect_divider, radius * Dpi);
                }
                var path = new GraphicsPath();
                path.AddRectangle(rect_divider);
                return path;
            }
        }
    }
}