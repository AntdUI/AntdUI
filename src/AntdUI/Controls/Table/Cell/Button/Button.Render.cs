// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Drawing;

namespace AntdUI
{
    partial class CellButton
    {
        public override void Paint(Canvas g, Font font, bool enable, SolidBrush fore) => Table.PaintButton(g, font, PARENT.PARENT.Gaps, Rect, this, enable, PARENT.PARENT.ColorScheme, PARENT.PARENT.Name);

        #region GetSize

        public override Size GetSize(Canvas g, Font font, TableGaps gap)
        {
            if (Gap.HasValue)
            {
                int sp = (int)(Gap.Value * g.Dpi);
                return GetSizeCore(g, font, sp, sp * 2);
            }
            else if (PARENT.PARENT.GapCell.HasValue)
            {
                int sp = (int)(PARENT.PARENT.GapCell.Value * g.Dpi);
                return GetSizeCore(g, font, sp, sp * 2);
            }
            else return GetSizeCore(g, font, gap.x, gap.x2);
        }

        Size GetSizeCore(Canvas g, Font font, int gap, int gap2)
        {
            if (string.IsNullOrEmpty(Text))
            {
                var size = g.MeasureString(Config.NullText, font);
                int sizei = size.Height + gap;
                return new Size(sizei, sizei);
            }
            else
            {
                var size = g.MeasureText(Text ?? Config.NullText, font);
                bool has_icon = HasIcon || loading;
                if (has_icon || ShowArrow)
                {
                    if (has_icon && (IconPosition == TAlignMini.Top || IconPosition == TAlignMini.Bottom))
                    {
                        int size_read = (int)Math.Ceiling(size.Height * 1.2F);
                        return new Size(size.Width + gap2 * 2 + size_read, size.Height + gap + size_read);
                    }
                    int height = size.Height + gap;
                    if (has_icon && ShowArrow) return new Size(size.Width + gap2 + size.Height * 2, height);
                    else if (has_icon) return new Size(size.Width + gap2 + (int)Math.Ceiling(size.Height * 1.2F), height);
                    else return new Size(size.Width + gap2 + (int)Math.Ceiling(size.Height * .8F), height);
                }
                else return new Size(size.Width + gap2, size.Height + gap);
            }
        }

        #endregion

        #region 动画

        internal override bool ExtraMouseHover
        {
            get => _mouseHover;
            set
            {
                if (_mouseHover == value) return;
                _mouseHover = value;
                if (Enabled)
                {
                    Color _back_hover = ColorToken.GetColorType(Type, PARENT.PARENT.ColorScheme, PARENT.PARENT.Name, Ghost, BorderWidth, null);
                    if (Config.HasAnimation(nameof(Table)))
                    {
                        bool hasIcon = IconHoverAnimation > 0 && HasIcon && (IconHoverSvg != null || IconHover != null);
                        if (_back_hover.A > 0)
                        {
                            if (hasIcon && IconHoverAnimation == HoverAnimation) StartHoverAndImageAnimation(value);
                            else
                            {
                                StartHoverAnimation(value);
                                if (hasIcon) StartImageHoverAnimation(value);
                            }
                        }
                        else
                        {
                            AnimationHoverValue = 0F;
                            if (hasIcon) StartImageHoverAnimation(value);
                        }
                    }
                    else AnimationHoverValue = _back_hover.A > 0 ? 1F : 0F;
                    OnPropertyChanged();
                }
            }
        }

        void StartImageHoverAnimation(bool value)
        {
            ThreadImageHover?.Dispose();
            var oldval = ThreadImageHover?.Tag;
            AnimationImageHover = true;
            ThreadImageHover = new AnimationTask(new AnimationFixed2Config((i, val) =>
            {
                AnimationImageHoverValue = val;
                OnPropertyChanged();
            }, 10, Animation.TotalFrames(10, IconHoverAnimation), oldval, value).SetEnd(() => AnimationImageHover = false));
        }

        void StartHoverAndImageAnimation(bool value)
        {
            ThreadHover?.Dispose();
            var oldval = ThreadHover?.Tag;
            ThreadImageHover?.Dispose();
            ThreadImageHover = null;
            AnimationHover = true;
            AnimationImageHover = true;
            ThreadHover = new AnimationTask(new AnimationFixed2Config((i, val) =>
            {
                AnimationHoverValue = val;
                AnimationImageHoverValue = val;
                OnPropertyChanged();
            }, 10, Animation.TotalFrames(10, HoverAnimation), oldval, value).SetEnd(() =>
            {
                AnimationHover = false;
                AnimationImageHover = false;
            }));
        }

        internal override void Click()
        {
            if (Config.HasAnimation(nameof(Table)))
            {
                ThreadClick?.Dispose();
                AnimationClickValue = 0;
                AnimationClick = true;
                ThreadClick = new AnimationTask(new AnimationLoopConfig(PARENT.PARENT, () =>
                {
                    if (AnimationClickValue > 0.6) AnimationClickValue = AnimationClickValue.Calculate(0.04F);
                    else AnimationClickValue += AnimationClickValue = AnimationClickValue.Calculate(0.1F);
                    if (AnimationClickValue > 1) { AnimationClickValue = 0F; return false; }
                    OnPropertyChanged();
                    return true;
                }, 50).SetEnd(() =>
                {
                    AnimationClick = false;
                    OnPropertyChanged();
                }));
            }
        }

        #region 加载动画

        AnimationTask? ThreadLoading;

        #endregion

        #endregion
    }
}