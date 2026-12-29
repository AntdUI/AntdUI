// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AntdUI
{
    /// <summary>
    /// Button 按钮
    /// </summary>
    /// <remarks>按钮用于开始一个即时操作。</remarks>
    [Description("Button 按钮")]
    [ToolboxItem(true)]
    [DefaultProperty("Text")]
    public class Button : IControl, IButtonControl, IEventListener, IAutoSizeControl
    {
        public Button() : base(ControlType.Button)
        {
            base.BackColor = Color.Transparent;
        }

        #region 属性

        /// <summary>
        /// 原装背景颜色
        /// </summary>
        [Description("原装背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Color), "Transparent")]
        public Color OriginalBackColor
        {
            get => base.BackColor;
            set => base.BackColor = value;
        }

        #region 前景

        /// <summary>
        /// 文字颜色
        /// </summary>
        [Description("文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public new Color? ForeColor
        {
            get => ColorToken.ForeColor;
            set
            {
                if (ColorToken.ForeColor == value) return;
                ColorToken.ForeColor = value;
                Invalidate();
                OnPropertyChanged(nameof(ForeColor));
            }
        }

        /// <summary>
        /// 悬停文字颜色
        /// </summary>
        [Description("悬停文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ForeHover
        {
            get => ColorToken.ForeHover;
            set
            {
                if (ColorToken.ForeHover == value) return;
                ColorToken.ForeHover = value;
                OnPropertyChanged(nameof(ForeHover));
            }
        }

        /// <summary>
        /// 激活文字颜色
        /// </summary>
        [Description("激活文字颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ForeActive
        {
            get => ColorToken.ForeActive;
            set
            {
                if (ColorToken.ForeActive == value) return;
                ColorToken.ForeActive = value;
                OnPropertyChanged(nameof(ForeActive));
            }
        }

        #endregion

        #region 背景

        /// <summary>
        /// 背景颜色
        /// </summary>
        [Description("背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public new Color? BackColor
        {
            get => ColorToken.BackColor;
            set
            {
                if (ColorToken.BackColor == value) return;
                ColorToken.BackColor = value;
                Invalidate();
                OnPropertyChanged(nameof(BackColor));
            }
        }

        string? backExtend;
        /// <summary>
        /// 背景渐变色
        /// </summary>
        [Description("背景渐变色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? BackExtend
        {
            get => backExtend;
            set
            {
                if (backExtend == value) return;
                backExtend = value;
                Invalidate();
                OnPropertyChanged(nameof(BackExtend));
            }
        }

        /// <summary>
        /// 悬停背景颜色
        /// </summary>
        [Description("悬停背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BackHover
        {
            get => ColorToken.BackHover;
            set
            {
                if (ColorToken.BackHover == value) return;
                ColorToken.BackHover = value;
                OnPropertyChanged(nameof(BackHover));
            }
        }

        /// <summary>
        /// 激活背景颜色
        /// </summary>
        [Description("激活背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BackActive
        {
            get => ColorToken.BackActive;
            set
            {
                if (ColorToken.BackActive == value) return;
                ColorToken.BackActive = value;
                OnPropertyChanged(nameof(BackActive));
            }
        }

        Image? backImage;
        /// <summary>
        /// 背景图片
        /// </summary>
        [Description("背景图片"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public new Image? BackgroundImage
        {
            get => backImage;
            set
            {
                if (backImage == value) return;
                backImage = value;
                Invalidate();
                OnPropertyChanged(nameof(BackgroundImage));
            }
        }

        TFit backFit = TFit.Fill;
        /// <summary>
        /// 背景图片布局
        /// </summary>
        [Description("背景图片布局"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TFit.Fill)]
        public new TFit BackgroundImageLayout
        {
            get => backFit;
            set
            {
                if (backFit == value) return;
                backFit = value;
                Invalidate();
                OnPropertyChanged(nameof(BackgroundImageLayout));
            }
        }

        /// <summary>
        /// 悬停动画时长
        /// </summary>
        [Description("悬停动画时长"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(200)]
        public int HoverAnimation { get; set; } = 200;

        #endregion

        #region 默认样式

        /// <summary>
        /// Default模式背景颜色
        /// </summary>
        [Description("Default模式背景颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? DefaultBack
        {
            get => ColorToken.DefaultBack;
            set
            {
                if (ColorToken.DefaultBack == value) return;
                ColorToken.DefaultBack = value;
                if (Type == TTypeMini.Default) Invalidate();
                OnPropertyChanged(nameof(DefaultBack));
            }
        }

        /// <summary>
        /// Default模式边框颜色
        /// </summary>
        [Description("Default模式边框颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? DefaultBorderColor
        {
            get => ColorToken.DefaultBorderColor;
            set
            {
                if (ColorToken.DefaultBorderColor == value) return;
                ColorToken.DefaultBorderColor = value;
                if (Type == TTypeMini.Default) Invalidate();
                OnPropertyChanged(nameof(DefaultBorderColor));
            }
        }

        #endregion

        #region 边框

        float borderWidth = 0;
        /// <summary>
        /// 边框宽度
        /// </summary>
        [Description("边框宽度"), Category("边框"), DefaultValue(0F)]
        public float BorderWidth
        {
            get => borderWidth;
            set
            {
                if (borderWidth == value) return;
                borderWidth = value;
                Invalidate();
                OnPropertyChanged(nameof(BorderWidth));
            }
        }

        /// <summary>
        /// 边框颜色
        /// </summary>
        [Description("边框颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BorderColor
        {
            get => ColorToken.BorderColor;
            set
            {
                if (ColorToken.BorderColor == value) return;
                ColorToken.BorderColor = value;
                Invalidate();
                OnPropertyChanged(nameof(BorderColor));
            }
        }

        /// <summary>
        /// 悬停边框颜色
        /// </summary>
        [Description("悬停边框颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BorderHover
        {
            get => ColorToken.BorderHover;
            set
            {
                if (ColorToken.BorderHover == value) return;
                ColorToken.BorderHover = value;
                OnPropertyChanged(nameof(BorderHover));
            }
        }

        /// <summary>
        /// 激活边框颜色
        /// </summary>
        [Description("激活边框颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? BorderActive
        {
            get => ColorToken.BorderActive;
            set
            {
                if (ColorToken.BorderActive == value) return;
                ColorToken.BorderActive = value;
                OnPropertyChanged(nameof(BorderActive));
            }
        }

        #endregion

        #region 波浪

        int waveSize = 4;
        /// <summary>
        /// 波浪大小
        /// </summary>
        [Description("波浪大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(4)]
        public int WaveSize
        {
            get => waveSize;
            set
            {
                if (waveSize == value) return;
                waveSize = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(WaveSize));
            }
        }

        /// <summary>
        /// 波浪颜色
        /// </summary>
        [Description("波浪颜色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? WaveColor { get; set; }

        /// <summary>
        /// 波浪渐变色
        /// </summary>
        [Description("波浪渐变色"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? WaveColorExtend { get; set; }

        bool waveShadow = false;
        /// <summary>
        /// 波浪投影
        /// </summary>
        [Description("波浪投影"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool WaveShadow
        {
            get => waveShadow;
            set
            {
                if (waveShadow == value) return;
                waveShadow = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(WaveShadow));
            }
        }

        bool wavePadding = true;
        /// <summary>
        /// 波浪投影边距
        /// </summary>
        [Description("波浪投影边距"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(true)]
        public bool WavePadding
        {
            get => wavePadding;
            set
            {
                if (wavePadding == value) return;
                wavePadding = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(WavePadding));
            }
        }

        int? waveShadowSize;
        /// <summary>
        /// 波浪投影大小
        /// </summary>
        [Description("波浪投影大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? WaveShadowSize
        {
            get => waveShadowSize;
            set
            {
                if (waveShadowSize == value) return;
                waveShadowSize = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(WaveShadowSize));
            }
        }

        #endregion

        int radius = 6;
        /// <summary>
        /// 圆角
        /// </summary>
        [Description("圆角"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(6)]
        public int Radius
        {
            get => radius;
            set
            {
                if (radius == value) return;
                radius = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(Radius));
            }
        }

        TShape shape = TShape.Default;
        /// <summary>
        /// 形状
        /// </summary>
        [Description("形状"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TShape.Default)]
        public TShape Shape
        {
            get => shape;
            set
            {
                if (shape == value) return;
                shape = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(Shape));
            }
        }

        TButtonDisplayStyle displayStyle = TButtonDisplayStyle.Default;
        /// <summary>
        /// 指定显示图像还是文本
        /// </summary>
        [Description("指定显示图像还是文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TButtonDisplayStyle.Default)]
        public TButtonDisplayStyle DisplayStyle
        {
            get => displayStyle;
            set
            {
                if (displayStyle == value) return;
                displayStyle = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(DisplayStyle));
            }
        }

        TTypeMini type = TTypeMini.Default;
        /// <summary>
        /// 类型
        /// </summary>
        [Description("类型"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TTypeMini.Default)]
        public TTypeMini Type
        {
            get => type;
            set
            {
                if (type == value) return;
                type = value;
                Invalidate();
                OnPropertyChanged(nameof(Type));
            }
        }

        bool ghost = false;
        /// <summary>
        /// 幽灵属性，使按钮背景透明
        /// </summary>
        [Description("幽灵属性，使按钮背景透明"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Ghost
        {
            get => ghost;
            set
            {
                if (ghost == value) return;
                ghost = value;
                Invalidate();
                OnPropertyChanged(nameof(Ghost));
            }
        }

        /// <summary>
        /// 响应真实区域
        /// </summary>
        [Description("响应真实区域"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool RespondRealAreas { get; set; }

        bool showArrow = false;
        /// <summary>
        /// 显示箭头
        /// </summary>
        [Description("显示箭头"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ShowArrow
        {
            get => showArrow;
            set
            {
                if (showArrow == value) return;
                showArrow = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(ShowArrow));
            }
        }

        bool isLink = false;
        /// <summary>
        /// 箭头链接样式
        /// </summary>
        [Description("箭头链接样式"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool IsLink
        {
            get => isLink;
            set
            {
                if (isLink == value) return;
                isLink = value;
                Invalidate();
                OnPropertyChanged(nameof(IsLink));
            }
        }

        /// <summary>
        /// 箭头角度
        /// </summary>
        [Browsable(false), Description("箭头角度"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(-1F)]
        public float ArrowProg { get; set; } = -1F;

        #region 助记键

        bool useMnemonic = true;
        /// <summary>
        /// 助记键
        /// </summary>
        [Description("如果为 true，则前面有(&)号 的第一个字符将用作按钮的助记键"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(true)]
        public bool UseMnemonic
        {
            get => useMnemonic;
            set
            {
                if (useMnemonic == value) return;
                useMnemonic = value;
                if (value) sf |= FormatFlags.HotkeyPrefixShow;
                else sf &= ~FormatFlags.HotkeyPrefixShow;
            }
        }

        protected override bool ProcessMnemonic(char charCode)
        {
            if (useMnemonic && CanProcessMnemonicBefore(charCode, text))
            {
                if (CanProcessMnemonicAfter())
                {
                    PerformClick();
                    return true;
                }
            }
            return base.ProcessMnemonic(charCode);
        }

        #endregion

        #region 文本

        string? text;
        /// <summary>
        /// 文本
        /// </summary>
        [Editor(typeof(System.ComponentModel.Design.MultilineStringEditor), typeof(UITypeEditor))]
        [Description("文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public override string? Text
        {
#pragma warning disable CS8764, CS8766
            get => this.GetLangI(LocalizationText, text);
#pragma warning restore CS8764, CS8766
            set
            {
                if (string.IsNullOrEmpty(value)) value = null;
                if (text == value) return;
                text = value;
                if (BeforeAutoSize()) Invalidate();
                OnTextChanged(EventArgs.Empty);
                OnPropertyChanged(nameof(Text));
            }
        }

        [Description("文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationText { get; set; }

        FormatFlags sf = FormatFlags.Center | FormatFlags.NoWrap | FormatFlags.HotkeyPrefixShow;
        ContentAlignment textAlign = ContentAlignment.MiddleCenter;
        /// <summary>
        /// 文本位置
        /// </summary>
        [Description("文本位置"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(ContentAlignment.MiddleCenter)]
        public ContentAlignment TextAlign
        {
            get => textAlign;
            set
            {
                if (textAlign == value) return;
                textAlign = value;
                sf = textAlign.SetAlignment(sf);
                Invalidate();
                OnPropertyChanged(nameof(TextAlign));
            }
        }

        int? virtualWidth;
        [Description("虚拟宽度"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public int? VirtualWidth
        {
            get => virtualWidth;
            set
            {
                if (virtualWidth == value) return;
                virtualWidth = value;
                Invalidate();
            }
        }

        bool textCenterHasIcon = false;
        /// <summary>
        /// 文本居中显示(包含图标后)
        /// </summary>
        [Description("文本居中显示(包含图标后)"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool TextCenterHasIcon
        {
            get => textCenterHasIcon;
            set
            {
                if (textCenterHasIcon == value) return;
                textCenterHasIcon = value;
                if (HasIcon) Invalidate();
                OnPropertyChanged(nameof(TextCenterHasIcon));
            }
        }

        bool autoEllipsis = false;
        /// <summary>
        /// 文本超出自动处理
        /// </summary>
        [Description("文本超出自动处理"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool AutoEllipsis
        {
            get => autoEllipsis;
            set
            {
                if (autoEllipsis == value) return;
                autoEllipsis = value;
                if (value) sf |= FormatFlags.EllipsisCharacter;
                else sf &= ~FormatFlags.EllipsisCharacter;
                OnPropertyChanged(nameof(AutoEllipsis));
            }
        }

        bool textMultiLine = false;
        /// <summary>
        /// 是否多行
        /// </summary>
        [Description("是否多行"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool TextMultiLine
        {
            get => textMultiLine;
            set
            {
                if (textMultiLine == value) return;
                textMultiLine = value;
                if (value) sf &= ~FormatFlags.NoWrap;
                else sf |= FormatFlags.NoWrap;
                Invalidate();
                OnPropertyChanged(nameof(TextMultiLine));
            }
        }

        #endregion

        #region 图标

        float iconratio = .7F;
        /// <summary>
        /// 图标比例
        /// </summary>
        [Description("图标比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(.7F)]
        public float IconRatio
        {
            get => iconratio;
            set
            {
                if (iconratio == value) return;
                iconratio = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(IconRatio));
            }
        }

        float icongap = .25F;
        /// <summary>
        /// 图标与文字间距比例
        /// </summary>
        [Description("图标与文字间距比例"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(.25F)]
        public float IconGap
        {
            get => icongap;
            set
            {
                if (icongap == value) return;
                icongap = value;
                Invalidate();
                OnPropertyChanged(nameof(IconGap));
            }
        }

        Image? icon;
        /// <summary>
        /// 图标
        /// </summary>
        [Description("图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? Icon
        {
            get => icon;
            set
            {
                if (icon == value) return;
                icon = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(Icon));
            }
        }

        string? iconSvg;
        /// <summary>
        /// 图标SVG
        /// </summary>
        [Description("图标SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? IconSvg
        {
            get => iconSvg;
            set
            {
                if (iconSvg == value) return;
                iconSvg = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(IconSvg));
            }
        }

        public Button SetIcon(Image? value, string? svg = null)
        {
            icon = value;
            iconSvg = svg;
            Invalidate();
            return this;
        }
        public Button SetIcon(string? value, Image? img = null)
        {
            icon = img;
            iconSvg = value;
            Invalidate();
            return this;
        }

        /// <summary>
        /// 是否包含图标
        /// </summary>
        public bool HasIcon => iconSvg != null || icon != null;

        /// <summary>
        /// 图标大小
        /// </summary>
        [Description("图标大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(typeof(Size), "0, 0")]
        public Size IconSize { get; set; }

        /// <summary>
        /// 悬停图标
        /// </summary>
        [Description("悬停图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? IconHover { get; set; }

        /// <summary>
        /// 悬停图标SVG
        /// </summary>
        [Description("悬停图标SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? IconHoverSvg { get; set; }

        /// <summary>
        /// 悬停图标动画时长
        /// </summary>
        [Description("悬停图标动画时长"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(200)]
        public int IconHoverAnimation { get; set; } = 200;

        TAlignMini iconPosition = TAlignMini.Left;
        /// <summary>
        /// 按钮图标组件的位置
        /// </summary>
        [Description("按钮图标组件的位置"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TAlignMini.Left)]
        public TAlignMini IconPosition
        {
            get => iconPosition;
            set
            {
                if (iconPosition == value) return;
                iconPosition = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(IconPosition));
            }
        }

        #endregion

        #region 切换

        #region 动画

        bool AnimationIconToggle = false;
        float AnimationIconToggleValue = 0F;

        #endregion

        /// <summary>
        /// 点击时自动改变选中状态
        /// </summary>
        [Description("点击时自动改变选中状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool AutoToggle { get; set; }

        bool toggle = false;
        /// <summary>
        /// 选中状态
        /// </summary>
        [Description("选中状态"), Category("切换"), DefaultValue(false)]
        public bool Toggle
        {
            get => toggle;
            set
            {
                if (value == toggle) return;
                toggle = value;
                if (Config.HasAnimation(nameof(Button), Name))
                {
                    if (IconToggleAnimation > 0 && HasIcon && HasToggleIcon)
                    {
                        ThreadIconHover?.Dispose();
                        ThreadIconHover = null;
                        AnimationIconHover = false;

                        ThreadIconToggle?.Dispose();
                        var oldval = ThreadIconToggle?.Tag;
                        AnimationIconToggle = true;
                        ThreadIconToggle = new AnimationTask(new AnimationFixed2Config((i, val) =>
                        {
                            AnimationIconToggleValue = val;
                            Invalidate();
                        }, 10, Animation.TotalFrames(10, IconToggleAnimation), oldval, value).SetEnd(() => AnimationIconToggle = false));
                    }
                    else Invalidate();
                }
                else Invalidate();
                OnToggleChanged(value);
                OnPropertyChanged(nameof(Toggle));
            }
        }

        string? toggleText;
        /// <summary>
        /// 切换文本
        /// </summary>
        [Editor(typeof(System.ComponentModel.Design.MultilineStringEditor), typeof(UITypeEditor))]
        [Description("切换文本"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? ToggleText
        {
            get => this.GetLangI(LocalizationToggleText, toggleText);
            set
            {
                if (toggleText == value) return;
                toggleText = value;
                if (toggle && BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(ToggleText));
            }
        }

        [Description("切换文本"), Category("国际化"), DefaultValue(null)]
        public string? LocalizationToggleText { get; set; }

        Image? iconToggle;
        /// <summary>
        /// 切换图标
        /// </summary>
        [Description("切换图标"), Category("切换"), DefaultValue(null)]
        public Image? ToggleIcon
        {
            get => iconToggle;
            set
            {
                if (iconToggle == value) return;
                iconToggle = value;
                if (toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleIcon));
            }
        }

        string? iconSvgToggle;
        /// <summary>
        /// 切换图标SVG
        /// </summary>
        [Description("切换图标SVG"), Category("切换"), DefaultValue(null)]
        public string? ToggleIconSvg
        {
            get => iconSvgToggle;
            set
            {
                if (iconSvgToggle == value) return;
                iconSvgToggle = value;
                if (toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleIconSvg));
            }
        }

        /// <summary>
        /// 是否包含切换图标
        /// </summary>
        public bool HasToggleIcon => iconSvgToggle != null || iconToggle != null;

        /// <summary>
        /// 切换悬停图标
        /// </summary>
        [Description("切换悬停图标"), Category("切换"), DefaultValue(null)]
        public Image? ToggleIconHover { get; set; }

        /// <summary>
        /// 切换悬停图标SVG
        /// </summary>
        [Description("切换悬停图标SVG"), Category("切换"), DefaultValue(null)]
        public string? ToggleIconHoverSvg { get; set; }

        /// <summary>
        /// 图标切换动画时长
        /// </summary>
        [Description("图标切换动画时长"), Category("切换"), DefaultValue(200)]
        public int IconToggleAnimation { get; set; } = 200;

        /// <summary>
        /// 文字颜色
        /// </summary>
        [Description("切换文字颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleFore
        {
            get => ToggleColorToken.ForeColor;
            set
            {
                if (ToggleColorToken.ForeColor == value) return;
                ToggleColorToken.ForeColor = value;
                if (toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleFore));
            }
        }

        /// <summary>
        /// 切换悬停文字颜色
        /// </summary>
        [Description("切换悬停文字颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleForeHover
        {
            get => ToggleColorToken.ForeHover;
            set
            {
                if (ToggleColorToken.ForeHover == value) return;
                ToggleColorToken.ForeHover = value;
                if (toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleForeHover));
            }
        }

        /// <summary>
        /// 切换激活文字颜色
        /// </summary>
        [Description("切换激活文字颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleForeActive
        {
            get => ToggleColorToken.ForeActive;
            set
            {
                if (ToggleColorToken.ForeActive == value) return;
                ToggleColorToken.ForeActive = value;
                if (toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleForeActive));
            }
        }

        TTypeMini? typeToggle;
        /// <summary>
        /// 切换类型
        /// </summary>
        [Description("切换类型"), Category("切换"), DefaultValue(null)]
        public TTypeMini? ToggleType
        {
            get => typeToggle;
            set
            {
                if (typeToggle == value) return;
                typeToggle = value;
                if (toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleType));
            }
        }

        #region 背景

        /// <summary>
        /// 切换背景颜色
        /// </summary>
        [Description("切换背景颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleBackColor
        {
            get => ToggleColorToken.BackColor;
            set
            {
                if (ToggleColorToken.BackColor == value) return;
                ToggleColorToken.BackColor = value;
                if (toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleBackColor));
            }
        }

        /// <summary>
        /// 切换背景颜色
        /// </summary>
        [Browsable(false)]
        [Description("切换背景颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleBack => ToggleBackColor;

        string? backExtendToggle;
        /// <summary>
        /// 切换背景渐变色
        /// </summary>
        [Description("切换背景渐变色"), Category("切换"), DefaultValue(null)]
        public string? ToggleBackExtend
        {
            get => backExtendToggle;
            set
            {
                if (backExtendToggle == value) return;
                backExtendToggle = value;
                if (Toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleBackExtend));
            }
        }

        /// <summary>
        /// 切换悬停背景颜色
        /// </summary>
        [Description("切换悬停背景颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleBackHover
        {
            get => ToggleColorToken.BackHover;
            set
            {
                if (ToggleColorToken.BackHover == value) return;
                ToggleColorToken.BackHover = value;
                if (Toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleBackHover));
            }
        }

        /// <summary>
        /// 切换激活背景颜色
        /// </summary>
        [Description("切换激活背景颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleBackActive
        {
            get => ToggleColorToken.BackActive;
            set
            {
                if (ToggleColorToken.BackActive == value) return;
                ToggleColorToken.BackActive = value;
                if (Toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleBackActive));
            }
        }

        #endregion

        #region 边框

        /// <summary>
        /// 切换边框颜色
        /// </summary>
        [Description("切换边框颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleBorderColor
        {
            get => ToggleColorToken.BorderColor;
            set
            {
                if (ToggleColorToken.BorderColor == value) return;
                ToggleColorToken.BorderColor = value;
                if (Toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleBorderColor));
            }
        }

        /// <summary>
        /// 切换悬停边框颜色
        /// </summary>
        [Description("切换悬停边框颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleBorderHover
        {
            get => ToggleColorToken.BorderHover;
            set
            {
                if (ToggleColorToken.BorderHover == value) return;
                ToggleColorToken.BorderHover = value;
                if (Toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleBorderHover));
            }
        }

        /// <summary>
        /// 切换激活边框颜色
        /// </summary>
        [Description("切换激活边框颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleBorderActive
        {
            get => ToggleColorToken.BorderActive;
            set
            {
                if (ToggleColorToken.BorderActive == value) return;
                ToggleColorToken.BorderActive = value;
                if (Toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleBorderActive));
            }
        }

        #endregion

        #region 默认样式

        /// <summary>
        /// 切换Default模式背景颜色
        /// </summary>
        [Description("切换Default模式背景颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleDefaultBack
        {
            get => ToggleColorToken.DefaultBack;
            set
            {
                if (ToggleColorToken.DefaultBack == value) return;
                ToggleColorToken.DefaultBack = value;
                if (Toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleDefaultBack));
            }
        }

        /// <summary>
        /// 切换Default模式边框颜色
        /// </summary>
        [Description("切换Default模式边框颜色"), Category("切换"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? ToggleDefaultBorderColor
        {
            get => ToggleColorToken.DefaultBorderColor;
            set
            {
                if (ToggleColorToken.DefaultBorderColor == value) return;
                ToggleColorToken.DefaultBorderColor = value;
                if (Toggle) Invalidate();
                OnPropertyChanged(nameof(ToggleDefaultBorderColor));
            }
        }

        #endregion

        #endregion

        #region 加载动画

        bool loading = false;
        float AnimationLoadingValue = 0f;
        /// <summary>
        /// 加载状态
        /// </summary>
        [Description("加载状态"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool Loading
        {
            get => loading;
            set
            {
                if (loading == value) return;
                loading = value;
                SetCursor(_mouseHover && Enabled && !value);
                BeforeAutoSize();
                ThreadLoading?.Dispose();
                if (loading)
                {
                    AnimationClickValue = 0;
                    ThreadLoading = new AnimationTask(new AnimationLinearFixedConfig(this, i =>
                    {
                        AnimationLoadingValue = i;
                        Invalidate();
                        return loading;
                    }, 10, Animation.TotalFrames(10, LoadingSpeedTime)).SetEnd(Invalidate).SetPriority());
                }
                else Invalidate();
                OnPropertyChanged(nameof(Loading));
            }
        }

        /// <summary>
        /// 加载速度(毫秒)
        /// </summary>
        [Description("加载速度(毫秒)"), Category("加载"), DefaultValue(1000)]
        public int LoadingSpeedTime { get; set; } = 1000;

        /// <summary>
        /// 加载图标
        /// </summary>
        [Description("加载图标"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public Image? LoadingIcon { get; set; }

        /// <summary>
        /// 加载图标SVG
        /// </summary>
        [Description("加载图标SVG"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(null)]
        public string? LoadingSvg { get; set; }

        /// <summary>
        /// 加载响应点击
        /// </summary>
        [Description("加载响应点击"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool LoadingRespondClick { get; set; }

        /// <summary>
        /// 加载进度
        /// </summary>
        [Description("加载进度"), Category("加载"), DefaultValue(0.3F)]
        public float LoadingValue { get; set; } = 0.3F;

        #region 水波进度

        /// <summary>
        /// 水波进度
        /// </summary>
        [Description("水波进度"), Category("加载"), DefaultValue(0F)]
        public float LoadingWaveValue { get; set; }

        /// <summary>
        /// 水波颜色
        /// </summary>
        [Description("水波颜色"), Category("加载"), DefaultValue(null)]
        [Editor(typeof(Design.ColorEditor), typeof(UITypeEditor))]
        public Color? LoadingWaveColor { get; set; }

        /// <summary>
        /// 水波是否垂直
        /// </summary>
        [Description("水波是否垂直"), Category("加载"), DefaultValue(false)]
        public bool LoadingWaveVertical { get; set; }

        /// <summary>
        /// 水波大小
        /// </summary>
        [Description("水波大小"), Category("加载"), DefaultValue(2)]
        public int LoadingWaveSize { get; set; } = 2;

        /// <summary>
        /// 水波数量
        /// </summary>
        [Description("水波数量"), Category("加载"), DefaultValue(1)]
        public int LoadingWaveCount { get; set; } = 1;

        #endregion

        #endregion

        #region 组合

        TJoinMode joinMode = TJoinMode.None;
        /// <summary>
        /// 组合模式
        /// </summary>
        [Description("组合模式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TJoinMode.None)]
        public TJoinMode JoinMode
        {
            get => joinMode;
            set
            {
                if (joinMode == value) return;
                joinMode = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(JoinMode));
            }
        }

        bool joinLeft = false;
        /// <summary>
        /// 连接左边
        /// </summary>
        [Obsolete("use JoinMode"), Browsable(false), Description("连接左边"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool JoinLeft
        {
            get => joinLeft;
            set
            {
                if (joinLeft == value) return;
                joinLeft = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(JoinLeft));
            }
        }

        bool joinRight = false;
        /// <summary>
        /// 连接右边
        /// </summary>
        [Obsolete("use JoinMode"), Browsable(false), Description("连接右边"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public bool JoinRight
        {
            get => joinRight;
            set
            {
                if (joinRight == value) return;
                joinRight = value;
                if (BeforeAutoSize()) Invalidate();
                OnPropertyChanged(nameof(JoinRight));
            }
        }

        #endregion

        AnimationTask? ThreadHover;
        AnimationTask? ThreadIconHover;
        AnimationTask? ThreadIconToggle;
        AnimationTask? ThreadClick;
        AnimationTask? ThreadLoading;

        #region 点击动画

        bool AnimationClick = false;
        float AnimationClickValue = 0;

        public virtual void ClickAnimation()
        {
            if (waveSize > 0 && Config.HasAnimation(nameof(Button), Name))
            {
                ThreadClick?.Dispose();
                AnimationClickValue = 0;
                AnimationClick = true;
                ThreadClick = new AnimationTask(new AnimationLoopConfig(this, () =>
                {
                    if (AnimationClickValue > 0.6) AnimationClickValue = AnimationClickValue.Calculate(0.04F);
                    else AnimationClickValue += AnimationClickValue = AnimationClickValue.Calculate(0.1F);
                    if (AnimationClickValue > 1) { AnimationClickValue = 0F; return false; }
                    Invalidate();
                    return true;
                }, 50).SetEnd(() =>
                {
                    AnimationClick = false;
                    Invalidate();
                }));
            }
        }

        #endregion

        #region 悬停动画

        bool _mouseDown = false;
        [Description("激活状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ExtraMouseDown
        {
            get => _mouseDown;
            set
            {
                if (_mouseDown == value) return;
                _mouseDown = value;
                Invalidate();
            }
        }

        float AnimationHoverValue = 0F;
        bool AnimationHover = false;
        bool AnimationIconHover = false;
        float AnimationIconHoverValue = 0F;
        bool _mouseHover = false;
        [Description("悬停状态"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool ExtraMouseHover
        {
            get => _mouseHover;
            set
            {
                if (_mouseHover == value) return;
                _mouseHover = value;
                bool enabled = Enabled;
                SetCursor(value && enabled && !loading);
                if (enabled)
                {
                    int alpha = GetColorType.A;
                    if (Config.HasAnimation(nameof(Button), Name))
                    {
                        bool hasIcon = IconHoverAnimation > 0 && ((toggle && HasToggleIcon && (ToggleIconHoverSvg != null || ToggleIconHover != null)) || (HasIcon && (IconHoverSvg != null || IconHover != null)));
                        if (alpha > 0)
                        {
                            if (hasIcon && IconHoverAnimation == HoverAnimation) StartHoverAndIconAnimation(value);
                            else
                            {
                                StartHoverAnimation(value);
                                if (hasIcon) StartIconHoverAnimation(value);
                            }
                        }
                        else
                        {
                            AnimationHoverValue = 0F;
                            if (hasIcon) StartIconHoverAnimation(value);
                        }
                    }
                    else AnimationHoverValue = alpha > 0 ? 1F : 0F;
                    Invalidate();
                }
            }
        }

        void StartHoverAnimation(bool value)
        {
            ThreadHover?.Dispose();
            var oldval = ThreadHover?.Tag;
            AnimationHover = true;
            ThreadHover = new AnimationTask(new AnimationFixed2Config((i, val) =>
            {
                AnimationHoverValue = val;
                Invalidate();
            }, 10, Animation.TotalFrames(10, HoverAnimation), oldval, value).SetEnd(() => AnimationHover = false));
        }

        void StartIconHoverAnimation(bool value)
        {
            ThreadIconHover?.Dispose();
            var oldval = ThreadIconHover?.Tag;
            AnimationIconHover = true;
            ThreadIconHover = new AnimationTask(new AnimationFixed2Config((i, val) =>
            {
                AnimationIconHoverValue = val;
                Invalidate();
            }, 10, Animation.TotalFrames(10, IconHoverAnimation), oldval, value).SetEnd(() => AnimationIconHover = false));
        }

        void StartHoverAndIconAnimation(bool value)
        {
            ThreadHover?.Dispose();
            var oldval = ThreadHover?.Tag;
            ThreadIconHover?.Dispose();
            ThreadIconHover = null;
            AnimationHover = true;
            AnimationIconHover = true;
            ThreadHover = new AnimationTask(new AnimationFixed2Config((i, val) =>
            {
                AnimationHoverValue = val;
                AnimationIconHoverValue = val;
                Invalidate();
            }, 10, Animation.TotalFrames(10, HoverAnimation), oldval, value).SetEnd(() =>
            {
                AnimationHover = false;
                AnimationIconHover = false;
            }));
        }

        #endregion

        #region 闪烁动画

        Color? colorBlink;
        AnimationTask? ThreadAnimateBlink;
        /// <summary>
        /// 闪烁动画状态
        /// </summary>
        public bool AnimationBlinkState = false;

        /// <summary>
        /// 开始闪烁动画
        /// </summary>
        /// <param name="interval">动画间隔时长（毫秒）</param>
        /// <param name="colors">色彩值</param>
        public void AnimationBlink(int interval, params Color[] colors)
        {
            ThreadAnimateBlink?.Dispose();
            if (colors.Length > 1)
            {
                AnimationBlinkState = true;
                int index = 0, len = colors.Length;
                ThreadAnimateBlink = new AnimationTask(this, () =>
                {
                    colorBlink = colors[index];
                    index++;
                    if (index > len - 1) index = 0;
                    Invalidate();
                    return AnimationBlinkState;
                }, interval, Invalidate);
            }
        }

        /// <summary>
        /// 开始闪烁动画（颜色过度动画）
        /// </summary>
        /// <param name="interval">动画间隔时长（毫秒）</param>
        /// <param name="colors">色彩值</param>
        public void AnimationBlinkTransition(int interval, params Color[] colors) => AnimationBlinkTransition(interval, 10, AnimationType.Liner, colors);

        /// <summary>
        /// 开始闪烁动画（颜色过度动画）
        /// </summary>
        /// <param name="interval">动画间隔时长（毫秒）</param>
        /// <param name="transition_interval">过度动画间隔时长（毫秒）</param>
        /// <param name="animationType">过度动画类型</param>
        /// <param name="colors">色彩值</param>
        public void AnimationBlinkTransition(int interval, int transition_interval, AnimationType animationType, params Color[] colors)
        {
            ThreadAnimateBlink?.Dispose();
            if (colors.Length > 1 && interval > transition_interval)
            {
                AnimationBlinkState = true;
                int index = 0, len = colors.Length;
                Color tmp = colors[index];
                index++;
                if (index > len - 1) index = 0;
                var t = Animation.TotalFrames(transition_interval, interval);
                ThreadAnimateBlink = new AnimationTask(this, () =>
                {
                    Color start = tmp, end = colors[index];
                    index++;
                    if (index > len - 1) index = 0;
                    tmp = end;
                    new AnimationTask(i =>
                    {
                        var prog = Animation.Animate(i, t, 1F, animationType);
                        colorBlink = start.BlendColors(Helper.ToColorN(prog, end));
                        Invalidate();
                        return AnimationBlinkState;
                    }, transition_interval, t, () =>
                    {
                        colorBlink = end;
                        Invalidate();
                    }).Wait();
                    return AnimationBlinkState;
                });
            }
        }

        public void StopAnimationBlink()
        {
            AnimationBlinkState = false;
            ThreadAnimateBlink?.Dispose();
        }

        #endregion

        #endregion

        #region 渲染

        bool init = false;
        protected override void OnDraw(DrawEventArgs e)
        {
            init = true;
            var g = e.Canvas;
            Rectangle rect = e.Rect.PaddingRect(GetRealPadding()), rect_read = rect.ReadRect((waveSize + borderWidth / 2F) * Dpi, shape, joinMode, joinLeft, joinRight);
            if (rect_read.Width == 0 || rect_read.Height == 0) return;
            float _radius = (shape == TShape.Round || shape == TShape.Circle) ? rect_read.Height : radius * Dpi;
            if (backImage != null) g.Image(rect_read, backImage, backFit, _radius, shape);
            bool enabled = Enabled;
            var type = GetToken(out var token);
            string? text;
            if (Toggle) text = ToggleText ?? Text;
            else text = Text;
            using (var path = Helper.PathJoin(rect_read, _radius, shape, joinMode, joinLeft, joinRight))
            {
                if (enabled)
                {
                    var cs = token.GetColors(type, ColorScheme, Name, ghost, borderWidth, AnimationBlinkState ? colorBlink : null);

                    if (loading && LoadingValue > -1)
                    {
                        cs.Fore = Color.FromArgb(165, cs.Fore);
                        cs.Back = Color.FromArgb(165, cs.Back);
                        cs.Click = Color.FromArgb(165, cs.Click);
                    }

                    if (AnimationClick) PaintAnimationClick(g, rect, rect_read, path, cs.Click, _radius, AnimationClickValue);

                    if (!ghost)
                    {
                        if (waveSize > 0) PaintShadow(g, rect, rect_read, path, cs.Back.rgba(Config.Mode == TMode.Dark ? 0.15F : 0.1F), _radius);
                        using (var brush = (Toggle ? backExtendToggle : backExtend).BrushEx(rect_read, cs.Back))
                        {
                            g.Fill(brush, path);
                        }
                        if (ExtraMouseDown) g.Fill(cs.BackActive, path);
                        else if (AnimationHover) g.Fill(Helper.ToColorN(AnimationHoverValue, cs.BackHover), path);
                        else if (ExtraMouseHover) g.Fill(cs.BackHover, path);
                    }
                    PaintLoadingWave(g, path, rect_read, _radius);

                    if (borderWidth > 0)
                    {
                        float border = borderWidth * Dpi;
                        var style = type == TTypeMini.Dashed ? DashStyle.Dash : DashStyle.Solid;
                        if (ExtraMouseDown) g.DrawBorder(cs.BorderActive, border, style, path);
                        else if (AnimationHover) g.DrawBorder(cs.Border.BlendColors(Helper.ToColorN(AnimationHoverValue, cs.BorderHover)), border, style, path);
                        else if (ExtraMouseHover) g.DrawBorder(cs.BorderHover, border, style, path);
                        else
                        {
                            var brushbor = (Toggle ? backExtendToggle : backExtend).BrushEx(rect_read);
                            if (brushbor == null) g.DrawBorder(cs.Border, border, style, path);
                            else g.DrawBorder(brushbor, border, path);
                        }
                    }

                    #region 文本

                    if (ExtraMouseDown) PaintTextLoading(g, text, cs.ForeActive, rect_read, enabled, _radius);
                    else if (AnimationHover)
                    {
                        if (cs.Fore == cs.ForeHover) PaintTextLoading(g, text, cs.Fore, rect_read, enabled, _radius);
                        else PaintTextLoading(g, text, cs.Fore.BlendColors(Helper.ToColorN(AnimationHoverValue, cs.ForeHover)), rect_read, enabled, _radius);
                    }
                    else if (ExtraMouseHover) PaintTextLoading(g, text, cs.ForeHover, rect_read, enabled, _radius);
                    else PaintTextLoading(g, text, cs.Fore, rect_read, enabled, _radius);

                    #endregion
                }
                else
                {
                    if (!ghost) g.Fill(Colour.FillTertiary.GetSymbol(ColorScheme, "bgDisabled", nameof(Button), Name), path);
                    if (borderWidth > 0) g.DrawBorder(Colour.FillTertiary.Get(ColorScheme, nameof(Button), Name), borderWidth * Dpi, path);
                    PaintLoadingWave(g, path, rect_read, _radius);
                    PaintTextLoading(g, text, Colour.TextQuaternary.GetSymbol(ColorScheme, "foreDisabled", nameof(Button), Name), rect_read, enabled, _radius);
                }
            }
            base.OnDraw(e);
        }

        #region 渲染帮助

        /// <summary>
        /// 绘制阴影
        /// </summary>
        protected virtual void PaintShadow(Canvas g, Rectangle rect_t, Rectangle rect, GraphicsPath path, Color color, float radius)
        {
            float wave = waveSize * Dpi, wavez2 = wave / 2f;
            if (loading)
            {
                int width2 = rect.Width * 2;
                var progX = (int)(width2 * AnimationLoadingValue);
                if (waveShadow)
                {
                    int tmpWave = (int)(waveShadowSize.HasValue ? (waveShadowSize.Value * Dpi) : wave);
                    var rect_client = ClientRectangle;
                    using (var bmp = new Bitmap(rect_client.Width, rect_client.Height))
                    {
                        using (var g_tmp = Graphics.FromImage(bmp).HighLay())
                        {
                            using (var bg = WaveColorExtend.BrushEx(new Rectangle(rect.X - progX, rect.Y + rect.Height, width2, tmpWave), WaveColor ?? color))
                            {
                                g_tmp.Fill(bg, new Rectangle(rect.X, rect.Y + rect.Height, rect.Width, tmpWave));
                            }
                        }
                        Helper.BlurCSS(bmp, tmpWave);
                        g.Image(bmp, rect_client);
                    }
                }
                var rect_shadow = new RectangleF(rect.X, rect.Y, rect.Width, rect.Height + wavez2);
                using (var path_shadow = rect_shadow.RoundPath(radius))
                {
                    path_shadow.AddPath(path, false);
                    using (var bg = WaveColorExtend.BrushEx(new RectangleF(rect.X - progX, rect.Y, width2, rect_shadow.Height), WaveColor ?? color))
                    {
                        g.Fill(bg, path_shadow);
                    }
                }
            }
            else
            {
                if (waveShadow)
                {
                    int tmpWave = (int)(waveShadowSize.HasValue ? (waveShadowSize.Value * Dpi) : wave);
                    var rect_client = ClientRectangle;
                    using (var bmp = new Bitmap(rect_client.Width, rect_client.Height))
                    {
                        using (var g_tmp = Graphics.FromImage(bmp).HighLay())
                        {
                            var rect_tmp = new Rectangle(rect.X, rect.Y + rect.Height, rect.Width, tmpWave);
                            using (var bg = WaveColorExtend.BrushEx(rect_tmp, WaveColor ?? color))
                            {
                                g_tmp.Fill(bg, rect_tmp);
                            }
                        }
                        Helper.BlurCSS(bmp, tmpWave);
                        g.Image(bmp, rect_client);
                    }
                }
                var rect_shadow = new RectangleF(rect.X, rect.Y, rect.Width, rect.Height + wavez2);
                using (var path_shadow = rect_shadow.RoundPath(radius))
                {
                    path_shadow.AddPath(path, false);
                    using (var bg = WaveColorExtend.BrushEx(rect_shadow, WaveColor ?? color))
                    {
                        g.Fill(bg, path_shadow);
                    }
                }
            }
        }

        /// <summary>
        /// 绘制阴影动画
        /// </summary>
        protected virtual void PaintAnimationClick(Canvas g, Rectangle rect, Rectangle rect_read, GraphicsPath path, Color color, float radius, float animationValue)
        {
            float maxw = rect_read.Width + ((rect.Width - rect_read.Width) * animationValue), maxh = rect_read.Height + ((rect.Height - rect_read.Height) * animationValue);
            if (shape == TShape.Circle)
            {
                if (maxw > maxh) maxw = maxh;
                else maxh = maxw;
            }
            float alpha = 100 * (1F - animationValue);
            using (var path_click = new RectangleF(rect.X + (rect.Width - maxw) / 2F, rect.Y + (rect.Height - maxh) / 2F, maxw, maxh).RoundPath(radius, shape))
            {
                path_click.AddPath(path, false);
                g.Fill(Helper.ToColor(alpha, color), path_click);
            }
        }

        protected virtual void PaintLoadingWave(Canvas g, GraphicsPath path, Rectangle rect, float radius)
        {
            if (loading && LoadingWaveValue > 0) g.PaintLoadingWave(path, rect, radius, LoadingWaveColor ?? Colour.Fill.Get(ColorScheme, nameof(Button), Name), Dpi, LoadingWaveValue, AnimationLoadingValue, LoadingWaveCount, LoadingWaveSize, LoadingWaveVertical);
        }
        Size MeasureText(Canvas g, string? text, Rectangle rect, out int txt_height, out bool multiLine)
        {
            var font_height = g.MeasureText(Config.NullText, Font);
            txt_height = font_height.Height;
            multiLine = false;
            if (text == null) return font_height;
            else
            {
                var font_size = g.MeasureText(text, Font);
                if (font_size.Width > rect.Width && (textMultiLine || text.Contains("\n")))
                {
                    multiLine = true;
                    return g.MeasureText(text, Font, rect.Width);
                }
                else return font_size;
            }
        }
        Size MeasureText(Canvas g, string? text, out int txt_height)
        {
            var font_height = g.MeasureText(Config.NullText, Font);
            txt_height = font_height.Height;
            if (text == null) return font_height;
            else return g.MeasureText(text, Font);
        }
        void PaintTextLoading(Canvas g, string? text, Color color, Rectangle rect_read, bool enabled, float radius)
        {
            if (enabled && (hasFocus && Config.FocusBorderEnabled) && waveSize > 0)
            {
                float wave = (waveSize * Dpi / 2), wave2 = wave * 2, r = radius + wave;
                var rect_focus = new RectangleF(rect_read.X - wave, rect_read.Y - wave, rect_read.Width + wave2, rect_read.Height + wave2);
                using (var path_focus = Helper.PathJoin(rect_focus, r, shape, joinMode, joinLeft, joinRight))
                {
                    g.DrawBorder(Colour.PrimaryBorder.Get(ColorScheme, nameof(Button), Name), wave, path_focus);
                }
            }
            bool has_loading = loading && LoadingValue > -1;
            var font_size = MeasureText(g, text, rect_read, out int txt_height, out bool textLine);
            if (virtualWidth.HasValue) font_size.Width = virtualWidth.Value;
            if (text == null || displayStyle == TButtonDisplayStyle.Image)
            {
                //没有文字
                var rect = GetIconRectCenter(font_size, rect_read);
                if (has_loading) PaintLoading(g, rect, color, rect_read.Height, 0.06F);
                else
                {
                    if (PaintIcon(g, color, rect, false, enabled) && showArrow)
                    {
                        int size = (int)(txt_height * IconRatio);
                        var rect_arrow = new Rectangle(rect_read.X + (rect_read.Width - size) / 2, rect_read.Y + (rect_read.Height - size) / 2, size, size);
                        PaintTextArrow(g, rect_arrow, color);
                    }
                }
            }
            else
            {
                if (textMultiLine && font_size.Width > rect_read.Width) font_size.Width = rect_read.Width;
                Rectangle rect_text;
                if (displayStyle == TButtonDisplayStyle.Default)
                {
                    bool has_left = has_loading || HasIcon, has_right = showArrow;
                    if (has_left || has_right)
                    {
                        if (has_left && has_right)
                        {
                            rect_text = RectAlignLR(g, txt_height, textLine, Font, iconPosition, iconratio, icongap, font_size, rect_read, out var rect_l, out var rect_r);

                            if (has_loading) PaintLoading(g, rect_l, color, rect_l.Height, .14F);
                            else PaintIcon(g, color, rect_l, true, enabled);

                            PaintTextArrow(g, rect_r, color);
                        }
                        else if (has_left)
                        {
                            rect_text = RectAlignL(g, txt_height, textLine, textCenterHasIcon, Font, iconPosition, iconratio, icongap, font_size, rect_read, out var rect_l);
                            if (has_loading) PaintLoading(g, rect_l, color, rect_l.Height, .14F);
                            else PaintIcon(g, color, rect_l, true, enabled);
                        }
                        else
                        {
                            rect_text = RectAlignR(g, txt_height, textLine, Font, iconPosition, iconratio, icongap, font_size, rect_read, out var rect_r);

                            PaintTextArrow(g, rect_r, color);
                        }
                    }
                    else
                    {
                        int sps = (int)(txt_height * .4F), sps2 = sps * 2;
                        rect_text = new Rectangle(rect_read.X + sps, rect_read.Y + sps, rect_read.Width - sps2, rect_read.Height - sps2);
                        PaintTextAlign(rect_read, ref rect_text);
                    }
                }
                else
                {
                    if (has_loading)
                    {
                        rect_text = RectAlignL(g, txt_height, textLine, textCenterHasIcon, Font, iconPosition, iconratio, icongap, font_size, rect_read, out var rect_l);
                        PaintLoading(g, rect_l, color, rect_l.Height, .14F);
                    }
                    else
                    {
                        int sps = (int)(txt_height * .4F), sps2 = sps * 2;
                        rect_text = new Rectangle(rect_read.X + sps, rect_read.Y + sps, rect_read.Width - sps2, rect_read.Height - sps2);
                        PaintTextAlign(rect_read, ref rect_text);
                    }
                }
                g.DrawText(text, Font, color, rect_text, sf);
            }
        }
        void PaintLoading(Canvas g, Rectangle rect, Color color, int size, float ratio) => g.PaintLoading(LoadingIcon, LoadingSvg, rect, AnimationLoadingValue, LoadingValue, color, size, ratio);

        void PaintTextArrow(Canvas g, Rectangle rect, Color color)
        {
            using (var pen = new Pen(color, 2F * Dpi))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                if (isLink) g.DrawLines(pen, rect.TriangleLinesVertical(ArrowProg));
                else g.DrawLines(pen, rect.TriangleLinesHorizontal(ArrowProg));
            }
        }

        internal static Rectangle RectAlignL(Canvas g, int font_Height, bool multiLine, bool textCenter, Font font, TAlignMini iconPosition, float iconratio, float icongap, Size font_size, Rectangle rect_read, out Rectangle rect_l)
        {
            int icon_size = (int)(font_Height * iconratio), sp = (int)(font_Height * icongap);
            if (multiLine && (iconPosition == TAlignMini.Left || iconPosition == TAlignMini.Right))
            {
                int rw = icon_size + sp;
                if (font_size.Width + rw > rect_read.Width) font_size.Width = rect_read.Width - rw;
            }
            Rectangle rect_text;
            if (textCenter)
            {
                switch (iconPosition)
                {
                    case TAlignMini.Top:
                        int t_x = rect_read.Y + ((rect_read.Height - font_size.Height) / 2);
                        rect_text = new Rectangle(rect_read.X, t_x, rect_read.Width, font_size.Height);
                        rect_l = new Rectangle(rect_read.X + (rect_read.Width - icon_size) / 2, t_x - icon_size - sp, icon_size, icon_size);
                        break;
                    case TAlignMini.Bottom:
                        int b_x = rect_read.Y + ((rect_read.Height - font_size.Height) / 2);
                        rect_text = new Rectangle(rect_read.X, b_x, rect_read.Width, font_size.Height);
                        rect_l = new Rectangle(rect_read.X + (rect_read.Width - icon_size) / 2, b_x + font_size.Height + sp, icon_size, icon_size);
                        break;
                    case TAlignMini.Right:
                        int r_x = rect_read.X + ((rect_read.Width - font_size.Width) / 2);
                        rect_text = new Rectangle(r_x, rect_read.Y, font_size.Width, rect_read.Height);
                        rect_l = new Rectangle(r_x + font_size.Width + sp, rect_read.Y + (rect_read.Height - icon_size) / 2, icon_size, icon_size);
                        break;
                    case TAlignMini.Left:
                    default:
                        int l_x = rect_read.X + ((rect_read.Width - font_size.Width) / 2);
                        rect_text = new Rectangle(l_x, rect_read.Y, font_size.Width, rect_read.Height);
                        rect_l = new Rectangle(l_x - icon_size - sp, rect_read.Y + (rect_read.Height - icon_size) / 2, icon_size, icon_size);
                        break;
                }
            }
            else
            {
                switch (iconPosition)
                {
                    case TAlignMini.Top:
                        int t_x = rect_read.Y + ((rect_read.Height - (font_size.Height + icon_size + sp)) / 2);
                        rect_text = new Rectangle(rect_read.X, t_x + icon_size + sp, rect_read.Width, font_size.Height);
                        rect_l = new Rectangle(rect_read.X + (rect_read.Width - icon_size) / 2, t_x, icon_size, icon_size);
                        break;
                    case TAlignMini.Bottom:
                        int b_x = rect_read.Y + ((rect_read.Height - (font_size.Height + icon_size + sp)) / 2);
                        rect_text = new Rectangle(rect_read.X, b_x, rect_read.Width, font_size.Height);
                        rect_l = new Rectangle(rect_read.X + (rect_read.Width - icon_size) / 2, b_x + font_size.Height + sp, icon_size, icon_size);
                        break;
                    case TAlignMini.Right:
                        int r_x = rect_read.X + ((rect_read.Width - (font_size.Width + icon_size + sp)) / 2);
                        rect_text = new Rectangle(r_x, rect_read.Y, font_size.Width, rect_read.Height);
                        rect_l = new Rectangle(r_x + font_size.Width + sp, rect_read.Y + (rect_read.Height - icon_size) / 2, icon_size, icon_size);
                        break;
                    case TAlignMini.Left:
                    default:
                        int l_x = rect_read.X + ((rect_read.Width - (font_size.Width + icon_size + sp)) / 2);
                        rect_text = new Rectangle(l_x + icon_size + sp, rect_read.Y, font_size.Width, rect_read.Height);
                        rect_l = new Rectangle(l_x, rect_read.Y + (rect_read.Height - icon_size) / 2, icon_size, icon_size);
                        break;
                }
            }
            return rect_text;
        }
        internal static Rectangle RectAlignLR(Canvas g, int font_Height, bool multiLine, Font font, TAlignMini iconPosition, float iconratio, float icongap, Size font_size, Rectangle rect_read, out Rectangle rect_l, out Rectangle rect_r)
        {
            int icon_size = (int)(font_Height * iconratio), sp = (int)(font_Height * icongap), sps = (int)(font_Height * .4F);
            if (multiLine && (iconPosition == TAlignMini.Left || iconPosition == TAlignMini.Right))
            {
                int rw = (icon_size + sp) * 2;
                if (font_size.Width + rw > rect_read.Width) font_size.Width = rect_read.Width - rw;
            }
            Rectangle rect_text;
            switch (iconPosition)
            {
                case TAlignMini.Top:
                    int t_x = rect_read.Y + ((rect_read.Height - (font_size.Height + icon_size + sp)) / 2);
                    rect_text = new Rectangle(rect_read.X, t_x + icon_size + sp, rect_read.Width, font_size.Height);
                    rect_l = new Rectangle(rect_read.X + (rect_read.Width - icon_size) / 2, t_x, icon_size, icon_size);
                    rect_r = new Rectangle(rect_read.Right - icon_size - sps, rect_text.Y + (rect_text.Height - icon_size) / 2, icon_size, icon_size);
                    break;
                case TAlignMini.Bottom:
                    int b_x = rect_read.Y + ((rect_read.Height - (font_size.Height + icon_size + sp)) / 2);
                    rect_text = new Rectangle(rect_read.X, b_x, rect_read.Width, font_size.Height);
                    rect_l = new Rectangle(rect_read.X + (rect_read.Width - icon_size) / 2, b_x + font_size.Height + sp, icon_size, icon_size);
                    rect_r = new Rectangle(rect_read.Right - icon_size - sps, rect_text.Y + (rect_text.Height - icon_size) / 2, icon_size, icon_size);
                    break;
                case TAlignMini.Right:
                    int r_x = rect_read.X + ((rect_read.Width - (font_size.Width + icon_size + sp + sps)) / 2), r_y = rect_read.Y + (rect_read.Height - icon_size) / 2;
                    rect_text = new Rectangle(r_x, rect_read.Y, font_size.Width, rect_read.Height);
                    rect_l = new Rectangle(r_x + font_size.Width + sp, r_y, icon_size, icon_size);
                    rect_r = new Rectangle(rect_read.X + sps, r_y, icon_size, icon_size);
                    break;
                case TAlignMini.Left:
                default:
                    int l_x = rect_read.X + ((rect_read.Width - (font_size.Width + icon_size + sp + sps)) / 2), l_y = rect_read.Y + (rect_read.Height - icon_size) / 2;
                    rect_text = new Rectangle(l_x + icon_size + sp, rect_read.Y, font_size.Width, rect_read.Height);
                    rect_l = new Rectangle(l_x, l_y, icon_size, icon_size);
                    rect_r = new Rectangle(rect_read.Right - icon_size - sps, l_y, icon_size, icon_size);
                    break;
            }
            return rect_text;
        }
        internal static Rectangle RectAlignR(Canvas g, int font_Height, bool multiLine, Font font, TAlignMini iconPosition, float iconratio, float icongap, Size font_size, Rectangle rect_read, out Rectangle rect_r)
        {
            int icon_size = (int)(font_Height * iconratio), sp = (int)(font_Height * icongap), sps = (int)(font_Height * .4F), rsps = icon_size + sp;
            if (multiLine && (iconPosition == TAlignMini.Left || iconPosition == TAlignMini.Right))
            {
                int rw = icon_size + sp;
                if (font_size.Width + rw > rect_read.Width) font_size.Width = rect_read.Width - rw;
            }
            Rectangle rect_text;
            switch (iconPosition)
            {
                case TAlignMini.Bottom:
                case TAlignMini.Right:
                    rect_text = new Rectangle(rect_read.X + rsps, rect_read.Y, rect_read.Width - rsps, rect_read.Height);
                    rect_r = new Rectangle(rect_read.X + sps, rect_read.Y + (rect_read.Height - icon_size) / 2, icon_size, icon_size);
                    break;
                case TAlignMini.Top:
                case TAlignMini.Left:
                default:
                    rect_text = new Rectangle(rect_read.X, rect_read.Y, rect_read.Width - rsps, rect_read.Height);
                    rect_r = new Rectangle(rect_read.Right - icon_size - sps, rect_read.Y + (rect_read.Height - icon_size) / 2, icon_size, icon_size);
                    break;
            }
            return rect_text;
        }

        void PaintTextAlign(Rectangle rect_read, ref Rectangle rect_text)
        {
            switch (textAlign)
            {
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.MiddleRight:
                    rect_text.Y = rect_read.Y;
                    rect_text.Height = rect_read.Height;
                    break;
                case ContentAlignment.TopLeft:
                case ContentAlignment.TopRight:
                case ContentAlignment.TopCenter:
                    rect_text.Height = rect_read.Height - rect_text.Y;
                    break;
            }
        }

        #region 渲染图标

        /// <summary>
        /// 居中的图标绘制区域
        /// </summary>
        /// <param name="font_size">字体大小</param>
        /// <param name="rect_read">客户区域</param>
        Rectangle GetIconRectCenter(Size font_size, Rectangle rect_read)
        {
            if (IconSize.Width > 0 && IconSize.Height > 0)
            {
                int w = (int)(IconSize.Width * Dpi), h = (int)(IconSize.Height * Dpi);
                return new Rectangle(rect_read.X + (rect_read.Width - w) / 2, rect_read.Y + (rect_read.Height - h) / 2, w, h);
            }
            else
            {
                int w = (int)(font_size.Height * IconRatio * 1.125F);
                return new Rectangle(rect_read.X + (rect_read.Width - w) / 2, rect_read.Y + (rect_read.Height - w) / 2, w, w);
            }
        }


        /// <summary>
        /// 渲染图标
        /// </summary>
        /// <param name="g">GDI</param>
        /// <param name="color">颜色</param>
        /// <param name="rect_o">区域</param>
        /// <param name="hastxt">包含文本</param>
        /// <param name="enabled">使能</param>
        bool PaintIcon(Canvas g, Color? color, Rectangle rect_o, bool hastxt, bool enabled)
        {
            var rect = hastxt ? GetIconRect(rect_o) : rect_o;
            if (AnimationIconHover)
            {
                PaintCoreIcon(g, rect, color, 1F - AnimationIconHoverValue);
                PaintCoreIconHover(g, rect, color, AnimationIconHoverValue);
                return false;
            }
            else if (AnimationIconToggle)
            {
                float d = 1F - AnimationIconToggleValue;
                if (ExtraMouseHover)
                {
                    if (!PaintCoreIcon(g, IconHover, IconHoverSvg, rect, color, d)) PaintCoreIcon(g, icon, iconSvg, rect, color, d);
                    if (!PaintCoreIcon(g, ToggleIconHover, ToggleIconHoverSvg, rect, color, AnimationIconToggleValue)) PaintCoreIcon(g, ToggleIcon, ToggleIconSvg, rect, color, AnimationIconToggleValue);
                }
                else
                {
                    PaintCoreIcon(g, icon, iconSvg, rect, color, d);
                    PaintCoreIcon(g, iconToggle, iconSvgToggle, rect, color, AnimationIconToggleValue);
                }
                return false;
            }
            else
            {
                if (enabled)
                {
                    if (ExtraMouseHover)
                    {
                        if (PaintCoreIconHover(g, rect, color)) return false;
                    }
                    if (PaintCoreIcon(g, rect, color)) return false;
                }
                else
                {
                    if (ExtraMouseHover)
                    {
                        if (PaintCoreIconHover(g, rect, color, .3F)) return false;
                    }
                    if (PaintCoreIcon(g, rect, color, .3F)) return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 图标绘制区域
        /// </summary>
        /// <param name="rectl">图标区域</param>
        Rectangle GetIconRect(Rectangle rectl)
        {
            if (IconSize.Width > 0 && IconSize.Height > 0)
            {
                int w = (int)(IconSize.Width * Dpi), h = (int)(IconSize.Height * Dpi);
                return new Rectangle(rectl.X + (rectl.Width - w) / 2, rectl.Y + (rectl.Height - h) / 2, w, h);
            }
            else return rectl;
        }

        bool PaintCoreIcon(Canvas g, Rectangle rect, Color? color, float opacity = 1F) => Toggle ? PaintCoreIcon(g, iconToggle, iconSvgToggle, rect, color, opacity) : PaintCoreIcon(g, icon, iconSvg, rect, color, opacity);
        bool PaintCoreIconHover(Canvas g, Rectangle rect, Color? color, float opacity = 1F) => Toggle ? PaintCoreIcon(g, ToggleIconHover, ToggleIconHoverSvg, rect, color, opacity) : PaintCoreIcon(g, IconHover, IconHoverSvg, rect, color, opacity);

        bool PaintCoreIcon(Canvas g, Image? icon, string? iconSvg, Rectangle rect, Color? color, float opacity = 1F)
        {
            int count = 0;
            if (icon != null)
            {
                g.Image(icon, rect, opacity);
                count++;
            }
            if (iconSvg != null)
            {
                if (g.Svg(iconSvg, rect, opacity, color)) count++;
            }
            return count > 0;
        }

        #endregion

        #endregion

        #region 帮助

        ButtonColor ColorToken = new ButtonColor(), ToggleColorToken = new ButtonColor();

        TTypeMini GetToken(out ButtonColor token)
        {
            if (toggle)
            {
                token = ToggleColorToken;
                return typeToggle ?? type;
            }
            token = ColorToken;
            return type;
        }

        Color GetColorType
        {
            get
            {
                var t = GetToken(out var token);
                return token.GetColorType(t, ColorScheme, Name, ghost, borderWidth, colorBlink);
            }
        }

        public override Rectangle ReadRectangle => ClientRectangle.PaddingRect(GetRealPadding()).ReadRect((waveSize + borderWidth / 2F) * Dpi, shape, joinMode, joinLeft, joinRight);

        Padding GetRealPadding()
        {
            if (waveShadow && wavePadding)
            {
                int wave = (int)(waveShadowSize.HasValue ? (waveShadowSize.Value * Dpi) : waveSize * Dpi);
                int spread = Helper.BlurCSSRadius(wave);
                if (spread <= 0) return Padding;
                var pad = Padding;
                return new Padding(pad.Left + spread, pad.Top, pad.Right + spread, pad.Bottom + spread);
            }
            return Padding;
        }

        public override GraphicsPath RenderRegion => Helper.PathJoin(ReadRectangle, radius, Dpi, shape, joinMode, joinLeft, joinRight);

        #endregion

        #endregion

        #region 鼠标

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (RespondRealAreas)
            {
                var rect_read = ReadRectangle;
                using (var path = Helper.PathJoin(rect_read, radius, Dpi, shape, joinMode, joinLeft, joinRight))
                {
                    ExtraMouseHover = path.IsVisible(e.X, e.Y);
                }
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (RespondRealAreas) return;
            ExtraMouseHover = true;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            ExtraMouseHover = false;
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            ExtraMouseHover = false;
        }

        int clicks = 1;
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (CanClick(e.X, e.Y))
            {
                clicks = e.Clicks;
                init = false;
                Focus();
                ExtraMouseDown = true;
                base.OnMouseDown(e);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            Helper.GenerateMouseEventArgs(ref e, clicks);
            base.OnMouseUp(e);
            if (ExtraMouseDown)
            {
                ExtraMouseDown = false;
                if (CanClick(e.X, e.Y))
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        ClickAnimation();
                        OnClick(e);
                    }
                    OnMouseClick(e);
                }
            }
        }

        #endregion

        #region 事件

        [Description("Toggle 改变时发生"), Category(nameof(CategoryAttribute.Behavior))]
        public event BoolEventHandler? ToggleChanged;

        protected virtual void OnToggleChanged(bool e) => ToggleChanged?.Invoke(this, new BoolEventArgs(e));

        #endregion

        #region 自动大小

        /// <summary>
        /// 自动大小
        /// </summary>
        [Browsable(true)]
        [Description("自动大小"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(false)]
        public override bool AutoSize
        {
            get => base.AutoSize;
            set
            {
                if (base.AutoSize == value) return;
                base.AutoSize = value;
                if (value)
                {
                    if (autoSize == TAutoSize.None) autoSize = TAutoSize.Auto;
                }
                else autoSize = TAutoSize.None;
                BeforeAutoSize();
            }
        }

        TAutoSize autoSize = TAutoSize.None;
        /// <summary>
        /// 自动大小模式
        /// </summary>
        [Description("自动大小模式"), Category(nameof(CategoryAttribute.Appearance)), DefaultValue(TAutoSize.None)]
        public TAutoSize AutoSizeMode
        {
            get => autoSize;
            set
            {
                if (autoSize == value) return;
                autoSize = value;
                base.AutoSize = autoSize != TAutoSize.None;
                BeforeAutoSize();
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            BeforeAutoSize();
            base.OnFontChanged(e);
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            BeforeAutoSize();
            base.OnPaddingChanged(e);
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            switch (autoSize)
            {
                case TAutoSize.None: return base.GetPreferredSize(proposedSize);
                case TAutoSize.Width: return new Size(PSize.Width, base.GetPreferredSize(proposedSize).Height);
                case TAutoSize.Height: return new Size(base.GetPreferredSize(proposedSize).Width, PSize.Height);
                default: return PSize;
            }
        }

        public virtual Size PSize
        {
            get
            {
                return this.GDI(g =>
                {
                    Size result;
                    var text = Toggle ? (ToggleText ?? Text) : Text;
                    var font_size = MeasureText(g, text, out int txt_height);
                    int icon_size = (int)(txt_height * iconratio), gap = (int)(txt_height * 1.02F), wave = (int)(waveSize * Dpi), wave2 = wave;
                    int height = Math.Max(font_size.Height, icon_size);
                    if (Shape == TShape.Circle || string.IsNullOrEmpty(text) || displayStyle == TButtonDisplayStyle.Image)
                    {
                        int s = height + wave + gap;
                        result = new Size(s, s);
                    }
                    else
                    {
                        if (joinMode > 0) wave2 = 0;
                        else if (joinLeft || joinRight) wave2 = 0;
                        bool has_icon = (loading && LoadingValue > -1) || (HasIcon && displayStyle == TButtonDisplayStyle.Default);
                        if (has_icon && showArrow)
                        {
                            int sp = (int)(txt_height * icongap);
                            int y = gap + wave, x = y + wave2 + (icon_size + sp) * 2;
                            if (IconPosition == TAlignMini.Top || IconPosition == TAlignMini.Bottom) result = new Size(font_size.Width + y, font_size.Height + x);
                            else result = new Size(font_size.Width + x, height + y);
                        }
                        else if (has_icon)
                        {
                            int sp = (int)(txt_height * icongap);
                            int y = gap + wave, x = y + wave2 + icon_size + sp;
                            if (IconPosition == TAlignMini.Top || IconPosition == TAlignMini.Bottom) result = new Size(font_size.Width + y, font_size.Height + x);
                            else result = new Size(font_size.Width + x, height + y);
                        }
                        else if (showArrow)
                        {
                            int sp = (int)(txt_height * icongap);
                            int y = gap + wave, x = y + wave2 + icon_size + sp;
                            result = new Size(font_size.Width + x, height + y);
                        }
                        else result = new Size(font_size.Width + gap + wave + wave2, height + gap + wave);
                    }
                    return result.DeflateSize(GetRealPadding());
                });
            }
        }

        protected override void OnResize(EventArgs e)
        {
            BeforeAutoSize();
            base.OnResize(e);
        }

        bool BeforeAutoSize()
        {
            if (autoSize == TAutoSize.None) return true;
            if (InvokeRequired) return ITask.Invoke(this, BeforeAutoSize);
            return this.SetAutoSize(autoSize, PSize);
        }

        #endregion

        #region 按钮点击

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (e.KeyCode is Keys.Space && CanClick())
            {
                ClickAnimation();
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
        }

        [DefaultValue(DialogResult.None)]
        public DialogResult DialogResult { get; set; } = DialogResult.None;

        /// <summary>
        /// 是否默认按钮
        /// </summary>
        public void NotifyDefault(bool value) { }

        public void PerformClick()
        {
            if (CanSelect && CanClick())
            {
                ClickAnimation();
                OnClick(EventArgs.Empty);
            }
        }

        bool CanClick(int x, int y)
        {
            if (loading) return LoadingRespondClick;
            else
            {
                if (RespondRealAreas)
                {
                    var rect_read = ReadRectangle;
                    using (var path = Helper.PathJoin(rect_read, radius, Dpi, shape, joinMode, joinLeft, joinRight))
                    {
                        return path.IsVisible(x, y);
                    }
                }
                else return ClientRectangle.Contains(x, y);
            }
        }

        bool CanClick()
        {
            if (loading) return LoadingRespondClick;
            else return true;
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public new event EventHandler? DoubleClick
        {
            add => base.DoubleClick += value;
            remove => base.DoubleClick -= value;
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public new event MouseEventHandler? MouseDoubleClick
        {
            add => base.MouseDoubleClick += value;
            remove => base.MouseDoubleClick -= value;
        }

        #endregion

        #region 焦点

        bool hasFocus = false;
        /// <summary>
        /// 是否存在焦点
        /// </summary>
        [Browsable(false)]
        [Description("是否存在焦点"), Category(nameof(CategoryAttribute.Behavior)), DefaultValue(false)]
        public bool HasFocus
        {
            get => hasFocus;
            private set
            {
                if (value && (_mouseDown || _mouseHover)) value = false;
                if (hasFocus == value) return;
                hasFocus = value;
                Invalidate();
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            if (init) HasFocus = true;
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            HasFocus = false;
        }

        #endregion

        #region 语言变化

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.AddListener();
        }

        public void HandleEvent(EventType id, object? tag)
        {
            switch (id)
            {
                case EventType.LANG:
                    BeforeAutoSize();
                    break;
            }
        }

        #endregion

        protected override void OnClick(EventArgs e)
        {
            if (AutoToggle) Toggle = !Toggle;
            var form = FindForm();
            if (form != null) form.DialogResult = DialogResult;
            base.OnClick(e);
        }

        protected override void Dispose(bool disposing)
        {
            ThreadClick?.Dispose();
            ThreadHover?.Dispose();
            ThreadIconHover?.Dispose();
            ThreadIconToggle?.Dispose();
            ThreadLoading?.Dispose();
            ThreadAnimateBlink?.Dispose();
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// 按钮配色
    /// </summary>
    internal class ButtonColor
    {
        /// <summary>
        /// 文字颜色
        /// </summary>
        public Color? ForeColor { get; set; }
        /// <summary>
        /// 悬停文字颜色
        /// </summary>
        public Color? ForeHover { get; set; }
        /// <summary>
        /// 激活文字颜色
        /// </summary>
        public Color? ForeActive { get; set; }

        /// <summary>
        /// 背景颜色
        /// </summary>
        public Color? BackColor { get; set; }
        /// <summary>
        /// 悬停背景颜色
        /// </summary>
        public Color? BackHover { get; set; }
        /// <summary>
        /// 激活背景颜色
        /// </summary>
        public Color? BackActive { get; set; }

        /// <summary>
        /// 边框颜色
        /// </summary>
        public Color? BorderColor { get; set; }
        /// <summary>
        /// 悬停边框颜色
        /// </summary>
        public Color? BorderHover { get; set; }
        /// <summary>
        /// 激活边框颜色
        /// </summary>
        public Color? BorderActive { get; set; }

        public Color? DefaultBack { get; set; }
        public Color? DefaultBorderColor { get; set; }

        /// <summary>
        /// 获取按钮悬停背景色
        /// </summary>
        public Color GetColorType(TTypeMini type, TAMode colorScheme, string cname, bool ghost, float borWidth, Color? colorBlink) => GetColors(type, colorScheme, cname, ghost, borWidth, colorBlink).BackHover;

        public Cs GetColors(TTypeMini type, TAMode colorScheme, string cname, bool ghost, float borWidth, Color? colorBlink)
        {
            switch (type)
            {
                case TTypeMini.Default:
                case TTypeMini.Dashed:
                    return GetDefaultColors(colorScheme, cname, ghost, borWidth, colorBlink);
                case TTypeMini.Text:
                    return GetTextColors(colorScheme, cname, colorBlink);
                case TTypeMini.Link:
                    return GetLinkColors(colorScheme, cname, colorBlink);
                default:
                    GetTypeColors(type, colorScheme, cname, out Color fore, out Color back, out Color hover, out Color active);
                    if (ghost)
                    {
                        Color backColor = BackColor ?? back, backHover = BackHover ?? hover, backActive = BackActive ?? active;
                        var cs = new Cs
                        {
                            Fore = colorBlink ?? backColor,
                            ForeHover = ForeHover ?? backHover,
                            ForeActive = ForeActive ?? backActive,
                            Back = backColor,
                            BackHover = backHover,
                            BackActive = backActive,
                            Border = colorBlink ?? BorderColor ?? backColor,
                            BorderHover = BorderHover ?? backHover,
                            BorderActive = BorderActive ?? backActive,
                            Click = backColor
                        };
                        return cs;
                    }
                    else
                    {
                        Color foreColor = ForeColor ?? fore, backColor = colorBlink ?? BackColor ?? back, backHover = BackHover ?? hover, backActive = BackActive ?? active;
                        var cs = new Cs
                        {
                            Fore = foreColor,
                            ForeHover = ForeHover ?? foreColor,
                            ForeActive = ForeActive ?? foreColor,
                            Back = backColor,
                            BackHover = backHover,
                            BackActive = backActive,
                            Border = colorBlink ?? BorderColor ?? backColor,
                            BorderHover = BorderHover ?? backHover,
                            BorderActive = BorderActive ?? backActive,
                            Click = backColor
                        };
                        return cs;
                    }
            }
        }

        /// <summary>
        /// 获取 Default 类型按钮配色
        /// </summary>
        /// <param name="colorScheme">色彩模式</param>
        /// <param name="cname">控件ID</param>
        public Cs GetDefaultColors(TAMode colorScheme, string cname, bool ghost, float borWidth, Color? colorBlink)
        {
            Color fore = colorBlink ?? ForeColor ?? Colour.DefaultColor.Get(colorScheme, nameof(Button), cname);
            if (ghost)
            {
                Color backHover = BackHover ?? Colour.PrimaryHover.Get(colorScheme, nameof(Button), cname),
                    backActive = BackActive ?? Colour.PrimaryActive.Get(colorScheme, nameof(Button), cname);
                var cs = new Cs
                {
                    Fore = fore,
                    ForeHover = ForeHover ?? fore,
                    ForeActive = ForeActive ?? fore,
                    Back = DefaultBack ?? BackColor ?? Colour.DefaultBg.Get(colorScheme, nameof(Button), cname),
                    BackHover = backHover,
                    BackActive = backActive,
                    Border = colorBlink ?? DefaultBorderColor ?? BorderColor ?? Colour.DefaultBorder.Get(colorScheme, nameof(Button), cname),
                    BorderHover = BorderHover ?? backHover,
                    BorderActive = BorderActive ?? backActive,
                    Click = BorderColor ?? Colour.Primary.Get(colorScheme, nameof(Button), cname)
                };
                return cs;
            }
            else
            {
                if (borWidth > 0)
                {
                    Color back = DefaultBack ?? BackColor ?? Colour.DefaultBg.Get(colorScheme, nameof(Button), cname),
                        foreHover = ForeHover ?? Colour.PrimaryHover.Get(colorScheme, nameof(Button), cname),
                       foreActive = ForeActive ?? Colour.PrimaryActive.Get(colorScheme, nameof(Button), cname);
                    var cs = new Cs
                    {
                        Fore = fore,
                        ForeHover = foreHover,
                        ForeActive = foreActive,
                        Back = back,
                        BackHover = BackHover ?? back,
                        BackActive = BackActive ?? back,
                        Border = colorBlink ?? DefaultBorderColor ?? BorderColor ?? Colour.BorderColor.Get(colorScheme, nameof(Button), cname),
                        BorderHover = BorderHover ?? foreHover,
                        BorderActive = BorderActive ?? foreActive,
                        Click = BorderColor ?? Colour.Primary.Get(colorScheme, nameof(Button), cname)
                    };
                    return cs;
                }
                else
                {
                    Color backHover = BackHover ?? Colour.FillSecondary.Get(colorScheme, nameof(Button), cname),
                        backActive = BackActive ?? Colour.Fill.Get(colorScheme, nameof(Button), cname);
                    var cs = new Cs
                    {
                        Fore = fore,
                        ForeHover = ForeHover ?? fore,
                        ForeActive = ForeActive ?? fore,
                        Back = DefaultBack ?? BackColor ?? Colour.DefaultBg.Get(colorScheme, nameof(Button), cname),
                        BackHover = backHover,
                        BackActive = backActive,
                        Border = colorBlink ?? DefaultBorderColor ?? BorderColor ?? Colour.DefaultBorder.Get(colorScheme, nameof(Button), cname),
                        BorderHover = BorderHover ?? backHover,
                        BorderActive = BorderActive ?? backActive,
                        Click = BorderColor ?? Colour.Primary.Get(colorScheme, nameof(Button), cname)
                    };
                    return cs;
                }
            }
        }

        /// <summary>
        /// 获取 Text 类型按钮配色
        /// </summary>
        /// <param name="colorScheme">色彩模式</param>
        /// <param name="cname">控件ID</param>
        Cs GetTextColors(TAMode colorScheme, string cname, Color? colorBlink)
        {
            Color fore = colorBlink ?? ForeColor ?? Colour.Text.Get(colorScheme, nameof(Button), cname);
            var cs = new Cs
            {
                Fore = fore,
                ForeHover = ForeHover ?? fore,
                ForeActive = ForeActive ?? fore,
                Back = BackColor ?? Color.Transparent,
                BackHover = BackHover ?? Colour.FillSecondary.Get(colorScheme, nameof(Button), cname),
                BackActive = BackActive ?? Colour.Fill.Get(colorScheme, nameof(Button), cname),
                Border = BorderColor ?? Color.Transparent,
                BorderHover = BorderHover ?? Color.Transparent,
                BorderActive = BorderActive ?? Color.Transparent,
                Click = Color.Transparent
            };
            return cs;
        }

        /// <summary>
        /// 获取 Link 类型按钮配色
        /// </summary>
        /// <param name="colorScheme">色彩模式</param>
        /// <param name="cname">控件ID</param>
        Cs GetLinkColors(TAMode colorScheme, string cname, Color? colorBlink)
        {
            var cs = new Cs
            {
                Fore = colorBlink ?? ForeColor ?? Colour.Primary.Get(colorScheme, nameof(Button), cname),
                ForeHover = ForeHover ?? Colour.PrimaryHover.Get(colorScheme, nameof(Button), cname),
                ForeActive = ForeActive ?? Colour.PrimaryActive.Get(colorScheme, nameof(Button), cname),
                Back = BackColor ?? Color.Transparent,
                BackHover = BackHover ?? Color.Transparent,
                BackActive = BackActive ?? Color.Transparent,
                Border = BorderColor ?? Color.Transparent,
                BorderHover = BorderHover ?? Color.Transparent,
                BorderActive = BorderActive ?? Color.Transparent,
                Click = Color.Transparent
            };
            return cs;
        }

        static void GetTypeColors(TTypeMini type, TAMode colorScheme, string cname, out Color fore, out Color back, out Color hover, out Color active)
        {
            var name = nameof(Button);
            switch (type)
            {
                case TTypeMini.Error:
                    fore = Colour.ErrorColor.Get(colorScheme, name, cname);
                    back = Colour.Error.Get(colorScheme, name, cname);
                    hover = Colour.ErrorHover.Get(colorScheme, name, cname);
                    active = Colour.ErrorActive.Get(colorScheme, name, cname);
                    break;
                case TTypeMini.Success:
                    fore = Colour.SuccessColor.Get(colorScheme, name, cname);
                    back = Colour.Success.Get(colorScheme, name, cname);
                    hover = Colour.SuccessHover.Get(colorScheme, name, cname);
                    active = Colour.SuccessActive.Get(colorScheme, name, cname);
                    break;
                case TTypeMini.Info:
                    fore = Colour.InfoColor.Get(colorScheme, name, cname);
                    back = Colour.Info.Get(colorScheme, name, cname);
                    hover = Colour.InfoHover.Get(colorScheme, name, cname);
                    active = Colour.InfoActive.Get(colorScheme, name, cname);
                    break;
                case TTypeMini.Warn:
                    fore = Colour.WarningColor.Get(colorScheme, name, cname);
                    back = Colour.Warning.Get(colorScheme, name, cname);
                    hover = Colour.WarningHover.Get(colorScheme, name, cname);
                    active = Colour.WarningActive.Get(colorScheme, name, cname);
                    break;
                case TTypeMini.Primary:
                default:
                    fore = Colour.PrimaryColor.Get(colorScheme, name, cname);
                    back = Colour.Primary.Get(colorScheme, name, cname);
                    hover = Colour.PrimaryHover.Get(colorScheme, name, cname);
                    active = Colour.PrimaryActive.Get(colorScheme, name, cname);
                    break;
            }
        }

        /// <summary>
        /// 按钮配色结果（值类型，避免渲染时堆分配）
        /// </summary>
        public struct Cs
        {
            /// <summary>
            /// 字体颜色
            /// </summary>
            public Color Fore;
            /// <summary>
            /// 字体悬浮颜色
            /// </summary>
            public Color ForeHover;
            /// <summary>
            /// 字体激活颜色
            /// </summary>
            public Color ForeActive;

            /// <summary>
            /// 背景颜色
            /// </summary>
            public Color Back;
            /// <summary>
            /// 背景悬浮颜色
            /// </summary>
            public Color BackHover;
            /// <summary>
            /// 背景激活颜色
            /// </summary>
            public Color BackActive;

            /// <summary>
            /// 边框颜色
            /// </summary>
            public Color Border;
            /// <summary>
            /// 边框悬浮颜色
            /// </summary>
            public Color BorderHover;
            /// <summary>
            /// 边框激活颜色
            /// </summary>
            public Color BorderActive;

            /// <summary>
            /// 点击波纹/闪烁颜色
            /// </summary>
            public Color Click;
        }
    }
}