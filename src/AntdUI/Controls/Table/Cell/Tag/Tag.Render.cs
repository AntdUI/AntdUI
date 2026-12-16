// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;

namespace AntdUI
{
    partial class CellTag
    {
        public override void PaintBack(Canvas g) { }

        public override void Paint(Canvas g, Font font, bool enable, SolidBrush fore)
        {
            using (var path = Rect.RoundPath(6))
            {
                #region 绘制背景

                GetColors(out var _fore, out var _back, out var _bor, out var showBorder);

                if (_back.A > 0) g.Fill(_back, path);

                if (showBorder && borderWidth > 0) g.DrawBorder(_bor, borderWidth * g.Dpi, path);

                #endregion

                g.DrawText(Text, font, _fore, Rect, Table.StringFormat(ColumnAlign.Center));
            }
        }

        void GetColors(out Color _fore, out Color _back, out Color _bor, out bool showBorder)
        {
            var scheme = PARENT.PARENT.ColorScheme;
            var name = PARENT.PARENT.Name;
            if (color.HasValue)
            {
                var c = color.Value;
                if (variant == TVariantTag.Solid)
                {
                    _back = c;
                    _bor = c;
                    _fore = c.ColorMode() ? System.Drawing.Color.Black : System.Drawing.Color.White;
                }
                else
                {
                    var hsl = c.ToHSL();
                    hsl.l = .95F;
                    _back = hsl.HSLToColor();
                    _fore = c;
                    _bor = c;
                }
                showBorder = variant == TVariantTag.Outlined;
            }
            else
            {
                Color strong, border;
                switch (Type)
                {
                    case TTypeMini.Error:
                        _back = Colour.ErrorBg.Get(scheme, nameof(Tag), name);
                        strong = Colour.Error.Get(scheme, nameof(Tag), name);
                        border = Colour.ErrorBorder.Get(scheme, nameof(Tag), name);
                        break;
                    case TTypeMini.Success:
                        _back = Colour.SuccessBg.Get(scheme, nameof(Tag), name);
                        strong = Colour.Success.Get(scheme, nameof(Tag), name);
                        border = Colour.SuccessBorder.Get(scheme, nameof(Tag), name);
                        break;
                    case TTypeMini.Info:
                        _back = Colour.InfoBg.Get(scheme, nameof(Tag), name);
                        strong = Colour.Info.Get(scheme, nameof(Tag), name);
                        border = Colour.InfoBorder.Get(scheme, nameof(Tag), name);
                        break;
                    case TTypeMini.Warn:
                        _back = Colour.WarningBg.Get(scheme, nameof(Tag), name);
                        strong = Colour.Warning.Get(scheme, nameof(Tag), name);
                        border = Colour.WarningBorder.Get(scheme, nameof(Tag), name);
                        break;
                    case TTypeMini.Primary:
                        _back = Colour.PrimaryBg.Get(scheme, nameof(Tag), name);
                        strong = Colour.Primary.Get(scheme, nameof(Tag), name);
                        border = Colour.PrimaryBorder.Get(scheme, nameof(Tag), name);
                        break;
                    case TTypeMini.Default:
                    default:
                        _back = Colour.TagDefaultBg.Get(scheme, nameof(Tag), name);
                        strong = Colour.TagDefaultColor.Get(scheme, nameof(Tag), name);
                        border = Colour.DefaultBorder.Get(scheme, nameof(Tag), name);
                        break;
                }
                if (variant == TVariantTag.Solid)
                {
                    if (Type == TTypeMini.Default)
                    {
                        _back = Colour.TextBase.Get(scheme, nameof(Tag), name);
                        _fore = Colour.BgBase.Get(scheme, nameof(Tag), name);
                    }
                    else
                    {
                        _back = strong;
                        _fore = GetSolidFore(Type, scheme, name);
                    }
                    _bor = _back;
                    showBorder = false;
                }
                else
                {
                    _fore = strong;
                    _bor = border;
                    showBorder = variant == TVariantTag.Outlined;
                }
            }
            if (Fore.HasValue) _fore = Fore.Value;
            if (Back.HasValue) _back = Back.Value;
        }

        Color GetSolidFore(TTypeMini type, TAMode scheme, string name)
        {
            switch (type)
            {
                case TTypeMini.Error: return Colour.ErrorColor.Get(scheme, nameof(Tag), name);
                case TTypeMini.Success: return Colour.SuccessColor.Get(scheme, nameof(Tag), name);
                case TTypeMini.Info: return Colour.InfoColor.Get(scheme, nameof(Tag), name);
                case TTypeMini.Warn: return Colour.WarningColor.Get(scheme, nameof(Tag), name);
                case TTypeMini.Primary:
                default: return Colour.PrimaryColor.Get(scheme, nameof(Tag), name);
            }
        }

        public override Size GetSize(Canvas g, Font font, TableGaps gap)
        {
            var size = g.MeasureText(Text, font);
            if (Gap.HasValue)
            {
                int sp = (int)(Gap.Value * g.Dpi);
                return new Size(size.Width + sp * 2, size.Height + sp);
            }
            else if (PARENT.PARENT.GapCell.HasValue)
            {
                int sp = (int)(PARENT.PARENT.GapCell.Value * g.Dpi);
                return new Size(size.Width + sp * 2, size.Height + sp);
            }
            else return new Size(size.Width + gap.x2, size.Height + gap.y);
        }

        public override void SetRect(Canvas g, Font font, Rectangle rect, Size size, int maxwidth, TableGaps gap)
        {
            Rect = new Rectangle(rect.X, rect.Y + (rect.Height - size.Height) / 2, rect.Width, size.Height);
        }
    }
}