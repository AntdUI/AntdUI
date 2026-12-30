// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace ChartTest
{
    partial class ExampleForm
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
            SuspendLayout();
            // 
            // pageHeader
            // 
            pageHeader.Dock = DockStyle.Top;
            pageHeader.Location = new Point(0, 0);
            pageHeader.Name = "pageHeader";
            pageHeader.ShowButton = true;
            pageHeader.Size = new Size(920, 40);
            pageHeader.TabIndex = 0;
            pageHeader.Text = "示例";
            // 
            // ExampleForm
            // 
            ClientSize = new Size(920, 620);
            Controls.Add(pageHeader);
            MinimumSize = new Size(640, 440);
            Name = "ExampleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "示例";
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader pageHeader;
    }
}
