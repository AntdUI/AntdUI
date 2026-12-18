// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Drawing;

namespace AntdUI
{
    public static class Style
    {
        #region 色卡

        /// <summary>
        /// 色卡实例
        /// </summary>
        public static Theme.IColor Db;
        static Style() { Db = new Theme.IColor(); }

        /// <summary>
        /// 取色
        /// </summary>
        /// <param name="id">色卡</param>
        public static Color Get(this Colour id)
        {
            if (colors.TryGetValue(id.ToString(), out var color)) return color;
            return GetSystem(id, Config.Mode);
        }

        /// <summary>
        /// 取色
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="name">控件名称</param>
        public static Color Get(this Colour id, string name)
        {
            var _id = id.ToString();
            if (colors.TryGetValue(_id + name, out var color_name)) return color_name;
            if (colors.TryGetValue(_id, out var color)) return color;
            return GetSystem(id, Config.Mode);
        }

        /// <summary>
        /// 取色
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="name">控件名称</param>
        /// <param name="cname">控件ID</param>
        public static Color Get(this Colour id, string name, string cname)
        {
            var _id = id.ToString();
            if (colors.TryGetValue(_id + cname, out var color_cname)) return color_cname;
            if (colors.TryGetValue(_id + name, out var color_name)) return color_name;
            if (colors.TryGetValue(_id, out var color)) return color;
            return GetSystem(id, Config.Mode);
        }

        /// <summary>
        /// 取色
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="mode">色彩模式</param>
        /// <param name="name">控件名称</param>
        public static Color Get(this Colour id, TAMode mode, string name)
        {
            var _id = id.ToString();
            if (colors.TryGetValue(_id + name, out var color_name)) return color_name;
            if (colors.TryGetValue(_id, out var color)) return color;
            return GetSystem(id, mode);
        }

        /// <summary>
        /// 取色
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="mode">色彩模式</param>
        /// <param name="symbol">颜色代号</param>
        /// <param name="name">控件名称</param>
        public static Color GetSymbol(this Colour id, TAMode mode, string symbol, string name)
        {
            var _id = id.ToString();
            if (colors.TryGetValue(_id + name, out var color_name)) return color_name;
            if (colors.TryGetValue(symbol + name, out var color_symbol)) return color_symbol;
            if (colors.TryGetValue(_id, out var color)) return color;
            return GetSystem(id, mode);
        }

        /// <summary>
        /// 取色
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="mode">色彩模式</param>
        /// <param name="symbol">颜色代号</param>
        /// <param name="name">控件名称</param>
        /// <param name="cname">控件ID</param>
        public static Color GetSymbol(this Colour id, TAMode mode, string symbol, string name, string cname)
        {
            var _id = id.ToString();
            if (colors.TryGetValue(_id + cname, out var color_cname)) return color_cname;
            if (colors.TryGetValue(_id + name, out var color_name)) return color_name;
            if (colors.TryGetValue(symbol + name, out var color_symbol)) return color_symbol;
            if (colors.TryGetValue(_id, out var color)) return color;
            return GetSystem(id, mode);
        }

        /// <summary>
        /// 取色
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="mode">色彩模式</param>
        /// <param name="name">控件名称</param>
        /// <param name="cname">控件ID</param>
        public static Color Get(this Colour id, TAMode mode, string name, string cname)
        {
            var _id = id.ToString();
            if (colors.TryGetValue(_id + cname, out var color_cname)) return color_cname;
            if (colors.TryGetValue(_id + name, out var color_name)) return color_name;
            if (colors.TryGetValue(_id, out var color)) return color;
            return GetSystem(id, mode);
        }

        /// <summary>
        /// 取色（系统）
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="mode">色彩模式</param>
        public static Color GetSystem(this Colour id, TAMode mode)
        {
            switch (mode)
            {
                case TAMode.Auto: return GetSystem(id, Config.Mode);
                case TAMode.Light: return GetSystem(id, false);
                case TAMode.Dark: return GetSystem(id, true);
                default: return GetSystem(id, Config.Mode);
            }
        }

        /// <summary>
        /// 取色（系统）
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="mode">色彩模式</param>
        public static Color GetSystem(this Colour id, TMode mode)
        {
            switch (mode)
            {
                case TMode.Light: return GetSystem(id, false);
                case TMode.Dark:
                default: return GetSystem(id, true);
            }
        }

