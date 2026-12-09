// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace AntdUI
{
    public abstract class ILayeredForm : Form, IMessage
    {
        /// <summary>
        /// 窗口句柄快照，0 = 不可渲染。
        /// 不用 Control.Handle：其 getter 会创建句柄，而这里会被动画线程调用。
        /// </summary>
        volatile IntPtr handle;
        IntPtr memDc;
        public ILayeredForm()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);
            UpdateStyles();
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            Size = new Size(0, 0);
            actionCursor = val => SetCursor(val);
            memDc = Win32.Render.CreateCompatibleDC(Win32.Render.screenDC);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            handle = Handle;
            base.OnHandleCreated(e);
        }

        public Control? PARENT;
        public Func<Keys, bool>? KeyCall;

        /// <summary>
        /// 所属多层级浮层会话（由 Helper.Mask / Drawer / Popover / Modal 统一创建）。
        /// 所有 Z 序、焦点托管、动画世代号闸门都由会话集中处理，浮层自身不再 Activate()。
        /// </summary>
        internal LayeredWindowSession? Session;

        /// <summary>当前会话世代号；无会话时恒为 0。</summary>
        public int Generation => Session == null ? 0 : Session.Generation;

        /// <summary>世代号闸门：无会话时保持旧行为（返回 true），不影响其它浮层。</summary>
        public bool CanReveal(int gen) => Session == null || Session.CanReveal(gen);

        MessageHandler? messageHandler;
        public virtual void LoadMessage()
        {
            // Dispose 开始后不再挂钩消息
            if (messageHandler == null && !renderStopped)
            {
                if (CloseMode == CloseMode.None && KeyCall == null) return;
                try
                {
                    if (InvokeRequired)
                    {
                        Invoke(LoadMessage);
                        return;
                    }
                    messageHandler = new MessageHandler(this);
                }
                catch { }
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (CanLoadMessage) LoadMessage();
        }

        #region 渲染闸门

        /// <summary>渲染已永久中止（Dispose 开始后恒为 true）。</summary>
        volatile bool renderStopped;

        /// <summary>正在执行的帧数，决定帧位图能否立即释放。</summary>
        int frameUsers;

        /// <summary>停止渲染。释放帧位图 / memDC 之前必须先调用。</summary>
        public void StopRender()
        {
            renderStopped = true;
            handle = IntPtr.Zero;
        }

        /// <summary>进入帧临界区，成功后才能读取渲染资源。</summary>
        bool BeginFrame()
        {
            if (renderStopped || IsDisposed || Disposing) return false;
            Interlocked.Increment(ref frameUsers);
            // 双检：自增期间可能开始 Dispose
            if (renderStopped)
            {
                Interlocked.Decrement(ref frameUsers);
                return false;
            }
            return true;
        }
        void EndFrame() => Interlocked.Decrement(ref frameUsers);

        /// <summary>
        /// 释放帧位图缓存。有帧在执行时只清空字段、交给 GC：立即 Dispose 会让动画线程
        /// 读到已释放的 GDI+ 位图，抛无法捕获的 AccessViolationException（进程终止）。
        /// </summary>
        internal void RetireBitmap(ref Bitmap? field) => RetireBitmap(Interlocked.Exchange(ref field, null));

        /// <summary>无帧在跑则立即 Dispose，否则交给 GC。</summary>
        internal void RetireBitmap(Bitmap? old)
        {
            if (old == null) return;
            if (FrameUsers(ref frameUsers) == 0)
            {
                try { old.Dispose(); }
                catch { }
            }
        }

        /// <summary>全屏障读帧计数：net40 无 Volatile 类，只能用 Thread.VolatileRead。</summary>
        static int FrameUsers(ref int location)
        {
#if NET40
            return Thread.VolatileRead(ref location);
#else
            return Volatile.Read(ref location);
#endif
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            // 必须最先调用：派生类 Dispose 随后就会释放位图缓存
            StopRender();
            try
            {
                base.Dispose(disposing);
            }
            catch { }
            handle = IntPtr.Zero;
            messageHandler?.Dispose();
            messageHandler = null;
            popover?.CloseLockedDel(this);
            popover = null;
            Win32.Render.Dispose(memDc, ref hBitmap, ref oldBits);
            if (memDc == IntPtr.Zero) return;
            Win32.Render.DeleteDC(memDc);
            memDc = IntPtr.Zero;
        }

        public virtual bool UFocus => true;

        public byte alpha = 10;

        public bool CanRender(out IntPtr han)
        {
            han = IntPtr.Zero;
            if (renderStopped) return false;
            var h = handle;
            if (h == IntPtr.Zero) return false;
            var rect = target_rect;   // 拷到局部，避免多次读取之间被改
            if (rect.Width <= 0 || rect.Height <= 0) return false;
            han = h;
            return true;
        }

        protected override void DestroyHandle()
        {
            // 句柄销毁后不可渲染，重建时 OnHandleCreated 会重新赋值
            handle = IntPtr.Zero;
            base.DestroyHandle();
        }

        #region 渲染坐标

        Rectangle target_rect = new Rectangle(-1000, -1000, 0, 0);
        /// <summary>
        /// 目标区域
        /// </summary>
        public Rectangle TargetRect => target_rect;
        public Rectangle TargetRectXY => new Rectangle(0, 0, target_rect.Width, target_rect.Height);

        public virtual void SetRect(Rectangle rect)
        {
            target_rect.X = rect.X;
            target_rect.Y = rect.Y;
            target_rect.Width = rect.Width;
            target_rect.Height = rect.Height;
        }
        public virtual void SetSize(Size size)
        {
            target_rect.Width = size.Width;
            target_rect.Height = size.Height;
        }
        public virtual void SetSize(int w, int h)
        {
            target_rect.Width = w;
            target_rect.Height = h;
        }
        public virtual void SetSize(int size)
        {
            target_rect.Width = target_rect.Height = size;
        }
        public virtual void SetSizeW(int w)
        {
            target_rect.Width = w;
        }
        public virtual void SetSizeH(int h)
        {
            target_rect.Height = h;
        }

        public virtual void SetLocation(Point point)
        {
            target_rect.X = point.X;
            target_rect.Y = point.Y;
        }
        public virtual void SetLocationX(int x)
        {
            target_rect.X = x;
        }
        public virtual void SetLocationY(int y)
        {
            target_rect.Y = y;
        }
        public virtual void SetLocation(int x, int y)
        {
            target_rect.X = x;
            target_rect.Y = y;
        }
        public virtual void SetLocationCenter(Rectangle screen)
        {
            target_rect.X = screen.X + (screen.Width - target_rect.Width) / 2;
            target_rect.Y = screen.Y + (screen.Height - target_rect.Height) / 2;
        }

        #endregion

        public abstract Bitmap? PrintBit();

        /// <summary>生成一帧位图；已停止或尺寸无效时返回 null（丢帧，不补画）。</summary>
        public Bitmap? Printmap()
        {
            if (!BeginFrame()) return null;
            try
            {
                RenderCache = false;
                Win32.Render.Dispose(memDc, ref hBitmap, ref oldBits);
                return PrintBit();
            }
            catch { return null; }
            finally { EndFrame(); }
        }

        public void PrintNo() => Print();
        public Win32.RenderResult Print(bool fore = false)
        {
            if (CanRender(out var handle))
            {
                try
                {
                    using (var bmp = Printmap())
                    {
                        if (bmp == null) return Win32.RenderResult.Skip;
                        return Render(handle, alpha, bmp, target_rect);
                    }
                }
                catch { }
                return Win32.RenderResult.Error;
            }
            else return Win32.RenderResult.Skip;
        }
        public Win32.RenderResult Print(Bitmap bmp)
        {
            if (!BeginFrame()) return Win32.RenderResult.Skip;
            try
            {
                if (CanRender(out var handle)) return Render(handle, alpha, bmp, target_rect);
                else return Win32.RenderResult.Skip;
            }
            finally { EndFrame(); }
        }
        public Win32.RenderResult Print(Bitmap bmp, Rectangle rect)
        {
            if (!BeginFrame()) return Win32.RenderResult.Skip;
            try
            {
                using (bmp)
                {
                    if (CanRender(out var handle)) return Render(handle, alpha, bmp, rect);
                    else return Win32.RenderResult.Skip;
                }
            }
            finally { EndFrame(); }
        }
        /// <summary>
        /// 揭示式渲染：全尺寸位图只生成一次，每帧仅改变目标区域 rect 与源裁剪起点 src。
        /// 用于 Drawer 动画，避免每帧 new Bitmap 重画白底/圆角/阴影。
        /// </summary>
        public Win32.RenderResult Print(Bitmap bmp, Rectangle rect, Point src)
        {
            if (CanRender(out var handle)) return Render(handle, alpha, bmp, rect, src);
            else return Win32.RenderResult.Skip;
        }
        public Win32.RenderResult PrintCache(bool fore = false)
        {
            if (CanRender(out var handle))
            {
                try
                {
                    return Render(handle, alpha, target_rect);
                }
                catch { }
                return Win32.RenderResult.Error;
            }
            else return Win32.RenderResult.Skip;
        }

        public bool RenderCache = false;
        IntPtr hBitmap, oldBits;

        /// <summary>位图内容变化时强制下次 Print 重新选入 HBITMAP（供 Drawer 全尺寸位图缓存使用）。</summary>
        public void ResetRenderCache()
        {
            Win32.Render.Dispose(memDc, ref hBitmap, ref oldBits);
            RenderCache = false;
        }

        Win32.RenderResult Render(IntPtr handle, byte alpha, Bitmap bmp, Rectangle rect)
        {
            if (InvokeRequired)
            {
                try
                {
                    if (IsDisposed || Disposing) return Win32.RenderResult.Skip;
                    if (RenderCache) return Invoke(() => Win32.Render.SetBits(memDc, rect, handle, alpha));
                    RenderCache = true;
                    return Invoke(() => Win32.Render.SetBits(memDc, bmp, rect, handle, alpha, out hBitmap, out oldBits));
                }
                catch { }
            }
            if (RenderCache) return Win32.Render.SetBits(memDc, rect, handle, alpha);
            RenderCache = true;
            return Win32.Render.SetBits(memDc, bmp, rect, handle, alpha, out hBitmap, out oldBits);
        }
        /// <summary>揭示式渲染的底层提交：源位图只选入一次，后续每帧仅更新 pptDst / pSize / pptSrc / alpha。</summary>
        Win32.RenderResult Render(IntPtr handle, byte alpha, Bitmap bmp, Rectangle rect, Point src)
        {
            if (InvokeRequired)
            {
                try
                {
                    if (IsDisposed || Disposing) return Win32.RenderResult.Skip;
                    if (RenderCache) return Invoke(() => Win32.Render.SetBits(memDc, rect, src, handle, alpha));
                    RenderCache = true;
                    return Invoke(() => Win32.Render.SetBits(memDc, bmp, rect, src, handle, alpha, out hBitmap, out oldBits));
                }
                catch { return Win32.RenderResult.Error; }
            }
            if (RenderCache) return Win32.Render.SetBits(memDc, rect, src, handle, alpha);
            RenderCache = true;
            return Win32.Render.SetBits(memDc, bmp, rect, src, handle, alpha, out hBitmap, out oldBits);
        }
        Win32.RenderResult Render(IntPtr handle, byte alpha, Rectangle rect)
        {
            if (InvokeRequired)
            {
                try
                {
                    if (IsDisposed || Disposing) return Win32.RenderResult.Skip;
                    return Invoke(() => Win32.Render.SetBits(memDc, rect, handle, alpha));
                }
                catch { }
            }
            return Win32.Render.SetBits(memDc, rect, handle, alpha);
        }

        Action<bool> actionCursor;
        public void SetCursor(bool val)
        {
            if (InvokeRequired) Invoke(actionCursor, val);
            else Cursor = val ? Cursors.Hand : DefaultCursor;
        }
        public Point PointToScreen(Control control)
        {
            if (InvokeRequired) return Invoke(() => control.PointToScreen(Point.Empty));
            return control.PointToScreen(Point.Empty);
        }

        #region 无焦点窗体

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x00080000 | 0x08000000 | 0x00000080;
                cp.Parent = PARENT?.Handle ?? IntPtr.Zero;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation => UFocus;

        protected override void WndProc(ref System.Windows.Forms.Message m)
        {
            switch ((Win32.User32.WindowMessage)m.Msg)
            {
                case Win32.User32.WindowMessage.WM_DPICHANGED:
                    // 低字节是水平DPI，高字节是垂直DPI
                    int dpiX = (int)(m.WParam.ToInt64() & 0xFFFF), dpiY = (int)(m.WParam.ToInt64() >> 16);
                    dpi = Helper.GetDpi(dpiX, dpiY);
                    break;
                case Win32.User32.WindowMessage.WM_ENABLE:
                    messageHandler?.SetEnabled(m.WParam != IntPtr.Zero);
                    break;
                case Win32.User32.WindowMessage.WM_LBUTTONDOWN:
                    if (OS.Win7OrLower) Select();
                    break;
                case Win32.User32.WindowMessage.WM_POINTERDOWN:
                case Win32.User32.WindowMessage.WM_POINTERUP:
                    // 触屏点击：翻译后消费，交给 base 会被 DefWindowProc 再提升一次 → 两次 Click
                    if (Config.TouchClickEnabled && TouchClick.Translate(ref m, this)) return;
                    break;
                case Win32.User32.WindowMessage.WM_MOUSEACTIVATE:
                    if (UFocus)
                    {
                        m.Result = new IntPtr(3);
                        return;
                    }
                    break;
            }
            try
            {
                base.WndProc(ref m);
            }
            catch { }
        }

        #endregion

        #region 关闭

        internal bool isClosing = false;
        public virtual void IClosing() { }
        public void IClose(bool isdispose = false)
        {
            if (isdispose) _Dispose();
            else _Close();
        }
        void _Close()
        {
            try
            {
                if (isClosing || IsDisposed) return;
                isClosing = true;
                if (InvokeRequired) Invoke(Close);
                else Close();
            }
            catch { }
        }
        void _Dispose()
        {
            try
            {
                if (IsDisposed) return;
                isClosing = true;
                IClosing();
                if (InvokeRequired) Invoke(Dispose);
                else Dispose();
            }
            catch { }
        }

        #endregion

        #region 属性

        /// <summary>
        /// 加载后绑定消息
        /// </summary>
        [Description("加载后绑定消息"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public virtual bool CanLoadMessage { get; set; } = true;

        /// <summary>
        /// 关闭行为
        /// </summary>
        [Description("关闭行为"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(CloseMode.None)]
        public CloseMode CloseMode { get; set; } = CloseMode.None;

        /// <summary>
        /// 区域判断模式
        /// </summary>
        [Description("区域判断模式"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public virtual bool AreaJudge { get; set; }

        #endregion

        #region DPI

        float? dpi;
        public float Dpi
        {
            get
            {
                if (Config._dpi_custom.HasValue) return Config._dpi_custom.Value;
                if (dpi.HasValue) return dpi.Value;
                var _dpi = Helper.GetScreenDpi(this);
                dpi = _dpi;
                return _dpi;
            }
        }

        internal void SetDpi(Target target)
        {
            if (target.Value is BaseForm baseForm) SetDpi(baseForm);
            else if (target.Value is ILayeredForm layeredForm) SetDpi(layeredForm);
            else if (target.Value is IControl icontrol) SetDpi(icontrol);
        }
        internal void SetDpi(Form? form)
        {
            if (form is BaseForm baseForm) SetDpi(baseForm);
            else if (form is ILayeredForm layeredForm) SetDpi(layeredForm);
        }
        internal void SetDpi(Control? control)
        {
            if (control is IControl icontrol) SetDpi(icontrol);
            else if (control is ILayeredForm layeredForm) SetDpi(layeredForm);
        }
        internal void SetDpi(Form? form, Control? control)
        {
            if (form is BaseForm baseForm) SetDpi(baseForm);
            else if (form is ILayeredForm layeredForm) SetDpi(layeredForm);
            else if (control is IControl icontrol) SetDpi(icontrol);
        }
        internal void SetDpi(BaseForm form) => dpi = form.Dpi;
        internal void SetDpi(ILayeredForm form) => dpi = form.Dpi;
        internal void SetDpi(IControl control) => dpi = control.Dpi;

        #region 字体

        Font? font;
        public Font FontMe => font ?? Font;

        public void SetFont(Font value) => font = value;

        #endregion

        #endregion

        #region 鼠标键盘消息

        public void IMOUSECLICK()
        {
            if (CloseMode == CloseMode.None) return;
            var mousePosition = MousePosition;
            if (IMOUSECM(mousePosition)) return;
            if (ICanClose()) IClose();
        }

        public void IMOUSEMOVE()
        {
            if (CloseMode.HasFlag(CloseMode.Leave))
            {
                var mousePosition = MousePosition;
                if (IMOUSEMOVEAfter(mousePosition.X, mousePosition.Y)) return;
                if (IMOUSECM(mousePosition)) return;
                if (ICanClose()) IClose();
            }
        }

        bool IMOUSECM(Point mousePosition)
        {
            if (AreaJudge)
            {
                foreach (var rect in ALLRECTs())
                {
                    if (rect.Contains(mousePosition)) return true;
                }
            }
            else if (ALLRECT().Contains(mousePosition)) return true;
            return false;
        }

        public virtual bool ICanClose() => true;
        public virtual bool IMOUSEMOVEAfter(int x, int y) => false;

        public bool IKEYS(Keys keys)
        {
            if (KeyCall == null) return false;
            return KeyCall(keys);
        }

        internal Rectangle ALLRECT()
        {
            if (PARENT == null)
            {
                if (this is SubLayeredForm subForm)
                {
                    var rect = new Rectangle(target_rect.X, target_rect.Y, target_rect.Width, target_rect.Height);
                    FunSub(subForm, ref rect);
                    return rect;
                }
                return target_rect;
            }
            else
            {
                var rect = new Rectangle(target_rect.X, target_rect.Y, target_rect.Width, target_rect.Height);
                try
                {
                    if (!CloseMode.HasFlag(CloseMode.NoControl) && PARENT.IsHandleCreated) rect = Rectangle.Union(rect, new Rectangle(PARENT.PointToScreen(Point.Empty), PARENT.Size));
                }
                catch { }
                if (PARENT is SubLayeredForm subForm) FunSub(subForm, ref rect);
                return rect;
            }
        }
        void FunSub(SubLayeredForm form, ref Rectangle rect)
        {
            var subform = form.SubForm();
            if (subform == null) return;
            rect = Rectangle.Union(rect, subform.TargetRect);
            if (subform is SubLayeredForm sub) FunSub(sub, ref rect);
        }

        internal List<Rectangle> ALLRECTs()
        {
            if (PARENT == null)
            {
                if (this is SubLayeredForm subForm)
                {
                    var rects = new List<Rectangle>(2) { new Rectangle(target_rect.X, target_rect.Y, target_rect.Width, target_rect.Height) };
                    FunSub(subForm, ref rects);
                    return rects;
                }
                return new List<Rectangle> { target_rect };
            }
            else
            {
                var rects = new List<Rectangle>(3) { new Rectangle(target_rect.X, target_rect.Y, target_rect.Width, target_rect.Height) };
                try
                {
                    if (!CloseMode.HasFlag(CloseMode.NoControl) && PARENT.IsHandleCreated) rects.Add(new Rectangle(PARENT.PointToScreen(Point.Empty), PARENT.Size));
                }
                catch { }
                if (PARENT is SubLayeredForm subForm) FunSub(subForm, ref rects);
                return rects;
            }
        }
        void FunSub(SubLayeredForm form, ref List<Rectangle> rects)
        {
            var subform = form.SubForm();
            if (subform == null) return;
            rects.Add(subform.TargetRect);
            if (subform is SubLayeredForm sub) FunSub(sub, ref rects);
        }

        #endregion

        #region 鼠标悬停

        AnimationTask? taskHover;
        TimeSpan timeHover;
        Stopwatch hoverStopwatch = new Stopwatch();
        int oldx = -1, oldy = -1;
        bool tmpHover = false;
        protected virtual bool CanMouseMove { get; set; }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (CanMouseMove)
            {
                if (oldx == e.X && oldy == e.Y) return;
                oldx = e.X;
                oldy = e.Y;
                if (tmpHover) tmpHover = OnMouseHover(oldx, oldy);
                hoverStopwatch.Restart();
                timeHover = hoverStopwatch.Elapsed + TimeSpan.FromMilliseconds(Config.MouseHoverDelay);
                if (taskHover == null)
                {
                    taskHover = new AnimationTask(new AnimationLoopConfig(this, () =>
                    {
                        if (hoverStopwatch.Elapsed < timeHover) return true;
                        tmpHover = Invoke(() => OnMouseHover(oldx, oldy));
                        return false;
                    }, Config.MouseHoverDelay).SetEnd(() => taskHover = null).SetSleep(Config.MouseHoverDelay).SetPriority());
                }
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            taskHover?.Dispose();
            taskHover = null;
            hoverStopwatch.Reset();
            oldx = -1;
            oldy = -1;
        }

        protected virtual bool OnMouseHover(int x, int y) => false;

        #endregion

        #region 触屏

        TTouchAction touchAction = TTouchAction.None;
        int oldX, oldY, mouseX, mouseY, touchThreshold;
        float touchVX, touchVY;
        bool touchScrolled = false;
        int touchTime;

        protected virtual void OnTouchDown(int x, int y)
        {
            taskTouch?.Dispose();
            taskTouch = null;
            oldX = mouseX = x;
            oldY = mouseY = y;
            touchVX = touchVY = touchTime = 0;
            touchScrolled = false;
            if (Config.TouchEnabled)
            {
                touchAction = TTouchAction.Ready;
                touchThreshold = (int)(Config.TouchThreshold * Dpi);
            }
            else touchAction = TTouchAction.None;
        }

        protected virtual bool OnTouchMove(int x, int y)
        {
            if (touchAction > 0)
            {
                if (touchAction.HasFlag(TTouchAction.All)) return OnTouchMoveCore(x, y, true, true);
                else
                {
                    if (touchAction == TTouchAction.Ready)
                    {
                        // 尚未触发滚动：累计位移需要大于阈值，避免点击、手抖误触
                        bool reachX = Math.Abs(mouseX - x) > touchThreshold, reachY = Math.Abs(mouseY - y) > touchThreshold;
                        if (reachY) touchAction |= TTouchAction.Y;
                        if (reachX) touchAction |= TTouchAction.X;
                        oldX = x;
                        oldY = y;
                        if (touchAction == TTouchAction.Ready) return true;
                        touchTime = Environment.TickCount;
                        return false;
                    }
                    // 大动作后支持 XY 同时触发：另一轴向的累计位移足够大时并入滚动
                    int threshold = touchThreshold * 2;
                    if (Math.Abs(mouseY - y) > threshold) touchAction |= TTouchAction.Y;
                    if (Math.Abs(mouseX - x) > threshold) touchAction |= TTouchAction.X;
                    return OnTouchMoveCore(x, y, touchAction.HasFlag(TTouchAction.X), touchAction.HasFlag(TTouchAction.Y));
                }
            }
            else return true;
        }

        protected virtual bool OnTouchMoveCore(int x, int y, bool can_x, bool can_y)
        {
            int dx = x - oldX, dy = y - oldY;
            oldX = x;
            oldY = y;
            TouchVelocity(dx, dy);
            bool can_mx = dx == 0, can_my = dy == 0;
            if (can_mx && can_my) return true;
            bool ret = false;
            if (!can_my && can_y && OnTouchScrollY(mouseX, mouseY, dy)) ret = true;
            if (!can_mx && can_x && OnTouchScrollX(mouseX, mouseY, dx)) ret = true;
            if (ret)
            {
                touchScrolled = true;
                return false;
            }
            // 无法滚动（不支持或已到边界）时，交还给鼠标处理
            return true;
        }

        AnimationTask? taskTouch;
        protected virtual bool OnTouchUp()
        {
            taskTouch?.Dispose();
            taskTouch = null;
            var touch = touchAction;
            touchAction = TTouchAction.None;
            if (touch > 0 && touchScrolled)
            {
                if (Config.Animation && Environment.TickCount - touchTime <= 100)
                {
                    // 抬手前仍在移动，开启惯性滚动缓冲
                    float vx = touch.HasFlag(TTouchAction.X) ? touchVX : 0F, vy = touch.HasFlag(TTouchAction.Y) ? touchVY : 0F;
                    if (Math.Abs(vx) >= Config.TouchVelocityMin || Math.Abs(vy) >= Config.TouchVelocityMin) TouchScrollInertia(vx, vy);
                }
                return false;
            }
            return true;
        }

        /// <summary>
        /// 记录移动速度（像素/毫秒），按近期加权平均取值，避免单次抖动导致惯性失控
        /// </summary>
        /// <param name="dx">横向位移</param>
        /// <param name="dy">纵向位移</param>
        void TouchVelocity(int dx, int dy)
        {
            int now = Environment.TickCount, dt = now - touchTime;
            touchTime = now;
            if (dt <= 0) return;
            if (dt > 200)
            {
                // 停顿过久，视为一次新的移动
                touchVX = touchVY = 0F;
                return;
            }
            if (dt < 4) dt = 4;
            touchVX = touchVX * .6F + (dx / (float)dt) * .4F;
            touchVY = touchVY * .6F + (dy / (float)dt) * .4F;
        }

        /// <summary>
        /// 惯性滚动缓冲
        /// </summary>
        /// <param name="vx">横向速度（像素/毫秒）</param>
        /// <param name="vy">纵向速度（像素/毫秒）</param>
        void TouchScrollInertia(float vx, float vy)
        {
            float remX = 0F, remY = 0F;
            taskTouch = new AnimationTask(new AnimationLoopConfig(this, () =>
            {
                bool ret = false;
                if (vy != 0F)
                {
                    remY += vy * Config.TouchInterval;
                    int step = (int)remY;
                    if (step != 0)
                    {
                        // 保留不足一像素的余量，避免低速时停滞不前
                        remY -= step;
                        if (!OnTouchScrollY(mouseX, mouseY, step)) vy = 0F;
                    }
                    vy *= Config.TouchDecay;
                    if (vy > Config.TouchVelocityEnd || vy < -Config.TouchVelocityEnd) ret = true;
                    else vy = 0F;
                }
                if (vx != 0F)
                {
                    remX += vx * Config.TouchInterval;
                    int step = (int)remX;
                    if (step != 0)
                    {
                        remX -= step;
                        if (!OnTouchScrollX(mouseX, mouseY, step)) vx = 0F;
                    }
                    vx *= Config.TouchDecay;
                    if (vx > Config.TouchVelocityEnd || vx < -Config.TouchVelocityEnd) ret = true;
                    else vx = 0F;
                }
                return ret;
            }, Config.TouchInterval).SetEnd(() => taskTouch = null).SetPriority());
        }

        protected virtual void OnTouchCancel()
        {
            taskTouch?.Dispose();
            taskTouch = null;
            touchAction = TTouchAction.None;
            touchScrolled = false;
        }
        protected virtual bool OnTouchScrollX(int x, int y, int value) => false;
        protected virtual bool OnTouchScrollY(int x, int y, int value) => false;

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            taskTouch?.Dispose();
            taskTouch = null;
            base.OnMouseWheel(e);
        }

        #endregion

        #region 置顶

        public bool topMost = false;

        /// <summary>
        /// 根据控件的TopMost属性设置窗口置顶
        /// </summary>
        /// <param name="control">参考控件</param>
        /// <param name="hand">要设置的窗口句柄</param>
        /// <returns>是否设置成功</returns>
        public void SetTopMost(Control? control, IntPtr hand, bool top = false) => SetTopMostCore(control.FindPARENT(), hand, top);

        /// <summary>
        /// 根据Target的TopMost属性设置窗口置顶
        /// </summary>
        /// <param name="target">参考Target</param>
        /// <param name="hand">要设置的窗口句柄</param>
        /// <returns>是否设置成功</returns>
        public void SetTopMost(Target? target, IntPtr hand, bool top = false) => SetTopMostCore(target.FindPARENT(), hand, top);

        LayeredFormPopover? popover;
        internal void SetTopMostCore(Form? form, IntPtr hand, bool top = false)
        {
            if (top)
            {
                SetTopMostCore(hand);
                if (form == null) return;
                if (form is LayeredFormPopover layeredFormPopover)
                {
                    popover = layeredFormPopover;
                    popover.CloseLockedAdd(this);
                }
            }
            else
            {
                if (form == null) return;
                if (form is LayeredFormPopover layeredFormPopover)
                {
                    popover = layeredFormPopover;
                    popover.CloseLockedAdd(this);
                    if (layeredFormPopover.topMost) SetTopMostCore(hand);
                    return;
                }
                if (form.TopMost || (form is ILayeredForm layered && layered.topMost)) SetTopMostCore(hand);
            }
        }
        void SetTopMostCore(IntPtr hand)
        {
            topMost = true;
            Helper.SetTopMost(hand);
        }

        #endregion

        #region 委托

#if NET40 || NET46 || NET48

        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public IAsyncResult BeginInvoke(Action method) => BeginInvoke(method, null);

        public void Invoke(Action method) => _ = Invoke(method, null);
        public T Invoke<T>(Func<T> method) => (T)Invoke(method, null);

#endif

        #endregion
    }

    public interface SubLayeredForm
    {
        ILayeredForm? SubForm();
    }

    public interface ControlEvent
    {
        void LoadCompleted();
    }

    public interface ControlPopup
    {
        bool Locked { get; }
    }
}