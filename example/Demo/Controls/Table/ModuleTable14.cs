// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using AntdUI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable14 : UserControl
    {
        readonly AntdUI.BaseForm form;
        readonly List<FlashRowItem> data;

        public ModuleTable14(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name").SetFixed().SetWidth(140).SetStyle(null, AntdUI.Style.Db.Primary),
                new AntdUI.Column("dept", "部门").SetTitle("部门", "Table.Column.dept"),
                new AntdUI.Column("score", "评分").SetTitle("评分", "Table.Column.score").SetWidth(110).SetAlign(),
                new AntdUI.Column("status", "状态").SetTitle("状态", "Table.Column.status").SetWidth(120).SetAlign()
            };

            data = CreateData();
            table1.DataSource = data;
            table1.RowFlashAnimation = new TableFlashFocusPulse();

            selectAnimation.Items.AddRange(new AntdUI.SelectItem[] {
                new AntdUI.SelectItem("pulse").SetText("呼吸边框", "Table.dFlash.pulse"),
                new AntdUI.SelectItem("ripple").SetText("涟漪扩散", "Table.dFlash.ripple"),
                new AntdUI.SelectItem("sweep").SetText("高光扫过", "Table.dFlash.sweep"),
                new AntdUI.SelectItem("tint").SetText("背景强调", "Table.dFlash.tint"),
                new AntdUI.SelectItem("spotlight").SetText("自定义：聚光灯", "Table.dFlash.spotlight"),
                new AntdUI.SelectItem("default").SetText("默认闪烁（基础）", "Table.dFlash.default")
            });
            selectAnimation.SelectedIndex = 0;
        }

        static List<FlashRowItem> CreateData()
        {
            string[] names = {
                AntdUI.Localization.Get("Table.Data.Name1", "John Brown"),
                AntdUI.Localization.Get("Table.Data.Name2", "Jim Green"),
                AntdUI.Localization.Get("Table.Data.Name3", "Joe Black")
            };
            string[] depts = {
                AntdUI.Localization.Get("Table.dFlash.dept1", "研发部"),
                AntdUI.Localization.Get("Table.dFlash.dept2", "设计部"),
                AntdUI.Localization.Get("Table.dFlash.dept3", "产品部"),
                AntdUI.Localization.Get("Table.dFlash.dept4", "运营部"),
                AntdUI.Localization.Get("Table.dFlash.dept5", "市场部")
            };
            AntdUI.TState[] states = { AntdUI.TState.Success, AntdUI.TState.Processing, AntdUI.TState.Warn, AntdUI.TState.Default };
            string[] stateTexts = {
                AntdUI.Localization.Get("Table.Data.Online", "在线"),
                AntdUI.Localization.Get("Table.Data.Online.Processing", "处置中"),
                AntdUI.Localization.Get("Table.Data.Online.Warn", "离开"),
                AntdUI.Localization.Get("Table.Data.Online.Default", "常规")
            };
            var list = new List<FlashRowItem>(60);
            var random = new Random(2026);
            for (int i = 0; i < 60; i++)
            {
                int index = i % states.Length;
                list.Add(new FlashRowItem
                {
                    name = names[i % names.Length] + (i + 1),
                    dept = depts[i % depts.Length],
                    score = random.Next(60, 100),
                    status = new AntdUI.CellBadge(states[index], stateTexts[index])
                });
            }
            return list;
        }

        private void selectAnimation_SelectedValueChanged(object sender, AntdUI.ObjectNEventArgs e)
        {
            ApplyAnimation();
        }

        void ApplyAnimation()
        {
            switch (selectAnimation.SelectedValue as string)
            {
                case "ripple":
                    table1.RowFlashAnimation = new TableFlashFocusRipple { Origin = 0.12F, Strength = 0.26F };
                    break;
                case "sweep":
                    table1.RowFlashAnimation = new TableFlashFocusSweep { Strength = 0.32F };
                    break;
                case "tint":
                    table1.RowFlashAnimation = new TableFlashFocusTint { Strength = 0.22F };
                    break;
                case "spotlight":
                    table1.RowFlashAnimation = new SpotlightFlashFocus();
                    break;
                case "default":
                    table1.RowFlashAnimation = null;
                    break;
                case "pulse":
                default:
                    table1.RowFlashAnimation = new TableFlashFocusPulse();
                    break;
            }
            table1.Refresh();
        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            if (data.Count == 0) return;
            table1.SetSelected(Random.Shared.Next(data.Count), scroll: true, duration: 1600);
        }

        [TableRow]

        public partial class FlashRowItem
        {
            public string name { get; set; } = string.Empty;
            public string dept { get; set; } = string.Empty;
            public int score { get; set; }
            public AntdUI.CellBadge status { get; set; }
        }
    }

    internal static class FlashPath
    {
        public static Color Primary(TableFlashFocusArgs e) => Colour.Primary.Get(e.Table.ColorScheme, nameof(AntdUI.Table), e.Table.Name);

        public static GraphicsPath RoundRect(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0F)
            {
                path.AddRectangle(rect);
                return path;
            }
            float max = Math.Min(rect.Width, rect.Height) / 2F;
            if (radius > max) radius = max;
            float diameter = radius * 2F;
            var arc = new RectangleF(rect.X, rect.Y, diameter, diameter);
            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = rect.X;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// 呼吸边框动画示例
    /// </summary>
    public class TableFlashFocusPulse : AntdUI.TableFlashFocus
    {
        /// <summary>
        /// 描边宽度（逻辑像素）
        /// </summary>
        public float Thickness { get; set; } = 2F;

        /// <summary>
        /// 呼吸周期（毫秒）
        /// </summary>
        public int Speed { get; set; } = 600;

        /// <summary>
        /// 圆角（逻辑像素）
        /// </summary>
        public float Radius { get; set; } = 0F;

        /// <summary>
        /// 最小透明度 0~1
        /// </summary>
        public float MinAlpha { get; set; } = 0.35F;

        /// <summary>
        /// 是否绘制外发光
        /// </summary>
        public bool Glow { get; set; } = true;

        public override void Paint(TableFlashFocusArgs e)
        {
            float width = Thickness * e.Dpi;
            if (width <= 0F) return;
            var rect = e.Rect;
            float breath = Breath(e.Elapsed, Speed);
            float alpha = (MinAlpha + breath * (1F - MinAlpha)) * FadeOut(e.Progress, 0.85F);
            if (alpha <= 0.001F) return;
            var g = e.Canvas;
            var color = FlashPath.Primary(e);
            float radius = Radius * e.Dpi;
            //外发光
            if (Glow && width > 1F)
            {
                using (var path = FlashPath.RoundRect(rect, radius))
                    g.Draw(Alpha(color, alpha * 0.22F), width * 2.5F, path);
            }
            //焦点边框：内缩半个线宽，保证完整显示在行内
            float inset = width / 2F;
            var rect_read = new RectangleF(rect.X + inset, rect.Y + inset, rect.Width - width, rect.Height - width);
            if (rect_read.Width <= 0F || rect_read.Height <= 0F) return;
            using (var path = FlashPath.RoundRect(rect_read, radius))
                g.Draw(Alpha(color, alpha), width, path);
        }
    }

    /// <summary>
    /// 涟漪扩散动画示例
    /// </summary>
    public class TableFlashFocusRipple : AntdUI.TableFlashFocus
    {
        /// <summary>
        /// 扩散起点（行宽比例 0~1）
        /// </summary>
        public float Origin { get; set; } = 0.5F;

        /// <summary>
        /// 裁切圆角（逻辑像素）
        /// </summary>
        public float Radius { get; set; } = 0F;

        /// <summary>
        /// 填充强度 0~1
        /// </summary>
        public float Strength { get; set; } = 0.24F;

        /// <summary>
        /// 是否绘制外圈描边
        /// </summary>
        public bool Ring { get; set; } = true;

        public override void Paint(TableFlashFocusArgs e)
        {
            var rect = e.Rect;
            float progress = Clamp01(e.Progress);
            float ease = EaseOutCubic(progress);
            float alpha = 1F - progress;
            if (alpha <= 0.001F) return;
            float cx = rect.X + rect.Width * Clamp01(Origin), cy = rect.Y + rect.Height / 2F;
            float dx = Math.Max(cx - rect.Left, rect.Right - cx), dy = rect.Height / 2F;
            float radius = (float)Math.Sqrt(dx * dx + dy * dy) * ease;
            if (radius <= 0.01F) return;
            var g = e.Canvas;
            var color = FlashPath.Primary(e);
            var state = g.Save();
            GraphicsPath clip = null;
            try
            {
                if (Radius > 0F)
                {
                    clip = FlashPath.RoundRect(rect, Radius * e.Dpi);
                    g.SetClip(clip, CombineMode.Intersect);
                }
                else g.SetClip(rect, CombineMode.Intersect);
                var circle = new RectangleF(cx - radius, cy - radius, radius * 2F, radius * 2F);
                if (Strength > 0F) g.FillEllipse(Alpha(color, alpha * Strength), circle);
                if (Ring && radius > 1F)
                {
                    float ringWidth = Math.Max(1F, 1.5F * e.Dpi);
                    g.DrawEllipse(Alpha(color, alpha * 0.55F), ringWidth, circle);
                }
            }
            finally
            {
                clip?.Dispose();
                g.Restore(state);
            }
        }
    }

    /// <summary>
    /// 高光扫过动画示例
    /// </summary>
    public class TableFlashFocusSweep : AntdUI.TableFlashFocus
    {
        /// <summary>
        /// 光带宽度（行宽比例）
        /// </summary>
        public float BandWidth { get; set; } = 0.2F;

        /// <summary>
        /// 光带倾斜度（行高倍数）
        /// </summary>
        public float Slant { get; set; } = 0.7F;

        /// <summary>
        /// 高光强度 0~1
        /// </summary>
        public float Strength { get; set; } = 0.32F;

        /// <summary>
        /// 裁切圆角（逻辑像素）
        /// </summary>
        public float Radius { get; set; } = 0F;

        public override void Paint(TableFlashFocusArgs e)
        {
            var rect = e.Rect;
            float progress = Clamp01(e.Progress);
            if (progress <= 0F || progress >= 1F) return;
            float slant = rect.Height * Slant;
            float band = Math.Max(rect.Width * BandWidth, 24F * e.Dpi);
            float travel = rect.Width + band * 2F + slant * 2F;
            float x = rect.Left - band - slant + travel * progress;
            if (x > rect.Right) return;
            var g = e.Canvas;
            var color = FlashPath.Primary(e);
            var state = g.Save();
            GraphicsPath clip = null;
            try
            {
                if (Radius > 0F)
                {
                    clip = FlashPath.RoundRect(rect, Radius * e.Dpi);
                    g.SetClip(clip, CombineMode.Intersect);
                }
                else g.SetClip(rect, CombineMode.Intersect);
                var points = new PointF[]
                {
                    new PointF(x + slant, rect.Top),
                    new PointF(x + slant + band, rect.Top),
                    new PointF(x + band, rect.Bottom),
                    new PointF(x, rect.Bottom)
                };
                var brushRect = new RectangleF(x, rect.Top, band + slant, rect.Height);
                if (brushRect.Width <= 1F) return;
                using (var brush = new LinearGradientBrush(brushRect, Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal))
                {
                    var blend = new ColorBlend(4);
                    blend.Colors = new Color[]
                    {
                        Alpha(color, 0F),
                        Alpha(color, Strength * 0.75F),
                        Alpha(Mix(color, Color.White, 0.55F), Strength),
                        Alpha(color, 0F)
                    };
                    blend.Positions = new float[] { 0F, 0.38F, 0.56F, 1F };
                    brush.InterpolationColors = blend;
                    g.FillPolygon(brush, points);
                }
            }
            finally
            {
                clip?.Dispose();
                g.Restore(state);
            }
        }
    }

    /// <summary>
    /// 背景强调动画示例
    /// </summary>
    public class TableFlashFocusTint : AntdUI.TableFlashFocus
    {
        /// <summary>
        /// 强调强度 0~1
        /// </summary>
        public float Strength { get; set; } = 0.2F;

        /// <summary>
        /// 圆角（逻辑像素）
        /// </summary>
        public float Radius { get; set; } = 0F;

        /// <summary>
        /// 是否绘制左侧强调条
        /// </summary>
        public bool AccentBar { get; set; } = true;

        public override void Paint(TableFlashFocusArgs e)
        {
            var rect = e.Rect;
            float progress = Clamp01(e.Progress);
            float fade = progress < 0.12F ? EaseOutCubic(progress / 0.12F) : FadeOut(progress, 0.55F);
            if (fade <= 0.001F) return;
            var g = e.Canvas;
            var color = FlashPath.Primary(e);
            var state = g.Save();
            GraphicsPath clip = null;
            try
            {
                if (Radius > 0F)
                {
                    clip = FlashPath.RoundRect(rect, Radius * e.Dpi);
                    g.SetClip(clip, CombineMode.Intersect);
                }
                else g.SetClip(rect, CombineMode.Intersect);
                g.Fill(Alpha(color, fade * Strength), rect);
                if (AccentBar)
                {
                    float width = Math.Max(3F, 4F * e.Dpi);
                    g.Fill(Alpha(color, fade * 0.9F), new RectangleF(rect.X, rect.Y, width, rect.Height));
                }
            }
            finally
            {
                clip?.Dispose();
                g.Restore(state);
            }
        }
    }

    /// <summary>
    /// 自定义动画示例：移动的径向聚光灯 + 边框强调
    /// </summary>
    public class SpotlightFlashFocus : AntdUI.TableFlashFocus
    {
        public override void Paint(TableFlashFocusArgs e)
        {
            var rect = e.Rect;
            var g = e.Canvas;
            float progress = Clamp01(e.Progress);
            float fade = progress < 0.18F ? EaseOutCubic(progress / 0.18F) : FadeOut(progress, 0.5F);
            if (fade <= 0.001F) return;

            var color = FlashPath.Primary(e);
            var state = g.Save();
            try
            {
                g.SetClip(rect, CombineMode.Intersect);

                //移动的径向光斑
                float cx = rect.X + rect.Width * (0.12F + 0.76F * EaseOutCubic(progress));
                float cy = rect.Y + rect.Height / 2F;
                float radius = rect.Height * 2.4F;
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(cx - radius, cy - radius, radius * 2F, radius * 2F);
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Alpha(color, fade * 0.38F);
                        brush.SurroundColors = new Color[] { Alpha(color, 0F) };
                        g.Fill(brush, path);
                    }
                }

                //边框描边
                float width = Math.Max(1.5F, 1.5F * e.Dpi);
                g.Draw(Alpha(color, fade * 0.85F), width, rect);
            }
            finally
            {
                g.Restore(state);
            }
        }
    }
}