        /// <summary>
        /// 取色（系统）
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="dark">是否深色模式</param>
        public static Color GetSystem(this Colour id, bool dark)
        {
            if (dark)
            {
                switch (id)
                {
                    case Colour.Primary: return "#1668DC".ToColor();
                    case Colour.PrimaryHover: return "#3C89E8".ToColor();
                    case Colour.PrimaryColor: return Color.White;
                    case Colour.PrimaryActive: return "#1554AD".ToColor();
                    case Colour.PrimaryBg: return "#111A2C".ToColor();
                    case Colour.PrimaryBgHover: return "#112545".ToColor();
                    case Colour.PrimaryBorder: return "#15325B".ToColor();
                    case Colour.PrimaryBorderHover: return "#15417E".ToColor();

                    case Colour.Success: return "#49AA19".ToColor();
                    case Colour.SuccessColor: return Color.White;
                    case Colour.SuccessBg: return "#162312".ToColor();
                    case Colour.SuccessBorder: return "#274916".ToColor();
                    case Colour.SuccessHover: return "#306317".ToColor();
                    case Colour.SuccessActive: return "#3C8618".ToColor();

                    case Colour.Warning: return "#D89614".ToColor();
                    case Colour.WarningColor: return Color.White;
                    case Colour.WarningBg: return "#2B2111".ToColor();
                    case Colour.WarningBorder: return "#594214".ToColor();
                    case Colour.WarningHover: return "#7C5914".ToColor();
                    case Colour.WarningActive: return "#AA7714".ToColor();

                    case Colour.Error: return "#DC4446".ToColor();
                    case Colour.ErrorColor: return Color.White;
                    case Colour.ErrorBg: return "#2C1618".ToColor();
                    case Colour.ErrorBorder: return "#5B2526".ToColor();
                    case Colour.ErrorHover: return "#E86E6B".ToColor();
                    case Colour.ErrorActive: return "#AD393A".ToColor();

                    case Colour.Info: return "#1668DC".ToColor();
                    case Colour.InfoColor: return Color.White;
                    case Colour.InfoBg: return "#111A2C".ToColor();
                    case Colour.InfoBorder: return "#15325B".ToColor();
                    case Colour.InfoHover: return "#15417E".ToColor();
                    case Colour.InfoActive: return "#1554AD".ToColor();

                    case Colour.DefaultBg: return "#141414".ToColor();
                    case Colour.DefaultBorder: return "#424242".ToColor();

                    case Colour.TagDefaultBg: return rgba(255, 255, 255, 0.08F);

                    case Colour.TextBase: return Color.White;
                    case Colour.Text:
                    case Colour.DefaultColor:
                    case Colour.TagDefaultColor:
                    case Colour.TableHeaderColor: return rgba(255, 255, 255, 0.85F);//216.75

                    case Colour.TextSecondary: return rgba(255, 255, 255, 0.65F);//165.75
                    case Colour.TextTertiary: return rgba(255, 255, 255, 0.45F);//114.75
                    case Colour.TextQuaternary: return rgba(255, 255, 255, 0.25F);//63.75

                    case Colour.BgBase: return Color.Black;
                    case Colour.BgContainer: return "#141414".ToColor();
                    case Colour.BgElevated: return "#1F1F1F".ToColor();
                    case Colour.BgLayout: return Color.Black;

                    case Colour.Fill: return rgba(255, 255, 255, 0.15F);//38.25
                    case Colour.FillSecondary: return rgba(255, 255, 255, 0.12F);//30.6
                    case Colour.FillTertiary: return rgba(255, 255, 255, 0.08F);//20.4
                    case Colour.FillQuaternary: return rgba(255, 255, 255, 0.04F);//10.2

                    case Colour.BorderColor: return "#424242".ToColor();
                    case Colour.BorderSecondary: return "#303030".ToColor();

                    case Colour.BorderColorDisable: return "#424242".ToColor();

                    case Colour.Split: return rgba(253, 253, 253, 0.12F);//30.6

                    case Colour.HoverBg: return rgba(255, 255, 255, 0.06F);
                    case Colour.HoverColor: return rgba(255, 255, 255, 0.88F);

                    case Colour.SliderHandleColorDisabled: return "#4F4F4F".ToColor();
                    case Colour.TextSpotlight: return Color.White;
                    case Colour.BgSpotlight: return "#424242".ToColor();

                    case Colour.SwitchHandleBg: return Color.White;
                    case Colour.TableHeaderBg: return "#1D1D1D".ToColor();
                }
            }
            else
            {
                switch (id)
                {
                    case Colour.Primary: return "#1677FF".ToColor();
                    case Colour.PrimaryHover: return "#4096FF".ToColor();
                    case Colour.PrimaryColor: return Color.White;
                    case Colour.PrimaryActive: return "#0958D9".ToColor();
                    case Colour.PrimaryBg: return "#E6F4FF".ToColor();
                    case Colour.PrimaryBgHover: return "#BAE0FF".ToColor();
                    case Colour.PrimaryBorder: return "#91CAFF".ToColor();
                    case Colour.PrimaryBorderHover: return "#69B1FF".ToColor();

                    case Colour.Success: return "#52C41A".ToColor();
                    case Colour.SuccessColor: return Color.White;
                    case Colour.SuccessBg: return "#F6FFED".ToColor();
                    case Colour.SuccessBorder: return "#B7EB8F".ToColor();
                    case Colour.SuccessHover: return "#95DE64".ToColor();
                    case Colour.SuccessActive: return "#389E0D".ToColor();

                    case Colour.Warning: return "#FAAD14".ToColor();
                    case Colour.WarningColor: return Color.White;
                    case Colour.WarningBg: return "#FFFBE6".ToColor();
                    case Colour.WarningBorder: return "#FFE58F".ToColor();
                    case Colour.WarningHover: return "#FFD666".ToColor();
                    case Colour.WarningActive: return "#D48806".ToColor();

                    case Colour.Error: return "#FF4D4F".ToColor();
                    case Colour.ErrorColor: return Color.White;
                    case Colour.ErrorBg: return "#FFF2F0".ToColor();
                    case Colour.ErrorBorder: return "#FFCCC7".ToColor();
                    case Colour.ErrorHover: return "#FF7875".ToColor();
                    case Colour.ErrorActive: return "#D9363E".ToColor();

                    case Colour.Info: return "#1677FF".ToColor();
                    case Colour.InfoColor: return Color.White;
                    case Colour.InfoBg: return "#E6F4FF".ToColor();
                    case Colour.InfoBorder: return "#91CAFF".ToColor();
                    case Colour.InfoHover: return "#69B1FF".ToColor();
                    case Colour.InfoActive: return "#0958D9".ToColor();

                    case Colour.DefaultBg: return Color.White;
                    case Colour.DefaultBorder: return "#D9D9D9".ToColor();

                    case Colour.TagDefaultBg: return rgba(0, 0, 0, 0.04F);

                    case Colour.TextBase: return Color.Black;
                    case Colour.Text:
                    case Colour.DefaultColor:
                    case Colour.TagDefaultColor:
                    case Colour.TableHeaderColor: return rgba(0, 0, 0, 0.88F);//224.4

                    case Colour.TextSecondary: return rgba(0, 0, 0, 0.65F);//165.75
                    case Colour.TextTertiary: return rgba(0, 0, 0, 0.45F);//114.75
                    case Colour.TextQuaternary: return rgba(0, 0, 0, 0.25F);//63.75

                    case Colour.BgBase: return Color.White;
                    case Colour.BgContainer: return Color.White;
                    case Colour.BgElevated: return Color.White;
                    case Colour.BgLayout: return "#F5F5F5".ToColor();

                    case Colour.Fill: return rgba(0, 0, 0, 0.18F);//45.9
                    case Colour.FillSecondary: return rgba(0, 0, 0, 0.06F);//15.3
                    case Colour.FillTertiary: return rgba(0, 0, 0, 0.04F);//10.2
                    case Colour.FillQuaternary: return rgba(0, 0, 0, 0.02F);//5.1

                    case Colour.BorderColor: return "#D9D9D9".ToColor();
                    case Colour.BorderSecondary: return "#F0F0F0".ToColor();

                    case Colour.BorderColorDisable: return "#D9D9D9".ToColor();

                    case Colour.Split: return rgba(5, 5, 5, 0.06F);//15.3

                    case Colour.HoverBg: return rgba(0, 0, 0, 0.06F);
                    case Colour.HoverColor: return rgba(0, 0, 0, 0.88F);

                    case Colour.SliderHandleColorDisabled: return "#BFBFBF".ToColor();
                    case Colour.TextSpotlight: return Color.White;
                    case Colour.BgSpotlight: return rgba(0, 0, 0, 0.85F);

                    case Colour.SwitchHandleBg: return Color.White;
                    case Colour.TableHeaderBg: return "#FAFAFA".ToColor();
                }
            }
            return Color.Transparent;
        }

