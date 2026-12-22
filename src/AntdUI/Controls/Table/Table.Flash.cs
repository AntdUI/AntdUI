// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Drawing;

namespace AntdUI
{
    /// <summary>
    /// 表格焦点行闪烁动画的渲染参数
    /// </summary>
    public sealed class TableFlashFocusArgs
    {
        internal TableFlashFocusArgs(Table table, Canvas canvas, object record, int rowIndex, Rectangle region, int elapsed, int duration, float dpi)
        {
            Table = table;
            Canvas = canvas;
            Record = record;
            RowIndex = rowIndex;
            Rect = region;
            Elapsed = elapsed;
            Duration = duration;
            Dpi = dpi;
            Progress = duration <= 0 ? 1F : Math.Min(1F, Math.Max(0F, elapsed / (float)duration));
        }

        /// <summary>
        /// 表格
        /// </summary>
        public Table Table { get; }

        /// <summary>
        /// 画板对象
        /// </summary>
        public Canvas Canvas { get; }

        /// <summary>
        /// 行数据
        /// </summary>
        public object Record { get; }

        /// <summary>
        /// 行序号
        /// </summary>
        public int RowIndex { get; }

        /// <summary>
        /// 渲染区域（整行区域，与画板当前坐标系一致）
        /// </summary>
        public Rectangle Rect { get; }

        /// <summary>
        /// 已播放时长（毫秒）
        /// </summary>
        public int Elapsed { get; }

        /// <summary>
        /// 总时长（毫秒）
        /// </summary>
        public int Duration { get; }

        /// <summary>
        /// 播放进度 0~1
        /// </summary>
        public float Progress { get; }

        /// <summary>
        /// 当前 DPI 缩放
        /// </summary>
        public float Dpi { get; }
    }

    /// <summary>
    /// 表格焦点行闪烁动画基类
    /// </summary>
    /// <remarks>
    /// 未设置时使用默认背景闪烁；设置 <see cref="Table.RowFlashAnimation"/> 后由绘制类在给定渲染区域和画板上自行绘制。
    /// 表格负责计时与逐帧刷新，动画类只需实现当前帧的绘制；主题色可通过 <see cref="Table.ColorScheme"/> 获取。
    /// </remarks>
    public abstract class TableFlashFocus
    {
        /// <summary>
        /// 帧间隔（毫秒）
        /// </summary>
        public virtual int Interval => 16;

        /// <summary>
        /// 渲染当前帧
        /// </summary>
        /// <param name="e">包含渲染区域 Region 与画板 Canvas 的上下文参数</param>
        public abstract void Paint(TableFlashFocusArgs e);

        #region 辅助

        /// <summary>
        /// 限制在 0~1
        /// </summary>
        protected static float Clamp01(float value) => value < 0F ? 0F : (value > 1F ? 1F : value);

        /// <summary>
        /// 缓出（三次）
        /// </summary>
        protected static float EaseOutCubic(float value)
        {
            value = Clamp01(value);
            float inverse = 1F - value;
            return 1F - inverse * inverse * inverse;
        }

        /// <summary>
        /// 缓入缓出（三次）
        /// </summary>
        protected static float EaseInOutCubic(float value)
        {
            value = Clamp01(value);
            if (value < 0.5F) return 4F * value * value * value;
            float inverse = -2F * value + 2F;
            return 1F - inverse * inverse * inverse / 2F;
        }

        /// <summary>
        /// 从指定进度开始淡出
        /// </summary>
        protected static float FadeOut(float progress, float start)
        {
            progress = Clamp01(progress);
            if (progress <= start) return 1F;
            float range = 1F - Clamp01(start);
            return range <= 0F ? 0F : Clamp01(1F - (progress - start) / range);
        }

        /// <summary>
        /// 呼吸曲线 0~1
        /// </summary>
        protected static float Breath(int elapsed, int speed)
        {
            if (speed <= 0) return 1F;
            return (float)((1D - Math.Cos(elapsed * Math.PI * 2D / speed)) / 2D);
        }

        /// <summary>
        /// 带透明度的颜色
        /// </summary>
        protected static Color Alpha(Color color, float alpha) => Helper.ToColorN(Clamp01(alpha), color);

        /// <summary>
        /// 颜色混合
        /// </summary>
        protected static Color Mix(Color from, Color to, float amount)
        {
            amount = Clamp01(amount);
            return Color.FromArgb(
                (int)(from.A + (to.A - from.A) * amount),
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }

        #endregion
    }
}