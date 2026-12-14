// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using AntdUI;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AxisChartTest
{
    /// <summary>
    /// AxisChart 坐标图演示。
    ///
    /// 主示例是机械设计手册里的「普通 V 带选型图」：横轴计算功率 Pca、纵轴小带轮转速 n1，
    /// 双对数坐标下每种带型的适用区间近似一条平行斜线，正好体现数值坐标轴与优先数系刻度的用途。
    /// 另一张是线性坐标下的载荷-变形曲线。
    /// </summary>
    public class MainForm : AntdUI.Window
    {
        // 注释字体重用，避免每条注释各建一个 Font
        static readonly Font LabelFont = new Font("微软雅黑", 11f);
        static readonly Font LetterFont = new Font("微软雅黑", 15f);
        static readonly Font NoteFont = new Font("微软雅黑", 9f, FontStyle.Bold);

        readonly AntdUI.AxisChart chart;
        readonly AntdUI.Select selectMode;
        readonly AntdUI.Checkbox checkGrid;
        readonly AntdUI.Checkbox checkMinorGrid;
        readonly AntdUI.Checkbox checkZoom;
        readonly AntdUI.Checkbox checkLegend;
        readonly AntdUI.Label labelRead;

        bool loading;
        bool beltMode = true;

        public MainForm()
        {
            Text = "AxisChart 坐标图演示";
            ClientSize = new Size(1000, 740);
            MinimumSize = new Size(780, 580);
            StartPosition = FormStartPosition.CenterScreen;

            chart = new AntdUI.AxisChart
            {
                Dock = DockStyle.Fill,
                AllowSelect = true,
                EnableZoom = true,
                ShowCrosshair = true,
                ShowGrid = true,
                ShowMinorGrid = true,
                ShowLegend = false
            };
            chart.SelectionChanged += Chart_SelectionChanged;
            chart.PointPicked += Chart_PointPicked;

            labelRead = new AntdUI.Label
            {
                Dock = DockStyle.Bottom,
                Height = 38,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Text = "单击绘图区放置选择线，滚轮缩放，左键拖拽平移，双击复位"
            };

            var toolbar = new AntdUI.Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                Radius = 0,
                BackColor = Color.Transparent
            };

            var labelMode = new AntdUI.Label
            {
                Text = "示例",
                BackColor = Color.Transparent,
                Location = new Point(16, 18),
                Size = new Size(48, 24)
            };

            selectMode = new AntdUI.Select
            {
                Location = new Point(68, 12),
                Size = new Size(210, 32)
            };
            selectMode.Items.Add("普通 V 带选型图（双对数）");
            selectMode.Items.Add("载荷-变形曲线（线性）");
            selectMode.SelectedIndexChanged += SelectMode_SelectedIndexChanged;

            checkGrid = new AntdUI.Checkbox
            {
                Text = "网格",
                Checked = true,
                BackColor = Color.Transparent,
                Location = new Point(300, 14),
                Size = new Size(66, 28)
            };
            checkGrid.CheckedChanged += (s, e) => chart.ShowGrid = e.Value;

            checkMinorGrid = new AntdUI.Checkbox
            {
                Text = "次网格",
                Checked = true,
                BackColor = Color.Transparent,
                Location = new Point(370, 14),
                Size = new Size(84, 28)
            };
            checkMinorGrid.CheckedChanged += (s, e) => chart.ShowMinorGrid = e.Value;

            checkZoom = new AntdUI.Checkbox
            {
                Text = "滚轮缩放",
                Checked = true,
                BackColor = Color.Transparent,
                Location = new Point(458, 14),
                Size = new Size(98, 28)
            };
            checkZoom.CheckedChanged += (s, e) => chart.EnableZoom = e.Value;

            checkLegend = new AntdUI.Checkbox
            {
                Text = "图例左下",
                BackColor = Color.Transparent,
                Location = new Point(782, 14),
                Size = new Size(104, 28)
            };
            checkLegend.CheckedChanged += (s, e) =>
                chart.LegendCorner = e.Value ? AxisCorner.BottomLeft : AxisCorner.TopRight;

            var buttonReset = new AntdUI.Button
            {
                Text = "复位视图",
                Location = new Point(568, 12),
                Size = new Size(92, 32)
            };
            buttonReset.Click += (s, e) => chart.ResetView();

            var buttonExport = new AntdUI.Button
            {
                Text = "导出 PNG",
                Type = TTypeMini.Primary,
                Location = new Point(668, 12),
                Size = new Size(104, 32)
            };
            buttonExport.Click += ButtonExport_Click;

            toolbar.Controls.Add(labelMode);
            toolbar.Controls.Add(selectMode);
            toolbar.Controls.Add(checkGrid);
            toolbar.Controls.Add(checkMinorGrid);
            toolbar.Controls.Add(checkZoom);
            toolbar.Controls.Add(checkLegend);
            toolbar.Controls.Add(buttonReset);
            toolbar.Controls.Add(buttonExport);

            var header = new AntdUI.PageHeader
            {
                Dock = DockStyle.Top,
                Height = 62,
                ShowButton = true,
                Text = "AxisChart 坐标图演示",
                SubText = "数值坐标轴 · 线性 / 对数 · 优先数系刻度 · 旋转注释 · 选择十字线 · 图例/读数框避让"
            };

            Controls.Add(chart);
            Controls.Add(labelRead);
            Controls.Add(toolbar);
            Controls.Add(header);

            loading = true;
            selectMode.SelectedIndex = 0;
            loading = false;
            LoadBeltChart();
        }

        #region 示例数据

        /// <summary>
        /// 普通 V 带选型图：横轴计算功率 Pca(kW)，纵轴小带轮转速 n1(r/min)，双对数。
        ///
        /// 实线是各带型的适用区间，灰色虚线是相邻带型之间按基准直径 dd1 划分的过渡边界，
        /// 数据取自机械设计手册的选型线图。双对数下每种带型近似一条斜率相同的直线，
        /// 所以纵向必须拉开一个数量级左右才看得清，这也是这张图为什么适合用对数坐标。
        /// </summary>
        void LoadBeltChart()
        {
            beltMode = true;
            chart.Clear();
            chart.Text = "普通V带选型";
            chart.ShowLegend = false;

            AxisOption x = chart.XAxis;
            AxisOption y = chart.YAxis;

            x.Scale = AxisScale.Log10;
            y.Scale = AxisScale.Log10;
            x.SetLimits(0.8, 250);
            y.SetLimits(100, 5000);
            x.Ticks = null;
            y.Ticks = null;
            x.TickSeries = PreferredNumberSeries.R10;
            y.TickSeries = PreferredNumberSeries.R10;
            x.NumberFormat = "0.###";
            y.NumberFormat = "0";
            x.Title = "计算功率 Pca/kW";
            y.Title = "小带轮转速 n1(r/min)";

            var belts = new[]
            {
                new Belt("Zxu", new[] { 0.8, 3.6, 3.97 }, new[] { 598.5, 3174.0, 3946.0 }, Color.FromArgb(100, 100, 100)),
                new Belt("ZA", new[] { 0.8, 5.0, 5.74 }, new[] { 370.0, 2596.0, 3816.3 }, Color.FromArgb(40, 167, 69)),
                new Belt("Axu", new[] { 0.8, 7.96, 8.71 }, new[] { 158.3, 2028.0, 3094.5 }, Color.FromArgb(100, 100, 100)),
                new Belt("AB", new[] { 0.985, 10.08, 11.33 }, new[] { 100.0, 1295.55, 2339.5 }, Color.FromArgb(138, 43, 226)),
                new Belt("Bxu", new[] { 1.641, 13.85, 15.247 }, new[] { 100.0, 1079.0, 1967.0 }, Color.FromArgb(100, 100, 100)),
                new Belt("BC", new[] { 2.897, 19.915, 21.242 }, new[] { 100.0, 942.37, 1331.51 }, Color.FromArgb(255, 165, 0)),
                new Belt("CD", new[] { 8.184, 40.747, 43.04 }, new[] { 100.0, 668.35, 919.34 }, Color.FromArgb(220, 20, 60)),
                new Belt("Dxun", new[] { 21.684, 96.677 }, new[] { 100.0, 601.49 }, Color.FromArgb(100, 100, 100)),
                new Belt("DE", new[] { 50.2, 179.23 }, new[] { 100, 503.32 }, Color.FromArgb(0, 120, 215))
            };

            foreach (Belt belt in belts)
            {
                AxisSeries series = chart.AddLine(belt.Name, belt.P, belt.N1, belt.Color);
                series.LineWidth = 2f;
                series.LineStyle = belt.Name.EndsWith("xu") ? DashStyle.Dash : DashStyle.Solid;
                series.ShowMarkers = true;
                series.MarkerShape = MarkerShape.Circle;
                series.MarkerSize = 3.5f;
            }

            // 基准直径 dd1 推荐范围，沿选型线 -45° 排布
            AddText("dd1=50~71mm", 1.6, 1600, -45, LabelFont, null);
            AddText("dd1=80~100mm", 2, 1250, -45, LabelFont, null);
            AddText("dd1=75~100mm", 3, 850, -45, LabelFont, null);
            AddText("dd1=112~140mm", 4.2, 600, -45, LabelFont, null);
            AddText("dd1=125~140mm", 5.8, 480, -45, LabelFont, null);
            AddText("dd1=160~200mm", 7, 350, -45, LabelFont, null);
            AddText("dd1=200~315mm", 13, 225, -45, LabelFont, null);
            AddText("dd1=355~400mm", 31.5, 200, -45, LabelFont, null);
            AddText("dd1=450~500mm", 70, 200, -50, LabelFont, null);

            // 带型代号（A 原本压在设计点上、B 原本被读数框盖住，各自挪到了空处）
            AddText("Z", 3, 3200, 0, LetterFont, Color.FromArgb(40, 167, 69));
            AddText("A", 5, 1800, 0, LetterFont, Color.FromArgb(138, 43, 226));
            AddText("B", 13, 1300, 0, LetterFont, Color.FromArgb(255, 165, 0));
            AddText("C", 20, 500, 0, LetterFont, Color.FromArgb(220, 20, 60));
            AddText("D", 50, 400, 0, LetterFont, Color.FromArgb(0, 120, 215));
            AddText("E", 160, 250, 0, LetterFont, Color.FromArgb(102, 250, 102));

            // 设计点：Pca = 5 kW，n1 = 1500 r/min，落在 Z/A 的交界附近
            chart.Selection.LabelFormat = "Pca = {0} kW\r\nn1 = {1} r/min";
            chart.Selection.LabelOffset = new Point(14, 20);
            chart.Selection.Set(5.0, 1500);

            chart.ResetView();
            UpdateRead(chart.Selection.X, chart.Selection.Y);
        }

        /// <summary>线性坐标：两种试件在拉伸过程中的载荷-变形曲线。</summary>
        void LoadLinearChart()
        {
            beltMode = false;
            chart.Clear();
            chart.Text = "载荷-变形曲线";
            chart.ShowLegend = true;

            AxisOption x = chart.XAxis;
            AxisOption y = chart.YAxis;

            x.Scale = AxisScale.Linear;
            y.Scale = AxisScale.Linear;
            x.ClearLimits();
            y.ClearLimits();
            x.Ticks = null;
            y.Ticks = null;
            x.NumberFormat = "0.###";
            y.NumberFormat = "0.###";
            x.Title = "载荷 F/kN";
            y.Title = "变形量 δ/mm";

            var a = chart.AddLine("Q235 试件",
                new double[] { 0, 5, 10, 15, 20, 25 },
                new double[] { 0, 0.45, 0.90, 1.90, 2.90, 3.90 },
                chart.Theme.SeriesPalette[0]);
            a.LineWidth = 2f;
            a.ShowMarkers = true;
            a.MarkerShape = MarkerShape.Circle;
            a.MarkerSize = 5f;

            var b = chart.AddLine("45 钢试件",
                new double[] { 0, 5, 10, 15, 20, 25 },
                new double[] { 0, 0.30, 0.60, 0.90, 1.20, 1.50 },
                chart.Theme.SeriesPalette[1]);
            b.LineWidth = 2f;
            b.LineStyle = DashStyle.Dash;
            b.ShowMarkers = true;
            b.MarkerShape = MarkerShape.Square;
            b.MarkerSize = 5f;

            // Q235 在 10 kN 附近屈服，之后同样的载荷下变形明显变大（斜率变缓）
            AxisAnnotation note = AddText("屈服点 F≈10 kN", 10, 0.90, 0, NoteFont, Color.FromArgb(255, 77, 79));
            note.OffsetX = -8;
            note.OffsetY = -14;
            note.Alignment = ContentAlignment.MiddleRight;

            chart.Selection.LabelFormat = "F = {0} kN\r\nδ = {1} mm";
            chart.Selection.LabelOffset = new Point(14, 20);
            chart.Selection.Set(20, 2.90);

            chart.ResetView();
            UpdateRead(chart.Selection.X, chart.Selection.Y);
        }

        AxisAnnotation AddText(string text, double x, double y, float rotation, Font font, Color? color)
        {
            AxisAnnotation annotation = chart.AddText(text, x, y);
            annotation.Rotation = rotation;
            annotation.Font = font;
            if (color.HasValue) annotation.Color = color.Value;
            return annotation;
        }

        sealed class Belt
        {
            public Belt(string name, double[] p, double[] n1, Color color)
            {
                Name = name;
                P = p;
                N1 = n1;
                Color = color;
            }

            public string Name { get; }
            public double[] P { get; }
            public double[] N1 { get; }
            public Color Color { get; }
        }

        #endregion

        #region 交互

        void SelectMode_SelectedIndexChanged(object? sender, IntEventArgs e)
        {
            if (loading) return;
            if (e.Value == 1) LoadLinearChart();
            else LoadBeltChart();
        }

        void Chart_SelectionChanged(object? sender, AxisSelectionEventArgs e)
        {
            UpdateRead(e.X, e.Y);
        }

        void Chart_PointPicked(object? sender, AxisPickEventArgs e)
        {
            if (e.Series == null) return;
            labelRead.Text = string.Format("命中曲线 {0} 第 {1} 点：{2}",
                e.Series.Name, e.PointIndex + 1, Describe(e.X, e.Y));
        }

        void UpdateRead(double x, double y)
        {
            labelRead.Text = "选择：" + Describe(x, y) + "　　（滚轮缩放，Ctrl / Shift 只缩单轴，拖拽平移，双击复位）";
        }

        string Describe(double x, double y)
        {
            if (beltMode)
                return string.Format("Pca = {0} kW    n1 = {1} r/min",
                    chart.XAxis.Format(x), chart.YAxis.Format(y));
            return string.Format("F = {0} kN    δ = {1} mm",
                chart.XAxis.Format(x), chart.YAxis.Format(y));
        }

        void ButtonExport_Click(object? sender, EventArgs e)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "PNG 图片|*.png";
                dialog.FileName = "axis-chart.png";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                chart.SaveImage(dialog.FileName, chart.Width, chart.Height, 2f);
                AntdUI.Message.success(this, "已导出：" + dialog.FileName);
            }
        }

        #endregion
    }
}
