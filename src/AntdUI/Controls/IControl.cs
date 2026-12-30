// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AntdUI
{
    [ToolboxItem(false)]
    [Localizable(true)]
    public class IControl : Control, BadgeConfig
    {
        public IControl(ControlType ctype = ControlType.Default)
        {
            switch (ctype)
            {
                case ControlType.Default:
                    SetStyle(ControlStyles.ContainerControl |
                       ControlStyles.AllPaintingInWmPaint |
                       ControlStyles.OptimizedDoubleBuffer |
                       ControlStyles.ResizeRedraw |
                       ControlStyles.SupportsTransparentBackColor |
                       ControlStyles.UserPaint, true);
                    SetStyle(ControlStyles.Selectable, false);
                    break;
                case ControlType.Select:
                    SetStyle(ControlStyles.ContainerControl | ControlStyles.Selectable |
                       ControlStyles.AllPaintingInWmPaint |
                       ControlStyles.OptimizedDoubleBuffer |
                       ControlStyles.ResizeRedraw |
                       ControlStyles.SupportsTransparentBackColor |
                       ControlStyles.UserPaint, true);
                    break;
                case ControlType.Button:
                    SetStyle(ControlStyles.ContainerControl | ControlStyles.Selectable |
                       ControlStyles.AllPaintingInWmPaint |
                       ControlStyles.OptimizedDoubleBuffer |
                       ControlStyles.ResizeRedraw |
                       ControlStyles.SupportsTransparentBackColor |
                       ControlStyles.UserPaint, true);
                    SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, false);
                    break;
            }
            UpdateStyles();
        }

        #region 属性

        /// <summary>
        /// 确定该控件是可见的还是隐藏的
        /// </summary>
        [Description("确定该控件是可见的还是隐藏的"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public new bool Visible
        {
            get => base.Visible;
            set
            {
                if (InvokeRequired) Invoke(() => base.Visible = value);
                else base.Visible = value;
            }
        }

        /// <summary>
        /// 指示是否已启用该控件
        /// </summary>
        [Description("指示是否已启用该控件"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public new bool Enabled
        {
            get => base.Enabled;
            set
            {
                if (InvokeRequired) Invoke(() => base.Enabled = value);
                else base.Enabled = value;
            }
        }

        #region 主题

        internal TAMode? colorScheme;
        /// <summary>
        /// 色彩模式
        /// </summary>
        [Description("色彩模式"), Category(nameof(CategoryAttribute.Appearance))]
        public TAMode ColorScheme
        {
            get
            {
                if (colorScheme.HasValue) return colorScheme.Value;
                return GetParentColorScheme(Parent);
            }
            set => InternalColorScheme = value;
        }

        TAMode? InternalColorScheme
        {
            get => colorScheme;
            set
            {
                if (colorScheme == value) return;
                colorScheme = value;
                OnColorSchemeChanged(EventArgs.Empty);
                if (IsHandleCreated) Invalidate();
                NotifyColorSchemeChanged(Controls);
                OnPropertyChanged(nameof(ColorScheme));
            }
        }

        /// <summary>
        /// 沿父级链查找环境色彩模式
        /// </summary>
        /// <param name="parent">父级</param>
        static TAMode GetParentColorScheme(Control? parent)
        {
            while (parent != null)
            {
                if (parent is IControl control)
                {
                    if (control.InternalColorScheme.HasValue) return control.InternalColorScheme.Value;
                }
                else if (parent is DoubleBufferForm formd && formd.Tag is Form form)
                {
                    // 双缓冲窗口的实际宿主窗体
                    if (form is BaseForm baseForm) return baseForm.Mode;
                    else if (form is LayeredFormPopover popover) return popover.config.ColorScheme;
                }
                else if (parent is BaseForm baseForm) return baseForm.Mode;
                else if (parent is LayeredFormPopover popover) return popover.config.ColorScheme;
                parent = parent.Parent;
            }
            return TAMode.Auto;
        }

        /// <summary>
        /// 是否应序列化 ColorScheme
        /// </summary>
        public bool ShouldSerializeColorScheme() => colorScheme.HasValue;

        /// <summary>
        /// 重置 ColorScheme，恢复继承父级
        /// </summary>
        public void ResetColorScheme() => InternalColorScheme = null;

        /// <summary>
        /// 环境色彩模式变化时，通知所有子级
        /// </summary>
        /// <param name="controls">控件集合</param>
        internal static void NotifyColorSchemeChanged(ControlCollection controls)
        {
            foreach (Control it in controls)
            {
                if (it is IControl control)
                {
                    if (control.InternalColorScheme.HasValue) continue;
                    control.OnColorSchemeChanged(EventArgs.Empty);
                    if (control.IsHandleCreated) control.Invalidate();
                    if (control.Controls.Count > 0) NotifyColorSchemeChanged(control.Controls);
                }
                else if (it.Controls.Count > 0) NotifyColorSchemeChanged(it.Controls);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Advanced)]
        protected virtual void OnColorSchemeChanged(EventArgs e) { }

        #endregion

        #region 徽标

        string? badge;
        /// <summary>
        /// 徽标内容
        /// </summary>
        [Description("徽标内容"), Category("徽标"), DefaultValue(null), Localizable(true)]
        public string? Badge
        {
            get => badge;
            set
            {
                if (badge == value) return;
                badge = value;
                Invalidate();
            }
        }

        string? badgeSvg;
        /// <summary>
        /// 徽标SVG
        /// </summary>
        [Description("徽标SVG"), Category("徽标"), DefaultValue(null)]
        public string? BadgeSvg
        {
            get => badgeSvg;
            set
            {
                if (badgeSvg == value) return;
                badgeSvg = value;
                Invalidate();
            }
        }

        /// <summary>
        /// 是否包含徽标
        /// </summary>
        public bool HasBadge => badge != null || badgeSvg != null;

        TAlign badgeAlign = TAlign.TR;
        /// <summary>
        /// 徽标方向
        /// </summary>
        [Description("徽标方向"), Category("徽标"), DefaultValue(TAlign.TR)]
        public TAlign BadgeAlign
        {
            get => badgeAlign;
            set
            {
                if (badgeAlign == value) return;
                badgeAlign = value;
                if (HasBadge) Invalidate();
            }
        }

        float badgeSize = .6F;
        /// <summary>
        /// 徽标比例
        /// </summary>
        [Description("徽标比例"), Category("徽标"), DefaultValue(.6F)]
        public float BadgeSize
        {
            get => badgeSize;
            set
            {
                if (badgeSize == value) return;
                badgeSize = value;
                if (HasBadge) Invalidate();
            }
        }

        bool? badgeMode;
        /// <summary>
        /// 徽标模式（镂空）
        /// </summary>
        [Description("徽标模式（镂空）"), Category("徽标"), DefaultValue(null)]
        public bool? BadgeMode
        {
            get => badgeMode;
            set
            {
                if (badgeMode == value) return;
                badgeMode = value;
                if (HasBadge) Invalidate();
            }
        }

        Color? badgeFore;
        /// <summary>
        /// 徽标前景颜色
        /// </summary>
        [Description("徽标前景颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeFore
        {
            get => badgeFore;
            set
            {
                if (badgeFore == value) return;
                badgeFore = value;
                if (HasBadge) Invalidate();
            }
        }

        Color? badgeBack;
        /// <summary>
        /// 徽标背景颜色
        /// </summary>
        [Description("徽标背景颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeBack
        {
            get => badgeBack;
            set
            {
                if (badgeBack == value) return;
                badgeBack = value;
                if (HasBadge) Invalidate();
            }
        }

        Color? badgeBorderColor;
        /// <summary>
        /// 徽标边框颜色
        /// </summary>
        [Description("徽标边框颜色"), Category("徽标"), DefaultValue(null)]
        public Color? BadgeBorderColor
        {
            get => badgeBorderColor;
            set
            {
                if (badgeBorderColor == value) return;
                badgeBorderColor = value;
                if (HasBadge) Invalidate();
            }
        }

        float? badgeBorderWidth;
        /// <summary>
        /// 徽标边框宽度
        /// </summary>
        [Description("徽标边框宽度"), Category("徽标"), DefaultValue(null)]
        public float? BadgeBorderWidth
        {
            get => badgeBorderWidth;
            set
            {
                if (badgeBorderWidth == value) return;
                badgeBorderWidth = value;
                if (HasBadge) Invalidate();
            }
        }

        int badgeOffsetX = 1, badgeOffsetY = 1;
        /// <summary>
        /// 徽标偏移X
        /// </summary>
        [Description("徽标偏移X"), Category("徽标"), DefaultValue(1)]
        public int BadgeOffsetX
        {
            get => badgeOffsetX;
            set
            {
                if (badgeOffsetX == value) return;
                badgeOffsetX = value;
                if (HasBadge) Invalidate();
            }
        }

        /// <summary>
        /// 徽标偏移Y
        /// </summary>
        [Description("徽标偏移Y"), Category("徽标"), DefaultValue(1)]
        public int BadgeOffsetY
        {
            get => badgeOffsetY;
            set
            {
                if (badgeOffsetY == value) return;
                badgeOffsetY = value;
                if (HasBadge) Invalidate();
            }
        }

        #endregion

        #region DPI

        float? dpi;
        public float Dpi
        {
            get
            {
                if (DpiCustom.HasValue) return DpiCustom.Value.GetDpi(sizeMode);
                if (Config.DpiCustom.HasValue) return Config.DpiCustom.Value.GetDpi(sizeMode);
                if (dpi.HasValue) return dpi.Value.GetDpi(sizeMode);
                var form = this.FindPARENT();
                if (form is BaseForm baseForm)
                {
                    var _dpi = baseForm.Dpi;
                    dpi = _dpi;
                    return _dpi.GetDpi(sizeMode);
                }
                else if (form is ILayeredForm layeredForm)
                {
                    var _dpi = layeredForm.Dpi;
                    dpi = _dpi;
                    return _dpi.GetDpi(sizeMode);
                }
                else
                {
                    var _dpi = Helper.GetScreenDpi(this);
                    dpi = _dpi;
                    return _dpi.GetDpi(sizeMode);
                }
            }
        }

        [Description("自定义DPI"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public float? DpiCustom { get; set; }

        protected virtual void OnDpiChanged() => IOnSizeChanged();

#if !NET40 && !NET46
        protected override void OnDpiChangedBeforeParent(EventArgs e)
        {
            base.OnDpiChangedBeforeParent(e);
            dpi = null;
            OnDpiChanged();
        }
#endif

        TSizeMode sizeMode = TSizeMode.Default;
        /// <summary>
        /// 设置大小模式
        /// </summary>
        [Description("设置大小模式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TSizeMode.Default)]
        public TSizeMode SizeMode
        {
            get => sizeMode;
            set
            {
                if (sizeMode == value) return;
                sizeMode = value;
                OnDpiChanged();
                OnPropertyChanged(nameof(SizeMode));
            }
        }

        #endregion

        #endregion

        #region Spin 加载

        #region 同步

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="action">需要等待的委托</param>
        /// <param name="end">运行结束后的回调</param>
        public Task Spin(Action<Spin.Config> action, Action? end = null) => Spin(new Spin.Config(), action, end);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="text">加载文本</param>
        /// <param name="action">需要等待的委托</param>
        /// <param name="end">运行结束后的回调</param>
        public Task Spin(string text, Action<Spin.Config> action, Action? end = null) => Spin(new Spin.Config(text), action, end);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="action">需要等待的委托</param>
        /// <param name="token">取消令牌</param>
        /// <param name="end">运行结束后的回调</param>
        public Task Spin(Action<Spin.Config> action, CancellationTokenSource? token, Action? end = null) => Spin(new Spin.Config().SetCancel(token), action, end);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="text">加载文本</param>
        /// <param name="action">需要等待的委托</param>
        /// <param name="token">取消令牌</param>
        /// <param name="end">运行结束后的回调</param>
        public Task Spin(string text, Action<Spin.Config> action, CancellationTokenSource? token, Action? end = null) => Spin(new Spin.Config(text).SetCancel(token), action, end);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="config">自定义配置</param>
        /// <param name="action">需要等待的委托</param>
        /// <param name="end">运行结束后的回调</param>
        public Task Spin(Spin.Config config, Action<Spin.Config> action, Action? end = null) => AntdUI.Spin.open(this, config, action, end);

        #endregion

#if !NET40
        #region 异步

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="action">需要等待的委托</param>
        public async Task Spin(Func<Spin.Config, Task> action) => await Spin(new Spin.Config(), action);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="text">加载文本</param>
        /// <param name="action">需要等待的委托</param>
        public async Task Spin(string text, Func<Spin.Config, Task> action, Action? end = null) => await Spin(new Spin.Config(text), action);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="action">需要等待的委托</param>
        /// <param name="token">取消令牌</param>
        public async Task Spin(Func<Spin.Config, Task> action, CancellationTokenSource? token) => await Spin(new Spin.Config().SetCancel(token), action);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="text">加载文本</param>
        /// <param name="action">需要等待的委托</param>
        /// <param name="token">取消令牌</param>
        public async Task Spin(string text, Func<Spin.Config, Task> action, CancellationTokenSource? token) => await Spin(new Spin.Config(text).SetCancel(token), action);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="config">自定义配置</param>
        /// <param name="action">需要等待的委托</param>
        public async Task Spin(Spin.Config config, Func<Spin.Config, Task> action) => await AntdUI.Spin.open(this, config, action);

        #endregion

        #region 异步泛型

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="action">需要等待的委托</param>
        public async Task<T> Spin<T>(Func<Spin.Config, Task<T>> action) => await Spin(new Spin.Config(), action);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="text">加载文本</param>
        /// <param name="action">需要等待的委托</param>
        public async Task<T> Spin<T>(string text, Func<Spin.Config, Task<T>> action) => await Spin(new Spin.Config(text), action);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="action">需要等待的委托</param>
        /// <param name="token">取消令牌</param>
        public async Task<T> Spin<T>(Func<Spin.Config, Task<T>> action, CancellationTokenSource? token) => await Spin(new Spin.Config().SetCancel(token), action);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="text">加载文本</param>
        /// <param name="action">需要等待的委托</param>
        /// <param name="token">取消令牌</param>
        public async Task<T> Spin<T>(string text, Func<Spin.Config, Task<T>> action, CancellationTokenSource? token) => await Spin(new Spin.Config(text).SetCancel(token), action);

        /// <summary>
        /// Spin 加载中
        /// </summary>
        /// <param name="config">自定义配置</param>
        /// <param name="action">需要等待的委托</param>
        public async Task<T> Spin<T>(Spin.Config config, Func<Spin.Config, Task<T>> action) => await AntdUI.Spin.open(this, config, action);

        #endregion
#endif

        #endregion

        #region 帮助类

        [Browsable(false)]
        public virtual GraphicsPath RenderRegion
        {
            get
            {
                var path = new GraphicsPath();
                path.AddRectangle(ClientRectangle);
                return path;
            }
        }

        /// <summary>
        /// 真实区域
        /// </summary>
        [Browsable(false)]
        public virtual Rectangle ReadRectangle => ClientRectangle.PaddingRect(Padding);

        internal void IOnSizeChanged()
        {
            if (InvokeRequired)
            {
                Invoke(IOnSizeChanged);
                return;
            }
            OnSizeChanged(EventArgs.Empty);
        }
        internal void IOnLayout(LayoutEventArgs levent)
        {
            if (InvokeRequired)
            {
                Invoke(() => IOnLayout(levent));
                return;
            }
            OnLayout(levent);
        }

        static bool disableDataBinding = false;
#if NET40
        public void OnPropertyChanged(string propertyName)
#else
        public void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
#endif
        {
            if (disableDataBinding) return;
            try
            {
                foreach (Binding it in DataBindings)
                {
                    if (it.PropertyName == propertyName)
                    {
                        it.WriteValue();
                        return;
                    }
                }
            }
            catch (NotSupportedException) { disableDataBinding = true; }
        }

        #region 鼠标

        CursorType oldcursor = CursorType.Default;
        public void SetCursor(bool val) => SetCursor(val ? CursorType.Hand : CursorType.Default);
        public void SetCursor(CursorType cursor = CursorType.Default)
        {
            if (oldcursor == cursor) return;
            oldcursor = cursor;
            bool flag = true;
            switch (cursor)
            {
                case CursorType.Hand:
                    SetCursor(HandCursor);
                    break;
                case CursorType.IBeam:
                    SetCursor(Cursors.IBeam);
                    break;
                case CursorType.No:
                    SetCursor(Cursors.No);
                    break;
                case CursorType.SizeAll:
                    flag = false;
                    SetCursor(Cursors.SizeAll);
                    break;
                case CursorType.VSplit:
                    flag = false;
                    SetCursor(Cursors.VSplit);
                    break;
                case CursorType.HSplit:
                    flag = false;
                    SetCursor(Cursors.HSplit);
                    break;
                case CursorType.Default:
                default:
                    SetCursor(DefaultCursor);
                    break;
            }
            Window.CanHandMessage = flag;
        }
        void SetCursor(Cursor cursor)
        {
            if (InvokeRequired)
            {
                Invoke(() => SetCursor(cursor));
                return;
            }
            Cursor = cursor;
        }

        [Description("悬停光标"), Category("光标"), DefaultValue(typeof(Cursor), "Hand")]
        public virtual Cursor HandCursor { get; set; } = Cursors.Hand;

        #endregion

        #region 委托

#if NET40 || NET46 || NET48

        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public IAsyncResult BeginInvoke(Action method) => BeginInvoke(method, null);

        public void Invoke(Action method) => _ = Invoke(method, null);
        public T Invoke<T>(Func<T> method) => (T)Invoke(method, null);

#endif

        #endregion

        internal bool CanProcessMnemonicBefore(char charCode, string? text)
        {
            if (Enabled && Visible && IsMnemonic(charCode, text)) return true;
            return false;
        }
        internal bool CanProcessMnemonicAfter()
        {
            var form = FindForm();
            if (form == null) return true;
            return CanProcessMnemonicActiveControl(form.ActiveControl);
        }
        internal static bool CanProcessMnemonicActiveControl(Control? control)
        {
            if (control is Input input) return input.hasAlt;
            else if (control is UserControl userControl) return CanProcessMnemonicActiveControl(userControl.ActiveControl);
            return true;
        }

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

        protected override void WndProc(ref System.Windows.Forms.Message m)
        {
            try
            {
                if (OS.Win7OrLower && m.Msg == (int)Win32.User32.WindowMessage.WM_LBUTTONDOWN)
                {
                    Select();
                    base.WndProc(ref m);
                }
                // 触屏点击：翻译后消费，交给 base 会被 DefWindowProc 再提升一次 → 两次 Click
                else if (Config.TouchClickEnabled && TouchClick.Translate(ref m, this)) { }
                else base.WndProc(ref m);
            }
            catch { }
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

        #region 拖拽

        /// <summary>
        /// 拖拽文件夹处理
        /// </summary>
        [Description("拖拽文件夹处理"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool HandDragFolder { get; set; } = true;

        protected virtual void OnDragEnter()
        { }
        protected virtual void OnDragLeave()
        { }

        internal FileDropHandler? fileDrop;
        /// <summary>
        /// 使用管理员权限拖拽上传
        /// </summary>
        public void UseAdmin() => fileDrop ??= new FileDropHandler(this);

        protected override void OnDragEnter(DragEventArgs e)
        {
            base.OnDragEnter(e);
            if (AllowDrop)
            {
                OnDragEnter();
                if (DragState(e.Data)) e.Effect = DragDropEffects.All;
                else e.Effect = DragDropEffects.None;
            }
        }

        protected override void OnDragLeave(EventArgs e)
        {
            base.OnDragLeave(e);
            OnDragLeave();
        }

        internal Func<string[], string[]?>? ONDRAG;
        protected override void OnDragDrop(DragEventArgs e)
        {
            base.OnDragDrop(e);
            if (DragData(e.Data, out var files))
            {
                if (ONDRAG == null) OnDragChanged(files);
                else
                {
                    var r = ONDRAG(files);
                    if (r != null) OnDragChanged(r);
                }
            }
            OnDragLeave();
        }

        bool DragState(IDataObject? Data)
        {
            if (DragData(Data, out var files))
            {
                if (ONDRAG == null) return true;
                else
                {
                    var r = ONDRAG(files);
                    if (r == null) return false;
                    return true;
                }
            }
            return false;
        }

        bool DragData(IDataObject? Data, out string[] files)
        {
            if (Data == null)
            {
                files = new string[0];
                return false;
            }
            foreach (string format in Data.GetFormats())
            {
                if (Data.GetData(format) is string[] tmp && tmp.Length > 0)
                {
                    if (HandDragFolder)
                    {
                        var list = new System.Collections.Generic.List<string>(tmp.Length);
                        foreach (var it in tmp)
                        {
                            if (System.IO.File.Exists(it)) list.Add(it);
                            else list.AddRange(DragDataDirTree(it));
                        }
                        files = list.ToArray();
                    }
                    else files = tmp;
                    return true;
                }
            }
            files = new string[0];
            return false;
        }

        static System.Collections.Generic.List<string> DragDataDirTree(string dir)
        {
            var dirinfo = new System.IO.DirectoryInfo(dir);
            var files = dirinfo.GetFiles();
            var dirs = dirinfo.GetDirectories();
            var list = new System.Collections.Generic.List<string>(files.Length + dirs.Length);
            foreach (var it in files) list.Add(it.FullName);
            foreach (var it in dirs) list.AddRange(DragDataDirTree(it.FullName));
            return list;
        }

        #region 事件

        /// <summary>
        /// Bool 类型事件
        /// </summary>
        public delegate void DragEventHandler(object sender, StringsEventArgs e);

        /// <summary>
        /// 文件拖拽后时发生
        /// </summary>
        [Description("文件拖拽后时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event DragEventHandler? DragChanged;

        protected virtual void OnDragChanged(string[] files) => DragChanged?.Invoke(this, new StringsEventArgs(files));

        #endregion

        protected override void Dispose(bool disposing)
        {
            Window.CanHandMessage = true;
            fileDrop?.Dispose();
            base.Dispose(disposing);
        }

        #endregion

        #region 渲染

        /// <summary>
        /// 渲染 时发生
        /// </summary>
        [Description("渲染 时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event DrawEventHandler? Draw;

        /// <summary>
        /// 渲染背景 时发生
        /// </summary>
        [Description("渲染背景 时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event DrawEventHandler? DrawBg;

        protected virtual void OnDrawBg(DrawEventArgs e) => DrawBg?.Invoke(this, e);

        protected virtual void OnDraw(DrawEventArgs e) => Draw?.Invoke(this, e);

        protected override void OnPaint(PaintEventArgs e)
        {
            var rect = ClientRectangle;
            if (rect.Width == 0 || rect.Height == 0) return;
            base.OnPaint(e);
            var g = e.Graphics.High(Dpi);
            try
            {
                var args = new DrawEventArgs(g, rect);
                OnDrawBg(args);
                OnDraw(args);
            }
            catch { }
            this.PaintBadge(g);
        }

        public Bitmap? DrawBitmap()
        {
            var rect = ClientRectangle;
            if (rect.Width == 0 || rect.Height == 0) return null;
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
            return bmp;
        }

        #endregion
    }

    public enum ControlType
    {
        Default,
        Select,
        Button
    }

    public enum CursorType
    {
        Default,
        Hand,
        IBeam,
        No,
        SizeAll,
        VSplit,
        HSplit
    }

    public interface BadgeConfig
    {
        /// <summary>
        /// 徽标内容
        /// </summary>
        string? Badge { get; set; }

        /// <summary>
        /// 徽标SVG
        /// </summary>
        string? BadgeSvg { get; set; }

        /// <summary>
        /// 徽标方向
        /// </summary>
        TAlign BadgeAlign { get; set; }

        /// <summary>
        /// 徽标大小
        /// </summary>
        float BadgeSize { get; set; }

        /// <summary>
        /// 徽标模式（镂空）
        /// </summary>
        bool? BadgeMode { get; set; }

        /// <summary>
        /// 徽标前景颜色
        /// </summary>
        Color? BadgeFore { get; set; }

        /// <summary>
        /// 徽标背景颜色
        /// </summary>
        Color? BadgeBack { get; set; }

        /// <summary>
        /// 徽标边框颜色
        /// </summary>
        Color? BadgeBorderColor { get; set; }

        /// <summary>
        /// 徽标边框宽度
        /// </summary>
        float? BadgeBorderWidth { get; set; }

        /// <summary>
        /// 徽标偏移X
        /// </summary>
        int BadgeOffsetX { get; set; }

        /// <summary>
        /// 徽标偏移Y
        /// </summary>
        int BadgeOffsetY { get; set; }
    }

    public interface ShadowConfig
    {
        /// <summary>
        /// 阴影大小
        /// </summary>
        int Shadow { get; set; }

        /// <summary>
        /// 阴影颜色
        /// </summary>
        Color? ShadowColor { get; set; }

        /// <summary>
        /// 阴影透明度
        /// </summary>
        float ShadowOpacity { get; set; }

        /// <summary>
        /// 阴影偏移X
        /// </summary>
        int ShadowOffsetX { get; set; }

        /// <summary>
        /// 阴影偏移Y
        /// </summary>
        int ShadowOffsetY { get; set; }
    }
}