        /// <summary>
        /// 自定义色卡字典
        /// </summary>
        static Dictionary<string, Color> colors = new Dictionary<string, Color>();

        /// <summary>
        /// 设置颜色
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="value">颜色值</param>
        public static void Set(this Colour id, Color value)
        {
            string key = id.ToString();
            if (colors.ContainsKey(key)) colors[key] = value;
            else colors.Add(key, value);
        }

        /// <summary>
        /// 设置颜色
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="value">颜色值</param>
        /// <param name="control">控件名称</param>
        public static void Set(this Colour id, Color value, string control)
        {
            string key = id.ToString() + control;
            if (colors.ContainsKey(key)) colors[key] = value;
            else colors.Add(key, value);
        }

        /// <summary>
        /// 设置颜色
        /// </summary>
        /// <param name="symbol">颜色代号</param>
        /// <param name="value">颜色值</param>
        /// <param name="control">控件名称</param>
        public static void Set(string symbol, Color value, string control)
        {
            string key = symbol + control;
            if (colors.ContainsKey(key)) colors[key] = value;
            else colors.Add(key, value);
        }

        /// <summary>
        /// 删除控件的自定义颜色
        /// </summary>
        /// <param name="id">色卡</param>
        /// <param name="control">控件名称</param>
        public static bool Remove(this Colour id, string control) => colors.Remove(id.ToString() + control);

        /// <summary>
        /// 品牌色缓存
        /// </summary>
        internal static Color? tmp_primary;
        /// <summary>
        /// 设置品牌色
        /// </summary>
        /// <param name="primary">品牌色</param>
        public static void SetPrimary(Color primary)
        {
            tmp_primary = primary;
            SetPrimaryCore(primary);
        }

        /// <summary>
        /// 成功色缓存
        /// </summary>
        internal static Color? tmp_success;
        /// <summary>
        /// 设置成功色
        /// </summary>
        /// <param name="success">成功色</param>
        public static void SetSuccess(Color success)
        {
            tmp_success = success;
            SetSuccessCore(success);
        }

        /// <summary>
        /// 警戒色缓存
        /// </summary>
        internal static Color? tmp_warning;
        /// <summary>
        /// 设置警戒色
        /// </summary>
        /// <param name="warning">警戒色</param>
        public static void SetWarning(Color warning)
        {
            tmp_warning = warning;
            SetWarningCore(warning);
        }

        /// <summary>
        /// 错误色缓存
        /// </summary>
        internal static Color? tmp_error;
        /// <summary>
        /// 设置错误色
        /// </summary>
        /// <param name="error">错误色</param>
        public static void SetError(Color error)
        {
            tmp_error = error;
            SetErrorCore(error);
        }

        /// <summary>
        /// 信息色缓存
        /// </summary>
        internal static Color? tmp_info;
        /// <summary>
        /// 设置信息色
        /// </summary>
        /// <param name="info">信息色</param>
        public static void SetInfo(Color info)
        {
            tmp_info = info;
            SetInfoCore(info);
        }

        #region 设置主题

        /// <summary>
        /// 设置品牌色（核心）
        /// </summary>
        /// <param name="primary">品牌色</param>
        internal static void SetPrimaryCore(Color primary)
        {
            var colors = primary.GenerateColors();
            Colour.Primary.Set(colors[5]);
            Colour.PrimaryBg.Set(colors[0]);
            Colour.PrimaryBgHover.Set(colors[1]);
            Colour.PrimaryBorder.Set(colors[2]);
            Colour.PrimaryBorderHover.Set(colors[3]);
            if (Config.Mode == TMode.Light)
            {
                Colour.PrimaryHover.Set(colors[4]);
                Colour.PrimaryActive.Set(colors[6]);
            }
            else
            {
                Colour.PrimaryHover.Set(colors[6]);
                Colour.PrimaryActive.Set(colors[4]);
            }
            var mode = colors[5].ColorMode();
            Colour.PrimaryColor.Set(mode ? Color.Black : Color.White);
            EventHub.Dispatch(EventType.THEME_PRIMARY);
        }

        /// <summary>
        /// 设置成功色（核心）
        /// </summary>
        /// <param name="success">成功色</param>
        internal static void SetSuccessCore(Color success)
        {
            var colors = success.GenerateColors();
            Colour.Success.Set(colors[5]);
            Colour.SuccessBg.Set(colors[0]);
            Colour.SuccessBorder.Set(colors[2]);
            Colour.SuccessHover.Set(colors[3]);
            Colour.SuccessActive.Set(colors[6]);
            if (Config.Mode == TMode.Light) Colour.SuccessActive.Set(colors[6]);
            else Colour.SuccessActive.Set(colors[4]);
            var mode = colors[5].ColorMode();
            Colour.SuccessColor.Set(mode ? Color.Black : Color.White);
        }

        /// <summary>
        /// 设置警戒色（核心）
        /// </summary>
        /// <param name="warning">警戒色</param>
        internal static void SetWarningCore(Color warning)
        {
            var colors = warning.GenerateColors();
            Colour.Warning.Set(colors[5]);
            Colour.WarningBg.Set(colors[0]);
            Colour.WarningBorder.Set(colors[2]);
            Colour.WarningHover.Set(colors[3]);
            Colour.WarningActive.Set(colors[6]);
            if (Config.Mode == TMode.Light) Colour.WarningActive.Set(colors[6]);
            else Colour.WarningActive.Set(colors[4]);
            var mode = colors[5].ColorMode();
            Colour.WarningColor.Set(mode ? Color.Black : Color.White);
        }

