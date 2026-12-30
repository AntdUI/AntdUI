// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AntdUI
{
    internal class LayeredFormSelectMultipleCheck : ISelectMultiple, SubLayeredForm
    {
        #region 初始化

        TAMode ColorScheme;
        int MaxCount = 0, MaxChoiceCount = 0;
        /// <summary>
        /// 每项间隔（已按 DPI 换算）
        /// </summary>
        int ItemGap = 0;
        Size DPadding;
        bool DropNoMatchClose = false, AutoWidth = true;
        List<ObjectItemCheck> Items;
        IList<object> ItemOS;
        List<object> selectedValue;
        public new SelectMultiple PARENT;
        public LayeredFormSelectMultipleCheck(SelectMultiple control, IList<object> items, string? filtertext)
        {
            PARENT = control;
            cname = control.Name;
            SetFont(control.Font);
            ColorScheme = control.ColorScheme;
            SetTopMost(control.Parent, Handle);
            SetDpi(control);
            ScrollBar = new ScrollBar(this);
            selectedValue = new List<object>(control.SelectedValue.Length);
            selectedValue.AddRange(control.SelectedValue);
            DropNoMatchClose = control.DropDownEmptyClose;
            MaxCount = control.MaxCount;
            MaxChoiceCount = control.MaxChoiceCount;
            DPadding = control.DropDownPadding;
            ItemGap = (int)(control.DropDownItemGap * Dpi);
            AutoWidth = control.ListAutoWidth;
            ItemOS = items;
            sf = Helper.SF(control.DropDownTextAlign);
            SubLayeredLevel.InitLevel(control);

            if (Dpi == 1F) Radius = control.radius;
            else
            {
                ArrowSize = (int)(8 * Dpi);
                Radius = (int)(control.radius * Dpi);
            }
            Items = LoadLayout(AutoWidth, control.ReadRectangle.Width, ItemOS, filtertext, true);

            CLocation(control, control.Placement, control.DropDownArrow, ArrowSize);
            Init();
        }

        SubLayeredForm? lay;

        float tmpItemHeight = 0F;
        public LayeredFormSelectMultipleCheck(SelectMultiple control, int sx, LayeredFormSelectMultipleCheck parent, int radius, int arrowSize, int maxcount, float itemHeight, Rectangle rect, IList<object> items, int sel = -1)
        {
            select_x = sx;
            cname = control.Name;
            PARENT = control;
            SetFont(control.Font);
            lay = parent;
            ColorScheme = control.ColorScheme;
            SetTopMost(control.Parent, Handle);
            SetDpi(control);
            ScrollBar = new ScrollBar(this);
            selectedValue = new List<object>(control.SelectedValue.Length);
            selectedValue.AddRange(control.SelectedValue);
            DropNoMatchClose = control.DropDownEmptyClose;
            DPadding = parent.DPadding;
            ItemGap = parent.ItemGap;
            MaxCount = maxcount;
            MaxChoiceCount = control.MaxChoiceCount;
            AutoWidth = true;
            ItemOS = items;
            sf = Helper.SF(control.DropDownTextAlign);
            SubLayeredLevel.SetLevel(control, select_x);

            Radius = radius;
            ArrowSize = arrowSize;

            control.Disposed += (a, b) => Dispose();

            Items = LoadLayout(AutoWidth, 0, ItemOS, null, true);
            tmpItemHeight = itemHeight;
            CLocation(parent, rect, control.DropDownArrow, ArrowSize);
            Init();
        }

        public override void SizeChange()
        {
            if (PARENT is SelectMultiple control) CLocation(control, control.Placement, control.DropDownArrow, ArrowSize);
        }

        public void Rload(List<object> value)
        {
            selectedValue = new List<object>(value.Count);
            selectedValue.AddRange(value);
            Print();
        }

        void Init()
        {
            InitKeyboardSelection();
            if (OS.Win7OrLower && ScrollBar.ShowY) Select();
            KeyCall = keys =>
            {
                if (keys == Keys.Escape)
                {
                    ISClose();
                    return true;
                }
                if (nodata) return false;
                if (keys == Keys.Enter)
                {
                    if (hoveindex > -1)
                    {
                        var it = Items[hoveindex];
                        if (it.SID) { OnClick(it); return true; }
                    }
                }
                else if (keys == Keys.Up)
                {
                    SetHoverIndex(MoveHover(-1));
                    return true;
                }
                else if (keys == Keys.Down)
                {
                    SetHoverIndex(MoveHover(1));
                    return true;
                }
                else if (keys == Keys.Left)
                {
                    if (select_x > 0)
                    {
                        ISClose();
                        return true;
                    }
                }
                else if (keys == Keys.Right)
                {
                    // 进入下级浮层
                    if (hoveindex > -1)
                    {
                        var it = Items[hoveindex];
                        if (it.Sub != null && it.Sub.Count > 0)
                        {
                            subForm?.IClose();
                            subForm = null;
                            OpenDown(it, it.Sub);
                        }
                        return true;
                    }
                }
                return false;
            };
        }
        public override bool ICANKEYS => SubLayeredLevel.IsActive(PARENT, select_x);
        void ISClose()
        {
            IClose();
            SubLayeredLevel.SetLevel(PARENT, select_x - 1);
        }

        /// <summary>
        /// 键盘移动悬浮项（跳过分组标题/分割线等不可选中行）
        /// </summary>
        /// <param name="dir">-1 上移，1 下移</param>
        int MoveHover(int dir)
        {
            int count = Items.Count;
            if (count == 0) return -1;
            int index = hoveindex, err = 0;
            while (true)
            {
                index += dir;
                if (index < 0) index = count - 1;
                else if (index > count - 1) index = 0;
                if (Items[index].SID) return index;
                err++;
                if (err > count) return -1;
            }
        }

        void SetHoverIndex(int index)
        {
            if (index < 0 || index > Items.Count - 1 || index == hoveindex) return;
            hoveindex = index;
            foreach (var it in Items) it.Hover = false;
            FocusItem(Items[index]);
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

        #endregion

        #region 参数

        public override string name => nameof(AntdUI.Select);
        string cname;

        /// <summary>
        /// 当前浮层所在层级
        /// </summary>
        int select_x = 0;

        int ArrowSize = 8;
        ScrollBar ScrollBar;
        bool nodata = false;

        public ILayeredForm? SubForm() => subForm;
        LayeredFormSelectMultipleCheck? subForm;
        public override bool EnableSafetyTriangleZone => true;
        public override Rectangle? OnSafetyTriangleZone => subForm?.TargetRect;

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
                    int bor = (int)Dpi, bor2 = bor * 2;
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
            if (nodata) g.PaintEmpty(rect, FontMe, Color.FromArgb(180, Colour.Text.GetSymbol(ColorScheme, "emptyFore", name)));
            else
            {
                int sy = ScrollBar.Value;
                g.TranslateTransform(0, -sy);
                using (var brush = new SolidBrush(Colour.Text.Get(ColorScheme, name, cname)))
                using (var brush_back_hover = new SolidBrush(Colour.FillTertiary.Get(ColorScheme, name, cname)))
                using (var brush_fore = new SolidBrush(Colour.TextTertiary.Get(ColorScheme, name, cname)))
                using (var brush_split = new SolidBrush(Colour.Split.Get(ColorScheme, name, cname)))
                {
                    if (Radius > 0)
                    {
                        int oldsel = -1;
                        for (int i = 0; i < Items.Count; i++)
                        {
                            var it = Items[i];
                            if (rect.IsItemVisible(sy, it.Rect))
                            {
                                //判断下一个是不是连续的
                                if (selectedValue.Contains(it.Tag))
                                {
                                    if (it.Group)
                                    {
                                        DrawItem(g, brush, brush_back_hover, brush_fore, brush_split, it);
                                        oldsel = -1;
                                    }
                                    else
                                    {
                                        bool isn = IFNextSelect(i + 1);
                                        if (oldsel == -1)
                                        {
                                            if (isn)
                                            {
                                                oldsel = i;
                                                DrawItemSelect(g, brush_split, it, true, true, false, false);
                                            }
                                            else DrawItemSelect(g, brush_split, it, true, true, true, true);
                                        }
                                        else
                                        {
                                            if (isn) DrawItemSelect(g, brush_split, it, false, false, false, false);
                                            else DrawItemSelect(g, brush_split, it, false, false, true, true);
                                        }
                                    }
                                }
                                else
                                {
                                    DrawItem(g, brush, brush_back_hover, brush_fore, brush_split, it);
                                    oldsel = -1;
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (var it in Items)
                        {
                            if (rect.IsItemVisible(sy, it.Rect)) DrawItemR(g, brush, brush_back_hover, brush_split, it);
                        }
                    }
                }
                g.Restore(state);
                ScrollBar.Paint(g, ColorScheme);
            }
        }

        bool IFNextSelect(int start)
        {
            for (int i = start; i < Items.Count; i++)
            {
                var it = Items[i];
                if (it != null)
                {
                    if (selectedValue.Contains(it.Tag)) return true;
                    else return false;
                }
            }
            return false;
        }

        void DrawItemSelect(Canvas g, SolidBrush brush_split, ObjectItemCheck it, bool TL, bool TR, bool BR, bool BL)
        {
            if (it.SID)
            {
                if (PARENT.OnDrawItem(g, it.Rect, it, true, out var fore, out var foreSub, out var font)) return;
                using (var path = it.Rect.RoundPath(Radius, TL, TR, BR, BL))
                {
                    using (var brush = it.BackActiveExtend.BrushEx(it.Rect, it.BackActive ?? Colour.PrimaryBg.Get(ColorScheme, name, cname)))
                    {
                        g.Fill(brush, path);
                    }
                }
                DrawTextIconSelect(g, it, fore, foreSub, font ?? FontMe);
                if (it.Online.HasValue)
                {
                    using (var brush_online = new SolidBrush(it.OnlineCustom ?? (it.Online == 1 ? Colour.Success.Get(ColorScheme, name, cname) : Colour.Error.Get(ColorScheme, name, cname))))
                    {
                        g.FillEllipse(brush_online, it.RectOnline);
                    }
                }
                if (it.HasSub) DrawArrow(g, it, Colour.TextBase.Get(ColorScheme, name, cname));
            }
            else g.Fill(brush_split, it.Rect);
        }

        void DrawItem(Canvas g, SolidBrush brush, SolidBrush brush_back_hover, SolidBrush brush_fore, SolidBrush brush_split, ObjectItemCheck it)
        {
            if (it.SID)
            {
                if (it.Group) g.DrawText(it.Text, FontMe, brush_fore, it.RectText, sf);
                else if (MaxChoiceCount > 0 && selectedValue.Count >= MaxChoiceCount)
                {
                    using (var subbrush = new SolidBrush(Colour.TextQuaternary.Get(ColorScheme, name, cname)))
                    {
                        DrawTextIcon(g, it, subbrush, null, null, FontMe);
                    }
                }
                else
                {
                    if (PARENT.OnDrawItem(g, it.Rect, it, false, out var fore, out var foreSub, out var font)) return;
                    if (it.Hover)
                    {
                        using (var path = it.Rect.RoundPath(Radius))
                        {
                            g.Fill(brush_back_hover, path);
                        }
                    }
                    DrawTextIcon(g, it, brush, fore ?? it.Fore, foreSub, font ?? FontMe);
                    if (it.Online.HasValue)
                    {
                        using (var brush_online = new SolidBrush(it.OnlineCustom ?? (it.Online == 1 ? Colour.Success.Get(ColorScheme, name, cname) : Colour.Error.Get(ColorScheme, name, cname))))
                        {
                            g.FillEllipse(brush_online, it.RectOnline);
                        }
                    }
                    if (it.HasSub) DrawArrow(g, it, Colour.TextBase.Get(ColorScheme, name, cname));
                }
            }
            else g.Fill(brush_split, it.Rect);
        }
        void DrawItemR(Canvas g, SolidBrush brush, SolidBrush brush_back_hover, SolidBrush brush_split, ObjectItemCheck it)
        {
            if (it.SID)
            {
                if (selectedValue.Contains(it.Tag))
                {
                    if (PARENT.OnDrawItem(g, it.Rect, it, true, out var fore, out var foreSub, out var font)) return;
                    using (var brush_back = new SolidBrush(Colour.PrimaryBg.Get(ColorScheme, name, cname)))
                    {
                        g.Fill(brush_back, it.Rect);
                    }
                    DrawTextIconSelect(g, it, fore, foreSub, font ?? FontMe);
                }
                else
                {
                    if (MaxChoiceCount > 0 && selectedValue.Count >= MaxChoiceCount)
                    {
                        using (var subbrush = new SolidBrush(Colour.TextQuaternary.Get(ColorScheme, name, cname)))
                        {
                            DrawTextIcon(g, it, subbrush, null, null, FontMe);
                        }
                    }
                    else
                    {
                        if (PARENT.OnDrawItem(g, it.Rect, it, false, out var fore, out var foreSub, out var font)) return;
                        if (it.Hover) g.Fill(brush_back_hover, it.Rect);
                        DrawTextIcon(g, it, brush, fore ?? it.Fore, foreSub, font ?? FontMe);
                    }
                }
                if (it.Online.HasValue)
                {
                    using (var brush_online = new SolidBrush(it.OnlineCustom ?? (it.Online == 1 ? Colour.Success.Get(ColorScheme, name, cname) : Colour.Error.Get(ColorScheme, name, cname))))
                    {
                        g.FillEllipse(brush_online, it.RectOnline);
                    }
                }
                if (it.HasSub) DrawArrow(g, it, Colour.TextBase.Get(ColorScheme, name, cname));
            }
            else g.Fill(brush_split, it.Rect);
        }

        void DrawTextIconSelect(Canvas g, ObjectItemCheck it, Color? fore, Color? foreSub, Font font)
        {
            if (it.SubText != null)
            {
                var size = g.MeasureText(it.Text, font);
                var rectSubText = new Rectangle(it.RectText.X + size.Width, it.RectText.Y, it.RectText.Width - size.Width, it.RectText.Height);
                g.DrawText(it.SubText, font, foreSub ?? it.ForeSub ?? Colour.TextQuaternary.Get(ColorScheme, name, cname), rectSubText, sf);
            }
            if (it.Enable)
            {
                using (var brush = new SolidBrush(fore ?? Colour.TextBase.Get(ColorScheme, name, cname)))
                {
                    g.DrawText(it.Text, font, brush, it.RectText, sf);
                }
            }
            else
            {
                using (var brush = new SolidBrush(fore ?? Colour.TextQuaternary.Get(ColorScheme, name, cname)))
                {
                    g.DrawText(it.Text, font, brush, it.RectText, sf);
                }
            }
            DrawIcon(g, it, Colour.TextBase.Get(ColorScheme, name, cname));

            using (var path = it.RectCheck.RoundPath(Radius / 2))
            {
                g.Fill(Colour.Primary.Get(ColorScheme, name, cname), path);
                using (var brush = new Pen(Colour.BgBase.Get(ColorScheme, name, cname), 2.6F * Dpi))
                {
                    g.DrawLines(brush, it.RectCheck.CheckArrow());
                }
            }
        }
        void DrawTextIcon(Canvas g, ObjectItemCheck it, SolidBrush brush, Color? color, Color? foreSub, Font font)
        {
            if (it.SubText != null)
            {
                var size = g.MeasureText(it.Text, font);
                var rectSubText = new Rectangle(it.RectText.X + size.Width, it.RectText.Y, it.RectText.Width - size.Width, it.RectText.Height);
                g.DrawText(it.SubText, font, foreSub ?? it.ForeSub ?? Colour.TextQuaternary.Get(ColorScheme, name, cname), rectSubText, sf);
            }
            if (it.Enable) g.DrawText(it.Text, font, color, brush, it.RectText, sf);
            else g.DrawText(it.Text, font, Colour.TextQuaternary.Get(ColorScheme, name, cname), it.RectText, sf);
            DrawIcon(g, it, color ?? brush.Color);

            using (var path = it.RectCheck.RoundPath(Radius / 2))
            {
                g.Draw(Colour.BorderColor.Get(ColorScheme, name, cname), 2F * Dpi, path);
            }
        }
        void DrawIcon(Canvas g, ObjectItemCheck it, Color color)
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
        void DrawArrow(Canvas g, ObjectItemCheck item, Color color)
        {
            using (var pen = new Pen(color, Dpi * 1.4F))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                g.DrawLines(pen, item.RectArrow.TriangleLinesHorizontal(-1, .7F));
            }
        }

        #endregion

        #region 布局

        int tmpW = 0, tmp_padd = 0;
        List<ObjectItemCheck> LoadLayout(bool autoWidth, int width, IList<object> items, string? search, bool init = false) => this.GDI(g => LoadLayout(g, autoWidth, width, SearchList(items, search), init));
        List<ObjectItemCheck> LoadLayout(Canvas g, bool autoWidth, int width, IList<object> items, bool init)
        {
            var text_height = g.MeasureString(Config.NullText, FontMe).Height;
            if (items.Count > 0)
            {
                nodata = false;
                int sp = (int)Dpi, padd = (int)(text_height * .18F), padd2 = padd * 2, gap_x = (int)(DPadding.Width * Dpi), gap_y = (int)(DPadding.Height * Dpi),
                icon_size = (int)(text_height * .7F), icon_gap = (int)(text_height * .25F), item_height = text_height + gap_y * 2, icon_xy = (item_height - icon_size) / 2,
                gap_x2 = gap_x * 2, gap_y2 = gap_y * 2;

                tmp_padd = padd;

                #region 计算最大区域

                int maxw, maxwr;
                if (autoWidth)
                {
                    maxw = ItemMaxWidth(g, items, text_height, icon_size, icon_gap);
                    maxwr = maxw + gap_x2;
                }
                else
                {
                    maxwr = width - padd2;
                    maxw = maxwr - gap_x2;
                    sf |= FormatFlags.EllipsisCharacter;
                }
                sf |= FormatFlags.NoWrap;

                int item_step = item_height + ItemGap, item_count = 0, divider_count = 0, y = 0, sy = 0;
                var lists = new List<ObjectItemCheck>(items.Count);
                foreach (var value in items)
                {
                    if (value is GroupSelectItem group && group.Sub != null && group.Sub.Count > 0)
                    {
                        item_count++;
                        var rect = new Rectangle(padd, padd + y, maxwr, item_height);
                        lists.Add(new ObjectItemCheck(group, rect, new Rectangle(rect.X + gap_x, rect.Y, rect.Width - gap_x2, rect.Height)));
                        y += item_step;
                        foreach (var sub in group.Sub) lists.Add(ItemLayout(sub, ref item_count, ref divider_count, ref y, padd, padd2, sp, gap_x, gap_x2, icon_size, icon_gap, icon_xy, item_height, item_step, text_height, maxwr, ref sy, false));
                    }
                    else lists.Add(ItemLayout(value, ref item_count, ref divider_count, ref y, padd, padd2, sp, gap_x, gap_x2, icon_size, icon_gap, icon_xy, item_height, item_step, text_height, maxwr, ref sy));
                }

                #endregion

                // 每项高度为 item_height，项间留 ItemGap；最后一项之后不再留间隔
                int maxh = item_step * item_count + padd2 - (item_count > 0 ? ItemGap : 0);
                if (divider_count > 0) maxh += divider_count * (padd2 + sp);
                int h = maxh, w = maxw + padd2 + gap_x2;
                if (MaxCount > 0 && item_count > MaxCount)
                {
                    if (autoWidth) w += ScrollBar.SIZE - padd;
                    h = item_step * MaxCount + padd2 - ItemGap;
                    ScrollBar.SetVrSize(0, maxh, new Rectangle(0, 0, w, h));
                    if (sy > 0) ScrollBar.ValueY = sy;
                }
                else ScrollBar.SetVrSize(0, 0);
                if (init) tmpW = w;
                SetSize(w, h);
                return lists;
            }
            else
            {
                nodata = true;
                int w = width;
                if (autoWidth) w = (int)(g.MeasureText(Localization.Get("NoData", "暂无数据"), FontMe).Width * 1.6F);
                if (init) tmpW = w;
                if (DropNoMatchClose) ISClose();
                else SetSize(w, text_height * 5);
                return new List<ObjectItemCheck>(0);
            }
        }
        int ItemMaxWidth(Canvas g, IList<object> items, int text_height, int icon_size, int icon_gap)
        {
            int tmp = 0;
            foreach (var item in items)
            {
                int tmp2 = ItemMaxWidth(g, item, text_height, icon_size, icon_gap);
                if (tmp2 > tmp) tmp = tmp2;
            }
            return tmp;
        }
        int ItemMaxWidth(Canvas g, object obj, int text_height, int icon_size, int icon_gap)
        {
            if (obj is SelectItem it)
            {
                int tmp = g.MeasureText(it.Text + it.SubText, FontMe).Width;
                if (it.Online > -1) tmp += icon_size;
                if (it.Icon != null || it.IconSvg != null) tmp += icon_size + icon_gap;
                if (it.Sub != null && it.Sub.Count > 0) tmp += icon_size + icon_gap;
                return tmp + text_height + icon_gap;
            }
            else if (obj is GroupSelectItem group && group.Sub != null && group.Sub.Count > 0) return ItemMaxWidth(g, group.Sub, text_height, icon_size, icon_gap);
            else if (obj is DividerSelectItem) return 0;
            else
            {
                var text = obj.ToString();
                if (text == null) return 0;
                var size = g.MeasureText(text, FontMe);
                return size.Width + text_height + icon_gap;
            }
        }
        ObjectItemCheck ItemLayout(object value, ref int item_count, ref int divider_count, ref int y, int padd, int padd2, int sp, int gap_x, int gap_x2, int icon_size, int icon_gap, int icon_xy, int item_height, int item_step, int text_height, int maxwr, ref int sy, bool no_id = true)
        {
            ObjectItemCheck item;
            if (value is DividerSelectItem)
            {
                divider_count++;
                item = new ObjectItemCheck(new Rectangle(padd, padd2 + y, maxwr, sp));
                y += padd2 + sp;
            }
            else
            {
                item_count++;
                var rect = new Rectangle(padd, padd + y, maxwr, item_height);
                int ux = gap_x, uw = gap_x2 + text_height;
                int check_xy = (item_height - text_height) / 2;
                var rect_check = new Rectangle(rect.X + ux, rect.Y + check_xy, text_height, text_height);
                ux += text_height + icon_gap;
                if (value is SelectItem it)
                {
                    item = new ObjectItemCheck(it, rect, rect_check) { NoIndex = no_id };
                    if (it.Online > -1)
                    {
                        int dot_xy = (item_height - icon_gap) / 2;
                        item.RectOnline = new Rectangle(rect.X + ux + icon_gap / 2, rect.Y + dot_xy, icon_gap, icon_gap);
                        ux += icon_size;
                        uw += icon_size;
                    }
                    if (item.HasIcon)
                    {
                        int tmp = icon_size + icon_gap;
                        item.RectIcon = new Rectangle(rect.X + ux, rect.Y + icon_xy, icon_size, icon_size);
                        ux += tmp;
                        uw += tmp;
                    }
                    if (item.HasSub)
                    {
                        item.RectArrow = new Rectangle(rect.Right - gap_x - icon_size, rect.Y + icon_xy, icon_size, icon_size);
                        uw += icon_size + icon_gap;
                    }
                    item.RectText = new Rectangle(rect.X + ux, rect.Y, rect.Width - uw, rect.Height);
                }
                else item = new ObjectItemCheck(value, rect, new Rectangle(rect.X + ux, rect.Y, rect.Width - uw, rect.Height), rect_check) { NoIndex = no_id };
                if (sy == 0 && FindSelectedValue(item)) sy = y;
                y += item_step;
            }
            return item;
        }

        public void FocusItem(ObjectItemCheck item)
        {
            if (item.SetHover(true))
            {
                if (ScrollBar.ShowY) ScrollBar.ValueY = item.Rect.Y - item.Rect.Height - ItemGap;
                Print();
            }
        }

        #endregion

        #region 鼠标

        int hoveindex = -1, hoveindexold = -1;
        bool down = false;
        protected override void OnMouseDown(MouseButtons button, int clicks, int x, int y, int delta)
        {
            if (ScrollBar.MouseDown(x, y))
            {
                OnTouchDown(x, y);
                down = true;
            }
        }
        protected override void OnMouseMove(MouseButtons button, int clicks, int x, int y, int delta)
        {
            if (ScrollBar.MouseMove(x, y) && OnTouchMove(x, y))
            {
                // 鼠标进入本级：键盘活动层级跟随鼠标
                SubLayeredLevel.SetLevel(PARENT, select_x);
                hoveindex = -1;
                int count = 0, hand = 0, sy = ScrollBar.Value;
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
                foreach (var it in Items)
                {
                    if (it.Enable && it.SID && it.Contains(x, y, 0, sy, out _))
                    {
                        OnClick(it);
                        return;
                    }
                }
            }
            else down = false;
        }

        void OnClick(ObjectItemCheck it)
        {
            if (it.Group && it.Tag is GroupSelectItem group && group.Sub != null && group.Sub.Count > 0)
            {
                int count = 0;
                foreach (var item in group.Sub)
                {
                    if (selectedValue.Contains(item))
                    {
                        count++;
                        break;
                    }
                }
                if (count > 0)
                {
                    foreach (var item in group.Sub)
                    {
                        if (selectedValue.Contains(item)) selectedValue.Remove(item);
                    }
                }
                else
                {
                    foreach (var item in group.Sub)
                    {
                        if (!selectedValue.Contains(item)) selectedValue.Add(item);
                    }
                }
            }
            else
            {
                if (it.Sub == null || it.Sub.Count == 0)
                {
                    if (selectedValue.Contains(it.Tag)) selectedValue.Remove(it.Tag);
                    else
                    {
                        if (MaxChoiceCount > 0 && selectedValue.Count >= MaxChoiceCount) return;
                        selectedValue.Add(it.Tag);
                    }
                }
                else
                {
                    if (selectedValue.Contains(it.Tag))
                    {
                        selectedValue.Remove(it.Tag);
                        DelValues(it.Sub);
                    }
                    else
                    {
                        selectedValue.Add(it.Tag);
                        AddValues(it.Sub);
                    }
                    subForm?.Rload(selectedValue);
                }
            }
            if (PARENT is SelectMultiple select) select.SelectedValue = selectedValue.ToArray();
            down = false;
            Print();
        }

        void OpenDown(ObjectItemCheck it, IList<object> sub, int tag = -1)
        {
            var rect = new Rectangle(it.Rect.X + tmp_padd, it.Rect.Y - ScrollBar.ValueY - tmp_padd, it.Rect.Width, it.Rect.Height);
            if (PARENT is SelectMultiple select)
            {
                subForm = new LayeredFormSelectMultipleCheck(select, select_x + 1, this, Radius, ArrowSize, it.MaxCount, tmp_padd + it.Rect.Height / 2F, rect, sub, tag);
                subForm.Show(this);
            }
        }
        public override void IClosing()
        {
            if (select_x == 0)
            {
                var item = this;
                while (item.lay is LayeredFormSelectMultipleCheck form)
                {
                    if (item == form) return;
                    form.IClose();
                    item = form;
                }
            }
        }
        void AddValues(IList<object> sub)
        {
            foreach (var it in sub)
            {
                if (it is SelectItem sit)
                {
                    if (!selectedValue.Contains(sit.Tag)) selectedValue.Add(sit.Tag);
                    if (sit.Sub != null && sit.Sub.Count > 0) AddValues(sit.Sub);
                }
                else if (!selectedValue.Contains(it)) selectedValue.Add(it);
            }
        }
        void DelValues(IList<object> sub)
        {
            foreach (var it in sub)
            {
                if (it is SelectItem sit)
                {
                    selectedValue.Remove(sit.Tag);
                    if (sit.Sub != null && sit.Sub.Count > 0) DelValues(sit.Sub);
                }
                else selectedValue.Remove(it);
            }
        }

        protected override void OnMouseWheel(MouseButtons button, int clicks, int x, int y, int delta)
        {
            if (delta != 0) ScrollBar.MouseWheel(delta);
        }
        protected override bool OnTouchScrollY(int x, int y, int value) => ScrollBar.MouseWheelYCore(value);

        #endregion

        #region 方法

        public override void SetValues(object[] value)
        {
            selectedValue = new List<object>(value.Length);
            selectedValue.AddRange(value);
            RefreshSub();
            Print();
        }
        public override void SetValues(List<object> value)
        {
            selectedValue = value;
            RefreshSub();
            Print();
        }
        public override void ClearValues()
        {
            selectedValue = new List<object>(0);
            RefreshSub();
            Print();
        }
        void RefreshSub()
        {
            if (subForm == null || subForm.IsDisposed) return;
            subForm.Rload(selectedValue);
        }

        #endregion

        #region 筛选

        #region 主动搜索

        string? tmpTextChange;
        /// <summary>
        /// 搜索指定文本
        /// </summary>
        /// <param name="search"></param>
        public override void TextChange(string search)
        {
            var tmp = tmpTextChange = System.DateTime.Now.Ticks.ToString();
            ITask.Run(() =>
            {
                var objectItems = LoadLayout(AutoWidth, tmpW, ItemOS, search);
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

        IList<object> SearchList(IList<object> items, string? search)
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
        void SearchList(IList<object> items, string search, ref List<ItemSearchWeigth<object>> listSearch, ref object? select)
        {
            foreach (var it in items)
            {
                if (it == null || it is DividerSelectItem) continue;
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
            if (selectedValue.Contains(val.Tag)) return true;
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

        bool FindSelectedValue(ObjectItemCheck val)
        {
            if (selectedValue.Contains(val.Tag)) return true;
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

        bool FindSelectedValue(object val) => selectedValue.Contains(val);

        #endregion
    }
}