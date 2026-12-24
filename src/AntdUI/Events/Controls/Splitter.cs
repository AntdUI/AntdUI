// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.ComponentModel;

namespace AntdUI
{
    /// <summary>
    /// Splitter 尺寸变化事件参数
    /// </summary>
    public class SplitterResizeEventArgs : CancelEventArgs
    {
        public SplitterResizeEventArgs(int[] sizes, float[] percents, int index) : base(false)
        {
            Sizes = sizes;
            Percents = percents;
            Index = index;
        }

        /// <summary>
        /// 各面板像素大小
        /// </summary>
        public int[] Sizes { get; private set; }

        /// <summary>
        /// 各面板占比（0-1）
        /// </summary>
        public float[] Percents { get; private set; }

        /// <summary>
        /// 分割条索引
        /// </summary>
        public int Index { get; private set; }
    }

    public delegate void SplitterResizeEventHandler(object sender, SplitterResizeEventArgs e);

    /// <summary>
    /// Splitter 折叠事件参数
    /// </summary>
    public class SplitterCollapseEventArgs : EventArgs
    {
        public SplitterCollapseEventArgs(bool[] collapsed, int[] sizes)
        {
            Collapsed = collapsed;
            Sizes = sizes;
        }

        /// <summary>
        /// 各面板是否已折叠
        /// </summary>
        public bool[] Collapsed { get; private set; }

        /// <summary>
        /// 各面板像素大小
        /// </summary>
        public int[] Sizes { get; private set; }
    }

    public delegate void SplitterCollapseEventHandler(object sender, SplitterCollapseEventArgs e);
}