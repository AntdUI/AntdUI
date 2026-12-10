// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;

namespace AntdUI
{
    /// <summary>选择十字线变化事件。</summary>
    public class AxisSelectionEventArgs : EventArgs
    {
        public AxisSelectionEventArgs(double x, double y, bool changedX, bool changedY, bool finished)
        {
            X = x;
            Y = y;
            ChangedX = changedX;
            ChangedY = changedY;
            Finished = finished;
        }

        /// <summary>当前 X（真实数据值）。</summary>
        public double X { get; private set; }

        /// <summary>当前 Y（真实数据值）。</summary>
        public double Y { get; private set; }

        /// <summary>X 是否变了。</summary>
        public bool ChangedX { get; private set; }

        /// <summary>Y 是否变了。</summary>
        public bool ChangedY { get; private set; }

        /// <summary>是否已经松手（拖拽结束）。</summary>
        public bool Finished { get; private set; }
    }

    /// <summary>点选到系列数据点的事件。</summary>
    public class AxisPickEventArgs : EventArgs
    {
        public AxisPickEventArgs(double x, double y, AxisSeries? series, int pointIndex)
        {
            X = x;
            Y = y;
            Series = series;
            PointIndex = pointIndex;
        }

        /// <summary>点击位置换算出的 X。</summary>
        public double X { get; private set; }

        /// <summary>点击位置换算出的 Y。</summary>
        public double Y { get; private set; }

        /// <summary>命中的系列，null 表示附近没有数据点。</summary>
        public AxisSeries? Series { get; private set; }

        /// <summary>命中的数据点下标，-1 表示没有命中。</summary>
        public int PointIndex { get; private set; }

        /// <summary>是否命中了数据点。</summary>
        public bool HasPoint
        {
            get { return Series != null && PointIndex >= 0; }
        }
    }
}
