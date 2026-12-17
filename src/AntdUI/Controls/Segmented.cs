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
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Segmented 分段控制器
    /// </summary>
    /// <remarks>分段控制器。</remarks>
    [Description("Segmented 分段控制器")]
    [ToolboxItem(true)]
    [DefaultProperty("Items")]
    [DefaultEvent("SelectIndexChanged")]
    public class Segmented : IControl, IEventListener
    {
        public Segmented()
        {
            base.BackColor = Color.Transparent;
        }

        #region 属性

        /// <summary>
        /// 原装背景颜色
        /// </summary>
        [Description("原装背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Color), "Transparent")]
        public Color OriginalBackColor
        {
            get => base.BackColor;
            set => base.BackColor = value;
        }

        #region 线条

        TAlignMini barPosition = TAlignMini.None;
        /// <summary>
        /// 线条位置
        /// </summary>
        [Description("线条位置"), Category("条"), DefaultValue(TAlignMini.None)]
        public TAlignMini BarPosition
        {
            get => barPosition;
            set
            {
                if (barPosition == value) return;
                barPosition = value;
                showBar = barBg || barPosition != TAlignMini.None;
                Invalidate();
                OnPropertyChanged(nameof(BarPosition));
            }
        }

        bool barBg = false, showBar = false;
        /// <summary>
        /// 显示条背景
        /// </summary>
        [Description("显示条背景"), Category("条"), DefaultValue(false)]
        public bool BarBg
        {
            get => barBg;
            set
            {
                if (barBg == value) return;
                barBg = value;
                showBar = barBg || barPosition != TAlignMini.None;
                Invalidate();
            }
        }

        Color? barColor;
        /// <summary>
        /// 条背景色
        /// </summary>
        [Description("条背景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BarColor
        {
            get => barColor;
            set
            {
                if (barColor == value) return;
                barColor = value;
                Invalidate();
                OnPropertyChanged(nameof(BarColor));
            }
        }

        float barsize = 3F;
        /// <summary>
        /// 条大小
        /// </summary>
        [Description("条大小"), Category("条"), DefaultValue(3F)]
        public float BarSize
        {
            get => barsize;
            set
            {
                if (barsize == value) return;
                barsize = value;
                if (showBar) Invalidate();
                OnPropertyChanged(nameof(BarSize));
            }
        }

        int barpadding = 0;
        /// <summary>
        /// 条边距
        /// </summary>
        [Description("条边距"), Category("条"), DefaultValue(0)]
        public int BarPadding
        {
            get => barpadding;
            set
            {
                if (barpadding == value) return;
                barpadding = value;
                if (showBar) Invalidate();
                OnPropertyChanged(nameof(BarPadding));
            }
        }

        /// <summary>
        /// 条圆角
        /// </summary>
        [Description("条圆角"), Category("条"), DefaultValue(0)]
        public int BarRadius { get; set; }

        #endregion

        bool vertical = false;
        /// <summary>
        /// 是否竖向
        /// </summary>
        [Description("是否竖向"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Vertical
        {
            get => vertical;
            set
            {
                if (vertical == value) return;
                vertical = value;
                ChangeItems(true);
                OnPropertyChanged(nameof(Vertical));
            }
        }

        bool full = false;
        /// <summary>
        /// 是否铺满
        /// </summary>
        [Description("是否铺满"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Full
        {
            get => full;
            set
            {
                if (full == value) return;
                full = value;
                ChangeItems(true);
                OnPropertyChanged(nameof(Full));
            }
        }

        int radius = 6;
        /// <summary>
        /// 圆角
        /// </summary>
        [Description("圆角"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(6)]
        public int Radius
        {
            get => radius;
            set
            {
                if (radius == value) return;
                radius = value;
                Invalidate();
                OnPropertyChanged(nameof(Radius));
            }
        }

        float? iconratio;
        /// <summary>
        /// 图标比例
        /// </summary>
        [Description("图标比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public float? IconRatio
        {
            get => iconratio;
            set
            {
                if (iconratio == value) return;
                iconratio = value;
                ChangeItems(true);
                OnPropertyChanged(nameof(IconRatio));
            }
        }

        float icongap = .2F;
        /// <summary>
        /// 图标与文字间距比例
        /// </summary>
        [Description("图标与文字间距比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(.2F)]
        public float IconGap
        {
            get => icongap;
            set
            {
                if (icongap == value) return;
                icongap = value;
                ChangeItems(true);
                OnPropertyChanged(nameof(IconGap));
            }
        }

        bool round = false;
        /// <summary>
        /// 圆角样式
        /// </summary>
        [Description("圆角样式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Round
        {
            get => round;
            set
            {
                if (round == value) return;
                round = value;
                Invalidate();
                OnPropertyChanged(nameof(Round));
            }
        }

        TAlignMini iconalign = TAlignMini.Top;
        [Description("图标对齐方向"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TAlignMini.Top)]
        public TAlignMini IconAlign
        {
            get => iconalign;
            set
            {
                if (iconalign == value) return;
                iconalign = value;
                ChangeItems(true);
                OnPropertyChanged(nameof(IconAlign));
            }
        }

        int igap = 0;
        [Description("间距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0)]
        public int Gap
        {
            get => igap;
            set
            {
                if (igap == value) return;
                igap = value;
                ChangeItems(true);
                OnPropertyChanged(nameof(Gap));
            }
        }

        float itemGap = 0.6F;
        [Description("项间距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0.6F)]
        public float ItemGap
        {
            get => itemGap;
            set
            {
                if (itemGap == value) return;
                itemGap = value;
                ChangeItems(true);
                OnPropertyChanged(nameof(ItemGap));
            }
        }

        Color? back;
        /// <summary>
        /// 背景颜色
        /// </summary>
        [Description("背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public new Color? BackColor
        {
            get => back;
            set
            {
                if (back == value) return;
                back = value;
                Invalidate();
                OnPropertyChanged(nameof(BackColor));
            }
        }

        /// <summary>
        /// 悬停背景颜色
        /// </summary>
        [Description("悬停背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BackHover { get; set; }

        Color? backactive;
        /// <summary>
        /// 激活背景颜色
        /// </summary>
        [Description("激活背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BackActive
        {
            get => backactive;
            set
            {
                if (backactive == value) return;
                backactive = value;
                Invalidate();
                OnPropertyChanged(nameof(BackActive));
            }
        }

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

        /// <summary>
        /// 悬停文字颜色
        /// </summary>
        [Description("悬停文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ForeHover { get; set; }

        Color? foreactive;
        /// <summary>
        /// 激活文字颜色
        /// </summary>
        [Description("激活文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ForeActive
        {
            get => foreactive;
            set
            {
                if (foreactive == value) return;
                foreactive = value;
                Invalidate();
                OnPropertyChanged(nameof(ForeActive));
            }
        }
        TAlignFlow textAlign = TAlignFlow.Center;
        /// <summary>
        /// 文本水平对齐
        /// </summary>
        [Description("文本水平对齐"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TAlignFlow.Center)]
        public TAlignFlow TextAlign
        {
            get => textAlign;
            set
            {
                if (textAlign == value) return;
                textAlign = value;
                Invalidate();
                OnPropertyChanged(nameof(Type));
            }
        }
        #region 边框

        float _borderWidth = 0F;
        [Description("边框宽度"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0F)]
        public float BorderWidth
        {
            get => _borderWidth;
            set
            {
                if (_borderWidth == value) return;
                _borderWidth = value;
                Invalidate();
                OnPropertyChanged(nameof(BorderWidth));
            }
        }

        Color? _borderColor;
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        [Description("边框颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? BorderColor
        {
            get => _borderColor;
            set
            {
                if (_borderColor == value) return;
                _borderColor = value;
                Invalidate();
                OnPropertyChanged(nameof(BorderColor));
            }
        }


        float _itemBorderWidth = 0F;
        [Description("项边框宽度"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0F)]
        public float ItemBorderWidth
        {
            get => _itemBorderWidth;
            set
            {
                if (_itemBorderWidth == value) return;
                _itemBorderWidth = value;
                Invalidate();
                OnPropertyChanged(nameof(ItemBorderWidth));
            }
        }

        Color? _itemBorderColor;
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        [Description("项边框颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? ItemBorderColor
        {
            get => _itemBorderColor;
            set
            {
                if (_itemBorderColor == value) return;
                _itemBorderColor = value;
                Invalidate();
                OnPropertyChanged(nameof(ItemBorderColor));
            }
        }

        #endregion

        #region 阴影

        int shadow = 0;
        /// <summary>
        /// 阴影大小
        /// </summary>
        [Description("阴影"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0)]
        public int Shadow
        {
            get => shadow;
            set
            {
                if (shadow == value) return;
                shadow = value;
                shadow_temp?.Dispose();
                shadow_temp = null;
                OnPropertyChanged(nameof(Shadow));
            }
        }

        Color? shadowColor;
        /// <summary>
        /// 阴影颜色
        /// </summary>
        [Description("阴影颜色"), Category("阴影"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ShadowColor
        {
            get => shadowColor;
            set
            {
                if (shadowColor == value) return;
                shadowColor = value;
                shadow_temp?.Dispose();
                shadow_temp = null;
                Invalidate();
                OnPropertyChanged(nameof(ShadowColor));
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
                shadow_temp?.Dispose();
                shadow_temp = null;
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
                shadow_temp?.Dispose();
                shadow_temp = null;
                OnPropertyChanged(nameof(ShadowOffsetY));
            }
        }

        float shadowOpacity = 0.2F;
        /// <summary>
        /// 阴影透明度
        /// </summary>
        [Description("阴影透明度"), Category("阴影"), DefaultValue(0.2F)]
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

        #endregion

        RightToLeft rightToLeft = RightToLeft.No;
        [Description("反向"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(RightToLeft.No)]
        public override RightToLeft RightToLeft
        {
            get => rightToLeft;
            set
            {
                if (rightToLeft == value) return;
                rightToLeft = value;
                if (full) return;
                ChangeItems(true);
                OnPropertyChanged(nameof(RightToLeft));
            }
        }

        /// <summary>
        /// 超出文字提示配置
        /// </summary>
        [Browsable(false)]
        [Description("超出文字提示配置"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(null)]
        public TooltipConfig? TooltipConfig { get; set; }

        SegmentedItemCollection? items;
        /// <summary>
        /// 获取列表中所有列表项的集合
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Description("集合"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public SegmentedItemCollection Items
        {
            get
            {
                items ??= new SegmentedItemCollection(this);
                return items;
            }
            set => items = value.BindData(this);
        }

        int _select = -1;
        /// <summary>
        /// 选择序号
        /// </summary>
        [Description("选择序号"), Category(nameof(CategoryAttribute.Data)), DefaultValue(-1)]
        public int SelectIndex
        {
            get => _select;
            set
            {
                if (_select == value) return;
                var old = _select;
                _select = value;
                SetRect(old, _select);
                OnSelectIndexChanged(value);
                OnPropertyChanged(nameof(SelectIndex));
            }
        }

        protected override void Dispose(bool disposing)
        {
            ThreadBar?.Dispose();
            shadow_temp?.Dispose();
            base.Dispose(disposing);
        }
        bool AnimationBar = false;
        RectangleF AnimationBarValue;
        AnimationTask? ThreadBar;

        RectangleF TabSelectRect;

        void SetRect(int old, int value)
        {
            if (items == null || items.Count == 0) return;
            if (items.ListExceed(value)) { Invalidate(); return; }
            var _new = items[value];
            if (items.ListExceed(old))
            {
                AnimationBarValue = TabSelectRect = _new.Rect;
                Invalidate();
                return;
            }
            var _old = items[old];
            ThreadBar?.Dispose();
            RectangleF OldValue = _old.Rect, NewValue = _new.Rect;
            if (Config.HasAnimation(nameof(Segmented), Name))
            {
                if (vertical)
                {
                    if (OldValue.X == NewValue.X)
                    {
                        AnimationBar = true;
                        TabSelectRect = NewValue;
                        float p_val = Math.Abs(NewValue.Y - AnimationBarValue.Y) * 0.09F, p_w_val = Math.Abs(NewValue.Height - AnimationBarValue.Height) * 0.1F, p_val2 = (NewValue.Y - AnimationBarValue.Y) * 0.5F;
                        ThreadBar = new AnimationTask(new AnimationLoopConfig(this, () =>
                        {
                            if (AnimationBarValue.Height != NewValue.Height)
                            {
                                if (NewValue.Height > OldValue.Height)
                                {
                                    AnimationBarValue.Height += p_w_val;
                                    if (AnimationBarValue.Height > NewValue.Height) AnimationBarValue.Height = NewValue.Height;
                                }
                                else
                                {
                                    AnimationBarValue.Height -= p_w_val;
                                    if (AnimationBarValue.Height < NewValue.Height) AnimationBarValue.Height = NewValue.Height;
                                }
                            }
                            if (NewValue.Y > OldValue.Y)
                            {
                                if (AnimationBarValue.Y > p_val2) AnimationBarValue.Y += p_val / 2F;
                                else AnimationBarValue.Y += p_val;
                                if (AnimationBarValue.Y > NewValue.Y)
                                {
                                    AnimationBarValue.Y = NewValue.Y;
                                    Invalidate();
                                    return false;
                                }
                            }
                            else
                            {
                                AnimationBarValue.Y -= p_val;
                                if (AnimationBarValue.Y < NewValue.Y)
                                {
                                    AnimationBarValue.Y = NewValue.Y;
                                    Invalidate();
                                    return false;
                                }
                            }
                            Invalidate();
                            return true;
                        }, 10).SetEnd(() =>
                        {
                            AnimationBarValue = NewValue;
                            AnimationBar = false;
                            Invalidate();
                        }));
                    }
                }
                else
                {
                    if (OldValue.Y == NewValue.Y)
                    {
                        AnimationBar = true;
                        TabSelectRect = NewValue;
                        float p_val = Math.Abs(NewValue.X - AnimationBarValue.X) * 0.09F, p_w_val = Math.Abs(NewValue.Width - AnimationBarValue.Width) * 0.1F, p_val2 = (NewValue.X - AnimationBarValue.X) * 0.5F;
                        ThreadBar = new AnimationTask(new AnimationLoopConfig(this, () =>
                        {
                            if (AnimationBarValue.Width != NewValue.Width)
                            {
                                if (NewValue.Width > OldValue.Width)
                                {
                                    AnimationBarValue.Width += p_w_val;
                                    if (AnimationBarValue.Width > NewValue.Width) AnimationBarValue.Width = NewValue.Width;
                                }
                                else
                                {
                                    AnimationBarValue.Width -= p_w_val;
                                    if (AnimationBarValue.Width < NewValue.Width) AnimationBarValue.Width = NewValue.Width;
                                }
                            }
                            if (NewValue.X > OldValue.X)
                            {
                                if (AnimationBarValue.X > p_val2) AnimationBarValue.X += p_val / 2F;
                                else AnimationBarValue.X += p_val;
                                if (AnimationBarValue.X > NewValue.X)
                                {
                                    AnimationBarValue.X = NewValue.X;
                                    Invalidate();
                                    return false;
                                }
                            }
                            else
                            {
                                AnimationBarValue.X -= p_val;
                                if (AnimationBarValue.X < NewValue.X)
                                {
                                    AnimationBarValue.X = NewValue.X;
                                    Invalidate();
                                    return false;
                                }
                            }
                            Invalidate();
                            return true;
                        }, 10).SetEnd(() =>
                        {
                            AnimationBarValue = NewValue;
                            AnimationBar = false;
                            Invalidate();
                        }));
                    }
                }
                return;
            }
            else
            {
                TabSelectRect = AnimationBarValue = NewValue;
                Invalidate();
                return;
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
                if (!value) ChangeItems(true);
                OnPropertyChanged(nameof(PauseLayout));
            }
        }

        #region 隐藏

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text => base.Text;

        #endregion

        #endregion

        #region 渲染

        private FormatFlags s_f => GetTextAlign | FormatFlags.NoWrapEllipsis;
        private FormatFlags GetTextAlign
        {
            get
            {
                switch (TextAlign)
                {
                    case TAlignFlow.Left:
                        return FormatFlags.Left;
                    case TAlignFlow.LeftCenter:
                        return FormatFlags.Left | FormatFlags.VerticalCenter;
                    case TAlignFlow.Right:
                        return FormatFlags.Right;
                    case TAlignFlow.RightCenter:
                        return FormatFlags.Right | FormatFlags.VerticalCenter;
                    default:
                        return FormatFlags.Center;
                }
            }
        }
        protected override void OnDraw(DrawEventArgs e)
        {
            if (items == null || items.Count == 0)
            {
                base.OnDraw(e);
                return;
            }
            var g = e.Canvas;
            float _radius = radius * Dpi;
            using (var path = Rect.RoundPath(_radius, Round))
            {
                g.Fill(back ?? Colour.BgLayout.Get(ColorScheme, nameof(Segmented), Name), path);

                if (_borderWidth > 0) g.DrawBorder(_borderColor ?? Colour.BgLayout.Get(ColorScheme, nameof(Segmented), Name), (int)(_borderWidth * Dpi), path);
            }
            var item_text = new List<SegmentedItem>(items.Count);
            int _hover = -1;
            for (int i = 0; i < items.Count; i++)
            {
                var it = items[i];
                if (it == null) continue;
                if (PaintItem(g, it, i, _radius, ref _hover) && it.Hover)
                {
                    _hover = i;
                    using (var path = it.Rect.RoundPath(_radius, Round))
                    {
                        g.Fill(BackHover ?? Colour.HoverBg.Get(ColorScheme, nameof(Segmented), Name), path);
                    }
                }
                item_text.Add(it);
            }
            if (AnimationBar)
            {
                if (barPosition == TAlignMini.None)
                {
                    using (var path = AnimationBarValue.RoundPath(_radius, Round))
                    {
                        g.Fill(backactive ?? Colour.BgElevated.Get(ColorScheme, nameof(Segmented), Name), path);
                    }
                }
                else
                {
                    float barSize = BarSize * Dpi, barPadding = BarPadding * Dpi, barPadding2 = barPadding * 2;
                    var rect = GetBarRect(AnimationBarValue, barSize, barPadding, barPadding2);
                    var color_active = barColor ?? backactive ?? Colour.BgElevated.Get(ColorScheme, nameof(Segmented), Name);
                    if (BarRadius > 0)
                    {
                        using (var path = rect.RoundPath(BarRadius * Dpi))
                        {
                            g.Fill(color_active, path);
                        }
                    }
                    else g.Fill(color_active, rect);
                }
            }
            var enable = Enabled;
            using (var brushDisable = new SolidBrush(Colour.TextQuaternary.GetSymbol(ColorScheme, "foreDisabled", nameof(Segmented), Name)))
            {
                for (int i = 0; i < item_text.Count; i++)
                {
                    var it = item_text[i];
                    using (var brush = new SolidBrush((it.ForeColor ?? fore ?? Colour.TextSecondary.Get(ColorScheme, nameof(Segmented), Name))))
                    {
                        if (i == _select)
                        {
                            if (enable && it.Enabled)
                            {
                                var color_active = foreactive ?? it.ForeColor ?? Colour.Text.Get(ColorScheme, nameof(Segmented), Name);
                                if (PaintImg(g, it, color_active, it.IconActiveSvg, it.IconActive)) PaintImg(g, it, color_active, it.IconSvg, it.Icon);
                                g.DrawText(it.Text, Font, color_active, it.RectText, s_f);
                            }
                            else
                            {
                                if (PaintImg(g, it, brushDisable.Color, it.IconActiveSvg, it.IconActive)) PaintImg(g, it, brushDisable.Color, it.IconSvg, it.Icon);
                                g.DrawText(it.Text, Font, brushDisable, it.RectText, s_f);
                            }
                        }
                        else
                        {
                            if (enable && it.Enabled)
                            {
                                if (i == _hover)
                                {
                                    var color_hover = ForeHover ?? it.ForeColor ?? Colour.HoverColor.Get(ColorScheme, nameof(Segmented), Name);
                                    if (PaintImg(g, it, color_hover, it.IconHoverSvg ?? it.IconSvg, it.IconHover ?? it.Icon)) PaintImg(g, it, color_hover, it.IconSvg, it.Icon);
                                    g.DrawText(it.Text, Font, color_hover, it.RectText, s_f);
                                }
                                else
                                {
                                    PaintImg(g, it, brush.Color, it.IconSvg, it.Icon);
                                    g.DrawText(it.Text, Font, brush, it.RectText, s_f);
                                }
                            }
                            else
                            {
                                PaintImg(g, it, brushDisable.Color, it.IconSvg, it.Icon);
                                g.DrawText(it.Text, Font, brushDisable, it.RectText, s_f);
                            }
                        }
                        it.PaintBadge(Font, it.Rect, g, ColorScheme, Name);
                    }
                }
            }
            base.OnDraw(e);
        }

        bool PaintItem(Canvas g, SegmentedItem it, int i, float _radius, ref int _hover)
        {
            if (i == _select)
            {
                if (barPosition == TAlignMini.None)
                {
                    if (AnimationBar) return true;
                    using (var path = TabSelectRect.RoundPath(_radius, Round))
                    {
                        DrawShadow(g, it.Rect, path);
                        g.Fill(backactive ?? Colour.BgElevated.Get(ColorScheme, nameof(Segmented), Name), path);
                        if (_itemBorderWidth > 0) g.DrawBorder(_itemBorderColor ?? Colour.BgElevated.Get(ColorScheme, nameof(Segmented), Name), (int)(_itemBorderWidth * Dpi), path);
                    }
                }
                else
                {
                    if (AnimationBar)
                    {
                        if (barBg)
                        {
                            using (var path = TabSelectRect.RoundPath(_radius, Round))
                            {
                                g.Fill(backactive ?? Colour.BgElevated.Get(ColorScheme, nameof(Segmented), Name), path);
                            }
                            return false;
                        }
                        return true;
                    }
                    if (barBg)
                    {
                        using (var path = TabSelectRect.RoundPath(_radius, Round))
                        {
                            g.Fill(backactive ?? Colour.BgElevated.Get(ColorScheme, nameof(Segmented), Name), path);
                        }
                    }
                    var color_active = barColor ?? backactive ?? Colour.BgElevated.Get(ColorScheme, nameof(Segmented), Name);
                    float barSize = BarSize * Dpi, barPadding = BarPadding * Dpi, barPadding2 = barPadding * 2;
                    var rect = GetBarRect(TabSelectRect, barSize, barPadding, barPadding2);
                    if (BarRadius > 0)
                    {
                        using (var path = rect.RoundPath(BarRadius * Dpi))
                        {
                            g.Fill(color_active, path);
                        }
                    }
                    else g.Fill(color_active, rect);
                }
                return false;
            }
            else return true;
        }

        bool PaintImg(Canvas g, SegmentedItem it, Color color, string? svg, Image? bmp)
        {
            int count = 0;
            if (bmp != null) { g.Image(bmp, it.RectImg); count++; }
            if (svg != null && g.Svg(svg, it.RectImg, color)) count++;
            return count == 0;
        }

        RectangleF GetBarRect(RectangleF rect, float barSize, float barPadding, float barPadding2)
        {
            switch (barPosition)
            {
                case TAlignMini.Top:
                    return new RectangleF(rect.X + barPadding, rect.Y, rect.Width - barPadding2, barSize);
                case TAlignMini.Left:
                    return new RectangleF(rect.X, rect.Y + barPadding, barSize, rect.Height - barPadding2);
                case TAlignMini.Right:
                    return new RectangleF(rect.Right - barSize, rect.Y + barPadding, barSize, rect.Height - barPadding2);
                case TAlignMini.Bottom:
                default:
                    return new RectangleF(rect.X + barPadding, rect.Bottom - barSize, rect.Width - barPadding2, barSize);
            }
        }

        Bitmap? shadow_temp;
        /// <summary>
        /// 绘制阴影
        /// </summary>
        void DrawShadow(Canvas g, Rectangle rect_real, GraphicsPath path)
        {
            if (shadow > 0)
            {
                int shadow = (int)(Shadow * Dpi), shadow2 = shadow * 2, shadowOffsetX = (int)(ShadowOffsetX * Dpi), shadowOffsetY = (int)(ShadowOffsetY * Dpi);
                var rect = new Rectangle(rect_real.X - shadow, rect_real.Y - shadow, rect_real.Width + shadow2, rect_real.Height + shadow2);
                if (shadow_temp == null || shadow_temp.PixelFormat == PixelFormat.DontCare || (shadow_temp.Width != rect.Width || shadow_temp.Height != rect.Height))
                {
                    shadow_temp?.Dispose();
                    shadow_temp = new Bitmap(rect.Width, rect.Height);
                    {
                        using (var g2 = Graphics.FromImage(shadow_temp).HighLay(Dpi))
                        {
                            g2.TranslateTransform(-rect_real.X + shadow, -rect_real.Y + shadow);
                            g2.Fill(backactive ?? Colour.BgElevated.Get(ColorScheme, nameof(Segmented), Name), path);
                        }
                        Helper.Blur(shadow_temp, shadow);
                    }
                }
                g.Image(shadow_temp, new Rectangle(rect.X + shadowOffsetX, rect.Y + shadowOffsetY, rect.Width, rect.Height), shadowOpacity);
            }
        }

        #endregion

        #region 布局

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
                if (items == null || items.Count == 0)
                {
                    _select = -1;
                    return false;
                }
                return true;
            }
            canPrint = false;
            return false;
        }
        internal void ChangeItems(bool print = false)
        {
            if (CanLayout(out var canPrint))
            {
                if (_select >= items!.Count) _select = items.Count - 1;
                Rectangle _rect = ClientRectangle.PaddingRect(Padding), rect = _rect.PaddingRect(Margin);
                this.GDI(g =>
                {
                    var size_t = g.MeasureString(Config.NullText, Font);
                    int text_heigth = size_t.Height, sp = (int)(text_heigth * icongap), _igap = (int)(igap * Dpi), gap = (int)(size_t.Height * itemGap), gap2 = gap * 2;
                    if (Full)
                    {
                        int len = items.Count;
                        if (Vertical)
                        {
                            float heightone = (rect.Height * 1F - (_igap * (len - 1))) / len, y = 0;
                            int hone = (int)Math.Round(heightone);
                            switch (iconalign)
                            {
                                case TAlignMini.Top:
                                    int imgsize_t = (int)(size_t.Height * (iconratio ?? 1.8F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X, (int)Math.Round(rect.Y + y), rect.Width, hone), imgsize_t);
                                        else it.SetRectTopFull(new Rectangle(rect.X, (int)Math.Round(rect.Y + y), rect.Width, hone), imgsize_t, text_heigth, sp, g, Font);
                                        y += heightone + _igap;
                                    }
                                    break;
                                case TAlignMini.Bottom:
                                    int imgsize_b = (int)(size_t.Height * (iconratio ?? 1.8F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X, (int)Math.Round(rect.Y + y), rect.Width, hone), imgsize_b);
                                        else it.SetRectBottomFull(new Rectangle(rect.X, (int)Math.Round(rect.Y + y), rect.Width, hone), imgsize_b, text_heigth, sp, g, Font);
                                        y += heightone + _igap;
                                    }
                                    break;
                                case TAlignMini.Left:
                                    int imgsize_l = (int)(size_t.Height * (iconratio ?? 1.2F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X, (int)Math.Round(rect.Y + y), rect.Width, hone), imgsize_l);
                                        else it.SetRectLeft(new Rectangle(rect.X, (int)Math.Round(rect.Y + y), rect.Width, hone), imgsize_l, sp, gap);
                                        y += heightone + _igap;
                                    }
                                    break;
                                case TAlignMini.Right:
                                    int imgsize_r = (int)(size_t.Height * (iconratio ?? 1.2F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X, (int)Math.Round(rect.Y + y), rect.Width, hone), imgsize_r);
                                        else it.SetRectRight(new Rectangle(rect.X, (int)Math.Round(rect.Y + y), rect.Width, hone), imgsize_r, sp, gap);
                                        y += heightone + _igap;
                                    }
                                    break;
                                default:
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        it.SetRectNone(new Rectangle(rect.X, (int)Math.Round(rect.Y + y), rect.Width, hone));
                                        y += heightone + _igap;
                                    }
                                    break;
                            }
                        }
                        else
                        {
                            float widthone = (rect.Width * 1F - (_igap * (len - 1))) / len, x = 0;
                            int wone = (int)Math.Round(widthone);
                            switch (iconalign)
                            {
                                case TAlignMini.Top:
                                    int imgsize_t = (int)(size_t.Height * (iconratio ?? 1.8F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle((int)Math.Round(rect.X + x), rect.Y, wone, rect.Height), imgsize_t);
                                        else it.SetRectTop(new Rectangle((int)Math.Round(rect.X + x), rect.Y, wone, rect.Height), imgsize_t, text_heigth, sp);
                                        x += widthone + _igap;
                                    }
                                    break;
                                case TAlignMini.Bottom:
                                    int imgsize_b = (int)(size_t.Height * (iconratio ?? 1.8F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle((int)Math.Round(rect.X + x), rect.Y, wone, rect.Height), imgsize_b);
                                        else it.SetRectBottom(new Rectangle((int)Math.Round(rect.X + x), rect.Y, wone, rect.Height), imgsize_b, text_heigth, sp);
                                        x += widthone + _igap;
                                    }
                                    break;
                                case TAlignMini.Left:
                                    int imgsize_l = (int)(size_t.Height * (iconratio ?? 1.2F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle((int)Math.Round(rect.X + x), rect.Y, wone, rect.Height), imgsize_l);
                                        else it.SetRectLeft(new Rectangle((int)Math.Round(rect.X + x), rect.Y, wone, rect.Height), imgsize_l, sp, gap);
                                        x += widthone + _igap;
                                    }
                                    break;
                                case TAlignMini.Right:
                                    int imgsize_r = (int)(size_t.Height * (iconratio ?? 1.2F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle((int)Math.Round(rect.X + x), rect.Y, wone, rect.Height), imgsize_r);
                                        else it.SetRectRight(new Rectangle((int)Math.Round(rect.X + x), rect.Y, wone, rect.Height), imgsize_r, sp, gap);
                                        x += widthone + _igap;
                                    }
                                    break;
                                default:
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        it.SetRectNone(new Rectangle((int)Math.Round(rect.X + x), rect.Y, wone, rect.Height));
                                        x += widthone + _igap;
                                    }
                                    break;
                            }
                        }
                        Rect = _rect;
                    }
                    else
                    {
                        var reverses = new List<SegmentedItem>(items.Count);
                        if (Vertical)
                        {
                            int y = 0, yH = 0;
                            switch (iconalign)
                            {
                                case TAlignMini.Top:
                                    int imgsize_t = (int)(size_t.Height * (iconratio ?? 1.8F)), heigth_t = (int)Math.Ceiling(size_t.Height * 2.4F + gap2);
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X, rect.Y + y, rect.Width, heigth_t), imgsize_t);
                                        else it.SetRectTop(new Rectangle(rect.X, rect.Y + y, rect.Width, heigth_t), imgsize_t, text_heigth, sp, g, Font);
                                        if (it.Reverse)
                                        {
                                            reverses.Add(it);
                                            yH += it.Rect.Height + _igap;
                                        }
                                        else y += it.Rect.Height + _igap;
                                    }
                                    break;
                                case TAlignMini.Bottom:
                                    int imgsize_b = (int)(size_t.Height * (iconratio ?? 1.8F)), heigth_b = (int)Math.Ceiling(size_t.Height * 2.4F + gap2);
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X, rect.Y + y, rect.Width, heigth_b), imgsize_b);
                                        else it.SetRectBottom(new Rectangle(rect.X, rect.Y + y, rect.Width, heigth_b), imgsize_b, text_heigth, sp, g, Font);
                                        if (it.Reverse)
                                        {
                                            reverses.Add(it);
                                            yH += it.Rect.Height + _igap;
                                        }
                                        else y += it.Rect.Height + _igap;
                                    }
                                    break;
                                case TAlignMini.Left:
                                    int imgsize_l = (int)(size_t.Height * (iconratio ?? 1.2F)), heigth_l = size_t.Height + gap2;
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X, rect.Y + y, rect.Width, heigth_l), imgsize_l);
                                        else it.SetRectLeft(new Rectangle(rect.X, rect.Y + y, rect.Width, heigth_l), imgsize_l, sp, gap);
                                        if (it.Reverse)
                                        {
                                            reverses.Add(it);
                                            yH += it.Rect.Height + _igap;
                                        }
                                        else y += it.Rect.Height + _igap;
                                    }
                                    break;
                                case TAlignMini.Right:
                                    int imgsize_r = (int)(size_t.Height * (iconratio ?? 1.2F)), heigth_r = size_t.Height + gap2;
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X, rect.Y + y, rect.Width, heigth_r), imgsize_r);
                                        else it.SetRectRight(new Rectangle(rect.X, rect.Y + y, rect.Width, heigth_r), imgsize_r, sp, gap);
                                        if (it.Reverse)
                                        {
                                            reverses.Add(it);
                                            yH += it.Rect.Height + _igap;
                                        }
                                        else y += it.Rect.Height + _igap;
                                    }
                                    break;
                                default:
                                    int heigth = size_t.Height + gap;
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        it.SetRectNone(new Rectangle(rect.X, rect.Y + y, rect.Width, heigth));
                                        if (it.Reverse)
                                        {
                                            reverses.Add(it);
                                            yH += it.Rect.Height + _igap;
                                        }
                                        else y += it.Rect.Height + _igap;
                                    }
                                    break;
                            }
                            Rect = new Rectangle(_rect.X, _rect.Y, _rect.Width, y - _igap + Margin.Vertical);
                            if (reverses.Count > 0)
                            {
                                if (Rect.Height < _rect.Height && rightToLeft == RightToLeft.Yes)
                                {
                                    int hc = _rect.Bottom - Rect.Height, yb = _rect.Y;
                                    Rect.Y = hc;
                                    foreach (var it in items)
                                    {
                                        if (it.Reverse)
                                        {
                                            it.SetOffset(0, yb - it.Rect.Y);
                                            yb += it.Rect.Height + _igap;
                                        }
                                        else it.SetOffset(0, hc);
                                    }
                                }
                                else
                                {
                                    int yb = _rect.Bottom - yH;
                                    foreach (var it in reverses)
                                    {
                                        it.SetOffset(0, yb - it.Rect.Y);
                                        yb += it.Rect.Height + _igap;
                                    }
                                }
                            }
                            else if (Rect.Height < _rect.Height && rightToLeft == RightToLeft.Yes)
                            {
                                int hc = _rect.Bottom - Rect.Height;
                                Rect.Y = hc;
                                foreach (var it in items) it.SetOffset(0, hc);
                            }
                        }
                        else
                        {
                            int x = 0, xW = 0;
                            switch (iconalign)
                            {
                                case TAlignMini.Top:
                                    int imgsize_t = (int)(size_t.Height * (iconratio ?? 1.8F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X + x, rect.Y, imgsize_t + gap2, rect.Height), imgsize_t);
                                        else
                                        {
                                            var size = g.MeasureText(it.Text, Font);
                                            it.SetRectTop(new Rectangle(rect.X + x, rect.Y, size.Width + gap2, rect.Height), imgsize_t, size.Height, sp);
                                        }
                                        if (it.Reverse)
                                        {
                                            reverses.Add(it);
                                            xW += it.Rect.Width + _igap;
                                        }
                                        else x += it.Rect.Width + _igap;
                                    }
                                    break;
                                case TAlignMini.Bottom:
                                    int imgsize_b = (int)(size_t.Height * (iconratio ?? 1.8F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X + x, rect.Y, imgsize_b + gap2, rect.Height), imgsize_b);
                                        else
                                        {
                                            var size = g.MeasureText(it.Text, Font);
                                            it.SetRectBottom(new Rectangle(rect.X + x, rect.Y, size.Width + gap2, rect.Height), imgsize_b, size.Height, sp);
                                        }
                                        if (it.Reverse)
                                        {
                                            reverses.Add(it);
                                            xW += it.Rect.Width + _igap;
                                        }
                                        else x += it.Rect.Width + _igap;
                                    }
                                    break;
                                case TAlignMini.Left:
                                    int imgsize_l = (int)(size_t.Height * (iconratio ?? 1.2F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X + x, rect.Y, imgsize_l + gap2, rect.Height), imgsize_l);
                                        else
                                        {
                                            var size = g.MeasureText(it.Text, Font);
                                            it.SetRectLeft(new Rectangle(rect.X + x, rect.Y, size.Width + imgsize_l + sp + gap2, rect.Height), imgsize_l, sp, gap);
                                        }
                                        if (it.Reverse)
                                        {
                                            reverses.Add(it);
                                            xW += it.Rect.Width + _igap;
                                        }
                                        else x += it.Rect.Width + _igap;
                                    }
                                    break;
                                case TAlignMini.Right:
                                    int imgsize_r = (int)(size_t.Height * (iconratio ?? 1.2F));
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        if (it.HasIcon && it.HasEmptyText) it.SetIconNoText(new Rectangle(rect.X + x, rect.Y, imgsize_r + gap2, rect.Height), imgsize_r);
                                        else
                                        {
                                            var size = g.MeasureText(it.Text, Font);
                                            it.SetRectRight(new Rectangle(rect.X + x, rect.Y, size.Width + imgsize_r + sp + gap2, rect.Height), imgsize_r, sp, gap);
                                        }
                                        if (it.Reverse)
                                        {
                                            reverses.Add(it);
                                            xW += it.Rect.Width + _igap;
                                        }
                                        else x += it.Rect.Width + _igap;
                                    }
                                    break;
                                default:
                                    foreach (var it in items)
                                    {
                                        it.PARENT = this;
                                        var size = g.MeasureText(it.Text, Font);
                                        it.SetRectNone(new Rectangle(rect.X + x, rect.Y, size.Width + gap2, rect.Height));
                                        if (it.Reverse)
                                        {
                                            reverses.Add(it);
                                            xW += it.Rect.Width + _igap;
                                        }
                                        else x += it.Rect.Width + _igap;
                                    }
                                    break;
                            }
                            Rect = new Rectangle(_rect.X, _rect.Y, x - _igap + Margin.Horizontal, _rect.Height);
                            if (reverses.Count > 0)
                            {
                                if (Rect.Width < _rect.Width && rightToLeft == RightToLeft.Yes)
                                {
                                    int hc = _rect.Right - Rect.Width, xr = _rect.X;
                                    Rect.X = hc;
                                    foreach (var it in items)
                                    {
                                        if (it.Reverse)
                                        {
                                            it.SetOffset(xr - it.Rect.X, 0);
                                            xr += it.Rect.Width + _igap;
                                        }
                                        else it.SetOffset(hc, 0);
                                    }
                                }
                                else
                                {
                                    int xr = _rect.Right - xW;
                                    foreach (var it in reverses)
                                    {
                                        it.SetOffset(xr - it.Rect.X, 0);
                                        xr += it.Rect.Width + _igap;
                                    }
                                }
                            }
                            else if (Rect.Width < _rect.Width && rightToLeft == RightToLeft.Yes)
                            {
                                int hc = _rect.Right - Rect.Width;
                                Rect.X = hc;
                                foreach (var it in items) it.SetOffset(hc, 0);
                            }
                        }
                    }
                });
                if (_select > -1)
                {
                    var _new = items[_select];
                    AnimationBarValue = TabSelectRect = _new.Rect;
                }
            }
            if (print && canPrint) Invalidate();
        }

        Rectangle Rect;

        #region Change

        protected override void OnSizeChanged(EventArgs e)
        {
            ChangeItems();
            base.OnSizeChanged(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ChangeItems();
            this.AddListener();
        }

        protected override void OnMarginChanged(EventArgs e)
        {
            ChangeItems();
            base.OnMarginChanged(e);
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            ChangeItems();
            base.OnPaddingChanged(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            ChangeItems();
            base.OnFontChanged(e);
        }

        public void HandleEvent(EventType id, object? tag)
        {
            switch (id)
            {
                case EventType.LANG:
                    ChangeItems();
                    break;
            }
        }

        #endregion

        #endregion

        #region 鼠标

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (items == null || items.Count == 0) return;
            int hand = 0, change = 0, i = 0;
            foreach (var it in items)
            {
                bool hover = it.Enabled && it.Rect.Contains(e.X, e.Y);
                if (it.Hover != hover)
                {
                    it.Hover = hover;
                    change++;
                }
                if (it.Hover) hand++;
                i++;
            }
            SetCursor(hand > 0);
            if (change > 0) Invalidate();
        }

        #region 鼠标悬浮

        protected override bool CanMouseMove { get; set; } = true;
        protected override bool OnMouseHover(int x, int y)
        {
            var it = GetItemMouseHover(x, y);
            if (tmp == it) return false;
            tmp = it;
            CloseTip();
            if (it == null) return false;
            OpenTip(it);
            return true;
        }

        SegmentedItem? tmp;
        SegmentedItem? GetItemMouseHover(int x, int y)
        {
            if (items == null || items.Count == 0) return null;
            foreach (var it in items)
            {
                if (it.Enabled && it.Rect.Contains(x, y)) return it;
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

        void OpenTip(SegmentedItem it)
        {
            if (it.Tooltip == null) CloseTip();
            else if (toolTip == null)
            {
                toolTip = new TooltipForm(this, it.Rect, it.Tooltip, TooltipConfig ?? new TooltipConfig
                {
                    Font = Font,
                    ArrowAlign = TAlign.Right,
                });
                toolTip.Show(this);
            }
            else if (toolTip.SetText(it.Rect, it.Tooltip))
            {
                CloseTip();
                OpenTip(it);
            }
        }

        #endregion

        #endregion

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            SetCursor(false);
            tmp = null;
            CloseTip();
            if (items == null || items.Count == 0) return;
            int change = 0;
            foreach (var it in items)
            {
                if (it.Hover)
                {
                    it.Hover = false;
                    change++;
                }
            }
            if (change > 0) Invalidate();
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            SetCursor(false);
            tmp = null;
            CloseTip();
            if (items == null || items.Count == 0) return;
            int change = 0;
            foreach (var it in items)
            {
                if (it.Hover)
                {
                    it.Hover = false;
                    change++;
                }
            }
            if (change > 0) Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (items == null || items.Count == 0)
            {
                OnNonItemClick(e);
                return;
            }
            for (int i = 0; i < items.Count; i++)
            {
                var it = items[i];
                if (it != null && it.Enabled && it.Rect.Contains(e.X, e.Y))
                {
                    if (OnSelectIndexChanging(i)) SelectIndex = i;
                    OnItemClick(it, e);
                    return;
                }
            }
            OnNonItemClick(e);
        }

        #endregion

        #region 事件

        /// <summary>
        /// SelectIndex 属性值更改时发生
        /// </summary>
        [Description("SelectIndex 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event IntEventHandler? SelectIndexChanged;

        protected virtual void OnSelectIndexChanged(int e) => SelectIndexChanged?.Invoke(this, new IntEventArgs(e));

        /// <summary>
        /// SelectIndex 属性值更改前发生
        /// </summary>
        [Description("SelectIndex 属性值更改前发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event IntBoolEventHandler? SelectIndexChanging;

        protected virtual bool OnSelectIndexChanging(int i) => SelectIndexChanging?.Invoke(this, new IntEventArgs(i)) ?? true;

        /// <summary>
        /// 点击项时发生
        /// </summary>
        [Description("点击项时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event SegmentedItemEventHandler? ItemClick;

        protected virtual void OnItemClick(SegmentedItem item, MouseEventArgs e) => ItemClick?.Invoke(this, new SegmentedItemEventArgs(item, e));

        /// <summary>
        /// 空白项目点击事件（包含鼠标信息）
        /// </summary>
        [Description("空白项目点击事件"), Category(nameof(CategoryAttribute.Behavior))]
        public event MouseEventHandler? NonItemClick;

        protected virtual void OnNonItemClick(MouseEventArgs e) => NonItemClick?.Invoke(this, e);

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
                BeforeAutoSize();
            }
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            if (AutoSize)
            {
                if (Vertical) return new Size(base.GetPreferredSize(proposedSize).Width, Rect.Height);
                else return new Size(Rect.Width, base.GetPreferredSize(proposedSize).Height);
            }
            return base.GetPreferredSize(proposedSize);
        }

        protected override void OnResize(EventArgs e)
        {
            BeforeAutoSize();
            base.OnResize(e);
        }

        bool BeforeAutoSize()
        {
            if (AutoSize)
            {
                if (InvokeRequired) return ITask.Invoke(this, BeforeAutoSize);
                if (Vertical)
                {
                    int height = Rect.Height;
                    if (Height == height) return true;
                    Height = height;
                }
                else
                {
                    int width = Rect.Width;
                    if (Width == width) return true;
                    Width = width;
                }
                return false;
            }
            return true;
        }

        #endregion
    }

    public class SegmentedItemCollection : iCollection<SegmentedItem>
    {
        public SegmentedItemCollection(Segmented it)
        {
            BindData(it);
        }

        internal SegmentedItemCollection BindData(Segmented it)
        {
            action = render =>
            {
                if (render) it.ChangeItems(true);
                else it.Invalidate();
            };
            return this;
        }
    }

    public class SegmentedItem : BadgeConfig
    {
        /// <summary>
        /// ID
        /// </summary>
        [Description("ID"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string? ID { get; set; }

        bool enabled = true;
        /// <summary>
        /// 使能
        /// </summary>
        [Description("使能"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool Enabled
        {
            get => enabled;
            set
            {
                if (enabled == value) return;
                enabled = value;
                PARENT?.Invalidate();
            }
        }

        Image? icon;
        /// <summary>
        /// 图标
        /// </summary>
        [Description("图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? Icon
        {
            get => icon;
            set
            {
                if (icon == value) return;
                icon = value;
                Invalidates();
            }
        }

        string? iconSvg;
        /// <summary>
        /// 图标SVG
        /// </summary>
        [Description("图标SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? IconSvg
        {
            get => iconSvg;
            set
            {
                if (iconSvg == value) return;
                iconSvg = value;
                Invalidates();
            }
        }

        /// <summary>
        /// 是否包含图标
        /// </summary>
        public bool HasIcon => IconSvg != null || Icon != null;

        /// <summary>
        /// 图标激活
        /// </summary>
        [Description("图标激活"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? IconActive { get; set; }

        /// <summary>
        /// 图标悬浮态
        /// </summary>
        [Description("图标悬浮态"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? IconHover { get; set; }

        /// <summary>
        /// 图标激活SVG
        /// </summary>
        [Description("图标激活SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? IconActiveSvg { get; set; }

        /// <summary>
        /// 图标悬浮态SVG
        /// </summary>
        [Description("图标悬浮态SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? IconHoverSvg { get; set; }

        string? text;
        bool multiLine = false;
        /// <summary>
        /// 文本
        /// </summary>
        [Editor(typeof(System.ComponentModel.Design.MultilineStringEditor), typeof(UITypeEditor))]
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? Text
        {
            get => Localization.GetLangI(LocalizationText, text, new string?[] { "{id}", ID });
            set
            {
                if (text == value) return;
                if (value == null) multiLine = false;
                else multiLine = value.Contains("\n");
                text = value;
                Invalidates();
            }
        }

        [Description("文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationText { get; set; }

        /// <summary>
        /// 反向
        /// </summary>
        [Description("是否反向"), Category(nameof(CategoryAttribute.Data)), DefaultValue(false)]
        public bool Reverse { get; set; }

        /// <summary>
        /// 用户定义数据
        /// </summary>
        [Description("用户定义数据"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? Tag { get; set; }
        Color? fore;
        /// <summary>
        /// 前景颜色
        /// </summary>
        [Description("前景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ForeColor
        {
            get => fore;
            set
            {
                if (fore == value) return;
                fore = value;
                Invalidates();
            }
        }
        #region Tooltip

        string? tooltip;
        /// <summary>
        /// 提示
        /// </summary>
        [Description("提示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null), Localizable(true)]
        public string? Tooltip
        {
            get => Localization.GetLangI(LocalizationTooltip, tooltip, new string?[] { "{id}", ID });
            set => tooltip = value;
        }

        [Description("提示"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationTooltip { get; set; }

        #endregion

        #region 徽标

        string? badge;
        /// <summary>
        /// 徽标文本
        /// </summary>
        [Description("徽标文本"), Category("徽标"), DefaultValue(null)]
        public string? Badge
        {
            get => badge;
            set
            {
                if (badge == value) return;
                badge = value;
                PARENT?.Invalidate();
            }
        }

        string? badgeSvg;
        /// <summary>
        /// 徽标SVG
        /// </summary>
        [Description("徽标SVG"), Category("徽标"), DefaultValue(null)]
        public string? BadgeSvg
        {
            get => badgeSvg;
            set
            {
                if (badgeSvg == value) return;
                badgeSvg = value;
                PARENT?.Invalidate();
            }
        }

        /// <summary>
        /// 是否包含徽标
        /// </summary>
        public bool HasBadge => badge != null || badgeSvg != null;

        TAlign badgeAlign = TAlign.TR;
        /// <summary>
        /// 徽标方向
        /// </summary>
        [Description("徽标方向"), Category("徽标"), DefaultValue(TAlign.TR)]
        public TAlign BadgeAlign
        {
            get => badgeAlign;
            set
            {
                if (badgeAlign == value) return;
                badgeAlign = value;
                if (HasBadge) PARENT?.Invalidate();
            }
        }

        float badgeSize = .6F;
        /// <summary>
        /// 徽标大小
        /// </summary>
        [Description("徽标大小"), Category("徽标"), DefaultValue(.6F)]
        public float BadgeSize
        {
            get => badgeSize;
            set
            {
                if (badgeSize == value) return;
                badgeSize = value;
                if (HasBadge) PARENT?.Invalidate();
            }
        }

        Color? badgeFore;
        /// <summary>
        /// 徽标前景颜色
        /// </summary>
        [Description("徽标前景颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeFore
        {
            get => badgeFore;
            set
            {
                if (badgeFore == value) return;
                badgeFore = value;
                if (HasBadge) PARENT?.Invalidate();
            }
        }

        Color? badgeBack;
        /// <summary>
        /// 徽标背景颜色
        /// </summary>
        [Description("徽标背景颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeBack
        {
            get => badgeBack;
            set
            {
                if (badgeBack == value) return;
                badgeBack = value;
                if (HasBadge) PARENT?.Invalidate();
            }
        }

        bool? badgeMode;
        /// <summary>
        /// 徽标模式（镂空）
        /// </summary>
        [Description("徽标模式（镂空）"), Category("徽标"), DefaultValue(null)]
        public bool? BadgeMode
        {
            get => badgeMode;
            set
            {
                if (badgeMode == value) return;
                badgeMode = value;
                if (HasBadge) PARENT?.Invalidate();
            }
        }

        Color? badgeBorderColor;
        /// <summary>
        /// 徽标边框颜色
        /// </summary>
        [Description("徽标边框颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeBorderColor
        {
            get => badgeBorderColor;
            set
            {
                if (badgeBorderColor == value) return;
                badgeBorderColor = value;
                if (HasBadge) PARENT?.Invalidate();
            }
        }

        float? badgeBorderWidth;
        /// <summary>
        /// 徽标边框宽度
        /// </summary>
        [Description("徽标边框宽度"), Category("徽标"), DefaultValue(null)]
        public float? BadgeBorderWidth
        {
            get => badgeBorderWidth;
            set
            {
                if (badgeBorderWidth == value) return;
                badgeBorderWidth = value;
                if (HasBadge) PARENT?.Invalidate();
            }
        }

        int badgeOffsetX, badgeOffsetY;
        /// <summary>
        /// 徽标偏移X
        /// </summary>
        [Description("徽标偏移X"), Category("徽标"), DefaultValue(0)]
        public int BadgeOffsetX
        {
            get => badgeOffsetX;
            set
            {
                if (badgeOffsetX == value) return;
                badgeOffsetX = value;
                if (HasBadge) PARENT?.Invalidate();
            }
        }

        /// <summary>
        /// 徽标偏移Y
        /// </summary>
        [Description("徽标偏移Y"), Category("徽标"), DefaultValue(0)]
        public int BadgeOffsetY
        {
            get => badgeOffsetY;
            set
            {
                if (badgeOffsetY == value) return;
                badgeOffsetY = value;
                if (HasBadge) PARENT?.Invalidate();
            }
        }

        #endregion

        #region 内部

        #region 布局

        internal void SetOffset(int x, int y)
        {
            Rect = new Rectangle(Rect.X + x, Rect.Y + y, Rect.Width, Rect.Height);
            RectImg = new Rectangle(RectImg.X + x, RectImg.Y + y, RectImg.Width, RectImg.Height);
            RectText = new Rectangle(RectText.X + x, RectText.Y + y, RectText.Width, RectText.Height);
        }
        internal void SetIconNoText(Rectangle rect, int imgsize)
        {
            Rect = rect;
            RectImg = RectText = new Rectangle(rect.X + (rect.Width - imgsize) / 2, rect.Y + (rect.Height - imgsize) / 2, imgsize, imgsize);
        }

        #region SetRectTop

        internal void SetRectTop(Rectangle rect, int imgsize, int text_heigth, int gap)
        {
            Rect = rect;
            if (HasIcon)
            {
                int y = (rect.Height - (imgsize + text_heigth + gap)) / 2;
                RectImg = new Rectangle(rect.X + (rect.Width - imgsize) / 2, rect.Y + y, imgsize, imgsize);
                RectText = new Rectangle(rect.X, RectImg.Bottom + gap, rect.Width, text_heigth);
            }
            else RectText = rect;
        }
        internal void SetRectTop(Rectangle rect, int imgsize, int text_heigth, int gap, Canvas g, Font font)
        {
            Rect = rect;
            if (HasIcon)
            {
                if (multiLine)
                {
                    int text_heigth_new = g.MeasureText(Text, font).Height;
                    if (text_heigth_new > text_heigth)
                    {
                        rect.Height += text_heigth_new - text_heigth;
                        Rect = rect;
                        text_heigth = text_heigth_new;
                    }
                }
                int y = (rect.Height - (imgsize + text_heigth + gap)) / 2;
                RectImg = new Rectangle(rect.X + (rect.Width - imgsize) / 2, rect.Y + y, imgsize, imgsize);
                RectText = new Rectangle(rect.X, RectImg.Bottom + gap, rect.Width, text_heigth);
            }
            else RectText = rect;
        }
        internal void SetRectTopFull(Rectangle rect, int imgsize, int text_heigth, int gap, Canvas g, Font font)
        {
            Rect = rect;
            if (HasIcon)
            {
                if (multiLine)
                {
                    int text_heigth_new = g.MeasureText(Text, font).Height;
                    if (text_heigth_new > text_heigth) text_heigth = text_heigth_new;
                }
                int y = (rect.Height - (imgsize + text_heigth + gap)) / 2;
                RectImg = new Rectangle(rect.X + (rect.Width - imgsize) / 2, rect.Y + y, imgsize, imgsize);
                RectText = new Rectangle(rect.X, RectImg.Bottom + gap, rect.Width, text_heigth);
            }
            else RectText = rect;
        }

        #endregion

        #region SetRectBottom

        internal void SetRectBottom(Rectangle rect, int imgsize, int text_heigth, int gap)
        {
            Rect = rect;
            if (HasIcon)
            {
                int y = (rect.Height - (imgsize + text_heigth + gap)) / 2;
                RectText = new Rectangle(rect.X, rect.Y + y, rect.Width, text_heigth);
                RectImg = new Rectangle(rect.X + (rect.Width - imgsize) / 2, RectText.Bottom + gap, imgsize, imgsize);
            }
            else RectText = rect;
        }
        internal void SetRectBottom(Rectangle rect, int imgsize, int text_heigth, int gap, Canvas g, Font font)
        {
            Rect = rect;
            if (HasIcon)
            {
                if (multiLine)
                {
                    int text_heigth_new = g.MeasureText(Text, font).Height;
                    if (text_heigth_new > text_heigth)
                    {
                        rect.Height += text_heigth_new - text_heigth;
                        Rect = rect;
                        text_heigth = text_heigth_new;
                    }
                }
                int y = (rect.Height - (imgsize + text_heigth + gap)) / 2;
                RectText = new Rectangle(rect.X, rect.Y + y, rect.Width, text_heigth);
                RectImg = new Rectangle(rect.X + (rect.Width - imgsize) / 2, RectText.Bottom + gap, imgsize, imgsize);
            }
            else RectText = rect;
        }
        internal void SetRectBottomFull(Rectangle rect, int imgsize, int text_heigth, int gap, Canvas g, Font font)
        {
            Rect = rect;
            if (HasIcon)
            {
                if (multiLine)
                {
                    int text_heigth_new = g.MeasureText(Text, font).Height;
                    if (text_heigth_new > text_heigth) text_heigth = text_heigth_new;
                }
                int y = (rect.Height - (imgsize + text_heigth + gap)) / 2;
                RectText = new Rectangle(rect.X, rect.Y + y, rect.Width, text_heigth);
                RectImg = new Rectangle(rect.X + (rect.Width - imgsize) / 2, RectText.Bottom + gap, imgsize, imgsize);
            }
            else RectText = rect;
        }

        #endregion

        internal void SetRectLeft(Rectangle rect, int imgsize, int gap, int sp)
        {
            Rect = rect;
            if (HasIcon)
            {
                RectImg = new Rectangle(rect.X + sp, rect.Y + (rect.Height - imgsize) / 2, imgsize, imgsize);
                RectText = new Rectangle(RectImg.Right + gap, rect.Y, rect.Width - sp - imgsize - gap, rect.Height);
            }
            else RectText = rect;
        }
        internal void SetRectRight(Rectangle rect, int imgsize, int gap, int sp)
        {
            Rect = rect;
            if (HasIcon)
            {
                RectText = new Rectangle(rect.X, rect.Y, rect.Width - sp - imgsize - gap, rect.Height);
                RectImg = new Rectangle(RectText.Right + gap, rect.Y + (rect.Height - imgsize) / 2, imgsize, imgsize);
            }
            else RectText = rect;
        }

        internal void SetRectNone(Rectangle rect)
        {
            Rect = rect;
            RectText = rect;
        }
        internal Rectangle Rect { get; set; }
        internal Rectangle RectImg { get; set; }
        internal Rectangle RectText { get; set; }

        #endregion

        internal bool Hover { get; set; }

        internal bool HasEmptyText => Text == null || string.IsNullOrEmpty(Text);

        internal Segmented? PARENT { get; set; }

        void Invalidates() => PARENT?.ChangeItems(true);

        #endregion

        #region 设置

        #region 图标

        public SegmentedItem SetIcon(Image? value)
        {
            icon = value;
            return this;
        }

        public SegmentedItem SetIcon(string? svg)
        {
            iconSvg = svg;
            return this;
        }

        public SegmentedItem SetIcon(Image? img, Image? hover)
        {
            icon = img;
            IconHover = hover;
            return this;
        }

        public SegmentedItem SetIcon(string? svg, string? hover)
        {
            iconSvg = svg;
            IconHoverSvg = hover;
            return this;
        }

        public SegmentedItem SetIcon(Image? img, Image? hover, Image? active)
        {
            icon = img;
            IconHover = hover;
            IconActive = active;
            return this;
        }

        public SegmentedItem SetIcon(string? svg, string? hover, string? active)
        {
            iconSvg = svg;
            IconHoverSvg = hover;
            IconActiveSvg = active;
            return this;
        }


        #endregion

        public SegmentedItem SetID(string? value)
        {
            ID = value;
            return this;
        }

        public SegmentedItem SetText(string? value, string? localization = null)
        {
            text = value;
            LocalizationText = localization;
            return this;
        }

        public SegmentedItem SetTooltip(string? value, string? localization = null)
        {
            tooltip = value;
            LocalizationTooltip = localization;
            return this;
        }

        public SegmentedItem SetEnabled(bool value = false)
        {
            enabled = value;
            return this;
        }

        public SegmentedItem SetReverse(bool value = true)
        {
            Reverse = value;
            return this;
        }

        #region 徽标

        public SegmentedItem SetBadge(string? value = " ", TAlign align = TAlign.TR)
        {
            badge = value;
            badgeAlign = align;
            return this;
        }
        public SegmentedItem SetBadgeSvg(string? value, TAlign align = TAlign.TR)
        {
            badgeSvg = value;
            badgeAlign = align;
            return this;
        }
        public SegmentedItem SetBadgeAlign(TAlign value)
        {
            badgeAlign = value;
            return this;
        }
        public SegmentedItem SetBadgeOffset(int x, int y)
        {
            badgeOffsetX = x;
            badgeOffsetY = y;
            return this;
        }
        public SegmentedItem SetBadgeSize(float value)
        {
            badgeSize = value;
            return this;
        }
        public SegmentedItem SetBadgeMode(bool? value = true)
        {
            badgeMode = value;
            return this;
        }
        public SegmentedItem SetBadgeFore(Color? value)
        {
            badgeFore = value;
            return this;
        }
        public SegmentedItem SetBadgeBack(Color? value)
        {
            badgeBack = value;
            return this;
        }
        public SegmentedItem SetBadgeBorderColor(Color? value)
        {
            badgeBorderColor = value;
            return this;
        }
        public SegmentedItem SetBadgeBorderWidth(float? value)
        {
            badgeBorderWidth = value;
            return this;
        }
        public SegmentedItem SetBadgeBorder(float value, Color color)
        {
            badgeBorderWidth = value;
            badgeBorderColor = color;
            return this;
        }

        #endregion

        public SegmentedItem SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #endregion

        public override string? ToString() => Text;
    }
}