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
    partial class Table
    {
        #region 鼠标

        #region 鼠标按下

        int shift_index = -1, mouseClicks = 1;

        //异步拖拽校验的序号：鼠标抬起或有新的按下时，未完成的校验结果作废
        int dragBeginToken;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            dragBeginToken++;
            cellMouseDown = null;
            btnMouseDown = null;
            if (ClipboardCopy) Focus();
            subForm?.IClose();
            subForm = null;
            CloseTip();
            mouseClicks = e.Clicks;
            var doubleClick = mouseClicks > 1;
            if (ScrollBar.MouseDownY(e.X, e.Y) && ScrollBar.MouseDownX(e.X, e.Y))
            {
                base.OnMouseDown(e);
                if (rows == null) return;
                OnTouchDown(e.X, e.Y);
                var db = CellContains(rows.List, true, e.X, e.Y);
                if (db == null || db.mode == CELLDBMode.Summary)
                {
                    SetFocusedCell(null);
                    return;
                }
                else
                {
                    if (OnCellClickBegin(db.cell.ROW.RECORD, db.cell.ROW.Type, db.i_row, db.i_cel, db.col, RealRect(db.cell.RECT, db.offset_xi, db.offset_y), e))
                    {
                        var style = CellFocusedStyle ?? Config.DefaultCellFocusedStyle;
                        if (style == TableCellFocusedStyle.None) SetFocusedCell(null);
                        else SetFocusedCell(db.cell);
                        if (dataSource is BindingSource bindingSource) bindingSource.Position = db.i_row - 1;
                        var it = db.cell.ROW;
                        if (db.mode > 0)
                        {
                            if (moveheaders.Length > 0)
                            {
                                foreach (var item in moveheaders)
                                {
                                    if (item.enable && item.rect.Contains(db.x, db.y))
                                    {
                                        item.x = e.X;
                                        Window.CanHandMessage = false;
                                        item.MouseDown = true;
                                        return;
                                    }
                                }
                            }
                            cellMouseDown = new DownCellTMP<CELL>(it, db.cell, db);
                            if (!doubleClick && db.col is ColumnCheck columnCheck && columnCheck.NoTitle)
                            {
                                if (e.Button == MouseButtons.Left && db.cell.CONTAIN_REAL(db.x, db.y))
                                {
                                    CheckAll(db.i_cel, columnCheck, !columnCheck.Checked);
                                    return;
                                }
                            }

                            if (db.cell is TCellColumn cellColumn && (cellColumn.rect_up.Contains(db.x - db.offset_x, db.y - db.offset_xi) ||
                                cellColumn.rect_down.Contains(db.x - db.offset_x, db.y - db.offset_xi) ||
                                (db.col.Filter != null && cellColumn.rect_filter_full.Contains(db.x - db.offset_x, db.y - db.offset_xi)))) return;
                            if (ColumnDragSort && db.col.DragSort)
                            {
#if !NET40
                                if (ColumnBeginDraggingAsync == null)
                                {
                                    if (OnColumnBeginDragging(db.i_cel, db.cell.COLUMN)) dragHeader = new DragHeader(e.X, e.Y, db.col.INDEX_REAL, e.X, db);
                                }
                                else BeginColumnDraggingAsync(db.i_cel, db.cell.COLUMN, db.col.INDEX_REAL, e.X, e.Y, db);
#else
                                if (OnColumnBeginDragging(db.i_cel, db.cell.COLUMN)) dragHeader = new DragHeader(e.X, e.Y, db.col.INDEX_REAL, e.X, db);
#endif
                                return;
                            }
                        }
                        else
                        {
                            if (db.col is ColumnSort sort && db.cell.CONTAIN_REAL(db.x, db.y))
                            {
#if !NET40
                                if (RowBeginDraggingAsync == null)
                                {
                                    if (OnRowBeginDragging(db.cell.ROW.RECORD, db.i_row)) dragBody = new DragHeader(e.X, e.Y, db.cell.ROW.INDEX, e.Y, db);
                                }
                                else BeginRowDraggingAsync(db.cell.ROW.RECORD, db.cell.ROW.INDEX, e.X, e.Y, db);
#else
                                if (OnRowBeginDragging(db.cell.ROW.RECORD, db.i_row)) dragBody = new DragHeader(e.X, e.Y, db.cell.ROW.INDEX, e.Y, db);
#endif
                                return;
                            }
                            if (db.cell.ROW.CanExpand && db.cell.ROW.RectExpand.Contains(db.x, db.y))
                            {
                                bool value = !db.cell.ROW.Expand;
                                if (OnExpandChanged(db.cell.ROW.RECORD, value))
                                {
                                    if (db.cell.ROW.RD == null) db.cell.ROW.Expand = value;
                                    else
                                    {
                                        db.cell.ROW.Expand = db.cell.ROW.RD.expand = value;
                                        if (db.cell.ROW.RD.SetValue("__EXPAND__", value) && isMVVM) return;
                                    }
                                    if (LoadLayout()) Invalidate();
                                }
                                return;
                            }
                            MouseDownRow(e, it, db);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 异步校验行拖拽是否允许，校验通过且鼠标仍按在同一位置时才创建拖拽体
        /// </summary>
#if !NET40
        async void BeginRowDraggingAsync(object record, int index, int x, int y, CELLDB db)
        {
            int token = dragBeginToken;
            bool allow;
            try { allow = await OnRowBeginDraggingAsync(record, index); }
            catch { allow = false; }
            if (!allow || token != dragBeginToken || IsDisposed) return;
            dragBody = new DragHeader(x, y, index, y, db);
        }

        /// <summary>
        /// 异步校验列拖拽是否允许，校验通过且鼠标仍按在同一位置时才创建拖拽体
        /// </summary>
        async void BeginColumnDraggingAsync(int indexOrigin, Column column, int indexReal, int x, int y, CELLDB db)
        {
            int token = dragBeginToken;
            bool allow;
            try { allow = await OnColumnBeginDraggingAsync(indexOrigin, column); }
            catch { allow = false; }
            if (!allow || token != dragBeginToken || IsDisposed) return;
            dragHeader = new DragHeader(x, y, indexReal, x, db);
        }
#endif

        void ApplyColumnEndDragging(List<int> sortHeader, int sourceIndex, int sourceRealIndex, int targetIndex)
        {
            sortHeader.RemoveAt(sourceIndex);
            // 调整插入位置，处理拖到最后位置的情况
            sortHeader.Insert(targetIndex, sourceRealIndex);
            SortHeader = sortHeader.ToArray();
            ExtractHeaderFixed();
            LoadLayout();
            OnColumnIndexChanged(sourceIndex, sourceRealIndex, targetIndex);
        }

        void ApplyRowEndDragging(DragHeader body, int di, int dim)
        {
            if (rows == null) return;
            //数据源可能已重建，索引失效时放弃应用
            if (body.i < 0 || body.im < 0 || body.i >= rows.List.Length || body.im >= rows.List.Length) return;
            if (dim == di)
            {
                var row = DragBodyTree(rows.List, body);
                if (row != null)
                {
                    int from = rows.List[body.i].INDEX_REAL_KEY, to = rows.List[body.im].INDEX_REAL_KEY;
                    //var keytree = columns![row.KeyTreeINDEX].KeyTree!;
                    //var list = ForTreeValue(GetRow(row.RECORD, keytree));
                    //if (list != null)
                    //{
                    //    var temp = list[from];
                    //    list[from] = list[to];
                    //    list[to] = temp;
                    //}
                    if (OnSortRowsTree(row.RECORD, from, to) && LoadLayout()) Invalidate();
                }
            }
            else
            {
                SetIndex(body.im);
                var sortData = new List<int>(rows.Length);
                foreach (var it in rows.List)
                {
                    int index = it.INDEX_REAL;
                    if (index > -1)
                    {
                        if (index == dim)
                        {
                            if (body.last) sortData.Add(index);
                            if (sortData.Contains(di)) sortData.Remove(di);
                            sortData.Add(di);
                        }
                        if (!sortData.Contains(index)) sortData.Add(index);
                    }
                }
                SortData = sortData.ToArray();
                LoadLayout();
                OnSortRows(-1);
            }
        }

        void MouseDownRow(MouseEventArgs e, RowTemplate it, CELLDB db)
        {
            cellMouseDown = new DownCellTMP<CELL>(it, db.cell, db);
            if (db.cell is Template template)
            {
                if (e.Button == MouseButtons.Left)
                {
                    foreach (var item in template.Value)
                    {
                        if (item is CellLink btn_template)
                        {
                            if (btn_template.Enabled)
                            {
                                if (btn_template.Rect.Contains(db.x, db.y))
                                {
                                    btnMouseDown = new DownCellTMP<CellLink>(it, btn_template, db);
                                    btn_template.ExtraMouseDown = true;
                                    OnCellButtonDown(btn_template, it.RECORD, it.Type, db.i_row, db.i_cel, db.col, RealRect(btn_template.Rect, db.offset_xi, db.offset_y), e);
                                    return;
                                }
                            }
                        }
                    }
                }
                else
                {
                    foreach (var item in template.Value)
                    {
                        if (item is CellLink btn_template)
                        {
                            if (btn_template.Enabled)
                            {
                                if (btn_template.Rect.Contains(db.x, db.y))
                                {
                                    btnMouseDown = new DownCellTMP<CellLink>(it, btn_template, db);
                                    OnCellButtonDown(btn_template, it.RECORD, it.Type, db.i_row, db.i_cel, db.col, RealRect(btn_template.Rect, db.offset_xi, db.offset_y), e);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }

        #endregion

        #region 鼠标松开

        protected override void OnMouseUp(MouseEventArgs e)
        {
            dragBeginToken++;
            base.OnMouseUp(e);
            var cellMDown = cellMouseDown;
            var btnMDown = btnMouseDown;
            cellMouseDown = null;
            btnMouseDown = null;
            if (moveheaders.Length > 0)
            {
                foreach (var item in moveheaders)
                {
                    if (item.MouseDown)
                    {
                        int width = item.GetWidth(item.x, e.X);
                        int oldWidth = item.width;
                        if (tmpcol_width.ContainsKey(item.i))
                        {
                            if (tmpcol_width[item.i] == width)
                            {
                                item.MouseDown = false;
                                Window.CanHandMessage = true;
                                OnTouchCancel();
                                return;
                            }
                            oldWidth = tmpcol_width[item.i];
                            tmpcol_width[item.i] = width;
                        }
                        else tmpcol_width.Add(item.i, width);
                        item.MouseDown = false;
                        Window.CanHandMessage = true;
                        LoadLayout();
                        Invalidate();
                        OnTouchCancel();
                        OnColumnWidthChanged(item.column, item.i, oldWidth, width);
                        return;
                    }
                }
            }
            if (dragHeader != null)
            {
                bool hand = dragHeader.hand;
                if (hand && dragHeader.enable && dragHeader.im != -1)
                {
                    //执行排序
                    if (columns == null) return;
                    var sortHeader = new List<int>(columns.Count);
                    if (SortHeader == null)
                    {
                        foreach (var it in columns) sortHeader.Add(it.INDEX_REAL);
                    }
                    else sortHeader.AddRange(SortHeader);

                    int sourceIndex = sortHeader.IndexOf(dragHeader.i), targetIndex = sortHeader.IndexOf(dragHeader.im);
                    int sourceRealIndex = sortHeader[sourceIndex];
                    var header = dragHeader;
                    if (OnColumnIndexChanging(sourceIndex, sourceRealIndex, targetIndex))
                    {
                        ApplyColumnEndDragging(sortHeader, sourceIndex, sourceRealIndex, targetIndex);
                        OnColumnEndDragging(header.i, targetIndex, header.db!.cell.COLUMN);
                    }
                }
                dragHeader = null;
                if (hand)
                {
                    Invalidate();
                    OnTouchCancel();
                    return;
                }
            }
            if (dragBody != null)
            {
                bool hand = dragBody.hand;
                if (hand && dragBody.enable && dragBody.im != -1)
                {
                    //执行排序
                    if (rows == null) return;
                    int dim = dragBody.im, di = dragBody.i;
                    foreach (var it in rows.List)
                    {
                        it.hover = false;
                        if (dragBody.im == it.INDEX)
                        {
                            it.hover = true;
                            dim = it.INDEX_REAL;
                        }
                        if (dragBody.i == it.INDEX) di = it.INDEX_REAL;
                    }
                    var body = dragBody;
                    ApplyRowEndDragging(body, di, dim);
                    OnRowEndDragging(body.db!.cell.ROW.RECORD, body.i, dim);
                }
                dragBody = null;
                if (hand)
                {
                    Invalidate();
                    OnTouchCancel();
                    return;
                }
            }
            if (ScrollBar.MouseUpY() && ScrollBar.MouseUpX())
            {
                if (rows == null) return;
                if (OnTouchUp())
                {
                    if (cellMDown == null)
                    {
                        if (!rowEditing) EditModeClose();
                        if (summaryCustomize && e.Button == MouseButtons.Right)
                        {
                            var celdb = CellContains(rows.List, false, e.X, e.Y);
                            if (celdb != null && celdb.mode == CELLDBMode.Summary) Summary_RClick(celdb);
                        }
                        ItemMouseClick(e);
                        return;
                    }
                    MouseUpRow(rows.List, cellMDown, btnMDown, e);
                }
                else
                {
                    if (btnMDown == null)
                    {
                        if (!rowEditing) EditModeClose();
                        return;
                    }
                    if (btnMDown.cell.ExtraMouseDown)
                    {
                        OnCellButtonUp(btnMDown.cell, btnMDown.row.RECORD, btnMDown.row.Type, btnMDown.i_row, btnMDown.i_cel, btnMDown.cell.PARENT.COLUMN, RealRect(btnMDown), e);
                        btnMDown.cell.ExtraMouseDown = false;
                    }
                }
            }
        }

        RowTemplate? DragBodyTree(RowTemplate[] rows, DragHeader dragBody)
        {
            int fromDepth = rows[dragBody.i].Depth - 1;
            for (int i = dragBody.i - 1; i > 1; i--)
            {
                if (rows[i].Depth == fromDepth) return rows[i];
            }
            return null;
        }

        internal bool Filter_PopupEndEventMethod(FilterOption option) => OnFilterPopupEnd(option);

        void MouseUpRow(RowTemplate[] rows, DownCellTMP<CELL> it, DownCellTMP<CellLink>? btn, MouseEventArgs e)
        {
            var db = CellContains(rows, true, e.X, e.Y);
            if (db == null || db.mode == CELLDBMode.Summary)
            {
                shift_index = -1;
                MouseUpBtn(it, btn, e);
                ItemMouseClick(e);
            }
            else if (it.i_row != db.i_row || it.i_cel != db.i_cel) MouseUpBtn(it, btn, e, db);
            else
            {
                if (MouseClickPenetration || MouseUpRowBefore(rows, it, btn, e, db))
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        if (MultipleRows && ModifierKeys.HasFlag(Keys.Shift))
                        {
                            if (shift_index == -1) SelectedIndexs = SetIndexs(db.i_row);
                            else
                            {
                                if (shift_index > db.i_row) SelectedIndexs = SetIndexs(db.i_row, shift_index);
                                else SelectedIndexs = SetIndexs(shift_index, db.i_row);
                            }
                        }
                        else if (MultipleRows && ModifierKeys.HasFlag(Keys.Control)) SelectedIndexs = SetIndexs(db.i_row);
                        else SelectedIndex = db.i_row;
                    }
                    shift_index = db.i_row;
                }

                if (MouseUpBtn(it, btn, e, db)) return;
                if (e.Button == MouseButtons.Left)
                {
                    if (it.cell is TCellCheck checkCell)
                    {
                        if (checkCell.CONTAIN_REAL(db.x, db.y))
                        {
                            if (checkCell.COLUMN is ColumnCheck columnCheck && columnCheck.Call != null)
                            {
                                var value = columnCheck.Call(!checkCell.Checked, it.row.RECORD, it.i_row, it.i_cel);
                                if (checkCell.Checked != value)
                                {
                                    SetValueCheck(checkCell, value);
                                    OnCheckedChanged(checkCell.Checked, it.row.RECORD, it.i_row, it.i_cel, db.col);
                                }
                            }
                            else if (checkCell.AutoCheck)
                            {
                                SetValueCheck(checkCell);
                                OnCheckedChanged(checkCell.Checked, it.row.RECORD, it.i_row, it.i_cel, db.col);
                            }
                        }
                    }
                    else if (it.cell is TCellRadio radioCell)
                    {
                        if (radioCell.CONTAIN_REAL(db.x, db.y) && !radioCell.Checked)
                        {
                            bool isok = false;
                            if (radioCell.COLUMN is ColumnRadio columnRadio && columnRadio.Call != null)
                            {
                                var value = columnRadio.Call(true, it.row.RECORD, it.i_row, it.i_cel);
                                if (value) isok = true;
                            }
                            else if (radioCell.AutoCheck) isok = true;
                            if (isok)
                            {
                                for (int i = 0; i < rows.Length; i++)
                                {
                                    if (i != it.i_row)
                                    {
                                        var cell_selno = rows[i].cells[it.i_cel];
                                        if (cell_selno is TCellRadio radioCell2 && radioCell2.Checked) SetValueCheck(radioCell2, false);
                                    }
                                }
                                SetValueCheck(radioCell, true);
                                OnCheckedChanged(radioCell.Checked, it.row.RECORD, it.i_row, it.i_cel, db.col);
                            }
                        }
                    }
                    else if (it.cell is TCellSwitch switchCell)
                    {
                        if (switchCell.CONTAIN_REAL(db.x, db.y) && !switchCell.Loading)
                        {
                            if (switchCell.COLUMN is ColumnSwitch columnSwitch && columnSwitch.Call != null)
                            {
                                switchCell.Loading = true;
                                ITask.Run(() =>
                                {
                                    var value = columnSwitch.Call(!switchCell.Checked, it.row.RECORD, it.i_row, it.i_cel);
                                    if (switchCell.Checked == value) return;
                                    SetValueCheck(switchCell, value);
                                }).ContinueWith(action => switchCell.Loading = false);
                            }
                            else if (switchCell.AutoCheck)
                            {
                                SetValueCheck(switchCell);
                                OnCheckedChanged(switchCell.Checked, it.row.RECORD, it.i_row, it.i_cel, db.col);
                            }
                        }
                    }
                    else if (it.cell is Template template)
                    {
                        foreach (var item in template.Value)
                        {
                            if (item is CellCheckbox checkbox)
                            {
                                if (checkbox.Rect.Contains(db.x, db.y) && checkbox.Enabled && checkbox.AutoCheck)
                                {
                                    checkbox.Checked = !checkbox.Checked;
                                }
                            }
                            else if (item is CellRadio radio)
                            {
                                if (radio.Rect.Contains(db.x, db.y) && radio.Enabled && radio.AutoCheck)
                                {
                                    radio.Checked = !radio.Checked;
                                }
                            }
                            else if (item is CellSwitch _switch)
                            {
                                if (_switch.Rect.Contains(db.x, db.y) && _switch.Enabled && _switch.AutoCheck)
                                {
                                    _switch.Checked = !_switch.Checked;
                                }
                            }
                        }
                    }
                    else if (it.row.IsColumn && it.cell is TCellColumn col)
                    {
                        if (it.cell.COLUMN.Filter != null && col.rect_filter_full.Contains(db.x - col.offsetx, db.y - col.offsety))
                        {
                            //点击筛选
                            var focusColumn = it.cell.COLUMN;
                            if (OnFilterPopupBegin(focusColumn, out var customSource, out var fnt, out var filterHeight))
                            {
                                fnt ??= Font;
                                int tmp_offset = col.offsetx - db.offset_xi;
                                var editor = new FilterControl(this, fnt, focusColumn, customSource);
                                if (filterHeight.HasValue) editor.Height = filterHeight.Value;
                                editor.Set(new Popover.Config(this, editor)
                                {
                                    Dpi = (fnt.Size / 10F) * Dpi,
                                    Tag = focusColumn.Filter,
                                    ArrowAlign = TAlign.Bottom,
                                    Font = fnt,
                                    Offset = new Rectangle(col.rect_filter.X + tmp_offset, col.rect_filter.Y + col.offsety, col.rect_filter.Width, col.rect_filter.Height),
                                    Padding = new Size(6, 6)
                                }.open());
                            }
                            return;
                        }
                        if (it.cell.COLUMN.SortOrder)
                        {
                            //点击排序
                            SortMode sortMode = SortMode.NONE;
                            int r_x_f = db.x - col.offsetx, r_y_f = db.y - col.offsety;
                            if (col.rect_up.Contains(r_x_f, r_y_f)) sortMode = SortMode.ASC;
                            else if (col.rect_down.Contains(r_x_f, r_y_f)) sortMode = SortMode.DESC;
                            else
                            {
                                sortMode = col.COLUMN.SortMode + 1;
                                if (sortMode > SortMode.DESC) sortMode = SortMode.NONE;
                            }
                            if (col.COLUMN.SetSortMode(sortMode))
                            {
                                foreach (var item in it.row.cells)
                                {
                                    if (item.COLUMN.SortOrder && item.INDEX != it.i_cel) item.COLUMN.SetSortMode(SortMode.NONE);
                                }
                                var result = OnSortModeChanged(sortMode, col.COLUMN);
                                if (result) Invalidate();
                                else
                                {
                                    Invalidate();
                                    switch (sortMode)
                                    {
                                        case SortMode.ASC:
                                            SortDataASC(col.COLUMN);
                                            break;
                                        case SortMode.DESC:
                                            SortDataDESC(col.COLUMN);
                                            break;
                                        case SortMode.NONE:
                                        default:
                                            SortData = null;
                                            break;
                                    }
                                    LoadLayout();
                                    OnSortRows(it.i_cel);
                                }
                            }
                        }
                    }
                }
                var doubleClick = ItemMouseClick(it.row.RECORD, it.row.Type, db.i_row, db.i_cel, db.col, RealRect(db.cell.RECT, db.offset_xi, db.offset_y), e);
                if (e.Button == MouseButtons.Left && editmode == (doubleClick ? TEditMode.DoubleClick : TEditMode.Click))
                {
                    if (rowEditing) return;
                    EditModeClose();
                    int i_row = db.i_row, i_cel = db.i_cel;
                    db.cell = RealCELL(db.cell, rows, ref i_row, ref i_cel, ref it, out var crect);
                    if (CanEditMode(db.cell))
                    {
                        int val = ScrollLine(crect, RealRegionRow(rows));
                        OnEditMode(it.row, db.cell, crect, i_row, i_cel, db.col, db.offset_xi, db.offset_y - val, true);
                    }
                }
            }
        }

        bool MouseUpRowBefore(RowTemplate[] rows, DownCellTMP<CELL> it, DownCellTMP<CellLink>? btn, MouseEventArgs e, CELLDB db)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (btn?.cell.Rect.Contains(db.x, db.y) ?? false) return true;

                if (it.cell is TCellCheck checkCell)
                {
                    if (checkCell.CONTAIN_REAL(db.x, db.y)) return false;
                }
                else if (it.cell is TCellRadio radioCell)
                {
                    if (radioCell.CONTAIN_REAL(db.x, db.y) && !radioCell.Checked) return false;
                }
                else if (it.cell is TCellSwitch switchCell)
                {
                    if (switchCell.CONTAIN_REAL(db.x, db.y) && !switchCell.Loading) return false;
                }
                else if (it.cell is Template template)
                {
                    foreach (var item in template.Value)
                    {
                        if (item is CellCheckbox checkbox)
                        {
                            if (checkbox.Rect.Contains(db.x, db.y) && checkbox.Enabled) return false;
                        }
                        else if (item is CellRadio radio)
                        {
                            if (radio.Rect.Contains(db.x, db.y) && radio.Enabled) return false;
                        }
                        else if (item is CellSwitch _switch)
                        {
                            if (_switch.Rect.Contains(db.x, db.y) && _switch.Enabled) return false;
                        }
                    }
                }
                else if (it.row.IsColumn && it.cell is TCellColumn col)
                {
                    if (it.cell.COLUMN.Filter != null)
                    {
                        if (col.rect_filter_full.Contains(db.x - col.offsetx, db.y - col.offsety)) return false;
                    }
                    else if (it.cell.COLUMN.SortOrder)
                    {
                        int r_x_f = db.x - col.offsetx, r_y_f = db.y - col.offsety;
                        if (col.rect_up.Contains(r_x_f, r_y_f) || col.rect_down.Contains(r_x_f, r_y_f)) return false;
                    }
                }
                bool enterEdit = editmode == (mouseClicks > 1 ? TEditMode.DoubleClick : TEditMode.Click);
                if (enterEdit && CanEditMode(db.cell)) return false;
            }
            return true;
        }

        bool MouseUpBtn(DownCellTMP<CELL> it, DownCellTMP<CellLink>? btn, MouseEventArgs e, CELLDB db)
        {
            if (btn == null) return false;
            btn.cell.ExtraMouseDown = false;
            bool r = btn.cell.Rect.Contains(db.x, db.y);
            if (r && e.Button == MouseButtons.Left)
            {
                btn.cell.Click();
                if (btn.cell.DropDownItems != null && btn.cell.DropDownItems.Count > 0)
                {
                    subForm?.IClose();
                    subForm = null;
                    var rect = btn.cell.Rect;
                    rect.Offset(-db.offset_xi, -db.offset_y);
                    subForm = new LayeredFormSelectDown(this, btn.cell.DropDownItems, btn.cell, rect);
                    subForm.Show(this);
                }
                MouseUpButtonEvent(it, btn, e, db, true);
                return true;
            }
            MouseUpButtonEvent(it, btn, e, db, r);
            return false;
        }
        bool MouseUpBtn(DownCellTMP<CELL> it, DownCellTMP<CellLink>? btn, MouseEventArgs e)
        {
            if (btn == null) return false;
            btn.cell.ExtraMouseDown = false;
            OnCellButtonUp(btn.cell, it.row.RECORD, it.row.Type, it.i_row, it.i_cel, btn.col, RealRect(btn.cell.Rect, it.offset_xi, it.offset_y), e);
            return false;
        }
        void MouseUpButtonEvent(DownCellTMP<CELL> it, DownCellTMP<CellLink> btn, MouseEventArgs e, CELLDB db, bool responseClick)
        {
            OnCellButtonUp(btn.cell, it.row.RECORD, it.row.Type, it.i_row, it.i_cel, db.col, RealRect(btn.cell.Rect, db.offset_xi, db.offset_y), e);
            if (responseClick) OnCellButtonClick(btn.cell, it.row.RECORD, it.row.Type, it.i_row, it.i_cel, db.col, RealRect(btn.cell.Rect, db.offset_xi, db.offset_y), e);
        }
        LayeredFormSelectDown? subForm;

        #endregion

        #region 鼠标移动

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (moveheaders.Length > 0)
            {
                foreach (var item in moveheaders)
                {
                    if (item.MouseDown)
                    {
                        int width = item.GetWidth(item.x, e.X);
                        if (tmpcol_width.ContainsKey(item.i))
                        {
                            if (tmpcol_width[item.i] == width) return;
                            tmpcol_width[item.i] = width;
                        }
                        else tmpcol_width.Add(item.i, width);
                        if (LoadLayout()) Invalidate();
                        SetCursor(CursorType.VSplit);
                        return;
                    }
                }
            }
            if (dragHeader != null)
            {
                dragHeader.SetEnable(e.X, e.Y);
                SetCursor(CursorType.SizeAll);
                dragHeader.hand = true;
                dragHeader.xr = e.X - dragHeader.x;
                if (rows == null) return;
                int xr = dragHeader.x + dragHeader.xr;
                var cells = rows.First.cells;
                dragHeader.last = e.X > dragHeader.x;

                var db = CellContains(rows.List, false, xr, e.Y);
                if (db != null)
                {
                    if (db.col.INDEX_REAL == dragHeader.i) dragHeader.im = -1;
                    else dragHeader.im = db.col.INDEX_REAL;
                    Invalidate();
                    return;
                }
                var last = cells[cells.Length - 1].COLUMN.INDEX_REAL;
                if (last == dragHeader.i) dragHeader.im = -1;
                else dragHeader.im = last;
                Invalidate();
                return;
            }
            if (dragBody != null)
            {
                dragBody.SetEnable(e.X, e.Y);
                SetCursor(CursorType.SizeAll);
                dragBody.hand = true;
                dragBody.xr = e.Y - dragBody.x;
                if (rows == null) return;
                int yr = dragBody.x + dragBody.xr;
                dragBody.last = e.Y > dragBody.x;

                var db = CellContains(rows.List, false, e.X, yr);
                if (db != null)
                {
                    if (db.i_row == dragBody.i) dragBody.im = -1;
                    else dragBody.im = db.i_row;
                    Invalidate();
                    return;
                }
                int last_i = rows.Length - 1 - rowSummary;
                var last_row = rows.List[last_i];
                if (last_row.INDEX == dragBody.i) dragBody.im = -1;
                else dragBody.im = last_row.INDEX;
                Invalidate();
                return;
            }
            if (ScrollBar.MouseMoveY(e.X, e.Y) && ScrollBar.MouseMoveX(e.X, e.Y))
            {
                if (OnTouchMove(e.X, e.Y))
                {
                    if (rows == null || inEditMode) return;
                    var db = CellContains(rows.List, true, e.X, e.Y);
                    if (db == null || db.mode == CELLDBMode.Summary)
                    {
                        hovers = -1;
                        rows.HoverLeave();
                        SetCursor(false);
                    }
                    else
                    {
                        hovers = db.cell.ROW.INDEX;
                        if (db.mode > 0)
                        {
                            hovers = -1;
                            rows.HoverLeave();
                            var cel = (TCellColumn)db.cell;
                            if (moveheaders.Length > 0)
                            {
                                foreach (var item in moveheaders)
                                {
                                    if (item.enable && item.rect.Contains(db.x, db.y))
                                    {
                                        SetCursor(CursorType.VSplit);
                                        return;
                                    }
                                }
                            }
                            if (has_check && cel.COLUMN is ColumnCheck columnCheck && columnCheck.NoTitle && cel.CONTAIN_REAL(db.x, db.y)) SetCursor(true);
                            else if (cel.COLUMN.SortOrder) SetCursor(true);
                            else if (cel.COLUMN.Filter != null && cel.rect_filter_full.Contains(db.x - cel.offsetx, db.y - cel.offsety)) SetCursor(true);
                            else if (ColumnDragSort && cel.COLUMN.DragSort) SetCursor(CursorType.SizeAll);
                            else SetCursor(false);
                        }
                        else
                        {
                            int countmove = rows.HoverLeave(db);
                            if (countmove > 0) SetCursor(CursorType.SizeAll);
                            else
                            {
                                if (db.cell.ROW.CanExpand && db.cell.ROW.RectExpand.Contains(db.x, db.y))
                                {
                                    SetCursor(true);
                                    return;
                                }
                                SetCursor(MouseMoveRow(db, e));
                            }
                        }
                    }
                }
            }
            else ILeave();
        }

        #region 鼠标悬浮

        protected override bool CanMouseMove { get; set; } = true;
        protected override bool OnMouseHover(int x, int y)
        {
            if (rows == null || inEditMode) return false;
            var db = CellContains(rows.List, false, x, y);
            if (db == null || db.mode == CELLDBMode.Summary)
            {
                tmp = null;
                CloseTip();
                OnCellHover();
            }
            else
            {
                OnCellHover(db.cell.ROW.RECORD, db.cell.ROW.Type, db.i_row, db.i_cel, db.col, RealRect(db.cell.RECT, db.offset_xi, db.offset_y), new MouseEventArgs(MouseButtons.None, 0, x, y, 0));
                if (db.mode == 0)
                {
                    var it = MouseHoverRow(db);
                    if (tmp == it) return false;
                    tmp = it;
                    CloseTip();
                    if (it == null) return false;
                    if (it is CellLink btn_template)
                    {
                        if (btn_template.Tooltip != null)
                        {
                            OpenTip(RealRect(btn_template.Rect, db.offset_xi, db.offset_y), btn_template.Tooltip);
                            return true;
                        }
                    }
                    else if (it is CellImage img_template)
                    {
                        if (img_template.Tooltip != null)
                        {
                            OpenTip(RealRect(img_template.Rect, db.offset_xi, db.offset_y), img_template.Tooltip);
                            return true;
                        }
                    }
                    else if (it is CELL cell)
                    {
                        var text = cell.ToString();
                        if (!string.IsNullOrEmpty(text) && !db.col.LineBreak && cell.MinWidth > cell.RECT_REAL.Width + 1)
                        {
                            OpenTip(RealRect(cell.RECT_REAL, db.offset_xi, db.offset_y), text);
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        object? tmp;

        bool MouseMoveRow(CELLDB db, MouseEventArgs e)
        {
            if (db.cell is TCellCheck checkCell)
            {
                if (checkCell.AutoCheck && checkCell.CONTAIN_REAL(db.x, db.y)) return true;
                return false;
            }
            else if (db.cell is TCellRadio radioCell)
            {
                if (radioCell.AutoCheck && radioCell.CONTAIN_REAL(db.x, db.y)) return true;
                return false;
            }
            else if (db.cell is TCellSwitch switchCell)
            {
                if ((switchCell.AutoCheck || (switchCell.COLUMN is ColumnSwitch columnSwitch && columnSwitch.Call != null)))
                {
                    switchCell.ExtraMouseHover = switchCell.CONTAIN_REAL(db.x, db.y);
                    if (switchCell.ExtraMouseHover) return true;
                }
                else switchCell.ExtraMouseHover = false;
                return false;
            }
            else if (db.cell is Template template)
            {
                int hand = 0;
                foreach (var item in template.Value)
                {
                    if (item is CellLink btn_template)
                    {
                        if (btn_template.Enabled)
                        {
                            btn_template.ExtraMouseHover = btn_template.Rect.Contains(db.x, db.y);
                            if (btn_template.ExtraMouseHover) hand++;
                        }
                        else btn_template.ExtraMouseHover = false;
                    }
                    else if (item is CellCheckbox checkbox_template)
                    {
                        if (checkbox_template.Enabled && checkbox_template.AutoCheck)
                        {
                            checkbox_template.ExtraMouseHover = checkbox_template.Rect.Contains(db.x, db.y);
                            if (checkbox_template.ExtraMouseHover) hand++;
                        }
                        else checkbox_template.ExtraMouseHover = false;
                    }
                    else if (item is CellRadio radio_template)
                    {
                        if (radio_template.Enabled && radio_template.AutoCheck)
                        {
                            radio_template.ExtraMouseHover = radio_template.Rect.Contains(db.x, db.y);
                            if (radio_template.ExtraMouseHover) hand++;
                        }
                        else radio_template.ExtraMouseHover = false;
                    }
                    else if (item is CellSwitch switch_template)
                    {
                        if (switch_template.Enabled && switch_template.AutoCheck)
                        {
                            switch_template.ExtraMouseHover = switch_template.Rect.Contains(db.x, db.y);
                            if (switch_template.ExtraMouseHover) hand++;
                        }
                        else switch_template.ExtraMouseHover = false;
                    }
                }
                return hand > 0;
            }
            return false;
        }
        object? MouseHoverRow(CELLDB db)
        {
            if (db.cell is TCellCheck) return null;
            else if (db.cell is TCellRadio) return null;
            else if (db.cell is TCellSwitch) return null;
            else if (db.cell is Template template)
            {
                var tipcel = MouseHoverCell(template, db.x, db.y);
                if (tipcel == null) return null;
                else
                {
                    if (tipcel is CellLink btn_template) return btn_template;
                    else if (tipcel is CellImage img_template) return img_template;
                }
            }
            else if (ShowTip) return db.cell;
            return null;
        }
        ICell? MouseHoverCell(Template template, int x, int y)
        {
            foreach (var item in template.Value)
            {
                if (item is CellLink btn_template)
                {
                    if (btn_template.Enabled && btn_template.Rect.Contains(x, y)) return btn_template;
                }
                else if (item is CellImage img_template)
                {
                    if (img_template.Rect.Contains(x, y)) return img_template;
                }
            }
            return null;
        }

        #region Tip

        TooltipForm? toolTip;

        public void CloseTip()
        {
            toolTip?.IClose();
            toolTip = null;
        }

        public virtual void OpenTip(Rectangle rect, string tooltip, TooltipConfig? config = null)
        {
            if (toolTip == null)
            {
                toolTip = new TooltipForm(this, rect, tooltip, config ?? TooltipConfig ?? new TooltipConfig
                {
                    Font = Font,
                    ArrowAlign = TAlign.Top,
                }, true);
                toolTip.Show(this);
            }
            else if (toolTip.SetText(rect, tooltip))
            {
                CloseTip();
                OpenTip(rect, tooltip);
            }
        }
        public virtual void OpenTip(CELL cell, int x, int y, string tooltip, TooltipConfig? config = null)
        {
            if (cell == null || rows == null) return;
            var db = CellContains(rows.List, false, x, y);
            if (db == null) return;
            OpenTip(RealRect(cell.RECT_REAL, db.offset_xi, db.offset_y), tooltip, config);
        }

        #endregion

        #endregion

        #endregion

        #region 判断是否在内部

        CELLDB? CellContains(RowTemplate[] rows, bool sethover, int ex, int ey)
        {
            int sx = ScrollBar.ValueX, sy = ScrollBarRealY;
            int px = ex + sx, py = ey + sy;
            if (summary == null) return CellContainsCore(rows, sethover, ex, ey, sx, sy, px, py);
            else
            {
                var row_tmp = new List<RowTemplate>(rows.Length);
                foreach (var it in rows)
                {
                    if (it.IsSummary)
                    {
                        if (sFixedB == -1)
                        {
                            if (it.CONTAINS(ex, py) && CellContains(it, ex, ey, sx, sy, px, py, out var tmp))
                            {
                                tmp!.mode = CELLDBMode.Summary;
                                return tmp;
                            }
                        }
                        else
                        {
                            int eyb = ey + sFixedB;
                            if (it.CONTAINS(ex, eyb) && CellContains(it, ex, ey, eyb, sx, sy, px, py, out var tmp))
                            {
                                tmp!.mode = CELLDBMode.Summary;
                                return tmp;
                            }
                        }
                    }
                    else row_tmp.Add(it);
                }
                return CellContainsCore(row_tmp, sethover, ex, ey, sx, sy, px, py);
            }
        }
        CELLDB? CellContainsCore(IList<RowTemplate> rows, bool sethover, int ex, int ey, int sx, int sy, int px, int py)
        {
            foreach (var it in rows)
            {
                if (it.IsColumn)
                {
                    if (fixedHeader)
                    {
                        if (CellContainsFixed(it, ex, ey, sx, sy, px, py, out var tmp))
                        {
                            tmp!.mode = CELLDBMode.ColumnFixed;
                            return tmp;
                        }
                    }
                    else if (it.CONTAINS(ex, py))
                    {
                        if (CellContains(it, ex, ey, sx, sy, px, py, out var tmp))
                        {
                            tmp!.mode = CELLDBMode.Column;
                            return tmp;
                        }
                    }
                }
                else if (it.IsSummary) continue;
                else if (it.Contains(ex, py, sethover))
                {
                    if (sethover) hovers = it.INDEX;
                    if (CellContains(it, ex, ey, sx, sy, px, py, out var tmp))
                    {
                        tmp!.mode = CELLDBMode.None;
                        return tmp;
                    }
                }
            }
            return null;
        }

        bool CellContainsFixed(RowTemplate it, int ex, int ey, int sx, int sy, int px, int py, out CELLDB? cell)
        {
            var hasi = new List<int>();
            if (showFixedColumnL && fixedColumnL != null)
            {
                foreach (var i in fixedColumnL)
                {
                    hasi.Add(i);
                    var cel = it.cells[i];
                    if (cel.CONTAIN(ex, ey))
                    {
                        cell = new CELLDB(cel, ex, ey, 0, 0, sy, it.INDEX, i, cel.COLUMN);
                        return true;
                    }
                }
            }
            if (showFixedColumnR && fixedColumnR != null)
            {
                foreach (var i in fixedColumnR)
                {
                    hasi.Add(i);
                    var cel = it.cells[i];
                    if (cel.CONTAIN(ex + sFixedR, ey))
                    {
                        cell = new CELLDB(cel, ex + sFixedR, ey, -sFixedR, sFixedR, sy, it.INDEX, i, cel.COLUMN);
                        return true;
                    }
                }
            }
            for (int i = 0; i < it.cells.Length; i++)
            {
                if (hasi.Contains(i)) continue;
                var cel = it.cells[i];
                if (cel.CONTAIN(px, ey))
                {
                    cell = new CELLDB(cel, px, ey, sx, sx, sy, it.INDEX, i, cel.COLUMN);
                    return true;
                }
            }
            cell = null;
            return false;
        }

        bool CellContains(RowTemplate it, int ex, int ey, int sx, int sy, int px, int py, out CELLDB? cell)
        {
            var hasi = new List<int>();
            if (showFixedColumnL && fixedColumnL != null)
            {
                foreach (var i in fixedColumnL)
                {
                    hasi.Add(i);
                    var cel = it.cells[i];
                    if (cel.CONTAIN(ex, py))
                    {
                        cell = new CELLDB(cel, ex, py, 0, 0, sy, it.INDEX, i, cel.COLUMN);
                        return true;
                    }
                }
            }
            if (showFixedColumnR && fixedColumnR != null)
            {
                foreach (var i in fixedColumnR)
                {
                    hasi.Add(i);
                    var cel = it.cells[i];
                    if (cel.CONTAIN(ex + sFixedR, py))
                    {
                        cell = new CELLDB(cel, ex + sFixedR, py, -sFixedR, sFixedR, sy, it.INDEX, i, cel.COLUMN);
                        return true;
                    }
                }
            }
            for (int i = 0; i < it.cells.Length; i++)
            {
                if (hasi.Contains(i)) continue;
                var cel = it.cells[i];
                if (cel.CONTAIN(px, py))
                {
                    cell = new CELLDB(cel, px, py, sx, sx, sy, it.INDEX, i, cel.COLUMN);
                    return true;
                }
            }
            cell = null;
            return false;
        }
        bool CellContains(RowTemplate it, int ex, int ey, int eyb, int sx, int sy, int px, int py, out CELLDB? cell)
        {
            var hasi = new List<int>();
            if (showFixedColumnL && fixedColumnL != null)
            {
                foreach (var i in fixedColumnL)
                {
                    hasi.Add(i);
                    var cel = it.cells[i];
                    if (cel.CONTAIN(ex, eyb))
                    {
                        cell = new CELLDB(cel, ex, eyb, 0, 0, sy, it.INDEX, i, cel.COLUMN);
                        return true;
                    }
                }
            }
            if (showFixedColumnR && fixedColumnR != null)
            {
                foreach (var i in fixedColumnR)
                {
                    hasi.Add(i);
                    var cel = it.cells[i];
                    if (cel.CONTAIN(ex + sFixedR, eyb))
                    {
                        cell = new CELLDB(cel, ex + sFixedR, eyb, -sFixedR, sFixedR, sy, it.INDEX, i, cel.COLUMN);
                        return true;
                    }
                }
            }
            for (int i = 0; i < it.cells.Length; i++)
            {
                if (hasi.Contains(i)) continue;
                var cel = it.cells[i];
                if (cel.CONTAIN(px, eyb))
                {
                    cell = new CELLDB(cel, px, eyb, sx, sx, sy, it.INDEX, i, cel.COLUMN);
                    return true;
                }
            }
            cell = null;
            return false;
        }

        internal int GetCellOffsetX(CELL cell)
        {
            if (showFixedColumnL && fixedColumnL != null)
            {
                if (fixedColumnL.Contains(cell.INDEX)) return 0;
            }
            if (showFixedColumnR && fixedColumnR != null)
            {
                if (fixedColumnR.Contains(cell.INDEX))
                {
                    try
                    {
                        var lastrow = rows![0];
                        var rect_read = ClientRectangle.PaddingRect(Padding, Dpi, borderWidth / 2F);
                        int sx = ScrollBar.ValueX, rectR = rect_read.Right - (ScrollBar.ShowY ? ScrollBar.SIZE : 0);
                        CELL last = lastrow!.cells[fixedColumnR[0]];
                        if (sx + rectR < last.RECT.Right)
                        {
                            showFixedColumnR = true;
                            sFixedR = last.RECT.Right - rectR;
                        }
                        else showFixedColumnR = false;
                    }
                    catch { }
                    return sFixedR;
                }
            }
            return ScrollBar.ValueX;
        }


        #endregion

        bool ItemMouseClick(object record, RowType rowType, int rowIndex, int columnIndex, Column? column, Rectangle rect, MouseEventArgs e)
        {
            if (mouseClicks > 1)
            {
                OnCellDoubleClick(record, rowType, rowIndex, columnIndex, column, rect, e.GenerateMouseEventArgs(mouseClicks));
                return true;
            }
            OnCellClick(record, rowType, rowIndex, columnIndex, column, rect, e.GenerateMouseEventArgs(mouseClicks));
            return false;
        }

        void ItemMouseClick(MouseEventArgs e)
        {
            if (mouseClicks > 1) OnNonCellDoubleClick(e.GenerateMouseEventArgs(mouseClicks));
            else OnNonCellClick(e.GenerateMouseEventArgs(mouseClicks));
        }

        DownCellTMP<CELL>? cellMouseDown;
        DownCellTMP<CellLink>? btnMouseDown;
        class DownCellTMP<T>
        {
            public DownCellTMP(RowTemplate _row, T _cell, CELLDB db)
            {
                row = _row;
                cell = _cell;
                i_row = db.i_row;
                i_cel = db.i_cel;
                offset_x = db.offset_x;
                offset_xi = db.offset_xi;
                offset_y = db.offset_y;
                col = db.col;
            }
            public T cell { get; set; }
            public RowTemplate row { get; set; }
            public int i_row { get; set; }
            public int i_cel { get; set; }
            public int offset_x { get; set; }
            public int offset_xi { get; set; }
            public int offset_y { get; set; }
            public Column col { get; set; }
        }

        Rectangle RealRect(DownCellTMP<CellLink> link) => RealRect(link.cell.Rect, link.offset_xi, link.offset_y);
        Rectangle RealRect(Rectangle rect, int ox, int oy) => new Rectangle(rect.X - ox, rect.Y - oy, rect.Width, rect.Height);

        CELL RealCELL(CELL cell, RowTemplate[] rows, ref int i_row, ref int i_cel, ref DownCellTMP<CELL> it, out Rectangle rect)
        {
            if (CellRanges == null || CellRanges.Length == 0)
            {
                rect = cell.RECT;
                return cell;
            }
            foreach (var range in CellRanges)
            {
                if (range.IsInRange(i_row - 1, i_cel))
                {
                    try
                    {
                        RowTemplate FirstRow = rows[range.FirstRow + 1], LastRow = rows[range.LastRow + 1];
                        CELL FirstCell = FirstRow.cells[range.FirstColumn], LastCell = LastRow.cells[range.LastColumn];
                        rect = RectMergeCells(FirstCell, LastCell, out _);
                        i_row = range.FirstRow + 1;
                        i_cel = range.FirstColumn;
                        it.row = FirstRow;
                        return FirstCell;
                    }
                    catch { }
                }
            }
            rect = cell.RECT;
            return cell;
        }
        CELL RealCELL(CELL cell, RowTemplate[] rows, int i_row, int i_cel, out Rectangle rect)
        {
            if (CellRanges == null || CellRanges.Length == 0)
            {
                rect = cell.RECT;
                return cell;
            }
            foreach (var range in CellRanges)
            {
                if (range.IsInRange(i_row - 1, i_cel))
                {
                    try
                    {
                        RowTemplate FirstRow = rows[range.FirstRow + 1], LastRow = rows[range.LastRow + 1];
                        CELL FirstCell = FirstRow.cells[range.FirstColumn], LastCell = LastRow.cells[range.LastColumn];
                        rect = RectMergeCells(FirstCell, LastCell, out _);
                        return FirstCell;
                    }
                    catch { }
                }
            }
            rect = cell.RECT;
            return cell;
        }

        #endregion

        DragHeader? dragHeader;
        DragHeader? dragBody;

        #region 排序

        int[]? SortHeader;
        int[]? SortData;
        List<SortModel> SortDatas(Column column, out int count)
        {
            count = 0;
            if (dataTmp == null || dataTmp.rows.Length == 0) return new List<SortModel>(0);
            var list = new List<SortModel>(dataTmp.rows.Length);
            if (dataTmp.rows[0].cells.ContainsKey(column.Key))
            {
                var dir = new Dictionary<object, List<SortModel>?>(dataTmp.rows.Length);
                var dir_st = new Dictionary<object, SortModel>(dataTmp.rows.Length);
                if (column.Render == null)
                {
                    for (int i_r = 0; i_r < dataTmp.rows.Length; i_r++)
                    {
                        var row = dataTmp.rows[i_r];
                        if (row.cells.TryGetValue(column.Key, out var value))
                        {
                            var item = new SortModel(i_r, OGetValue(row.record, value));
                            if (row.fid == null) list.Add(item);
                            else
                            {
                                if (dir.ContainsKey(row.fid))
                                {
                                    if (dir[row.fid] == null) dir[row.fid] = dir_st[row.fid].children = new List<SortModel>(dataTmp.rows.Length);
                                    dir[row.fid]!.Add(item);
                                }
                            }
                            dir.Add(row.record, null);
                            dir_st.Add(row.record, item);
                            count++;
                        }
                    }
                }
                else
                {
                    for (int i_r = 0; i_r < dataTmp.rows.Length; i_r++)
                    {
                        var row = dataTmp.rows[i_r];
                        var obj = column.Render(row[column.Key], dataTmp.rows[i_r].record, i_r);
                        var item = new SortModel(i_r, obj?.ToString());
                        if (row.fid == null) list.Add(item);
                        else
                        {
                            if (dir.ContainsKey(row.fid))
                            {
                                if (dir[row.fid] == null) dir[row.fid] = dir_st[row.fid].children = new List<SortModel>(dataTmp.rows.Length);
                                dir[row.fid]!.Add(item);
                            }
                        }
                        dir.Add(row.record, null);
                        dir_st.Add(row.record, item);
                        count++;
                    }
                }
            }
            return list;
        }

        void SortDataASC(Column column)
        {
            var list = SortDatas(column, out int count);
            SortDataASC(list);
            var SortTmp = new List<int>(count);
            SortChildren(ref SortTmp, list);
            SortData = SortTmp.ToArray();
        }
        void SortDataDESC(Column column)
        {
            var list = SortDatas(column, out int count);
            SortDataDESC(list);
            var SortTmp = new List<int>(count);
            SortChildren(ref SortTmp, list);
            SortData = SortTmp.ToArray();
        }
        void SortDataASC(List<SortModel> list)
        {
            if (CustomSort == null) list.Sort((x, y) => FilesNameComparerClass.Compare(x.v, y.v));
            else list.Sort((x, y) => CustomSort(x.v, y.v));
            foreach (var it in list)
            {
                if (it.children == null) continue;
                SortDataASC(it.children);
            }
        }
        void SortDataDESC(List<SortModel> list)
        {
            if (CustomSort == null) list.Sort((y, x) => FilesNameComparerClass.Compare(x.v, y.v));
            else list.Sort((y, x) => CustomSort(x.v, y.v));
            foreach (var it in list)
            {
                if (it.children == null) continue;
                SortDataDESC(it.children);
            }
        }
        void SortChildren(ref List<int> list, List<SortModel> data)
        {
            foreach (var it in data)
            {
                list.Add(it.i);
                if (it.children != null) SortChildren(ref list, it.children);
            }
        }

        #endregion

        protected override void OnLostFocus(EventArgs e)
        {
            if (LostFocusClearSelection) SelectedIndex = -1;
            CloseTip();
            base.OnLostFocus(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (RectangleToScreen(ClientRectangle).Contains(MousePosition)) return;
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
            if (rows == null || inEditMode) return;
            hovers = -1;
            rows.HoverLeave();
            CloseTip();
            OnCellHover();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            subForm?.IClose();
            subForm = null;
            CloseTip();
            ScrollBar.MouseWheel(e);
            base.OnMouseWheel(e);
        }
        protected override bool OnTouchScrollX(int x, int y, int value) => ScrollBar.MouseWheelXCore(value);
        protected override bool OnTouchScrollY(int x, int y, int value) => ScrollBar.MouseWheelYCore(value);
    }
}