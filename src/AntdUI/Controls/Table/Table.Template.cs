// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AntdUI
{
    partial class Table
    {
        internal class RowList
        {
            Dictionary<int, RowTemplate> dir_index;
            Dictionary<int, RowTemplate> dir_index_r;
            Dictionary<object, RowTemplate> dir_r;
            public RowList(List<RowTemplate> data)
            {
                dir_index = new Dictionary<int, RowTemplate>(data.Count);
                dir_index_r = new Dictionary<int, RowTemplate>(data.Count);
                dir_r = new Dictionary<object, RowTemplate>(data.Count);
                foreach (var it in data)
                {
                    dir_index.Add(it.INDEX, it);
                    if (!dir_r.ContainsKey(it.RECORD)) dir_r.Add(it.RECORD, it);
                    if (dir_index_r.ContainsKey(it.INDEX_REAL)) continue;
                    dir_index_r.Add(it.INDEX_REAL, it);
                }
                List = data.ToArray();
            }
            public RowTemplate[] List { get; }

            public RowTemplate? this[int index]
            {
                get
                {
                    if (dir_index.TryGetValue(index, out var tmp)) return tmp;
                    return null;
                }
            }

            public RowTemplate? Real(int index)
            {
                if (dir_index_r.TryGetValue(index, out var tmp)) return tmp;
                return null;
            }
            public RowTemplate? Record(object record)
            {
                if (dir_r.TryGetValue(record, out var tmp)) return tmp;
                return null;
            }

            public Dictionary<int, object> RealDir()
            {
                var dir = new Dictionary<int, object>(List.Length);
                foreach (var it in List)
                {
                    if (it.Type == RowType.None && it.INDEX_REAL > -1 && !dir.ContainsKey(it.INDEX_REAL)) dir.Add(it.INDEX_REAL, it.RECORD);
                }
                return dir;
            }

            public RowTemplate First => List[0];

            public int HeaderHeight => List[0].Height;

            public int Length => List.Length;

            public void SetSelect(bool value)
            {
                foreach (var it in List) it.Select = value;
            }

            public void SetHover(int row)
            {
                for (int i = 0; i < List.Length; i++) List[i].hover = i == row;
            }

            public void HoverLeave()
            {
                foreach (var it in List) HoverLeave(it);
            }
            public int HoverLeave(CELLDB db)
            {
                int countmove = 0;
                for (int i = 1; i < List.Length; i++)
                {
                    var row = List[i];
                    if (row.INDEX == db.i_row)
                    {
                        if (db.cell is TCellSort sort)
                        {
                            sort.Hover = sort.Contains(db.x, db.y);
                            if (sort.Hover) countmove++;
                        }
                        List[i].Hover = true;
                    }
                    else HoverLeave(List[i]);
                }
                return countmove;
            }
            void HoverLeave(RowTemplate row)
            {
                row.Hover = false;
                foreach (var cel in row.cells)
                {
                    if (cel is TCellSort sort) sort.Hover = false;
                    else if (cel is Template template) ILeave(template);
                }
            }

            void ILeave(Template template)
            {
                foreach (var it in template.Value)
                {
                    if (it is CellLink btn) btn.ExtraMouseHover = false;
                    else if (it is CellCheckbox checkbox) checkbox.ExtraMouseHover = false;
                    else if (it is CellRadio radio) radio.ExtraMouseHover = false;
                    else if (it is CellSwitch _switch) _switch.ExtraMouseHover = false;
                }
            }
        }

        /// <summary>
        /// 行数据
        /// </summary>
        internal class RowTemplate : IROW
        {
            Table PARENT;
            public RowTemplate(Table table, CELL[] cell, int i, object record)
            {
                PARENT = table;
                cells = cell;
                RECORD = record;
                INDEX_REAL = i;
            }
            public RowTemplate(Table table, CELL[] cell, IRow data)
            {
                PARENT = table;
                cells = cell;
                RD = data;
                RECORD = data.record;
                INDEX_REAL = data.i;
                Depth = data.depth;
                CanExpand = data.can_expand;
                Expand = data.expand;
            }

            /// <summary>
            /// 内部判断脏渲染
            /// </summary>
            internal bool SHOW { get; set; }

            /// <summary>
            /// 行区域
            /// </summary>
            public Rectangle RECT { get; set; }

            /// <summary>
            /// 原始行数据
            /// </summary>
            public object RECORD { get; set; }

            /// <summary>
            /// 使能
            /// </summary>
            public bool ENABLE { get; set; } = true;

            public int INDEX { get; set; }

            public int INDEX_REAL { get; set; }

            /// <summary>
            /// 列数据
            /// </summary>
            public CELL[] cells { get; set; }

            /// <summary>
            /// 行高度
            /// </summary>
            public int Height { get; set; }

            /// <summary>
            /// 表类型
            /// </summary>
            public RowType Type { get; set; }

            public bool IsColumn => Type == RowType.Column;
            public bool IsOther => Type == RowType.None || Type == RowType.Summary;
            public bool IsSummary => Type == RowType.Summary;

            #region 悬浮状态

            internal bool hover = false;
            /// <summary>
            /// 是否移动
            /// </summary>
            internal bool Hover
            {
                get => hover;
                set
                {
                    if (hover == value) return;
                    hover = value;
                    if (SHOW && (PARENT.RowHoverBg ?? Colour.FillSecondary.Get(PARENT.ColorScheme, nameof(Table), PARENT.Name)).A > 0)
                    {
                        if (Config.HasAnimation(nameof(Table)) && PARENT.AnimationTime > 0)
                        {
                            ThreadHover?.Dispose();
                            AnimationHover = true;
                            ThreadHover = new AnimationTask(new AnimationFixedConfig(i =>
                            {
                                AnimationHoverValue = i;
                                PARENT.Invalidate();
                            }, 20, Animation.TotalFrames(20, PARENT.AnimationTime), value, AnimationType.Ball).SetEnd(() => AnimationHover = false));
                        }
                        else PARENT.Invalidate();
                    }
                }
            }

            internal bool Contains(int x, int y, bool sethover)
            {
                if (ENABLE)
                {
                    if (sethover)
                    {
                        if (CONTAINS(x, y))
                        {
                            Hover = true;
                            return true;
                        }
                        else
                        {
                            Hover = false;
                            return false;
                        }
                    }
                    return CONTAINS(x, y);
                }
                return false;
            }
            internal bool CONTAINS(int x, int y) => ENABLE && RECT.Contains(x, y);

            internal float AnimationHoverValue = 0;
            internal bool AnimationHover = false;
            internal AnimationTask? ThreadHover;

            public bool Select { get; set; }

            #endregion

            public bool CanExpand { get; set; }

            public bool Expand { get; set; }

            public int Depth { get; set; }

            public IRow? RD { get; set; }

            internal int INDEX_REAL_KEY { get; set; }
            internal Rectangle RectExpand { get; set; }
        }

        public interface IROW
        {
            /// <summary>
            /// 行区域
            /// </summary>
            Rectangle RECT { get; }

            /// <summary>
            /// 原始行数据
            /// </summary>
            object RECORD { get; }

            /// <summary>
            /// 使能
            /// </summary>
            bool ENABLE { get; }

            int INDEX { get; }

            int INDEX_REAL { get; }

            /// <summary>
            /// 列数据
            /// </summary>
            CELL[] cells { get; }

            /// <summary>
            /// 行高度
            /// </summary>
            int Height { get; }

            /// <summary>
            /// 表类型
            /// </summary>
            RowType Type { get; }

            bool IsColumn { get; }
            bool IsOther { get; }

            bool CanExpand { get; }

            bool Expand { get; }
        }

        #region 单元格

        /// <summary>
        /// 复选框
        /// </summary>
        class TCellCheck : CELL_CHECK
        {
            /// <summary>
            /// 复选框
            /// </summary>
            /// <param name="table">表格</param>
            /// <param name="column">表头</param>
            /// <param name="prop">反射</param>
            /// <param name="ov">行数据</param>
            /// <param name="value">值</param>
            public TCellCheck(Table table, ColumnCheck column, PropertyDescriptor? prop, object? ov, bool value, bool valint) : base(table, column, prop, ov, valint)
            {
                _checked = value;
                AnimationCheckValue = _checked ? 1F : 0F;
                NoTitle = column.NoTitle;
                AutoCheck = column.AutoCheck;
            }

            #region 属性

            #region 选中状态

            public bool AnimationCheck = false;
            public float AnimationCheckValue = 0;

            AnimationTask? ThreadCheck;

            bool _checked = false;
            [Description("选中状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
            public override bool Checked
            {
                get => _checked;
                set
                {
                    if (_checked == value) return;
                    _checked = value;
                    OnCheck();
                }
            }

            void OnCheck()
            {
                ThreadCheck?.Dispose();
                if (ROW.SHOW && PARENT.IsHandleCreated)
                {
                    if (Config.HasAnimation(nameof(Table)))
                    {
                        AnimationCheck = true;
                        ThreadCheck = new AnimationTask(new AnimationLinearFConfig(PARENT, i =>
                        {
                            AnimationCheckValue = i;
                            PARENT.Invalidate();
                            return true;
                        }, 20).SetValue(AnimationCheckValue, _checked, 0.2F).SetEnd(() => AnimationCheck = false));
                    }
                    else
                    {
                        AnimationCheckValue = _checked ? 1F : 0F;
                        PARENT.Invalidate();
                    }
                }
            }

            #endregion

            public bool NoTitle { get; set; }

            #endregion

            #region 布局

            public override void SetSize(Canvas g, Font font, Size font_size, Rectangle _rect, int ox, TableGaps gap)
            {
            }
            public void SetSize(Rectangle _rect, int check_size)
            {
                RECT = _rect;
                RECT_REAL = new Rectangle(_rect.X + (_rect.Width - check_size) / 2, _rect.Y + (_rect.Height - check_size) / 2, check_size, check_size);
            }

            public override Size GetSize(Canvas g, Font font, Size font_size, int width, TableGaps gap)
            {
                MinWidth = font_size.Width;
                return font_size;
            }

            #endregion

            #region 渲染

            public void Print(Canvas g, TAMode colorScheme, Font font, SolidBrush fore, bool enable)
            {
                using (var path = Helper.RoundPath(RECT_REAL, PARENT.check_radius))
                {
                    if (enable)
                    {
                        if (AnimationCheck)
                        {
                            g.Fill(Colour.BgBase.Get(colorScheme, nameof(Checkbox), PARENT.Name), path);

                            var alpha = 255 * AnimationCheckValue;

                            g.Fill(Helper.ToColor(alpha, Colour.Primary.Get(colorScheme, nameof(Checkbox), PARENT.Name)), path);
                            using (var brush = new Pen(Helper.ToColor(alpha, Colour.BgBase.Get(colorScheme, nameof(Checkbox), PARENT.Name)), PARENT.check_mark_width))
                            {
                                g.DrawLines(brush, PaintArrow(RECT_REAL));
                            }

                            if (Checked)
                            {
                                float max = RECT_REAL.Height + RECT_REAL.Height * AnimationCheckValue, alpha2 = 100 * (1F - AnimationCheckValue);
                                using (var brush = new SolidBrush(Helper.ToColor(alpha2, Colour.Primary.Get(colorScheme, nameof(Checkbox), PARENT.Name))))
                                {
                                    g.FillEllipse(brush, new RectangleF(RECT_REAL.X + (RECT_REAL.Width - max) / 2F, RECT_REAL.Y + (RECT_REAL.Height - max) / 2F, max, max));
                                }
                            }
                            g.Draw(Colour.Primary.Get(colorScheme, nameof(Checkbox), PARENT.Name), PARENT.check_border, path);
                        }
                        else if (Checked)
                        {
                            g.Fill(Colour.Primary.Get(colorScheme, nameof(Checkbox), PARENT.Name), path);
                            using (var brush = new Pen(Colour.BgBase.Get(colorScheme, nameof(Checkbox), PARENT.Name), PARENT.check_mark_width))
                            {
                                g.DrawLines(brush, PaintArrow(RECT_REAL));
                            }
                        }
                        else
                        {
                            g.Fill(Colour.BgBase.Get(colorScheme, nameof(Checkbox), PARENT.Name), path);
                            g.Draw(Colour.BorderColor.Get(colorScheme, nameof(Checkbox), PARENT.Name), PARENT.check_border, path);
                        }
                    }
                    else
                    {
                        g.Fill(Colour.FillQuaternary.Get(colorScheme, nameof(Checkbox), PARENT.Name), path);
                        if (Checked) g.DrawLines(Colour.TextQuaternary.Get(colorScheme, nameof(Checkbox), PARENT.Name), PARENT.check_mark_width, PaintArrow(RECT_REAL));
                        g.Draw(Colour.BorderColorDisable.Get(colorScheme, nameof(Checkbox), PARENT.Name), PARENT.check_border, path);
                    }
                }
            }

            #endregion

            public override string ToString() => Checked.ToString();
        }

        /// <summary>
        /// 单选框
        /// </summary>
        class TCellRadio : CELL_CHECK
        {
            /// <summary>
            /// 单选框
            /// </summary>
            /// <param name="table">表格</param>
            /// <param name="column">表头</param>
            /// <param name="prop">反射</param>
            /// <param name="ov">行数据</param>
            /// <param name="value">值</param>
            public TCellRadio(Table table, ColumnRadio column, PropertyDescriptor? prop, object? ov, bool value, bool valint) : base(table, column, prop, ov, valint)
            {
                _checked = value;
                AnimationCheckValue = _checked ? 1F : 0F;
                AutoCheck = column.AutoCheck;
            }

            #region 属性

            #region 选中状态

            public bool AnimationCheck = false;
            public float AnimationCheckValue = 0;

            AnimationTask? ThreadCheck;

            bool _checked = false;
            [Description("选中状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
            public override bool Checked
            {
                get => _checked;
                set
                {
                    if (_checked == value) return;
                    _checked = value;
                    OnCheck();
                }
            }

            void OnCheck()
            {
                ThreadCheck?.Dispose();
                if (ROW.SHOW && PARENT.IsHandleCreated)
                {
                    if (Config.HasAnimation(nameof(Table)))
                    {
                        AnimationCheck = true;
                        ThreadCheck = new AnimationTask(new AnimationLinearFConfig(PARENT, i =>
                        {
                            AnimationCheckValue = i;
                            PARENT.Invalidate();
                            return true;
                        }, 20).SetValue(AnimationCheckValue, _checked, 0.2F).SetEnd(() => AnimationCheck = false));
                    }
                    else
                    {
                        AnimationCheckValue = _checked ? 1F : 0F;
                        PARENT.Invalidate();
                    }
                }
            }

            #endregion

            #endregion

            #region 布局

            public override void SetSize(Canvas g, Font font, Size font_size, Rectangle _rect, int ox, TableGaps gap)
            {
            }
            public void SetSize(Rectangle _rect, int check_size)
            {
                RECT = _rect;
                RECT_REAL = new Rectangle(_rect.X + (_rect.Width - check_size) / 2, _rect.Y + (_rect.Height - check_size) / 2, check_size, check_size);
            }

            public override Size GetSize(Canvas g, Font font, Size font_size, int width, TableGaps gap)
            {
                MinWidth = font_size.Width;
                return font_size;
            }

            #endregion

            #region 渲染

            public void Print(Canvas g, TAMode colorScheme, Font font, SolidBrush fore, bool enable)
            {
                var dot_size = RECT_REAL.Height;
                if (enable)
                {
                    g.FillEllipse(Colour.BgBase.Get(colorScheme, nameof(Radio), PARENT.Name), RECT_REAL);
                    if (AnimationCheck)
                    {
                        float dot = dot_size * 0.3F;
                        using (var path = new GraphicsPath())
                        {
                            float dot_ant = dot_size - dot * AnimationCheckValue, dot_ant2 = dot_ant / 2F, alpha = 255 * AnimationCheckValue;
                            path.AddEllipse(RECT_REAL);
                            path.AddEllipse(new RectangleF(RECT_REAL.X + dot_ant2, RECT_REAL.Y + dot_ant2, RECT_REAL.Width - dot_ant, RECT_REAL.Height - dot_ant));
                            g.Fill(Helper.ToColor(alpha, Colour.Primary.Get(colorScheme, nameof(Radio), PARENT.Name)), path);
                        }
                        if (Checked)
                        {
                            float max = RECT_REAL.Height + RECT_REAL.Height * AnimationCheckValue, alpha2 = 100 * (1F - AnimationCheckValue);
                            g.FillEllipse(Helper.ToColor(alpha2, Colour.Primary.Get(colorScheme, nameof(Radio), PARENT.Name)), new RectangleF(RECT_REAL.X + (RECT_REAL.Width - max) / 2F, RECT_REAL.Y + (RECT_REAL.Height - max) / 2F, max, max));
                        }
                        g.DrawEllipse(Colour.Primary.Get(colorScheme, nameof(Radio), PARENT.Name), PARENT.check_border, RECT_REAL);
                    }
                    else if (Checked)
                    {
                        float dot = dot_size * 0.3F, dot2 = dot / 2F;
                        g.DrawEllipse(Color.FromArgb(250, Colour.Primary.Get(colorScheme, nameof(Radio), PARENT.Name)), dot, new RectangleF(RECT_REAL.X + dot2, RECT_REAL.Y + dot2, RECT_REAL.Width - dot, RECT_REAL.Height - dot));
                        g.DrawEllipse(Colour.Primary.Get(colorScheme, nameof(Radio), PARENT.Name), PARENT.check_border, RECT_REAL);
                    }
                    else g.DrawEllipse(Colour.BorderColor.Get(colorScheme, nameof(Radio), PARENT.Name), PARENT.check_border, RECT_REAL);
                }
                else
                {
                    g.FillEllipse(Colour.FillQuaternary.Get(colorScheme, nameof(Radio), PARENT.Name), RECT_REAL);
                    if (Checked)
                    {
                        float dot = dot_size / 2F, dot2 = dot / 2F;
                        g.FillEllipse(Colour.TextQuaternary.Get(colorScheme, nameof(Radio), PARENT.Name), new RectangleF(RECT_REAL.X + dot2, RECT_REAL.Y + dot2, RECT_REAL.Width - dot, RECT_REAL.Height - dot));
                    }
                    g.DrawEllipse(Colour.BorderColorDisable.Get(colorScheme, nameof(Radio), PARENT.Name), PARENT.check_border, RECT_REAL);
                }
            }

            #endregion

            public override string ToString() => Checked.ToString();
        }

        /// <summary>
        /// 开关
        /// </summary>
        class TCellSwitch : CELL_CHECK
        {
            /// <summary>
            /// 开关
            /// </summary>
            /// <param name="table">表格</param>
            /// <param name="column">表头</param>
            /// <param name="prop">反射</param>
            /// <param name="ov">行数据</param>
            /// <param name="value">值</param>
            public TCellSwitch(Table table, ColumnSwitch column, PropertyDescriptor? prop, object? ov, bool value, bool valint) : base(table, column, prop, ov, valint)
            {
                _checked = value;
                AnimationCheckValue = _checked ? 1F : 0F;
                AutoCheck = column.AutoCheck;
            }

            #region 属性

            #region 选中状态

            internal bool AnimationCheck = false;
            internal float AnimationCheckValue = 0;

            AnimationTask? ThreadCheck;

            bool _checked = false;
            [Description("选中状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
            public override bool Checked
            {
                get => _checked;
                set
                {
                    if (_checked == value) return;
                    _checked = value;
                    OnCheck();
                }
            }

            void OnCheck()
            {
                ThreadCheck?.Dispose();
                if (ROW.SHOW && PARENT.IsHandleCreated)
                {
                    if (Config.HasAnimation(nameof(Table)))
                    {
                        AnimationCheck = true;
                        ThreadCheck = new AnimationTask(new AnimationLinearFConfig(PARENT, i =>
                        {
                            AnimationCheckValue = i;
                            PARENT.Invalidate();
                            return true;
                        }, 10).SetValue(AnimationCheckValue, _checked, 0.1F).SetEnd(() => AnimationCheck = false));
                    }
                    else
                    {
                        AnimationCheckValue = _checked ? 1F : 0F;
                        PARENT.Invalidate();
                    }
                }
            }

            #endregion

            #region 悬浮

            AnimationTask? ThreadHover;
            internal float AnimationHoverValue = 0;
            internal bool AnimationHover = false;
            internal bool _mouseHover = false;
            internal bool ExtraMouseHover
            {
                get => _mouseHover;
                set
                {
                    if (_mouseHover == value) return;
                    _mouseHover = value;
                    if (ROW.SHOW && PARENT.IsHandleCreated && Config.HasAnimation(nameof(Table)))
                    {
                        ThreadHover?.Dispose();
                        AnimationHover = true;
                        ThreadHover = new AnimationTask(new AnimationLinearFConfig(PARENT, i =>
                        {
                            AnimationHoverValue = i;
                            PARENT.Invalidate();
                            return true;
                        }, 10).SetValue(AnimationHoverValue, value, 0.1F).SetEnd(() =>
                        {
                            AnimationHover = false;
                            PARENT.Invalidate();
                        }));
                    }
                    else AnimationHoverValue = 255;
                    PARENT.Invalidate();
                }
            }

            #endregion

            #region 加载中

            bool loading = false;
            public bool Loading
            {
                get => loading;
                set
                {
                    if (loading == value) return;
                    loading = value;
                    if (ROW.SHOW && PARENT.IsHandleCreated)
                    {
                        if (loading)
                        {
                            bool ProgState = false;
                            ThreadLoading = new AnimationTask(new AnimationLoopConfig(PARENT, () =>
                            {
                                if (ProgState)
                                {
                                    LineAngle = LineAngle.Calculate(9F);
                                    LineWidth = LineWidth.Calculate(0.6F);
                                    if (LineWidth > 75) ProgState = false;
                                }
                                else
                                {
                                    LineAngle = LineAngle.Calculate(9.6F);
                                    LineWidth = LineWidth.Calculate(-0.6F);
                                    if (LineWidth < 6) ProgState = true;
                                }
                                if (LineAngle >= 360) LineAngle = 0;
                                PARENT.Invalidate();
                                return true;
                            }, 10).SetPriority());
                        }
                        else ThreadLoading?.Dispose();
                    }
                    PARENT.Invalidate();
                }
            }

            AnimationTask? ThreadLoading;
            internal float LineWidth = 6, LineAngle = 0;

            #endregion

            #endregion

            #region 布局

            public override void SetSize(Canvas g, Font font, Size font_size, Rectangle _rect, int ox, TableGaps gap)
            {
            }

            public void SetSize(Rectangle _rect, int check_size)
            {
                int check_size2 = check_size * 2;
                RECT = _rect;
                RECT_REAL = new Rectangle(_rect.X + (_rect.Width - check_size2) / 2, _rect.Y + (_rect.Height - check_size) / 2, check_size2, check_size);
            }

            public override Size GetSize(Canvas g, Font font, Size font_size, int width, TableGaps gap)
            {
                MinWidth = font_size.Width;
                return font_size;
            }

            #endregion

            #region 渲染

            public void Print(Canvas g, TAMode colorScheme, Font font, SolidBrush fore, bool enable)
            {
                var name = PARENT.Name;
                var color = Colour.Primary.Get(colorScheme, nameof(Switch), name);
                using (var path = RECT_REAL.RoundPath(RECT_REAL.Height))
                {
                    using (var brush = new SolidBrush(Colour.TextQuaternary.Get(colorScheme, nameof(Switch), name)))
                    {
                        g.Fill(brush, path);
                        if (AnimationHover) g.Fill(Helper.ToColorN(AnimationHoverValue, brush.Color), path);
                        else if (ExtraMouseHover) g.Fill(brush, path);
                    }
                    int gap = (int)(2 * g.Dpi), gap2 = gap * 2;
                    if (AnimationCheck)
                    {
                        var alpha = 255 * AnimationCheckValue;
                        g.Fill(Helper.ToColor(alpha, color), path);
                        var dot_rect = new RectangleF(RECT_REAL.X + gap + (RECT_REAL.Width - RECT_REAL.Height) * AnimationCheckValue, RECT_REAL.Y + gap, RECT_REAL.Height - gap2, RECT_REAL.Height - gap2);
                        g.FillEllipse(enable ? Colour.SwitchHandleBg.Get(colorScheme, nameof(Switch), name) : Helper.ToColorN(0.65f, Colour.SwitchHandleBg.Get(colorScheme, nameof(Switch), name)), dot_rect);
                        if (loading) PaintLoading(g, RECT_REAL, dot_rect, gap, gap2, color);
                    }
                    else if (Checked)
                    {
                        if (enable) PaintChecked(g, colorScheme, name, RECT_REAL, path, gap, gap2, Colour.SwitchHandleBg.Get(colorScheme, nameof(Switch), name), color);
                        else PaintChecked(g, colorScheme, name, RECT_REAL, path, gap, gap2, Helper.ToColorN(0.8f, Colour.SwitchHandleBg.Get(colorScheme, nameof(Switch), name)), Helper.ToColorN(0.65f, color));
                    }
                    else
                    {
                        if (enable) PaintUnChecked(g, colorScheme, name, RECT_REAL, gap, gap2, Colour.SwitchHandleBg.Get(colorScheme, nameof(Switch), name), color);
                        else PaintUnChecked(g, colorScheme, name, RECT_REAL, gap, gap2, Helper.ToColorN(0.8f, Colour.SwitchHandleBg.Get(colorScheme, nameof(Switch), name)), Helper.ToColorN(0.65f, color));
                    }
                }
            }

            void PaintChecked(Canvas g, TAMode colorScheme, string name, Rectangle rect, GraphicsPath path, int gap, int gap2, Color handBg, Color color)
            {
                var colorhover = Colour.PrimaryHover.Get(colorScheme, nameof(Switch), name);
                g.Fill(color, path);
                if (AnimationHover) g.Fill(Helper.ToColorN(AnimationHoverValue, colorhover), path);
                else if (ExtraMouseHover) g.Fill(colorhover, path);
                var dot_rect = new RectangleF(rect.X + gap + rect.Width - rect.Height, rect.Y + gap, rect.Height - gap2, rect.Height - gap2);
                g.FillEllipse(handBg, dot_rect);
                if (loading) PaintLoading(g, rect, dot_rect, gap, gap2, color);
            }
            void PaintUnChecked(Canvas g, TAMode colorScheme, string name, Rectangle rect, int gap, int gap2, Color handBg, Color color)
            {
                var dot_rect = new RectangleF(rect.X + gap, rect.Y + gap, rect.Height - gap2, rect.Height - gap2);
                g.FillEllipse(handBg, dot_rect);
                if (loading) PaintLoading(g, rect, dot_rect, gap, gap2, color);
            }
            void PaintLoading(Canvas g, Rectangle rect, RectangleF dot_rect, int gap, int gap2, Color color)
            {
                var loading_rect = new RectangleF(dot_rect.X + gap, dot_rect.Y + gap, dot_rect.Height - gap2, dot_rect.Height - gap2);
                float size = rect.Height * .1F;
                using (var brush = new Pen(color, size))
                {
                    brush.StartCap = brush.EndCap = LineCap.Round;
                    g.DrawArc(brush, loading_rect, LineAngle, LineWidth * 3.6F);
                }
            }

            #endregion

            public override string ToString() => Checked.ToString();
        }

        abstract class CELL_CHECK : CELL
        {
            public CELL_CHECK(Table table, Column column, PropertyDescriptor? prop, object? ov, bool val_int) : base(table, column, prop, ov)
            {
                ValInt = val_int;
            }

            public abstract bool Checked { get; set; }
            public bool AutoCheck { get; set; }
            public bool ValInt { get; set; }
        }

        /// <summary>
        /// 拖拽手柄
        /// </summary>
        class TCellSort : CELL
        {
            /// <summary>
            /// 拖拽手柄
            /// </summary>
            /// <param name="table">表格</param>
            /// <param name="column">表头</param>
            public TCellSort(Table table, ColumnSort column) : base(table, column, null, null)
            { }

            #region 悬浮状态

            bool hover = false;
            /// <summary>
            /// 是否移动
            /// </summary>
            public bool Hover
            {
                get => hover;
                set
                {
                    if (hover == value) return;
                    hover = value;

                    if (Config.HasAnimation(nameof(Table)) && PARENT.AnimationTime > 0)
                    {
                        ThreadHover?.Dispose();
                        AnimationHover = true;
                        ThreadHover = new AnimationTask(new AnimationFixedConfig(i =>
                        {
                            AnimationHoverValue = i;
                            PARENT.Invalidate();
                        }, 20, Animation.TotalFrames(20, PARENT.AnimationTime), value, AnimationType.Ball).SetEnd(() => AnimationHover = false));
                    }
                    else PARENT.Invalidate();
                }
            }

            public bool Contains(int x, int y)
            {
                if (RECT_REAL.Contains(x, y))
                {
                    Hover = true;
                    return true;
                }
                else
                {
                    Hover = false;
                    return false;
                }
            }

            float AnimationHoverValue = 0;
            bool AnimationHover = false;
            AnimationTask? ThreadHover;

            #endregion

            #region 布局

            public Rectangle rect_ico;

            public override void SetSize(Canvas g, Font font, Size font_size, Rectangle _rect, int ox, TableGaps gap)
            {
            }

            public void SetSize(Rectangle _rect, int sort_size, int sort_ico_size)
            {
                RECT = _rect;
                RECT_REAL = new Rectangle(_rect.X + (_rect.Width - sort_size) / 2, _rect.Y + (_rect.Height - sort_size) / 2, sort_size, sort_size);
                rect_ico = new Rectangle(_rect.X + (_rect.Width - sort_ico_size) / 2, _rect.Y + (_rect.Height - sort_ico_size) / 2, sort_ico_size, sort_ico_size);
            }

            public override Size GetSize(Canvas g, Font font, Size font_size, int width, TableGaps gap)
            {
                MinWidth = font_size.Width;
                return font_size;
            }

            #endregion

            #region 渲染

            public void Print(Canvas g, TAMode colorScheme, Font font, SolidBrush fore, bool enable)
            {
                if (AnimationHover)
                {
                    using (var brush = new SolidBrush(Helper.ToColorN(AnimationHoverValue, Colour.FillTertiary.Get(colorScheme, nameof(Table), PARENT.Name))))
                    {
                        using (var path_sort = Helper.RoundPath(RECT_REAL, PARENT.check_radius))
                        {
                            g.Fill(brush, path_sort);
                        }
                    }
                }
                else if (Hover)
                {
                    using (var path_sort = Helper.RoundPath(RECT_REAL, PARENT.check_radius))
                    {
                        g.Fill(Colour.FillTertiary.Get(colorScheme, nameof(Table), PARENT.Name), path_sort);
                    }
                }
                g.Svg(SvgDb.IcoTableColumnSort, rect_ico, fore.Color);
            }

            #endregion
        }

        /// <summary>
        /// 普通文本
        /// </summary>
        class TCellText : CELL
        {
            /// <summary>
            /// 普通文本
            /// </summary>
            /// <param name="table">表格</param>
            /// <param name="column">表头</param>
            /// <param name="prop">反射</param>
            /// <param name="ov">行数据</param>
            /// <param name="txt">文本</param>
            public TCellText(Table table, Column column, PropertyDescriptor? prop, object? ov, object? txt) : base(table, column, prop, ov)
            {
                value = column.GetDisplayText(txt);
            }

            /// <summary>
            /// 值
            /// </summary>
            public string? value { get; set; }

            public void SetValue(object? txt) => value = COLUMN.GetDisplayText(txt);

            #region 布局

            public override void SetSize(Canvas g, Font font, Size font_size, Rectangle _rect, int ox, TableGaps gap)
            {
                RECT = _rect;
                RECT_REAL = new Rectangle(_rect.X + gap.x + ox, _rect.Y + gap.y, _rect.Width - gap.x2, _rect.Height - gap.y2);
            }

            public override Size GetSize(Canvas g, Font font, Size font_size, int width, TableGaps gap)
            {
                if (COLUMN.LineBreak)
                {
                    if (COLUMN.Width != null)
                    {
                        if (PARENT.tmpcol_width.TryGetValue(INDEX, out int w))
                        {
                            var size2 = g.MeasureText(value, font, w - gap.x2, FormatFlags.Center);
                            MinWidth = size2.Width;
                            return new Size(size2.Width + gap.x2, size2.Height);
                        }
                        else if (COLUMN.Width.EndsWith("%") && float.TryParse(COLUMN.Width.TrimEnd('%'), out var f))
                        {
                            var size2 = g.MeasureText(value, font, (int)Math.Ceiling(width * (f / 100F)) - gap.x2, FormatFlags.Center);
                            MinWidth = size2.Width;
                            return new Size(size2.Width + gap.x2, size2.Height);
                        }
                        else if (int.TryParse(COLUMN.Width, out var i))
                        {
                            var size2 = g.MeasureText(value, font, (int)Math.Ceiling(i * g.Dpi) - gap.x2, FormatFlags.Center);
                            MinWidth = size2.Width;
                            return new Size(size2.Width + gap.x2, size2.Height);
                        }
                        else
                        {
                            var size2 = g.MeasureText(value, font, width - gap.x2, FormatFlags.Center);
                            MinWidth = size2.Width;
                            return new Size(size2.Width + gap.x2, size2.Height);
                        }
                    }
                    else
                    {
                        var size = g.MeasureText(value, font, 0, FormatFlags.Center);
                        MinWidth = size.Width;
                        return new Size(size.Width + gap.x2, size.Height);
                    }
                }
                else
                {
                    var size = g.MeasureText(value, font);
                    MinWidth = size.Width;
                    return new Size(size.Width + gap.x2, size.Height);
                }
            }

            #endregion

            #region 渲染

            public void Print(Canvas g, TAMode colorScheme, Font font, SolidBrush fore, bool enable) => g.DrawText(value, font, fore, RECT_REAL, StringFormat(COLUMN));

            #endregion

            public override string? ToString() => value;
        }

        /// <summary>
        /// 图标文本
        /// </summary>
        class TCellSelect : CELL
        {
            /// <summary>
            /// 普通文本
            /// </summary>
            /// <param name="table">表格</param>
            /// <param name="column">表头</param>
            /// <param name="prop">反射</param>
            /// <param name="tag">行数据</param>
            public TCellSelect(Table table, ColumnSelect column, PropertyDescriptor? prop, object? ov, object? tag) : base(table, column, prop, ov)
            {
                COLUMN = column;
                foreach (SelectItem item in column.Items)
                {
                    if (item.Tag == tag || item.Tag.Equals(tag))
                    {
                        value = item;
                        break;
                    }
                }

            }

            public SelectItem? value { get; set; }
            public new ColumnSelect COLUMN { get; private set; }

            #region 布局

            Rectangle rect_icon, rect_text, rect_arrow;

            /// <summary>
            /// 图标尺寸（对齐 Input：read_height * IconRatio）
            /// </summary>
            int GetIconSize(int fontHeight)
            {
                if (value == null || COLUMN.CellType == SelectCellType.Text) return 0;
                if (value.Icon == null && value.IconSvg == null) return 0;
                return (int)(fontHeight * COLUMN.IconRatio);
            }
            /// <summary>
            /// 下拉箭头尺寸（对齐 Input rect_r：read_height * IconRatio）
            /// </summary>
            int GetArrowSize(int fontHeight) => COLUMN.ShowArrow ? (int)(fontHeight * COLUMN.IconRatio) : 0;

            public override void SetSize(Canvas g, Font font, Size font_size, Rectangle _rect, int ox, TableGaps gap)
            {
                if (value == null) return;//有机会未获取到有效标识

                RECT = _rect;
                RECT_REAL = new Rectangle(_rect.X + gap.x + ox, _rect.Y + gap.y, _rect.Width - gap.x2, _rect.Height - gap.y2);
                rect_icon = rect_text = rect_arrow = Rectangle.Empty;
                if (RECT_REAL.Width <= 0 || RECT_REAL.Height <= 0) return;

                // RECT_REAL 已内缩 gap.x 作为左右边距，内容直接在 RECT_REAL 内按 ColumnAlign 布局
                // 图标与文本、文本与箭头间距 = 字体高度 * IconGap
                int fontHeight = font_size.Height, sp = (int)(fontHeight * COLUMN.IconGap);
                int iconSize = GetIconSize(fontHeight), arrowSize = GetArrowSize(fontHeight);

                int textLeft = RECT_REAL.X;
                int textRight = RECT_REAL.Right;

                if (arrowSize > 0)
                {
                    rect_arrow = new Rectangle(RECT_REAL.Right - arrowSize, RECT_REAL.Y + (RECT_REAL.Height - arrowSize) / 2, arrowSize, arrowSize);
                    textRight = rect_arrow.X - sp;
                }

                bool showText = COLUMN.CellType != SelectCellType.Icon && !string.IsNullOrEmpty(value.Text);
                if (iconSize > 0)
                {
                    int iconY = RECT_REAL.Y + (RECT_REAL.Height - iconSize) / 2;
                    if (showText) rect_icon = new Rectangle(RECT_REAL.X, iconY, iconSize, iconSize);
                    else
                    {
                        // 仅图标：按 ColumnAlign 对齐（Left 贴 RECT_REAL.X，Center 居中于箭头前区域，Right 靠右）
                        int availWidth = Math.Max(iconSize, textRight - textLeft), iconX;
                        switch (COLUMN.Align)
                        {
                            case ColumnAlign.Center:
                                iconX = textLeft + (availWidth - iconSize) / 2;
                                break;
                            case ColumnAlign.Right:
                                iconX = textRight - iconSize;
                                break;
                            default:
                                iconX = textLeft;
                                break;
                        }
                        if (iconX < textLeft) iconX = textLeft;
                        rect_icon = new Rectangle(iconX, iconY, iconSize, iconSize);
                    }
                    if (showText) textLeft = rect_icon.Right + sp;
                }

                if (showText) rect_text = new Rectangle(textLeft, RECT_REAL.Y, Math.Max(0, textRight - textLeft), RECT_REAL.Height);
            }

            public override Size GetSize(Canvas g, Font font, Size font_size, int width, TableGaps gap)
            {
                if (value == null) return RECT.Size;
                int fontHeight = font_size.Height;
                int gap2 = gap.x2;
                int sp = (int)(fontHeight * COLUMN.IconGap), iconSize = GetIconSize(fontHeight), arrowSize = GetArrowSize(fontHeight);
                bool showIcon = iconSize > 0, showText = COLUMN.CellType != SelectCellType.Icon && !string.IsNullOrEmpty(value.Text);
                // 宽度只计 gap.x2 + 实际显示的内容（图标/文本/箭头及它们之间的 IconGap 间距）
                int contentExtra = showIcon ? iconSize : 0;
                if (showIcon && showText) contentExtra += sp;
                if (arrowSize > 0) contentExtra += ((showIcon || showText) ? sp : 0) + arrowSize;
                int fullExtra = gap2 + contentExtra;
                if (!showText)
                {
                    MinWidth = contentExtra;
                    return new Size(fullExtra, fontHeight);
                }
                if (COLUMN.LineBreak)
                {
                    if (COLUMN.Width != null)
                    {
                        if (PARENT.tmpcol_width.TryGetValue(INDEX, out int w))
                        {
                            var size2 = g.MeasureText(value.Text, font, w - gap2);
                            MinWidth = size2.Width + contentExtra;
                            return new Size(size2.Width + fullExtra, size2.Height);
                        }
                        else if (COLUMN.Width.EndsWith("%") && float.TryParse(COLUMN.Width.TrimEnd('%'), out var f))
                        {
                            var size2 = g.MeasureText(value.Text, font, (int)Math.Ceiling(width * (f / 100F)) - gap2);
                            MinWidth = size2.Width + contentExtra;
                            return new Size(size2.Width + fullExtra, size2.Height);
                        }
                        else if (int.TryParse(COLUMN.Width, out var i))
                        {
                            var size2 = g.MeasureText(value.Text, font, (int)Math.Ceiling(i * g.Dpi) - gap2);
                            MinWidth = size2.Width + contentExtra;
                            return new Size(size2.Width + fullExtra, size2.Height);
                        }
                    }
                }
                var size = g.MeasureText(value.Text, font);
                MinWidth = size.Width + contentExtra;
                return new Size(size.Width + fullExtra, size.Height);
            }

            #endregion

            #region 渲染

            public void Print(Canvas g, TAMode colorScheme, Font font, SolidBrush fore, bool enable)
            {
                if (value == null) return;
                var color = value.TagFore ?? PARENT.ForeColor ?? Colour.Text.Get(colorScheme, nameof(AntdUI.Select), PARENT.Name);
                if (rect_icon != Rectangle.Empty)
                {
                    if (value.IconSvg != null) g.Svg(value.IconSvg, rect_icon, color);
                    else if (value.Icon != null) g.Image(value.Icon, rect_icon);
                }

                if (COLUMN.CellType != SelectCellType.Icon && rect_text != Rectangle.Empty) g.DrawText(value.Text, font, color, rect_text, StringFormat(COLUMN));
                if (rect_arrow != Rectangle.Empty)
                {
                    using (var pen = new Pen(Colour.TextQuaternary.Get(colorScheme, nameof(AntdUI.Select), PARENT.Name), 2F))
                    {
                        pen.StartCap = pen.EndCap = LineCap.Round;
                        g.DrawLines(pen, rect_arrow.TriangleLinesVertical(-1F));
                    }
                }
            }

            #endregion

            public override string? ToString() => value?.Text;
        }

        /// <summary>
        /// 表头
        /// </summary>
        internal class TCellColumn : CELL
        {
            public TCellColumn(Table table, Column column) : base(table, column)
            {
                value = column.Title;
            }

            /// <summary>
            /// 值
            /// </summary>
            public string value { get; set; }

            #region 布局

            public Rectangle rect_up, rect_down, rect_filter, rect_filter_full;

            public override void SetSize(Canvas g, Font font, Size font_size, Rectangle _rect, int ox, TableGaps gap)
            {
                RECT = _rect;
                if (COLUMN.SortOrder || COLUMN.HasFilter)
                {
                    int size;
                    if (PARENT.SortOrderSize.HasValue) size = (int)(PARENT.SortOrderSize.Value * g.Dpi);
                    else size = (int)(font_size.Height * .6F);
                    int size2 = size * 2, sp = (int)(size * .34F), use_r = 0, r = _rect.Right - (gap.x > 0 ? gap.x : sp);
                    if (COLUMN.HasFilter)
                    {
                        int ux = r - use_r - size;
                        rect_filter = new Rectangle(ux, _rect.Y + (_rect.Height - size) / 2, size, size);
                        rect_filter_full = new Rectangle(ux - sp, _rect.Y, size + sp * 2, _rect.Height);
                        use_r = size + sp;
                    }
                    if (COLUMN.SortOrder)
                    {
                        int y = _rect.Y + (_rect.Height - size2 + sp) / 2;
                        rect_up = new Rectangle(r - use_r - size, y, size, size);
                        rect_down = new Rectangle(rect_up.X, rect_up.Bottom - sp, size, size);
                    }
                }
            }

            public override Size GetSize(Canvas g, Font font, Size font_size, int width, TableGaps gap)
            {
                if (COLUMN.ColBreak)
                {
                    if (COLUMN.Width != null)
                    {
                        if (COLUMN.Width.EndsWith("%") && float.TryParse(COLUMN.Width.TrimEnd('%'), out var f))
                        {
                            var size2 = g.MeasureText(value, font, (int)Math.Ceiling(width * (f / 100F)));
                            MinWidth = size2.Width;
                            return new Size(size2.Width + gap.x2, size2.Height);
                        }
                        else if (int.TryParse(COLUMN.Width, out var i))
                        {
                            var size2 = g.MeasureText(value, font, (int)Math.Ceiling(i * g.Dpi));
                            MinWidth = size2.Width;
                            return new Size(size2.Width + gap.x2, size2.Height);
                        }
                    }
                }
                var size = g.MeasureText(value, font);
                if (COLUMN.SortOrder || COLUMN.HasFilter)
                {
                    int sp = (int)(size.Height * .86F);
                    if (COLUMN.SortOrder && COLUMN.HasFilter) SFWidth = sp * 2;
                    else SFWidth = sp;
                }
                MinWidth = size.Width + gap.x2 + SFWidth;

                return new Size(size.Width + gap.x2 + SFWidth, size.Height);
            }

            #endregion

            public int SFWidth = 0;

            #region 渲染

            public void Print(Canvas g, TAMode colorScheme, Font font, SolidBrush fore)
            {
                if (COLUMN.SortOrder)
                {
                    g.Svg(SvgDb.IcoTableSortUp, rect_up, COLUMN.SortMode == SortMode.ASC ? Colour.Primary.Get(colorScheme, nameof(Table), PARENT.Name) : Colour.TextQuaternary.Get(colorScheme, nameof(Table), PARENT.Name));
                    g.Svg(SvgDb.IcoTableSortDown, rect_down, COLUMN.SortMode == SortMode.DESC ? Colour.Primary.Get(colorScheme, nameof(Table), PARENT.Name) : Colour.TextQuaternary.Get(colorScheme, nameof(Table), PARENT.Name));
                }
                if (COLUMN.HasFilter) g.Svg(SvgDb.IcoTableFilter, rect_filter, COLUMN.Filter!.Enabled ? Colour.Primary.Get(colorScheme, nameof(Table), PARENT.Name) : Colour.TextQuaternary.Get(colorScheme, nameof(Table), PARENT.Name));
                if (COLUMN is ColumnCheck columnCheck && columnCheck.NoTitle) PaintCheck(g, colorScheme, columnCheck);
                else PrintText(g, font, fore, COLUMN.ColStyle);
            }

            void PrintText(Canvas g, Font defaultFont, Brush defaultFore, CellStyleInfo? style)
            {
                if (style == null)
                {
                    g.DrawText(value, defaultFont, defaultFore, RECT_REAL, StringFormat(COLUMN, true));
                    return;
                }
                Font baseFont = style.Font ?? defaultFont;
                Font? createdFont = null;

                if (style.FontBold.HasValue)
                {
                    FontStyle targetStyle = baseFont.Style;
                    // 支持开启/关闭粗体：true追加粗体，false移除粗体
                    if (style.FontBold.Value) targetStyle |= FontStyle.Bold;
                    else targetStyle &= ~FontStyle.Bold;

                    // 仅当样式确实变化时才创建新字体，减少无意义的对象开销
                    if (targetStyle != baseFont.Style) createdFont = new Font(baseFont.FontFamily, baseFont.Size, targetStyle, baseFont.Unit);
                }

                using var _ = createdFont; // 自动释放创建的字体，null不影响
                Font finalFont = createdFont ?? baseFont;

                Brush baseBrush = defaultFore;
                using Brush? createdBrush = style.ForeColor.HasValue ? new SolidBrush(style.ForeColor.Value) : null;
                Brush finalBrush = createdBrush ?? baseBrush;

                g.DrawText(value, finalFont, finalBrush, RECT_REAL, StringFormat(COLUMN, true));
            }

            void PaintCheck(Canvas g, TAMode colorScheme, ColumnCheck columnCheck)
            {
                using (var path_check = Helper.RoundPath(RECT_REAL, PARENT.check_radius))
                {
                    if (columnCheck.AnimationCheck)
                    {
                        g.Fill(Colour.BgBase.Get(colorScheme, nameof(Checkbox), PARENT.Name), path_check);
                        var alpha = 255 * columnCheck.AnimationCheckValue;
                        if (columnCheck.CheckState == CheckState.Indeterminate || (columnCheck.checkStateOld == CheckState.Indeterminate && !columnCheck.Checked))
                        {
                            g.Draw(Colour.BorderColor.Get(colorScheme, nameof(Checkbox), PARENT.Name), PARENT.check_border, path_check);
                            g.Fill(Helper.ToColor(alpha, Colour.Primary.Get(colorScheme, nameof(Checkbox), PARENT.Name)), Checkbox.PaintBlock(RECT_REAL));
                        }
                        else
                        {
                            g.Fill(Helper.ToColor(alpha, Colour.Primary.Get(colorScheme, nameof(Checkbox), PARENT.Name)), path_check);
                            using (var brush = new Pen(Helper.ToColor(alpha, Colour.BgBase.Get(colorScheme, nameof(Checkbox), PARENT.Name)), PARENT.check_mark_width))
                            {
                                g.DrawLines(brush, PaintArrow(RECT_REAL));
                            }
                            if (columnCheck.Checked)
                            {
                                float max = RECT_REAL.Height + RECT_REAL.Height * columnCheck.AnimationCheckValue, alpha2 = 100 * (1F - columnCheck.AnimationCheckValue);
                                using (var brush = new SolidBrush(Helper.ToColor(alpha2, Colour.Primary.Get(colorScheme, nameof(Checkbox), PARENT.Name))))
                                {
                                    g.FillEllipse(brush, new RectangleF(RECT_REAL.X + (RECT_REAL.Width - max) / 2F, RECT_REAL.Y + (RECT_REAL.Height - max) / 2F, max, max));
                                }
                            }
                            g.Draw(Colour.Primary.Get(colorScheme, nameof(Checkbox), PARENT.Name), PARENT.check_border, path_check);
                        }
                    }
                    else if (columnCheck.CheckState == CheckState.Indeterminate)
                    {
                        g.Fill(Colour.BgBase.Get(colorScheme, nameof(Checkbox), PARENT.Name), path_check);
                        g.Draw(Colour.BorderColor.Get(colorScheme, nameof(Checkbox), PARENT.Name), PARENT.check_border, path_check);
                        g.Fill(Colour.Primary.Get(colorScheme, nameof(Checkbox), PARENT.Name), Checkbox.PaintBlock(RECT_REAL));
                    }
                    else if (columnCheck.Checked)
                    {
                        g.Fill(Colour.Primary.Get(colorScheme, nameof(Checkbox), PARENT.Name), path_check);
                        using (var brush = new Pen(Colour.BgBase.Get(colorScheme, nameof(Checkbox), PARENT.Name), PARENT.check_mark_width))
                        {
                            g.DrawLines(brush, PaintArrow(RECT_REAL));
                        }
                    }
                    else
                    {
                        g.Fill(Colour.BgBase.Get(colorScheme, nameof(Checkbox), PARENT.Name), path_check);
                        g.Draw(Colour.BorderColor.Get(colorScheme, nameof(Checkbox), PARENT.Name), PARENT.check_border, path_check);
                    }
                }
            }

            #endregion

            public override string ToString() => value;
        }

        /// <summary>
        /// 单元格
        /// </summary>
        public abstract class CELL
        {
            public CELL(Table table, Column column)
            {
                COLUMN = column;
                PARENT = table;
            }

            public CELL(Table table, Column column, PropertyDescriptor? prop, object? ov)
            {
                COLUMN = column;
                PARENT = table;
                PROPERTY = prop;
                VALUE = ov;
            }

            /// <summary>
            /// 表对象
            /// </summary>
            public Table PARENT { get; set; }

            public Column COLUMN { get; set; }

            /// <summary>
            /// 列对象
            /// </summary>
            public int INDEX { get; set; }

            public PropertyDescriptor? PROPERTY { get; set; }
            public object? VALUE { get; set; }

            RowTemplate? _ROW;
            /// <summary>
            /// 行对象
            /// </summary>
            internal RowTemplate ROW
            {
                get
                {
                    if (_ROW == null) throw new ArgumentNullException();
                    return _ROW;
                }
            }

            /// <summary>
            /// 行
            /// </summary>
            public IROW Row => ROW;

            internal void SetROW(RowTemplate row) => _ROW = row;

            #region 区域

            /// <summary>
            /// 区域
            /// </summary>
            public Rectangle RECT { get; set; }

            /// <summary>
            /// 显示区域
            /// </summary>
            public Rectangle RECT_REAL { get; set; }

            /// <summary>
            /// 最小宽度
            /// </summary>
            public int MinWidth { get; set; }

            internal int offsetx = 0, offsety = 0, mergeW = -1;
            public bool CONTAIN(int x, int y) => RECT.Contains(x, y);
            public bool CONTAIN_REAL(int x, int y) => RECT_REAL.Contains(x - offsetx, y - offsety);

            public abstract void SetSize(Canvas g, Font font, Size font_size, Rectangle _rect, int ox, TableGaps gap);
            public abstract Size GetSize(Canvas g, Font font, Size font_size, int width, TableGaps gap);

            #endregion
        }

        #region 容器

        /// <summary>
        /// 包裹容器
        /// </summary>
        internal class Template : CELL
        {
            public Template(Table table, Column column, PropertyDescriptor? prop, object? ov, IList<ICell> cels) : base(table, column, prop, ov)
            {
                Value = cels;
                foreach (var it in cels) it.SetCELL(this);
            }

            /// <summary>
            /// 值
            /// </summary>
            public IList<ICell> Value { get; set; }

            public override void SetSize(Canvas g, Font font, Size font_size, Rectangle _rect, int ox, TableGaps gap)
            {
                RECT = RECT_REAL = _rect;
                int rx = _rect.X + ox, sp = gap.x / 2;
                int maxwidth = _rect.Width - gap.x2;
                if (COLUMN.Wrap)
                {
                    var lines = GroupLines(SIZES, COLUMN.WrapCount, maxwidth, sp);
                    if (lines.Count == 0) return;


                    int[] lineHeights = new int[lines.Count];
                    int Wmax = 0;
                    for (int li = 0; li < lines.Count; li++)
                    {
                        var line = lines[li];
                        int lh = 0;
                        for (int i = line.Start; i < line.End; i++)
                        {
                            if (lh < SIZES[i].Height) lh = SIZES[i].Height;
                        }
                        lineHeights[li] = lh;
                        if (Wmax < line.ContentWidth) Wmax = line.ContentWidth;
                    }

                    int[] vGaps = LineGapY(lines, lineHeights, _rect.Height, sp, COLUMN.WrapGapY, out int leadingGap);

                    int totalH = 0;
                    for (int li = 0; li < lines.Count; li++) totalH += lineHeights[li];
                    for (int li = 0; li < vGaps.Length; li++) totalH += vGaps[li];
                    int use_y = _rect.Y + leadingGap + (leadingGap == 0 && totalH < _rect.Height ? (_rect.Height - totalH) / 2 : 0);

                    for (int li = 0; li < lines.Count; li++)
                    {
                        var line = lines[li];
                        int lh = lineHeights[li];
                        int gapX = LineGapX(line, Wmax, sp, COLUMN.WrapGapX, out int renderWidth);

                        int use_x;
                        switch (COLUMN.Align)
                        {
                            case ColumnAlign.Center:
                                use_x = rx + gap.x + (maxwidth - renderWidth) / 2;
                                break;
                            case ColumnAlign.Right:
                                use_x = rx + gap.x + (maxwidth - renderWidth);
                                break;
                            case ColumnAlign.Left:
                            default:
                                use_x = rx + gap.x;
                                break;
                        }
                        int remain = maxwidth;
                        int visibleIdx = 0;
                        for (int i = line.Start; i < line.End; i++)
                        {
                            var it = Value[i];
                            var size = SIZES[i];
                            if (size.Width <= 0)
                            {
                                it.SetRect(g, font, new Rectangle(use_x, use_y, 0, lh), size, remain, gap);
                                continue;
                            }
                            it.SetRect(g, font, new Rectangle(use_x, use_y, size.Width, lh), size, remain, gap);
                            visibleIdx++;
                            int w = it.Rect.Width;
                            if (visibleIdx < line.VisibleCount) w += gapX;
                            use_x += w;
                            remain -= w;
                        }
                        use_y += lh + (li < vGaps.Length ? vGaps[li] : 0);
                    }
                }
                else
                {
                    int use_x;
                    switch (COLUMN.Align)
                    {
                        case ColumnAlign.Center:
                            use_x = rx + (_rect.Width - MinWidth + gap.x2) / 2;
                            break;
                        case ColumnAlign.Right:
                            use_x = _rect.Right - MinWidth + gap.x;
                            break;
                        case ColumnAlign.Left:
                        default:
                            use_x = rx + gap.x;
                            break;
                    }
                    for (int i = 0; i < Value.Count; i++)
                    {
                        var it = Value[i];
                        var size = SIZES[i];
                        it.SetRect(g, font, new Rectangle(use_x, _rect.Y, size.Width, _rect.Height), size, maxwidth, gap);
                        int w = size.Width + sp;
                        use_x += w;
                        maxwidth -= w;
                    }
                }
            }

            Size[] SIZES = new Size[0];

            private struct CellLine
            {
                public int Start;
                public int End;
                public int VisibleCount;
                public int ContentWidth;
            }

            private static List<CellLine> GroupLines(Size[] sizes, int count, int maxwidth, int sp)
            {
                var lines = new List<CellLine>();
                int n = sizes.Length;
                if (n == 0) return lines;
                if (count > 0)
                {
                    for (int start = 0; start < n; start += count)
                    {
                        int end = Math.Min(start + count, n);
                        lines.Add(MakeLine(sizes, start, end));
                    }
                }
                else
                {
                    if (maxwidth <= 0)
                    {
                        lines.Add(MakeLine(sizes, 0, n));
                        return lines;
                    }
                    int start = 0, cur = 0;
                    bool empty = true;
                    for (int i = 0; i < n; i++)
                    {
                        int sw = sizes[i].Width;
                        if (sw <= 0) continue;
                        int add = empty ? sw : sp + sw;
                        if (!empty && cur + add > maxwidth)
                        {
                            lines.Add(MakeLine(sizes, start, i));
                            start = i;
                            cur = sw;
                            empty = false;
                        }
                        else
                        {
                            cur += add;
                            empty = false;
                        }
                    }
                    if (!empty) lines.Add(MakeLine(sizes, start, n));
                }
                return lines;
            }

            private static CellLine MakeLine(Size[] sizes, int start, int end)
            {
                int visible = 0, content = 0;
                for (int i = start; i < end; i++)
                {
                    int sw = sizes[i].Width;
                    if (sw <= 0) continue;
                    visible++;
                    content += sw;
                }
                return new CellLine { Start = start, End = end, VisibleCount = visible, ContentWidth = content };
            }

            private static int LineGapX(CellLine line, int widthMax, int sp, TableWrapGap gapX, out int renderWidth)
            {
                if (gapX == TableWrapGap.SpaceBetween)
                {
                    if (line.VisibleCount >= 2)
                    {
                        int gap = (widthMax - line.ContentWidth) / (line.VisibleCount - 1);
                        if (gap < 0)
                        {
                            renderWidth = line.ContentWidth + (line.VisibleCount - 1) * sp;
                            return sp;
                        }
                        renderWidth = widthMax;
                        return gap;
                    }
                    renderWidth = line.ContentWidth;
                    return 0;
                }
                renderWidth = line.ContentWidth + (line.VisibleCount > 0 ? (line.VisibleCount - 1) * sp : 0);
                return sp;
            }

            private static int[] LineGapY(List<CellLine> lines, int[] lineHeights, int targetHeight, int sp, TableWrapGap gapY, out int leadingGap)
            {
                leadingGap = 0;
                int count = lines.Count;
                var gaps = new int[count > 1 ? count - 1 : 0];
                if (count < 2) return gaps;
                if (gapY == TableWrapGap.SpaceBetween)
                {
                    int sum = 0;
                    for (int i = 0; i < lineHeights.Length; i++) sum += lineHeights[i];
                    int gap = (targetHeight - sum) / (count + 1);
                    if (gap >= sp)
                    {
                        for (int i = 0; i < gaps.Length; i++) gaps[i] = gap;
                        leadingGap = gap;
                        return gaps;
                    }
                }
                for (int i = 0; i < gaps.Length; i++) gaps[i] = sp;
                return gaps;
            }

            public override Size GetSize(Canvas g, Font font, Size font_size, int width, TableGaps gap)
            {
                int sp = gap.x / 2;
                var sizes = new List<Size>(Value.Count);
                foreach (var it in Value)
                {
                    sizes.Add(it.GetSize(g, font, gap));
                }
                Size result;
                if (COLUMN.Wrap)
                {
                    var arr = sizes.ToArray();
                    var lines = GroupLines(arr, COLUMN.WrapCount, width - gap.x2, sp);
                    int Wmax = 0;
                    for (int li = 0; li < lines.Count; li++)
                    {
                        if (Wmax < lines[li].ContentWidth) Wmax = lines[li].ContentWidth;
                    }
                    int[] lineHeights = new int[lines.Count];
                    int sumH = 0;
                    for (int li = 0; li < lines.Count; li++)
                    {
                        int lh = 0;
                        for (int i = lines[li].Start; i < lines[li].End; i++)
                        {
                            if (lh < sizes[i].Height) lh = sizes[i].Height;
                        }
                        lineHeights[li] = lh;
                        sumH += lh;
                    }
                    int targetHeight = sumH + (lines.Count > 1 ? (lines.Count - 1) * sp : 0);
                    int[] vGaps = LineGapY(lines, lineHeights, targetHeight, sp, COLUMN.WrapGapY, out int leadingGap);
                    int h = sumH + leadingGap;
                    for (int li = 0; li < vGaps.Length; li++) h += vGaps[li];
                    if (leadingGap > 0) h += leadingGap;

                    int maxRender = 0;
                    for (int li = 0; li < lines.Count; li++)
                    {
                        LineGapX(lines[li], Wmax, sp, COLUMN.WrapGapX, out int renderWidth);
                        if (maxRender < renderWidth) maxRender = renderWidth;
                    }
                    MinWidth = maxRender + gap.x2;
                    result = new Size(MinWidth, h);
                }
                else
                {
                    int w = 0, h = 0;
                    var impactHeight = PARENT.CellImpactHeight ?? true;
                    for (int i = 0; i < Value.Count; i++)
                    {
                        w += sizes[i].Width + sp;
                        if ((Value[i].ImpactHeight ?? impactHeight) && h < sizes[i].Height) h = sizes[i].Height;
                    }
                    MinWidth = w + gap.x + sp;
                    result = new Size(MinWidth, h);
                }
                SIZES = sizes.ToArray();
                return result;
            }

            public override string? ToString()
            {
                var vals = new List<string>(Value.Count);
                foreach (var cell in Value)
                {
                    var str = cell.ToString();
                    if (str != null && !string.IsNullOrEmpty(str)) vals.Add(str);
                }
                return string.Join(" ", vals);
            }
        }

        #endregion

        #endregion

        internal class StyleRow
        {
            public StyleRow(RowTemplate _row, CellStyleInfo? _style)
            {
                row = _row;
                style = _style;
            }
            public RowTemplate row { get; set; }
            public CellStyleInfo? style { get; set; }
        }
    }

    public class TableGaps
    {
        public TableGaps(Size gap, float dpi)
        {
            x = (int)(gap.Width * dpi);
            x2 = x * 2;
            y = (int)(gap.Height * dpi);
            y2 = y * 2;
        }

        public int x { get; set; }
        public int x2 { get; set; }
        public int y { get; set; }
        public int y2 { get; set; }
    }
}