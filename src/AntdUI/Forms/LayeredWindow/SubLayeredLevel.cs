// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Concurrent;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// 子浮层层级管理
    /// <para>多层级下拉（Select / Dropdown / Menu / SelectMultiple / TreeSelect）的每一层都会注册键盘钩子，
    /// 而钩子是遍历全部浮层后才判断拦截，同一个按键会被所有层级收到。
    /// 这里以「所属控件 → 当前活动层级」记录状态，各层只有在自己等于活动层级时才响应键盘，
    /// 避免父子层同时移动，或一次 Esc 关掉整条层级链。</para>
    /// </summary>
    public class SubLayeredLevel
    {
        static readonly ConcurrentDictionary<int, int> dir = new ConcurrentDictionary<int, int>();

        /// <summary>
        /// 获取当前活动层级
        /// </summary>
        /// <param name="control">所属控件</param>
        /// <returns>层级，0 = 首层</returns>
        public static int GetLevel(Control control) => GetLevel(control.GetHashCode());

        /// <summary>
        /// 打开下拉之前重置层级
        /// </summary>
        /// <param name="control">所属控件</param>
        public static void InitLevel(Control control) => InitLevel(control.GetHashCode());

        /// <summary>
        /// 设置层级
        /// </summary>
        /// <param name="control">所属控件</param>
        /// <param name="value">级别（小于等于 0 表示首层）</param>
        public static void SetLevel(Control control, int value) => SetLevel(control.GetHashCode(), value);

        /// <summary>
        /// 是否为当前活动层级
        /// </summary>
        /// <param name="control">所属控件</param>
        /// <param name="level">层级</param>
        public static bool IsActive(Control control, int level) => IsActive(control.GetHashCode(), level);

        #region Core

        /// <summary>
        /// 获取当前活动层级
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns>层级，0 = 首层</returns>
        public static int GetLevel(int id)
        {
            if (dir.TryGetValue(id, out int v)) return v;
            return 0;
        }

        /// <summary>
        /// 打开下拉之前重置层级
        /// </summary>
        /// <param name="id">Id</param>
        public static void InitLevel(int id) => dir.TryRemove(id, out _);

        /// <summary>
        /// 设置层级
        /// </summary>
        /// <param name="id">Id</param>
        /// <param name="value">级别（小于等于 0 表示首层）</param>
        public static void SetLevel(int id, int value)
        {
            if (value <= 0) dir.TryRemove(id, out _);
            else dir[id] = value;
        }

        /// <summary>
        /// 是否为当前活动层级
        /// </summary>
        /// <param name="id">Id</param>
        /// <param name="level">层级</param>
        public static bool IsActive(int id, int level) => GetLevel(id) == level;

        #endregion
    }
}
