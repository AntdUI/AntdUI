// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace ChartTest
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            pageHeader = new AntdUI.PageHeader();
            scroll = new AntdUI.In.Panel();
            SuspendLayout();
            // 
            // pageHeader
            // 
            pageHeader.Description = "按图表类型分组，点击按钮弹出对应示例窗口";
            pageHeader.Dock = DockStyle.Top;
            pageHeader.Location = new Point(0, 0);
            pageHeader.MDI = true;
            pageHeader.Name = "pageHeader";
            pageHeader.ShowButton = true;
            pageHeader.Size = new Size(1080, 60);
            pageHeader.TabIndex = 0;
            pageHeader.Text = "AntdUI.Chart 示例";
            pageHeader.UseTitleFont = true;
            // 
            // scroll
            // 
            scroll.AutoScroll = true;
            scroll.BackColor = Color.Transparent;
            scroll.Dock = DockStyle.Fill;
            scroll.Location = new Point(0, 60);
            scroll.Name = "scroll";
            scroll.Size = new Size(1080, 700);
            scroll.TabIndex = 1;
            // 
            // MainForm
            // 
            ClientSize = new Size(1080, 760);
            Controls.Add(scroll);
            Controls.Add(pageHeader);
            MinimumSize = new Size(680, 480);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AntdUI.Chart · 图表 V2 示例";
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader pageHeader;
        private AntdUI.In.Panel scroll;
    }
}
