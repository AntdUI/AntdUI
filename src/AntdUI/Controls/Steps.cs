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
using System.Threading;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Steps 步骤条
    /// </summary>
    /// <remarks>引导用户按照流程完成任务的导航条。</remarks>
    [Description("Steps 步骤条")]
    [ToolboxItem(true)]
    [DefaultProperty("Current")]
    [DefaultEvent("ItemClick")]
    public class Steps : IControl, IEventListener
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

        int current = 0;
        /// <summary>
        /// 指定当前步骤，从 0 开始记数。在子 Step 元素中，可以通过 status 属性覆盖状态
        /// </summary>
        [Description("指定当前步骤"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0)]
        public int Current
        {
            get => current;
            set
            {
                if (current == value) return;
                current = value;
                OnRunAnimation();
                Invalidate();
                OnPropertyChanged(nameof(Current));
            }
        }

        TStepState status = TStepState.Process;
        /// <summary>
        /// 指定当前步骤的状态
        /// </summary>
        [Description("指定当前步骤的状态"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TStepState.Process)]
        public TStepState Status
        {
            get => status;
            set
            {
                if (status == value) return;
                status = value;
                Invalidate();
                OnPropertyChanged(nameof(Status));
            }
        }

        bool vertical = false;
        /// <summary>
        /// 垂直方向
        /// </summary>
        [Description("垂直方向"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Vertical
        {
            get => vertical;
            set
            {
                if (vertical == value) return;
                vertical = value;
                ChangeList(true);
                OnPropertyChanged(nameof(Vertical));
            }
        }

        TStepType type = TStepType.Default;
        /// <summary>
        /// 步骤条类型（默认 / 点状）
        /// </summary>
        [Description("步骤条类型"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TStepType.Default)]
        public TStepType Type
        {
            get => type;
            set
            {
                if (type == value) return;
                type = value;
                ChangeList(true);
                if (value == TStepType.Milestone) OnRunAnimation();
                OnPropertyChanged(nameof(Type));
            }
        }

        TStepTitlePlacement titlePlacement = TStepTitlePlacement.Horizontal;
        /// <summary>
        /// 标题放置位置（水平放图标右侧 / 垂直放图标下方），仅默认与点状类型的横向布局生效
        /// </summary>
        [Description("标题放置位置"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TStepTitlePlacement.Horizontal)]
        public TStepTitlePlacement TitlePlacement
        {
            get => titlePlacement;
            set
            {
                if (titlePlacement == value) return;
                titlePlacement = value;
                ChangeList(true);
                OnPropertyChanged(nameof(TitlePlacement));
            }
        }

        float? percent;
        /// <summary>
        /// 当前步骤显示的进度（0-1），仅默认类型生效，当前步骤图标外围显示进度环
        /// </summary>
        [Description("当前步骤显示的进度(0-1)，仅默认类型生效"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public float? Percent
        {
            get => percent;
            set
            {
                if (percent == value) return;
                percent = value;
                Invalidate();
                OnPropertyChanged(nameof(Percent));
            }
        }

        int gap = 8;
        /// <summary>
        /// 间距
        /// </summary>
        [Description("间距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(8)]
        public int Gap
        {
            get => gap;
            set
            {
                if (gap == value) return;
                gap = value;
                ChangeList(true);
                OnPropertyChanged(nameof(Gap));
            }
        }

        int lineWidth = 1;
        /// <summary>
        /// 间距
        /// </summary>
        [Description("线宽度"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(1)]
        public int LineWidth
        {
            get => lineWidth;
            set
            {
                if (lineWidth == value) return;
                lineWidth = value;
                ChangeList(true);
                OnPropertyChanged(nameof(LineWidth));
            }
        }

        #region 里程碑模式

        bool milestoneMode = false;
        /// <summary>
        /// 全新里程碑模式
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Description("全新里程碑模式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false), Obsolete("use Type"), Browsable(false)]
        public bool MilestoneMode
        {
            get => milestoneMode;
            set
            {
                if (milestoneMode == value) return;
                milestoneMode = value;
                if (value) Type = TStepType.Milestone;
            }
        }

        bool animation = true;
        /// <summary>
        /// 里程碑模式下是否动画展示
        /// </summary>
        [Description("里程碑模式下是否动画展示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool MilestoneAnimation
        {
            get => animation;
            set
            {
                if (animation == value) return;
                animation = value;
                OnRunAnimation();
                Invalidate();
                OnPropertyChanged(nameof(MilestoneAnimation));
            }
        }
        TMilestoneType milestoneType = TMilestoneType.Day;
        /// <summary>
        /// 里程碑时间点的显示类型
        /// </summary>
        [Description("里程碑时间点的显示类型"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TMilestoneType.Day)]
        public TMilestoneType MilestoneType
        {
            get => milestoneType;
            set
            {
                if (milestoneType == value) return;
                milestoneType = value;
                Invalidate();
                OnPropertyChanged(nameof(MilestoneType));
            }
        }

        bool milestoneCurrentCompleted = false;
        /// <summary>
        /// 当前里程碑已完成
        /// </summary>
        [Description("当前里程碑已完成"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool MilestoneCurrentCompleted
        {
            get => milestoneCurrentCompleted;
            set
            {
                if (milestoneCurrentCompleted == value) return;
                milestoneCurrentCompleted = value;
                Invalidate();
            }
        }

        string? milestoneTimeFormat;
        /// <summary>
        /// 里程碑时间点显示格式
        /// </summary>
        [Description("里程碑时间点显示格式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? MilestoneTimeFormat
        {
            get => milestoneTimeFormat; set
            {
                if (milestoneTimeFormat == value) return;
                milestoneTimeFormat = value;
                Invalidate();
                OnPropertyChanged(nameof(MilestoneTimeFormat));
            }
        }

        int? milestoneTimelineThickness = 10;
        /// <summary>
        /// 里程碑时间轴的显示厚度
        /// </summary>
        [Description("里程碑时间轴的显示厚度"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(10)]
        public int? MilestoneTimelineThickness
        {
            get => milestoneTimelineThickness;
            set
            {
                if (milestoneTimelineThickness == value) return;
                milestoneTimelineThickness = value;
                ChangeList(true);
                OnPropertyChanged(nameof(MilestoneTimelineThickness));
            }
        }

        #endregion

        StepsItemCollection? items;
        /// <summary>
        /// 集合
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("集合"), Category(nameof(CategoryAttribute.Data))]
        public StepsItemCollection Items
        {
            get
            {
                items ??= new StepsItemCollection(this);
                return items;
            }
            set => items = value.BindData(this);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            ChangeList();
            base.OnFontChanged(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            ChangeList();
            base.OnSizeChanged(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ChangeList();
            this.AddListener();
        }

        public void HandleEvent(EventType id, object? tag)
        {
            switch (id)
            {
                case EventType.LANG:
                    ChangeList();
                    break;
            }
        }

        bool pauseLayout = false;
        [Browsable(false), Description("暂停布局"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool PauseLayout
        {
            get => pauseLayout;
            set
            {
                if (pauseLayout == value) return;
                pauseLayout = value;
                if (!value) ChangeList(true);
                OnPropertyChanged(nameof(PauseLayout));
            }
        }

        bool CanLayout(out bool canPrint)
        {
            if (IsHandleCreated)
            {
                var rect = ClientRectangle;
                if (pauseLayout || rect.Width == 0 || rect.Height == 0)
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

        internal void ChangeList(bool print = false)
        {
            if (CanLayout(out var canPrint))
            {
                var rect = ClientRectangle.DeflateRect(Padding);
                this.GDI(g =>
                {
                    if (type == TStepType.Milestone) LayoutMilestone(g, rect);
                    else if (vertical) LayoutVertical(g, rect);
                    else LayoutHorizontal(g, rect);
                });
            }
            if (print && canPrint) Invalidate();
        }

        #endregion

        #region 布局

        /// <summary>
        /// 垂直方向布局（默认 / 点状）
        /// </summary>
        void LayoutVertical(Canvas g, Rectangle rect)
        {
            int gap = (int)(Gap * Dpi), gap2 = gap * 2, split = (int)(lineWidth * Dpi);
            bool isDot = type == TStepType.Dot;
            var _splits = new List<SplitLine>(items!.Count);
            using (var font_description = Font.GetFont(0.875F))
            {
                int i = 0, ri = 0, count = 0, iod = 0;
                foreach (var it in items)
                {
                    it.PARENT = this;
                    if (it.Visible) count++;
                }
                if (count == 0) return;
                int t_height_one = rect.Height / count;
                foreach (var it in items)
                {
                    if (it.Visible)
                    {
                        MeasureItem(g, it, font_description);
                        int ico_size = IconSizeOf(it, isDot);
                        int height_one = ico_size;

                        if (it.showSub) height_one += it.SubTitleSize.Height;

                        int centery = rect.Y + t_height_one * i + t_height_one / 2;//居中Y
                        it.title_rect = new Rectangle(rect.X + gap + ico_size, centery - height_one / 2, it.TitleSize.Width, height_one);
                        it.ico_rect = new Rectangle(rect.X, it.title_rect.Y + (it.title_rect.Height - ico_size) / 2, ico_size, ico_size);

                        int tmp_max_width = it.title_rect.Width, tmp_max_height = it.ico_rect.Height, tmp_max_wr = it.title_rect.Right;

                        if (it.showSub)
                        {
                            it.subtitle_rect = new Rectangle(it.title_rect.X + it.TitleSize.Width + gap, it.title_rect.Y, it.SubTitleSize.Width, height_one);
                            tmp_max_width = it.subtitle_rect.Width + it.title_rect.Width;
                            tmp_max_wr = it.subtitle_rect.Right;
                        }
                        if (it.showDescription)
                        {
                            it.description_rect = new Rectangle(it.title_rect.X, it.title_rect.Y + (height_one - it.TitleSize.Height) / 2 + it.TitleSize.Height + gap / 2, it.DescriptionSize.Width, it.DescriptionSize.Height);
                            if (it.description_rect.Width > tmp_max_width)
                            {
                                tmp_max_width = it.description_rect.Width;
                                tmp_max_wr = it.description_rect.Right;
                            }
                            tmp_max_height += it.DescriptionSize.Height;
                        }
                        it.rect = new Rectangle(it.ico_rect.X - gap, it.ico_rect.Y - gap, tmp_max_wr - it.ico_rect.X + gap2, tmp_max_height + gap2);

                        if (ri > 0)
                        {
                            var old = items[iod];
                            if (old != null) _splits.Add(new SplitLine(new RectangleF(it.ico_rect.X + (ico_size - split) / 2F, old.ico_rect.Bottom, split, it.ico_rect.Y - old.ico_rect.Bottom), iod));
                        }
                        i++;
                        iod = ri;
                    }
                    ri++;
                }
            }
            foreach (var it in _splits) it.ZoomVertical(gap, gap2);
            splits = _splits.ToArray();
        }

        /// <summary>
        /// 横向布局（默认 / 点状），含标题放置位置
        /// </summary>
        void LayoutHorizontal(Canvas g, Rectangle rect)
        {
            int gap = (int)(Gap * Dpi), gap2 = gap * 2, split = (int)(lineWidth * Dpi);
            bool isDot = type == TStepType.Dot;
            bool labelVertical = isDot || titlePlacement == TStepTitlePlacement.Vertical;
            var _splits = new List<SplitLine>();

            using (var font_description = Font.GetFont(0.875F))
            {
                var entries = new List<StepsItem>();
                foreach (var it in items!)
                {
                    it.PARENT = this;
                    if (it.Visible) entries.Add(it);
                }
                int n = entries.Count;
                if (n == 0)
                {
                    splits = _splits.ToArray();
                    return;
                }

                //测量与自然宽度
                int iconMax = 0, blockMax = 0, titleMaxH = 0, descMaxH = 0;
                bool hasDesc = false;
                var widths = new int[n];
                int natural = 0;
                for (int index = 0; index < n; index++)
                {
                    var en = entries[index];
                    MeasureItem(g, en, font_description);
                    int icon = IconSizeOf(en, isDot);
                    if (icon > iconMax) iconMax = icon;
                    int trow = en.TitleSize.Width + (en.showSub ? gap + en.SubTitleSize.Width : 0);
                    int descW = en.showDescription ? en.DescriptionSize.Width : 0;
                    if (en.TitleSize.Height > titleMaxH) titleMaxH = en.TitleSize.Height;
                    if (en.showDescription)
                    {
                        hasDesc = true;
                        if (en.DescriptionSize.Height + gap / 2 > descMaxH) descMaxH = en.DescriptionSize.Height + gap / 2;
                    }
                    int wE;
                    if (labelVertical)
                    {
                        wE = Math.Max(icon, Math.Max(trow, descW));
                        int blockH = icon + gap + en.TitleSize.Height + (en.showDescription ? gap / 2 + en.DescriptionSize.Height : 0);
                        if (blockH > blockMax) blockMax = blockH;
                    }
                    else
                    {
                        wE = icon + gap2 + Math.Max(trow, descW);
                        en.ReadWidth = wE;
                    }
                    widths[index] = wE;
                    natural += wE;
                }

                int yRow = rect.Y + (rect.Height - (titleMaxH + (hasDesc ? descMaxH : 0))) / 2;//标题水平放置时的行基准
                float blockTop = rect.Y + (rect.Height - blockMax) / 2F;                        //标题垂直放置时的块基准
                float lineY = blockTop + iconMax / 2F;

                int sp = n > 0 ? (rect.Width - natural) / n : 0;
                if (sp < 0) sp = 0;
                float x = rect.X + sp / 2F;
                float? line_from = null;
                int line_from_index = -1;

                for (int index = 0; index < n; index++)
                {
                    var en = entries[index];
                    int idx = ItemIndexOf(en);
                    int icon = IconSizeOf(en, isDot);
                    int wE = widths[index];

                    if (labelVertical)
                    {
                        //标题放图标下方
                        en.ico_rect = new Rectangle((int)(x + (wE - icon) / 2F), (int)(lineY - icon / 2F), icon, icon);
                        int tY = (int)(blockTop + iconMax + gap);
                        int combined = en.TitleSize.Width + (en.showSub ? gap + en.SubTitleSize.Width : 0);
                        int tx = (int)(x + (wE - combined) / 2F);
                        en.title_rect = new Rectangle(tx, tY, en.TitleSize.Width, en.TitleSize.Height);
                        if (en.showSub) en.subtitle_rect = new Rectangle(en.title_rect.Right + gap, tY, en.SubTitleSize.Width, en.TitleSize.Height);
                        if (en.showDescription) en.description_rect = new Rectangle((int)(x + (wE - en.DescriptionSize.Width) / 2F), tY + en.TitleSize.Height + gap / 2, en.DescriptionSize.Width, en.DescriptionSize.Height);
                        en.rect = new Rectangle((int)(x - gap / 2F), (int)blockTop, wE + gap, blockMax + gap);

                        float cy = en.ico_rect.Y + icon / 2F;
                        if (line_from.HasValue) AddSplit(_splits, line_from.Value, en.ico_rect.X, cy, split, line_from_index);
                        line_from = en.ico_rect.Right;
                    }
                    else
                    {
                        //标题放图标右侧
                        en.ico_rect = new Rectangle((int)x, yRow + (en.TitleSize.Height - icon) / 2, icon, icon);
                        en.title_rect = new Rectangle(en.ico_rect.Right + gap2, yRow, en.TitleSize.Width, en.TitleSize.Height);
                        if (en.showSub) en.subtitle_rect = new Rectangle(en.title_rect.Right + gap, yRow, en.SubTitleSize.Width, en.TitleSize.Height);
                        if (en.showDescription) en.description_rect = new Rectangle(en.title_rect.X, en.title_rect.Bottom + gap / 2, en.DescriptionSize.Width, en.DescriptionSize.Height);
                        en.rect = new Rectangle(en.ico_rect.X - gap, en.ico_rect.Y - gap, en.ReadWidth + gap2, icon + (en.showDescription ? en.DescriptionSize.Height : 0) + gap2);

                        float cy = en.ico_rect.Y + icon / 2F;
                        if (line_from.HasValue) AddSplit(_splits, line_from.Value, en.ico_rect.X, cy, split, line_from_index);
                        line_from = en.showSub ? en.subtitle_rect.Right : en.title_rect.Right;
                    }
                    line_from_index = idx;
                    x += wE + sp;
                }
            }
            foreach (var it in _splits) it.ZoomHorizontal(gap, gap2);
            splits = _splits.ToArray();
        }

        /// <summary>
        /// 里程碑模式布局
        /// </summary>
        void LayoutMilestone(Canvas g, Rectangle rect)
        {
            int gap = (int)(Gap * Dpi), gap2 = gap * 2, split = (int)((milestoneTimelineThickness ?? lineWidth) * Dpi), split2 = split * 2;
            var _splits = new List<SplitLine>(items!.Count);
            using (var font_description = Font.GetFont(0.875F))
            {
                int i = 0, ri = 0, count = 0;
                foreach (var it in items)
                {
                    it.PARENT = this;
                    if (it.Visible) count++;
                }
                if (count == 0) return;
                if (vertical)
                {
                    rect.X += split;
                    int t_height_one = rect.Height / count, iod = 0;
                    foreach (var it in items)
                    {
                        if (it.Visible)
                        {
                            MeasureItem(g, it, font_description);
                            int ico_size = split2;
                            if (ico_size > rect.Width) ico_size = rect.Width;
                            int height_one = ico_size;

                            if (it.showSub) height_one += it.SubTitleSize.Height;

                            int centery = rect.Y + t_height_one * i + t_height_one / 2;//居中X
                            it.title_rect = new Rectangle(rect.X + gap + ico_size + split, centery - height_one / 2, it.TitleSize.Width, height_one);

                            it.ico_rect = new Rectangle(rect.X, it.title_rect.Y + (it.title_rect.Height - ico_size) / 2, ico_size, ico_size);

                            int tmp_max_width = it.title_rect.Width, tmp_max_height = it.ico_rect.Height, tmp_max_wr = it.title_rect.Right;

                            if (it.showSub)
                            {
                                it.subtitle_rect = new Rectangle(it.title_rect.X + it.TitleSize.Width + gap, it.title_rect.Y, it.SubTitleSize.Width, height_one);
                                tmp_max_width = it.subtitle_rect.Width + it.title_rect.Width;
                                tmp_max_wr = it.subtitle_rect.Right;
                            }
                            if (it.showDescription)
                            {
                                it.description_rect = new Rectangle(it.title_rect.X, it.title_rect.Y + (height_one - it.TitleSize.Height) / 2 + it.TitleSize.Height + gap / 2, it.DescriptionSize.Width, it.DescriptionSize.Height);
                                if (it.description_rect.Width > tmp_max_width)
                                {
                                    tmp_max_width = it.description_rect.Width;
                                    tmp_max_wr = it.description_rect.Right;
                                }
                                tmp_max_height += it.DescriptionSize.Height;
                            }
                            it.rect = new Rectangle(it.ico_rect.X - gap, it.ico_rect.Y - gap, tmp_max_wr - it.ico_rect.X + gap2, tmp_max_height + gap2);

                            if (ri > 0)
                            {
                                var old = items[iod];
                                if (old != null) _splits.Add(new SplitLine(new RectangleF(it.ico_rect.X + (ico_size - split) / 2F, old.ico_rect.Bottom, split, it.ico_rect.Y - old.ico_rect.Bottom), iod));
                            }
                            i++;
                            iod = ri;
                        }
                        ri++;
                    }
                }
                else
                {
                    //横向
                    int read_width = MeasureItems(g, font_description, gap, true, out var maxHeight);
                    read_width = rect.Height;
                    int sp = (rect.Width - read_width) / count, spline = sp - gap;
                    int has_x = rect.X + gap / 2;
                    count -= 1;
                    float? line_from = null;
                    foreach (var it in items)
                    {
                        if (it.Visible)
                        {
                            int icon_size = it.IconSize ?? split2;
                            if (icon_size > read_width) icon_size = read_width;
                            int y = rect.Y + (rect.Height - maxHeight) / 2;
                            it.ico_rect = new Rectangle(has_x + 16, y + (it.TitleSize.Height - icon_size) / 2, icon_size, icon_size);
                            it.title_rect = new Rectangle(it.ico_rect.Right + gap2, y - it.TitleSize.Height, it.TitleSize.Width, it.TitleSize.Height);

                            int tmp_max_height = it.ico_rect.Height;
                            if (it.showSub) it.subtitle_rect = new Rectangle(it.title_rect.X + it.TitleSize.Width + gap, it.title_rect.Y, it.SubTitleSize.Width, it.title_rect.Height);

                            if (it.showDescription)
                            {
                                it.description_rect = new Rectangle(it.title_rect.X, y + split + gap, it.DescriptionSize.Width, it.DescriptionSize.Height);
                                tmp_max_height += it.DescriptionSize.Height;
                            }

                            it.rect = new Rectangle(it.ico_rect.X - gap, it.ico_rect.Y - gap, it.ReadWidth + gap2, tmp_max_height + gap2);
                            if (line_from.HasValue) _splits.Add(new SplitLine(new RectangleF(line_from.Value, it.ico_rect.Y + (it.ico_rect.Height - split) / 2F, it.ico_rect.Right - line_from.Value, split), i));
                            line_from = it.ico_rect.Right;
                            has_x += it.ReadWidth + sp;
                            i++;
                        }
                        ri++;
                    }
                }
            }
            splits = _splits.ToArray();
        }

        #region 布局辅助

        /// <summary>
        /// 条目在集合中的序号
        /// </summary>
        int ItemIndexOf(StepsItem it)
        {
            if (items == null) return 0;
            int i = 0;
            foreach (var tmp in items)
            {
                if (tmp == it) return i;
                i++;
            }
            return 0;
        }

        int IconSizeOf(StepsItem it, bool isDot) => it.IconSize ?? (isDot ? DotSizeOf(it) : (int)(it.TitleSize.Height * 1.6F));

        int DotSizeOf(StepsItem it) => Math.Max((int)(it.TitleSize.Height * 0.45F), (int)(10 * Dpi));

        void MeasureItem(Canvas g, StepsItem it, Font font_description)
        {
            it.TitleSize = g.MeasureText(it.GetTitle ?? "T", Font);
            if (it.showSub) it.SubTitleSize = g.MeasureText(it.SubTitle, Font);
            if (it.showDescription) it.DescriptionSize = g.MeasureText(it.Description, font_description);
        }

        int MeasureItems(Canvas g, Font font_description, int gap, bool isMilestone, out int height)
        {
            int w = 0, temp_t = 0, temp = 0;
            foreach (var it in items!)
            {
                if (it.Visible)
                {
                    MeasureItem(g, it, font_description);
                    int icon_size = it.IconSize ?? (int)(it.TitleSize.Height * 1.6F);
                    int width_top = it.TitleSize.Width + (it.showSub ? it.SubTitleSize.Width : 0), width_buttom = (it.showDescription ? it.DescriptionSize.Width : 0);
                    it.ReadWidth = icon_size + gap + (isMilestone ? 0 : width_top > width_buttom ? width_top : width_buttom);
                    w += it.ReadWidth;
                    if (temp_t == 0) temp_t = it.TitleSize.Height;
                    if (temp == 0 && it.showDescription) temp = it.DescriptionSize.Height + gap / 2;
                }
            }
            height = temp_t + temp;
            return w;
        }

        static void AddSplit(List<SplitLine> list, float x1, float x2, float cy, float split, int index)
        {
            if (x2 - x1 <= 1) return;
            list.Add(new SplitLine(new RectangleF(x1, cy - split / 2F, x2 - x1, split), index));
        }

        SplitLine[] splits = new SplitLine[0];

        #endregion

        #endregion

        #region 渲染

        readonly FormatFlags stringLeft = FormatFlags.Left | FormatFlags.VerticalCenter,
            stringCenter = FormatFlags.Center | FormatFlags.NoWrap;

        protected override void OnDraw(DrawEventArgs e)
        {
            if (items == null || items.Count == 0)
            {
                base.OnDraw(e);
                return;
            }
            switch (type)
            {
                case TStepType.Dot:
                    PaintSplits(e.Canvas);
                    PaintDotMode(e.Canvas);
                    break;
                case TStepType.Milestone:
                    PaintMilestone(e.Canvas);
                    break;
                default:
                    PaintSplits(e.Canvas);
                    PaintDefaultMode(e.Canvas);
                    break;
            }
            base.OnDraw(e);
        }

        void PaintTexts(Canvas g, StepsItem it, int i, Font font_description, SolidBrush Fore, SolidBrush Fore2, SolidBrush Error, out Color c_icon)
        {
            Brush b_title, b_sub, b_desc;
            if (i < current)
            {
                //已完成
                b_title = Fore;
                b_sub = Fore2;
                b_desc = Fore2;
                c_icon = Colour.Primary.Get(ColorScheme, nameof(Steps), Name);
            }
            else if (i > current)
            {
                //未开始
                b_title = Fore2;
                b_sub = Fore2;
                b_desc = Fore2;
                c_icon = Fore2.Color;
            }
            else
            {
                //当前步骤
                b_sub = Fore2;
                switch (status)
                {
                    case TStepState.Finish:
                        b_title = Fore;
                        b_desc = Fore2;
                        c_icon = Colour.Primary.Get(ColorScheme, nameof(Steps), Name);
                        break;
                    case TStepState.Wait:
                        b_title = Fore2;
                        b_desc = Fore2;
                        c_icon = Fore2.Color;
                        break;
                    case TStepState.Error:
                        b_title = Error;
                        b_desc = Error;
                        c_icon = Error.Color;
                        break;
                    case TStepState.Process:
                    default:
                        b_title = Fore;
                        b_desc = Fore;
                        c_icon = Colour.Primary.Get(ColorScheme, nameof(Steps), Name);
                        break;
                }
            }

            g.DrawText(it.GetTitle, Font, b_title, it.title_rect, stringLeft);
            if (it.showSub) g.DrawText(it.SubTitle, Font, b_sub, it.subtitle_rect, stringLeft);
            if (it.showDescription) g.DrawText(it.Description, font_description, b_desc, it.description_rect, stringLeft);
        }

        /// <summary>
        /// 绘制连线
        /// </summary>
        void PaintSplits(Canvas g)
        {
            using (var Split = new SolidBrush(Colour.Split.Get(ColorScheme, nameof(Steps), Name)))
            {
                foreach (var sp in splits)
                {
                    if (sp.Index < current)
                    {
                        switch (status)
                        {
                            case TStepState.Error:
                                g.Fill(Colour.Error.Get(ColorScheme, nameof(Steps), Name), sp.Rect);
                                break;
                            default:
                                g.Fill(Colour.Primary.Get(ColorScheme, nameof(Steps), Name), sp.Rect);
                                break;
                        }
                    }
                    else g.Fill(Split, sp.Rect);
                }
            }
        }

        /// <summary>
        /// 绘制自定义图标，返回是否无自定义图标
        /// </summary>
        bool PaintIcon(Canvas g, StepsItem it, Color fore)
        {
            int count = 0;
            Rectangle rect = it.ico_rect;
            if (it.Icon != null) { g.Image(it.Icon, rect); count++; }
            if (it.IconSvg != null && g.Svg(it.IconSvg, rect, fore)) count++;
            return count == 0;
        }

        bool PaintIcon(Canvas g, StepsItem it, Color fore, bool current)
        {
            int count = 0;
            Rectangle rect = it.ico_rect;
            if (current)
            {
                int max = (int)(rect.Width * (AnimationLoadingValue > 0.15f ? 0.15f : AnimationLoadingValue));
                rect.Inflate(max, max);
            }
            if (it.Icon != null) { g.Image(it.Icon, rect); count++; }
            if (it.IconSvg != null && g.Svg(it.IconSvg, rect, fore)) count++;
            return count == 0;
        }

        /// <summary>
        /// 默认类型：数字圆图标
        /// </summary>
        void PaintNumberIcon(Canvas g, StepsItem it, int i, SolidBrush Fore3, SolidBrush PrimaryFore, SolidBrush Bg2)
        {
            if (i == current)
            {
                switch (status)
                {
                    case TStepState.Finish:
                        g.PaintIconCore(it.ico_rect, SvgDb.IcoSuccess, Colour.Primary.Get(ColorScheme, nameof(Steps), Name), Colour.PrimaryBg.Get(ColorScheme, nameof(Steps), Name));
                        break;
                    case TStepState.Wait:
                        g.FillEllipse(Bg2, it.ico_rect);
                        g.DrawText((i + 1).ToString(), Font, Fore3, it.ico_rect, stringCenter);
                        break;
                    case TStepState.Error:
                        g.PaintIconCore(it.ico_rect, SvgDb.IcoError, Colour.ErrorColor.Get(ColorScheme, nameof(Steps), Name), Colour.Error.Get(ColorScheme, nameof(Steps), Name));
                        break;
                    case TStepState.Process:
                    default:
                        g.FillEllipse(Colour.Primary.Get(ColorScheme, nameof(Steps), Name), it.ico_rect);
                        g.DrawText((i + 1).ToString(), Font, PrimaryFore, it.ico_rect, stringCenter);
                        break;
                }
            }
            else if (i < current) g.PaintIconCore(it.ico_rect, SvgDb.IcoSuccess, Colour.Primary.Get(ColorScheme, nameof(Steps), Name), Colour.PrimaryBg.Get(ColorScheme, nameof(Steps), Name));
            else
            {
                g.FillEllipse(Bg2, it.ico_rect);
                g.DrawText((i + 1).ToString(), Font, Fore3, it.ico_rect, stringCenter);
            }
        }

        /// <summary>
        /// 进度环（默认类型、当前步骤、进行中）
        /// </summary>
        void PaintPercent(Canvas g, StepsItem it, int i)
        {
            if (i == current && percent.HasValue)
            {
                int pad = (int)(it.ico_rect.Height * 0.1f), pad2 = pad * 2;
                var rect = new Rectangle(it.ico_rect.X - pad, it.ico_rect.Y - pad, it.ico_rect.Width + pad2, it.ico_rect.Height + pad2);
                using (var penbg = new Pen(Colour.Split.Get(ColorScheme, nameof(Steps), Name), pad))
                using (var pen = new Pen(Colour.Primary.Get(ColorScheme, nameof(Steps), Name), (int)(it.TitleSize.Height * 0.1f)))
                {
                    g.DrawEllipse(penbg, rect);
                    g.DrawArc(pen, rect, -90, 360 * percent.Value);
                }
            }
        }

        /// <summary>
        /// 默认步骤条渲染
        /// </summary>
        void PaintDefaultMode(Canvas g)
        {
            int i = 0;
            using (var Fore = new SolidBrush(fore ?? Colour.Text.Get(ColorScheme, nameof(Steps), Name)))
            using (var Fore2 = new SolidBrush(Colour.TextTertiary.Get(ColorScheme, nameof(Steps), Name)))
            using (var Fore3 = new SolidBrush(Colour.TextSecondary.Get(ColorScheme, nameof(Steps), Name)))
            using (var Bg2 = new SolidBrush(Colour.FillSecondary.Get(ColorScheme, nameof(Steps), Name)))
            using (var PrimaryFore = new SolidBrush(Colour.PrimaryColor.Get(ColorScheme, nameof(Steps), Name)))
            using (var Error = new SolidBrush(Colour.Error.Get(ColorScheme, nameof(Steps), Name)))
            using (var font_description = Font.GetFont(0.875F))
            {
                foreach (var it in items!)
                {
                    if (it.Visible)
                    {
                        PaintTexts(g, it, i, font_description, Fore, Fore2, Error, out var c_icon);
                        if (PaintIcon(g, it, c_icon)) PaintNumberIcon(g, it, i, Fore3, PrimaryFore, Bg2);
                        PaintPercent(g, it, i);
                    }
                    i++;
                }
            }
        }

        /// <summary>
        /// 点状步骤条渲染
        /// </summary>
        void PaintDotMode(Canvas g)
        {
            int i = 0;
            using (var Fore = new SolidBrush(fore ?? Colour.Text.Get(ColorScheme, nameof(Steps), Name)))
            using (var Fore2 = new SolidBrush(Colour.TextTertiary.Get(ColorScheme, nameof(Steps), Name)))
            using (var Error = new SolidBrush(Colour.Error.Get(ColorScheme, nameof(Steps), Name)))
            using (var font_description = Font.GetFont(0.875F))
            {
                foreach (var it in items!)
                {
                    if (it.Visible)
                    {
                        PaintTexts(g, it, i, font_description, Fore, Fore2, Error, out var c_icon);

                        //圆点
                        using (var brush_hollow = new SolidBrush(BackColor != Color.Transparent ? BackColor : Colour.BgBase.Get(ColorScheme, nameof(Steps), Name)))
                        {
                            bool hollow = i > current || (i == current && status == TStepState.Wait);
                            if (hollow)
                            {
                                var border = i == current ? c_icon : Colour.Split.Get(ColorScheme, nameof(Steps), Name);
                                using (var pen = new Pen(border, it.TitleSize.Height * 0.136F))
                                {
                                    g.DrawEllipse(pen, it.ico_rect);
                                }
                            }
                            else
                            {
                                var color = i == current && status == TStepState.Error ? Colour.Error.Get(ColorScheme, nameof(Steps), Name) : c_icon;
                                using (var brush = new SolidBrush(color))
                                {
                                    if (i == current && status == TStepState.Process)
                                    {
                                        //当前进行中的点略大
                                        var rect = it.ico_rect;
                                        rect.Inflate((int)(rect.Width * 0.12F), (int)(rect.Width * 0.12F));
                                        g.FillEllipse(brush, rect);
                                    }
                                    else g.FillEllipse(brush, it.ico_rect);
                                }
                            }
                        }
                        PaintIcon(g, it, c_icon);
                    }
                    i++;
                }
            }
        }

        /// <summary>
        /// 里程碑模式渲染
        /// </summary>
        void PaintMilestone(Canvas g)
        {
            using (var Fore = new SolidBrush(fore ?? Colour.Text.Get(ColorScheme, nameof(Steps), Name)))
            using (var Fore2 = new SolidBrush(Colour.TextTertiary.Get(ColorScheme, nameof(Steps), Name)))
            using (var Fore3 = new SolidBrush(Colour.TextSecondary.Get(ColorScheme, nameof(Steps), Name)))
            using (var Bg2 = new SolidBrush(Colour.FillSecondary.Get(ColorScheme, nameof(Steps), Name)))
            using (var PrimaryFore = new SolidBrush(Colour.PrimaryColor.Get(ColorScheme, nameof(Steps), Name)))
            using (var Primary = new SolidBrush(Colour.Primary.Get(ColorScheme, nameof(Steps), Name)))
            using (var Error = new SolidBrush(Colour.Error.Get(ColorScheme, nameof(Steps), Name)))
            using (var font_description = Font.GetFont(0.875F))
            {
                #region 线

                for (int sp = 0; sp < splits.Length; sp++)
                {
                    var rect = splits[sp].Rect;
                    if (sp < current) g.Fill(Primary, rect);
                    else g.Fill(Colour.Split.Get(ColorScheme, nameof(Steps), Name), rect);

                    if (milestoneCurrentCompleted ? sp == current : sp == current - 1 && current > 0)
                    {
                        var color_textbase = Colour.TextBase.Get(ColorScheme, nameof(Steps), Name);
                        var alpha = 100 * (1F - AnimationLoadingValue);
                        using (var brush_prog = new SolidBrush(Helper.ToColor(alpha, color_textbase)))
                        {
                            if (vertical) g.Fill(brush_prog, new RectangleF(rect.X, rect.Y, rect.Width, rect.Height * AnimationLoadingValue));
                            else g.Fill(brush_prog, new RectangleF(rect.X, rect.Y, rect.Width * AnimationLoadingValue, rect.Height));
                        }
                    }
                }

                #endregion

                int i = 0;
                foreach (var it in items!)
                {
                    if (it.Visible)
                    {
                        bool isCurrent = i == current;
                        if (isCurrent)
                        {
                            switch (status)
                            {
                                case TStepState.Finish:
                                    g.DrawText(it.GetTitle, Font, Fore, it.title_rect, stringLeft);
                                    g.DrawText(it.SubTitle, Font, Fore2, it.subtitle_rect, stringLeft);
                                    g.DrawText(it.Description, font_description, Fore2, it.description_rect, stringLeft);
                                    break;
                                case TStepState.Wait:
                                    g.DrawText(it.GetTitle, Font, Fore2, it.title_rect, stringLeft);
                                    g.DrawText(it.SubTitle, Font, Fore2, it.subtitle_rect, stringLeft);
                                    g.DrawText(it.Description, font_description, Fore2, it.description_rect, stringLeft);
                                    break;
                                case TStepState.Error:
                                    g.DrawText(it.GetTitle, Font, Error, it.title_rect, stringLeft);
                                    g.DrawText(it.SubTitle, Font, Fore2, it.subtitle_rect, stringLeft);
                                    g.DrawText(it.Description, font_description, Error, it.description_rect, stringLeft);
                                    break;
                                case TStepState.Process:
                                default:
                                    g.DrawText(it.GetTitle, Font, Fore, it.title_rect, stringLeft);
                                    g.DrawText(it.SubTitle, Font, Fore2, it.subtitle_rect, stringLeft);
                                    g.DrawText(it.Description, font_description, Fore, it.description_rect, stringLeft);
                                    break;
                            }
                        }
                        else if (i < current)
                        {
                            //过
                            g.DrawText(it.GetTitle, Font, Primary, it.title_rect, stringLeft);
                            g.DrawText(it.SubTitle, Font, Fore2, it.subtitle_rect, stringLeft);
                            g.DrawText(it.Description, font_description, Fore, it.description_rect, stringLeft);
                        }
                        else
                        {
                            //未
                            g.DrawText(it.GetTitle, Font, Fore2, it.title_rect, stringLeft);
                            g.DrawText(it.SubTitle, Font, Fore2, it.subtitle_rect, stringLeft);
                            g.DrawText(it.Description, font_description, Fore2, it.description_rect, stringLeft);
                        }

                        #region 里程碑圆点

                        Rectangle rect = it.ico_rect;
                        int space = isCurrent ? (int)((milestoneTimelineThickness ?? lineWidth) * Dpi) : (int)((milestoneTimelineThickness ?? lineWidth) * Dpi / 1.35f);
                        rect.Inflate(space, space);

                        using (var brush_dotback = new SolidBrush(BackColor != Color.Transparent ? BackColor : Colour.BgBase.Get(ColorScheme, nameof(Steps), Name)))
                        {
                            g.FillEllipse(brush_dotback, rect);
                        }

                        rect = it.ico_rect;
                        space = isCurrent ? (int)((milestoneTimelineThickness ?? lineWidth) * Dpi / 1.5f) : (int)((milestoneTimelineThickness ?? lineWidth) * Dpi / 2f);

                        rect.Inflate(space, space);
                        var tmp_primary = it.BackColor ?? Colour.Primary.Get(ColorScheme, nameof(Steps), Name);
                        using (var brush_tmp = new SolidBrush(i > current ? Colour.PrimaryBg.Get(ColorScheme, nameof(Steps), Name) : tmp_primary))
                        {
                            g.FillEllipse(brush_tmp, rect);
                        }
                        float sizeF = 8F * Dpi;
                        rect.Inflate((int)sizeF, (int)sizeF);
                        if (isCurrent)
                        {
                            float max = rect.Width * AnimationLoadingValue, alpha = 255 * (1F - AnimationLoadingValue);
                            g.DrawEllipse(Helper.ToColor(alpha, i > current ? Colour.PrimaryBg.Get(ColorScheme, nameof(Steps), Name) : tmp_primary), sizeF, new RectangleF(rect.X + (rect.Width - max) / 2F, rect.Y + (rect.Height - max) / 2F, max, max));
                        }

                        #endregion

                        if (PaintIcon(g, it, it.ForeColor ?? Color.White, isCurrent)) PaintNumberIcon(g, it, i, Fore3, PrimaryFore, Bg2);
                    }
                    i++;
                }
            }
        }

        #endregion

        #region 事件

        /// <summary>
        /// 点击项时发生
        /// </summary>
        [Description("点击项时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event StepsItemEventHandler? ItemClick;

        protected virtual void OnItemClick(StepsItem item, MouseEventArgs e) => ItemClick?.Invoke(this, new StepsItemEventArgs(item, e));

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (items == null || items.Count == 0) return;
            foreach (var it in items)
            {
                if (it.Visible && it.rect.Contains(e.X, e.Y))
                {
                    OnItemClick(it, e);
                    return;
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (items == null || items.Count == 0 || ItemClick == null) return;
            foreach (var it in items)
            {
                if (it.Visible && it.rect.Contains(e.X, e.Y))
                {
                    SetCursor(true);
                    return;
                }
            }
            SetCursor(false);
        }

        #endregion

        #region 动画

        protected void OnRunAnimation()
        {
            ThreadLoading?.Dispose();
            ThreadLoading = null;
            if (type == TStepType.Milestone && animation)
            {
                ThreadLoading = new AnimationTask(new AnimationLoopConfig(this, () =>
                {
                    AnimationLoadingValue = AnimationLoadingValue.Calculate(0.01F);
                    if (AnimationLoadingValue > 1)
                    {
                        AnimationLoadingValue = 0;
                        Invalidate();
                        Thread.Sleep(1000);
                    }
                    Invalidate();
                    return true;
                }, 10).SetEnd(Invalidate).SetPriority());
            }
        }

        protected override void Dispose(bool disposing)
        {
            ThreadLoading?.Dispose();
            base.Dispose(disposing);
        }
        AnimationTask? ThreadLoading;
        float AnimationLoadingValue = 0F;

        #endregion
    }

    /// <summary>
    /// 连线
    /// </summary>
    internal class SplitLine
    {
        public SplitLine(RectangleF rect, int index)
        {
            Rect = rect;
            Index = index;
        }

        public RectangleF Rect;
        /// <summary>线段前一个步骤的序号</summary>
        public int Index { get; set; }


        public void ZoomHorizontal(int gap, int gap2)
        {
            Rect.X += gap;
            Rect.Width -= gap2;
        }

        public void ZoomVertical(int gap, int gap2)
        {
            Rect.Y += gap;
            Rect.Height -= gap2;
        }
    }

    public class StepsItemCollection : iCollection<StepsItem>
    {
        public StepsItemCollection(Steps it)
        {
            BindData(it);
        }

        internal StepsItemCollection BindData(Steps it)
        {
            action = render =>
            {
                if (render) it.ChangeList(true);
                else it.Invalidate();
            };
            return this;
        }
    }

    public class StepsItem
    {
        public StepsItem() { }
        public StepsItem(string title)
        {
            Title = title;
        }
        public StepsItem(string title, string subTitle)
        {
            Title = title;
            SubTitle = subTitle;
        }
        public StepsItem(string title, string subTitle, string description)
        {
            Title = title;
            SubTitle = subTitle;
            Description = description;
        }
        /// <summary>
        /// ID
        /// </summary>
        [Description("ID"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? ID { get; set; }

        Image? icon;
        /// <summary>
        /// 图标，可选
        /// </summary>
        [Description("图标，可选"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? Icon
        {
            get => icon;
            set
            {
                if (icon == value) return;
                icon = value;
                PARENT?.Invalidate();
            }
        }

        string? iconSvg;
        /// <summary>
        /// 图标SVG，可选
        /// </summary>
        [Description("图标SVG，可选"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? IconSvg
        {
            get => iconSvg;
            set
            {
                if (iconSvg == value) return;
                iconSvg = value;
                PARENT?.Invalidate();
            }
        }

        int? iconsize;
        /// <summary>
        /// 图标的大小，可选
        /// </summary>
        [Description("图标的大小，可选"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? IconSize
        {
            get => iconsize;
            set
            {
                if (iconsize == value) return;
                iconsize = value;
                Invalidate();
            }
        }

        internal int ReadWidth { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [Description("名称"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? Name { get; set; }

        string title = string.Empty;
        /// <summary>
        /// 标题
        /// </summary>
        [Description("标题"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue("")]
        public string Title
        {
            get => Localization.GetLangIN(LocalizationTitle, title, new string?[] { "{id}", ID });
            set
            {
                if (title == value) return;
                title = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 里程碑模式下的标题
        /// </summary>
        public string GetTitle
        {
            get
            {
                string tmp = Localization.GetLangIN(LocalizationTitle, title, new string?[] { "{id}", ID });
                if (PARENT != null && PARENT.Type == TStepType.Milestone && MilestoneTimePoint != null)
                {
                    switch (PARENT.MilestoneType)
                    {
                        case TMilestoneType.Time:
                            tmp = MilestoneTimePoint?.ToString(string.IsNullOrEmpty(PARENT.MilestoneTimeFormat) ? "HH:mm:ss" : PARENT.MilestoneTimeFormat) + " " + tmp;
                            break;
                        case TMilestoneType.Full:
                            tmp = MilestoneTimePoint?.ToString(string.IsNullOrEmpty(PARENT.MilestoneTimeFormat) ? "yy MMM dd HH:mm:ss" : PARENT.MilestoneTimeFormat) + " " + tmp;
                            break;
                        default:
                            tmp = MilestoneTimePoint?.ToString(string.IsNullOrEmpty(PARENT.MilestoneTimeFormat) ? "yy MMM dd" : PARENT.MilestoneTimeFormat) + " " + tmp;
                            break;
                    }
                }
                return tmp;
            }
        }

        [Description("标题"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationTitle { get; set; }

        internal Size TitleSize { get; set; }

        string? subTitle;
        internal bool showSub = false;
        /// <summary>
        /// 子标题
        /// </summary>
        [Description("子标题"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? SubTitle
        {
            get => Localization.GetLangI(LocalizationSubTitle, subTitle, new string?[] { "{id}", ID });
            set
            {
                if (string.IsNullOrEmpty(value)) value = null;
                if (subTitle == value) return;
                subTitle = value;
                showSub = subTitle != null;
                Invalidate();
            }
        }

        [Description("子标题"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationSubTitle { get; set; }
        internal Size SubTitleSize { get; set; }

        string? description;
        internal bool showDescription = false;
        /// <summary>
        /// 详情描述，可选
        /// </summary>
        [Description("详情描述，可选"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? Description
        {
            get => Localization.GetLangI(LocalizationDescription, description, new string?[] { "{id}", ID });
            set
            {
                if (string.IsNullOrEmpty(value)) value = null;
                if (description == value) return;
                description = value;
                showDescription = description != null;
                Invalidate();
            }
        }

        [Description("详情描述"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationDescription { get; set; }

        internal Size DescriptionSize { get; set; }

        bool disabled = false;
        /// <summary>
        /// 禁用点击
        /// </summary>
        [Description("禁用点击"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool Disabled
        {
            get => disabled;
            set
            {
                if (disabled == value) return;
                disabled = value;
                Invalidate();
            }
        }

        DateTime? milestoneTime;
        /// <summary>
        /// 里程碑的时间点
        /// </summary>
        [Description("里程碑时间点"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public DateTime? MilestoneTimePoint
        {
            get => milestoneTime;
            set
            {
                if (milestoneTime == value) return;
                milestoneTime = value;

                Invalidate();
            }
        }

        bool visible = true;
        /// <summary>
        /// 是否显示
        /// </summary>
        [Description("是否显示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool Visible
        {
            get => visible;
            set
            {
                if (visible == value) return;
                visible = value;
                Invalidate();
            }
        }

        Color? back;
        /// <summary>
        /// 背景色
        /// </summary>
        [Description("背景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? BackColor
        {
            get => back;
            set
            {
                if (back == value) return;
                back = value;
                Invalidate();
            }
        }

        Color? fore;
        /// <summary>
        /// 前景色
        /// </summary>
        [Description("前景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? ForeColor
        {
            get => fore;
            set
            {
                if (fore == value) return;
                fore = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 用户定义数据
        /// </summary>
        [Description("用户定义数据"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? Tag { get; set; }

        #region 内部

        internal Steps? PARENT { get; set; }

        internal Rectangle rect { get; set; }
        internal Rectangle title_rect { get; set; }
        internal Rectangle subtitle_rect { get; set; }
        internal Rectangle description_rect { get; set; }
        internal Rectangle ico_rect { get; set; }

        void Invalidate() => PARENT?.ChangeList(true);

        #endregion

        #region 设置

        #region 图标

        public StepsItem SetIcon(Image? value)
        {
            icon = value;
            return this;
        }

        public StepsItem SetIcon(string? svg)
        {
            iconSvg = svg;
            return this;
        }

        public StepsItem SetIcon(Image? value, string? svg)
        {
            icon = value;
            iconSvg = svg;
            return this;
        }

        #endregion

        public StepsItem SetID(string? value)
        {
            ID = value;
            return this;
        }

        public StepsItem SetName(string? value)
        {
            Name = value;
            return this;
        }

        public StepsItem SetTitle(string value, string? localization = null)
        {
            title = value;
            LocalizationTitle = localization;
            return this;
        }

        public StepsItem SetSubTitle(string? value, string? localization = null)
        {
            subTitle = value;
            LocalizationSubTitle = localization;
            return this;
        }

        public StepsItem SetDescription(string? value, string? localization = null)
        {
            description = value;
            LocalizationDescription = localization;
            showDescription = description != null;
            return this;
        }

        public StepsItem SetDisabled(bool value = true)
        {
            disabled = value;
            return this;
        }

        public StepsItem SetVisible(bool value = false)
        {
            visible = value;
            return this;
        }

        public StepsItem SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #endregion

        public override string ToString() => Title + " " + SubTitle;
    }
}