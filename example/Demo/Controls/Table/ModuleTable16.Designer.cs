using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable16
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pagination1 = new AntdUI.Pagination();
            table1 = new AntdUI.Table();
            panel1 = new System.Windows.Forms.Panel();
            checkboxFocusNavigation = new AntdUI.Checkbox();
            selectFocusedStyle = new AntdUI.Select();
            selectEditStyle = new AntdUI.Select();
            selectEditMode = new AntdUI.Select();
            checkScrollBarAvoidHeader = new AntdUI.Checkbox();
            checkAddressLineBreak = new AntdUI.Checkbox();
            checkVisibleHeader = new AntdUI.Checkbox();
            checkEnableHeaderResizing = new AntdUI.Checkbox();
            checkSetRowStyle = new AntdUI.Checkbox();
            checkBordered = new AntdUI.Checkbox();
            checkRowsDragSort = new AntdUI.Checkbox();
            checkColumnDragSort = new AntdUI.Checkbox();
            checkFixedHeader = new AntdUI.Checkbox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pagination1
            // 
            pagination1.Dock = DockStyle.Bottom;
            pagination1.Location = new Point(0, 580);
            pagination1.Name = "pagination1";
            pagination1.RightToLeft = RightToLeft.Yes;
            pagination1.ShowSizeChanger = true;
            pagination1.Size = new Size(830, 40);
            pagination1.TabIndex = 3;
            pagination1.Total = 100;
            pagination1.ValueChanged += pagination1_ValueChanged;
            pagination1.ShowTotalChanged += pagination1_ShowTotalChanged;
            // 
            // table1
            // 
            table1.AutoSizeColumnsMode = AntdUI.ColumnsMode.Fill;
            table1.CellImpactHeight = false;
            table1.Dock = DockStyle.Fill;
            table1.EmptyHeader = true;
            table1.Location = new Point(0, 58);
            table1.Name = "table1";
            table1.Radius = 6;
            table1.Size = new Size(830, 522);
            table1.TabIndex = 2;
            table1.CellClick += table1_CellClick;
            table1.CellButtonClick += table1_CellButtonClick;
            table1.CellBeginEdit += table1_CellBeginEdit;
            table1.RowPaint += table1_RowPaint;
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.Controls.Add(checkboxFocusNavigation);
            panel1.Controls.Add(selectFocusedStyle);
            panel1.Controls.Add(selectEditStyle);
            panel1.Controls.Add(selectEditMode);
            panel1.Controls.Add(checkScrollBarAvoidHeader);
            panel1.Controls.Add(checkAddressLineBreak);
            panel1.Controls.Add(checkVisibleHeader);
            panel1.Controls.Add(checkEnableHeaderResizing);
            panel1.Controls.Add(checkSetRowStyle);
            panel1.Controls.Add(checkBordered);
            panel1.Controls.Add(checkRowsDragSort);
            panel1.Controls.Add(checkColumnDragSort);
            panel1.Controls.Add(checkFixedHeader);
            panel1.Dock = DockStyle.Top;
            panel1.Font = new Font("Microsoft YaHei UI", 10F);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(830, 58);
            panel1.TabIndex = 1;
            // 
            // checkboxFocusNavigation
            // 
            checkboxFocusNavigation.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkboxFocusNavigation.Checked = true;
            checkboxFocusNavigation.CheckState = CheckState.Checked;
            checkboxFocusNavigation.Dock = DockStyle.Left;
            checkboxFocusNavigation.LocalizationText = "Table.{id}";
            checkboxFocusNavigation.Location = new Point(1241, 0);
            checkboxFocusNavigation.Name = "checkboxFocusNavigation";
            checkboxFocusNavigation.Size = new Size(114, 41);
            checkboxFocusNavigation.TabIndex = 15;
            checkboxFocusNavigation.Text = "单元焦点导航";
            checkboxFocusNavigation.CheckedChanged += checkboxFocusNavigation_CheckedChanged;
            // 
            // selectFocusedStyle
            // 
            selectFocusedStyle.AllowClear = true;
            selectFocusedStyle.Dock = DockStyle.Left;
            selectFocusedStyle.List = true;
            selectFocusedStyle.ListAutoWidth = true;
            selectFocusedStyle.LocalizationPlaceholderText = "Table.{id}";
            selectFocusedStyle.Location = new Point(1127, 0);
            selectFocusedStyle.Name = "selectFocusedStyle";
            selectFocusedStyle.PlaceholderText = "焦点列样式";
            selectFocusedStyle.Size = new Size(114, 41);
            selectFocusedStyle.TabIndex = 14;
            selectFocusedStyle.SelectedValueChanged += selectFocusedStyle_SelectedValueChanged;
            // 
            // selectEditStyle
            // 
            selectEditStyle.AllowClear = true;
            selectEditStyle.Dock = DockStyle.Left;
            selectEditStyle.Enabled = false;
            selectEditStyle.List = true;
            selectEditStyle.ListAutoWidth = true;
            selectEditStyle.LocalizationPlaceholderText = "Table.{id}";
            selectEditStyle.Location = new Point(1027, 0);
            selectEditStyle.Name = "selectEditStyle";
            selectEditStyle.PlaceholderText = "编辑风格";
            selectEditStyle.Size = new Size(100, 41);
            selectEditStyle.TabIndex = 13;
            selectEditStyle.SelectedValueChanged += selectEditStyle_SelectedValueChanged;
            // 
            // selectEditMode
            // 
            selectEditMode.AllowClear = true;
            selectEditMode.Dock = DockStyle.Left;
            selectEditMode.List = true;
            selectEditMode.ListAutoWidth = true;
            selectEditMode.LocalizationPlaceholderText = "Table.{id}";
            selectEditMode.Location = new Point(923, 0);
            selectEditMode.Name = "selectEditMode";
            selectEditMode.PlaceholderText = "编辑模式";
            selectEditMode.Size = new Size(104, 41);
            selectEditMode.TabIndex = 12;
            selectEditMode.SelectedValueChanged += selectEditMode_SelectedValueChanged;
            // 
            // checkScrollBarAvoidHeader
            // 
            checkScrollBarAvoidHeader.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkScrollBarAvoidHeader.Dock = DockStyle.Left;
            checkScrollBarAvoidHeader.LocalizationText = "Table.{id}";
            checkScrollBarAvoidHeader.Location = new Point(782, 0);
            checkScrollBarAvoidHeader.Name = "checkScrollBarAvoidHeader";
            checkScrollBarAvoidHeader.Size = new Size(141, 41);
            checkScrollBarAvoidHeader.TabIndex = 11;
            checkScrollBarAvoidHeader.Text = "滚动条在表头显示";
            checkScrollBarAvoidHeader.CheckedChanged += checkScrollBarAvoidHeader_CheckedChanged;
            // 
            // checkAddressLineBreak
            // 
            checkAddressLineBreak.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkAddressLineBreak.Dock = DockStyle.Left;
            checkAddressLineBreak.LocalizationText = "Table.{id}";
            checkAddressLineBreak.Location = new Point(694, 0);
            checkAddressLineBreak.Name = "checkAddressLineBreak";
            checkAddressLineBreak.Size = new Size(88, 41);
            checkAddressLineBreak.TabIndex = 8;
            checkAddressLineBreak.Text = "地址换行";
            checkAddressLineBreak.CheckedChanged += checkAddressLineBreak_CheckedChanged;
            // 
            // checkVisibleHeader
            // 
            checkVisibleHeader.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkVisibleHeader.Checked = true;
            checkVisibleHeader.CheckState = CheckState.Checked;
            checkVisibleHeader.Dock = DockStyle.Left;
            checkVisibleHeader.LocalizationText = "Table.{id}";
            checkVisibleHeader.Location = new Point(606, 0);
            checkVisibleHeader.Name = "checkVisibleHeader";
            checkVisibleHeader.Size = new Size(88, 41);
            checkVisibleHeader.TabIndex = 7;
            checkVisibleHeader.Text = "显示表头";
            checkVisibleHeader.CheckedChanged += checkVisibleHeader_CheckedChanged;
            // 
            // checkEnableHeaderResizing
            // 
            checkEnableHeaderResizing.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkEnableHeaderResizing.Dock = DockStyle.Left;
            checkEnableHeaderResizing.LocalizationText = "Table.{id}";
            checkEnableHeaderResizing.Location = new Point(465, 0);
            checkEnableHeaderResizing.Name = "checkEnableHeaderResizing";
            checkEnableHeaderResizing.Size = new Size(141, 41);
            checkEnableHeaderResizing.TabIndex = 6;
            checkEnableHeaderResizing.Text = "手动调整列头宽度";
            checkEnableHeaderResizing.CheckedChanged += checkEnableHeaderResizing_CheckedChanged;
            // 
            // checkSetRowStyle
            // 
            checkSetRowStyle.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkSetRowStyle.Dock = DockStyle.Left;
            checkSetRowStyle.LocalizationText = "Table.{id}";
            checkSetRowStyle.Location = new Point(391, 0);
            checkSetRowStyle.Name = "checkSetRowStyle";
            checkSetRowStyle.Size = new Size(74, 41);
            checkSetRowStyle.TabIndex = 4;
            checkSetRowStyle.Text = "奇偶列";
            checkSetRowStyle.CheckedChanged += checkSetRowStyle_CheckedChanged;
            // 
            // checkBordered
            // 
            checkBordered.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkBordered.Dock = DockStyle.Left;
            checkBordered.LocalizationText = "Table.{id}";
            checkBordered.Location = new Point(290, 0);
            checkBordered.Name = "checkBordered";
            checkBordered.Size = new Size(101, 41);
            checkBordered.TabIndex = 3;
            checkBordered.Text = "显示列边框";
            checkBordered.CheckedChanged += checkBordered_CheckedChanged;
            // 
            // checkRowsDragSort
            // 
            checkRowsDragSort.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkRowsDragSort.Dock = DockStyle.Left;
            checkRowsDragSort.LocalizationText = "Table.{id}";
            checkRowsDragSort.Location = new Point(189, 0);
            checkRowsDragSort.Name = "checkRowsDragSort";
            checkRowsDragSort.Size = new Size(101, 41);
            checkRowsDragSort.TabIndex = 2;
            checkRowsDragSort.Text = "行拖拽排序";
            checkRowsDragSort.CheckedChanged += checkRowsDragSort_CheckedChanged;
            // 
            // checkColumnDragSort
            // 
            checkColumnDragSort.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkColumnDragSort.Dock = DockStyle.Left;
            checkColumnDragSort.LocalizationText = "Table.{id}";
            checkColumnDragSort.Location = new Point(88, 0);
            checkColumnDragSort.Name = "checkColumnDragSort";
            checkColumnDragSort.Size = new Size(101, 41);
            checkColumnDragSort.TabIndex = 1;
            checkColumnDragSort.Text = "列拖拽排序";
            checkColumnDragSort.CheckedChanged += checkColumnDragSort_CheckedChanged;
            // 
            // checkFixedHeader
            // 
            checkFixedHeader.AutoSizeMode = AntdUI.TAutoSize.Width;
            checkFixedHeader.Checked = true;
            checkFixedHeader.CheckState = CheckState.Checked;
            checkFixedHeader.Dock = DockStyle.Left;
            checkFixedHeader.LocalizationText = "Table.{id}";
            checkFixedHeader.Location = new Point(0, 0);
            checkFixedHeader.Name = "checkFixedHeader";
            checkFixedHeader.Size = new Size(88, 41);
            checkFixedHeader.TabIndex = 0;
            checkFixedHeader.Text = "固定表头";
            checkFixedHeader.CheckedChanged += checkFixedHeader_CheckedChanged;
            // 
            // ModuleTable16
            // 
            Controls.Add(table1);
            Controls.Add(pagination1);
            Controls.Add(panel1);
            Name = "ModuleTable16";
            Size = new Size(830, 620);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Table table1;
        private AntdUI.Pagination pagination1;
        private System.Windows.Forms.Panel panel1;
        private AntdUI.Checkbox checkFixedHeader;
        private AntdUI.Checkbox checkEnableHeaderResizing;
        private AntdUI.Checkbox checkColumnDragSort;
        private AntdUI.Checkbox checkRowsDragSort;
        private AntdUI.Checkbox checkSetRowStyle;
        private AntdUI.Checkbox checkBordered;
        private AntdUI.Checkbox checkVisibleHeader;
        private AntdUI.Checkbox checkAddressLineBreak;
        private AntdUI.Checkbox checkScrollBarAvoidHeader;
        private AntdUI.Select selectEditMode;
        private AntdUI.Select selectEditStyle;
        private AntdUI.Select selectFocusedStyle;
        private AntdUI.Checkbox checkboxFocusNavigation;
    }
}