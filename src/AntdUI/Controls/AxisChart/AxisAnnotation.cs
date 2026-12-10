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
    /// 文字注释（数据坐标定位）。支持旋转，例如 -45° 的「d1=50~71mm」标注。
    /// </summary>
    public class AxisAnnotation
    {
        public AxisAnnotation()
        {
            Rotation = 0f;
            Alignment = ContentAlignment.MiddleCenter;
            Padding = 4;
            CornerRadius = 3;
            Visible = true;
        }

        public AxisAnnotation(string text, double x, double y) : this()
        {
            Text = text;
            X = x;
            Y = y;
        }

        /// <summary>注释文字，支持 \r\n 换行。</summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>锚点 X（真实数据值）。</summary>
        public double X { get; set; }

        /// <summary>锚点 Y（真实数据值）。</summary>
        public double Y { get; set; }

        /// <summary>文字颜色，null 用主题文字色。</summary>
        public Color? Color { get; set; }

        /// <summary>字体，null 用主题注释字体。</summary>
        public Font? Font { get; set; }

        /// <summary>旋转角度（顺时针为正），如 -45。</summary>
        public float Rotation { get; set; }

        /// <summary>锚点相对文字框的对齐方式。</summary>
        public ContentAlignment Alignment { get; set; }

        /// <summary>背景色，null 为无背景。</summary>
        public Color? BackColor { get; set; }

        /// <summary>边框色，null 为无边框。</summary>
        public Color? BorderColor { get; set; }

        /// <summary>背景内边距（像素）。</summary>
        public int Padding { get; set; }

        /// <summary>背景圆角半径（像素）。</summary>
        public int CornerRadius { get; set; }

        /// <summary>像素偏移（正数向右/向下）。</summary>
        public float OffsetX { get; set; }

        public float OffsetY { get; set; }

        public bool Visible { get; set; }

        /// <summary>业务对象。</summary>
        public object? Tag { get; set; }

        public AxisAnnotation SetStyle(Color color, float fontSize, FontStyle style = FontStyle.Regular)
        {
            Color = color;
            Font = new Font("微软雅黑", fontSize, style);
            return this;
        }

        public AxisAnnotation SetRotation(float degrees)
        {
            Rotation = degrees;
            return this;
        }
    }
}
