// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;

namespace AntdUI
{
    /// <summary>
    /// Battery 电量
    /// </summary>
    /// <remarks>展示设备电量。</remarks>
    [Description("Battery 电量")]
    [ToolboxItem(true)]
    [DefaultProperty("Value")]
    public class Battery : IControl, IAutoSizeControl
    {
        public Battery()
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

        int radius = 4;
        /// <summary>
        /// 圆角
        /// </summary>
        [Description("圆角"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(4)]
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

        int dotsize = 8;
        /// <summary>
        /// 点大小
        /// </summary>
        [Description("点大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(8)]
        public int DotSize
        {
            get => dotsize;
            set
            {
                if (dotsize == value) return;
                dotsize = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(DotSize));
            }
        }

        #region 进度条

        int _value = 0;
        /// <summary>
        /// 进度条
        /// </summary>
        [Description("进度条"), Category(nameof(CategoryAttribute.Data)), DefaultValue(0)]
        public int Value
        {
            get => _value;
            set
            {
                if (_value == value) return;
                if (value < 0) value = 0;
                else if (value > 100) value = 100;
                _value = value;
                Invalidate();
                OnPropertyChanged(nameof(Value));
            }
        }

        [Description("显示"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool ShowText { get; set; } = true;

        #endregion

        Color fillfully = Color.FromArgb(0, 210, 121);
        /// <summary>
        /// 满电颜色
        /// </summary>
        [Description("满电颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Color), "0, 210, 121")]
        public Color FillFully
        {
            get => fillfully;
            set
            {
                if (fillfully == value) return;
                fillfully = value;
                Invalidate();
                OnPropertyChanged(nameof(FillFully));
            }
        }

        /// <summary>
        /// 警告电量颜色
        /// </summary>
        [Description("警告电量颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Color), "250, 173, 20")]
        public Color FillWarn { get; set; } = Color.FromArgb(250, 173, 20);

        /// <summary>
        /// 危险电量颜色
        /// </summary>
        [Description("危险电量颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Color), "255, 77, 79")]
        public Color FillDanger { get; set; } = Color.FromArgb(255, 77, 79);

        /// <summary>
        /// 警告电量阈值
        /// </summary>
        [Description("警告电量阈值"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(30)]
        public int ValueWarn { get; set; } = 30;

        /// <summary>
        /// 危险电量阈值
        /// </summary>
        [Description("危险电量阈值"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(20)]
        public int ValueDanger { get; set; } = 20;

        #region 隐藏

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text => base.Text;

        #endregion

        #endregion

        #region 渲染

        protected override void OnDraw(DrawEventArgs e)
        {
            var g = e.Canvas;
            var size = g.MeasureString("100%", Font);
            var rect = new Rectangle((e.Rect.Width - size.Width) / 2, (e.Rect.Height - size.Height) / 2, size.Width, size.Height);
            float _radius = radius * Dpi;
            using (var path_pain = rect.RoundPath(_radius))
            {
                if (ShowText && fore == Color.Transparent && g is Core.CanvasGDI gdi)
                {
                    using (var path_tmp = new System.Drawing.Drawing2D.GraphicsPath())
                    {
                        path_tmp.AddString(_value + "%", Font.FontFamily, (int)Font.Style, gdi.StringPathFontSize(Font), rect, Helper.TF(FormatFlags.Center | FormatFlags.NoWrap));
                        path_pain.AddPath(path_tmp, false);
                        PaintBg(g, rect, path_pain, _radius);
                    }
                }
                else
                {
                    PaintBg(g, rect, path_pain, _radius);
                    if (ShowText) g.String(_value + "%", Font, fore ?? Colour.Text.Get(ColorScheme, nameof(Battery), Name), rect);
                }
            }
            base.OnDraw(e);
        }

        void PaintBg(Canvas g, Rectangle rect, System.Drawing.Drawing2D.GraphicsPath path, float radius)
        {
            if (_value >= 100)
            {
                using (var brush = new SolidBrush(fillfully))
                {
                    g.Fill(brush, path);
                    PaintDot(g, brush, rect, radius);
                }
            }
            else
            {
                using (var brush = new SolidBrush(back ?? Colour.FillSecondary.Get(ColorScheme, nameof(Battery), Name)))
                {
                    g.Fill(brush, path);
                    PaintDot(g, brush, rect, radius);
                }
                if (_value > 0)
                {
                    var rect_t = ClientRectangle;
                    using (var bmp = new Bitmap(rect_t.Width, rect_t.Height))
                    {
                        using (var g2 = Graphics.FromImage(bmp).High(Dpi))
                        {
                            Color _color;
                            if (_value > ValueWarn) _color = fillfully;
                            else if (_value > ValueDanger) _color = FillWarn;
                            else _color = FillDanger;
                            g2.Fill(_color, path);
                            var _w = rect.Width * (_value / 100F);
                            g2.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                            g2.Fill(Brushes.Transparent, new RectangleF(rect.X + _w, 0, rect.Width, bmp.Height));
                        }
                        g.Image(bmp, rect_t);
                    }
                }
            }
        }
        void PaintDot(Canvas g, Brush brush, Rectangle rect, float radius)
        {
            if (dotsize > 0)
            {
                float _dotsize = dotsize * Dpi;
                using (var path = new RectangleF(rect.Right, rect.Top + (rect.Height - _dotsize) / 2F, _dotsize / 2F, _dotsize).RoundPath(radius / 2, false, true, true, false))
                {
                    g.Fill(brush, path);
                }
            }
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
                    if (autoSize == TAutoSize.None) autoSize = TAutoSize.Auto;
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
                return this.GDI(g =>
                {
                    var size = g.MeasureString("100%", Font);
                    return new Size(size.Width + (dotsize > 0 ? (int)(dotsize * Dpi) : 0), size.Height).DeflateSize(Padding);
                });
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
    }
}