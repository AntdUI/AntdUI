// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AntdUI
{
    internal class LayeredFormSelectDown : ILayeredShadowForm, SubLayeredForm
    {
        TAMode ColorScheme;
        string keyid, cname;
        int MaxCount = 0, select_x = 0;
        Size DPadding;
        bool ClickEnd = false, CloseIcon = false, DropNoMatchClose = false, AutoWidth = true;
        List<ObjectItem> Items;
        ItemIndex ItemOS;
        object? selectedValue;

        #region 初始化

        public LayeredFormSelectDown(Select control, IList<object> items, string? filtertext)
        {
            keyid = nameof(AntdUI.Select);
            PARENT = control;
            cname = control.Name;
            SetFont(control.Font);
            ColorScheme = control.ColorScheme;
            SetTopMost(control.Parent, Handle);
            SetDpi(control);
            ScrollBar = new ScrollBar(this, control.ColorScheme);
            selectedValue = control.SelectedValue;
            ClickEnd = control.ClickEnd;
            CloseIcon = control.CloseIcon;
            DropNoMatchClose = control.DropDownEmptyClose;
            MaxCount = control.MaxCount;
            DPadding = control.DropDownPadding;
            AutoWidth = control.ListAutoWidth;
            ItemOS = new ItemIndex(items);
            sf = Helper.SF(control.DropDownTextAlign) | FormatFlags.NoWrap;

            if (Dpi == 1F) Radius = control.DropDownRadius ?? control.radius;
            else
            {
                ArrowSize = (int)(8 * Dpi);
                Radius = (int)(control.DropDownRadius ?? control.radius * Dpi);
            }
            Items = LoadLayout(AutoWidth, control.ReadRectangle.Width, ItemOS.List, filtertext, true);
            CLocation(control, control.Placement, control.DropDownArrow, ArrowSize);
            Init();
        }
        public LayeredFormSelectDown(Dropdown control, IList<object> items)
        {
            keyid = nameof(Dropdown);
            PARENT = control;
            cname = control.Name;
            SetFont(control.Font);
            ColorScheme = control.ColorScheme;
            SetDpi(control);
            SetTopMost(control.Parent, Handle);
            if (control.Trigger == Trigger.Hover) CloseMode = CloseMode.Leave;
            ScrollBar = new ScrollBar(this, control.ColorScheme);
            selectedValue = control.SelectedValue;
            ClickEnd = control.ClickEnd;
            MaxCount = control.MaxCount;
            DPadding = control.DropDownPadding;
            AutoWidth = control.ListAutoWidth;
            ItemOS = new ItemIndex(items);
            sf = Helper.SF(control.DropDownTextAlign) | FormatFlags.NoWrap;

            float dpi = Dpi;
            if (dpi == 1F) Radius = control.DropDownRadius ?? control.Radius;
            else
            {
                ArrowSize = (int)(8 * dpi);
                Radius = (int)(control.DropDownRadius ?? control.Radius * dpi);
            }
            Items = LoadLayout(AutoWidth, control.ReadRectangle.Width, ItemOS.List, null, true);

            CLocation(control, control.Placement, control.DropDownArrow, ArrowSize);
            Init();
        }
        public LayeredFormSelectDown(Tabs control, IList<object> items, int radius, object? sValue, Rectangle rect)
        {
            keyid = nameof(Tabs);
            PARENT = control;
            cname = control.Name;
            SetFont(control.Font);
            ColorScheme = control.ColorScheme;
            CloseMode = CloseMode.Leave;
            SetTopMost(control.Parent, Handle);
            SetDpi(control);
            ScrollBar = new ScrollBar(this, control.ColorScheme);
            MaxCount = 7;
            DPadding = new Size(12, 5);
            selectedValue = sValue;
            ItemOS = new ItemIndex(items);
            sf = Helper.SF(TAlign.Left) | FormatFlags.NoWrap;

            float dpi = Dpi;
            if (dpi == 1F) Radius = radius;
            else
            {
                ArrowSize = (int)(8 * dpi);
                Radius = (int)(radius * dpi);
            }
            Items = LoadLayout(AutoWidth, 0, ItemOS.List, null, true);
            TAlignFrom align;
            switch (control.Alignment)
            {
                case TabAlignment.Bottom:
                    align = TAlignFrom.TR;
                    break;
                case TabAlignment.Left:
                    align = TAlignFrom.TL;
                    break;
                case TabAlignment.Right:
                    align = TAlignFrom.TR;
                    break;
                default:
                    align = TAlignFrom.BR;
                    break;
            }
            CLocation(control, align, rect, false, ArrowSize, true);
            Init();
        }
        public LayeredFormSelectDown(Table control, IList<object> items, ICell cell, Rectangle rect)
        {
            keyid = nameof(Table);
            PARENT = control;
            cname = control.Name;
            SetFont(control.Font);
            ColorScheme = control.ColorScheme;
            Tag = cell;
            CloseMode = CloseMode.Leave;
            SetTopMost(control.Parent, Handle);
            SetDpi(control);
            ScrollBar = new ScrollBar(this, control.ColorScheme);
            selectedValue = cell.DropDownValue;
            ClickEnd = cell.DropDownClickEnd;
            MaxCount = cell.DropDownMaxCount;
            DPadding = cell.DropDownPadding;
            ItemOS = new ItemIndex(items);
            sf = Helper.SF(cell.DropDownTextAlign) | FormatFlags.NoWrap;

            float dpi = Dpi;
            if (dpi == 1F) Radius = cell.DropDownRadius ?? control.Radius;
            else
            {
                ArrowSize = (int)(8 * dpi);
                Radius = (int)(cell.DropDownRadius ?? control.Radius * dpi);
            }
            Items = LoadLayout(AutoWidth, 0, ItemOS.List, null, true);

            CLocation(control, cell.DropDownPlacement, rect, cell.DropDownArrow, ArrowSize, true);
            Init();
        }

        SubLayeredForm? lay;

        #region 子

        float tmpItemHeight = 0F;
        object? Guid;
        public LayeredFormSelectDown(Select control, int sx, LayeredFormSelectDown parent, int radius, int arrowSize, int maxcount, float itemHeight, Rectangle rect, object? guid, IList<object> items, int sel = -1)
        {
            Guid = guid;
            select_x = sx;
            keyid = nameof(AntdUI.Select);
            PARENT = control;
            cname = control.Name;
            SetFont(control.Font);
            lay = parent;
            SetTopMost(control.Parent, Handle);
            SetDpi(control);
            ScrollBar = new ScrollBar(this, control.ColorScheme);
            selectedValue = control.SelectedValue;
            ClickEnd = parent.ClickEnd;
            CloseIcon = parent.CloseIcon;
            DropNoMatchClose = control.DropDownEmptyClose;
            DPadding = parent.DPadding;
            MaxCount = maxcount;
            ItemOS = new ItemIndex(items);
            sf = Helper.SF(control.DropDownTextAlign) | FormatFlags.NoWrap;

            Radius = radius;
            ArrowSize = arrowSize;

            control.Disposed += (a, b) => Dispose();

            Items = LoadLayout(AutoWidth, 0, ItemOS.List, null, true);
            tmpItemHeight = itemHeight;
            CLocation(parent, rect, control.DropDownArrow, ArrowSize);
            Init();
        }
        public LayeredFormSelectDown(Dropdown control, int sx, LayeredFormSelectDown parent, int radius, int arrowSize, int maxcount, float itemHeight, Rectangle rect, object? guid, IList<object> items, int sel = -1)
        {
            Guid = guid;
            select_x = sx;
            keyid = nameof(Dropdown);
            PARENT = control;
            cname = control.Name;
            SetFont(control.Font);
            lay = parent;
            SetTopMost(control.Parent, Handle);
            SetDpi(control);
            ScrollBar = new ScrollBar(this, control.ColorScheme);
            selectedValue = control.SelectedValue;
            ClickEnd = parent.ClickEnd;
            CloseIcon = parent.CloseIcon;
            DPadding = parent.DPadding;
            MaxCount = maxcount;
            ItemOS = new ItemIndex(items);
            sf = Helper.SF(control.DropDownTextAlign) | FormatFlags.NoWrap;

            Radius = radius;
            ArrowSize = arrowSize;

            control.Disposed += (a, b) => Dispose();

            Items = LoadLayout(AutoWidth, 0, ItemOS.List, null, true);
            tmpItemHeight = itemHeight;
            CLocation(parent, rect, control.DropDownArrow, ArrowSize);
            Init();
        }
        public LayeredFormSelectDown(Table control, ICell cell, int sx, LayeredFormSelectDown parent, int radius, int arrowSize, int maxcount, float itemHeight, Rectangle rect, object? guid, IList<object> items, int sel = -1)
        {
            Guid = guid;
            select_x = sx;
            keyid = nameof(Table);
            PARENT = control;
            cname = control.Name;
            SetFont(control.Font);
            lay = parent;
            Tag = cell;
            SetTopMost(control.Parent, Handle);
            SetDpi(control);
            ScrollBar = new ScrollBar(this, control.ColorScheme);
            selectedValue = cell.DropDownValue;
            ClickEnd = parent.ClickEnd;
            CloseIcon = parent.CloseIcon;
            DPadding = parent.DPadding;
            MaxCount = maxcount;
            ItemOS = new ItemIndex(items);
            sf = Helper.SF(cell.DropDownTextAlign) | FormatFlags.NoWrap;

            Radius = radius;
            ArrowSize = arrowSize;

            control.Disposed += (a, b) => Dispose();

            Items = LoadLayout(AutoWidth, 0, ItemOS.List, null, true);
            tmpItemHeight = itemHeight;
            CLocation(parent, rect, cell.DropDownArrow, ArrowSize);
            Init();
        }

        #endregion

        void Init()
        {
            InitKeyboardSelection();
            if (OS.Win7OrLower && ScrollBar.ShowY) Select();
            KeyCall = keys =>
            {
                int _select_x = -1;
                if (PARENT is Select select) _select_x = select.select_x;
                else if (PARENT is Dropdown dropdown) _select_x = dropdown.select_x;
                if (select_x == _select_x)
                {
                    if (keys == Keys.Escape)
                    {
                        IClose();
                        return true;
                    }
                    if (nodata) return false;
                    if (keys == Keys.Enter)
                    {
                        if (hoveindex > -1)
                        {
                            var it = Items[hoveindex];
                            if (it.SID && OnClick(it)) return true;
                        }
                    }
                    else if (keys == Keys.Up)
                    {
                        int tmp = IMouseWheel(1);
                        if (tmp == hoveindex) return true;
                        hoveindex = tmp;
                        foreach (var it in Items) it.Hover = false;
                        FocusItem(Items[hoveindex]);
                        return true;
                    }
                    else if (keys == Keys.Down)
                    {
                        int tmp = IMouseWheel(-1);
                        if (tmp == hoveindex) return true;
                        hoveindex = tmp;
                        foreach (var it in Items) it.Hover = false;
                        FocusItem(Items[hoveindex]);
                        return true;
                    }
                    else if (keys == Keys.Left)
                    {
                        if (_select_x > 0)
                        {
                            if (PARENT is Select select2) select2.select_x--;
                            else if (PARENT is Dropdown dropdown2) dropdown2.select_x--;
                            IClose();
                            return true;
                        }
                    }
                    else if (keys == Keys.Right)
                    {
                        if (hoveindex > -1)
                        {
                            var it = Items[hoveindex];
                            if (it.Sub != null && it.Sub.Count > 0)
                            {
                                subForm?.IClose();
                                subForm = null;
                                OpenDown(it, it.Sub, 0);
                                if (PARENT is Select select2) select2.select_x++;
                                else if (PARENT is Dropdown dropdown2) dropdown2.select_x++;
                            }
                            return true;
                        }
                    }
                }
                return false;
            };
        }

        void InitKeyboardSelection()
        {
            for (int i = 0; i < Items.Count; i++)
            {
                var item = Items[i];
                if (!item.Enable || !item.SID) continue;
                if (FindSelectedValue(item))
                {
                    hoveindex = i;
                    break;
                }
            }
            if (hoveindex > -1) Items[hoveindex].SetHover(true);
        }

        int IMouseWheel(int delta)
        {
            int count = Items.Count, errcount = 0, newIndex;
            if (delta > 0)
            {
                newIndex = hoveindex <= 0 ? Items.Count - 1 : hoveindex - 1;
                while (!Items[newIndex].SID)
                {
                    errcount++;
                    if (errcount > count) return -1;
                    newIndex--;
                    if (newIndex < 0) newIndex = count - 1;
                }
            }
            else
            {
                newIndex = hoveindex >= Items.Count - 1 ? 0 : hoveindex + 1;
                while (!Items[newIndex].SID)
                {
                    errcount++;
                    if (errcount > count) return -1;
                    newIndex++;
                    if (newIndex > count - 1) newIndex = 0;
                }
            }
            return newIndex;
        }

        #endregion

        #region 参数

        public override string name => keyid;

        int ArrowSize = 8;
        ScrollBar ScrollBar;
        bool nodata = false;

        public ILayeredForm? SubForm() => subForm;
        LayeredFormSelectDown? subForm;
        public override bool EnableSafetyTriangleZone => true;
        public override Rectangle? OnSafetyTriangleZone(int x, int y) => subForm?.TargetRect;

        #endregion

        #region 渲染

        FormatFlags sf;
        public override void PrintBg(Canvas g, Rectangle rect, GraphicsPath path)
        {
            using (var brush = new SolidBrush(Colour.BgElevated.Get(ColorScheme, name, cname)))
            {
                g.Fill(brush, path);
                if (shadow == 0)
                {
                    int bor = (int)(Dpi), bor2 = bor * 2;
                    using (var path2 = new Rectangle(rect.X + bor, rect.Y + bor, rect.Width - bor2, rect.Height - bor2).RoundPath(Radius))
                    {
                        g.Draw(Colour.BorderColor.Get(ColorScheme, name, cname), bor, path2);
                    }
                    return;
                }
                if (tmpItemHeight > 0) g.FillPolygon(brush, TAlign.LT.AlignLines(ArrowSize, rect, tmpItemHeight));
                else if (ArrowLine != null) g.FillPolygon(brush, ArrowLine);
            }
        }
        public override void PrintContent(Canvas g, Rectangle rect, GraphicsState state)
        {
            if (nodata) g.PaintEmpty(rect, FontMe, Color.FromArgb(180, Colour.Text.GetSymbol(ColorScheme, "emptyFore", keyid)));
            else
            {
                int sy = ScrollBar.Value;
                g.TranslateTransform(0, -sy);
                using (var brush = new SolidBrush(Colour.Text.Get(ColorScheme, keyid, cname)))
                using (var brush_back_hover = new SolidBrush(Colour.FillTertiary.Get(ColorScheme, keyid, cname)))
                using (var brush_sub = new SolidBrush(Colour.TextQuaternary.Get(ColorScheme, keyid, cname)))
                using (var brush_fore = new SolidBrush(Colour.TextTertiary.Get(ColorScheme, keyid, cname)))
                using (var brush_split = new SolidBrush(Colour.Split.Get(ColorScheme, keyid, cname)))
                {
                    foreach (var it in Items)
                    {
                        if (rect.IsItemVisible(sy, it.Rect)) DrawItem(g, brush, brush_sub, brush_back_hover, brush_fore, brush_split, it);
                    }
                    g.Restore(state);
                    ScrollBar.Paint(g, ColorScheme);
                }
            }
        }

        void DrawItem(Canvas g, SolidBrush brush, SolidBrush subbrush, SolidBrush brush_back_hover, SolidBrush brush_fore, SolidBrush brush_split, ObjectItem it)
        {
            if (it.SID)
            {
                if (it.Group) g.DrawText(it.Text, FontMe, brush_fore, it.RectText, sf);
                else if (Equals(it.Tag, selectedValue))
                {
                    if (DrawItem(g, it.Rect, it, true, out var fore, out var foreSub, out var font)) return;
                    using (var path = it.Rect.RoundPath(Radius))
                    {
                        using (var bg = it.BackActiveExtend.BrushEx(it.Rect, it.BackActive ?? Colour.PrimaryBg.Get(ColorScheme, keyid, cname)))
                        {
                            g.Fill(bg, path);
                        }
                    }
                    DrawTextIconSelect(g, it, fore, foreSub, font);
                }
                else
                {
                    if (DrawItem(g, it.Rect, it, false, out var fore, out var foreSub, out var font)) return;
                    if (it.Hover)
                    {
                        using (var path = it.Rect.RoundPath(Radius))
                        {
                            g.Fill(brush_back_hover, path);
                        }
                    }
                    DrawTextIcon(g, it, brush, fore ?? it.Fore, foreSub, font ?? FontMe);
                }
                if (it.Online.HasValue)
                {
                    Color color = it.OnlineCustom ?? (it.Online == 1 ? Colour.Success.Get(ColorScheme, keyid, cname) : Colour.Error.Get(ColorScheme, keyid, cname));
                    using (var brush_online = new SolidBrush(it.Enable ? color : Color.FromArgb(Colour.TextQuaternary.Get(ColorScheme, keyid, cname).A, color)))
                    {
                        g.FillEllipse(brush_online, it.RectOnline);
                    }
                }
                if (it.HasSub) DrawArrow(g, it, Colour.TextBase.Get(ColorScheme, keyid, cname));
                else if (CloseIcon)
                {
                    if (it.HoverClose)
                    {
                        using (var path = it.RectClose.RoundPath((int)(4 * Dpi)))
                        {
                            g.Fill(Colour.FillSecondary.Get(ColorScheme, keyid, cname), path);
                        }
                        g.PaintIconCore(it.RectClose, SvgDb.IcoErrorGhost, Colour.Text.Get(ColorScheme, keyid, cname), .7F);
                    }
                    else g.PaintIconCore(it.RectClose, SvgDb.IcoErrorGhost, Colour.TextTertiary.Get(ColorScheme, keyid, cname), .7F);
                }
            }
            else g.Fill(brush_split, it.Rect);
        }
        void DrawTextIconSelect(Canvas g, ObjectItem it, Color? fore, Color? foreSub, Font? font_real)
        {
            if (font_real == null)
            {
                using (var font = FontMe.GetFontBold())
                {
                    DrawTextIconSelectCore(g, it, fore, foreSub, font);
                }
            }
            else DrawTextIconSelectCore(g, it, fore, foreSub, font_real);
        }
        void DrawTextIconSelectCore(Canvas g, ObjectItem it, Color? fore, Color? foreSub, Font font)
        {
            if (it.SubText != null)
            {
                if (it.ForeSub.HasValue) g.DrawText(it.SubText, font, it.ForeSub.Value, it.RectSubText, sf);
                else g.DrawText(it.SubText, font, foreSub ?? it.ForeSub ?? Colour.TextQuaternary.Get(ColorScheme, name, cname), it.RectSubText, sf);
            }
            if (it.Enable)
            {
                using (var brush = new SolidBrush(fore ?? Colour.TextBase.Get(ColorScheme, keyid, cname)))
                {
                    g.DrawText(it.Text, font, brush, it.RectText, sf);
                }
            }
            else
            {
                using (var brush = new SolidBrush(fore ?? Colour.TextQuaternary.Get(ColorScheme, keyid, cname)))
                {
                    g.DrawText(it.Text, font, brush, it.RectText, sf);
                }
            }
            DrawIcon(g, it, Colour.TextBase.Get(ColorScheme, keyid, cname));
        }
        void DrawTextIcon(Canvas g, ObjectItem it, SolidBrush brush, Color? color, Color? foreSub, Font font)
        {
            if (it.SubText != null)
            {
                if (it.ForeSub.HasValue) g.DrawText(it.SubText, font, it.ForeSub.Value, it.RectSubText, sf);
                else g.DrawText(it.SubText, font, foreSub ?? it.ForeSub ?? Colour.TextQuaternary.Get(ColorScheme, name, cname), it.RectSubText, sf);
            }
            if (it.Enable) g.DrawText(it.Text, font, color, brush, it.RectText, sf);
            else g.DrawText(it.Text, font, Colour.TextQuaternary.Get(ColorScheme, keyid, cname), it.RectText, sf);
            DrawIcon(g, it, color ?? brush.Color);
        }
        static void DrawIcon(Canvas g, ObjectItem it, Color color)
        {
            if (it.Icon != null)
            {
                if (it.Enable) g.Image(it.Icon, it.RectIcon);
                else g.Image(it.Icon, it.RectIcon, 0.25F);
            }
            if (it.IconSvg != null)
            {
                if (it.Enable) g.Svg(it.IconSvg, it.RectIcon, color);
                else g.Svg(it.IconSvg, it.RectIcon, 0.25F, color);
            }
        }
        void DrawArrow(Canvas g, ObjectItem it, Color color)
        {
            using (var pen = new Pen(color, Dpi * 1.4F))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                g.DrawLines(pen, it.RectArrow.TriangleLinesHorizontal(-1, .7F));
            }
        }

        bool DrawItem(Canvas canvas, Rectangle rect, SelectItemDraw item, bool select_item, out Color? fore, out Color? foreSub, out Font? font)
        {
            if (PARENT is Select select) return select.OnDrawItem(canvas, rect, item, select_item, out fore, out foreSub, out font);
            if (PARENT is Dropdown dropdown) return dropdown.OnDrawItem(canvas, rect, item, select_item, out fore, out foreSub, out font);
            fore = foreSub = null;
            font = null;
            return false;
        }

        #endregion

        #region 布局

        int tmpW = 0, tmp_padd = 0;
        List<ObjectItem> LoadLayout(bool autoWidth, int width, IList<object> items, string? search, bool init = false) => this.GDI(g => LoadLayout(g, autoWidth, width, SearchList(items, search), init));
        List<ObjectItem> LoadLayout(Canvas g, bool autoWidth, int width, IList<object> items, bool init)
        {
            var text_height = g.MeasureString(Config.NullText, FontMe).Height;
            if (items.Count > 0)
            {
                nodata = false;
                int sp = (int)Dpi, padd = (int)(text_height * .18F), padd2 = padd * 2, gap_x = (int)(DPadding.Width * Dpi), gap_y = (int)(DPadding.Height * Dpi),
                icon_size = (int)(text_height * .7F), icon_gap = (int)(text_height * .25F), item_height = text_height + gap_y * 2, icon_xy = (item_height - icon_size) / 2,
                gap_x2 = gap_x * 2;

                tmp_padd = padd;

                #region 计算最大区域

                int maxw, maxwr;
                if (autoWidth)
                {
                    using (var font = FontMe.GetFontBold())
                    {
                        maxw = ItemMaxWidth(g, font, items, text_height, icon_size, icon_gap, gap_x);
                        maxwr = maxw + gap_x2;
                    }
                }
                else
                {
                    ItemMaxWidth2(g, items);
                    maxwr = width - padd2;
                    maxw = maxwr - gap_x2;
                    sf |= FormatFlags.EllipsisCharacter;
                }

                int item_count = 0, divider_count = 0, y = 0, sy = 0;
                var lists = new List<ObjectItem>(items.Count);
                foreach (var value in items)
                {
                    int index = ItemOS[value];
                    if (value is GroupSelectItem group && group.Sub != null && group.Sub.Count > 0)
                    {
                        item_count++;
                        var rect = new Rectangle(padd, padd + y, maxwr, item_height);
                        lists.Add(new ObjectItem(group, index, rect, new Rectangle(rect.X + gap_x, rect.Y, rect.Width - gap_x2, rect.Height)));
                        y += item_height;
                        for (int i = 0; i < group.Sub.Count; i++)
                        {
                            var sub = group.Sub[i];
                            lists.Add(ItemLayout(sub, i, ref item_count, ref divider_count, ref y, gap_x, padd, padd2, sp, gap_x, gap_x2, icon_size, icon_gap, icon_xy, item_height, text_height, maxwr, ref sy, false));
                        }
                    }
                    else lists.Add(ItemLayout(value, index, ref item_count, ref divider_count, ref y, 0, padd, padd2, sp, gap_x, gap_x2, icon_size, icon_gap, icon_xy, item_height, text_height, maxwr, ref sy));
                }

                #endregion

                int maxh = item_height * item_count + padd2;
                if (divider_count > 0) maxh += divider_count * (padd2 + sp);
                int h = maxh, w = maxw + padd2 + gap_x2;
                if (MaxCount > 0 && item_count > MaxCount)
                {
                    if (autoWidth) w += ScrollBar.SIZE - padd;
                    h = item_height * MaxCount + padd2;
                    ScrollBar.SetVrSize(0, maxh, new Rectangle(0, 0, w, h));
                    if (sy > 0) ScrollBar.ValueY = sy;
                }
                else
                {
                    if (PARENT is Control control)
                    {
                        var screen = Screen.FromPoint(PointToScreen(control)).WorkingArea;
                        if (h > screen.Height - shadow2)
                        {
                            h = screen.Height - shadow2;
                            ScrollBar.SetVrSize(0, maxh, new Rectangle(0, 0, w, h));
                            if (sy > 0) ScrollBar.ValueY = sy;
                        }
                        else ScrollBar.SetVrSize(0, 0);
                    }
                    else ScrollBar.SetVrSize(0, 0);
                }
                if (init) tmpW = w;
                else if (animateConfig.Inverted)
                {
                    var tr = TargetRect;
                    SetLocationY(tr.Y - (h - (tr.Height - shadow2)));
                }
                SetSize(w, h);
                return lists;
            }
            else
            {
                nodata = true;
                int w = width, h = text_height * 5;
                if (autoWidth) w = (int)(g.MeasureText(Localization.Get("NoData", "暂无数据"), FontMe).Width * 1.6F);
                if (init) tmpW = w;
                else if (animateConfig.Inverted)
                {
                    var tr = TargetRect;
                    SetLocationY(tr.Y - (h - (tr.Height - shadow2)));
                }
                if (DropNoMatchClose) IClose();
                else SetSize(w, h);
                return new List<ObjectItem>(0);
            }
        }
        int ItemMaxWidth(Canvas g, Font font, IList<object> items, int text_height, int icon_size, int icon_gap, int gap_x)
        {
            int tmp = 0;
            foreach (var item in items)
            {
                int tmp2 = ItemMaxWidth(g, font, item, text_height, icon_size, icon_gap, gap_x);
                if (tmp2 > tmp) tmp = tmp2;
            }
            return tmp;
        }
        int ItemMaxWidth(Canvas g, Font font, object obj, int text_height, int icon_size, int icon_gap, int gap_x)
        {
            if (obj is SelectItem it)
            {
                if (it.IconRatio.HasValue) icon_size = (int)(text_height * it.IconRatio.Value);
                int tmp = it.TextWidth = g.MeasureText(it.Text, font).Width;
                if (it.SubText != null)
                {
                    it.SubTextWidth = g.MeasureText(it.SubText, font).Width;
                    tmp += it.SubTextWidth + icon_gap;
                }
                if (it.Online > -1) tmp += icon_size;
                if (it.Icon != null || it.IconSvg != null) tmp += icon_size + icon_gap;
                if (it.Sub != null && it.Sub.Count > 0) tmp += icon_size + icon_gap;
                else if (CloseIcon) tmp += text_height + icon_gap;
                return tmp;
            }
            else if (obj is GroupSelectItem group && group.Sub != null && group.Sub.Count > 0) return Math.Max(g.MeasureText(group.Title, font).Width, ItemMaxWidth(g, font, group.Sub, text_height, icon_size, icon_gap, gap_x) + gap_x);
            else if (obj is DividerSelectItem) return 0;
            else
            {
                var text = obj.ToString();
                if (text == null) return 0;
                var tmp = g.MeasureText(text, font).Width;
                if (CloseIcon) tmp += text_height + icon_gap;
                return tmp;
            }
        }
        void ItemMaxWidth2(Canvas g, IList<object> items)
        {
            using (var font = FontMe.GetFontBold())
            {
                foreach (var item in items)
                {
                    if (item is SelectItem it)
                    {
                        if (it.SubText == null) continue;
                        it.TextWidth = g.MeasureText(it.Text, font).Width;
                        it.SubTextWidth = g.MeasureText(it.SubText, font).Width;
                    }
                }
            }
        }
        ObjectItem ItemLayout(object value, int i, ref int item_count, ref int divider_count, ref int y, int offset_x, int padd, int padd2, int sp, int gap_x, int gap_x2, int icon_size, int icon_gap, int icon_xy, int item_height, int text_height, int maxwr, ref int sy, bool no_id = true)
        {
            ObjectItem item;
            if (value is DividerSelectItem)
            {
                divider_count++;
                item = new ObjectItem(i, new Rectangle(padd, padd2 + y, maxwr, sp));
                y += padd2 + sp;
            }
            else
            {
                item_count++;
                var rect = new Rectangle(padd, padd + y, maxwr, item_height);
                if (value is SelectItem it)
                {
                    if (it.IconRatio.HasValue)
                    {
                        icon_size = (int)(text_height * it.IconRatio.Value);
                        icon_xy = (item_height - icon_size) / 2;
                    }
                    int ux = gap_x + offset_x;
                    item = new ObjectItem(it, i, rect) { NoIndex = no_id };
                    if (it.Online > -1)
                    {
                        int dot_xy = (item_height - icon_gap) / 2;
                        item.RectOnline = new Rectangle(rect.X + ux + icon_gap / 2, rect.Y + dot_xy, icon_gap, icon_gap);
                        ux += icon_size;
                    }
                    if (item.HasIcon)
                    {
                        int tmp = icon_size + icon_gap;
                        item.RectIcon = new Rectangle(rect.X + ux, rect.Y + icon_xy, icon_size, icon_size);
                        ux += tmp;
                    }
                    //右侧被箭头/关闭按钮占用的宽度
                    int uw = gap_x;
                    if (item.HasSub)
                    {
                        item.RectArrow = new Rectangle(rect.Right - gap_x - icon_size, rect.Y + icon_xy, icon_size, icon_size);
                        uw += icon_size + icon_gap;
                    }
                    else if (CloseIcon)
                    {
                        int dot_xy = (item_height - text_height) / 2;
                        item.RectClose = new Rectangle(rect.Right - gap_x - text_height + dot_xy, rect.Y + dot_xy, text_height, text_height);
                        uw += text_height - dot_xy;
                    }
                    //文本可用区域（左侧已让出在线点/图标，右侧已让出箭头/关闭按钮）
                    int text_x = rect.X + ux, text_w = rect.Width - ux - uw;
                    if (text_w < 0) text_w = 0;
                    if (it.SubText == null) item.RectText = new Rectangle(text_x, rect.Y, text_w, rect.Height); //文本占满可用区域，水平对齐交给 sf（DropDownTextAlign）处理
                    else
                    {
                        int sub_w = it.SubTextWidth, gap = icon_gap;
                        if (it.TextWidth + gap + sub_w > text_w)
                        {
                            //空间不足，优先压缩主文本
                            if (sub_w > text_w) sub_w = text_w;
                            int w2 = text_w - sub_w - gap;
                            if (w2 < 0) w2 = 0;
                            item.RectText = new Rectangle(text_x, rect.Y, w2, rect.Height);
                            item.RectSubText = new Rectangle(text_x + w2 + gap, rect.Y, sub_w, rect.Height);
                        }
                        else
                        {
                            //主文本与副文本作为一个整体参与水平对齐
                            int sx = AlignX(sf, text_x, text_w, it.TextWidth + gap + sub_w);
                            item.RectText = new Rectangle(sx, rect.Y, it.TextWidth, rect.Height);
                            item.RectSubText = new Rectangle(sx + it.TextWidth + gap, rect.Y, sub_w, rect.Height);
                        }
                    }
                }
                else
                {
                    if (CloseIcon)
                    {
                        int dot_xy = (item_height - text_height) / 2;
                        var rect_close = new Rectangle(rect.Right - gap_x - text_height + dot_xy, rect.Y + dot_xy, text_height, text_height);
                        item = new ObjectItem(value, i, rect, new Rectangle(rect.X + gap_x + offset_x, rect.Y, rect.Width - gap_x2 - text_height - offset_x, rect.Height)) { NoIndex = no_id, RectClose = rect_close };
                    }
                    else item = new ObjectItem(value, i, rect, new Rectangle(rect.X + gap_x + offset_x, rect.Y, rect.Width - gap_x2 - offset_x, rect.Height)) { NoIndex = no_id };
                }
                if (FindSelectedValue(item)) sy = y;
                y += item_height;
            }
            return item;
        }

        /// <summary>
        /// 按水平对齐方式计算内容起始坐标
        /// </summary>
        /// <param name="sf">布局方式</param>
        /// <param name="x">可用区域起始坐标</param>
        /// <param name="width">可用区域宽度</param>
        /// <param name="content">内容实际宽度</param>
        static int AlignX(FormatFlags sf, int x, int width, int content)
        {
            if (content < width)
            {
                if ((sf & FormatFlags.HorizontalCenter) == FormatFlags.HorizontalCenter) return x + (width - content) / 2;
                if ((sf & FormatFlags.Right) == FormatFlags.Right) return x + width - content;
            }
            return x;
        }

        public void FocusItem(ObjectItem item)
        {
            if (item.SetHover(true))
            {
                if (ScrollBar.ShowY) ScrollBar.ValueY = item.Rect.Y - item.Rect.Height;
                Print();
            }
        }

        #endregion

        #region 鼠标

        bool down = false;
        protected override void OnMouseDown(MouseButtons button, int clicks, int x, int y, int delta)
        {
            if (ScrollBar.MouseDown(x, y))
            {
                OnTouchDown(x, y);
                down = true;
            }
        }

        int hoveindex = -1, hoveindexold = -1;
        protected override void OnMouseMove(MouseButtons button, int clicks, int x, int y, int delta)
        {
            if (ScrollBar.MouseMove(x, y) && OnTouchMove(x, y))
            {
                hoveindex = -1;
                int count = 0, hand = 0, sy = ScrollBar.Value;
                if (CloseIcon)
                {
                    for (int i = 0; i < Items.Count; i++)
                    {
                        var it = Items[i];
                        if (it.Enable)
                        {
                            if (it.HasSub)
                            {
                                if (it.Contains(x, y, 0, sy, out var change))
                                {
                                    if (!it.Group) hand++;
                                    hoveindex = i;
                                }
                                if (change) count++;
                            }
                            else
                            {
                                if (it.Contains(x, y, 0, sy, out var change))
                                {
                                    if (!it.Group) hand++;
                                    hoveindex = i;
                                    bool hover = it.RectClose.Contains(x, y + sy);
                                    if (it.HoverClose == hover)
                                    {
                                        if (change) count++;
                                    }
                                    else
                                    {
                                        it.HoverClose = hover;
                                        count++;
                                    }

                                }
                                else if (it.HoverClose)
                                {
                                    it.HoverClose = false;
                                    count++;
                                }
                                else if (change) count++;
                            }
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < Items.Count; i++)
                    {
                        var it = Items[i];
                        if (it.Enable)
                        {
                            if (it.Contains(x, y, 0, sy, out var change))
                            {
                                if (!it.Group) hand++;
                                hoveindex = i;
                            }
                            if (change) count++;
                        }
                    }
                }
                if (count > 0) Print();
                SetCursor(hand > 0);
            }
            else SetCursor(false);
            if (hoveindexold == hoveindex) return;
            hoveindexold = hoveindex;
            subForm?.IClose();
            subForm = null;
            if (hoveindex > -1)
            {
                if (PARENT is Select select) select.select_x = select_x;
                else if (PARENT is Dropdown dropdown) dropdown.select_x = select_x;
                var it = Items[hoveindex];
                if (it.Sub != null && it.Sub.Count > 0 && PARENT != null) OpenDown(it, it.Sub);
            }
        }

        protected override void OnMouseUp(MouseButtons button, int clicks, int x, int y, int delta)
        {
            if (ScrollBar.MouseUp() && OnTouchUp() && down)
            {
                down = false;
                int sy = ScrollBar.Value;
                if (CloseIcon)
                {
                    foreach (var it in Items)
                    {
                        if (it.Enable && it.SID && it.Contains(x, y, 0, sy, out _))
                        {
                            if (it.RectClose.Contains(x, y + sy) && PARENT is Select select && select.DropDownClose(it.Tag))
                            {
                                IClose();
                                return;
                            }
                            else if (OnClick(it)) return;
                        }
                    }
                }
                else
                {
                    foreach (var it in Items)
                    {
                        if (it.Enable && it.SID && it.Contains(x, y, 0, sy, out _))
                        {
                            if (OnClick(it)) return;
                        }
                    }
                }
            }
            else down = false;
        }
        bool OnClick(ObjectItem it)
        {
            if (!ClickEnd || it.Sub == null || it.Sub.Count == 0)
            {
                selectedValue = it.Tag;
                OnCall(it);
                CloseSub();
                return true;
            }
            else
            {
                if (subForm == null) OpenDown(it, it.Sub);
                else
                {
                    if (subForm.Guid == it.Tag) return false;
                    subForm?.IClose();
                    subForm = null;
                }
            }
            return false;
        }
        void OnCall(ObjectItem it)
        {
            if (PARENT is Select select) select.DropDownChange(select_x, it.I, it.Tag, it.Select, it.Text);
            else if (PARENT is Dropdown dropdown) dropdown.DropDownChange(it.Tag);
            else if (PARENT is Tabs tabs)
            {
                if (it.Tag is TabPage page) tabs.MouseChangeIndex(page);
            }
            else if (Tag is ICell table) table.DropDownValueChanged?.Invoke(it.Tag);
        }

        void OpenDown(ObjectItem it, IList<object> sub, int tag = -1)
        {
            var rect = new Rectangle(it.Rect.X + tmp_padd, it.Rect.Y - ScrollBar.ValueY - tmp_padd, it.Rect.Width, it.Rect.Height);
            if (PARENT is Select select)
            {
                subForm = new LayeredFormSelectDown(select, select_x + 1, this, Radius, ArrowSize, it.MaxCount, tmp_padd + it.Rect.Height / 2F, rect, it.Tag, sub, tag);
                subForm.Show(this);
            }
            else if (PARENT is Dropdown dropdown)
            {
                subForm = new LayeredFormSelectDown(dropdown, select_x + 1, this, Radius, ArrowSize, it.MaxCount, tmp_padd + it.Rect.Height / 2F, rect, it.Tag, sub, tag);
                subForm.Show(this);
            }
            else if (PARENT is Table table && Tag is ICell cell)
            {
                subForm = new LayeredFormSelectDown(table, cell, select_x + 1, this, Radius, ArrowSize, it.MaxCount, tmp_padd + it.Rect.Height / 2F, rect, it.Tag, sub, tag);
                subForm.Show(this);
            }
        }
        void CloseSub()
        {
            IClose();
            var item = this;
            while (item.lay is LayeredFormSelectDown form)
            {
                if (item == form) return;
                form.IClose();
                item = form;
            }
        }
        public override void IClosing()
        {
            if (select_x == 0)
            {
                var item = this;
                while (item.lay is LayeredFormSelectDown form)
                {
                    if (item == form) return;
                    form.IClose();
                    item = form;
                }
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (RunAnimation) return;
            ScrollBar.Leave();
            SetCursor(false);
            Print();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseWheel(MouseButtons button, int clicks, int x, int y, int delta) => ScrollBar.MouseWheel(delta);
        protected override bool OnTouchScrollY(int x, int y, int value) => ScrollBar.MouseWheelYCore(value);

        #endregion

        #region 筛选

        #region 主动搜索

        string? tmpTextChange;
        /// <summary>
        /// 搜索指定文本
        /// </summary>
        /// <param name="search"></param>
        public void TextChange(string search)
        {
            var tmp = tmpTextChange = DateTime.Now.Ticks.ToString();
            ITask.Run(() =>
            {
                var objectItems = LoadLayout(AutoWidth, tmpW, ItemOS.List, search);
                if (tmp == tmpTextChange)
                {
                    Items = objectItems;
                    PrintAndClear();
                }
            });
        }

        /// <summary>
        /// 搜索放入自己的结果
        /// </summary>
        /// <param name="items"></param>
        public void TextChange(IList<object> items)
        {
            Items = LoadLayout(AutoWidth, tmpW, items, null);
            PrintAndClear();
        }

        #endregion

        static IList<object> SearchList(IList<object> items, string? search)
        {
            if (search == null || string.IsNullOrWhiteSpace(search)) return items;
            else
            {
                object? select = null;
                var listSearch = new List<ItemSearchWeigth<object>>(items.Count);
                SearchList(items, search, ref listSearch, ref select);
                return listSearch.SearchWeightSort() ?? new List<object>(0);
            }
        }
        static void SearchList(IList<object> items, string search, ref List<ItemSearchWeigth<object>> listSearch, ref object? select)
        {
            foreach (var it in items)
            {
                if (it is DividerSelectItem) continue;
                else if (it is SelectItem selectItem)
                {
                    string pinyin = selectItem.Text + selectItem.SubText;
                    var PY = new string[] {
                        pinyin.ToLower(),
                        Pinyin.GetPinyin(pinyin).ToLower(),
                        Pinyin.GetInitials(pinyin).ToLower()
                    };
                    int score = Helper.SearchContains(search, pinyin, PY, out bool select_item);
                    if (score > 0)
                    {
                        listSearch.Add(new ItemSearchWeigth<object>(score, it));
                        if (select_item) select = select_item;
                    }
                }
                else if (it is GroupSelectItem group && group.Sub != null && group.Sub.Count > 0)
                {
                    string pinyin = group.Title;
                    var PY = new string[] {
                        pinyin.ToLower(),
                        Pinyin.GetPinyin(pinyin).ToLower(),
                        Pinyin.GetInitials(pinyin).ToLower()
                    };
                    int score = Helper.SearchContains(search, pinyin, PY, out bool select_item);
                    if (score > 0)
                    {
                        listSearch.Add(new ItemSearchWeigth<object>(score, it));
                        if (select_item) select = select_item;
                    }
                    SearchList(group.Sub, search, ref listSearch, ref select);
                }
                else
                {
                    var pinyin = it.ToString();
                    if (pinyin == null) continue;
                    var PY = new string[] {
                        pinyin.ToLower(),
                        Pinyin.GetPinyin(pinyin).ToLower(),
                        Pinyin.GetInitials(pinyin).ToLower()
                    };
                    int score = Helper.SearchContains(search, pinyin, PY, out bool select_item);
                    if (score > 0)
                    {
                        listSearch.Add(new ItemSearchWeigth<object>(score, it));
                        if (select_item) select = select_item;
                    }
                }
            }
        }

        #endregion

        #region 查找

        bool FindSelectedValue(SelectItem val)
        {
            if (Equals(val.Tag, selectedValue)) return true;
            else
            {
                if (val.Sub == null || val.Sub.Count == 0) return false;
                foreach (var it in val.Sub)
                {
                    if (it is SelectItem item)
                    {
                        if (FindSelectedValue(item)) return true;
                    }
                    else if (FindSelectedValue(it)) return true;
                }
            }
            return false;
        }

        bool FindSelectedValue(ObjectItem val)
        {
            if (Equals(val.Tag, selectedValue)) return true;
            if (val.Sub == null || val.Sub.Count == 0) return false;
            foreach (var it in val.Sub)
            {
                if (it is SelectItem item)
                {
                    if (FindSelectedValue(item)) return true;
                }
                else if (FindSelectedValue(it)) return true;
            }
            return false;
        }

        bool FindSelectedValue(object val) => Equals(val, selectedValue);

        #endregion
    }
}