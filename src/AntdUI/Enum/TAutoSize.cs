// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

namespace AntdUI
{
    public enum TAutoSize
    {
        None,
        Auto,
        Width,
        Height
    }

    /// <summary>
    /// 自动大小控件（AutoSize + AutoSizeMode 组合）
    /// </summary>
    /// <remarks>
    /// 由设计器 <see cref="IAutoSizeDesigner"/> 读取，用于在 <see cref="AutoSize"/> 开启时
    /// 关闭对应方向的拖拽手柄，行为对齐 WinForms 原生 Label/Button。
    /// </remarks>
    public interface IAutoSizeControl
    {
        /// <summary>
        /// 自动大小
        /// </summary>
        bool AutoSize { get; }

        /// <summary>
        /// 自动大小模式
        /// </summary>
        TAutoSize AutoSizeMode { get; }
    }
}