        /// <summary>
        /// 设置错误色（核心）
        /// </summary>
        /// <param name="error">错误色</param>
        internal static void SetErrorCore(Color error)
        {
            var colors = error.GenerateColors();
            Colour.Error.Set(colors[5]);
            Colour.ErrorBg.Set(colors[0]);
            Colour.ErrorBorder.Set(colors[2]);
            if (Config.Mode == TMode.Light)
            {
                Colour.ErrorHover.Set(colors[4]);
                Colour.ErrorActive.Set(colors[6]);
            }
            else
            {
                Colour.ErrorHover.Set(colors[6]);
                Colour.ErrorActive.Set(colors[4]);
            }
            var mode = colors[5].ColorMode();
            Colour.ErrorColor.Set(mode ? Color.Black : Color.White);
        }

        /// <summary>
        /// 设置信息色（核心）
        /// </summary>
        /// <param name="info">信息色</param>
        internal static void SetInfoCore(Color info)
        {
            var colors = info.GenerateColors();
            Colour.Info.Set(colors[5]);
            Colour.InfoBg.Set(colors[0]);
            Colour.InfoBorder.Set(colors[2]);
            Colour.InfoHover.Set(colors[3]);
            Colour.InfoActive.Set(colors[6]);
            if (Config.Mode == TMode.Light) Colour.InfoActive.Set(colors[6]);
            else Colour.InfoActive.Set(colors[4]);
            var mode = colors[5].ColorMode();
            Colour.InfoColor.Set(mode ? Color.Black : Color.White);
        }

        #endregion

        /// <summary>
        /// 加载自定义主题
        /// </summary>
        /// <param name="color">色卡</param>
        public static void LoadCustom(this Dictionary<string, Color> color)
        {
            colors = color;
            EventHub.Dispatch(EventType.THEME);
        }

        /// <summary>
        /// 加载自定义主题
        /// </summary>
        /// <param name="color">色卡</param>
        public static void LoadCustom(this Dictionary<string, string> color)
        {
            var tmp = new Dictionary<string, Color>(color.Count);
            foreach (var it in color) tmp.Add(it.Key, it.Value.ToColor());
            colors = tmp;
            EventHub.Dispatch(EventType.THEME);
        }

        /// <summary>
        /// 清空自定义
        /// </summary>
        public static void Clear()
        {
            colors.Clear();
            EventHub.Dispatch(EventType.THEME);
        }

        #endregion

        /// <summary>
        /// 色彩模式（浅色、暗色）
        /// </summary>
        /// <returns>true Light;false Dark</returns>
        public static bool ColorMode(this Color color)
        {
            // 将RGB值转换为0-1的浮点数
            double r = color.R / 255.0, g = color.G / 255.0, b = color.B / 255.0;

            // WCAG标准的伽马校正（修正人眼对暗色调的感知）
            r = r <= 0.03928 ? r / 12.92 : Math.Pow((r + 0.055) / 1.055, 2.4);
            g = g <= 0.03928 ? g / 12.92 : Math.Pow((g + 0.055) / 1.055, 2.4);
            b = b <= 0.03928 ? b / 12.92 : Math.Pow((b + 0.055) / 1.055, 2.4);

            // 计算相对亮度（WCAG标准公式）
            double relativeLuminance = 0.2126 * r + 0.7152 * g + 0.0722 * b;
            // 阈值越低，越难判定为浅色（需背景更亮才会显示浅色前景）
            return relativeLuminance > 0.5;
        }

        #region 生成色卡

        /// <summary>
        /// 生成色卡
        /// </summary>
        /// <param name="color">基础色</param>
        public static List<Color> Generate(this Color color)
        {
            var hsv = color.ToHSV();
            var patterns = new List<Color>(lightColorCount + darkColorCount);
            for (int i = lightColorCount; i > 0; i--) patterns.Add(GenerateColor(hsv, i, true));
            patterns.Add(color);
            for (int i = 1; i <= darkColorCount; i++) patterns.Add(GenerateColor(hsv, i, false));
            return patterns;
        }
        /// <summary>
        /// 生成暗色色卡
        /// </summary>
        /// <param name="color">基础色</param>
        public static List<Color> GenerateDark(this Color color) => GenerateDark(color, Color.FromArgb(20, 20, 20));
        /// <summary>
        /// 生成暗色色卡
        /// </summary>
        /// <param name="color">基础色</param>
        /// <param name="backgroundColor">背景色</param>
        public static List<Color> GenerateDark(this Color color, string backgroundColor) => GenerateDark(color, backgroundColor.ToColor());
        /// <summary>
        /// 生成暗色色卡
        /// </summary>
        /// <param name="color">基础色</param>
        /// <param name="bgColor">背景色</param>
        public static List<Color> GenerateDark(this Color color, Color bgColor)
        {
            var tmp = Generate(color);
            var patterns = new List<Color>(tmp.Count);
            foreach (var item in DarkColorMap) patterns.Add(Mix(bgColor, tmp[item[0]], item[1]));
            return patterns;
        }

        /// <summary>
        /// 根据当前色彩模式生成色卡
        /// </summary>
        /// <param name="primaryColor">基础色</param>
        public static List<Color> GenerateColors(this Color primaryColor)
        {
            if (Config.Mode == TMode.Light) return Generate(primaryColor);
            else return GenerateDark(primaryColor);
        }

        /// <summary>
        /// 生成色卡
        /// </summary>
        /// <param name="hsv">色调/饱和度/亮度</param>
        /// <param name="i">序号</param>
        /// <param name="isLight">是否浅色</param>
        public static Color GenerateColor(HSV hsv, int i, bool isLight) => HSVToColor(getHue(hsv, i, isLight), getSaturation(hsv, i, isLight), getValue(hsv, i, isLight));

        static int hueStep = 2;
        static int darkColorCount = 4, lightColorCount = 5;
        static float saturationStep = 0.16F, saturationStep2 = 0.05F;
        static float brightnessStep1 = 0.05F, brightnessStep2 = 0.15F;
        static readonly List<int[]> DarkColorMap = new List<int[]>
        {
            new int[]{ 7, 15 },
            new int[]{ 6, 25 },
            new int[]{ 5, 30 },
            new int[]{ 5, 45 },
            new int[]{ 5, 65 },
            new int[]{ 5, 85 },
            new int[]{ 4, 90 },
            new int[]{ 3, 95 },
            new int[]{ 2, 97 },
            new int[]{ 1, 98 }
        };

