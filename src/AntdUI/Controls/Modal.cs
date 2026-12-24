// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Modal 对话框
    /// </summary>
    /// <remarks>模态对话框。</remarks>
    public static class Modal
    {
        #region 目标

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="target">目标</param>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        public static DialogResult open(Target target, string title, string content) => open(new Config(target, title, content));

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="target">目标</param>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        public static DialogResult open(Target target, string title, object content) => open(new Config(target, title, content));

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="target">目标</param>
        /// <param name="content">内容</param>
        public static DialogResult open(Target target, Control content) => open(new Config(target, content));

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="target">目标</param>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        /// <param name="icon">图标</param>
        public static DialogResult open(Target target, string title, string content, TType icon) => open(new Config(target, title, content, icon));

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        public static DialogResult open(string title, string content) => open(new Config(title, content));

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        public static DialogResult open(string title, object content) => open(new Config(title, content));

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="content">内容</param>
        public static DialogResult open(Control content) => open(new Config(Target.Null, content));

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        /// <param name="icon">图标</param>
        public static DialogResult open(string title, string content, TType icon) => open(new Config(title, content, icon));

        #endregion

        #region 窗口

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="form">所属窗口</param>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        public static DialogResult open(Form form, string title, string content) => open(new Config(form, title, content));

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="form">所属窗口</param>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        public static DialogResult open(Form form, string title, object content) => open(new Config(form, title, content));

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="form">所属窗口</param>
        /// <param name="content">内容</param>
        public static DialogResult open(Form form, Control content) => open(new Config(form, content));

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="form">所属窗口</param>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        /// <param name="icon">图标</param>
        public static DialogResult open(Form form, string title, string content, TType icon) => open(new Config(form, title, content, icon));

        #endregion

        /// <summary>
        /// Model 对话框
        /// </summary>
        /// <param name="config">配置</param>
        public static DialogResult open(this Config config)
        {
            try
            {
                if (config.Target.Value is Form form)
                {
                    if (!form.Visible)
                    {
                        config.Mask = config.MaskClosable = false;
                        var dialogResultN = DialogResult.None;
                        var frm_modal = new LayeredFormModal(config, true);
                        try
                        {
                            dialogResultN = frm_modal.ShowDialog();
                        }
                        finally
                        {
                            SafeDispose(frm_modal);
                        }
                        return dialogResultN;
                    }
                    if (!form.IsHandleCreated) config.Mask = config.MaskClosable = false;
                    if (form.InvokeRequired) return ITask.Invoke(form, new Func<DialogResult>(() => open(config)));
                    if (form.WindowState == FormWindowState.Minimized) form.WindowState = FormWindowState.Normal;
                    var frm = new LayeredFormModal(config, false);
                    DialogResult dialogResult;
                    ILayeredFormOpacity? mask = null;
                    try
                    {
                        if (config.Mask) dialogResult = form.ShowDialogMask(frm, out mask);
                        else dialogResult = frm.ShowDialog();
                    }
                    catch
                    {
                        mask?.IClose();
                        throw;
                    }
                    finally
                    {
                        SafeDispose(frm);
                    }
                    return dialogResult;
                }
                else if (config.Target.Value is Control control)
                {
                    if (!control.Visible)
                    {
                        config.Mask = config.MaskClosable = false;
                        var dialogResultN = DialogResult.None;
                        var frm_modal = new LayeredFormModal(config, false);
                        try
                        {
                            dialogResultN = frm_modal.ShowDialog();
                        }
                        finally
                        {
                            SafeDispose(frm_modal);
                        }
                        return dialogResultN;
                    }
                    if (!control.IsHandleCreated) config.Mask = config.MaskClosable = false;
                    if (control.InvokeRequired) return ITask.Invoke(control, new Func<DialogResult>(() => open(config)));
                    var frm = new LayeredFormModal(config, false);
                    DialogResult dialogResult;
                    ILayeredFormOpacity? mask = null;
                    try
                    {
                        if (config.Mask) dialogResult = control.ShowDialogMask(frm, out mask);
                        else dialogResult = frm.ShowDialog();
                    }
                    catch
                    {
                        mask?.IClose();
                        throw;
                    }
                    finally
                    {
                        SafeDispose(frm);
                    }
                    return dialogResult;
                }
                else
                {
                    config.Mask = config.MaskClosable = false;
                    var dialogResultN = DialogResult.None;
                    var frm_modal = new LayeredFormModal(config, true);
                    try
                    {
                        dialogResultN = frm_modal.ShowDialog();
                    }
                    finally
                    {
                        SafeDispose(frm_modal);
                    }
                    return dialogResultN;
                }
            }
            catch
            {
                return DialogResult.None;
            }
        }

        /// <summary>
        /// ShowDialog 返回后兜底释放弹窗：多数关闭路径已自行释放，这里主要覆盖
        /// ShowDialog 抛异常等未走完关闭流程的情况（否则会漏掉 HWND 与内容控件）。
        /// </summary>
        static void SafeDispose(Form frm)
        {
            if (frm.IsDisposed) return;
            try { frm.Dispose(); }
            catch { }   // 释放失败不影响已拿到的 DialogResult
        }

        #region 配置

        /// <summary>
        /// Model 配置
        /// </summary>
        /// <param name="form">所属窗口</param>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        public static Config config(Form form, string title, string content) => new Config(form, title, content);

        /// <summary>
        /// Model 配置
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        public static Config config(string title, string content) => new Config(title, content);

        /// <summary>
        /// Model 配置
        /// </summary>
        /// <param name="form">所属窗口</param>
        /// <param name="title">标题</param>
        /// <param name="content">控件/Obj</param>
        public static Config config(Form form, string title, object content) => new Config(form, title, content);

        /// <summary>
        /// Model 配置
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="content">控件/Obj</param>
        public static Config config(string title, object content) => new Config(title, content);

        /// <summary>
        /// Model 配置
        /// </summary>
        /// <param name="form">所属窗口</param>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        /// <param name="icon">图标</param>
        public static Config config(Form form, string title, string content, TType icon) => new Config(form, title, content, icon);

        /// <summary>
        /// Model 配置
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="content">内容</param>
        /// <param name="icon">图标</param>
        public static Config config(string title, string content, TType icon) => new Config(title, content, icon);

        /// <summary>
        /// Model 配置
        /// </summary>
        /// <param name="form">所属窗口</param>
        /// <param name="title">标题</param>
        /// <param name="content">控件/Obj</param>
        /// <param name="icon">图标</param>
        public static Config config(Form form, string title, object content, TType icon) => new Config(form, title, content, icon);

        /// <summary>
        /// Model 配置
        /// </summary>
        /// <param name="title">标题</param>
        /// <param name="content">控件/Obj</param>
        /// <param name="icon">图标</param>
        public static Config config(string title, object content, TType icon) => new Config(title, content, icon);

        #endregion

        /// <summary>
        /// 配置
        /// </summary>
        public class Config
        {
            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="target">目标</param>
            /// <param name="title">标题</param>
            /// <param name="content">内容</param>
            public Config(Target target, string title, string content)
            {
                Target = target;
                Title = title;
                Content = content;
            }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="target">目标</param>
            /// <param name="content">内容</param>
            public Config(Target target, Control content)
            {
                Target = target;
                Content = content;
                Padding = new Size(0, 0);
            }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="target">目标</param>
            /// <param name="title">标题</param>
            /// <param name="content">控件/内容</param>
            public Config(Target target, string title, object content)
            {
                Target = target;
                Title = title;
                Content = content;
            }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="target">目标</param>
            /// <param name="title">标题</param>
            /// <param name="content">内容</param>
            /// <param name="icon">图标</param>
            public Config(Target target, string title, string content, TType icon)
            {
                Target = target;
                Title = title;
                Content = content;
                Icon = icon;
            }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="target">目标</param>
            /// <param name="title">标题</param>
            /// <param name="content">控件/内容</param>
            /// <param name="icon">图标</param>
            public Config(Target target, string title, object content, TType icon)
            {
                Target = target;
                Title = title;
                Content = content;
                Icon = icon;
            }

            #region 窗口

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="form">所属窗口</param>
            /// <param name="title">标题</param>
            /// <param name="content">内容</param>
            public Config(Form form, string title, string content) : this(new Target(form), title, content) { }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="form">所属窗口</param>
            /// <param name="content">内容</param>
            public Config(Form form, Control content) : this(new Target(form), content) { }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="form">所属窗口</param>
            /// <param name="title">标题</param>
            /// <param name="content">控件/内容</param>
            public Config(Form form, string title, object content) : this(new Target(form), title, content) { }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="form">所属窗口</param>
            /// <param name="title">标题</param>
            /// <param name="content">内容</param>
            /// <param name="icon">图标</param>
            public Config(Form form, string title, string content, TType icon) : this(new Target(form), title, content, icon) { }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="form">所属窗口</param>
            /// <param name="title">标题</param>
            /// <param name="content">控件/内容</param>
            /// <param name="icon">图标</param>
            public Config(Form form, string title, object content, TType icon) : this(new Target(form), title, content, icon) { }

            #endregion

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="title">标题</param>
            /// <param name="content">内容</param>
            public Config(string title, string content)
            {
                Target = Target.Null;
                Mask = MaskClosable = false;
                Title = title;
                Content = content;
            }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="title">标题</param>
            /// <param name="content">控件/内容</param>
            public Config(string title, object content)
            {
                Target = Target.Null;
                Mask = MaskClosable = false;
                Title = title;
                Content = content;
            }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="title">标题</param>
            /// <param name="content">内容</param>
            /// <param name="icon">图标</param>
            public Config(string title, string content, TType icon)
            {
                Target = Target.Null;
                Mask = MaskClosable = false;
                Title = title;
                Content = content;
                Icon = icon;
            }

            /// <summary>
            /// Model 配置
            /// </summary>
            /// <param name="title">标题</param>
            /// <param name="content">控件/内容</param>
            /// <param name="icon">图标</param>
            public Config(string title, object content, TType icon)
            {
                Target = Target.Null;
                Mask = MaskClosable = false;
                Title = title;
                Content = content;
                Icon = icon;
            }

            /// <summary>
            /// 所属目标
            /// </summary>
            public Target Target { get; set; }

            /// <summary>
            /// 所属窗口
            /// </summary>
            [Obsolete("use Target")]
            public Form? Form => Target.GetForm;

            /// <summary>
            /// 标题
            /// </summary>
            public string? Title { get; set; }

            /// <summary>
            /// 控件/内容
            /// </summary>
            public object Content { get; set; }

            /// <summary>
            /// 内容边距
            /// </summary>
            public Size ContentPadding { get; set; }

            /// <summary>
            /// 使用图标边距
            /// </summary>
            public bool UseIconPadding { get; set; } = true;

            /// <summary>
            /// 消息框宽度
            /// </summary>
            public int? Width { get; set; } = 416;

            /// <summary>
            /// 适配屏幕大小
            /// </summary>
            public bool FitScreen { get; set; } = true;

            /// <summary>
            /// 字体
            /// </summary>
            public Font? Font { get; set; }

            /// <summary>
            /// 色彩模式
            /// </summary>
            public TAMode ColorScheme { get; set; } = TAMode.Auto;

            /// <summary>
            /// 是否支持键盘 esc 关闭
            /// </summary>
            public bool Keyboard { get; set; } = true;

            /// <summary>
            /// 是否展示遮罩
            /// </summary>
            public bool Mask { get; set; } = true;

            /// <summary>
            /// 点击蒙层是否允许关闭
            /// </summary>
            public bool MaskClosable { get; set; } = true;

            /// <summary>
            /// 关闭后手动激活父窗口
            /// </summary>
            public bool ManualActivateParent { get; set; }

            /// <summary>
            /// 是否显示关闭图标
            /// </summary>
            public bool CloseIcon { get; set; }

            /// <summary>
            /// 默认是否焦点
            /// </summary>
            public bool DefaultFocus { get; set; }

            /// <summary>
            /// 默认接受OK按钮
            /// </summary>
            public bool DefaultAcceptButton { get; set; } = true;

            /// <summary>
            /// 取消按钮字体
            /// </summary>
            public Font? CancelFont { get; set; }

            /// <summary>
            /// 确认按钮字体
            /// </summary>
            public Font? OkFont { get; set; }

            /// <summary>
            /// 按钮栏高度
            /// </summary>
            public int BtnHeight { get; set; } = 38;

            /// <summary>
            /// 边距
            /// </summary>
            public Size Padding { get; set; } = new Size(24, 20);

            string? canceltext = Localization.Get("Cancel", "取消");
            /// <summary>
            /// 取消按钮文字
            /// </summary>
            public string? CancelText
            {
                get => canceltext;
                set
                {
                    if (canceltext == value) return;
                    canceltext = value;
                    Layered?.SetCancelText(value);
                }
            }

            string oktext = Localization.Get("OK", "确定");
            /// <summary>
            /// 确认按钮文字
            /// </summary>
            public string OkText
            {
                get => oktext;
                set
                {
                    if (oktext == value) return;
                    oktext = value;
                    Layered?.SetOkText(value);
                }
            }

            internal LayeredFormModal? Layered;

            /// <summary>
            /// 确认按钮类型
            /// </summary>
            public TTypeMini OkType { get; set; } = TTypeMini.Primary;

            /// <summary>
            /// 图标
            /// </summary>
            public TType Icon { get; set; } = TType.None;

            public IconInfo? IconCustom { get; set; }

            /// <summary>
            /// 确定回调
            /// </summary>
            public Func<Config, bool>? OnOk { get; set; }

            /// <summary>
            /// 确定回调（异步）
            /// </summary>
            public Func<Config, Task<bool>>? OnOkAsync { get; set; }

            /// <summary>
            /// 关闭回调，返回 true 允许关闭，false 阻止关闭
            /// </summary>
            public Func<Config, string?, bool>? OnClosing { get; set; }

            /// <summary>
            /// 禁用按钮加载
            /// </summary>
            public bool LoadingDisable { get; set; }

            /// <summary>
            /// 用户定义数据
            /// </summary>
            public object? Tag { get; set; }

            /// <summary>
            /// 加载时禁用取消按钮
            /// </summary>
            public bool LoadingDisableCancel { get; set; }

            /// <summary>
            /// 拖拽窗口
            /// </summary>
            public bool Draggable { get; set; } = true;

            /// <summary>
            /// 启用声音
            /// </summary>
            public bool EnableSound { get; set; }

            #region 自定义按钮

            /// <summary>
            /// 自定义按钮
            /// </summary>
            public Btn[]? Btns { get; set; }

            /// <summary>
            /// 自定义按钮回调
            /// </summary>
            public Func<Button, bool>? OnBtns { get; set; }

            /// <summary>
            /// 自定义按钮回调 (异步)
            /// </summary>
            public Func<Button, Task<bool>>? OnBtnsAsync { get; set; }

            #endregion

            /// <summary>
            /// 自定义按钮样式回调
            /// </summary>
            public Action<string, Button>? OnButtonStyle { get; set; }

            /// <summary>
            /// Enables navigation between modal buttons using the left and right arrow keys.
            /// </summary>
            public bool ButtonArrowNavigation { get; set; } = false;

            public void Close()
            {
                var layered = Layered;
                // 句柄未创建 / 已销毁时 BeginInvoke 会抛 InvalidOperationException
                if (layered == null || layered.IsDisposed || !layered.IsHandleCreated) return;
                try { layered.BeginInvoke(layered.Close); }
                catch { }
            }

            public void DialogResult(DialogResult result = System.Windows.Forms.DialogResult.OK)
            {
                var layered = Layered;
                if (layered == null || layered.IsDisposed || !layered.IsHandleCreated) return;
                try { layered.BeginInvoke(() => layered.DialogResult = result); }
                catch { }
            }

            /// <summary>
            /// 是否可调整大小
            /// </summary>
            public bool Resizable { get; set; }

            /// <summary>
            /// 最小大小
            /// </summary>
            public Size? MinimumSize { get; set; }

            /// <summary>
            /// 最大大小
            /// </summary>
            public Size? MaximumSize { get; set; }

            #region 设置

            public Config SetContentPadding(int x, int y)
            {
                ContentPadding = new Size(x, y);
                return this;
            }
            public Config SetContentPadding(int size)
            {
                ContentPadding = new Size(size, size);
                return this;
            }
            public Config SetContentPadding(Size size)
            {
                ContentPadding = size;
                return this;
            }
            public Config SetUseIconPadding(bool value = false)
            {
                UseIconPadding = value;
                return this;
            }
            public Config SetWidth(int? value = null)
            {
                Width = value;
                return this;
            }
            public Config SetFitScreen(bool value = false)
            {
                FitScreen = value;
                return this;
            }
            public Config SetFont(Font? value)
            {
                Font = value;
                return this;
            }
            public Config SetKeyboard(bool value = false)
            {
                Keyboard = value;
                return this;
            }
            public Config SetMask(bool value = false)
            {
                Mask = value;
                return this;
            }
            public Config SetMaskClosable(bool value = false)
            {
                MaskClosable = value;
                return this;
            }
            public Config SetManualActivateParent(bool value = true)
            {
                ManualActivateParent = value;
                return this;
            }
            public Config SetCloseIcon(bool value = true)
            {
                CloseIcon = value;
                return this;
            }
            public Config SetDefaultFocus(bool value = true)
            {
                DefaultFocus = value;
                return this;
            }
            public Config SetDefaultAcceptButton(bool value = false)
            {
                DefaultAcceptButton = value;
                return this;
            }
            public Config SetInput(Input value)
            {
                DefaultFocus = true;
                value.KeyPress += (a, b) =>
                {
                    if (b.KeyChar == 13)
                    {
                        b.Handled = true;
                        if (string.IsNullOrEmpty(value.Text)) return;
                        DialogResult();
                    }
                };
                return this;
            }
            public Config SetBtnHeight(int value = 0)
            {
                BtnHeight = value;
                return this;
            }
            public Config SetPadding(int x, int y)
            {
                Padding = new Size(x, y);
                return this;
            }
            public Config SetPadding(int size)
            {
                Padding = new Size(size, size);
                return this;
            }
            public Config SetPadding(Size size)
            {
                Padding = size;
                return this;
            }

            #region 按钮

            public Config SetCancelHide()
            {
                CancelText = null;
                return this;
            }
            public Config SetCancel(Font? font)
            {
                CancelFont = font;
                return this;
            }
            public Config SetCancel(string? value)
            {
                CancelText = value;
                return this;
            }
            public Config SetCancel(string? value, Font? font)
            {
                CancelText = value;
                CancelFont = font;
                return this;
            }

            public Config SetOk(string value, TTypeMini type)
            {
                OkText = value;
                OkType = type;
                return this;
            }
            public Config SetOk(Font? font)
            {
                OkFont = font;
                return this;
            }
            public Config SetOk(string value)
            {
                OkText = value;
                return this;
            }
            public Config SetOk(string value, Font? font)
            {
                OkText = value;
                OkFont = font;
                return this;
            }
            public Config SetOk(TTypeMini value = TTypeMini.Error)
            {
                OkType = value;
                return this;
            }
            public Config SetOk(Func<Config, bool>? value)
            {
                OnOk = value;
                return this;
            }
            public Config SetOk(Func<Config, Task<bool>>? value)
            {
                OnOkAsync = value;
                return this;
            }

            #endregion

            public Config SetTag(object? value)
            {
                Tag = value;
                return this;
            }
            public Config SetOnClosing(Func<Config, string?, bool>? value)
            {
                OnClosing = value;
                return this;
            }
            public Config SetLoadingDisable(bool value = true)
            {
                LoadingDisable = value;
                return this;
            }
            public Config SetLoadingDisableCancel(bool value = true)
            {
                LoadingDisableCancel = value;
                return this;
            }
            public Config SetDraggable(bool value = false)
            {
                Draggable = value;
                return this;
            }
            public Config SetColorScheme(TAMode value)
            {
                ColorScheme = value;
                return this;
            }
            public Config SetEnableSound(bool value = true)
            {
                EnableSound = value;
                return this;
            }
            public Config SetResizable(bool value = true)
            {
                Resizable = value;
                return this;
            }
            public Config SetMinimumSize(Size? value)
            {
                MinimumSize = value;
                return this;
            }
            public Config SetMaximumSize(Size? value)
            {
                MaximumSize = value;
                return this;
            }

            #region 图标

            public Config SetIcon(TType icon = TType.Success)
            {
                IconCustom = null;
                Icon = icon;
                return this;
            }

            public Config SetIcon(string svg) => SetIcon(new IconInfo(svg));
            public Config SetIcon(string svg, Color? fill) => SetIcon(new IconInfo(svg, fill));
            public Config SetIcon(string svg, Color back, bool round) => SetIcon(new IconInfo(svg) { Back = back, Round = round });
            public Config SetIcon(string svg, Color back, int radius) => SetIcon(new IconInfo(svg) { Back = back, Radius = radius });
            public Config SetIcon(string svg, Color? fill, Color back, bool round) => SetIcon(new IconInfo(svg, fill) { Back = back, Round = round });
            public Config SetIcon(string svg, Color? fill, Color back, int radius) => SetIcon(new IconInfo(svg, fill) { Back = back, Radius = radius });

            public Config SetIcon(IconInfo iconInfo)
            {
                IconCustom = iconInfo;
                return this;
            }

            #endregion

            #region 自定义按钮

            public Config SetBtns(params Btn[] value)
            {
                Btns = value;
                return this;
            }
            public Config SetBtns(Func<Button, bool>? call, params Btn[] value)
            {
                Btns = value;
                OnBtns = call;
                return this;
            }
            public Config SetBtns(Func<Button, bool>? value)
            {
                OnBtns = value;
                return this;
            }
            public Config SetBtnsAsync(Func<Button, Task<bool>>? call, params Btn[] value)
            {
                Btns = value;
                OnBtnsAsync = call;
                return this;
            }
            public Config SetBtnsAsync(Func<Button, Task<bool>>? value)
            {
                OnBtnsAsync = value;
                return this;
            }
            public Config SetButtonStyle(Action<string, Button>? value)
            {
                OnButtonStyle = value;
                return this;
            }

            /// <summary>
            /// Enables navigation between modal buttons using the left and right arrow keys.
            /// </summary>
            public Config SetButtonArrowNavigation(bool value = true)
            {
                ButtonArrowNavigation = value;
                return this;
            }

            #endregion

            #endregion
        }

        /// <summary>
        /// 按钮
        /// </summary>
        public class Btn
        {
            /// <summary>
            /// 自定义按钮
            /// </summary>
            /// <param name="name">按钮名称</param>
            /// <param name="text">按钮文字</param>
            /// <param name="type">按钮类型</param>
            public Btn(string name, string text, TTypeMini type = TTypeMini.Default)
            {
                Name = name;
                Text = text;
                Type = type;
            }

            /// <summary>
            /// 自定义按钮
            /// </summary>
            /// <param name="name">按钮名称</param>
            /// <param name="text">按钮文字</param>
            /// <param name="fore">字体颜色</param>
            /// <param name="back">背景颜色</param>
            /// <param name="type">按钮类型</param>
            public Btn(string name, string text, Color fore, Color back, TTypeMini type = TTypeMini.Default)
            {
                Name = name;
                Text = text;
                Fore = fore;
                Back = back;
                Type = type;
            }

            /// <summary>
            /// 按钮名称
            /// </summary>
            public string Name { get; set; }
            /// <summary>
            /// 按钮文字
            /// </summary>
            public string Text { get; set; }
            /// <summary>
            /// 按钮类型
            /// </summary>
            public TTypeMini Type { get; set; }

            /// <summary>
            /// 文字颜色
            /// </summary>
            public Color? Fore { get; set; }

            /// <summary>
            /// 背景颜色
            /// </summary>
            public Color? Back { get; set; }

            /// <summary>
            /// 是否执行回调
            /// </summary>
            public DialogResult DialogResult { get; set; } = DialogResult.None;

            /// <summary>
            /// 用户定义数据
            /// </summary>
            public object? Tag { get; set; }

            #region 设置

            public Btn SetType(TTypeMini value = TTypeMini.Primary)
            {
                Type = value;
                return this;
            }
            public Btn SetFore(Color? value)
            {
                Fore = value;
                return this;
            }
            public Btn SetBack(Color? value)
            {
                Back = value;
                return this;
            }
            public Btn SetDialogResult(DialogResult value = DialogResult.OK)
            {
                DialogResult = value;
                return this;
            }
            public Btn SetTag(object? value)
            {
                Tag = value;
                return this;
            }

            #endregion
        }

        /// <summary>
        /// 多行文本
        /// </summary>
        public class TextLine
        {
            public TextLine(string text)
            {
                Text = text;
            }
            public TextLine(string text, int gap)
            {
                Text = text;
                Gap = gap;
            }
            public TextLine(string text, int gap, Color fore)
            {
                Text = text;
                Gap = gap;
                Fore = fore;
            }
            public TextLine(string text, Color fore)
            {
                Text = text;
                Fore = fore;
            }

            /// <summary>
            /// 文字
            /// </summary>
            public string Text { get; set; }

            /// <summary>
            /// 间距
            /// </summary>
            public int Gap { get; set; }

            /// <summary>
            /// 文字颜色
            /// </summary>
            public Color? Fore { get; set; }

            /// <summary>
            /// 字体
            /// </summary>
            public Font? Font { get; set; }

            /// <summary>
            /// 用户定义数据
            /// </summary>
            public object? Tag { get; set; }

            #region 设置

            public TextLine SetGap(int value)
            {
                Gap = value;
                return this;
            }
            public TextLine SetFore(Color? value)
            {
                Fore = value;
                return this;
            }
            public TextLine SetFont(Font? value)
            {
                Font = value;
                return this;
            }
            public TextLine SetTag(object? value)
            {
                Tag = value;
                return this;
            }

            #endregion
        }

        public class UserControl : System.Windows.Forms.UserControl
        {
            internal LayeredFormModal? Layered;

            public void SetTitle(string text)
            {
                if (Layered == null) return;
                Layered.config.Title = text;
                Layered.Invalidate();
            }

            public void SetOkText(string text) => Layered?.SetOkText(text);
            public void SetCancelText(string text) => Layered?.SetCancelText(text);

            public void SetDialogResult(DialogResult result)
            {
                if (Layered == null) return;
                Layered.DialogResult = result;
            }
        }
    }
}