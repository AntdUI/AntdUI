// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AntdUI
{
    /// <summary>
    /// x / y 选择十字线：画一条竖线、一条横线，交点画点，旁边显示读数。
    /// 可以代码里 Set(x, y) 指定，也可以鼠标点击、拖拽。
    /// </summary>
    public class AxisSelection
    {
        public AxisSelection()
        {
            Visible = false;
            ShowVertical = true;
            ShowHorizontal = true;
            ShowPoint = true;
            ShowLabel = true;
            LineWidth = 1.5f;
            LineStyle = DashStyle.Dash;
            PointRadius = 4.5f;
            Draggable = true;
            HitTolerance = 6;
            LabelOffset = new Point(12, -12);
            LabelFormat = "x = {0}\r\ny = {1}";
        }

        /// <summary>是否显示。</summary>
        public bool Visible { get; set; }

        /// <summary>选择的 X（真实数据值）。</summary>
        public double X { get; set; }

        /// <summary>选择的 Y（真实数据值）。</summary>
        public double Y { get; set; }

        /// <summary>是否画竖线。</summary>
        public bool ShowVertical { get; set; }

        /// <summary>是否画横线。</summary>
        public bool ShowHorizontal { get; set; }

        /// <summary>是否在交点画实心点。</summary>
        public bool ShowPoint { get; set; }

        /// <summary>是否在交点旁显示读数框。</summary>
        public bool ShowLabel { get; set; }

        /// <summary>线色，null 用主题主色。</summary>
        public Color? Color { get; set; }

        public float LineWidth { get; set; }

        public DashStyle LineStyle { get; set; }

        public float PointRadius { get; set; }

        /// <summary>是否允许鼠标拖拽这两条线。</summary>
        public bool Draggable { get; set; }

        /// <summary>拖拽命中容差（像素）。</summary>
        public int HitTolerance { get; set; }

        /// <summary>读数框相对交点的偏移（像素），负 y 表示在上方。</summary>
        public Point LabelOffset { get; set; }

        /// <summary>读数格式，{0}=X，{1}=Y。</summary>
        public string LabelFormat { get; set; }

        /// <summary>设置选择点。</summary>
        public void Set(double x, double y)
        {
            X = x;
            Y = y;
            Visible = true;
        }

        /// <summary>只移动竖线（X）。</summary>
        public void SetX(double x)
        {
            X = x;
            Visible = true;
        }

        /// <summary>只移动横线（Y）。</summary>
        public void SetY(double y)
        {
            Y = y;
            Visible = true;
        }

        public void Hide()
        {
            Visible = false;
        }
    }
}
