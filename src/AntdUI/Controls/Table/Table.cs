// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Table 表格
    /// </summary>
    /// <remarks>展示行列数据。</remarks>
    [Description("Table 表格")]
    [DefaultEvent("CellClick")]
    [ToolboxItem(true)]
    public partial class Table : IControl, IEventListener, IScrollBar
    {
        #region 属性

        ColumnCollection? columns;
        /// <summary>
        /// 表格列的配置
        /// </summary>
        [Browsable(false), Description("表格列的配置"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ColumnCollection Columns
        {
            get
            {
                columns ??= new ColumnCollection();
                columns.table = this;
                return columns;
            }
            set
            {
                if (columns == value) return;
                SortHeader = null;
                columns = value;
                if (LoadLayout()) Invalidate();
                if (value == null) return;
                value.table = this;
                ExtractHeaderFixed();
                OnPropertyChanged(nameof(Columns));
            }
        }

        object? dataSource;
        /// <summary>
        /// 数据数组
        /// </summary>
        [Browsable(false), Description("数据数组"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? DataSource
        {
            get => dataSource;
            set
            {
                enableDir.Clear();
                EditModeClose();
                CellRanges = null;
                UnsubscribeDataSource(dataSource);
                dataSource = value;
                SortData = null;
                focusedxy = null;
                hovers = -1;
                selectedIndex = new int[0];
                ExtractHeaderFixed();
                ExtractData();
                OnUpdateSummaries();
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(DataSource));
            }
        }

        object? summary;
        /// <summary>
        /// 总结栏
        /// </summary>
        [Browsable(false), Description("总结栏"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public object? Summary
        {
            get => summary;
            set
            {
                summary = value;
                if (ExtractDataSummary()) ExtractData();
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(Summary));
            }
        }

        Color? back;
        /// <summary>
        /// 背景颜色
        /// </summary>
        [Description("背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? Back
        {
            get => back;
            set
            {
                if (back == value) return;
                back = value;
                Invalidate();
                OnPropertyChanged(nameof(Back));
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

        bool fixedHeader = true;
        /// <summary>
        /// 固定表头
        /// </summary>
        [Description("固定表头"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool FixedHeader
        {
            get => fixedHeader;
            set
            {
                if (fixedHeader == value) return;
                fixedHeader = value;
                SetSAH();
                Invalidate();
                OnPropertyChanged(nameof(FixedHeader));
            }
        }

        bool visibleHeader = true;
        /// <summary>
        /// 显示表头
        /// </summary>
        [Description("显示表头"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool VisibleHeader
        {
            get => visibleHeader;
            set
            {
                if (visibleHeader == value) return;
                visibleHeader = value;
                ScrollBar.RB = !value;
                SetSAH();
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(VisibleHeader));
            }
        }

        bool enableHeaderResizing = false;
        /// <summary>
        /// 手动调整列头宽度
        /// </summary>
        [Description("手动调整列头宽度"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool EnableHeaderResizing
        {
            get => enableHeaderResizing;
            set
            {
                if (enableHeaderResizing == value) return;
                enableHeaderResizing = value;
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(EnableHeaderResizing));
            }
        }

        /// <summary>
        /// 列拖拽排序
        /// </summary>
        [Description("列拖拽排序"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ColumnDragSort { get; set; }

        /// <summary>
        /// 焦点离开清空选中
        /// </summary>
        [Description("焦点离开清空选中"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool LostFocusClearSelection { get; set; }

        /// <summary>
        /// 鼠标点击穿透
        /// </summary>
        [Description("鼠标点击穿透"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool MouseClickPenetration { get; set; } = true;

        bool bordered = false;
        /// <summary>
        /// 显示列边框
        /// </summary>
        [Description("显示列边框"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Bordered
        {
            get => bordered;
            set
            {
                if (bordered == value) return;
                bordered = value;
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(Bordered));
            }
        }

        int radius = 0;
        /// <summary>
        /// 圆角
        /// </summary>
        [Description("圆角"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(0)]
        public int Radius
        {
            get => radius;
            set
            {
                if (radius == value) return;
                ScrollBar.Radius = radius = value;
                Invalidate();
                OnPropertyChanged(nameof(Radius));
            }
        }

        bool scrollBarAvoidHeader = false;
        /// <summary>
        /// 滚动条从表头下方开始绘制（避免遮挡表头）
        /// </summary>
        [Description("滚动条从表头下方开始绘制"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool ScrollBarAvoidHeader
        {
            get => scrollBarAvoidHeader;
            set
            {
                if (scrollBarAvoidHeader == value) return;
                scrollBarAvoidHeader = value;
                SetSAH();
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(ScrollBarAvoidHeader));
            }
        }

        void SetSAH()
        {
            if (scrollBarAvoidHeader && visibleHeader && fixedHeader) ScrollBar.RT = false;
            else ScrollBar.RT = true;
        }

        /// <summary>
        /// 行复制
        /// </summary>
        [Description("行/列复制"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool ClipboardCopy { get; set; } = true;

        /// <summary>
        /// 是否启用单元格复制
        /// </summary>
        [Description("是否启用单元格复制"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ClipboardCopyFocusedCell { get; set; }

        /// <summary>
        /// 列宽自动调整模式
        /// </summary>
        [Description("列宽自动调整模式"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(ColumnsMode.Auto)]
        public ColumnsMode AutoSizeColumnsMode { get; set; } = ColumnsMode.Auto;

        /// <summary>
        /// 虚拟模式
        /// </summary>
        [Description("虚拟模式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool VirtualMode { get; set; }

        #region 间距

        /// <summary>
        /// 间距
        /// </summary>
        [Description("间距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? Gap
        {
            get
            {
                if (_gap.Width == _gap.Height) return _gap.Width;
                return null;
            }
            set
            {
                int v = value ?? 12;
                Gaps = new Size(v, v);
            }
        }

        Size _gap = new Size(12, 12);
        /// <summary>
        /// 间距
        /// </summary>
        [Description("间距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Size), "12, 12")]
        public Size Gaps
        {
            get => _gap;
            set
            {
                if (_gap == value) return;
                _gap = value;
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(Gaps));
            }
        }

        /// <summary>
        /// 单元格内间距
        /// </summary>
        [Description("单元格内间距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(6)]
        public int? GapCell { get; set; } = 6;

        [Description("单元格调整高度"), Category("边框"), DefaultValue(null)]
        public bool? CellImpactHeight { get; set; }

        int _gapTree = 12;
        /// <summary>
        /// 树间距
        /// </summary>
        [Description("树间距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(12)]
        public int GapTree
        {
            get => _gapTree;
            set
            {
                if (_gapTree == value) return;
                _gapTree = value;
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(GapTree));
            }
        }

        int? rowHeight;
        /// <summary>
        /// 行高
        /// </summary>
        [Description("行高"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? RowHeight
        {
            get => rowHeight;
            set
            {
                if (rowHeight == value) return;
                rowHeight = value;
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(RowHeight));
            }
        }

        int? rowHeightHeader;
        /// <summary>
        /// 表头行高
        /// </summary>
        [Description("表头行高"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? RowHeightHeader
        {
            get => rowHeightHeader;
            set
            {
                if (rowHeightHeader == value) return;
                rowHeightHeader = value;
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(RowHeightHeader));
            }
        }

        #endregion

        #region 大小

        int _checksize = 16;
        /// <summary>
        /// 复选框大小
        /// </summary>
        [Description("复选框大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(16)]
        public int CheckSize
        {
            get => _checksize;
            set
            {
                if (_checksize == value) return;
                _checksize = value;
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(CheckSize));
            }
        }

        int _switchsize = 16;
        /// <summary>
        /// 开关大小
        /// </summary>
        [Description("开关大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(16)]
        public int SwitchSize
        {
            get => _switchsize;
            set
            {
                if (_switchsize == value) return;
                _switchsize = value;
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(SwitchSize));
            }
        }

        /// <summary>
        /// 树开关按钮大小
        /// </summary>
        [Description("树开关按钮大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(16)]
        public int TreeButtonSize { get; set; } = 16;

        /// <summary>
        /// 拖拽手柄大小
        /// </summary>
        [Description("拖拽手柄大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(24)]
        public int DragHandleSize { get; set; } = 24;

        /// <summary>
        /// 拖拽手柄图标大小
        /// </summary>
        [Description("拖拽手柄图标大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(14)]
        public int DragHandleIconSize { get; set; } = 14;

        /// <summary>
        /// 排序大小
        /// </summary>
        [Description("排序大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? SortOrderSize { get; set; }

        #endregion

        #region 焦点

        /// <summary>
        /// 焦点列样式
        /// </summary>
        [Description("焦点列样式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public TableCellFocusedStyle? CellFocusedStyle { get; set; }

        /// <summary>
        /// 焦点列背景色
        /// </summary>
        [Description("焦点列背景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? CellFocusedBg { get; set; }

        /// <summary>
        /// 焦点列边框色
        /// </summary>
        [Description("焦点列边框色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Color? CellFocusedBorder { get; set; }

        /// <summary>
        /// 当前获得焦点的列
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Column? FocusedColumn => FocusedCell?.COLUMN;

        /// <summary>
        /// 当前获得焦点的行
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object? FocusedRow => FocusedCell?.ROW.RECORD;

        /// <summary>
        /// 当前获得焦点的单元格
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public CELL? FocusedCell
        {
            get
            {
                if (focusedxy == null) return null;
                var row = rows?[focusedxy[1]];
                if (row == null) return null;
                return row.cells[focusedxy[0]];
            }
        }

        int[]? focusedxy;
        public void SetFocusedCell(CELL? value)
        {
            if (value == null)
            {
                if (focusedxy == null) return;
                focusedxy = null;
                Invalidate();
            }
            else
            {
                if (focusedxy != null && (focusedxy[0] == value.INDEX && focusedxy[1] == value.ROW.INDEX)) return;
                focusedxy = new int[] { value.INDEX, value.ROW.INDEX };
                OnCellFocused(value.ROW.RECORD, value.ROW.Type, value.ROW.INDEX, value.INDEX, value.COLUMN, value.RECT);
                Invalidate();
            }
        }

        #endregion

        #region 为空

        bool empty = true;
        [Description("是否显示空样式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool Empty
        {
            get => empty;
            set
            {
                if (empty == value) return;
                empty = value;
                Invalidate();
                OnPropertyChanged(nameof(Empty));
            }
        }

        string? emptyText;
        [Description("数据为空显示文字"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Localizable(true)]
        public string? EmptyText
        {
            get => emptyText;
            set
            {
                if (emptyText == value) return;
                emptyText = value;
                Invalidate();
                OnPropertyChanged(nameof(EmptyText));
            }
        }

        [Description("数据为空显示图片"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? EmptyImage { get; set; }

        bool emptyHeader = false;
        /// <summary>
        /// 空是否显示表头
        /// </summary>
        [Description("空是否显示表头"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool EmptyHeader
        {
            get => emptyHeader;
            set
            {
                if (emptyHeader == value) return;
                emptyHeader = value;
                if (LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(EmptyHeader));
            }
        }

        #endregion

        #region 主题

        Color? rowHoverBg;
        /// <summary>
        /// 表格行悬浮背景色
        /// </summary>
        [Description("表格行悬浮背景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? RowHoverBg
        {
            get => rowHoverBg;
            set
            {
                if (rowHoverBg == value) return;
                rowHoverBg = value;
                OnPropertyChanged(nameof(RowHoverBg));
            }
        }

        Color? rowSelectedBg;
        /// <summary>
        /// 表格行选中背景色
        /// </summary>
        [Description("表格行选中背景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? RowSelectedBg
        {
            get => rowSelectedBg;
            set
            {
                if (rowSelectedBg == value) return;
                rowSelectedBg = value;
                if (selectedIndex.Length > 0) Invalidate();
                OnPropertyChanged(nameof(RowSelectedBg));
            }
        }

        Color? rowSelectedFore;
        /// <summary>
        /// 表格行选中字色
        /// </summary>
        [Description("表格行选中字色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? RowSelectedFore
        {
            get => rowSelectedFore;
            set
            {
                if (rowSelectedFore == value) return;
                rowSelectedFore = value;
                if (selectedIndex.Length > 0) Invalidate();
                OnPropertyChanged(nameof(RowSelectedFore));
            }
        }
        Color? rowFlashBorderColor;
        /// <summary>
        /// 焦点行闪烁颜色
        /// </summary>
        [Description("焦点行闪烁颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? RowFlashBorderColor
        {
            get => rowFlashBorderColor;
            set
            {
                if (rowFlashBorderColor == value) return;
                rowFlashBorderColor = value;
                if (flashIndex != null) Invalidate();
                OnPropertyChanged(nameof(RowFlashBorderColor));
            }
        }

        float rowFlashBorderThickness = 2F;
        /// <summary>
        /// 焦点行闪烁厚度
        /// </summary>
        [Description("焦点行闪烁厚度"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(2F)]
        public float RowFlashBorderThickness
        {
            get => rowFlashBorderThickness;
            set
            {
                if (rowFlashBorderThickness == value) return;
                rowFlashBorderThickness = Math.Max(0F, value);
                if (flashIndex != null) Invalidate();
                OnPropertyChanged(nameof(RowFlashBorderThickness));
            }
        }
        int flashSpeed = 600;
        /// <summary>
        /// 焦点行闪烁呼吸频率
        /// </summary>
        [Description("焦点行闪烁呼吸频率 (毫秒)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(600)]
        public int RowFlashSpeed
        {
            get => flashSpeed;
            set
            {
                if (flashSpeed == value) return;
                flashSpeed = Math.Min(200, value);
                if (flashIndex != null) Invalidate();
                OnPropertyChanged(nameof(RowFlashSpeed));
            }
        }
        float borderWidth = 1F;
        /// <summary>
        /// 边框宽度
        /// </summary>
        [Description("边框宽度"), Category("边框"), DefaultValue(1F)]
        public float BorderWidth
        {
            get => borderWidth;
            set
            {
                if (borderWidth == value) return;
                borderWidth = value;
                Invalidate();
            }
        }

        Color? borderColor;
        /// <summary>
        /// 表格边框颜色
        /// </summary>
        [Description("表格边框颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BorderColor
        {
            get => borderColor;
            set
            {
                if (borderColor == value) return;
                borderColor = value;
                Invalidate();
                OnPropertyChanged(nameof(BorderColor));
            }
        }

        /// <summary>
        /// 单元格边框宽度
        /// </summary>
        [Description("单元格边框宽度"), Category("边框"), DefaultValue(1F)]
        public float BorderCellWidth { get; set; } = 1F;

        bool? borderHigh;
        /// <summary>
        /// 高精度边框
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Obsolete("use BorderRenderMode")]
        [Description("高精度边框"), Category("边框"), DefaultValue(null)]
        public bool? BorderHigh
        {
            get => borderHigh;
            set
            {
                if (borderHigh == value) return;
                borderHigh = value;
                if (borderHigh.HasValue) BorderRenderMode = borderHigh.Value ? TableBorderMode.High : TableBorderMode.Pen;
                else BorderRenderMode = TableBorderMode.None;
            }
        }

        [Description("边框渲染模式"), Category("边框"), DefaultValue(TableBorderMode.None)]
        public TableBorderMode BorderRenderMode { get; set; } = TableBorderMode.None;

        #region 表头

        Font? columnfont;
        /// <summary>
        /// 表头字体
        /// </summary>
        [Description("表头字体"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Font? ColumnFont
        {
            get => columnfont;
            set
            {
                if (columnfont == value) return;
                columnfont = value;
                Invalidate();
                OnPropertyChanged(nameof(ColumnFont));
            }
        }

        Color? columnback;
        /// <summary>
        /// 表头背景色
        /// </summary>
        [Description("表头背景色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ColumnBack
        {
            get => columnback;
            set
            {
                if (columnback == value) return;
                columnback = value;
                Invalidate();
                OnPropertyChanged(nameof(ColumnBack));
            }
        }

        Color? columnfore;
        /// <summary>
        /// 表头文本色
        /// </summary>
        [Description("表头文本色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ColumnFore
        {
            get => columnfore;
            set
            {
                if (columnfore == value) return;
                columnfore = value;
                Invalidate();
                OnPropertyChanged(nameof(ColumnFore));
            }
        }

        #endregion

        #endregion

        #region 数据

        int[] selectedIndex = new int[0];
        /// <summary>
        /// 选中行（1开始）
        /// </summary>
        [Browsable(false), Description("选中行（1开始）"), Category(nameof(CategoryAttribute.Data)), DefaultValue(-1)]
        public int SelectedIndex
        {
            get
            {
                if (selectedIndex.Length > 0) return selectedIndex[0];
                return -1;
            }
            set
            {
                if (SetIndex(value))
                {
                    Invalidate();
                    OnUpdateSummaries();
                    OnPropertyChanged(nameof(SelectedIndex));
                    OnSelectIndexChanged();
                }
            }
        }

        /// <summary>
        /// 选中多行
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor", typeof(UITypeEditor))]
        [Browsable(false), Description("选中多行"), Category(nameof(CategoryAttribute.Data))]
        public int[] SelectedIndexs
        {
            get => selectedIndex;
            set
            {
                if (selectedIndex == value) return;
                selectedIndex = value;
                Invalidate();
                OnUpdateSummaries();
                OnSelectIndexChanged();
                OnPropertyChanged(nameof(SelectedIndexs));
            }
        }

        bool SetIndex(int value)
        {
            if (selectedIndex.Length < 1)
            {
                if (value == -1) return false;
            }
            if (value == -1)
            {
                if (selectedIndex.Length == 0 || string.Join("", selectedIndex) == value.ToString()) return false;
                selectedIndex = new int[0];
                return true;
            }
            else
            {
                if (string.Join("", selectedIndex) == value.ToString()) return false;
                selectedIndex = new int[1] { value };
                if (focusedxy != null && dataLen >= value) focusedxy[1] = value;
                return true;
            }
        }
        int[] SetIndexs(int value)
        {
            var list = new List<int>(selectedIndex.Length + 1);
            list.AddRange(selectedIndex);
            if (list.Contains(value)) list.Remove(value);
            else list.Add(value);
            return list.ToArray();
        }
        int[] SetIndexs(int start, int end)
        {
            var list = new List<int>(end - start + 1);
            for (int i = start; i <= end; i++) list.Add(i);
            return list.ToArray();
        }

        /// <summary>
        /// 多选行
        /// </summary>
        [Description("多选行"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool MultipleRows { get; set; }

        /// <summary>
        /// 当前视图的数据行数
        /// </summary>
        public int DisplayRowCount
        {
            get
            {
                if (dataTmp == null || dataTmp.rows.Length == 0) return 0;
                int count = 0;
                foreach (var it in dataTmp.rows)
                {
                    if (it.add) count++;
                }
                return count;
            }
        }

        bool summaryCustomize = false;
        [Description("是否启用内置汇总定制功能（可右键菜单自定义切换)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool SummaryCustomize
        {
            get => summaryCustomize;
            set
            {
                if (summaryCustomize == value) return;
                summaryCustomize = value;
                if (value)
                {
                    var cols = SummaryColumns;
                    if (cols == null || cols.Length == 0)
                    {
                        if (columns != null && columns.Count > 0) columns[0].SetSummaryItem(string.Empty);//设置为空文本
                    }
                    OnUpdateSummaries();
                }
                else Summary = null;
                SummaryCustomizeChanged?.Invoke(this, new BoolEventArgs(value));
            }
        }

        #endregion

        /// <summary>
        /// 默认是否展开
        /// </summary>
        [Description("默认是否展开"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool DefaultExpand { get; set; }

        /// <summary>
        /// 处理快捷键
        /// </summary>
        [Description("处理快捷键"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool HandShortcutKeys { get; set; } = true;

        /// <summary>
        /// 显示复选背景
        /// </summary>
        [Description("显示复选背景"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool ShowCheckBg { get; set; } = true;

        /// <summary>
        /// 省略文字提示
        /// </summary>
        [Description("省略文字提示"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool ShowTip { get; set; } = true;

        /// <summary>
        /// 筛选实时生效
        /// </summary>
        [Description("筛选实时生效"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool FilterRealTime { get; set; }

        /// <summary>
        /// 筛选显示复选背景
        /// </summary>
        [Description("筛选显示复选背景"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(null)]
        public bool? FilterShowCheckBg { get; set; }

        /// <summary>
        /// 筛选启用排序
        /// </summary>
        [Description("筛选启用排序"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(null)]
        public bool? FilterSortOrder { get; set; }

        /// <summary>
        /// 超出文字提示配置
        /// </summary>
        [Browsable(false)]
        [Description("超出文字提示配置"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(null)]
        public TooltipConfig? TooltipConfig { get; set; }

        /// <summary>
        /// 滚动条
        /// </summary>
        [Browsable(false)]
        public ScrollBar ScrollBar;

        /// <summary>
        /// 展开key
        /// </summary>
        public static string ExpandKey = "__EXPAND__";

        #region 编辑模式

        TEditMode editmode = TEditMode.None;
        /// <summary>
        /// 编辑模式
        /// </summary>
        [Description("编辑模式"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(TEditMode.None)]
        public TEditMode EditMode
        {
            get => editmode;
            set
            {
                if (editmode == value) return;
                editmode = value;
                Invalidate();
                OnPropertyChanged(nameof(EditMode));
            }
        }

        /// <summary>
        /// 编辑模式下的默认文本选择动作
        /// </summary>
        [Description("编辑模式下的默认文本选择动作"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(TEditSelection.None)]
        public TEditSelection EditSelection { get; set; } = TEditSelection.None;

        /// <summary>
        /// 编辑模式输入框样式
        /// </summary>
        [Description("编辑模式输入框样式"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(TEditInputStyle.Default)]
        public TEditInputStyle EditInputStyle { get; set; } = TEditInputStyle.Default;

        /// <summary>
        /// 编辑模式自动高度
        /// </summary>
        [Description("编辑模式自动高度"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool EditAutoHeight { get; set; }

        /// <summary>
        /// 失去焦点退出编辑模式
        /// </summary>
        [Description("失去焦点退出编辑模式"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool EditLostFocus { get; set; } = true;

        #endregion

        /// <summary>
        /// 树表格的箭头样式
        /// </summary>
        [Description("树表格的箭头样式"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(TableTreeStyle.Button)]
        public TableTreeStyle TreeArrowStyle { get; set; } = TableTreeStyle.Button;

        /// <summary>
        /// 动画时长（ms）
        /// </summary>
        [Description("动画时长（ms）"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(100)]
        public int AnimationTime { get; set; } = 100;

        bool pauseLayout = false;
        [Browsable(false), Description("暂停布局"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool PauseLayout
        {
            get => pauseLayout;
            set
            {
                if (pauseLayout == value) return;
                pauseLayout = value;
                if (!value && LoadLayout()) Invalidate();
                OnPropertyChanged(nameof(PauseLayout));
            }
        }

        bool IsPauseLayout => pauseLayout || pauseLayoutByCheckAll;

        #region 隐藏

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override string Text => base.Text;

        #endregion

        #endregion

        #region 初始化

        public Table() : base(ControlType.Select) { ScrollBar = new ScrollBar(this, true, true, radius, !visibleHeader); }

        protected override void Dispose(bool disposing)
        {
            UnsubscribeDataSource(dataSource);
            ThreadState?.Dispose();
            ScrollBar.Dispose();
            base.Dispose(disposing);
        }

        #endregion

        #region 方法

        #region 数据

        /// <summary>
        /// 选中真实行
        /// </summary>
        /// <remarks>返回可直接传入 <see cref="GetRow(int)"/> 取到对应行内容的索引（已兼容排序与子表折叠）</remarks>
        public int[] SelectedIndexsReal()
        {
            if (selectedIndex.Length < 1) return selectedIndex;
            if (selectedIndex.Length == 1 && selectedIndex[0] == 0) return selectedIndex;
            var list = new List<int>(selectedIndex.Length);
            if (SortData != null)
            {
                // 排序时 GetRow 的参数为显示（排序后）位置：GetRow(index) => rows[SortData[index]]
                foreach (var it in selectedIndex)
                {
                    if (it > 0 && it <= SortData.Length) list.Add(it - 1);
                }
            }
            else if (dataTmp == null) return selectedIndex;
            else
            {
                // 无排序时 GetRow 的参数为数据行下标，通过可见行定位得到选中行的真实下标（子表折叠时显示序号与数据下标不一致）
                var dir = new Dictionary<IRow, int>(dataTmp.rows.Length);
                for (int i = 0; i < dataTmp.rows.Length; i++) dir[dataTmp.rows[i]] = i;
                var rowList = rows;
                foreach (var it in selectedIndex)
                {
                    var rd = rowList?[it]?.RD;
                    if (rd != null && dir.TryGetValue(rd, out var index)) list.Add(index);
                }
            }
            return list.ToArray();
        }

        /// <summary>
        /// 选中真实行数据
        /// </summary>
        /// <remarks>适用于排序后的普通表格；树表格（折叠展开导致显示序号与数据下标错位）请使用 <see cref="SelectedsTree"/></remarks>
        public object[] SelectedsReal()
        {
            if (rows == null || selectedIndex.Length < 1) return new object[0];
            if (selectedIndex.Length == 1 && selectedIndex[0] == 0) return new object[0];
            var dir = rows.RealDir();
            var list = new List<object>(dir.Count);
            if (SortData == null)
            {
                foreach (var it in selectedIndex)
                {
                    if (dir.TryGetValue(it - 1, out var r)) list.Add(r);
                }
            }
            else
            {
                foreach (var it in selectedIndex)
                {
                    if (dir.TryGetValue((SortData[it - 1]), out var r)) list.Add(r);
                }
            }
            return list.ToArray();
        }

        /// <summary>
        /// 选中真实行数据（适配树表格）
        /// </summary>
        /// <remarks>
        /// 树表格折叠/展开后，显示序号（<see cref="SelectedIndex"/>）与数据下标不再一致，<see cref="SelectedsReal"/> 会取不到数据；
        /// 此方法按显示行直接命中行对象，排序/折叠/展开均有效。虚拟模式下行未参与布局时回退到数据层
        /// </remarks>
        /// <returns>选中行的原始数据</returns>
        public object[] SelectedsTree()
        {
            if (rows == null || selectedIndex.Length < 1) return new object[0];
            bool virtualMode = VirtualMode;
            var list = new List<object>(selectedIndex.Length);
            foreach (var it in selectedIndex)
            {
                var row = rows[it];
                if (row != null)
                {
                    if (row.Type == RowType.None) list.Add(row.RECORD);
                    continue;
                }
                if (!virtualMode) continue;
                // 虚拟模式下行可能未参与布局，回退到数据层（此时显示序号即数据下标）
                var data = GetRow(it - 1);
                if (data != null) list.Add(data.record);
            }
            return list.ToArray();
        }

        /// <summary>
        /// 获取指定行的数据
        /// </summary>
        /// <param name="index">序号</param>
        /// <returns>行</returns>
        public IRow? this[int index] => GetRow(index);

        /// <summary>
        /// 获取指定行的数据
        /// </summary>
        /// <param name="index">序号</param>
        /// <returns>行</returns>
        public IRow? GetRow(int index)
        {
            if (dataTmp == null || dataTmp.rows.Length == 0) return null;
            if (index < 0 || dataTmp.rows.Length - 1 < index) return null;
            if (SortData == null || SortData.Length - 1 < index) return dataTmp.rows[index];
            return dataTmp.rows[SortData[index]];
        }

        /// <summary>
        /// 行总数
        /// </summary>
        public int RowCount => dataLen;

        #endregion

        /// <summary>
        /// 刷新界面
        /// </summary>
        /// <remarks>不适用DataSource为AntList<T>的场景</remarks>
        public override void Refresh()
        {
            ExtractHeaderFixed();
            if (dataSource == null || dataSource is DataTable || dataSource is IList) ExtractData();
            base.Refresh();
            if (LoadLayout()) Invalidate();
        }

        /// <summary>
        /// 刷新界面
        /// </summary>
        /// <remarks>适用DataSource为AntList<T>的场景</remarks>
        public void Refresh<T>(AntList<T>? list = null)
        {
            if (list == null) Refresh();
            else
            {
                IBinding(list);
                base.Refresh();
            }
        }

        #region 选中行

        /// <summary>
        /// 设置选中行
        /// </summary>
        /// <param name="i">行</param>
        /// <param name="expand">是否展开关联父级</param>
        /// <param name="scroll">是否滚动到该行</param>
        /// <param name="duration">闪烁时长（毫秒）</param>
        public void SetSelected(int i, bool expand = false, bool scroll = false, int? duration = null)
        {
            var row = rows?.Real(i);
            if (row == null) return;
            SetSelected(row.RECORD, expand, scroll, duration);
        }

        /// <summary>
        /// 设置选中行
        /// </summary>
        /// <param name="record">行数据</param>
        /// <param name="expand">是否展开关联父级</param>
        /// <param name="scroll">是否滚动到该行</param>
        /// <param name="duration">闪烁时长（毫秒）</param>
        public void SetSelected(object record, bool expand = false, bool scroll = false, int? duration = null)
        {
            if (expand) ExpandAllParent(record, true);
            if (scroll) ScrollLine(record);
            var row = rows?.Record(record);
            if (row == null) return;
            if (duration == null) SelectedIndex = row.INDEX;
            else FlashRow(row.INDEX, duration.Value);
        }
        int? flashIndex;
        float flashValue;
        int flashToken;

        /// <summary>
        /// 呼吸焦行点动画
        /// </summary>
        /// <param name="index">行</param>
        /// <param name="duration">时长（毫秒）</param>
        void FlashRow(int index, int duration)
        {
            flashIndex = index;
            flashValue = 0F;
            int token = ++flashToken, start = Environment.TickCount;
            Invalidate();
            new AnimationTask(this, () =>
            {
                if (token != flashToken) return false;
                int elapsed = unchecked(Environment.TickCount - start);
                if (elapsed >= duration)
                {
                    flashIndex = null;
                    flashValue = 0F;
                    Invalidate();
                    return false;
                }
                //呼吸：正弦波 0~1
                double breath = (1D - Math.Cos(elapsed * Math.PI * 2D / flashSpeed)) / 2D;
                //结束前淡出，避免突然消失
                double progress = (double)elapsed / duration;
                if (progress > 0.85D) breath *= (1D - progress) / 0.15D;
                flashValue = (float)breath;
                Invalidate();
                return true;
            }, 16);
        }
        #endregion

        #region 禁用行

        List<object> enableDir = new List<object>();
        /// <summary>
        /// 获取行使能
        /// </summary>
        /// <param name="i">行</param>
        /// <returns>是否禁用</returns>
        public bool GetRowEnable(int i)
        {
            var row = rows?[i];
            if (row == null) return true;
            return GetRowEnable(row.RECORD);
        }

        /// <summary>
        /// 获取行使能
        /// </summary>
        /// <param name="record">行对象</param>
        /// <returns>是否禁用</returns>
        public bool GetRowEnable(object record)
        {
            if (enableDir.Contains(record)) return false;
            return true;
        }

        /// <summary>
        /// 设置行使能
        /// </summary>
        /// <param name="i">行</param>
        /// <param name="value">值</param>
        /// <param name="ui">是否刷新ui</param>
        public void SetRowEnable(int i, bool value = true, bool ui = true)
        {
            var row = rows?[i];
            if (row == null) return;
            SetRowEnable(row.RECORD, value, ui);
        }

        /// <summary>
        /// 设置行使能
        /// </summary>
        /// <param name="record">行对象</param>
        /// <param name="value">值</param>
        /// <param name="ui">是否刷新ui</param>
        public void SetRowEnable(object record, bool value = true, bool ui = true)
        {
            if (value)
            {
                if (enableDir.Contains(record)) enableDir.Remove(record);
                else return;
            }
            else
            {
                if (enableDir.Contains(record)) return;
                else enableDir.Add(record);
            }
            try
            {
                var row = rows?.Record(record);
                if (row == null) return;
                if (row.RECORD == record)
                {
                    row.ENABLE = value;
                    if (ui) Invalidate();
                    return;
                }
            }
            catch { }
        }

        #endregion

        #region 滚动

        /// <summary>
        /// 滚动到指定行
        /// </summary>
        /// <param name="i">行</param>
        /// <param name="force">是否强制滚动</param>
        /// <returns>返回滚动量</returns>
        public int ScrollLine(int i, bool force = false)
        {
            if (rows == null || !ScrollBar.ShowY) return 0;
            return ScrollLine(i, rows, force);
        }

        /// <summary>
        /// 滚动到指定行
        /// </summary>
        /// <param name="record">行对象</param>
        /// <param name="force">是否强制滚动</param>
        /// <returns>返回滚动量</returns>
        public int ScrollLine(object record, bool force = false)
        {
            if (rows == null) return 0;
            var row = rows.Record(record);
            if (row == null)
            {
                if (VirtualMode && _RowHeight.HasValue)
                {
                    if (dataTmp == null) return 0;
                    int i = dataTmp.FindRecordIndex(record) ?? -1, len = dataTmp.rows.Length * _RowHeight.Value;
                    var prog = (_RowHeight.Value * i) * 1F / len;
                    int y = (int)Math.Round(len * prog);
                    return ScrollLine(y, y + _RowHeight.Value, RealRegionRow(rows.List), force);
                }
                return 0;
            }
            return ScrollLine(row.INDEX, rows!, force);
        }

        int ScrollLine(int i, RowList rows, bool force = false)
        {
            if (VirtualMode && _RowHeight.HasValue)
            {
                if (dataTmp == null) return 0;
                int len = dataTmp.rows.Length * _RowHeight.Value;
                var prog = (_RowHeight.Value * i) * 1F / len;
                int y = (int)Math.Round(len * prog);
                return ScrollLine(y, y + _RowHeight.Value, RealRegionRow(rows.List), force);
            }
            var it = rows[i];
            if (it == null) return 0;
            return ScrollLine(it.RECT, RealRegionRow(rows.List), force);
        }
        Rectangle RealRegionRow(RowTemplate[] rows)
        {
            int x = rect_read.X, width = rect_read.Width, y = rect_read.Y, height = rect_read.Height;
            if (fixedHeader && visibleHeader)
            {
                var rect = rows[0].RECT;
                y = rect.Bottom;
                height -= rect.Height;
            }
            if (sFixedB != -1 && rect_fixed_B.HasValue) height -= rect_fixed_B.Value.Height;
            return new Rectangle(x, y, width, height);
        }
        int ScrollLine(Rectangle rect_cel, Rectangle rect, bool force = false) => ScrollLine(rect_cel.Y + virtualMode_Y, rect_cel.Bottom + virtualMode_Y, rect, force);
        int ScrollLine(int y, int b, Rectangle rect, bool force = false)
        {
            if (ScrollBar.ShowY)
            {
                int sy = ScrollBar.ValueY, visibleTop = sy + rect.Y, visibleBottom = visibleTop + rect.Height;
                if (force || y < visibleTop || b > visibleBottom)
                {
                    ScrollBar.ValueY = y - rect.Y;
                    return sy - ScrollBar.ValueY;
                }
            }
            return 0;
        }

        Rectangle RealRegionScroll(RowTemplate[] rows)
        {
            if (VirtualMode && rows.Length > 0)
            {
                int top = rows[0].RECT.Bottom;
                int height = rect_read.Bottom - top;
                if (sFixedB != -1 && rect_fixed_B.HasValue) height -= rect_fixed_B.Value.Height;
                return new Rectangle(rect_read.X, top, rect_read.Width, height);
            }
            return RealRegionRow(rows);
        }

        Rectangle? RecordRect(object record, RowTemplate? row)
        {
            if (rows == null || rows.Length == 0) return null;
            int y, b;
            if (row != null)
            {
                y = row.RECT.Y + virtualMode_Y;
                b = row.RECT.Bottom + virtualMode_Y;
            }
            else if (VirtualMode && _RowHeight.HasValue && dataTmp != null)
            {
                int i = dataTmp.FindRecordIndex(record) ?? -1;
                if (i < 0) return null;
                y = rows.First.RECT.Bottom + i * _RowHeight.Value;
                b = y + _RowHeight.Value;
            }
            else return null;
            int x = 0, r = 0;
            if (FocusedColumn != null)
            {
                foreach (var cel in rows.First.cells)
                {
                    if (cel.COLUMN == FocusedColumn)
                    {
                        x = cel.RECT.X;
                        r = cel.RECT.Right;
                        break;
                    }
                }
            }
            return new Rectangle(x, y, r - x, b - y);
        }

        /// <summary>
        /// 滚动到指定矩形
        /// </summary>
        /// <param name="y">上边界</param>
        /// <param name="b">下边界</param>
        /// <param name="x">左边界</param>
        /// <param name="r">右边界</param>
        /// <param name="rect">可见区域</param>
        /// <param name="force">是否强制滚动</param>
        /// <returns>返回滚动量</returns>
        public int ScrollRectangle(int y, int b, int x, int r, Rectangle rect, bool force = false)
        {
            int count = 0;
            if (ScrollBar.ShowY && b > y)
            {
                int sy = ScrollBar.ValueY, visibleTop = sy + rect.Y, visibleBottom = visibleTop + rect.Height;
                if (force || y < visibleTop || b > visibleBottom)
                {
                    ScrollBar.ValueY = y - rect.Y;
                    count += sy - ScrollBar.ValueY;
                }
            }
            if (ScrollBar.ShowX && r > x)
            {
                int sx = ScrollBar.ValueX, visibleLeft = sx + rect.X, visibleRight = visibleLeft + rect.Width;
                if (force || x < visibleLeft || r > visibleRight)
                {
                    ScrollBar.ValueX = x - rect.X;
                    count += sx - ScrollBar.ValueX;
                }
            }
            return count;
        }

        /// <summary>
        /// 滚动到指定列
        /// </summary>
        /// <param name="i">列</param>
        /// <param name="force">是否强制滚动</param>
        /// <returns>返回滚动量</returns>
        public int ScrollColumn(int i, bool force = false)
        {
            if (rows == null) return 0;
            var cel = rows.First.cells[i];
            var rect = cel.RECT;
            return ScrollColumn(rect, RealRegionFixedColumn(cel.COLUMN.INDEX_REAL), force);
        }

        /// <summary>
        /// 滚动到指定列
        /// </summary>
        /// <param name="column">表头 key</param>
        /// <param name="force">是否强制滚动</param>
        /// <param name="selectCell">是否选中为焦点单元格</param>
        /// <returns>返回滚动量</returns>
        public int ScrollColumn(string column, bool force = false, bool select = false)
        {
            if (select)
            {
                var col = GetColumnByFieldKey(column);
                if (col == null) return 0;
                return ScrollColumn(col, force, select);
            }
            if (rows == null) return 0;
            foreach (var cellColumn in rows.First.cells)
            {
                if (cellColumn.COLUMN.Key == column) return ScrollColumn(cellColumn.RECT, RealRegionFixedColumn(cellColumn.COLUMN.INDEX_REAL), force);
            }
            return 0;
        }

        /// <summary>
        /// 滚动到指定列
        /// </summary>
        /// <param name="column">表头</param>
        /// <param name="force">是否强制滚动</param>
        /// <param name="select">是否选中为焦点单元格</param>
        /// <returns>返回滚动量</returns>
        public int ScrollColumn(Column column, bool force = false, bool select = false)
        {
            if (select)
            {
                if (rows == null || rows.Length == 0) return 0;
                int focusedY = selectedIndex.Length > 0
                    ? selectedIndex[0]
                    : focusedxy == null || focusedxy.Length < 2 ? 0 : focusedxy[1];
                var row = rows[focusedY];
                if (row == null) return 0;
                foreach (var cellColumn in row.cells)
                {
                    if (cellColumn.COLUMN == column)
                    {
                        int x = ScrollColumn(cellColumn.RECT, RealRegionFixedColumn(column.INDEX_REAL), force);
                        if (select) SetFocusedCell(cellColumn);
                        return x;
                    }
                }
                return 0;
            }
            if (rows == null) return 0;
            foreach (var cellColumn in rows.First.cells)
            {
                if (cellColumn.COLUMN == column) return ScrollColumn(cellColumn.RECT, RealRegionFixedColumn(column.INDEX_REAL), force);
            }
            return 0;
        }

        Rectangle RealRegionFixedColumn(int col)
        {
            int x = rect_read.X, width = rect_read.Width, y = rect_read.Y, height = rect_read.Height;
            if (showFixedColumnL && rect_fixed_L.HasValue)
            {
                if (!fixedColumnL!.Contains(col))
                {
                    x = rect_fixed_L.Value.Right;
                    width -= rect_fixed_L.Value.Width;
                }
            }
            if (showFixedColumnR && rect_fixed_R.HasValue)
            {
                if (!fixedColumnR!.Contains(col)) width -= rect_fixed_R.Value.Width;
            }
            return new Rectangle(x, y, width, height);
        }
        int ScrollColumn(Rectangle rect_cel, Rectangle rect, bool force = false) => ScrollColumn(rect_cel.X, rect_cel.Right, rect, force);
        int ScrollColumn(int x, int r, Rectangle rect, bool force = false)
        {
            if (ScrollBar.ShowX)
            {
                int sx = ScrollBar.ValueX, visibleLeft = sx + rect.X, visibleRight = visibleLeft + rect.Width;
                if (force || x < visibleLeft || r > visibleRight)
                {
                    ScrollBar.ValueX = x - rect.X;
                    return sx - ScrollBar.ValueX;
                }
            }
            return 0;
        }

        /// <summary>
        /// 内容滚动到最下面
        /// </summary>
        public void ScrollToEnd()
        {
            if (ScrollBar.ShowY) ScrollBar.Value = ScrollBar.Max;
        }

        #endregion

        /// <summary>
        /// 复制表格数据
        /// </summary>
        /// <param name="row">行</param>
        public bool CopyData(int row)
        {
            try
            {
                var _row = rows?[row];
                if (_row == null) return false;
                var vals = new List<string?>(_row.cells.Length);
                foreach (var cell in _row.cells) vals.Add(cell.ToString());
                this.ClipboardSetText(string.Join("\t", vals));
                return true;
            }
            catch { }
            return false;
        }

        /// <summary>
        /// 复制表格数据
        /// </summary>
        /// <param name="row">行</param>
        public bool CopyData(int[] row)
        {
            if (rows != null)
            {
                try
                {
                    var rowtmp = new List<string?>(row.Length);
                    foreach (var it in row)
                    {
                        var _row = rows[it];
                        if (_row == null) continue;
                        var vals = new List<string?>(_row.cells.Length);
                        foreach (var cell in _row.cells) vals.Add(cell.ToString());
                        rowtmp.Add(string.Join("\t", vals));
                    }
                    this.ClipboardSetText(string.Join("\n", rowtmp));
                    return true;
                }
                catch { }
            }
            return false;
        }

        /// <summary>
        /// 复制表格数据
        /// </summary>
        /// <param name="row">行</param>
        /// <param name="column">列</param>
        public bool CopyData(int row, int column)
        {
            var _row = rows?[row];
            if (_row == null) return false;
            var vals = _row.cells[column].ToString();
            if (vals == null) return false;
            this.ClipboardSetText(vals);
            return true;
        }

        /// <summary>
        /// 复制表格数据
        /// </summary>
        public bool CopyData(CELL cell)
        {
            if (cell != null)
            {
                try
                {
                    var vals = cell.ToString();
                    if (vals == null) return false;
                    this.ClipboardSetText(vals);
                    return true;
                }
                catch { }
            }
            return false;
        }

        /// <summary>
        /// 获取排序序号
        /// </summary>
        public int[] SortIndex()
        {
            if (SortData == null)
            {
                if (dataTmp == null || dataTmp.rows.Length == 0) return new int[0];
                return dataTmp.GetInts();
            }
            else return SortData;
        }

        /// <summary>
        /// 设置排序序号
        /// </summary>
        /// <param name="data">序号数据</param>
        public void SetSortIndex(int[]? data)
        {
            SortData = data;
            if (LoadLayout()) Invalidate();
        }

        /// <summary>
        /// 获取排序数据
        /// </summary>
        public object[] SortList()
        {
            if (dataTmp == null || dataTmp.rows.Length == 0) return new object[0];
            if (SortData == null) return dataTmp.GetRecord();
            else return dataTmp.GetRecord(SortData);
        }

        /// <summary>
        /// 获取排序数据
        /// </summary>
        public T[] SortList<T>()
        {
            if (dataTmp == null || dataTmp.rows.Length == 0) return new T[0];
            var list = SortData == null ? dataTmp.GetRecord() : dataTmp.GetRecord(SortData);
            var tmp = new List<T>(list.Length);
            foreach (var it in list)
            {
                if (it is T item) tmp.Add(item);
            }
            return tmp.ToArray();
        }

        /// <summary>
        /// 设置排序数据
        /// </summary>
        public void SetSortList(IList<object>? data)
        {
            if (data == null)
            {
                SortData = null;
                if (LoadLayout()) Invalidate();
                return;
            }
            if (dataTmp == null) return;
            var rows = dataTmp.rows;
            if (rows.Length == 0) return;
            var list = new List<int>(rows.Length);
            foreach (var it in data)
            {
                var index = dataTmp.FindRecordIndex(it);
                if (index.HasValue) list.Add(index.Value);
            }
            SortData = list.ToArray();
            if (LoadLayout()) Invalidate();
        }

        /// <summary>
        /// 按列SortMode排序
        /// </summary>
        /// <param name="col">列</param>
        public void Sort(Column col)
        {
            bool emptySortData = SortData == null;
            if (col.SortMode == SortMode.ASC) SortDataASC(col);
            else if (col.SortMode == SortMode.DESC) SortDataDESC(col);
            else SortData = null;
            if (emptySortData && SortData == null) return;
            LoadLayout();
            Invalidate();
            OnSortRows(col.INDEX);
        }

        /// <summary>
        /// 获取表头排序序号
        /// </summary>
        public int[] SortColumnsIndex()
        {
            if (SortHeader == null)
            {
                if (columns == null || columns.Count == 0) return new int[0];
                var list = new int[columns.Count];
                for (int i = 0; i < columns.Count; i++) list[i] = i;
                return list;
            }
            else return SortHeader;
        }

        /// <summary>
        /// 设置表头排序序号
        /// </summary>
        /// <param name="data">序号数据</param>
        public void SetSortColumnsIndex(int[]? data)
        {
            SortHeader = data;
            if (LoadLayout()) Invalidate();
        }

        /// <summary>
        /// 获取表头排序数据
        /// </summary>
        public Column[] SortColumnsList()
        {
            if (columns == null || columns.Count == 0) return new Column[0];
            if (SortHeader == null)
            {
                var list = new Column[columns.Count];
                for (int i = 0; i < columns.Count; i++) list[i] = columns[i];
                return list;
            }
            else
            {
                var list = new List<Column>(columns.Count);
                foreach (var i in SortHeader) list.Add(columns[i]);
                return list.ToArray();
            }
        }

        /// <summary>
        /// 获取表头真实索引
        /// </summary>
        public int GetColumnRealIndex(Column column) => column.INDEX_REAL;

        /// <summary>
        /// 获取区域
        /// </summary>
        /// <param name="row">行</param>
        /// <param name="column">列</param>
        public Rectangle CellRectangle(int row, int column)
        {
            try
            {
                var _row = rows?[row];
                if (_row == null) return Rectangle.Empty;
                var cel = _row.cells[column];
                var db = CellContains(rows!.List, false, 0, 0);
                if (db == null) return RealRect(cel.RECT, 0, 0);
                else return RealRect(cel.RECT, db.offset_xi, db.offset_y);
            }
            catch { }
            return Rectangle.Empty;
        }

        /// <summary>
        /// 导出表格数据
        /// </summary>
        /// <param name="enableRender">启用插槽</param>
        /// <param name="toString">使用toString</param>
        public DataTable? ToDataTable(bool enableRender = true, bool toString = true)
        {
            if (dataTmp == null || dataTmp.rows.Length == 0) return null;
            var dt = new DataTable();

            Dictionary<string, Column> dir_columns;

            #region 处理表头

            if (rows == null)
            {
                dir_columns = new Dictionary<string, Column>(0);
                foreach (var column in dataTmp.columns) dt.Columns.Add(new DataColumn(column.key) { Caption = column.text });
            }
            else
            {
                dir_columns = new Dictionary<string, Column>(dataTmp.columns.Length);
                var columns = new Dictionary<string, DataColumn>(dataTmp.columns.Length);
                foreach (var column in dataTmp.columns) columns.Add(column.key, new DataColumn(column.key) { Caption = column.text });
                foreach (var item in rows.List[0].cells)
                {
                    var column = item.COLUMN;
                    dir_columns.Add(column.Key, column);
                    if (!string.IsNullOrWhiteSpace(column.Title) && columns.TryGetValue(column.Key, out var find)) find.Caption = column.Title;
                }
                foreach (var item in columns) dt.Columns.Add(item.Value);
            }

            #endregion

            if (toString)
            {
                dataTmp.ForRow(row =>
                {
                    var data = new List<object?>(row.cells.Count);
                    foreach (var cell in row.cells)
                    {
                        var obj = row[cell.Key];
                        if (enableRender && dir_columns.TryGetValue(cell.Key, out var column) && column.Render != null) obj = column.Render(obj, row.record, row.i);

                        if (obj is IList<ICell> cells)
                        {
                            var cs = new List<string?>(cells.Count);
                            foreach (var it in cells)
                            {
                                var str = it.ToString();
                                if (str != null) cs.Add(str);
                            }
                            if (cs.Count > 0) data.Add(string.Join(" ", cs));
                            else data.Add(null);
                        }
                        else data.Add(obj);
                    }
                    dt.Rows.Add(data.ToArray());
                });
            }
            else
            {
                dataTmp.ForRow(row =>
                {
                    var data = new List<object?>(row.cells.Count);
                    foreach (var cell in row.cells)
                    {
                        var obj = row[cell.Key];
                        if (enableRender && dir_columns.TryGetValue(cell.Key, out var column) && column.Render != null) obj = column.Render(obj, row.record, row.i);
                        data.Add(obj);
                    }
                    dt.Rows.Add(data.ToArray());
                });
            }
            return dt;
        }

        #region 树

        /// <summary>
        /// 展开全部
        /// </summary>
        /// <param name="value">展开或折叠</param>
        public void ExpandAll(bool value = true)
        {
            if (dataTmp == null) return;
            int count = 0;
            foreach (var it in dataTmp.RowsCache)
            {
                if (it.has_expand)
                {
                    if (it.expand == value) continue;
                    if (OnExpandChanged(it.record, value))
                    {
                        if (it.SetExpand(value) && isMVVM) continue;
                        count++;
                    }
                }
            }
            if (count > 0)
            {
                if (LoadLayout()) Invalidate();
            }
        }

        /// <summary>
        /// 展开或折叠
        /// </summary>
        /// <param name="record">元数据</param>
        /// <param name="value">展开或折叠</param>
        public void Expand(object record, bool value = true)
        {
            if (dataTmp == null) return;
            var row = dataTmp?.FindRecord(record);
            if (row == null || !row.has_expand) return;
            if (OnExpandChanged(record, value))
            {
                if (row.SetExpand(value) && isMVVM) return;
                if (LoadLayout()) Invalidate();
            }
        }

        /// <summary>
        /// 展开全部父级
        /// </summary>
        /// <param name="record">行数据</param>
        public void ExpandAllParent(object record, bool value)
        {
            if (dataTmp == null) return;
            var record_tmp = record;
            int count = 0;
            while (true)
            {
                var row_tmp = dataTmp.FindRecord(record_tmp);
                if (row_tmp == null)
                {
                    if (count > 0 && LoadLayout()) Invalidate();
                    return;
                }
                if (row_tmp.has_expand && row_tmp.expand != value)
                {
                    count++;
                    row_tmp.SetExpand(value);
                }
                if (row_tmp.fid == null)
                {
                    if (count > 0 && LoadLayout()) Invalidate();
                    return;
                }
                record_tmp = row_tmp.fid;
            }

        }

        #endregion

        /// <summary>
        /// 获取当前可见区域的行范围。
        /// </summary>
        /// <returns>
        /// 长度为 2 的数组：<c>[0]</c> 为开始行，<c>[1]</c> 为结束行（闭区间，从 0 开始，不含表头）；
        /// 当前没有任何可见行时返回 <see langword="null"/>。
        /// </returns>
        /// <remarks>
        /// 行序号按当前显示顺序计算（不含表头，从 0 开始），排序、树形节点折叠/展开后同样适用；
        /// 被固定表头遮挡的部分不计入可见范围。
        /// </remarks>
        public int[]? GetVisibleRange()
        {
            if (rows == null) return null;
            int height = rect_read.Height;
            if (height < 1) return null;
            int sy = ScrollBarRealY;
            int top = rect_read.Y, bottom = rect_read.Bottom;
            //固定表头始终绘制在顶部，被其遮挡的行不算可见
            if (fixedHeader && visibleHeader) top += rows.HeaderHeight;
            if (top >= bottom) return null;
            var list = rows.List;
            //行按 Y 递增排列，二分定位第一条越过顶界的行
            int lo = 1, hi = list.Length - 1, i = -1;
            while (lo <= hi)
            {
                int mid = (lo + hi) >> 1;
                if (list[mid].RECT.Bottom - sy <= top) lo = mid + 1;
                else { i = mid; hi = mid - 1; }
            }
            int start = -1, end = -1;
            for (; i > 0 && i < list.Length; i++)
            {
                var it = list[i];
                if (it.RECT.Y - sy >= bottom) break;
                if (it.Type != RowType.None) continue;
                int index = it.INDEX - 1;
                if (start < 0) start = index;
                end = index;
            }
            return new int[] { start, end };
        }

        public CELL? HitTest(int x, int y)
        {
            if (rows == null) return null;
            return CellContains(rows.List, false, x, y)?.cell;
        }

        public CELL? HitTest(int x, int y, out int i_row, out int i_cel)
        {
            if (rows == null)
            {
                i_row = i_cel = 0;
                return null;
            }
            var db = CellContains(rows.List, false, x, y);
            if (db == null)
            {
                i_row = i_cel = 0;
                return null;
            }
            else
            {
                i_row = db.i_row;
                i_cel = db.i_cel;
                return db.cell;
            }
        }

        public CELL? HitTest(int x, int y, out int r_x, out int r_y, out int offset_x, out int offset_xi, out int offset_y, out int i_row, out int i_cel)
        {
            if (rows == null)
            {
                r_x = r_y = offset_x = offset_xi = offset_y = i_row = i_cel = 0;
                return null;
            }
            var db = CellContains(rows.List, false, x, y);
            if (db == null)
            {
                r_x = r_y = offset_x = offset_xi = offset_y = i_row = i_cel = 0;
                return null;
            }
            else
            {
                r_x = db.x;
                r_y = db.y;
                offset_x = db.offset_x;
                offset_xi = db.offset_xi;
                offset_y = db.offset_y;
                i_row = db.i_row;
                i_cel = db.i_cel;
                return db.cell;
            }
        }

        public CELL? HitTest(int x, int y, out int r_x, out int r_y, out int offset_x, out int offset_xi, out int offset_y, out int i_row, out int i_cel, out CELLDBMode mode)
        {
            if (rows == null)
            {
                mode = 0;
                r_x = r_y = offset_x = offset_xi = offset_y = i_row = i_cel = 0;
                return null;
            }
            var db = CellContains(rows.List, false, x, y);
            if (db == null)
            {
                mode = CELLDBMode.None;
                r_x = r_y = offset_x = offset_xi = offset_y = i_row = i_cel = 0;
                return null;
            }
            else
            {
                mode = db.mode;
                r_x = db.x;
                r_y = db.y;
                offset_x = db.offset_x;
                offset_xi = db.offset_xi;
                offset_y = db.offset_y;
                i_row = db.i_row;
                i_cel = db.i_cel;
                return db.cell;
            }
        }

        public Bitmap? DrawBitmap(bool full)
        {
            if (full && (ScrollBar.ShowX || ScrollBar.ShowY))
            {
                var rect = new Rectangle(0, 0, rect_read.Width, rect_read.Height);
                if (ScrollBar.ShowX) rect.Width = ScrollBar.MaxX;
                if (ScrollBar.ShowY) rect.Height = ScrollBar.MaxY;
                if (rect.Width == 0 || rect.Height == 0) return null;
                LoadLayout(rect);
                var bmp = new Bitmap(rect.Width, rect.Height);
                using (var g = Graphics.FromImage(bmp).High(Dpi))
                {
                    try
                    {
                        var args = new DrawEventArgs(g, rect);
                        OnDrawBg(args);
                        OnDraw(args);
                    }
                    catch { }
                    this.PaintBadge(g);
                }
                LoadLayout();
                return bmp;
            }
            return DrawBitmap();
        }

        #endregion

        #region 渲染

        public void Invalidate(int row)
        {
            if (ThreadState == null)
            {
                if (rows == null) return;
                var it = rows[row];
                if (it == null) return;
                var rect = it.RECT;
                int sy = ScrollBarRealY;
                Invalidate(new Rectangle(rect.X, rect.Y - sy, rect.Width, rect.Height));
            }
        }
        public void Invalidate(int row, int column)
        {
            if (ThreadState == null)
            {
                if (rows == null) return;
                var it = rows[row];
                if (it == null) return;
                var rect = it.cells[column].RECT;
                int sx = ScrollBar.ValueX, sy = ScrollBarRealY;
                Invalidate(new Rectangle(rect.X - sx, rect.Y - sy, rect.Width, rect.Height));
            }
        }

        #endregion

        #region 合并单元格

        CellRange[]? CellRanges;
        public void AddMergedRegion(CellRange range)
        {
            if (CellRanges == null) CellRanges = new CellRange[1] { range };
            else
            {
                var tmp = new List<CellRange>(CellRanges.Length + 1);
                tmp.AddRange(CellRanges);
                tmp.Add(range);
                CellRanges = tmp.ToArray();
            }
            Invalidate();
        }
        public void AddMergedRegion(CellRange[] ranges)
        {
            if (CellRanges == null) CellRanges = ranges;
            else
            {
                var tmp = new List<CellRange>(CellRanges.Length + ranges.Length);
                tmp.AddRange(CellRanges);
                tmp.AddRange(ranges);
                CellRanges = tmp.ToArray();
            }
            Invalidate();
        }
        public bool ContainsMergedRegion(CellRange range)
        {
            if (CellRanges == null) return false;
            else
            {
                var tmp = new List<int>(CellRanges.Length);
                foreach (var it in CellRanges) tmp.Add(it.GetHashCode());
                return tmp.Contains(range.GetHashCode());
            }
        }
        public void ClearMergedRegion()
        {
            CellRanges = null;
            Invalidate();
        }

        #endregion

        #region 本地化

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.AddListener();
            if (dataOne) LoadLayout();
        }

        public void HandleEvent(EventType id, object? tag)
        {
            switch (id)
            {
                case EventType.LANG:
                    if (ColumnsHasLocalization() && LoadLayout()) Invalidate();
                    break;
            }
        }

        bool ColumnsHasLocalization()
        {
            if (columns == null) return false;
            foreach (var column in columns)
            {
                if (column.LocalizationTitle == null) continue;
                return true;
            }
            return false;
        }

        #endregion
    }

    #region 表头

    /// <summary>
    /// 复选框表头
    /// </summary>
    public class ColumnCheck : ColumnICheck
    {
        public ColumnCheck(string key) : base(key, "")
        {
        }

        public ColumnCheck(string key, string title) : base(key, title)
        {
            NoTitle = false;
        }

        bool _checked = false;
        /// <summary>
        /// 选中状态
        /// </summary>
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked == value) return;
                _checked = value;
                OnCheck();
                CheckState = value ? CheckState.Checked : CheckState.Unchecked;

                PARENT?.CheckAll(INDEX, this, value);
            }
        }

        CheckState checkState = CheckState.Unchecked;
        /// <summary>
        /// 选中状态
        /// </summary>
        public CheckState CheckState
        {
            get => checkState;
            internal set
            {
                if (checkState == value) return;
                checkState = value;
                PARENT?.OnICheckedOverallChanged(this, value);
                bool __checked = value == CheckState.Checked;
                if (_checked != __checked)
                {
                    _checked = __checked;
                    OnCheck();
                }
                if (value != CheckState.Unchecked)
                {
                    checkStateOld = value;
                    PARENT?.Invalidate();
                }
            }
        }

        /// <summary>
        /// 点击时自动改变选中状态
        /// </summary>
        public bool AutoCheck { get; set; } = true;
        public Column SetAutoCheck(bool value = false)
        {
            AutoCheck = value;
            return this;
        }

        void OnCheck()
        {
            ThreadCheck?.Dispose();
            if (PARENT != null && PARENT.IsHandleCreated)
            {
                if (Config.HasAnimation(nameof(Table)))
                {
                    AnimationCheck = true;
                    if (!_checked && checkStateOld == CheckState.Checked && CheckState == CheckState.Indeterminate)
                    {
                        AnimationCheck = false;
                        AnimationCheckValue = 1F;
                        PARENT.Invalidate();
                    }
                    else
                    {
                        ThreadCheck = new AnimationTask(new AnimationLinearFConfig(PARENT, i =>
                        {
                            AnimationCheckValue = i;
                            PARENT.Invalidate();
                            return true;
                        }, 20).SetValue(AnimationCheckValue, _checked, 0.2F).SetEnd(() => AnimationCheck = false));
                    }
                }
                else
                {
                    AnimationCheckValue = _checked ? 1F : 0F;
                    PARENT.Invalidate();
                }
            }
        }

        internal bool AnimationCheck = false;
        internal float AnimationCheckValue = 0;

        AnimationTask? ThreadCheck;

        internal CheckState checkStateOld = CheckState.Unchecked;

        internal bool NoTitle { get; set; } = true;

        public Func<bool, object?, int, int, bool>? Call { get; set; }
    }

    /// <summary>
    /// 单选框表头
    /// </summary>
    public class ColumnRadio : ColumnICheck
    {
        /// <summary>
        /// 单选框表头
        /// </summary>
        /// <param name="key">绑定名称</param>
        /// <param name="title">显示文字</param>
        public ColumnRadio(string key, string title) : base(key, title)
        {
            Align = ColumnAlign.Center;
        }

        /// <summary>
        /// 点击时自动改变选中状态
        /// </summary>
        public bool AutoCheck { get; set; } = true;
        public Column SetAutoCheck(bool value = false)
        {
            AutoCheck = value;
            return this;
        }

        public Func<bool, object?, int, int, bool>? Call { get; set; }
    }

    /// <summary>
    /// 开关表头
    /// </summary>
    public class ColumnSwitch : ColumnICheck
    {
        /// <summary>
        /// 开关表头
        /// </summary>
        /// <param name="key">绑定名称</param>
        /// <param name="title">显示文字</param>
        public ColumnSwitch(string key, string title) : base(key, title) { }

        /// <summary>
        /// 开关表头
        /// </summary>
        /// <param name="key">绑定名称</param>
        /// <param name="title">显示文字</param>
        /// <param name="align">对齐方式</param>
        public ColumnSwitch(string key, string title, ColumnAlign align) : base(key, title, align) { }

        /// <summary>
        /// 点击时自动改变选中状态
        /// </summary>
        public bool AutoCheck { get; set; } = true;
        public Column SetAutoCheck(bool value = false)
        {
            AutoCheck = value;
            return this;
        }

        public Func<bool, object?, int, int, bool>? Call { get; set; }
    }

    public class ColumnICheck : Column
    {
        public ColumnICheck(string key, string title) : base(key, title)
        {
        }

        public ColumnICheck(string key, string title, ColumnAlign align) : base(key, title, align) { }

        /// <summary>
        /// 插槽
        /// </summary>
        public new Func<object?, object, int, object?>? Render { get; }

        #region 插槽

        internal Func<object?, bool>? _in;
        internal Func<bool, object?>? _out;
        public ColumnICheck SetRender(Func<object?, bool> IN, Func<bool, object?> OUT)
        {
            _in = IN;
            _out = OUT;
            return this;
        }
        public ColumnICheck SetRender<T>(Func<T, bool> IN, Func<bool, object?> OUT)
        {
            _in = value =>
            {
                if (value is T t) return IN(t);
                throw new Exception("error value type");
            };
            _out = OUT;
            return this;
        }
        public ColumnICheck SetRenderClear()
        {
            _in = null;
            _out = null;
            return this;
        }

        #endregion
    }

    public class TemplateColumn : Column
    {
        /// <summary>
        /// 表头
        /// </summary>
        /// <param name="key">绑定名称</param>
        /// <param name="title">显示文字</param>
        public TemplateColumn(string key, string title) : base(key, title) { }

        internal virtual Table.Template CreateCell(Table table, TemplateColumn column, PropertyDescriptor? prop, object? ov, object value) => new Table.Template(table, column, prop, ov, new ICell[] { GetCellValue(value) });

        public virtual ICell GetCellValue(object? value) => new CellText(value?.ToString() ?? string.Empty);
    }

    /// <summary>
    /// 拖拽手柄列
    /// </summary>
    public class ColumnSort : Column
    {
        public ColumnSort() : base("tsort", "")
        {
        }
    }

    public class Column<T> : Column
    {
        /// <summary>
        /// 表头
        /// </summary>
        /// <param name="key">绑定名称</param>
        /// <param name="title">显示文字</param>
        public Column(string key, string title) : base(key, title) { }

        /// <summary>
        /// 表头
        /// </summary>
        /// <param name="key">绑定名称</param>
        /// <param name="title">显示文字</param>
        /// <param name="align">对齐方式</param>
        public Column(string key, string title, ColumnAlign align) : base(key, title, align) { }

        Func<object?, T, int, object?>? render;
        /// <summary>
        /// 插槽
        /// </summary>
        public new Func<object?, T, int, object?>? Render
        {
            set
            {
                if (render == value) return;
                render = value;
                if (render == null) base.Render = null;
                else
                {
                    base.Render = (val, record, index) =>
                    {
                        if (record is T recordT)
                        {
                            var value = render(val, recordT, index);
                            return value;
                        }
                        return null;
                    };
                }
            }
        }
    }

    /// <summary>
    /// 丰富标识列 (弃用SelectItem.SubText, Sub, Online)
    /// </summary>
    public class ColumnSelect : Column
    {
        /// <summary>
        /// 表头
        /// </summary>
        /// <param name="key">绑定名称</param>
        /// <param name="title">显示文字</param>
        public ColumnSelect(string key, string title) : base(key, title) { }

        /// <summary>
        /// 表头
        /// </summary>
        /// <param name="key">绑定名称</param>
        /// <param name="title">显示文字</param>
        /// <param name="align">对齐方式</param>
        public ColumnSelect(string key, string title, ColumnAlign align) : base(key, title, align) { }

        /// <summary>
        /// 列值显示类型
        /// </summary>
        public SelectCellType CellType { get; set; } = SelectCellType.Both;

        /// <summary>
        /// 显示项成员 (SelectItem.Tag为值)
        /// </summary>
        public List<SelectItem> Items { get; set; } = new List<SelectItem>();

        /// <summary>
        /// 获取选择项
        /// </summary>
        /// <param name="val">项值</param>
        /// <returns></returns>
        public SelectItem? this[object? val]
        {
            get
            {
                foreach (var item in Items)
                {
                    if (item.Tag == val || item.Tag.Equals(val)) return item;
                }
                return null;
            }
        }

        public int? MaxCount { get; set; }

        /// <summary>
        /// 图标比例（相对字体高度，对齐 Input.IconRatio，默认 0.7）
        /// </summary>
        public float IconRatio { get; set; } = .7F;

        /// <summary>
        /// 图标与文本/箭头间距比例（相对字体高度，对齐 Input.IconGap，默认 0.25）
        /// </summary>
        public float IconGap { get; set; } = .25F;

        /// <summary>
        /// 是否列表样式
        /// </summary>
        public bool List { get; set; } = true;

        /// <summary>
        /// 菜单弹出位置
        /// </summary>
        public TAlignFrom Placement { get; set; } = TAlignFrom.BL;

        /// <summary>
        /// 是否列表自动宽度
        /// </summary>
        public bool ListAutoWidth { get; set; } = true;

        /// <summary>
        /// 下拉圆角
        /// </summary>
        public int? DropDownRadius { get; set; }

        /// <summary>
        /// 下拉箭头是否显示
        /// </summary>
        public bool DropDownArrow { get; set; }

        /// <summary>
        /// 下拉边距
        /// </summary>
        public Size DropDownPadding { get; set; } = new Size(12, 5);

        /// <summary>
        /// 下拉文本方向
        /// </summary>
        public TAlign DropDownTextAlign { get; set; } = TAlign.Left;

        /// <summary>
        /// 是否显示下拉箭头
        /// </summary>
        public bool ShowArrow { get; set; }

        #region 设置

        public ColumnSelect SetItems(params SelectItem[] list)
        {
            Items = new List<SelectItem>(list);
            return this;
        }
        public ColumnSelect SetItems(IList<SelectItem> list)
        {
            Items = new List<SelectItem>(list);
            return this;
        }
        public ColumnSelect SetCellType(SelectCellType value)
        {
            CellType = value;
            return this;
        }
        public ColumnSelect SetMaxCount(int? value)
        {
            MaxCount = value;
            return this;
        }
        public ColumnSelect SetIconRatio(float value)
        {
            IconRatio = value;
            return this;
        }
        public ColumnSelect SetIconGap(float value)
        {
            IconGap = value;
            return this;
        }
        public ColumnSelect SetList(bool value = true)
        {
            List = value;
            return this;
        }
        public ColumnSelect SetPlacement(TAlignFrom value)
        {
            Placement = value;
            return this;
        }
        public ColumnSelect SetListAutoWidth(bool value = false)
        {
            ListAutoWidth = value;
            return this;
        }
        public ColumnSelect SetDropDownRadius(int? value)
        {
            DropDownRadius = value;
            return this;
        }
        public ColumnSelect SetDropDownArrow(bool value = true)
        {
            DropDownArrow = value;
            return this;
        }
        public ColumnSelect SetDropDownPadding(Size value)
        {
            DropDownPadding = value;
            return this;
        }
        public ColumnSelect SetDropDownPadding(int x, int y)
        {
            DropDownPadding = new Size(x, y);
            return this;
        }
        public ColumnSelect SetDropDownTextAlign(TAlign value)
        {
            DropDownTextAlign = value;
            return this;
        }
        public ColumnSelect SetShowArrow(bool value = true)
        {
            ShowArrow = value;
            return this;
        }

        #endregion
    }

    /// <summary>
    /// 表头
    /// </summary>
    public class Column
    {
        /// <summary>
        /// 表头
        /// </summary>
        /// <param name="key">绑定名称</param>
        /// <param name="title">显示文字</param>
        public Column(string key, string title)
        {
            Key = key;
            _title = title;
        }

        /// <summary>
        /// 表头
        /// </summary>
        /// <param name="key">绑定名称</param>
        /// <param name="title">显示文字</param>
        /// <param name="align">对齐方式</param>
        public Column(string key, string title, ColumnAlign align)
        {
            Key = key;
            _title = title;
            Align = align;
        }

        /// <summary>
        /// 绑定名称
        /// </summary>
        public string Key { get; set; }

        string _title;
        /// <summary>
        /// 显示文字
        /// </summary>
        public string Title
        {
            get => Localization.GetLangIN(LocalizationTitle, _title, new string[] { "{id}", Key });
            set
            {
                if (_title == value) return;
                _title = value;
                Invalidates();
            }
        }

        [Description("显示文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationTitle { get; set; }

        bool visible = true;
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Visible
        {
            get => visible;
            set
            {
                if (visible == value) return;
                visible = value;
                Invalidates();
            }
        }

        /// <summary>
        /// 返回当前列的显示索引
        /// </summary>
        public int VisibleIndex
        {
            get
            {
                if (PARENT?.rows == null || PARENT.rows.Length == 0) return -1;
                foreach (var col in PARENT.rows.First.cells)
                {
                    if (col.COLUMN == this) return col.INDEX;
                }
                return INDEX;
            }
        }

        /// <summary>
        /// 对齐方式
        /// </summary>
        public ColumnAlign Align { get; set; } = ColumnAlign.Left;

        /// <summary>
        /// 表头对齐方式
        /// </summary>
        public ColumnAlign? ColAlign { get; set; }

        /// <summary>
        /// 列宽度
        /// </summary>
        public string? Width { get; set; }

        /// <summary>
        /// 宽度（像素）
        /// </summary>
        public int WidthPixel { get; internal set; }

        /// <summary>
        /// 列最大宽度
        /// </summary>
        public string? MaxWidth { get; set; }

        /// <summary>
        /// 列最小宽度
        /// </summary>
        public string? MinWidth { get; set; }

        /// <summary>
        /// 只读
        /// </summary>
        public bool ReadOnly { get; set; }

        /// <summary>
        /// 超过宽度将自动省略
        /// </summary>
        public bool Ellipsis { get; set; }

        bool lineBreak = false;
        /// <summary>
        /// 自动换行
        /// </summary>
        public bool LineBreak
        {
            get => lineBreak;
            set
            {
                if (lineBreak == value) return;
                lineBreak = value;
                Invalidates();
            }
        }

        bool colBreak = false;
        /// <summary>
        /// 表头自动换行
        /// </summary>
        public bool ColBreak
        {
            get => colBreak;
            set
            {
                if (colBreak == value) return;
                colBreak = value;
                Invalidates();
            }
        }

        bool wrap = false;
        /// <summary>
        /// 单元格内子元素自动换行
        /// </summary>
        public bool Wrap
        {
            get => wrap;
            set
            {
                if (wrap == value) return;
                wrap = value;
                Invalidates();
            }
        }

        int wrapCount = 0;
        /// <summary>
        /// 每行子元素数量，>0 按数量换行，<=0 回退宽度贪心换行
        /// </summary>
        public int WrapCount
        {
            get => wrapCount;
            set
            {
                if (wrapCount == value) return;
                wrapCount = value;
                Invalidates();
            }
        }

        TableWrapGap wrapGapX = TableWrapGap.Fixed;
        /// <summary>
        /// 行内水平间距模式
        /// </summary>
        public TableWrapGap WrapGapX
        {
            get => wrapGapX;
            set
            {
                if (wrapGapX == value) return;
                wrapGapX = value;
                Invalidates();
            }
        }

        TableWrapGap wrapGapY = TableWrapGap.Fixed;
        /// <summary>
        /// 行间垂直间距模式
        /// </summary>
        public TableWrapGap WrapGapY
        {
            get => wrapGapY;
            set
            {
                if (wrapGapY == value) return;
                wrapGapY = value;
                Invalidates();
            }
        }

        bool _fixed = false;
        /// <summary>
        /// 列是否固定
        /// </summary>
        public bool Fixed
        {
            get => _fixed;
            set
            {
                if (_fixed == value) return;
                _fixed = value;
                Invalidates();
            }
        }

        /// <summary>
        /// 列可编辑
        /// </summary>
        public bool Editable { get; set; } = true;

        #region 排序

        bool sortorder = false;
        /// <summary>
        /// 启用排序
        /// </summary>
        public bool SortOrder
        {
            get => sortorder;
            set
            {
                if (sortorder == value) return;
                sortorder = value;
                Invalidate();
            }
        }

        SortMode sortMode = SortMode.NONE;
        /// <summary>
        /// 排序模式
        /// </summary>
        public SortMode SortMode
        {
            get => sortMode;
            set
            {
                if (sortMode == value) return;
                if (PARENT == null || PARENT.rows == null)
                {
                    sortMode = value;
                    Invalidate();
                    return;
                }
                foreach (var item in PARENT.rows.First.cells)
                {
                    if (item.COLUMN.SortOrder) item.COLUMN.sortMode = SortMode.NONE;
                }
                sortMode = value;
                Invalidate();
            }
        }

        #endregion

        #region 筛选

        /// <summary>
        /// 存在筛选
        /// </summary>
        public bool HasFilter { get; private set; }

        FilterOption? filter { get; set; }
        /// <summary>
        /// 用户筛选选项
        /// </summary>
        public FilterOption? Filter
        {
            get => filter;
            set
            {
                filter = value;
                if (filter == null) HasFilter = false;
                else HasFilter = true;
                Invalidate();
            }
        }

        #endregion

        #region 格式化

        /// <summary>
        /// 格式化显示（如日期：D, yyyy-MM-dd, dd MMM yyyy..., 数字格式化：C, D5, P2, 0.###...）
        /// </summary>
        public string? DisplayFormat { get; set; }

        /// <summary>
        /// 返回格式化的字符串
        /// </summary>
        /// <param name="value">数据</param>
        /// <returns></returns>
        public string? GetDisplayText(object? value) => GetDisplayText(value, DisplayFormat);

        /// <summary>
        /// 返回格式化的字符串
        /// </summary>
        /// <param name="value">数据</param>
        /// <param name="format">格式化</param>
        /// <returns></returns>
        internal static string? GetDisplayText(object? value, string? format)
        {
            if (value.IsNull()) return null;
            else
            {
                if (format == null || string.IsNullOrEmpty(format))
                {
                    if (value is IList<ICell> cells)
                    {
                        var cs = new List<string?>(cells.Count);
                        foreach (var it in cells)
                        {
                            var str = it.ToString();
                            if (str != null) cs.Add(str);
                        }
                        if (cs.Count > 0) return string.Join(" ", cs);
                    }
                    return value?.ToString();
                }
                try
                {
                    if (format.Contains("{0:")) return string.Format(format, value);
                    return string.Format("{0:" + format + "}", value);
                }
                catch
                {
                    return value?.ToString();
                }
            }
        }

        #endregion

        #region 汇总

        /// <summary>
        /// 汇总栏选项
        /// </summary>
        public SummaryItemOption? SummaryItem { get; set; }

        #endregion

        /// <summary>
        /// 列可拖拽
        /// </summary>
        public bool DragSort { get; set; } = true;

        /// <summary>
        /// 树形列
        /// </summary>
        public string? KeyTree { get; set; }

        /// <summary>
        /// 列样式
        /// </summary>
        public Table.CellStyleInfo? Style { get; set; }

        /// <summary>
        /// 标题列样式
        /// </summary>
        public Table.CellStyleInfo? ColStyle { get; set; }

        /// <summary>
        /// 用户定义数据
        /// </summary>
        public object? Tag { get; set; }

        #region 内部

        internal Table? PARENT { get; set; }
        public int INDEX { get; internal set; }
        public int INDEX_REAL { get; internal set; }
        void Invalidate()
        {
            if (PARENT == null) return;
            if (PARENT.LoadLayout()) PARENT.Invalidate();
        }
        void Invalidates()
        {
            if (PARENT == null) return;
            PARENT.ExtractHeaderFixed();
            if (PARENT.LoadLayout()) PARENT.Invalidate();
        }

        internal bool SetSortMode(SortMode value)
        {
            if (sortMode == value) return false;
            sortMode = value;
            return true;
        }

        #endregion

        /// <summary>
        /// 插槽
        /// </summary>
        public Func<object?, object, int, object?>? Render { get; set; }

        #region 设置

        /// <summary>
        /// 设置显示文字
        /// </summary>
        public Column SetTitle(string value, string? localization = null)
        {
            _title = value;
            LocalizationTitle = localization;
            return this;
        }

        /// <summary>
        /// 设置国际化显示文本
        /// </summary>
        public Column SetLocalizationTitle(string? value)
        {
            LocalizationTitle = value;
            return this;
        }

        /// <summary>
        /// 设置国际化显示文本（后面插入id）
        /// </summary>
        public Column SetLocalizationTitleID(string value)
        {
            LocalizationTitle = value + "{id}";
            return this;
        }

        /// <summary>
        /// 设置是否显示
        /// </summary>
        public Column SetVisible(bool value = false)
        {
            Visible = value;
            return this;
        }

        /// <summary>
        /// 设置对齐方式
        /// </summary>
        public Column SetAlign(ColumnAlign value = ColumnAlign.Center)
        {
            Align = value;
            return this;
        }

        /// <summary>
        /// 设置表头对齐方式
        /// </summary>
        public Column SetColAlign(ColumnAlign value = ColumnAlign.Center)
        {
            ColAlign = value;
            return this;
        }

        /// <summary>
        /// 设置对齐方式
        /// </summary>
        /// <param name="value">内容对齐方式</param>
        /// <param name="col">表头对齐方式</param>
        public Column SetAligns(ColumnAlign value = ColumnAlign.Center, ColumnAlign col = ColumnAlign.Center)
        {
            Align = value;
            ColAlign = col;
            return this;
        }

        #region 列宽

        /// <summary>
        /// 设置列宽度
        /// </summary>
        public Column SetWidth(string? value = null)
        {
            Width = value;
            return this;
        }

        /// <summary>
        /// 设置列自动宽度
        /// </summary>
        public Column SetWidthAuto()
        {
            Width = "auto";
            return this;
        }

        /// <summary>
        /// 设置列填充剩余宽度
        /// </summary>
        public Column SetWidthFill()
        {
            Width = "fill";
            return this;
        }

        /// <summary>
        /// 设置列宽度
        /// </summary>
        public Column SetWidth(int value)
        {
            Width = value.ToString();
            return this;
        }

        /// <summary>
        /// 设置列宽度
        /// </summary>
        public Column SetWidth(float value)
        {
            Width = value.ToString();
            return this;
        }

        /// <summary>
        /// 设置列最大宽度
        /// </summary>
        public Column SetMaxWidth(string? value = null)
        {
            MaxWidth = value;
            return this;
        }

        /// <summary>
        /// 设置列最大宽度
        /// </summary>
        public Column SetMaxWidth(int value)
        {
            MaxWidth = value.ToString();
            return this;
        }

        /// <summary>
        /// 设置列最大宽度
        /// </summary>
        public Column SetMaxWidth(float value)
        {
            MaxWidth = value.ToString();
            return this;
        }

        /// <summary>
        /// 设置列最小宽度
        /// </summary>
        public Column SetMinWidth(string? value = null)
        {
            MinWidth = value;
            return this;
        }

        /// <summary>
        /// 设置列最小宽度
        /// </summary>
        public Column SetMinWidth(int value)
        {
            MinWidth = value.ToString();
            return this;
        }

        /// <summary>
        /// 设置列最小宽度
        /// </summary>
        public Column SetMinWidth(float value)
        {
            MinWidth = value.ToString();
            return this;
        }

        #endregion

        public Column SetReadOnly(bool value = true)
        {
            ReadOnly = value;
            return this;
        }

        /// <summary>
        /// 设置超过宽度将自动省略
        /// </summary>
        public Column SetEllipsis(bool value = true)
        {
            Ellipsis = value;
            return this;
        }

        /// <summary>
        /// 设置自动换行
        /// </summary>
        public Column SetLineBreak(bool value = true)
        {
            LineBreak = value;
            return this;
        }

        /// <summary>
        /// 设置表头自动换行
        /// </summary>
        public Column SetColumBreak(bool value = true)
        {
            ColBreak = value;
            return this;
        }

        /// <summary>
        /// 设置单元格内子元素换行：0 关闭换行，>0 按数量换行，&lt;0 按宽度自适应换行
        /// </summary>
        public Column SetWrap(int count = 0)
        {
            if (count > 0) { Wrap = true; WrapCount = count; }
            else if (count < 0) { Wrap = true; WrapCount = 0; }
            else { Wrap = false; WrapCount = 0; }
            return this;
        }

        /// <summary>
        /// 设置行内水平间距模式
        /// </summary>
        public Column SetWrapGapX(TableWrapGap value)
        {
            WrapGapX = value;
            return this;
        }

        /// <summary>
        /// 设置行间垂直间距模式
        /// </summary>
        public Column SetWrapGapY(TableWrapGap value)
        {
            WrapGapY = value;
            return this;
        }

        /// <summary>
        /// 设置列是否固定
        /// </summary>
        public Column SetFixed(bool value = true)
        {
            Fixed = value;
            return this;
        }

        /// <summary>
        /// 设置列是否可编辑
        /// 注意：该方法必须配合EditMode使用控制某列在编辑模式下是否可编辑
        /// 默认设置为false
        /// </summary>
        public Column SetEditable(bool value = false)
        {
            Editable = value;
            return this;
        }

        #region 排序

        /// <summary>
        /// 设置启用排序
        /// </summary>
        public Column SetSortOrder(bool value = true)
        {
            SortOrder = value;
            return this;
        }

        #endregion

        #region 筛选

        /// <summary>
        /// 设置默认筛选选项 (string)
        /// </summary>
        /// <returns></returns>
        public Column SetDefaultFilter() => SetDefaultFilter(typeof(string));

        /// <summary>
        /// 设置默认筛选选项
        /// </summary>
        /// <param name="type">数据类型</param>
        /// <returns></returns>
        public Column SetDefaultFilter(Type type)
        {
            Filter = new FilterOption(type);
            return this;
        }

        #endregion

        #region 格式化

        /// <summary>
        /// 设置格式化显示
        /// 建议非string类型需要时设置
        /// </summary>
        /// <param name="format">string.Format格式化。如日期：D, yyyy-MM-dd, dd MMM yyyy..., 数字格式化：C, D5, P2, 0.###...</param>
        public Column SetDisplayFormat(string format)
        {
            DisplayFormat = format;
            return this;
        }

        #endregion

        #region 汇总

        public Column SetSummaryItem(TSummaryType summaryType)
        {
            SummaryItem = new SummaryItemOption(summaryType);
            return this;
        }
        public Column SetSummaryItem(TSummaryType summaryType, string format)
        {
            SummaryItem = new SummaryItemOption(summaryType, format);
            return this;
        }
        public Column SetSummaryItem(string text)
        {
            SummaryItem = new SummaryItemOption(TSummaryType.Text)
            {
                DisplayText = text
            };
            return this;
        }

        #endregion

        /// <summary>
        /// 设置列可拖拽
        /// </summary>
        public Column SetDragSort(bool value = false)
        {
            DragSort = value;
            return this;
        }

        /// <summary>
        /// 设置树形列
        /// </summary>
        public Column SetTree(string? key)
        {
            KeyTree = key;
            return this;
        }

        #region 样式

        /// <summary>
        /// 设置列样式
        /// </summary>
        public Column SetStyle(Color? back, Color? fore = null) => SetStyle(new Table.CellStyleInfo { BackColor = back, ForeColor = fore });

        /// <summary>
        /// 设置列样式
        /// </summary>
        public Column SetStyle(Table.CellStyleInfo? style)
        {
            Style = style;
            return this;
        }

        /// <summary>
        /// 设置标题列样式
        /// </summary>
        public Column SetColStyle(Color? back, Color? fore = null) => SetColStyle(new Table.CellStyleInfo { BackColor = back, ForeColor = fore });

        /// <summary>
        /// 设置标题列样式
        /// </summary>
        public Column SetColStyle(Table.CellStyleInfo? style)
        {
            ColStyle = style;
            return this;
        }

        #endregion

        public Column SetRender(Func<object?, object, int, object?>? value)
        {
            Render = value;
            return this;
        }

        public Column SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #endregion

        internal bool EqualsKeyTree(string? value)
        {
            if (value == null) return false;
            return KeyTree == value;
        }
    }

    #endregion

    /// <summary>
    /// 单元格范围
    /// </summary>
    public class CellRange
    {
        /// <summary>
        /// 单元格范围
        /// </summary>
        /// <param name="firstRow">第一行</param>
        /// <param name="lastRow">最后行</param>
        /// <param name="firstCol">第一列</param>
        /// <param name="lastCol">最后列</param>
        /// <exception cref="ArgumentException">参数异常</exception>
        public CellRange(int firstRow, int lastRow, int firstCol, int lastCol)
        {
            FirstColumn = firstCol;
            FirstRow = firstRow;
            LastColumn = lastCol;
            LastRow = lastRow;
            if (lastRow < firstRow || lastCol < firstCol) throw new ArgumentException("lastRow < firstRow || lastCol < firstCol");
        }

        /// <summary>
        /// 第一行
        /// </summary>
        public int FirstRow { get; set; }
        /// <summary>
        /// 第一列
        /// </summary>
        public int FirstColumn { get; set; }
        /// <summary>
        /// 最后行
        /// </summary>
        public int LastRow { get; set; }

        /// <summary>
        /// 最后列
        /// </summary>
        public int LastColumn { get; set; }

        public int MinRow => Math.Min(FirstRow, LastRow);

        public int MaxRow => Math.Max(FirstRow, LastRow);

        public int MinColumn => Math.Min(FirstColumn, LastColumn);

        public int MaxColumn => Math.Max(FirstColumn, LastColumn);

        public bool IsInRange(int rowInd, int colInd)
        {
            if (FirstRow <= rowInd && rowInd <= LastRow && FirstColumn <= colInd) return colInd <= LastColumn;
            return false;
        }

        public bool ContainsRow(int rowInd)
        {
            if (FirstRow <= rowInd) return rowInd <= LastRow;
            return false;
        }

        public bool ContainsColumn(int colInd)
        {
            if (FirstColumn <= colInd) return colInd <= LastColumn;
            return false;
        }

        public override int GetHashCode() => MinColumn + (MaxColumn << 8) + (MinRow << 16) + (MaxRow << 24);

        public CellRange Copy() => new CellRange(FirstRow, LastRow, FirstColumn, LastColumn);
    }

    /// <summary>
    /// 列的对齐方式
    /// </summary>
    public enum ColumnAlign
    {
        Left,
        Right,
        Center
    }

    /// <summary>
    /// 换行间距模式
    /// </summary>
    public enum TableWrapGap : int
    {
        /// <summary>
        /// 固定间距（默认 sp = gap.x / 2）
        /// </summary>
        Fixed = 0,
        /// <summary>
        /// 等分占满（语义对齐 CSS justify-content: space-between）
        /// </summary>
        SpaceBetween = 1
    }

    public enum SortMode : int
    {
        NONE = 0,
        /// <summary>
        /// 升序
        /// </summary>
        ASC = 1,
        /// <summary>
        /// 降序
        /// </summary>
        DESC = 2
    }

    /// <summary>
    /// 单元格显示类型
    /// </summary>
    public enum SelectCellType
    {
        /// <summary>
        /// 图标和文本 (如果有)
        /// </summary>
        Both = 0,
        /// <summary>
        /// 仅文本
        /// </summary>
        Text = 1,
        /// <summary>
        /// 仅图标
        /// </summary>
        Icon = 2
    }
}