        /// <summary>
        /// 计算色相
        /// </summary>
        /// <param name="hsv">色调/饱和度/亮度</param>
        /// <param name="i">序号</param>
        /// <param name="isLight">是否浅色</param>
        public static float getHue(HSV hsv, int i, bool isLight)
        {
            float hue, h = (float)Math.Round(hsv.h);
            if (h >= 60 && h <= 240) hue = isLight ? h - hueStep * i : h + hueStep * i;
            else hue = isLight ? h + hueStep * i : h - hueStep * i;
            if (hue < 0) hue += 360F;
            else if (hue >= 360) hue -= 360F;
            return hue;
        }

        /// <summary>
        /// 计算饱和度
        /// </summary>
        /// <param name="hsv">色调/饱和度/亮度</param>
        /// <param name="i">序号</param>
        /// <param name="isLight">是否浅色</param>
        public static float getSaturation(HSV hsv, int i, bool isLight)
        {
            // grey color don't change saturation
            if (hsv.h == 0 && hsv.s == 0) return hsv.s;
            float saturation;
            if (isLight) saturation = hsv.s - saturationStep * i;
            else if (i == darkColorCount) saturation = hsv.s + saturationStep;
            else saturation = hsv.s + saturationStep2 * i;
            if (saturation > 1) saturation = 1;
            if (isLight && i == lightColorCount && saturation > 0.1) saturation = 0.1F;
            if (saturation < 0.06) saturation = 0.06F;
            return (float)Math.Round(saturation, 2);
        }

        /// <summary>
        /// 计算明度
        /// </summary>
        /// <param name="hsv">色调/饱和度/亮度</param>
        /// <param name="i">序号</param>
        /// <param name="isLight">是否浅色</param>
        public static float getValue(HSV hsv, int i, bool isLight)
        {
            float value;
            if (isLight) value = hsv.v + brightnessStep1 * i;
            else value = hsv.v - brightnessStep2 * i;
            value = Math.Max(0F, Math.Min(1F, value));
            return (float)Math.Round(value, 2);
        }

        /// <summary>
        /// 颜色混合
        /// </summary>
        /// <param name="rgb1">基础色</param>
        /// <param name="rgb2">叠加色</param>
        /// <param name="amount">叠加比例（0-100）</param>
        static Color Mix(Color rgb1, Color rgb2, int amount)
        {
            float p = amount / 100F;
            return Color.FromArgb((int)Math.Round((rgb2.R - rgb1.R) * p + rgb1.R), (int)Math.Round((rgb2.G - rgb1.G) * p + rgb1.G), (int)Math.Round((rgb2.B - rgb1.B) * p + rgb1.B));
        }

        #endregion

        #region 颜色转换

        #region HSV

        /// <summary>
        /// 颜色转HSV
        /// </summary>
        public static HSV ToHSV(this Color color)
        {
            float min = Math.Min(Math.Min(color.R, color.G), color.B) / 255F, max = Math.Max(Math.Max(color.R, color.G), color.B) / 255F;
            return new HSV(color.GetHue(), max == 0F ? 0F : (max - min) / max, max);
        }

        /// <summary>
        /// HSV转颜色
        /// </summary>
        public static Color HSVToColor(this HSV hsv, float alpha = 1)
        {
            return HSVToColor(hsv.h, hsv.s, hsv.v, alpha);
        }

        /// <summary>
        /// HSV转颜色
        /// </summary>
        /// <param name="hue">色相</param>
        /// <param name="saturation">饱和度</param>
        /// <param name="value">明度</param>
        /// <param name="alpha">透明度</param>
        public static Color HSVToColor(float hue, float saturation, float value, float alpha = 1)
        {
            int hi = Convert.ToInt32(Math.Floor(hue / 60)) % 6;
            float f = hue / 60F - (float)Math.Floor(hue / 60D);

            float v = value;
            float p = value * (1 - saturation);
            float q = value * (1 - f * saturation);
            float t = value * (1 - (1 - f) * saturation);

            if (hi == 0)
                return rgba(v, t, p, alpha);
            if (hi == 1)
                return rgba(q, v, p, alpha);
            if (hi == 2)
                return rgba(p, v, t, alpha);
            if (hi == 3)
                return rgba(p, q, v, alpha);
            if (hi == 4)
                return rgba(t, p, v, alpha);

            return rgba(v, p, q, alpha);
        }

        #endregion

        #region HSL

        /// <summary>
        /// 颜色转HSL
        /// </summary>
        public static HSL ToHSL(this Color color)
        {
            float min = Math.Min(Math.Min(color.R, color.G), color.B) / 255F, max = Math.Max(Math.Max(color.R, color.G), color.B) / 255F;

            float lightness = (max + min) / 2F;

            if (lightness == 0F || min == max)
            {
                return new HSL(color.GetHue(), 0F, lightness);
            }
            else if (lightness > 0F && lightness <= 0.5F)
            {
                return new HSL(color.GetHue(), (max - min) / (max + min), lightness);
            }

            return new HSL(color.GetHue(), (max - min) / (2F - (max + min)), lightness);
        }

        /// <summary>
        /// HSL转颜色
        /// </summary>
        public static Color HSLToColor(this HSL hsl, float alpha = 1)
        {
            return HSLToColor(hsl.h, hsl.s, hsl.l, alpha);
        }

        /// <summary>
        /// HSL转颜色
        /// </summary>
        /// <param name="hue">色相</param>
        /// <param name="saturation">饱和度</param>
        /// <param name="lightness">亮度</param>
        /// <param name="alpha">透明度</param>
        public static Color HSLToColor(float hue, float saturation, float lightness, float alpha = 1)
        {
            float _saturation = saturation;
            float _lightness = lightness;
            float c = (1 - Math.Abs(2 * _lightness - 1)) * _saturation;
            float _hue = (((hue % 360F) + 360F) % 360F) / 60F;
            float x = c * (1 - Math.Abs(_hue % 2 - 1));
            float r = 0, g = 0, b = 0;
            if (_hue >= 0 && _hue < 1)
            {
                r = c;
                g = x;
                b = 0;
            }
            else if (_hue >= 1 && _hue <= 2)
            {
                r = x;
                g = c;
                b = 0;
            }
            else if (_hue >= 2 && _hue <= 3)
            {
                r = 0;
                g = c;
                b = x;
            }
            else if (_hue > 3 && _hue <= 4)
            {
                r = 0;
                g = x;
                b = c;
            }
            else if (_hue > 4 && _hue <= 5)
            {
                r = x;
                g = 0;
                b = c;
            }
            else if (_hue > 5 && _hue <= 6)
            {
                r = c;
                g = 0;
                b = x;
            }
            var m = _lightness - c / 2;
            return rgba(Math.Abs(r + m), Math.Abs(g + m), Math.Abs(b + m), alpha);
        }

