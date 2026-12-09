// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AntdUI
{
    internal class LayeredFormMask : ILayeredFormOpacity
    {
        int Radius = 0, Bor = 0;
        bool HasBor = false;
        Form owner;
        Form? form;
        Control? control;
        public LayeredFormMask(Form _owner) : base(240)
        {
            owner = _owner;
            SetDpi(_owner);
            HasBor = owner.FormFrame(out Radius, out Bor);
            if (owner is Window window)
            {
                SetSize(window.Size);
                SetLocation(window.Location);
            }
            else
            {
                SetSize(owner.Size);
                SetLocation(owner.Location);
            }
            Bounds = TargetRect;
        }
        public LayeredFormMask(Form _owner, Control _control) : base(240)
        {
            owner = _owner;
            control = _control;
            SetDpi(_owner, _control);
            var point = _control.PointToScreen(Point.Empty);
            SetSize(_control.Size);
            SetLocation(point);
            Bounds = TargetRect;
            if (_control is IControl icontrol) RenderRegion = () => icontrol.RenderRegion;
        }

        public LayeredFormMask SetForm(Form _form)
        {
            form = _form;
            return this;
        }

        public override string name => "Mask";
        Func<GraphicsPath>? RenderRegion;

        protected override void WndProc(ref System.Windows.Forms.Message m)
        {
            // 关闭动画期间，让鼠标点击穿透到下方窗口
            if (isClosing && m.Msg == 0x84) // WM_NCHITTEST
            {
                m.Result = new IntPtr(-1); // HTTRANSPARENT
                return;
            }
            try
            {
                base.WndProc(ref m);
            }
            catch { }
        }

        Control[]? list;
        protected override void OnLoad(EventArgs e)
        {
            if (control == null)
            {
                if (owner is Window window)
                {
                    SetSize(window.Size);
                    SetLocation(window.Location);
                }
                else
                {
                    SetSize(owner.Size);
                    SetLocation(owner.Location);
                }
                Bounds = TargetRect;
                owner.VisibleChanged += Parent_VisibleChanged;
            }
            else
            {
                var point = control.PointToScreen(Point.Empty);
                SetLocation(point);
                SetSize(control.Size);
                Bounds = TargetRect;
                var tmps = control.FindPARENTs();
                list = tmps.ToArray();
                foreach (var control in list)
                {
                    if (control is TabPage page) page.ShowedChanged += Parent_VisibleChanged;
                    control.VisibleChanged += Parent_VisibleChanged;
                    control.Disposed += Parent_Disposed;
                }
            }
            owner.LocationChanged += Parent_LocationChanged;
            owner.SizeChanged += Parent_SizeChanged;
            LoadVisible();
            base.OnLoad(e);
        }

        private void Parent_Disposed(object? sender, EventArgs e) => IClose();
        private void Parent_VisibleChanged(object? sender, EventArgs e) => LoadVisible();
        private void Parent_LocationChanged(object? sender, EventArgs e)
        {
            if (control == null)
            {
                if (owner is Window window)
                {
                    SetLocation(window.Location);
                    Location = window.Location;
                }
                else
                {
                    SetLocation(owner.Location);
                    Location = owner.Location;
                }
            }
            else
            {
                var point = control.PointToScreen(Point.Empty);
                SetLocation(point);
                Location = point;
            }
            PrintCache();
        }
        private void Parent_SizeChanged(object? sender, EventArgs e)
        {
            if (control == null)
            {
                if (owner is Window window)
                {
                    SetSize(window.Size);
                    SetLocation(window.Location);
                }
                else
                {
                    SetSize(owner.Size);
                    SetLocation(owner.Location);
                }
            }
            else
            {
                var point = control.PointToScreen(Point.Empty);
                SetLocation(point);
                SetSize(control.Size);
            }
            Bounds = TargetRect;
            RetireBitmap(ref temp);
            Print();
        }

        bool visible = false;
        void LoadVisible()
        {
            var tmp = GetVisible();
            if (visible == tmp) return;
            visible = tmp;
            RetireBitmap(ref temp);
            Print();
        }
        bool GetVisible()
        {
            if (list == null) return owner.Visible;
            else
            {
                foreach (var control in list)
                {
                    if (control is TabPage page)
                    {
                        if (!page.Showed) return false;
                    }
                    else if (!control.Visible) return false;
                }
                return true;
            }
        }

        public override void IClosing()
        {
            base.IClosing();
            Session?.BeginClose();
        }

        protected override void Dispose(bool disposing)
        {
            StopRender();
            animateConfig.Dispose();
            Session?.BeginClose();
            if (list == null) owner.VisibleChanged -= Parent_VisibleChanged;
            else
            {
                foreach (var control in list)
                {
                    control.Disposed -= Parent_Disposed;
                    control.VisibleChanged -= Parent_VisibleChanged;
                    if (control is TabPage page) page.ShowedChanged -= Parent_VisibleChanged;
                }
            }
            owner.LocationChanged -= Parent_LocationChanged;
            owner.SizeChanged -= Parent_SizeChanged;
            RetireBitmap(ref temp);
            base.Dispose(disposing);
        }

        Bitmap? temp;
        public override Bitmap? PrintBit()
        {
            // 释放过程中不再产出帧
            if (IsDisposed || Disposing) return null;
            Rectangle rect_read = TargetRectXY, rect = HasBor ? new Rectangle(Bor, 0, rect_read.Width - Bor * 2, rect_read.Height - Bor) : rect_read;
            var src = temp;
            if (src == null || (src.Width != rect_read.Width || src.Height != rect_read.Height))
            {
                // 先完整画好再发布，避免其它线程看到半成品
                var bmp = new Bitmap(rect_read.Width, rect_read.Height);
                if (visible)
                {
                    using (var g = Graphics.FromImage(bmp).High(Dpi))
                    {
                        using (var brush = new SolidBrush(Color.FromArgb(115, 0, 0, 0)))
                        {
                            if (RenderRegion == null)
                            {
                                if (Radius > 0)
                                {
                                    using (var path = rect.RoundPath(Radius))
                                    {
                                        g.Fill(brush, path);
                                    }
                                }
                                else g.Fill(brush, rect);
                            }
                            else
                            {
                                using (var path = RenderRegion())
                                {
                                    g.Fill(brush, path);
                                }
                            }
                        }
                    }
                }
                var old = temp;
                temp = src = bmp;
                RetireBitmap(old);
            }
            if (src == null) return null;
            return new Bitmap(src);
        }

        #region 点击关闭

        /// <summary>
        /// 只认遮罩自己开始的按下，且打开动画已结束才允许关闭
        /// </summary>
        /// <remarks>
        /// 打开弹窗的那一次点击/触摸会留下一条抬起消息落在刚显示的遮罩上，
        /// 用 Click 收尾会让弹窗刚显示就被关掉。
        /// </remarks>
        bool maskDown;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !IsLoad) maskDown = true;
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            bool down = maskDown;
            maskDown = false;
            base.OnMouseUp(e);
            if (!down || e.Button != MouseButtons.Left || form == null) return;
            try
            {
                form.Close();
            }
            catch { }
            IClose();
        }

        #endregion
    }

    public interface FormNoBar
    {
    }
}