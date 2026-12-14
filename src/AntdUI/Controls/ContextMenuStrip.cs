// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// 右键菜单
    /// </summary>
    public static class ContextMenuStrip
    {
        static ConcurrentDictionary<NotifyIcon, Form> dic = new ConcurrentDictionary<NotifyIcon, Form>();

        /// <summary>
        /// ContextMenuStrip 右键菜单
        /// </summary>
        /// <param name="control">所属控件</param>
        /// <param name="call">点击回调</param>
        /// <param name="items">内容</param>
        public static Form? open(Control control, Action<IContextMenuStrip> call, IContextMenuStripItem[] items, int sleep = 0) => open(new Config(control, call, items, sleep));

        /// <summary>
        /// ContextMenuStrip 右键菜单
        /// </summary>
        /// <param name="control">所属控件</param>
        /// <param name="notifyIcon">托盘</param>
        /// <param name="call">点击回调</param>
        /// <param name="items">内容</param>
        public static Form? open(Control control, NotifyIcon notifyIcon, Action<IContextMenuStrip> call, IContextMenuStripItem[] items, int sleep = 0)
        {
            var form = open(new Config(control, call, items, sleep)
            {
                TopMost = true,
                Align = TAlign.TL
            });
            if (form == null) return form;
            if (dic.TryRemove(notifyIcon, out var find)) find.Close();
            dic.TryAdd(notifyIcon, form);
            form.FormClosed += (a, b) => dic.TryRemove(notifyIcon, out _);
            return form;
        }

        /// <summary>
        /// ContextMenuStrip 右键菜单
        /// </summary>
        /// <param name="config">配置</param>
        public static Form? open(this Config config)
        {
            if (config.Target.IsCreated(out var invoke, out var obj))
            {
                if (invoke) return ITask.Invoke(obj!, new Func<Form?>(() => open(config)));
                var frm = new LayeredFormContextMenuStrip(config);
                config.Target.Show(frm);
                return frm;
            }
            return null;
        }

        /// <summary>
        /// 配置
        /// </summary>
        public class Config
        {
            public Config(Target target, Action<IContextMenuStrip> call, IContextMenuStripItem[] items, int sleep = 0)
            {
                Target = target;
                Call = call;
                Items = items;
                CallSleep = sleep;
            }

            public Config(Control control, Action<IContextMenuStrip> call, IContextMenuStripItem[] items, int sleep = 0) : this(new Target(control), call, items, sleep)
            {
            }

            /// <summary>
            /// 所属目标
            /// </summary>
            public Target Target { get; set; }

            /// <summary>
            /// 所属控件
            /// </summary>
            [Obsolete("use Target")]
            public Control Control => Target.GetControl!;

            /// <summary>
            /// 菜单内容
            /// </summary>
            public IContextMenuStripItem[] Items { get; set; }

            /// <summary>
            /// 字体
            /// </summary>
            public Font? Font { get; set; }

            /// <summary>
            /// Gets or sets the font used to display subtext.
            /// When null, the subtext uses 80% of the main font size.
            /// </summary>
            public Font? SubTextFont { get; set; }

            /// <summary>
            /// 圆角
            /// </summary>
            public int Radius { get; set; } = 6;

            public float Gap { get; set; } = 0.286F;
            public float IconRatio { get; set; } = 1.14F;
            public float IconGap { get; set; } = 0.6F;
            public float CheckRatio { get; set; } = 0.8F;
            public float[] PaddRatio { get; set; } = new float[] { 0.72F, 0.432F };

            /// <summary>
            /// 是否置顶
            /// </summary>
            public bool TopMost { get; set; }

            /// <summary>
            /// 延迟回调
            /// </summary>
            public int CallSleep { get; set; }

            /// <summary>
            /// 是否抢占焦点
            /// </summary>
            public bool UFocus { get; set; }

            /// <summary>
            /// 坐标
            /// </summary>
            public Point? Location { get; set; }

            /// <summary>
            /// 方向
            /// </summary>
            public TAlign Align { get; set; } = TAlign.BR;

            /// <summary>
            /// 点击回调
            /// </summary>
            public Action<IContextMenuStrip> Call { get; set; }

            /// <summary>
            /// 关闭回调
            /// </summary>
            public Action? OnClose { get; set; }

            /// <summary>
            /// 色彩模式
            /// </summary>
            public TAMode ColorScheme { get; set; } = TAMode.Auto;

            /// <summary>
            /// 多行文本
            /// </summary>
            public bool TextMultiline { get; set; }

            #region 设置

            public Config SetFont(Font? value)
            {
                Font = value;
                return this;
            }

            public Config SetRadius(int value = 0)
            {
                Radius = value;
                return this;
            }

            #region 比例

            /// <summary>
            /// 设置全局缩放比例
            /// </summary>
            public Config SetRatio(float value = 0.7F)
            {
                Gap = 0.286F * value;
                IconRatio = 1.14F * value;
                IconGap = 0.6F * value;
                CheckRatio = 0.8F * value;
                PaddRatio = new float[] { 0.72F * value, 0.432F * value };
                return this;
            }
            public Config SetGap(float value)
            {
                Gap = value;
                return this;
            }
            public Config SetIconRatio(float value)
            {
                IconRatio = value;
                return this;
            }
            public Config SetIconGap(float value)
            {
                IconGap = value;
                return this;
            }
            public Config SetCheckRatio(float value)
            {
                CheckRatio = value;
                return this;
            }
            public Config SetPaddRatio(float value)
            {
                PaddRatio = new float[] { value, value };
                return this;
            }
            public Config SetPaddRatio(float x, int y)
            {
                PaddRatio = new float[] { x, y };
                return this;
            }

            #endregion

            public Config SetTopMost(bool value = true)
            {
                TopMost = value;
                return this;
            }

            public Config SetAlign(TAlign value = TAlign.BR)
            {
                Align = value;
                return this;
            }

            public Config SetColorScheme(TAMode value)
            {
                ColorScheme = value;
                return this;
            }

            public Config SetTextMultiline(bool value = true)
            {
                TextMultiline = value;
                return this;
            }

            public Config SetUFocus(bool value = true)
            {
                UFocus = value;
                return this;
            }

            public Config SetCallSleep(int value = 100)
            {
                CallSleep = value;
                return this;
            }

            public Config SetLocation(Point? value)
            {
                Location = value;
                return this;
            }

            public Config SetClose(Action? value)
            {
                OnClose = value;
                return this;
            }

            #endregion
        }
    }

    /// <summary>
    /// 右键菜单项
    /// </summary>
    public class ContextMenuStripItem : IContextMenuStripItem, IContextMenuStrip
    {
        /// <summary>
        /// 右键菜单项
        /// </summary>
        public ContextMenuStripItem() { }

        /// <summary>
        /// 右键菜单项
        /// </summary>
        /// <param name="text">文本</param>
        public ContextMenuStripItem(string text)
        {
            _text = text;
        }

        /// <summary>
        /// 右键菜单项
        /// </summary>
        /// <param name="text">文本</param>
        /// <param name="subtext">子文本</param>
        public ContextMenuStripItem(string text, string subtext)
        {
            _text = text;
            subText = subtext;
        }

        /// <summary>
        /// ID
        /// </summary>
        public string? ID { get; set; }

        string? _text;
        /// <summary>
        /// 文本
        /// </summary>
        public string? Text
        {
            get => Localization.GetLangI(LocalizationText, _text, new string?[] { "{id}", ID });
            set => _text = value;
        }

        /// <summary>
        /// 国际化（文本）
        /// </summary>
        public string? LocalizationText { get; set; }

        string? subText;
        /// <summary>
        /// 子文本
        /// </summary>
        public string? SubText
        {
            get => Localization.GetLangI(LocalizationSubText, subText, new string?[] { "{id}", ID });
            set => subText = value;
        }

        /// <summary>
        /// 国际化（子文本）
        /// </summary>
        public string? LocalizationSubText { get; set; }

        /// <summary>
        /// 文字颜色
        /// </summary>
        public Color? Fore { get; set; }

        /// <summary>
        /// 背景颜色
        /// </summary>
        public Color? Back { get; set; }

        /// <summary>
        /// 悬停背景颜色
        /// </summary>
        public Color? BackHover { get; set; }

        /// <summary>
        /// 背景渐变色
        /// </summary>
        public string? BackExtend { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public Image? Icon { get; set; }

        /// <summary>
        /// 图标SVG
        /// </summary>
        public string? IconSvg { get; set; }

        internal bool HasIcon => IconSvg != null || Icon != null;

        /// <summary>
        /// 使能
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 选中
        /// </summary>
        public bool Checked { get; set; }

        /// <summary>
        /// 子项
        /// </summary>
        public IContextMenuStripItem[]? Sub { get; set; }

        /// <summary>
        /// 用户定义数据
        /// </summary>
        public object? Tag { get; set; }

        #region 设置

        public ContextMenuStripItem SetFore(Color? value)
        {
            Fore = value;
            return this;
        }
        public ContextMenuStripItem SetBack(Color? value)
        {
            Back = value;
            return this;
        }
        public ContextMenuStripItem SetBack(string? value)
        {
            BackExtend = value;
            return this;
        }
        public ContextMenuStripItem SetBackHover(Color? value)
        {
            BackHover = value;
            return this;
        }
        public ContextMenuStripItem SetID(string? value)
        {
            ID = value;
            return this;
        }

        public ContextMenuStripItem SetText(string value, string? localization = null)
        {
            Text = value;
            LocalizationText = localization;
            return this;
        }

        public ContextMenuStripItem SetSubText(string value, string? localization = null)
        {
            SubText = value;
            LocalizationSubText = localization;
            return this;
        }

        #region 图标

        public ContextMenuStripItem SetIcon(Image? value)
        {
            Icon = value;
            return this;
        }

        public ContextMenuStripItem SetIcon(string? svg)
        {
            IconSvg = svg;
            return this;
        }

        public ContextMenuStripItem SetIcon(Image? value, string? svg)
        {
            Icon = value;
            IconSvg = svg;
            return this;
        }

        #endregion

        public ContextMenuStripItem SetEnabled(bool value = false)
        {
            Enabled = value;
            return this;
        }
        public ContextMenuStripItem SetChecked(bool value = true)
        {
            Checked = value;
            return this;
        }
        public ContextMenuStripItem SetSub(params IContextMenuStripItem[] value)
        {
            Sub = value;
            return this;
        }
        public ContextMenuStripItem SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #endregion
    }

    /// <summary>
    /// 右键菜单分割项
    /// </summary>
    public class ContextMenuStripItemDivider : IContextMenuStripItem
    {
    }

    /// <summary>
    /// 右键菜单并排按钮项
    /// </summary>
    public class ContextMenuStripItemButtons : IContextMenuStripItem
    {
        public ContextMenuStripItemButtons()
        {
        }
        public ContextMenuStripItemButtons(params ContextMenuStripItemButton[] value)
        {
            Items = value;
        }

        /// <summary>
        /// 按钮集合
        /// </summary>
        public ContextMenuStripItemButton[]? Items { get; set; }

        public float FontRatio { get; set; } = 0.7F;

        /// <summary>
        /// 是否正方形
        /// </summary>
        public bool Square { get; set; }

        #region 设置

        public ContextMenuStripItemButtons Set(params ContextMenuStripItemButton[] value)
        {
            Items = value;
            return this;
        }

        public ContextMenuStripItemButtons SetFontRatio(float value = 1F)
        {
            FontRatio = value;
            return this;
        }
        public ContextMenuStripItemButtons SetSquare(bool value = true)
        {
            Square = value;
            return this;
        }

        #endregion
    }

    /// <summary>
    /// 右键菜单项
    /// </summary>
    public class ContextMenuStripItemButton : IContextMenuStripItem, IContextMenuStrip
    {
        /// <summary>
        /// ID
        /// </summary>
        public string? ID { get; set; }

        string? _text;
        /// <summary>
        /// 文本
        /// </summary>
        public string? Text
        {
            get => Localization.GetLangI(LocalizationText, _text, new string?[] { "{id}", ID });
            set => _text = value;
        }

        /// <summary>
        /// 国际化（文本）
        /// </summary>
        public string? LocalizationText { get; set; }

        /// <summary>
        /// 文字颜色
        /// </summary>
        public Color? Fore { get; set; }

        /// <summary>
        /// 背景颜色
        /// </summary>
        public Color? Back { get; set; }

        /// <summary>
        /// 悬停背景颜色
        /// </summary>
        public Color? BackHover { get; set; }

        /// <summary>
        /// 背景渐变色
        /// </summary>
        public string? BackExtend { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public Image? Icon { get; set; }

        /// <summary>
        /// 图标SVG
        /// </summary>
        public string? IconSvg { get; set; }

        internal bool HasIcon => IconSvg != null || Icon != null;

        /// <summary>
        /// 使能
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// 选中
        /// </summary>
        public bool Checked { get; set; }

        /// <summary>
        /// 用户定义数据
        /// </summary>
        public object? Tag { get; set; }

        #region 设置

        public ContextMenuStripItemButton SetFore(Color? value)
        {
            Fore = value;
            return this;
        }
        public ContextMenuStripItemButton SetBack(Color? value)
        {
            Back = value;
            return this;
        }
        public ContextMenuStripItemButton SetBack(string? value)
        {
            BackExtend = value;
            return this;
        }
        public ContextMenuStripItemButton SetBackHover(Color? value)
        {
            BackHover = value;
            return this;
        }
        public ContextMenuStripItemButton SetID(string? value)
        {
            ID = value;
            return this;
        }

        public ContextMenuStripItemButton SetText(string value, string? localization = null)
        {
            Text = value;
            LocalizationText = localization;
            return this;
        }

        #region 图标

        public ContextMenuStripItemButton SetIcon(Image? value)
        {
            Icon = value;
            return this;
        }

        public ContextMenuStripItemButton SetIcon(string? svg)
        {
            IconSvg = svg;
            return this;
        }

        public ContextMenuStripItemButton SetIcon(Image? value, string? svg)
        {
            Icon = value;
            IconSvg = svg;
            return this;
        }

        #endregion

        public ContextMenuStripItemButton SetEnabled(bool value = false)
        {
            Enabled = value;
            return this;
        }
        public ContextMenuStripItemButton SetTag(object? value)
        {
            Tag = value;
            return this;
        }

        #endregion
    }

    public interface IContextMenuStrip
    {
        /// <summary>
        /// ID
        /// </summary>
        string? ID { get; set; }

        /// <summary>
        /// 文本
        /// </summary>
        string? Text { get; set; }

        /// <summary>
        /// 使能
        /// </summary>
        bool Enabled { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        Image? Icon { get; set; }

        /// <summary>
        /// 图标SVG
        /// </summary>
        string? IconSvg { get; set; }

        /// <summary>
        /// 选中
        /// </summary>
        bool Checked { get; set; }

        /// <summary>
        /// 用户定义数据
        /// </summary>
        object? Tag { get; set; }
    }

    public class IContextMenuStripItem
    {
        public ContextMenuStripItem? ParentItem { get; internal set; }
    }
}