        #endregion

        /// <summary>
        /// 通过整型 RGB 与透明度生成颜色
        /// </summary>
        /// <param name="r">红色通道（0-255）</param>
        /// <param name="g">绿色通道（0-255）</param>
        /// <param name="b">蓝色通道（0-255）</param>
        /// <param name="a">透明度（0-1）</param>
        public static Color rgba(int r, int g, int b, float a = 1) => Color.FromArgb((int)Math.Round(255F * rgbfloat(a)), rgbbyte(r), rgbbyte(g), rgbbyte(b));

        /// <summary>
        /// 调整颜色透明度
        /// </summary>
        /// <param name="color">基础色</param>
        /// <param name="a">透明度（0-1）</param>
        public static Color rgba(this Color color, float a = 1) => rgba(color.R, color.G, color.B, rgbfloat(a));

        /// <summary>
        /// 通过浮点 RGB 与透明度生成颜色
        /// </summary>
        /// <param name="r">红色通道（0-1）</param>
        /// <param name="g">绿色通道（0-1）</param>
        /// <param name="b">蓝色通道（0-1）</param>
        /// <param name="a">透明度（0-1）</param>
        public static Color rgba(float r, float g, float b, float a = 1) => Color.FromArgb((int)Math.Round(255F * rgbfloat(a)), (int)Math.Round(255F * rgbfloat(r)), (int)Math.Round(255F * rgbfloat(g)), (int)Math.Round(255F * rgbfloat(b)));

        /// <summary>
        /// 将浮点数限制在 0-1 范围内
        /// </summary>
        /// <param name="r">浮点值</param>
        public static float rgbfloat(float r)
        {
            if (r < 0) return 0F;
            else if (r > 1) return 1F;
            else return r;
        }

        /// <summary>
        /// 将整数限制在 0-255 范围内
        /// </summary>
        /// <param name="r">字节值</param>
        public static int rgbbyte(int r)
        {
            if (r < 0) return 0;
            else if (r > 255) return 255;
            else return r;
        }


        /// <summary>
        /// 字符串转颜色（支持 rgba/rgb/hsl/16进制 格式）
        /// </summary>
        /// <param name="str">颜色字符串</param>
        public static Color ToColor(this string? str)
        {
            if (str == null) return Color.Black;
            try
            {
                str = str.Trim();
                if (str.StartsWith("rgba"))
                {
                    str = str.Substring(4).Trim().TrimStart('(').TrimEnd(')');
                    var arr = str.Split(new string[] { " , ", ", ", "," }, StringSplitOptions.RemoveEmptyEntries);
                    if (arr.Length == 4 && int.TryParse(arr[0], out int r) && int.TryParse(arr[1], out int g) && int.TryParse(arr[2], out int b) && float.TryParse(arr[3], out float a)) return rgba(r, g, b, a);
                }
                else if (str.StartsWith("rgb"))
                {
                    str = str.Substring(3).Trim().TrimStart('(').TrimEnd(')');
                    var arr = str.Split(new string[] { " , ", ", ", "," }, StringSplitOptions.RemoveEmptyEntries);
                    if (arr.Length == 3 && int.TryParse(arr[0], out int r) && int.TryParse(arr[1], out int g) && int.TryParse(arr[2], out int b)) return Color.FromArgb(rgbbyte(r), rgbbyte(g), rgbbyte(b));
                }
                else if (str.StartsWith("hsl"))
                {
                    if (TryParseHSL(str, out var hsl)) return hsl!.Value;
                }
                else if (str.Length > 5)
                {
                    if (str.StartsWith("#")) str = str.Substring(1);
                    if (str.Length == 6) return Color.FromArgb(rgbbyte(str.Substring(0, 2).HexToInt()), rgbbyte(str.Substring(2, 2).HexToInt()), rgbbyte(str.Substring(4, 2).HexToInt()));
                    else if (str.Length == 8) return Color.FromArgb(rgbbyte(str.Substring(6, 2).HexToInt()), rgbbyte(str.Substring(0, 2).HexToInt()), rgbbyte(str.Substring(2, 2).HexToInt()), rgbbyte(str.Substring(4, 2).HexToInt()));
                }
                else if (str.Length > 2)
                {
                    if (str.StartsWith("#")) str = str.Substring(1);
                    return Color.FromArgb(rgbbyte(str[0].ToString().HexToInt() * 17), rgbbyte(str[1].ToString().HexToInt() * 17), rgbbyte(str[2].ToString().HexToInt() * 17));
                }
            }
            catch
            {
            }
            return Color.Black;
        }

        /// <summary>
        /// 解析 hsl()/hsla() 颜色字符串
        /// </summary>
        /// <param name="str">例如 hsl(0 100% 63%)、hsl(0, 100%, 63%)、hsl(0 100% 63% / 0.5)、hsla(0, 100%, 63%, 0.5)</param>
        /// <param name="color">解析结果</param>
        static bool TryParseHSL(string str, out Color? color)
        {
            str = str.Substring(3).Trim().TrimStart('(').TrimEnd(')');
            float alpha = 1F;
            int slash = str.IndexOf('/');
            if (slash >= 0)
            {
                if (!TryParseRatio(str.Substring(slash + 1), out alpha))
                {
                    color = null;
                    return false;
                }
                str = str.Substring(0, slash).Trim();
            }
            var arr = str.Split(new string[] { " ", " , ", ", ", "," }, StringSplitOptions.RemoveEmptyEntries);
            if (arr.Length < 3)
            {
                color = null;
                return false;
            }
            if (TryParseHue(arr[0], out float hue) && TryParseRatio(arr[1], out float saturation) && TryParseRatio(arr[2], out float lightness))
            {
                if (slash < 0 && arr.Length > 3 && !TryParseRatio(arr[3], out alpha))
                {
                    color = null;
                    return false;
                }
                hue = ((hue % 360F) + 360F) % 360F;
                color = HSLToColor(hue, rgbfloat(saturation), rgbfloat(lightness), rgbfloat(alpha));
                return true;
            }
            color = null;
            return false;
        }

