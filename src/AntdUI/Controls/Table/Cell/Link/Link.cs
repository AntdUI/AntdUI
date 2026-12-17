// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;

namespace AntdUI
{
    /// <summary>
    /// 超链接
    /// </summary>
    /// <seealso cref="ICell"/>
    public partial class CellLink : ICell
    {
        /// <summary>
        /// 超链接
        /// </summary>
        /// <param name="id">id</param>
        public CellLink(string id) { Id = id; }

        /// <summary>
        /// 超链接
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="text">文本</param>
        public CellLink(string id, string? text) { Id = id; _text = text; }

        #region 属性

        /// <summary>
        /// ID
        /// </summary>
        public string Id { get; set; }

        #region 文本

        string? _text;
        /// <summary>
        /// 文本
        /// </summary>
        public string? Text
        {
            get => Localization.GetLangI(LocalizationText, _text, new string?[] { "{id}", Id });
            set
            {
                if (_text == value) return;
                _text = value;
                OnPropertyChanged(true);
            }
        }

        /// <summary>
        /// 国际化文本
        /// </summary>
        public string? LocalizationText { get; set; }

        internal FormatFlags s_f = FormatFlags.Center | FormatFlags.NoWrap;

        ContentAlignment textAlign = ContentAlignment.MiddleCenter;
        /// <summary>
        /// 文本位置
        /// </summary>
        public ContentAlignment TextAlign
        {
            get => textAlign;
            set
            {
                if (textAlign == value) return;
                textAlign = value;
                s_f = textAlign.SetAlignment(s_f);
                OnPropertyChanged();
            }
        }

        #endregion

        bool enabled = true;
        public bool Enabled
        {
            get => enabled;
            set
            {
                if (enabled == value) enabled = value;
                enabled = value;
                OnPropertyChanged();
            }
        }

        internal Color? fore;
        /// <summary>
        /// 文字颜色
        /// </summary>
        public Color? Fore
        {
            get => fore;
            set
            {
                if (fore == value) return;
                fore = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// 悬停文字颜色
        /// </summary>
        public Color? ForeHover { get; set; }

        /// <summary>
        /// 激活文字颜色
        /// </summary>
        public Color? ForeActive { get; set; }

        /// <summary>
        /// 文本提示
        /// </summary>
        public string? Tooltip { get; set; }

        #endregion

        #region 设置

        public CellLink SetText(string? value, string? localization = null)
        {
            _text = value;
            LocalizationText = localization;
            return this;
        }
        public CellLink SetLocalizationText(string? value)
        {
            LocalizationText = value;
            return this;
        }
        public CellLink SetTextAlign(ContentAlignment align = ContentAlignment.MiddleLeft)
        {
            textAlign = align;
            s_f = textAlign.SetAlignment(s_f);
            return this;
        }
        public CellLink SetEnabled(bool value = false)
        {
            enabled = value;
            return this;
        }
        public CellLink SetFore(Color? value)
        {
            fore = value;
            return this;
        }
        public CellLink SetFore(Color? value, Color? hover, Color? active)
        {
            fore = value;
            ForeHover = hover;
            ForeActive = active;
            return this;
        }
        public CellLink SetForeHover(Color? value)
        {
            ForeHover = value;
            return this;
        }
        public CellLink SetForeActive(Color? value)
        {
            ForeActive = value;
            return this;
        }
        public CellLink SetTooltip(string? tooltip)
        {
            Tooltip = tooltip;
            return this;
        }


        #endregion

        public override string? ToString() => Text;
    }
}