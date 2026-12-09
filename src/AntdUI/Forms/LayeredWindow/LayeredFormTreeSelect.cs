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
    /// <summary>
    /// TreeSelect 下拉（单选/多选共用）
    /// </summary>
    internal class LayeredFormTreeSelect : ILayeredShadowForm, SubLayeredForm
    {
        public override string name => nameof(TreeSelect);

        TreeSelect control;
        TAMode ColorScheme;
        string keyid = nameof(TreeSelect), cname;
        int ArrowSize = 8;
        Size DPadding;
        bool CheckMode = false, ListAutoWidth = false;
        int MaxCount = 0, MaxHeight = 0;
        ScrollBar ScrollBar;
        /// <summary>
        /// 当前行（只读快照，布局时整体替换，保证后台渲染安全）
        /// </summary>
        List<TreeSelectItem> rows = new List<TreeSelectItem>(16);
        string? filterText;
        int hoverIndex = -1;

        int text_height, gap, row_height, icon_size, depth_gap, padd, padd_y, content_height;
        Rectangle content_rect;
        int row_pad, row_radius;

        #region 初始化

        public LayeredFormTreeSelect(TreeSelect control)
        {
            this.control = control;
            PARENT = control;
            cname = control.Name;
            SetFont(control.Font);
            ColorScheme = control.ColorScheme;
            SetTopMost(control.Parent, Handle);
            SetDpi(control);
            ScrollBar = new ScrollBar(this, control.ColorScheme);
            DPadding = control.DropDownPadding;
            MaxCount = Math.Max(0, control.MaxCount);
            MaxHeight = Math.Max(0, control.DropDownMaxHeight);
            CheckMode = control.CheckMode;
            ListAutoWidth = control.ListAutoWidth;

            float dpi = Dpi;
            if (dpi == 1F) Radius = control.DropDownRadius ?? control.Radius;
            else
            {
                ArrowSize = (int)(8 * dpi);
                Radius = (int)(control.DropDownRadius ?? control.Radius * dpi);
            }

            if (control.DefaultExpandAll) ExpandAll(control.Items);
            LoadLayout(true);
            CLocation(control, control.Placement, control.DropDownArrow, ArrowSize);
            Init();
        }

        void Init()
        {
            int index = FindSelectIndex();
            if (index > -1) ScrollTo(index);
            KeyCall = keys =>
            {
                switch (keys)
                {
                    case Keys.Escape:
                        IClose();
                        return true;
                    case Keys.Up:
                        MoveHover(-1);
                        return true;
                    case Keys.Down:
                        MoveHover(1);
                        return true;
                    case Keys.Enter:
                    case Keys.Space:
                        if (HoverItem == null) return false;
                        if (!HoverItem.Enable) return false;
                        if (control.Multiple) Toggle(HoverItem);
                        else OnSelect(HoverItem);
                        return true;
                    case Keys.Left:
                        {
                            var it = HoverItem;
                            if (it == null) return false;
                            if (it.CanExpand && it.Expand)
                            {
                                SetExpand(it, false);
                                return true;
                            }
                            if (it.ParentItem != null)
                            {
                                int index = rows.IndexOf(it.ParentItem);
                                if (index > -1)
                                {
                                    SetHover(index);
                                    return true;
                                }
                            }
                            return false;
                        }
                    case Keys.Right:
                        {
                            var it = HoverItem;
                            if (it == null) return false;
                            if (it.CanExpand)
                            {
                                if (!it.Expand) SetExpand(it, true);
                                else
                                {
                                    int index = rows.IndexOf(it.Items[0]);
                                    if (index > -1) SetHover(index);
                                }
                                return true;
                            }
                            return false;
                        }
                }
                return false;
            };
        }

        TreeSelectItem? HoverItem => hoverIndex > -1 && hoverIndex < rows.Count ? rows[hoverIndex] : null;

        void ExpandAll(TreeSelectItemCollection? items)
        {
            if (items == null) return;
            foreach (var it in items)
            {
                if (it.Items == null || it.Items.Count == 0) continue;
                it.Expand = true;
                ExpandAll(it.Items);
            }
        }

        int FindSelectIndex()
        {
            if (rows.Count == 0) return -1;
            for (int i = 0; i < rows.Count; i++)
            {
                if (IsSelected(rows[i])) return i;
            }
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].Enable) return i;
            }
            return -1;
        }

        bool IsSelected(TreeSelectItem item) => control.Multiple ? item.CheckState == CheckState.Checked : control.IsSelected(item);

        #endregion

        #region 布局

        readonly object layoutLock = new object();
        string? tmpTextChange;

        volatile bool printPending;

        /// <summary>
        /// 渲染（加载动画线程也会回调）：跨线程时用 BeginInvoke 排队并合并帧，
        /// 保证所有绘制都在 UI 线程串行执行，既不阻塞动画线程也不会造成位图竞争。
        /// </summary>
        void PrintSafe()
        {
            if (IsDisposed || Disposing) return;
            if (IsHandleCreated && InvokeRequired)
            {
                if (printPending) return;
                printPending = true;
                try
                {
                    BeginInvoke(() =>
                    {
                        printPending = false;
                        if (IsDisposed) return;
                        Print();
                    });
                }
                catch { printPending = false; }
                return;
            }
            Print();
        }

        void PrintAndClearSafe()
        {
            if (IsDisposed || Disposing) return;
            if (IsHandleCreated && InvokeRequired)
            {
                try
                {
                    BeginInvoke(() =>
                    {
                        if (IsDisposed) return;
                        PrintAndClear();
                    });
                }
                catch { }
                return;
            }
            PrintAndClear();
        }

        /// <summary>
        /// 布局结果（测量与窗体应用分离，支持线程测量）
        /// </summary>
        struct LayoutInfo
        {
            public LayoutInfo(List<TreeSelectItem> rows, int maxRight, int contentHeight)
            {
                Rows = rows;
                MaxRight = maxRight;
                ContentHeight = contentHeight;
            }

            public List<TreeSelectItem> Rows { get; }
            public int MaxRight { get; }
            public int ContentHeight { get; }
        }

        void Relayout(bool saveScroll = true)
        {
            int sy = saveScroll ? ScrollBar.Value : 0;
            LoadLayout(false);
            if (sy > 0) ScrollBar.ValueY = sy;
            if (hoverIndex >= rows.Count) hoverIndex = -1;
            PrintSafe();
        }

        void LoadLayout(bool init)
        {
            LayoutInfo info;
            lock (layoutLock) info = this.GDI(g => Measure(g, filterText));
            Apply(info, init);
        }

        /// <summary>
        /// 测量布局（过滤 + 计算坐标，可在线程中执行）
        /// </summary>
        LayoutInfo Measure(Canvas g, string? filter)
        {
            var size = g.MeasureString(Config.NullText, FontMe);
            text_height = size.Height;
            padd = (int)(DPadding.Width * Dpi);
            padd_y = (int)(DPadding.Height * Dpi);
            gap = (int)(text_height * .4F);
            row_height = text_height + padd_y * 2;
            icon_size = text_height;
            depth_gap = icon_size;
            row_pad = Math.Max(1, (int)(4 * Dpi));
            row_radius = row_pad;

            var list = new List<TreeSelectItem>(16);
            int y = padd_y, maxRight = 0;
            HashSet<TreeSelectItem>? filterSet = null;
            if (!string.IsNullOrEmpty(filter) && control.Items != null)
            {
                filterSet = new HashSet<TreeSelectItem>();
                CollectFilter(control.Items, filter, filterSet);
            }
            if (control.Items != null) BuildRows(g, list, control.Items, 0, null, ref y, ref maxRight, filterSet);
            return new LayoutInfo(list, maxRight, y + padd_y);
        }

        /// <summary>
        /// 应用布局（必须在 UI 线程调用）
        /// </summary>
        void Apply(LayoutInfo info, bool init)
        {
            rows = info.Rows;
            content_height = info.ContentHeight;

            int w = ListAutoWidth ? Math.Max(info.MaxRight + padd * 2, text_height * 6) : control.ReadRectangle.Width;
            if (w < 1) w = text_height * 10;

            int max_height = int.MaxValue;
            if (MaxCount > 0) max_height = row_height * MaxCount + padd_y * 2;
            if (MaxHeight > 0)
            {
                int px = (int)Math.Round(MaxHeight * Dpi);
                if (px < max_height) max_height = px;
            }
            int h;
            if (rows.Count == 0) h = row_height * 3;
            else h = content_height > max_height ? max_height : content_height;

            if (PARENT is Control parent)
            {
                var screen = Screen.FromPoint(PointToScreen(parent)).WorkingArea;
                int screen_h = screen.Height - shadow2;
                if (h > screen_h) h = screen_h;
            }

            if (rows.Count == 0 || content_height <= h) ScrollBar.SetVrSize(0, 0);
            else
            {
                ScrollBar.SetVrSize(0, content_height, new Rectangle(0, 0, w, h));
                if (ListAutoWidth) w += ScrollBar.SIZE;
            }
            content_rect = new Rectangle(0, 0, w, h);

            if (init) SetSize(w, h);
            else
            {
                var tr = TargetRect;
                SetSize(w, h);
                if (animateConfig.Inverted)
                {
                    // 向上弹出时保持底边不动
                    int nh = TargetRect.Height - shadow2, oh = tr.Height - shadow2;
                    SetLocationY(tr.Y - (nh - oh));
                }
            }
            SyncLoading();
        }

        void BuildRows(Canvas g, List<TreeSelectItem> list, TreeSelectItemCollection items, int depth, TreeSelectItem? parent, ref int y, ref int maxRight, HashSet<TreeSelectItem>? filter)
        {
            int i = 0;
            foreach (var it in items)
            {
                it.Index = i++;
                if (!it.Visible) continue;
                if (filter != null && !filter.Contains(it)) continue;
                it.PARENT = control;
                it.ParentItem = parent;
                it.SetRect(g, FontMe, depth, CheckMode, padd, y, row_height, depth_gap, icon_size, text_height, gap);
                list.Add(it);
                if (it.subtxt_rect.Width > 0)
                {
                    if (it.subtxt_rect.Right > maxRight) maxRight = it.subtxt_rect.Right;
                }
                else if (it.txt_rect.Right > maxRight) maxRight = it.txt_rect.Right;
                y += row_height;
                if (it.CanExpand && (it.Expand || filter != null))
                {
                    BuildRows(g, list, it.Items, depth + 1, it, ref y, ref maxRight, filter);
                }
            }
        }

        bool CollectFilter(TreeSelectItemCollection items, string text, HashSet<TreeSelectItem> set)
        {
            bool match = false;
            foreach (var it in items)
            {
                if (!it.Visible) continue;
                bool self = it.Text != null && it.Text.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
                bool child = false;
                if (it.Items != null && it.Items.Count > 0) child = CollectFilter(it.Items, text, set);
                if (self || child)
                {
                    set.Add(it);
                    match = true;
                }
            }
            return match;
        }

        #endregion

        #region 参数

        public ILayeredForm? SubForm() => null;

        #endregion

        #region 渲染

        public override void PrintBg(Canvas g, Rectangle rect, GraphicsPath path)
        {
            using (var brush = new SolidBrush(Colour.BgElevated.Get(ColorScheme, keyid, cname)))
            {
                g.Fill(brush, path);
                if (shadow == 0)
                {
                    int bor = (int)Dpi, bor2 = bor * 2;
                    using (var path2 = new Rectangle(rect.X + bor, rect.Y + bor, rect.Width - bor2, rect.Height - bor2).RoundPath(Radius))
                    {
                        g.Draw(Colour.BorderColor.Get(ColorScheme, keyid, cname), bor, path2);
                    }
                    return;
                }
                if (ArrowLine != null) g.FillPolygon(brush, ArrowLine);
            }
        }

        struct RowPalette
        {
            public Color Text, Sub, Disable, Hover, Active;
            public static RowPalette Create(TAMode scheme, string keyid, string cname, bool enabled)
            {
                return new RowPalette
                {
                    Text = enabled ? Colour.Text.Get(scheme, keyid, cname) : Colour.TextQuaternary.Get(scheme, keyid, cname),
                    Sub = Colour.TextTertiary.Get(scheme, keyid, cname),
                    Disable = Colour.TextQuaternary.Get(scheme, keyid, cname),
                    Hover = Colour.FillSecondary.Get(scheme, keyid, cname),
                    Active = Colour.PrimaryBg.Get(scheme, keyid, cname),
                };
            }
        }

        public override void PrintContent(Canvas g, Rectangle rect, GraphicsState state)
        {
            var list = rows;
            if (list.Count == 0)
            {
                g.PaintEmpty(rect, FontMe, Colour.TextTertiary.Get(ColorScheme, keyid, cname), Localization.Get("NoData", "暂无数据"));
                g.Restore(state);
                return;
            }
            using (var path = rect.RoundPath(Radius)) g.SetClip(path);

            int sy = ScrollBar.Value;
            g.TranslateTransform(0, -sy);

            bool enable_all = control.Enabled;
            var palette = RowPalette.Create(ColorScheme, keyid, cname, enable_all);
            var hover = hoverIndex > -1 && hoverIndex < list.Count ? list[hoverIndex] : null;
            int rowWidth = rect.Width - (ScrollBar.ShowY ? ScrollBar.SIZE : 0);

            foreach (var it in list)
            {
                if (!rect.IsItemVisible(sy, it.rect)) continue;
                PaintRow(g, rowWidth, it, enable_all, it == hover, palette);
            }
            g.Restore(state);
            ScrollBar.Paint(g, ColorScheme);
        }

        readonly FormatFlags sf = FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.NoWrapEllipsis;

        void PaintRow(Canvas g, int width, TreeSelectItem it, bool enable_all, bool hover, RowPalette palette)
        {
            bool enable = enable_all && it.Enable;
            bool selected = IsSelected(it);
            Color color = enable ? (it.Fore ?? palette.Text) : palette.Disable;

            var row = new Rectangle(row_pad, it.rect.Y, width - row_pad * 2, row_height);
            if (selected) Fill(g, row, it.Back ?? palette.Active);
            else if (it.Back.HasValue) Fill(g, row, it.Back.Value);
            else if (hover && enable) Fill(g, row, palette.Hover);

            if (it.IsLoading) PaintLoading(g, it.arrow_rect, enable ? palette.Text : palette.Disable);
            else if (it.CanExpand) PaintArrow(g, it, color);

            if (CheckMode) PaintCheck(g, it, enable);
            if (it.Icon != null) g.Image(it.Icon, it.ico_rect);
            else if (it.IconSvg != null) g.Svg(it.IconSvg, it.ico_rect, color);

            int right = width - row_pad - padd / 2;
            var txt = it.txt_rect;
            int txt_width = Math.Min(txt.Width, right - txt.X);
            if (txt_width > 0)
            {
                g.DrawText(it.Text, FontMe, color, new Rectangle(txt.X, txt.Y, txt_width, txt.Height), sf);
            }
            if (it.SubTitle != null)
            {
                var sub = it.subtxt_rect;
                int sub_width = Math.Min(sub.Width, right - sub.X);
                if (sub_width > 0) g.DrawText(it.SubTitle, FontMe, enable ? (it.ForeSub ?? palette.Sub) : palette.Disable, new Rectangle(sub.X, sub.Y, sub_width, sub.Height), sf);
            }
        }

        void Fill(Canvas g, Rectangle rect, Color color)
        {
            using (var path = rect.RoundPath(row_radius))
            {
                g.Fill(color, path);
            }
        }

        void PaintArrow(Canvas g, TreeSelectItem it, Color color)
        {
            using (var pen = new Pen(color, 2F))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                if (it.Expand) g.DrawLines(pen, it.arrow_rect.TriangleLinesVertical(-1, .4F));
                else
                {
                    int size = it.arrow_rect.Width / 2;
                    var state = g.Save();
                    g.TranslateTransform(it.arrow_rect.X + size, it.arrow_rect.Y + size);
                    g.RotateTransform(-90F);
                    g.DrawLines(pen, new Rectangle(-size, -size, it.arrow_rect.Width, it.arrow_rect.Height).TriangleLinesVertical(-1, .4F));
                    g.Restore(state);
                }
            }
        }

        void PaintLoading(Canvas g, Rectangle rect, Color color)
        {
            var arc = new Rectangle(rect.X + row_pad, rect.Y + row_pad, rect.Width - row_pad * 2, rect.Height - row_pad * 2);
            g.DrawArc(color, Math.Max(1F, 2F * Dpi), arc, loadingAngle * 360F, 270F);
        }

        void PaintCheck(Canvas g, TreeSelectItem it, bool enable)
        {
            var state = control.GetCheckState(it);
            if (check_radius <= 0F) check_radius = Math.Max(2F, it.check_rect.Width * .22F);
            using (var path = it.check_rect.RoundPath(check_radius))
            {
                var bor2 = 2F * Dpi;
                if (!enable)
                {
                    g.Fill(Colour.FillQuaternary.Get(ColorScheme, keyid, cname), path);
                    if (state == CheckState.Indeterminate) g.Fill(Colour.TextQuaternary.Get(ColorScheme, keyid, cname), Checkbox.PaintBlock(it.check_rect));
                    else if (state == CheckState.Checked) g.DrawLines(Colour.TextQuaternary.Get(ColorScheme, keyid, cname), bor2, TreeSelectTick(it.check_rect));
                    g.DrawBorder(Colour.BorderColorDisable.Get(ColorScheme, keyid, cname), bor2, path);
                }
                else if (state == CheckState.Indeterminate)
                {
                    g.DrawBorder(Colour.BorderColor.Get(ColorScheme, keyid, cname), bor2, path);
                    g.Fill(Colour.Primary.Get(ColorScheme, keyid, cname), Checkbox.PaintBlock(it.check_rect));
                }
                else if (state == CheckState.Checked)
                {
                    g.Fill(Colour.Primary.Get(ColorScheme, keyid, cname), path);
                    g.DrawLines(Colour.BgBase.Get(ColorScheme, keyid, cname), bor2, TreeSelectTick(it.check_rect));
                }
                else g.DrawBorder(Colour.BorderColor.Get(ColorScheme, keyid, cname), bor2, path);
            }
        }

        float check_radius = 0F;

        static PointF[] TreeSelectTick(RectangleF rect)
        {
            float size = rect.Height * 0.15F, size2 = rect.Height * 0.2F, size3 = rect.Height * 0.26F;
            return new PointF[] {
                new PointF(rect.X + size, rect.Y + rect.Height / 2),
                new PointF(rect.X + rect.Width * 0.4F, rect.Y + (rect.Height - size3)),
                new PointF(rect.X + rect.Width - size2, rect.Y + size2),
            };
        }

        #endregion

        #region 加载动画

        AnimationTask? ThreadLoading;
        float loadingAngle;

        /// <summary>
        /// 加载动画周期（毫秒）
        /// </summary>
        const int LoadingSpeedTime = 1500;

        /// <summary>
        /// 加载动画帧间隔（毫秒）
        /// </summary>
        const int LoadingInterval = 20;

        /// <summary>
        /// 是否有节点正在加载
        /// </summary>
        bool HasLoading
        {
            get
            {
                var list = rows;
                foreach (var it in list)
                {
                    if (it.IsLoading) return true;
                }
                return false;
            }
        }

        /// <summary>
        /// 同步加载动画（参考 Button.Loading）
        /// </summary>
        void SyncLoading()
        {
            if (!HasLoading)
            {
                if (ThreadLoading == null) return;
                ThreadLoading.Dispose();
                ThreadLoading = null;
                loadingAngle = 0F;
                PrintSafe();
                return;
            }
            if (ThreadLoading != null) return;
            ThreadLoading = new AnimationTask(new AnimationLinearFixedConfig(this, i =>
            {
                if (!HasLoading) return false;
                loadingAngle = i;
                PrintSafe();
                return true;
            }, LoadingInterval, Animation.TotalFrames(LoadingInterval, LoadingSpeedTime)).SetEnd(PrintSafe).SetPriority());
        }

        #endregion

        #region 鼠标

        TreeSelectItem? downItem;
        TreeCType downType = TreeCType.None;
        bool down = false;

        protected override void OnMouseDown(MouseButtons button, int clicks, int x, int y, int delta)
        {
            down = false;
            downItem = null;
            downType = TreeCType.None;
            if (button != MouseButtons.Left) return;
            if (!ScrollBar.MouseDown(x, y)) return;
            var hit = HitTest(x, y, out var type);
            if (hit == null) return;
            down = true;
            downItem = hit;
            downType = type;
            OnTouchDown(x, y);
        }

        protected override void OnMouseMove(MouseButtons button, int clicks, int x, int y, int delta)
        {
            if (!ScrollBar.MouseMove(x, y))
            {
                SetCursor(false);
                return;
            }
            if (!OnTouchMove(x, y))
            {
                SetCursor(false);
                return;
            }
            var hit = HitTest(x, y, out var type);
            int index = hit == null ? -1 : rows.IndexOf(hit);
            if (index != hoverIndex)
            {
                hoverIndex = index;
                PrintSafe();
            }
            SetCursor(hit != null && hit.Enable);
        }

        protected override void OnMouseUp(MouseButtons button, int clicks, int x, int y, int delta)
        {
            bool can = down;
            var item = downItem;
            var type = downType;
            down = false;
            downItem = null;
            downType = TreeCType.None;

            if (!ScrollBar.MouseUp()) return;
            if (!OnTouchUp()) return;
            if (!can || item == null || button != MouseButtons.Left) return;
            if (!item.Enable) return;

            // 抬起位置与按下位置必须是同一节点同一区域，避免拖动误触
            var hit = HitTest(x, y, out var typeUp);
            if (hit != item || typeUp != type) return;

            switch (type)
            {
                case TreeCType.Arrow:
                    SetExpand(item, !item.Expand);
                    break;
                case TreeCType.Check:
                case TreeCType.Item:
                    if (control.Multiple) Toggle(item);
                    else OnSelect(item);
                    break;
            }
        }

        void OnSelect(TreeSelectItem item) => control.DropDownChange(item);

        void Toggle(TreeSelectItem item)
        {
            control.DropDownCheck(item, control.GetCheckState(item) != CheckState.Checked);
            hoverIndex = rows.IndexOf(item);
            PrintSafe();
        }

        /// <summary>
        /// 展开/收起节点（无子节点且已声明非叶子时触发异步加载）
        /// </summary>
        void SetExpand(TreeSelectItem item, bool expand)
        {
            if (!item.CanExpand)
            {
                item.Expand = expand;
                Relayout();
                return;
            }
            if (!expand)
            {
                item.Expand = false;
                Relayout();
                return;
            }
            if (item.NeedLoad && control.HasLoadData)
            {
                control.RequestLoadData(item);
                Relayout();
                return;
            }
            item.Expand = true;
            Relayout();
        }

        TreeSelectItem? HitTest(int x, int y, out TreeCType type)
        {
            type = TreeCType.None;
            if (ScrollBar.ShowY && x >= content_rect.Right - ScrollBar.SIZE) return null;
            int cy = y + ScrollBar.Value;
            foreach (var it in rows)
            {
                if (cy < it.rect_all.Y || cy >= it.rect_all.Bottom) continue;
                if (it.CanExpand && it.arrow_rect.Contains(x, cy))
                {
                    type = TreeCType.Arrow;
                    return it;
                }
                if (CheckMode && it.check_rect.Contains(x, cy))
                {
                    type = TreeCType.Check;
                    return it;
                }
                if (x < it.rect_all.X) continue;
                type = TreeCType.Item;
                return it;
            }
            return null;
        }

        void MoveHover(int dir)
        {
            if (rows.Count == 0) return;
            int index = hoverIndex;
            for (int i = 0; i < rows.Count; i++)
            {
                index += dir;
                if (index < 0) index = rows.Count - 1;
                else if (index >= rows.Count) index = 0;
                if (rows[index].Enable) break;
            }
            SetHover(index);
        }

        void SetHover(int index)
        {
            if (index < 0 || index >= rows.Count) return;
            hoverIndex = index;
            ScrollTo(index);
            PrintSafe();
        }

        void ScrollTo(int index)
        {
            if (!ScrollBar.ShowY) return;
            var it = rows[index];
            int sy = ScrollBar.Value, h = content_rect.Height;
            if (it.rect.Y < sy) ScrollBar.ValueY = AlignScroll(it.rect.Y);
            else if (it.rect.Bottom > sy + h) ScrollBar.ValueY = AlignScroll(it.rect.Bottom - h);
        }

        /// <summary>
        /// 滚动值对齐行高（避免顶部露出半行）
        /// </summary>
        int AlignScroll(int value)
        {
            if (row_height <= 0) return value;
            int aligned = (int)Math.Ceiling(value / (double)row_height) * row_height;
            return aligned < 0 ? 0 : aligned;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (RunAnimation) return;
            ScrollBar.Leave();
            SetCursor(false);
            if (hoverIndex > -1)
            {
                hoverIndex = -1;
                PrintSafe();
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseWheel(MouseButtons button, int clicks, int x, int y, int delta) => ScrollBar.MouseWheel(delta);

        protected override bool OnTouchScrollY(int x, int y, int value) => ScrollBar.MouseWheelYCore(value);

        #endregion

        #region 变化

        /// <summary>
        /// 搜索过滤（测量放到线程，避免连续输入卡顿）
        /// </summary>
        public void TextChange(string? text)
        {
            filterText = text;
            hoverIndex = -1;
            var tmp = tmpTextChange = DateTime.Now.Ticks.ToString();
            ITask.Run(() =>
            {
                if (IsDisposed) return;
                LayoutInfo info;
                try
                {
                    lock (layoutLock) info = this.GDI(g => Measure(g, text));
                }
                catch { return; }
                if (tmp != tmpTextChange) return;
                OnUI(() =>
                {
                    if (tmp != tmpTextChange || IsDisposed) return;
                    try
                    {
                        Apply(info, false);
                        int index = FindSelectIndex();
                        if (index > -1) ScrollTo(index);
                        PrintAndClearSafe();
                    }
                    catch { }
                });
            });
        }

        /// <summary>
        /// 回到 UI 线程执行
        /// </summary>
        void OnUI(Action action)
        {
            if (IsDisposed) return;
            if (IsHandleCreated && InvokeRequired)
            {
                try { BeginInvoke(action); } catch { }
                return;
            }
            action();
        }

        /// <summary>
        /// 数据变化
        /// </summary>
        public void ItemChanged()
        {
            if (hoverIndex >= rows.Count) hoverIndex = -1;
            Relayout();
        }

        /// <summary>
        /// 选中状态变化
        /// </summary>
        public void SelectionChanged() => PrintSafe();

        /// <summary>
        /// 控件尺寸变化
        /// </summary>
        public void SizeChange()
        {
            LoadLayout(false);
            CLocation(control, control.Placement, control.DropDownArrow, ArrowSize);
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ThreadLoading?.Dispose();
                ThreadLoading = null;
            }
            base.Dispose(disposing);
        }
    }
}