        /// <summary>
        /// 解析色相（支持 deg/grad/rad/turn 单位，默认角度）
        /// </summary>
        /// <param name="str">色相字符串</param>
        /// <param name="hue">色相（角度）</param>
        static bool TryParseHue(string str, out float hue)
        {
            hue = 0F;
            str = str.Trim();
            if (str.Length == 0) return false;
            float scale = 1F;
            if (str.EndsWith("turn", StringComparison.OrdinalIgnoreCase)) { str = str.Substring(0, str.Length - 4); scale = 360F; }
            else if (str.EndsWith("grad", StringComparison.OrdinalIgnoreCase)) { str = str.Substring(0, str.Length - 4); scale = 0.9F; }
            else if (str.EndsWith("rad", StringComparison.OrdinalIgnoreCase)) { str = str.Substring(0, str.Length - 3); scale = 180F / (float)Math.PI; }
            else if (str.EndsWith("deg", StringComparison.OrdinalIgnoreCase)) { str = str.Substring(0, str.Length - 3); }
            if (!float.TryParse(str.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value)) return false;
            hue = value * scale;
            return true;
        }

        /// <summary>
        /// 解析百分比/比例值（100% 或 100 或 1 均表示满值）
        /// </summary>
        /// <param name="str">数值字符串</param>
        /// <param name="ratio">结果（0-1）</param>
        static bool TryParseRatio(string str, out float ratio)
        {
            ratio = 0F;
            str = str.Trim();
            if (str.Length == 0) return false;
            bool percent = str.EndsWith("%");
            if (percent) str = str.Substring(0, str.Length - 1);
            if (!float.TryParse(str.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value)) return false;
            if (percent || value > 1F) value /= 100F;
            ratio = value < 0F ? 0F : (value > 1F ? 1F : value);
            return true;
        }

        /// <summary>
        /// 颜色：RGB转成16进制
        /// </summary>
        /// <returns></returns>
        public static string ToHex(this Color color)
        {
            if (color.A == 255) return string.Format("{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B);
            return string.Format("{0:X2}{1:X2}{2:X2}{3:X2}", color.R, color.G, color.B, color.A);
        }

        /// <summary>
        /// 16进制字符串转整型
        /// </summary>
        /// <param name="str">16进制字符串</param>
        static int HexToInt(this string str) => int.Parse(str, System.Globalization.NumberStyles.AllowHexSpecifier);

        #endregion

        /// <summary>
        /// 颜色混合
        /// </summary>
        /// <param name="baseColor">基础色</param>
        /// <param name="alpha">叠加色透明度</param>
        /// <param name="overlay">叠加色</param>
        /// <returns>混合后颜色</returns>
        public static Color BlendColors(this Color baseColor, int alpha, Color overlay) => BlendColors(baseColor, Helper.ToColor(alpha, overlay));

        /// <summary>
        /// 颜色混合
        /// </summary>
        /// <param name="baseColor">基础色</param>
        /// <param name="alpha">叠加色透明度</param>
        /// <param name="overlay">叠加色</param>
        /// <returns>混合后颜色</returns>
        public static Color BlendColors(this Color baseColor, float alpha, Color overlay) => BlendColors(baseColor, Helper.ToColorN(alpha, overlay));

        /// <summary>
        /// 颜色混合
        /// </summary>
        /// <param name="baseColor">基础色</param>
        /// <param name="overlay">叠加色</param>
        /// <returns>混合后颜色</returns>
        public static Color BlendColors(this Color baseColor, Color overlay)
        {
            int baseAlpha = baseColor.A, overlayAlpha = overlay.A, alpha = rgbbyte(overlayAlpha + (baseAlpha * (255 - overlayAlpha) / 255));
            if (alpha == 0) return Color.Transparent;
            else
            {
                if (baseColor.R == overlay.R && baseColor.G == overlay.G && baseColor.B == overlay.B && baseColor.R == baseColor.G && baseColor.G == baseColor.B)
                {
                    int tmp = rgbbyte((overlay.R * overlayAlpha + baseColor.R * baseAlpha * (255 - overlayAlpha) / 255) / alpha);
                    return Color.FromArgb(alpha, tmp, tmp, tmp);
                }
                int r = rgbbyte((overlay.R * overlayAlpha + baseColor.R * baseAlpha * (255 - overlayAlpha) / 255) / alpha),
                    g = rgbbyte((overlay.G * overlayAlpha + baseColor.G * baseAlpha * (255 - overlayAlpha) / 255) / alpha),
                    b = rgbbyte((overlay.B * overlayAlpha + baseColor.B * baseAlpha * (255 - overlayAlpha) / 255) / alpha);
                return Color.FromArgb(alpha, r, g, b);
            }
        }
    }

    public enum Colour
    {
        #region 品牌色

        /// <summary>
        /// 品牌色
        /// </summary>
        Primary,

        /// <summary>
        /// 文本颜色
        /// </summary>
        PrimaryColor,

        /// <summary>
        /// 主色悬浮态（按钮、开关、复选框）
        /// </summary>
        PrimaryHover,

        /// <summary>
        /// 主色激活态（按钮动画）
        /// </summary>
        PrimaryActive,

        /// <summary>
        /// 主色背景色（按钮底部、下拉激活、文本框激活、菜单激活）
        /// </summary>
        PrimaryBg,

        /// <summary>
        /// 主色背景悬浮态
        /// </summary>
        PrimaryBgHover,

        /// <summary>
        /// 主色的描边色
        /// </summary>
        PrimaryBorder,

        /// <summary>
        /// 主色描边色悬浮态
        /// </summary>
        PrimaryBorderHover,

        #endregion

        #region 成功色

        /// <summary>
        /// 成功色
        /// </summary>
        Success,

        /// <summary>
        /// 文本颜色
        /// </summary>
        SuccessColor,

        /// <summary>
        /// 成功色的背景颜色
        /// </summary>
        SuccessBg,

        /// <summary>
        /// 成功色的描边色
        /// </summary>
        SuccessBorder,

        /// <summary>
        /// 成功色的悬浮态
        /// </summary>
        SuccessHover,

        /// <summary>
        /// 成功色的激活态
        /// </summary>
        SuccessActive,

        #endregion

        #region 警戒色

        /// <summary>
        /// 警戒色
        /// </summary>
        Warning,

        /// <summary>
        /// 文本颜色
        /// </summary>
        WarningColor,

        /// <summary>
        /// 警戒色的背景颜色
        /// </summary>
        WarningBg,

        /// <summary>
        /// 警戒色的描边色
        /// </summary>
        WarningBorder,

