// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;

namespace AntdUI
{
    /// <summary>
    /// 按钮
    /// </summary>
    /// <seealso cref="CellLink"/>
    public partial class CellButton : CellLink
    {
        /// <summary>
        /// 按钮
        /// </summary>
        /// <param name="id">id</param>
        public CellButton(string id) : base(id) { }

        /// <summary>
        /// 按钮
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="text">文本</param>
        public CellButton(string id, string? text) : base(id, text) { }

        /// <summary>
        /// 按钮
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="text">文本</param>
        /// <param name="type">类型</param>
        public CellButton(string id, string text, TTypeMini type) : base(id, text) { _type = type; }

        /// <summary>
        /// 按钮
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="type">类型</param>
        public CellButton(string id, TTypeMini type) : base(id) { _type = type; }

        #region 属性

        #region 背景

        /// <summary>
        /// 背景颜色
        /// </summary>
        public Color? Back
        {
            get => ColorToken.BackColor;
            set
            {
                if (ColorToken.BackColor == value) return;
                ColorToken.BackColor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 悬停背景颜色
        /// </summary>
        public Color? BackHover => ColorToken.BackHover;

        /// <summary>
        /// 激活背景颜色
        /// </summary>
        public Color? BackActive => ColorToken.BackActive;

        string? backExtend;
        /// <summary>
        /// 背景渐变色
        /// </summary>
        public string? BackExtend
        {
            get => backExtend;
            set
            {
                if (backExtend == value) return;
                backExtend = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 悬停动画时长
        /// </summary>
        public int HoverAnimation { get; set; } = 200;

        #endregion

        #region 默认样式

        /// <summary>
        /// Default模式背景颜色
        /// </summary>
        public Color? DefaultBack
        {
            get => ColorToken.DefaultBack;
            set
            {
                if (ColorToken.DefaultBack == value) return;
                ColorToken.DefaultBack = value;
                if (Type == TTypeMini.Default) OnPropertyChanged();
            }
        }

        /// <summary>
        /// Default模式边框颜色
        /// </summary>
        public Color? DefaultBorderColor
        {
            get => ColorToken.DefaultBorderColor;
            set
            {
                if (ColorToken.DefaultBorderColor == value) return;
                ColorToken.DefaultBorderColor = value;
                if (Type == TTypeMini.Default) OnPropertyChanged();
            }
        }

        #endregion

        #region 边框

        float borderWidth = 0;
        /// <summary>
        /// 边框宽度
        /// </summary>
        public float BorderWidth
        {
            get => borderWidth;
            set
            {
                if (borderWidth == value) return;
                borderWidth = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 边框颜色
        /// </summary>
        public Color? BorderColor
        {
            get => ColorToken.BorderColor;
            set
            {
                if (ColorToken.BorderColor == value) return;
                ColorToken.BorderColor = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 悬停边框颜色
        /// </summary>
        public Color? BorderHover => ColorToken.BorderHover;

        /// <summary>
        /// 激活边框颜色
        /// </summary>
        public Color? BorderActive => ColorToken.BorderActive;

        #endregion

        #region 图标

        float iconratio = .7F;
        /// <summary>
        /// 图标比例
        /// </summary>
        public float IconRatio
        {
            get => iconratio;
            set
            {
                if (iconratio == value) return;
                iconratio = value;
                OnPropertyChanged(true);
            }
        }

        float icongap = .25F;
        /// <summary>
        /// 图标与文字间距比例
        /// </summary>
        public float IconGap
        {
            get => icongap;
            set
            {
                if (icongap == value) return;
                icongap = value;
                OnPropertyChanged(true);
            }
        }

        Image? icon;
        /// <summary>
        /// 图标
        /// </summary>
        public Image? Icon
        {
            get => icon;
            set
            {
                if (icon == value) return;
                icon = value;
                OnPropertyChanged(true);
            }
        }

        string? iconSvg;
        /// <summary>
        /// 图标SVG
        /// </summary>
        public string? IconSvg
        {
            get => iconSvg;
            set
            {
                if (iconSvg == value) return;
                iconSvg = value;
                OnPropertyChanged(true);
            }
        }

        /// <summary>
        /// 是否包含图标
        /// </summary>
        public bool HasIcon => iconSvg != null || icon != null;

        /// <summary>
        /// 悬停图标
        /// </summary>
        public Image? IconHover { get; set; }

        /// <summary>
        /// 悬停图标SVG
        /// </summary>
        public string? IconHoverSvg { get; set; }

        /// <summary>
        /// 悬停图标动画时长
        /// </summary>
        public int IconHoverAnimation { get; set; } = 200;

        TAlignMini iconPosition = TAlignMini.Left;
        /// <summary>
        /// 按钮图标组件的位置
        /// </summary>
        public TAlignMini IconPosition
        {
            get => iconPosition;
            set
            {
                if (iconPosition == value) return;
                iconPosition = value;
                OnPropertyChanged(true);
            }
        }

        #endregion

        int radius = 6;
        /// <summary>
        /// 圆角
        /// </summary>
        public int Radius
        {
            get => radius;
            set
            {
                if (radius == value) return;
                radius = value;
                OnPropertyChanged();
            }
        }

        TShape shape = TShape.Default;
        /// <summary>
        /// 形状
        /// </summary>
        public TShape Shape
        {
            get => shape;
            set
            {
                if (shape == value) return;
                shape = value;
                OnPropertyChanged(true);
            }
        }

        TTypeMini _type = TTypeMini.Default;
        /// <summary>
        /// 类型
        /// </summary>
        public TTypeMini Type
        {
            get => _type;
            set
            {
                if (_type == value) return;
                _type = value;
                OnPropertyChanged();
            }
        }

        bool ghost = false;
        /// <summary>
        /// 幽灵属性，使按钮背景透明
        /// </summary>
        public bool Ghost
        {
            get => ghost;
            set
            {
                if (ghost == value) return;
                ghost = value;
                OnPropertyChanged();
            }
        }

        internal float ArrowProg = -1F;
        bool showArrow = false;
        /// <summary>
        /// 下拉框箭头是否显示
        /// </summary>
        public bool ShowArrow
        {
            get => showArrow;
            set
            {
                if (showArrow == value) return;
                showArrow = value;
                OnPropertyChanged(true);
            }
        }

        bool isLink = false;
        /// <summary>
        /// 下拉框箭头是否链接样式
        /// </summary>
        public bool IsLink
        {
            get => isLink;
            set
            {
                if (isLink == value) return;
                isLink = value;
                if (showArrow) OnPropertyChanged();
            }
        }

        /// <summary>
        /// 间距
        /// </summary>
        public int? Gap { get; set; }

        #region 加载动画

        bool loading = false;
        internal float AnimationLoadingValue = 0f;
        /// <summary>
        /// 加载状态
        /// </summary>
        public bool Loading
        {
            get => loading;
            set
            {
                if (loading == value) return;
                loading = value;
                ThreadLoading?.Dispose();
                OnPropertyChanged(true);
                if (loading)
                {
                    AnimationClickValue = 0;
                    ThreadLoading = new AnimationTask(new AnimationLinearFixedConfig(PARENT.PARENT, i =>
                    {
                        AnimationLoadingValue = i;
                        OnPropertyChanged();
                        return loading;
                    }, 10, Animation.TotalFrames(10, LoadingSpeedTime)).SetEnd(() => OnPropertyChanged(true)).SetPriority());
                }
            }
        }

        /// <summary>
        /// 加载速度(毫秒)
        /// </summary>
        public int LoadingSpeedTime { get; set; } = 1000;

        /// <summary>
        /// 加载图标
        /// </summary>
        public Image? LoadingIcon { get; set; }

        /// <summary>
        /// 加载图标SVG
        /// </summary>
        public string? LoadingSvg { get; set; }

        /// <summary>
        /// 加载响应点击
        /// </summary>
        public bool LoadingRespondClick { get; set; }

        /// <summary>
        /// 加载进度
        /// </summary>
        public float LoadingValue { get; set; } = 0.3F;

        #endregion

        #endregion

        #region 设置

        public new CellButton SetFore(Color? value)
        {
            ColorToken.ForeColor = value;
            return this;
        }
        public new CellButton SetFore(Color? value, Color? hover, Color? active)
        {
            ColorToken.ForeColor = value;
            ColorToken.ForeHover = hover;
            ColorToken.ForeActive = active;
            return this;
        }
        public new CellButton SetForeHover(Color? value)
        {
            ColorToken.ForeHover = value;
            return this;
        }
        public new CellButton SetForeActive(Color? value)
        {
            ColorToken.ForeActive = value;
            return this;
        }
        public CellButton SetBack(Color? value)
        {
            ColorToken.BackColor = value;
            return this;
        }

        public CellButton SetBack(Color? value, Color? hover, Color? active = null)
        {
            ColorToken.BackColor = value;
            ColorToken.BackHover = hover;
            ColorToken.BackActive = active;
            return this;
        }

        public CellButton SetBack(string? value)
        {
            backExtend = value;
            return this;
        }

        public CellButton SetDefaultBack(Color? value)
        {
            ColorToken.DefaultBack = value;
            return this;
        }

        public CellButton SetDefault(Color? value, Color? bor)
        {
            ColorToken.DefaultBack = value;
            ColorToken.DefaultBorderColor = bor;
            return this;
        }

        public CellButton SetBorder(float value = 1F)
        {
            borderWidth = value;
            return this;
        }

        public CellButton SetBorderColor(Color? value, Color? hover = null, Color? active = null)
        {
            ColorToken.BorderColor = value;
            ColorToken.BorderHover = hover;
            ColorToken.BorderActive = active;
            return this;
        }

        #region 图标

        public CellButton SetIcon(Image? value)
        {
            icon = value;
            return this;
        }

        public CellButton SetIcon(string? svg)
        {
            iconSvg = svg;
            return this;
        }

        public CellButton SetIcon(Image? img, Image? hover)
        {
            icon = img;
            IconHover = hover;
            return this;
        }

        public CellButton SetIcon(string? svg, string? hover)
        {
            iconSvg = svg;
            IconHoverSvg = hover;
            return this;
        }

        public CellButton SetIconHover(string? svg, int animation = 200)
        {
            IconHoverSvg = svg;
            IconHoverAnimation = animation;
            return this;
        }
        public CellButton SetIconHover(Image? img, int animation = 200)
        {
            IconHover = img;
            IconHoverAnimation = animation;
            return this;
        }

        public CellButton SetIconPosition(TAlignMini align)
        {
            iconPosition = align;
            return this;
        }

        #endregion

        public CellButton SetIconRatio(float value = 1F)
        {
            iconratio = value;
            return this;
        }
        public CellButton SetIconGap(float value = 0F)
        {
            icongap = value;
            return this;
        }

        public CellButton SetRadius(int value = 0)
        {
            radius = value;
            return this;
        }
        public CellButton SetShape(TShape value = TShape.Round)
        {
            shape = value;
            return this;
        }
        public CellButton SetType(TTypeMini value = TTypeMini.Primary)
        {
            _type = value;
            return this;
        }
        public CellButton SetGhost(bool value = true)
        {
            ghost = value;
            return this;
        }
        public CellButton SetArrow(bool value = true)
        {
            showArrow = value;
            return this;
        }
        public CellButton SetIsLink(bool value = true)
        {
            isLink = value;
            return this;
        }

        public CellButton SetArrow(bool value, bool link)
        {
            showArrow = value;
            isLink = value;
            return this;
        }

        public CellButton SetArrowProg(float value = 1F)
        {
            ArrowProg = value;
            return this;
        }

        public CellButton SetLoading(bool value = true)
        {
            loading = value;
            return this;
        }
        public CellButton SetLoadingValue(float value = -1F)
        {
            LoadingValue = value;
            return this;
        }

        #endregion
    }
}