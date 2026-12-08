// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Rate 评分
    /// </summary>
    /// <remarks>评分组件。</remarks>
    [Description("Rate 评分")]
    [ToolboxItem(true)]
    [DefaultProperty("Value")]
    [DefaultEvent("ValueChanged")]
    public class Rate : IControl, IAutoSizeControl
    {
        #region 属性

        Color fill = Color.FromArgb(250, 219, 20);
        [Description("颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Color), "250, 219, 20")]
        public Color Fill
        {
            get => fill;
            set
            {
                if (fill == value) return;
                fill = value;
                icon_active?.Dispose();
                icon_active = null;
                Invalidate();
            }
        }

        /// <summary>
        /// 支持清除
        /// </summary>
        [Description("支持清除"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool AllowClear { get; set; }

        /// <summary>
        /// 是否允许半选
        /// </summary>
        [Description("是否允许半选"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool AllowHalf { get; set; }

        int count = 5;
        /// <summary>
        /// Star 总数
        /// </summary>
        [Description("Star 总数"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(5)]
        public int Count
        {
            get => count;
            set
            {
                if (count == value) return;
                count = value;
                IOnSizeChanged();
                Invalidate();
            }
        }

        float _value = 0;
        /// <summary>
        /// 当前值
        /// </summary>
        [Description("当前值"), Category(nameof(CategoryAttribute.Data)), DefaultValue(0F)]
        public float Value
        {
            get => _value;
            set
            {
                if (_value == value) return;
                _value = value;
                if (rect_stars.Length > 0)
                {
                    int _value_ = (int)_value;
                    for (int i = 0; i < rect_stars.Length; i++)
                    {
                        bool _active = _value_ > i, _active_ = _value > i;
                        rect_stars[i].Animatio(_active_, rect_stars[i].hover, _active_ && !_active);
                    }
                }
                Invalidate();
                OnValueChanged(_value);
                OnPropertyChanged(nameof(Value));
            }
        }

        /// <summary>
        /// Value 属性值更改时发生
        /// </summary>
        [Description("Value 属性值更改时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event FloatEventHandler? ValueChanged;

        protected virtual void OnValueChanged(float e) => ValueChanged?.Invoke(this, new FloatEventArgs(e));

        /// <summary>
        /// 自定义每项的提示信息
        /// </summary>
        [Description("自定义每项的提示信息"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public string[]? Tooltips { get; set; }

        string? character;
        /// <summary>
        /// 自定义字符
        /// </summary>
        [Description("自定义字符"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Localizable(true)]
        public string? Character
        {
            get => this.GetLangI(LocalizationCharacter, character);
            set
            {
                if (character == value) return;
                character = value;
                icon?.Dispose();
                icon_active?.Dispose();
                icon = icon_active = null;
                Invalidate();
            }
        }

        [Description("自定义字符"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationCharacter { get; set; }

        /// <summary>
        /// 超出文字提示配置
        /// </summary>
        [Browsable(false)]
        [Description("超出文字提示配置"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(null)]
        public TooltipConfig? TooltipConfig { get; set; }

        #region 隐藏

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text => base.Text;

        #endregion

        #endregion

        #region 渲染

        Bitmap? icon, icon_active;
        protected override void OnDraw(DrawEventArgs e)
        {
            if (count < 1)
            {
                base.OnDraw(e);
                return;
            }
            var g = e.Canvas;
            var rect = e.Rect.PaddingRect(Padding);
            int size = rect.Height;

            var character = Character;

            #region 初始化位图

            if (icon == null || icon.Width != size)
            {
                icon?.Dispose();
                icon = SvgExtend.SvgToBmp(character ?? SvgDb.IcoStar, size, size, Colour.FillSecondary.Get(ColorScheme, nameof(Rate), Name));

            }
            if (icon_active == null || icon_active.Width != size)
            {
                icon_active?.Dispose();
                icon_active = SvgExtend.SvgToBmp(character ?? SvgDb.IcoStar, size, size, fill);
            }

            if (icon == null || icon_active == null)
            {
                icon = new Bitmap(size, size);
                icon_active = new Bitmap(size, size);
                using (var font = new Font(Font.FontFamily, size, Font.Style, GraphicsUnit.Pixel))
                {
                    var font_size = g.MeasureString(character, font);
                    int bmp_size = (font_size.Width > font_size.Height ? font_size.Width : font_size.Height);
                    using (var bmp_diy = new Bitmap(bmp_size, bmp_size))
                    using (var bmp_diy_active = new Bitmap(bmp_size, bmp_size))
                    {
                        Rectangle rect_diy = new Rectangle(0, 0, bmp_size, bmp_size), rect_icon = new Rectangle(0, 0, size, size);
                        using (var g2 = Graphics.FromImage(bmp_diy).HighLay(Dpi, true))
                        {
                            using (var brush = new SolidBrush(Colour.FillSecondary.Get(ColorScheme, nameof(Rate), Name)))
                            {
                                g2.String(character, font, brush, rect_diy);
                            }
                        }
                        using (var g2 = Graphics.FromImage(bmp_diy_active).HighLay(Dpi, true))
                        {
                            using (var brush = new SolidBrush(fill))
                            {
                                g2.String(character, font, brush, rect_diy);
                            }
                        }
                        using (var g2 = Graphics.FromImage(icon).High(Dpi))
                        {
                            g2.Image(bmp_diy, rect_icon);
                        }
                        using (var g2 = Graphics.FromImage(icon_active).High(Dpi))
                        {
                            g2.Image(bmp_diy_active, rect_icon);
                        }
                    }
                }
            }

            #endregion

            for (int i = 0; i < rect_stars.Length; i++)
            {
                var it = rect_stars[i];
                if (it.AnimationActive)
                {
                    int readvalue = (int)((it.rect.Width - it.rect_i.Width) * it.AnimationActiveValueS), readsize = it.rect_i.Width + readvalue, readsize2 = readvalue / 2;
                    var rect_ = new Rectangle(it.rect_i.X - readsize2, it.rect_i.Y - readsize2, readsize, readsize);
                    g.Image(icon, rect_);
                    using (var attributes = new ImageAttributes())
                    {
                        var matrix = new ColorMatrix { Matrix33 = it.AnimationActiveValueO };
                        attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                        if (it.half) g.Image(icon_active, new Rectangle(rect_.X, rect_.Y, rect_.Width / 2, rect_.Height), 0, 0, icon_active.Width / 2, icon_active.Height, GraphicsUnit.Pixel, attributes);
                        else g.Image(icon_active, rect_, 0, 0, icon_active.Width, icon_active.Height, GraphicsUnit.Pixel, attributes);
                    }
                }
                else if (it.hover)
                {
                    if (it.half)
                    {
                        g.Image(icon, it.rect);
                        g.Image(icon_active, new Rectangle(it.rect.X, it.rect.Y, it.rect.Width / 2, it.rect.Height), new Rectangle(0, 0, icon_active.Width / 2, icon_active.Height), GraphicsUnit.Pixel);
                    }
                    else g.Image(icon_active, it.rect);
                }
                else if (it.active)
                {
                    if (it.half)
                    {
                        g.Image(icon, it.rect_i);
                        g.Image(icon_active, new Rectangle(it.rect_i.X, it.rect_i.Y, it.rect_i.Width / 2, it.rect_i.Height), new Rectangle(0, 0, icon_active.Width / 2, icon_active.Height), GraphicsUnit.Pixel);
                    }
                    else g.Image(icon_active, it.rect_i);
                }
                else g.Image(icon, it.rect_i);
            }
            base.OnDraw(e);
        }

        #endregion

        #region 坐标

        RectStar[] rect_stars = new RectStar[0];
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);

            var rect = ClientRectangle.PaddingRect(Padding);
            if (rect.Width == 0 || rect.Height == 0 || count < 1) return;

            int size = rect.Height, msize = size - (int)(size * 0.8F), msize2 = msize / 2, gap = (int)(8F * Dpi), t_size = size + gap;
            var list = new List<RectStar>(count);
            int _value_ = (int)_value;
            for (int i = 0; i < count; i++)
            {
                bool _active = _value_ > i, _active_ = _value > i;
                var it = new RectStar(this, new Rectangle(rect.X + t_size * i, rect.Y, t_size, size), new Rectangle(rect.X + t_size * i, rect.Y, size, size), msize, msize2)
                {
                    active = _active_,
                };
                if (_active_ && !_active) it.half = true;
                list.Add(it);
            }
            rect_stars = list.ToArray();
            BeforeAutoSize();
        }
        class RectStar
        {
            Rate rate;
            public RectStar(Rate _rate, Rectangle _rect_mouse, Rectangle _rect, int msize, int msize2)
            {
                rate = _rate;
                rect_mouse = _rect_mouse;
                rect = _rect;
                rect_i = new Rectangle(_rect.X + msize2, _rect.Y + msize2, _rect.Width - msize, _rect.Height - msize);
            }
            public Rectangle rect_mouse { get; set; }
            public Rectangle rect { get; set; }
            public Rectangle rect_i { get; set; }

            #region 动画

            /// <summary>
            /// 是否移动
            /// </summary>
            internal bool hover = false;
            /// <summary>
            /// 是否激活
            /// </summary>
            internal bool active = false;

            internal bool half = false;

            internal float AnimationActiveValueO = 0;
            internal float AnimationActiveValueS = 0;
            internal bool AnimationActive = false;
            AnimationTask? ThreadActive;
            internal bool Animatio(bool _active, bool _hover, bool _half)
            {
                if (active == _active && hover == _hover)
                {
                    if (half != _half) half = _half; rate.Invalidate();
                    return false;
                }
                bool active_old = active, hover_old = hover;
                active = _active;
                hover = _hover;
                half = _half;
                if (Config.HasAnimation(nameof(Rate)))
                {
                    ThreadActive?.Dispose();
                    AnimationActive = true;
                    var t = Animation.TotalFrames(10, 100);
                    if (active || hover)
                    {
                        if (active && hover)
                        {
                            ThreadActive = new AnimationTask((i) =>
                            {
                                AnimationActiveValueS = AnimationActiveValueO = Animation.Animate(i, t, 1F, AnimationType.Ball);
                                rate.Invalidate();
                                return true;
                            }, 10, t, () =>
                            {
                                AnimationActive = false;
                                AnimationActiveValueS = AnimationActiveValueO = 1;
                                rate.Invalidate();
                            });
                        }
                        else
                        {
                            if (active_old && hover_old)
                            {
                                //仅缩小
                                ThreadActive = new AnimationTask((i) =>
                                {
                                    AnimationActiveValueS = 1F - Animation.Animate(i, t, 1F, AnimationType.Ball);
                                    rate.Invalidate();
                                    return true;
                                }, 10, t, () =>
                                {
                                    AnimationActive = false;
                                    AnimationActiveValueS = 0;
                                    AnimationActiveValueO = 1;
                                    rate.Invalidate();
                                });
                            }
                            else
                            {
                                ThreadActive = new AnimationTask((i) =>
                                {
                                    AnimationActiveValueO = Animation.Animate(i, t, 1F, AnimationType.Ball);
                                    rate.Invalidate();
                                    return true;
                                }, 10, t, () =>
                                {
                                    AnimationActive = false;
                                    AnimationActiveValueS = 0;
                                    AnimationActiveValueO = 1;
                                    rate.Invalidate();
                                });
                            }
                        }
                    }
                    else
                    {
                        if (active_old && !hover_old)
                        {
                            //仅不透明
                            ThreadActive = new AnimationTask((i) =>
                            {
                                AnimationActiveValueO = 1F - Animation.Animate(i, t, 1F, AnimationType.Ball);
                                rate.Invalidate();
                                return true;
                            }, 10, t, () =>
                            {
                                AnimationActive = false;
                                AnimationActiveValueS = AnimationActiveValueO = 0;
                                rate.Invalidate();
                            });
                        }
                        else
                        {
                            ThreadActive = new AnimationTask((i) =>
                            {
                                AnimationActiveValueS = AnimationActiveValueO = 1F - Animation.Animate(i, t, 1F, AnimationType.Ball);
                                rate.Invalidate();
                                return true;
                            }, 10, t, () =>
                            {
                                AnimationActive = false;
                                AnimationActiveValueS = AnimationActiveValueO = 0;
                                rate.Invalidate();
                            });
                        }
                    }
                }
                else rate.Invalidate();
                return true;
            }

            #endregion
        }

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
                if (value)
                {
                    // 历史行为：Rate 的自动大小只作用于宽度，高度由星标尺寸决定
                    if (autoSize == TAutoSize.None) autoSize = TAutoSize.Width;
                }
                else autoSize = TAutoSize.None;
                BeforeAutoSize();
            }
        }

        TAutoSize autoSize = TAutoSize.None;
        /// <summary>
        /// 自动大小模式
        /// </summary>
        [Description("自动大小模式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TAutoSize.None)]
        public TAutoSize AutoSizeMode
        {
            get => autoSize;
            set
            {
                if (autoSize == value) return;
                autoSize = value;
                base.AutoSize = autoSize != TAutoSize.None;
                BeforeAutoSize();
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            BeforeAutoSize();
            base.OnFontChanged(e);
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            BeforeAutoSize();
            Invalidate();
            base.OnPaddingChanged(e);
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            switch (autoSize)
            {
                case TAutoSize.None: return base.GetPreferredSize(proposedSize);
                case TAutoSize.Width: return new Size(PSize.Width, base.GetPreferredSize(proposedSize).Height);
                case TAutoSize.Height: return new Size(base.GetPreferredSize(proposedSize).Width, PSize.Height);
                default: return PSize;
            }
        }

        /// <summary>
        /// 自动大小尺寸
        /// </summary>
        [Browsable(false)]
        public virtual Size PSize
        {
            get
            {
                int gap = (int)(8F * Dpi), n = Math.Max(1, count);
                // 宽度模式下星标尺寸跟随当前高度，其余模式按字体高度取默认值
                int size = autoSize == TAutoSize.Width ? ClientRectangle.PaddingRect(Padding).Height : 0;
                if (size <= 0) size = this.GDI(g => Math.Max(g.MeasureText(Config.NullText, Font).Height, (int)(16F * Dpi)));
                return new Size(n * (size + gap), size).DeflateSize(Padding);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            BeforeAutoSize();
            base.OnResize(e);
        }

        bool BeforeAutoSize()
        {
            if (autoSize == TAutoSize.None) return true;
            if (InvokeRequired) return ITask.Invoke(this, BeforeAutoSize);
            return this.SetAutoSize(autoSize, PSize);
        }

        #endregion

        #region 鼠标

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (setvalue)
            {
                setvalue = false;
                return;
            }
            for (int i = 0; i < rect_stars.Length; i++)
            {
                var it = rect_stars[i];
                bool hover = it.rect_mouse.Contains(e.X, e.Y);
                if (hover)
                {
                    bool half = false;
                    if (AllowHalf) half = new Rectangle(it.rect.X, it.rect.Y, it.rect.Width / 2, it.rect.Height).Contains(e.X, e.Y);
                    it.Animatio(true, true, half);
                    for (int j = 0; j < rect_stars.Length; j++)
                    {
                        if (i != j) rect_stars[j].Animatio(j < i, false, false);
                    }
                    return;
                }
            }
            //全部都没激活
            _Leave();
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            tmp = null;
            _Leave();
        }

        void _Leave()
        {
            CloseTip();
            int _value_ = (int)_value;
            for (int i = 0; i < rect_stars.Length; i++)
            {
                bool _active = _value_ > i, _active_ = _value > i;
                rect_stars[i].Animatio(_active_, false, _active_ && !_active);
            }
        }

        bool setvalue = false;
        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                for (int i = 0; i < rect_stars.Length; i++)
                {
                    if (rect_stars[i].rect_mouse.Contains(e.X, e.Y))
                    {
                        float old = AllowClear ? _value : -10;
                        var it = rect_stars[i];
                        if (AllowHalf)
                        {
                            if (new Rectangle(it.rect.X, it.rect.Y, it.rect.Width / 2, it.rect.Height).Contains(e.X, e.Y))
                            {
                                float valuef = i + 0.5F;
                                if (valuef == old)
                                {
                                    Value = 0;
                                    setvalue = true;
                                    _Leave();
                                }
                                else Value = valuef;
                                return;
                            }
                        }
                        int value = i + 1;
                        if (value == old)
                        {
                            Value = 0;
                            setvalue = true;
                            _Leave();
                        }
                        else Value = value;
                        return;
                    }
                }
            }
            base.OnMouseClick(e);
        }

        #region 鼠标悬浮

        protected override bool CanMouseMove { get; set; } = true;
        protected override bool OnMouseHover(int x, int y)
        {
            var i = GetItemMouseHover(x, y);
            if (tmp == i) return false;
            tmp = i;
            CloseTip();
            if (i.HasValue)
            {
                if (Tooltips != null && Tooltips.Length > i)
                {
                    OpenTip(rect_stars[i.Value].rect, Tooltips[i.Value]);
                    return true;
                }
            }
            else _Leave();
            return false;
        }

        int? tmp;
        int? GetItemMouseHover(int x, int y)
        {
            for (int i = 0; i < rect_stars.Length; i++)
            {
                var it = rect_stars[i];
                if (it.rect_mouse.Contains(x, y)) return i;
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

        void OpenTip(Rectangle rect, string text)
        {
            if (toolTip == null)
            {
                toolTip = new TooltipForm(this, rect, text, TooltipConfig ?? new TooltipConfig
                {
                    Font = Font,
                    ArrowAlign = TAlign.Top,
                });
                toolTip.Show(this);
            }
            else if (toolTip.SetText(rect, text))
            {
                CloseTip();
                OpenTip(rect, text);
            }
        }

        #endregion

        #endregion

        #endregion

        protected override void Dispose(bool disposing)
        {
            icon?.Dispose();
            icon_active?.Dispose();
            base.Dispose(disposing);
        }
    }
}