        /// <summary>
        /// 警戒色的悬浮态
        /// </summary>
        WarningHover,

        /// <summary>
        /// 警戒色的激活态
        /// </summary>
        WarningActive,

        #endregion

        #region 错误色

        /// <summary>
        /// 错误色
        /// </summary>
        Error,

        /// <summary>
        /// 文本颜色
        /// </summary>
        ErrorColor,

        /// <summary>
        /// 警戒色的背景颜色（按钮底部）
        /// </summary>
        ErrorBg,

        /// <summary>
        /// 警戒色的描边色
        /// </summary>
        ErrorBorder,

        /// <summary>
        /// 错误色的悬浮态
        /// </summary>
        ErrorHover,

        /// <summary>
        /// 错误色的激活态
        /// </summary>
        ErrorActive,

        #endregion

        #region 信息色

        /// <summary>
        /// 信息色
        /// </summary>
        Info,

        /// <summary>
        /// 文本颜色
        /// </summary>
        InfoColor,

        /// <summary>
        /// 信息色的背景颜色（按钮底部）
        /// </summary>
        InfoBg,

        /// <summary>
        /// 信息色的描边色
        /// </summary>
        InfoBorder,

        /// <summary>
        /// 信息色的悬浮态
        /// </summary>
        InfoHover,

        /// <summary>
        /// 信息色的激活态
        /// </summary>
        InfoActive,

        #endregion

        /// <summary>
        /// 默认背景色（按钮底部）
        /// </summary>
        DefaultBg,
        /// <summary>
        /// 默认文本色
        /// </summary>
        DefaultColor,
        /// <summary>
        /// 默认描边色
        /// </summary>
        DefaultBorder,

        /// <summary>
        /// 标签默认背景色
        /// </summary>
        TagDefaultBg,
        /// <summary>
        /// 标签默认文本色
        /// </summary>
        TagDefaultColor,

        #region 中性色

        /// <summary>
        /// 基础文本色
        /// </summary>
        TextBase,

        /// <summary>
        /// 一级文本色（菜单颜色、非激活下颜色、小清除按钮悬浮态）
        /// </summary>
        Text,

        /// <summary>
        /// 二级文本色
        /// </summary>
        TextSecondary,

        /// <summary>
        /// 三级文本色（小清除按钮）
        /// </summary>
        TextTertiary,

        /// <summary>
        /// 四级文本色（禁用色）
        /// </summary>
        TextQuaternary,

        /// <summary>
        /// 基础背景色
        /// </summary>
        BgBase,

        /// <summary>
        /// 组件的容器背景色 例如：默认按钮、输入框等。务必不要将其与 `colorBgElevated` 混淆。
        /// </summary>
        BgContainer,

        /// <summary>
        /// 浮层容器背景色，在暗色模式下该 token 的色值会比 `colorBgContainer` 要亮一些。例如：模态框、弹出框、菜单等。
        /// </summary>
        BgElevated,

        /// <summary>
        /// 该色用于页面整体布局的背景色，只有需要在页面中处于 B1 的视觉层级时才会使用该 token，其他用法都是错误的
        /// </summary>
        BgLayout,

        /// <summary>
        /// 一级填充色
        /// </summary>
        Fill,

        /// <summary>
        /// 二级填充色（分页悬浮态、菜单悬浮态）
        /// </summary>
        FillSecondary,

        /// <summary>
        /// 三级填充色（下拉悬浮态）
        /// </summary>
        FillTertiary,

        /// <summary>
        /// 四级填充色（幽灵按钮底部）
        /// </summary>
        FillQuaternary,

        /// <summary>
        /// 边框颜色
        /// </summary>
        BorderColor,
        /// <summary>
        /// 二级边框色
        /// </summary>
        BorderSecondary,

        /// <summary>
        /// 禁用边框颜色
        /// </summary>
        BorderColorDisable,

        #endregion

        /// <summary>
        /// 用于作为分割线的颜色，此颜色和 BorderSecondary 的颜色一致，但是用的是透明色
        /// </summary>
        Split,

        /// <summary>
        /// 选项悬浮态背景颜色
        /// </summary>
        HoverBg,

        /// <summary>
        /// 选项悬浮态文本颜色
        /// </summary>
        HoverColor,

        /// <summary>
        /// 滑块手柄禁用色
        /// </summary>
        SliderHandleColorDisabled,

        /// <summary>
        /// Tooltip 的前景色
        /// </summary>
        TextSpotlight,

        /// <summary>
        /// Tooltip 的背景色
        /// </summary>
        BgSpotlight,

        /// <summary>
        /// 开关手柄背景
        /// </summary>
        SwitchHandleBg,

        /// <summary>
        /// 表格表头背景色
        /// </summary>
        TableHeaderBg,

        /// <summary>
        /// 表格表头文本色
        /// </summary>
        TableHeaderColor
    }

    public class HSL
    {
        /// <summary>
        /// HSL 构造函数
        /// </summary>
        /// <param name="hue">色相</param>
        /// <param name="saturation">饱和度</param>
        /// <param name="lightness">亮度</param>
        public HSL(float hue, float saturation, float lightness)
        {
            h = hue;
            s = saturation;
            l = lightness;
        }
        /// <summary>
        /// HSL 默认构造函数
        /// </summary>
        public HSL() { }
        /// <summary>
        /// 色相 取值范围为[0,360]
        /// </summary>
        public float h { get; set; }
        /// <summary>
        /// 饱和度 取值范围为[0,100]，表示颜色的深浅程度
        /// </summary>
        public float s { get; set; }
        /// <summary>
        /// 亮度 取值范围为[0,100]，表示颜色的明暗程度
        /// </summary>
        public float l { get; set; }
    }
    public class HSV
    {
        /// <summary>
        /// HSV 构造函数
        /// </summary>
        /// <param name="hue">色相</param>
        /// <param name="saturation">饱和度</param>
        /// <param name="value">明度</param>
        public HSV(float hue, float saturation, float value)
        {
            h = hue;
            s = saturation;
            v = value;
        }
        /// <summary>
        /// HSV 默认构造函数
        /// </summary>
        public HSV() { }
        /// <summary>
        /// 色相
        /// </summary>
        public float h { get; set; }
        /// <summary>
        /// 饱和度
        /// </summary>
        public float s { get; set; }
        /// <summary>
        /// 明度
        /// </summary>
        public float v { get; set; }
    }
}