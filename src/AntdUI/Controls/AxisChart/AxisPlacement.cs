// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

namespace AntdUI
{
    /// <summary>绘图区的四个角（图例、读数框的停靠位置）。</summary>
    public enum AxisCorner
    {
        /// <summary>左上。</summary>
        TopLeft = 0,
        /// <summary>右上。</summary>
        TopRight = 1,
        /// <summary>左下。</summary>
        BottomLeft = 2,
        /// <summary>右下。</summary>
        BottomRight = 3
    }

    /// <summary>鼠标读数框的位置。</summary>
    public enum AxisReadoutPosition
    {
        /// <summary>跟随鼠标（默认）。放在鼠标右下方，贴边时自动翻到另一侧。</summary>
        Follow = 0,
        /// <summary>固定左上。</summary>
        TopLeft = 1,
        /// <summary>固定右上。</summary>
        TopRight = 2,
        /// <summary>固定左下。</summary>
        BottomLeft = 3,
        /// <summary>固定右下。</summary>
        BottomRight = 4
    }
}
