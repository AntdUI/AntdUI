// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// 触屏点击翻译（Config.TouchClickEnabled）：一次触摸 = 一次鼠标按下/抬起
    /// </summary>
    /// <remarks>
    /// 硬约束：翻译后必须消费指针消息。交给 DefWindowProc 会被再"提升"一次鼠标消息，
    /// 同一次触摸变成两套按下抬起 → 两次 Click，靠 Click 收尾的蒙层（Modal）刚显示就被关掉。
    /// 另外指针消息 lParam 是屏幕坐标，鼠标消息要客户区坐标。
    /// </remarks>
    internal static class TouchClick
    {
        const int WM_POINTERDOWN = 0x0246;
        const int WM_POINTERUP = 0x0247;

        const int WM_LBUTTONDOWN = 0x0201;
        const int WM_LBUTTONUP = 0x0202;
        const int WM_LBUTTONDBLCLK = 0x0203;

        const int MK_LBUTTON = 0x0001;

        /// <summary>PT_MOUSE：真鼠标，保持系统原生处理</summary>
        const int PT_MOUSE = 4;

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GetPointerType(uint pointerId, out int pointerType);

        #region 双击

        // 指针消息被消费后系统不再提升双击，这里自己维护双击窗口期（WndProc 只在 UI 线程跑）
        [ThreadStatic]
        static IntPtr dblHwnd;
        [ThreadStatic]
        static int dblTick;
        [ThreadStatic]
        static Point dblPoint;

        static bool IsDoubleClick(IntPtr hwnd, Point screen)
        {
            int now = Environment.TickCount, span = unchecked(now - dblTick);
            bool ret = dblHwnd == hwnd && span >= 0 && span <= SystemInformation.DoubleClickTime
                && Math.Abs(screen.X - dblPoint.X) <= SystemInformation.DoubleClickSize.Width / 2
                && Math.Abs(screen.Y - dblPoint.Y) <= SystemInformation.DoubleClickSize.Height / 2;
            dblHwnd = hwnd;
            dblTick = now;
            dblPoint = screen;
            return ret;
        }

        #endregion

        /// <summary>
        /// 把指针消息翻译成鼠标消息
        /// </summary>
        /// <param name="m">当前窗口消息，非指针消息原样返回</param>
        /// <param name="control">目标控件（屏幕坐标转客户区）</param>
        /// <returns><c>true</c> = 已翻译并投递，调用方不要再交给 base.WndProc</returns>
        public static bool Translate(ref System.Windows.Forms.Message m, Control? control)
        {
            bool down;
            if (m.Msg == WM_POINTERDOWN) down = true;
            else if (m.Msg == WM_POINTERUP) down = false;
            else return false;

            if (control == null || !control.IsHandleCreated) return false;
            if (!IsTouch(m.WParam)) return false;

            var screen = ToScreenPoint(m.LParam);
            Point client;
            try { client = control.PointToClient(screen); }
            catch { return false; }

            int msg;
            if (down) msg = IsDoubleClick(m.HWnd, screen) ? WM_LBUTTONDBLCLK : WM_LBUTTONDOWN;
            else msg = WM_LBUTTONUP;

            // 按键状态按真实鼠标给：wParam 是 pointerId，不能直接透传
#if NET40 || NET46 || NET48 || NET6_0
            IntPtr wparam = down ? (IntPtr)MK_LBUTTON : IntPtr.Zero, lparam = (IntPtr)(((client.Y & 0xFFFF) << 16) | (client.X & 0xFFFF));
#else
            IntPtr wparam = down ? MK_LBUTTON : IntPtr.Zero, lparam = ((client.Y & 0xFFFF) << 16) | (client.X & 0xFFFF);
#endif
            return Win32.User32.PostMessage(m.HWnd, (uint)msg, wparam, lparam);
        }

        /// <summary>是否触摸/笔</summary>
        static bool IsTouch(IntPtr wParam)
        {
            uint pointerId = (uint)(wParam.ToInt64() & 0xFFFF);
            try
            {
                if (GetPointerType(pointerId, out int type)) return type != PT_MOUSE;
            }
            catch { return false; }   // Win7 无此 API
            // 取不到类型时按触摸处理：宁可翻译一次，也不要同一次触摸被处理两遍
            return true;
        }

        /// <summary>指针消息 lParam（屏幕坐标，低/高 16 位有符号）</summary>
        static Point ToScreenPoint(IntPtr lParam)
        {
            long v = lParam.ToInt64();
            return new Point((short)(v & 0xFFFF), (short)((v >> 16) & 0xFFFF));
        }
    }
}