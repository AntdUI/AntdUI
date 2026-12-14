// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Drawing;

namespace AntdUI
{
    /// <summary>
    /// 一张图的数据与配置：标题、两条轴、若干折线、若干注释、选择十字线。
    /// </summary>
    public class AxisModel
    {
        public AxisModel()
        {
            XAxis = new AxisOption();
            YAxis = new AxisOption();
            Series = new List<AxisSeries>();
            Annotations = new List<AxisAnnotation>();
            Selection = new AxisSelection();
            ShowLegend = false;
            EmptyText = "暂无数据";
            ShowCrosshair = true;
        }

        public string Title { get; set; } = string.Empty;

        public Font? TitleFont { get; set; }

        public Color? TitleColor { get; set; }

        public AxisOption XAxis { get; private set; }

        public AxisOption YAxis { get; private set; }

        public List<AxisSeries> Series { get; private set; }

        public List<AxisAnnotation> Annotations { get; private set; }

        public AxisSelection Selection { get; private set; }

        /// <summary>是否显示图例（默认关，工程图多用注释直接标在线上）。</summary>
        public bool ShowLegend { get; set; }

        /// <summary>图例所在的角（默认右上）。</summary>
        public AxisCorner LegendCorner { get; set; } = AxisCorner.TopRight;

        /// <summary>鼠标跟随十字线。</summary>
        public bool ShowCrosshair { get; set; }

        /// <summary>鼠标读数框的位置（默认跟随鼠标）。</summary>
        public AxisReadoutPosition ReadoutPosition { get; set; } = AxisReadoutPosition.Follow;

        /// <summary>没有数据时的提示文字。</summary>
        public string EmptyText { get; set; }

        /// <summary>加一条折线。</summary>
        public AxisSeries AddLine(string name, double[] xs, double[] ys, Color color)
        {
            var series = new AxisSeries(name, xs, ys, color);
            Series.Add(series);
            return series;
        }

        /// <summary>加一条折线（颜色按调色板顺序取）。</summary>
        public AxisSeries AddLine(string name, double[] xs, double[] ys)
        {
            return AddLine(name, xs, ys, Color.Empty);
        }

        /// <summary>加一条文字注释。</summary>
        public AxisAnnotation AddText(string text, double x, double y)
        {
            var annotation = new AxisAnnotation(text, x, y);
            Annotations.Add(annotation);
            return annotation;
        }

        public void Clear()
        {
            Series.Clear();
            Annotations.Clear();
            Selection.Hide();
        }
    }
}
