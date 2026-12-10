// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Drawing;

namespace AntdUI
{
    /// <summary>
    /// 图主题。默认值就是 AntdUI 浅色配色（#1677FF 主色、#D9D9D9 描边、rgba(0,0,0,.88) 文字），
    /// 想跟随 AntdUI 当前主题（含暗色）请用 <see cref="CreateAntdUI"/>。
    /// </summary>
    public partial class AxisTheme
    {
        public AxisTheme()
        {
            Background = Color.White;
            PlotBackground = Color.White;
            TextColor = Color.FromArgb(224, 0, 0, 0);
            SecondaryTextColor = Color.FromArgb(166, 0, 0, 0);
            AxisColor = Color.FromArgb(217, 217, 217);
            GridColor = Color.FromArgb(242, 242, 242);
            MinorGridColor = Color.FromArgb(249, 249, 249);
            SelectionColor = Color.FromArgb(22, 119, 255);
            TooltipBackground = Color.White;
            TooltipBorder = Color.FromArgb(217, 217, 217);
            TooltipText = Color.FromArgb(224, 0, 0, 0);
            LegendBackground = Color.FromArgb(245, 255, 255, 255);
            Padding = 10;

            TitleFont = new Font("微软雅黑", 10.5f, FontStyle.Bold);
            AxisTitleFont = new Font("微软雅黑", 9f);
            TickFont = new Font("微软雅黑", 8f);
            AnnotationFont = new Font("微软雅黑", 9f);

            SeriesPalette = new[]
            {
                Color.FromArgb(22, 119, 255),
                Color.FromArgb(82, 196, 26),
                Color.FromArgb(250, 173, 20),
                Color.FromArgb(255, 77, 79),
                Color.FromArgb(114, 46, 209),
                Color.FromArgb(19, 194, 194),
                Color.FromArgb(235, 47, 150),
                Color.FromArgb(250, 140, 22)
            };
        }

        /// <summary>控件底色。</summary>
        public Color Background { get; set; }

        /// <summary>绘图区底色（一般与底色相同）。</summary>
        public Color PlotBackground { get; set; }

        public Color TextColor { get; set; }

        public Color SecondaryTextColor { get; set; }

        /// <summary>轴线颜色。</summary>
        public Color AxisColor { get; set; }

        /// <summary>主网格颜色。</summary>
        public Color GridColor { get; set; }

        /// <summary>次网格颜色。</summary>
        public Color MinorGridColor { get; set; }

        /// <summary>选择十字线颜色。</summary>
        public Color SelectionColor { get; set; }

        public Color TooltipBackground { get; set; }

        public Color TooltipBorder { get; set; }

        public Color TooltipText { get; set; }

        public Color LegendBackground { get; set; }

        /// <summary>四周留白（像素）。</summary>
        public int Padding { get; set; }

        public Font TitleFont { get; set; }

        public Font AxisTitleFont { get; set; }

        public Font TickFont { get; set; }

        public Font AnnotationFont { get; set; }

        /// <summary>未指定颜色时按顺序取的系列配色。</summary>
        public Color[] SeriesPalette { get; set; }

        /// <summary>释放本主题持有的字体（仅由创建方在确认自己拥有这些字体时调用）。</summary>
        internal void DisposeFonts()
        {
            TitleFont?.Dispose();
            AxisTitleFont?.Dispose();
            TickFont?.Dispose();
            AnnotationFont?.Dispose();
        }

        /// <summary>按序号取一个系列颜色。</summary>
        public Color GetSeriesColor(int index)
        {
            if (SeriesPalette == null || SeriesPalette.Length == 0) return SelectionColor;
            if (index < 0) index = 0;
            return SeriesPalette[index % SeriesPalette.Length];
        }

        /// <summary>不依赖 AntdUI 的默认主题（与 AntdUI 浅色观感一致）。</summary>
        public static AxisTheme CreateDefault()
        {
            return new AxisTheme();
        }

        /// <summary>暗色主题（不依赖 AntdUI）。</summary>
        public static AxisTheme CreateDark()
        {
            var theme = new AxisTheme();
            theme.Background = Color.FromArgb(20, 20, 20);
            theme.PlotBackground = Color.FromArgb(20, 20, 20);
            theme.TextColor = Color.FromArgb(217, 255, 255, 255);
            theme.SecondaryTextColor = Color.FromArgb(166, 255, 255, 255);
            theme.AxisColor = Color.FromArgb(66, 66, 66);
            theme.GridColor = Color.FromArgb(45, 255, 255, 255);
            theme.MinorGridColor = Color.FromArgb(22, 255, 255, 255);
            theme.SelectionColor = Color.FromArgb(22, 104, 220);
            theme.TooltipBackground = Color.FromArgb(30, 30, 30);
            theme.TooltipBorder = Color.FromArgb(66, 66, 66);
            theme.TooltipText = Color.FromArgb(217, 255, 255, 255);
            theme.LegendBackground = Color.FromArgb(200, 30, 30, 30);
            return theme;
        }

        /// <summary>两色混合（t=0 取 a，t=1 取 b）。</summary>
        internal static Color Mix(Color a, Color b, float t)
        {
            if (t < 0) t = 0;
            if (t > 1) t = 1;
            return Color.FromArgb(
                (int)Math.Round(a.A + (b.A - a.A) * t),
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }
    }
}
