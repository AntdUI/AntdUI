// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace AntdUI
{
    internal class LayeredFormModal : Window, IEventListener, LayeredFormAsynLoad
    {
        /// <summary>所属多层级浮层会话（由 ShowDialogMask / FormMask 统一创建并绑定）。</summary>
        internal LayeredWindowSession? Session;

        internal Modal.Config config;
        Size? minSize, maxSize;
        Panel? panel_main;
        private readonly List<Button> navigationButtons = new List<Button>();
        Font fontme;
        int padX, padY, contentPadX, contentPadY, contentPadX2, headerGap, buttonH, iconH, iconGapX;
        bool hasIcon, layoutReady, layingOut;
        Control? contentControl;
        IList<Modal.TextLine>? contentLines;

        public LayeredFormModal(Modal.Config _config, bool istop)
        {
            config = _config;
            isTop = istop;
            hasIcon = config.Icon != TType.None || config.IconCustom != null;
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);
            UpdateStyles();
            config.Layered = this;
            if (config.Content is Modal.UserControl tmp) tmp.Layered = this;

            DisableTheme = true;
            Mode = config.ColorScheme;
            Resizable = config.Resizable;
            if (!config.Resizable) FormBorderStyle = FormBorderStyle.FixedSingle;
            ShowInTaskbar = false;
            var form_tmp = config.Target.FindPARENT();
            if (form_tmp != null && form_tmp.TopMost || (form_tmp is LayeredFormPopover layered && layered.topMost) || (form_tmp is LayeredFormDrawer layeredDrawer && layeredDrawer.topMost) || (form_tmp is LayeredFormTour layeredTour && layeredTour.topMost)) TopMost = true;
            config.Target.SetIcon(this);
            close_button = new ITaskOpacity(nameof(AntdUI.Modal), this);

            #region InitializeComponent

            SuspendLayout();
            int butt_h = (int)Math.Round(config.BtnHeight * Dpi);
            BackColor = Colour.BgElevated.Get(config.ColorScheme, nameof(AntdUI.Modal));
            var font = config.Target.GetFontConfig(config.Font, this);
            if (font == null) fontme = Font;
            else Font = fontme = font;

            ForeColor = Colour.TextBase.Get(config.ColorScheme, nameof(AntdUI.Modal));

            if (butt_h > 0)
            {
                btn_ok = new Button
                {
                    AutoSizeMode = TAutoSize.Width,
                    Dock = DockStyle.Right,
                    Location = new Point(304, 0),
                    Name = "btn_ok",
                    Size = new Size(64, butt_h),
                    TabIndex = 0,
                    Type = config.OkType,
                    Text = config.OkText
                };
                navigationButtons.Add(btn_ok);
                config.OnButtonStyle?.Invoke("OK", btn_ok);
                btn_ok.Click += btn_ok_Click;
                if (config.OkFont != null) btn_ok.Font = config.OkFont;

                if (config.CancelText != null)
                {
                    btn_no = new Button
                    {
                        AutoSizeMode = TAutoSize.Width,
                        BorderWidth = 1F,
                        Dock = DockStyle.Right,
                        Location = new Point(240, 0),
                        Name = "btn_no",
                        Size = new Size(64, butt_h),
                        TabIndex = 1,
                        Text = config.CancelText
                    };
                    config.OnButtonStyle?.Invoke("Cancel", btn_no);
                    btn_no.Click += btn_no_Click;
                    if (config.CancelFont != null) btn_no.Font = config.CancelFont;
                    navigationButtons.Add(btn_no);
                }

                panel_main = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Back = Color.Transparent,
                    Size = new Size(368, butt_h)
                };
                if (btn_no != null) panel_main.Controls.Add(btn_no);
                panel_main.Controls.Add(btn_ok);

                if (config.Btns != null)
                {
                    var btns = new List<Button>(config.Btns.Length);
                    foreach (var btn in config.Btns)
                    {
                        var _btn = new Button
                        {
                            AutoSizeMode = TAutoSize.Width,
                            Dock = DockStyle.Right,
                            Size = new Size(64, butt_h),
                            Name = btn.Name,
                            Text = btn.Text,
                            Type = btn.Type,
                            BackColor = btn.Back,
                            ForeColor = btn.Fore,
                            Tag = btn
                        };
                        config.OnButtonStyle?.Invoke(btn.Name, _btn);
                        panel_main.Controls.Add(_btn);
                        btns.Insert(0, _btn);
                    }
                    navigationButtons.AddRange(btns);
                    foreach (var btn in btns)
                    {
                        btn.BringToFront();
                        btn.Click += (a, b) =>
                        {
                            isclose = false;
                            btn.Loading = true;
                            bool DisableCancel = false;
                            if (config.LoadingDisableCancel && btn_no != null)
                            {
                                btn_no.Enabled = false;
                                DisableCancel = true;
                            }
                            ITask.Run(() =>
                            {
                                bool result = true;
                                try
                                {
                                    if (config.OnBtnsAsync != null) result = config.OnBtnsAsync(btn).Result;
                                    else if (config.OnBtns != null) result = config.OnBtns(btn);
                                }
                                catch (Exception ex) { RaiseCallbackError(ex); result = false; }
                                btn.Loading = false;
                                isclose = true;
                                if (result)
                                {
                                    System.Threading.Thread.Sleep(10);
                                    BeginInvoke(() =>
                                    {
                                        if (IsHandleCreated && !IsDisposed)
                                        {
                                            if (btn.Tag is Modal.Btn btnResult)
                                            {
                                                if (btnResult.DialogResult != DialogResult.None)
                                                {
                                                    CloseModal(btnResult.DialogResult, "Btns");
                                                    return;
                                                }
                                            }
                                            Close();
                                        }
                                    });
                                }
                                else if (DisableCancel && btn_no != null)
                                {
                                    BeginInvoke(() =>
                                    {
                                        if (btn_no.IsHandleCreated && !btn_no.IsDisposed) btn_no.Enabled = true;
                                    });
                                }
                            });
                        };
                    }
                }
                Controls.Add(panel_main);
                if (config.Draggable) panel_main.MouseMove += Window_MouseDown;
            }

            if (config.Keyboard)
            {
                if (btn_no == null) ONESC = () => CloseModal(DialogResult.No, "Cancel");
                else
                {
                    CancelButton = btn_no;
                    if (config.DefaultAcceptButton) AcceptButton = btn_ok;
                }
            }

            #endregion

            bool? windowMax = null;
            Size? screenSize = null;
            rectsContent = this.GDI(g =>
            {
                if (config.MinimumSize.HasValue) minSize = new Size((int)Math.Round(config.MinimumSize.Value.Width * Dpi), (int)Math.Round(config.MinimumSize.Value.Height * Dpi));
                if (config.MaximumSize.HasValue) maxSize = new Size((int)Math.Round(config.MaximumSize.Value.Width * Dpi), (int)Math.Round(config.MaximumSize.Value.Height * Dpi));

                int gap = (int)Math.Round(8F * Dpi), paddingx = (int)Math.Round(config.Padding.Width * Dpi), paddingy = (int)Math.Round(config.Padding.Height * Dpi),
                cpaddingx = (int)Math.Round(config.ContentPadding.Width * Dpi), cpaddingy = (int)Math.Round(config.ContentPadding.Height * Dpi), cpaddingx2 = cpaddingx * 2, cpaddingy2 = cpaddingy * 2,
                w, wp;
                padX = paddingx; padY = paddingy;
                contentPadX = cpaddingx; contentPadY = cpaddingy;
                contentPadX2 = cpaddingx2;
                headerGap = gap; buttonH = butt_h;
                Padding = new Padding(paddingx, paddingy, paddingx, paddingy);
                if (panel_main != null) panel_main.Height = butt_h;

                using (var fontTitle = Font.GetFontBold(1.14F))
                {
                    int icon_size = g.MeasureString(Config.NullText, fontTitle).Height;
                    iconH = icon_size;
                    iconGapX = (int)(icon_size * 0.54F);
                    if (config.Content is Control control)
                    {
                        contentControl = control;
                        Win32.WindowTheme(control, Config.IsDark);
                        Helper.DpiAuto(Dpi, control);
                        HandFitScreen(form_tmp, g, paddingx, paddingy, cpaddingx2, cpaddingy2, gap, butt_h, fontTitle, control, ref windowMax, ref screenSize);
                        w = control.Width + paddingx * 2 + cpaddingx2;
                        wp = control.Width + cpaddingx2;
                        Controls.Add(control);
                        // 内容控件被外部释放时关闭弹窗；句柄已失效时不能再 Close()
                        control.Disposed += (a, b) =>
                        {
                            if (IsDisposed || Disposing || !IsHandleCreated) return;
                            try { Close(); }
                            catch { }
                        };
                        Size = LayContent(g, paddingx, paddingy, cpaddingx, cpaddingy, cpaddingx2, cpaddingy2, gap, butt_h, icon_size, fontTitle, w, ref wp, control.Height);
                        control.Bounds = rectContent;
                        if (config.Resizable)
                        {
                            control.Dock = DockStyle.None;
                            control.Bounds = rectContent;
                            control.BringToFront();
                        }
                    }
                    else
                    {
                        rtext = true;
                        if (config.Content is IList<Modal.TextLine> list)
                        {
                            contentLines = list;
                            w = config.Width.HasValue ? (int)Math.Round(config.Width.Value * Dpi) : AutoWidth(g, icon_size, paddingx, cpaddingx2, list);
                            wp = w - paddingx * 2;
                            // Width 有值时为逻辑宽度（乘 Dpi 换算成物理像素）；为 null 时按内容自适应，
                            // 内容宽度（控件宽度/文本测量值）本身就已是物理像素，这里不再乘 Dpi，避免窗口尺寸二次放大
                            var texts = new List<Rectangle>(list.Count);
                            if (_config.Icon == TType.None && _config.IconCustom == null)
                            {
                                int wwt = wp - cpaddingx2 - (config.CloseIcon ? icon_size : 0);
                                var sizeTitle = g.MeasureText(config.Title, fontTitle, wwt);
                                rectTitle = new Rectangle(paddingx, paddingy, wwt, sizeTitle.Height + gap);

                                int has_y = paddingy + sizeTitle.Height + gap + cpaddingy, h_temp = 0;
                                foreach (var txt in list)
                                {
                                    var sizeContent = g.MeasureText(txt.Text, txt.Font ?? Font, wp - cpaddingx2);
                                    int txt_h = sizeContent.Height + (int)(txt.Gap * Dpi);
                                    texts.Add(new Rectangle(rectTitle.X + cpaddingx, has_y, wp - cpaddingx2, txt_h));
                                    has_y += txt_h;
                                    h_temp += txt_h;
                                }

                                int h = sizeTitle.Height + gap + h_temp + butt_h + cpaddingy2;
                                rectContent = new Rectangle(rectTitle.X + cpaddingx, rectTitle.Bottom + cpaddingy, wp - cpaddingx2, h - butt_h - sizeTitle.Height - gap - cpaddingy2);
                                Size = new Size(w, h + paddingy * 2);
                            }
                            else
                            {
                                int icon_size_x = (int)(icon_size * 0.54F), ww = wp - (icon_size + icon_size_x) - cpaddingx2, h,
                                wwt = ww - (config.CloseIcon ? icon_size : 0);
                                var sizeTitle = g.MeasureText(config.Title, fontTitle, wwt);
                                rectTitle = new Rectangle(paddingx + icon_size + icon_size_x, paddingy, wwt, sizeTitle.Height + gap);
                                rectIcon = new Rectangle(paddingx, rectTitle.Y + (rectTitle.Height - icon_size) / 2, icon_size, icon_size);
                                if (config.UseIconPadding)
                                {
                                    wp = ww + cpaddingx2;
                                    int has_y = paddingy + sizeTitle.Height + gap + cpaddingy, h_temp = 0;
                                    foreach (var txt in list)
                                    {
                                        var sizeContent = g.MeasureText(txt.Text, txt.Font ?? Font, ww);
                                        int txt_h = sizeContent.Height + (int)(txt.Gap * Dpi);
                                        texts.Add(new Rectangle(rectTitle.X + cpaddingx, has_y, ww, txt_h));
                                        has_y += txt_h;
                                        h_temp += txt_h;
                                    }
                                    h = sizeTitle.Height + gap + h_temp + butt_h + cpaddingy2;
                                    rectContent = new Rectangle(rectTitle.X + cpaddingx, rectTitle.Bottom + cpaddingy, ww, h - butt_h - sizeTitle.Height - gap - cpaddingy2);
                                }
                                else
                                {
                                    int has_y = paddingy + sizeTitle.Height + gap + cpaddingy, h_temp = 0;
                                    foreach (var txt in list)
                                    {
                                        var sizeContent = g.MeasureText(txt.Text, txt.Font ?? Font, wp - cpaddingx2);
                                        int txt_h = sizeContent.Height + (int)(txt.Gap * Dpi);
                                        texts.Add(new Rectangle(paddingx + cpaddingx, has_y, wp - cpaddingx2, txt_h));
                                        has_y += txt_h;
                                        h_temp += txt_h;
                                    }
                                    h = sizeTitle.Height + gap + h_temp + butt_h + cpaddingy2;
                                    rectContent = new Rectangle(paddingx + cpaddingx, rectTitle.Bottom + cpaddingy, wp - cpaddingx2, h - butt_h - sizeTitle.Height - gap - cpaddingy2);
                                }
                                Size = new Size(w, h + paddingy * 2);
                            }
                            if (config.CloseIcon) rect_close = new Rectangle(rectTitle.Right, rectTitle.Y, icon_size, icon_size);
                            return texts.ToArray();
                        }
                        else
                        {
                            var content = config.Content.ToString();
                            w = config.Width.HasValue ? (int)Math.Round(config.Width.Value * Dpi) : AutoWidth(g, icon_size, paddingx, cpaddingx2, content);
                            wp = w - paddingx * 2;
                            var sizeContent = g.MeasureText(content, Font, MeasureRealWidth(cpaddingx2, icon_size, wp));
                            if (config.FitScreen)
                            {
                                var screen = GetScreen(form_tmp, ref screenSize);
                                int h_base = HandFitScreenHeight(g, (paddingy * 2) + cpaddingy2 + butt_h, gap, fontTitle);
                                int h_real = sizeContent.Height + h_base;
                                if (h_real > screen.Height)
                                {
                                    sizeContent.Height = screen.Height - h_base;
                                    windowMax = false;
                                }
                            }
                            Size = LayContent(g, paddingx, paddingy, cpaddingx, cpaddingy, cpaddingx2, cpaddingy2, gap, butt_h, icon_size, fontTitle, w, ref wp, sizeContent.Height);
                        }
                    }
                    return new Rectangle[0];
                }
            });
            layoutReady = true;
            if (config.Resizable)
            {
                if (minSize.HasValue) MinimumSize = minSize.Value;
                if (maxSize.HasValue) MaximumSize = maxSize.Value;
            }
            ResumeLayout();

            if (windowMax.HasValue)
            {
                StartPosition = FormStartPosition.CenterScreen;
                if (windowMax.Value)
                {
                    Location = Screen.FromPoint(form_tmp?.Location ?? MousePosition).WorkingArea.Location;
                    WindowState = FormWindowState.Maximized;
                }
            }
            else if (isTop) StartPosition = FormStartPosition.CenterScreen;
            else if (config.Target.Value is Form form)
            {
                StartPosition = FormStartPosition.Manual;
                if (form is Window window)
                {
                    var f = window.ScreenRectangle;
                    Location = new Point(f.X + (f.Width - Width) / 2, f.Y + (f.Height - Height) / 2);
                }
                else
                {
                    var f = form.Location;
                    Location = new Point(f.X + (form.Width - Width) / 2, f.Y + (form.Height - Height) / 2);
                }
            }
            else StartPosition = FormStartPosition.CenterScreen;
        }

        protected override void OnFontChanged(EventArgs e) => Font = fontme;

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (!layoutReady || !config.Resizable || layingOut || IsDisposed || Disposing || !IsHandleCreated) return;
            Relayout();
        }

        /// <summary>调整尺寸后重新布局标题、关闭图标与内容区域</summary>
        void Relayout()
        {
            if (layingOut) return;
            layingOut = true;
            try
            {
                this.GDI(g => Relayout(g));
                if (config.CloseIcon && IsHandleCreated)
                    close_button.Switch = rect_close.Contains(PointToClient(Cursor.Position));
            }
            finally { layingOut = false; }
        }

        void Relayout(Canvas g)
        {
            using (var fontTitle = Font.GetFontBold(1.14F))
            {
                LayoutHeader(g, fontTitle);
                bool noHeader = contentLines == null && !hasIcon && config.Title == null && !config.CloseIcon;
                int left = padX + contentPadX;
                int width = Math.Max(0, ClientSize.Width - padX * 2 - contentPadX2);
                if (hasIcon && config.UseIconPadding)
                {
                    left = padX + iconH + iconGapX + contentPadX;
                    width = Math.Max(0, width - iconH - iconGapX);
                }
                int top = noHeader ? padY + contentPadY : rectTitle.Bottom + contentPadY;
                int height = Math.Max(0, ClientSize.Height - padY - buttonH - contentPadY - top);
                rectContent = new Rectangle(left, top, width, height);

                if (contentControl != null)
                {
                    if (!contentControl.IsDisposed && contentControl.Bounds != rectContent) contentControl.Bounds = rectContent;
                }
                else if (contentLines != null)
                {
                    var rects = new Rectangle[contentLines.Count];
                    if (width > 0 && height > 0)
                    {
                        int y = top;
                        for (int i = 0; i < contentLines.Count; i++)
                        {
                            var txt = contentLines[i];
                            var sizeContent = g.MeasureText(txt.Text, txt.Font ?? Font, width);
                            int txt_h = sizeContent.Height + (int)(txt.Gap * Dpi);
                            rects[i] = new Rectangle(left, y, width, txt_h);
                            y += txt_h;
                        }
                    }
                    rectsContent = rects;
                }
            }
        }

        void LayoutHeader(Canvas g, Font fontTitle)
        {
            int width = Math.Max(0, ClientSize.Width);
            if (contentLines == null && !hasIcon && config.Title == null && !config.CloseIcon)
            {
                rectTitle = Rectangle.Empty;
                rect_close = Rectangle.Empty;
                return;
            }
            int x = hasIcon ? padX + iconH + iconGapX : padX;
            int right = Math.Max(x, width - padX - contentPadX2);
            int closeX = config.CloseIcon ? Math.Max(x, right - iconH) : right;
            int titleWidth = Math.Max(0, closeX - x);
            var sizeTitle = titleWidth > 0 ? g.MeasureText(config.Title, fontTitle, titleWidth) : g.MeasureText(config.Title, fontTitle);
            rectTitle = new Rectangle(x, padY, titleWidth, sizeTitle.Height + headerGap);
            if (hasIcon) rectIcon = new Rectangle(padX, rectTitle.Y + (rectTitle.Height - iconH) / 2, iconH, iconH);
            if (config.CloseIcon) rect_close = new Rectangle(closeX, rectTitle.Y, iconH, iconH);
            else rect_close = Rectangle.Empty;
        }

        #region 判断大小

        Size GetScreen(Form? form, ref Size? tmp) => tmp ??= maxSize ?? Screen.FromPoint(form?.Location ?? MousePosition).WorkingArea.Size;

        void HandFitScreen(Form? form_tmp, Canvas g, int paddingx, int paddingy, int cpaddingx2, int cpaddingy2, int gap, int butt_h, Font fontTitle, Control control, ref bool? windowMax, ref Size? screenSize)
        {
            if (config.FitScreen)
            {
                var screen = GetScreen(form_tmp, ref screenSize);
                int w_base = (paddingx * 2) + cpaddingx2, h_base = HandFitScreenHeight(g, (paddingy * 2) + cpaddingy2 + butt_h, gap, fontTitle);
                int w_real = control.Width + w_base, h_real = control.Height + h_base;
                if (w_real >= screen.Width && h_real >= screen.Height)
                {
                    control.Width = screen.Width - w_base;
                    control.Height = screen.Height - h_base;
                    windowMax = true;
                }
                else if (w_real > screen.Width)
                {
                    control.Width = screen.Width - w_base;
                    windowMax = false;
                }
                else if (h_real > screen.Height)
                {
                    control.Height = screen.Height - h_base;
                    windowMax = false;
                }
            }
        }

        int HandFitScreenHeight(Canvas g, int h_base, int gap, Font fontTitle)
        {
            if (config.Icon == TType.None && config.IconCustom == null)
            {
                if (config.Title == null && !config.CloseIcon) return h_base;
            }
            return h_base + g.MeasureText(config.Title, fontTitle).Height + gap;
        }

        #endregion

        Size LayContent(Canvas g, int paddingx, int paddingy, int cpaddingx, int cpaddingy, int cpaddingx2, int cpaddingy2, int gap, int butt_h, int icon_size, Font fontTitle, int w, ref int wp, int controlHeight)
        {
            Size tmp;
            if (config.Icon == TType.None && config.IconCustom == null)
            {
                if (config.Title == null && !config.CloseIcon)
                {
                    rectTitle = new Rectangle(0, 0, 0, 0);
                    int h = cpaddingy2 + butt_h + controlHeight;
                    rectContent = new Rectangle(paddingx + cpaddingx, paddingy + cpaddingy, wp - cpaddingx2, h - butt_h - cpaddingy2);
                    tmp = new Size(w, h + paddingy * 2);
                }
                else
                {
                    int wwt = wp - cpaddingx2 - (config.CloseIcon ? icon_size : 0);
                    var sizeTitle = g.MeasureText(config.Title, fontTitle, wwt);
                    int h = cpaddingy2 + sizeTitle.Height + butt_h + gap + controlHeight;
                    rectTitle = new Rectangle(paddingx, paddingy, wwt, sizeTitle.Height + gap);
                    rectContent = new Rectangle(rectTitle.X + cpaddingx, rectTitle.Bottom + cpaddingy, wp - cpaddingx2, h - butt_h - sizeTitle.Height - gap - cpaddingy2);
                    tmp = new Size(w, h + paddingy * 2);
                }
            }
            else
            {
                int icon_size_x = (int)(icon_size * 0.54F), ww = wp - (icon_size + icon_size_x) - cpaddingx2,
                wwt = ww - (config.CloseIcon ? icon_size : 0);
                var sizeTitle = g.MeasureText(config.Title, fontTitle, wwt);
                int h_base = cpaddingy2 + sizeTitle.Height + butt_h + gap,
                    h = h_base + controlHeight;
                rectTitle = new Rectangle(paddingx + icon_size + icon_size_x, paddingy, wwt, sizeTitle.Height + gap);
                rectIcon = new Rectangle(paddingx, rectTitle.Y + (rectTitle.Height - icon_size) / 2, icon_size, icon_size);
                if (config.UseIconPadding)
                {
                    wp = ww + cpaddingx2;
                    rectContent = new Rectangle(rectTitle.X + cpaddingx, rectTitle.Bottom + cpaddingy, ww, controlHeight);
                }
                else rectContent = new Rectangle(paddingx + cpaddingx, rectTitle.Bottom + cpaddingy, wp - cpaddingx2, controlHeight);
                tmp = new Size(w, h + paddingy * 2);
            }
            if (config.CloseIcon) rect_close = new Rectangle(rectTitle.Right, rectTitle.Y, icon_size, icon_size);
            return tmp;
        }
        int MeasureRealWidth(int cpaddingx2, int icon_size, int controlWidth)
        {
            if (config.Icon == TType.None && config.IconCustom == null)
            {
                if (config.Title == null && !config.CloseIcon) return controlWidth - cpaddingx2;
                else return controlWidth - cpaddingx2 - (config.CloseIcon ? icon_size : 0);
            }
            else
            {
                int icon_size_x = (int)(icon_size * 0.54F);
                return controlWidth - (icon_size + icon_size_x) - cpaddingx2 - (config.CloseIcon ? icon_size : 0);
            }
        }

        string? closeAction;
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (config.OnClosing != null && !e.Cancel)
            {
                if (e.CloseReason == CloseReason.FormOwnerClosing && closeAction == null)
                {
                    base.OnFormClosing(e);
                    if (e.Cancel) closingRequested = false;
                    return;
                }
                var tmp = closeAction;
                closeAction = null;
                bool result = false;
                try { result = config.OnClosing(config, tmp); }
                catch
                {
                }
                if (!result) e.Cancel = true;
            }
            base.OnFormClosing(e);
            // 关闭流程被拦截（OnClosing 返回 false 或 FormClosing 里 Cancel）后放开，
            // 否则关闭徽标会一直停在“已请求关闭”，之后所有关闭入口都会失效
            if (e.Cancel) closingRequested = false;
        }

        /// <summary>
        /// 计算内容自适应宽度（返回物理像素，已包含内外边距与图标区域）
        /// </summary>
        /// <param name="g">测量画布</param>
        /// <param name="icon_size">图标大小</param>
        /// <param name="paddingx">外边距（水平）</param>
        /// <param name="cpaddingx2">内容边距（水平）*2</param>
        /// <param name="list">文本</param>
        int AutoWidth(Canvas g, int icon_size, int paddingx, int cpaddingx2, IList<Modal.TextLine> list)
        {
            int content_width = 0;
            foreach (var txt in list)
            {
                int width = g.MeasureText(txt.Text, txt.Font ?? Font).Width;
                if (width > content_width) content_width = width;
            }
            int w = content_width + paddingx * 2 + cpaddingx2;
            // 有图标且内容避让图标时，需要加上图标所占宽度
            if ((config.Icon != TType.None || config.IconCustom != null) && config.UseIconPadding) w += icon_size + (int)(icon_size * 0.54F);
            return w;
        }

        /// <summary>
        /// 计算内容自适应宽度（返回物理像素，已包含内外边距与图标区域）
        /// </summary>
        /// <param name="g">测量画布</param>
        /// <param name="icon_size">图标大小</param>
        /// <param name="paddingx">外边距（水平）</param>
        /// <param name="cpaddingx2">内容边距（水平）*2</param>
        /// <param name="text">文本</param>
        int AutoWidth(Canvas g, int icon_size, int paddingx, int cpaddingx2, string? text)
        {
            int content_width = g.MeasureText(text, Font).Width, w = content_width + paddingx * 2 + cpaddingx2;
            // 有图标且内容避让图标时，需要加上图标所占宽度
            if ((config.Icon != TType.None || config.IconCustom != null) && config.UseIconPadding) w += icon_size + (int)(icon_size * 0.54F);
            return w;
        }

        bool isTop = false;

        /// <summary>
        /// 是否正在加载
        /// </summary>
        [Description("是否正在加载"), Category(nameof(CategoryAttribute.Data)), DefaultValue(true)]
        public bool IsLoad { get; set; } = true;

        /// <summary>
        /// 加载完成回调
        /// </summary>
        [Description("加载完成回调"), Category(nameof(CategoryAttribute.Data)), DefaultValue(null)]
        public Action? LoadCompleted { get; set; }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (shownTick == 0) shownTick = Environment.TickCount;
            IsLoad = false;
            LoadCompleted?.Invoke();
            if (config.Content is Control control)
            {
                control.ControlEvent();
                if (config.DefaultFocus)
                {
                    ITask.Run(() => System.Threading.Thread.Sleep(100), () =>
                    {
                        if (IsDisposed) return;
                        BeginInvoke(() => control.Focus());
                    });
                }
            }
            if (config.Content is ControlEvent controlEvent) controlEvent.LoadCompleted();

            if (config.EnableSound)
            {
                MessageType soundType = config.Icon switch
                {
                    TType.Success => MessageType.Information,
                    TType.Info => MessageType.Information,
                    TType.Warn => MessageType.Warning,
                    TType.Error => MessageType.Error,
                    _ => MessageType.Information
                };
                SystemSoundHelper.PlaySound(soundType);
            }
            if (isTop) Activate();
            try
            {
                if (IsHandleCreated && !IsDisposed && !Disposing)
                {
                    BeginInvoke(() =>
                    {
                        if (IsDisposed || Disposing) return;
                        navigationButtons.Sort((a, b) => a.Left.CompareTo(b.Left));
                        if (!config.DefaultFocus && btn_ok?.CanFocus == true && config.ButtonArrowNavigation) btn_ok.Focus();
                    });
                }
            }
            catch { }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override bool AutoHandDpi { get; set; }

        bool destroying;
        protected override void DestroyHandle()
        {
            // 这里只释放资源，不能 Dispose 自身：本方法已在 Dispose(bool) 流程内，
            // 重入会打断内容控件 Designer 的释放，抛「执行 CreateHandle() 时无法调用值 Dispose()」。
            if (destroying) return;
            destroying = true;
            try
            {
                navigationButtons.Clear();
                base.DestroyHandle();
                btn_ok?.Dispose();
                btn_no?.Dispose();
                close_button.Dispose();
                if (panel_main != null)
                {
                    panel_main.MouseMove -= Window_MouseDown;
                    panel_main.Dispose();
                    panel_main = null;
                }
                // content 已加入 Controls，随窗体释放；手动 Dispose 会触发其 Disposed 里的 Close()
            }
            catch { }
            finally
            {
                config.Layered = null;
                destroying = false;
                try { Session?.BeginClose(); }
                catch { }
            }
        }

        bool closingRequested;
        int shownTick, lastMaskTrigger;
        const int VK_LBUTTON = 0x01;

        protected override void OnShown(EventArgs e)
        {
            shownTick = Environment.TickCount;
            base.OnShown(e);
            if (layoutReady && config.Resizable) Relayout();
        }

        /// <summary>
        /// 点击蒙版/弹窗外部关闭。
        /// <para>WM_NCACTIVATE(0x86) 只作为“焦点/激活可能变化”的候选信号：弹窗内部弹出 MessageBox、
        /// 子对话框、或其它程序抢走焦点都会触发它，且一次点击也会连发多条，因此不能按条数累计，
        /// 必须再校验“此刻确实有鼠标左键按下 + 落点在弹窗之外、蒙版区域之内”。</para>
        /// </summary>
        void CheckMaskClosable()
        {
            if (!config.MaskClosable || !isclose || IsLoad || closingRequested) return;
            int now = Environment.TickCount;
            // 刚显示时的激活消息、以及打开弹窗的那一次点击尚未抬起时，都不算“点击外部”
            if (shownTick == 0 || unchecked((uint)(now - shownTick)) < 300) return;
            // 只认真实按下的鼠标左键：程序内弹出其它窗口（OnClosing 里的 MessageBox、子 Modal）
            // 或 Alt+Tab 切走时左键并未按下，直接忽略
            if ((MessageHookManager.GetAsyncKeyState(VK_LBUTTON) & 0x8000) == 0) return;
            // 一次点击可能连发多条激活消息，首次触发后的短时间窗口内去重（被 OnClosing 拦截后也能避免同一击重复触发）
            if (unchecked((uint)(now - lastMaskTrigger)) < 300) return;
            var pt = Cursor.Position;
            // 点在弹窗自身区域（含内容控件）内不处理，交给控件正常响应
            if (ScreenRectangle.Contains(pt)) return;
            // 必须落在蒙版对应的归属区域（父窗体或目标控件）内；点在其它应用/桌面上不关闭
            var ownerRect = GetMaskScreenRect();
            if (ownerRect.IsEmpty || !ownerRect.Contains(pt)) return;
            lastMaskTrigger = now;
            CloseModal(DialogResult.No, "Mask");
        }

        Rectangle GetMaskScreenRect()
        {
            if (config.Target.Value is Form form)
            {
                if (form is Window window) return window.ScreenRectangle;
                return form.Bounds;
            }
            if (config.Target.Value is Control control) return control.RectangleToScreen(control.ClientRectangle);
            return Rectangle.Empty;
        }

        protected override void WndProc(ref System.Windows.Forms.Message m)
        {
            if (m.Msg == 0x86) CheckMaskClosable();
            try
            {
                base.WndProc(ref m);
            }
            catch { }
        }

        void Window_MouseDown(object? sender, MouseEventArgs e) => DraggableMouseDown();

        Rectangle rectIcon, rectTitle, rectContent;
        Rectangle[] rectsContent;
        bool rtext = false;

        readonly FormatFlags stringLeft = FormatFlags.Left | FormatFlags.VerticalCenter | FormatFlags.EllipsisCharacter,
            stringTL = FormatFlags.Left | FormatFlags.Top | FormatFlags.EllipsisCharacter;
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics.High(Dpi);
            if (config.IconCustom != null) g.PaintIcons(config.IconCustom, rectIcon);
            else if (config.Icon != TType.None) g.PaintIcons(config.Icon, rectIcon, "Modal", TAMode.Auto);
            if (config.CloseIcon)
            {
                if (close_button.Animation)
                {
                    using (var path = rect_close.RoundPath((int)(4 * Dpi)))
                    {
                        g.Fill(Helper.ToColor(close_button.Value, Colour.FillSecondary.Get(config.ColorScheme, nameof(AntdUI.Modal))), path);
                    }
                    g.PaintIconCore(rect_close, SvgDb.IcoErrorGhost, Colour.Text.Get(config.ColorScheme, nameof(AntdUI.Modal)), .6F);
                }
                else if (close_button.Switch)
                {
                    using (var path = rect_close.RoundPath((int)(4 * Dpi)))
                    {
                        g.Fill(Colour.FillSecondary.Get(config.ColorScheme, nameof(AntdUI.Modal)), path);
                    }
                    g.PaintIconCore(rect_close, SvgDb.IcoErrorGhost, Colour.Text.Get(config.ColorScheme, nameof(AntdUI.Modal)), .6F);
                }
                else g.PaintIconCore(rect_close, SvgDb.IcoErrorGhost, Colour.TextTertiary.Get(config.ColorScheme, nameof(AntdUI.Modal)), .6F);
            }
            using (var brush = new SolidBrush(Colour.Text.Get(config.ColorScheme, nameof(AntdUI.Modal))))
            {
                using (var fontTitle = Font.GetFontBold(1.14F))
                {
                    g.DrawText(config.Title, fontTitle, brush, rectTitle, stringLeft);
                }
                if (rtext && rectContent.Width > 0 && rectContent.Height > 0)
                {
                    g.SetClip(rectContent);
                    if (config.Content is IList<Modal.TextLine> list)
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            var txt = list[i];
                            g.DrawText(txt.Text, txt.Font ?? Font, txt.Fore, brush, rectsContent[i], stringLeft);
                        }
                    }
                    else g.DrawText(config.Content.ToString(), Font, brush, rectContent, stringTL);
                    g.ResetClip();
                }
            }
        }

        #region 鼠标

        ITaskOpacity close_button;
        Rectangle rect_close;
        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (config.CloseIcon)
            {
                close_button.MaxValue = Colour.FillSecondary.Get(config.ColorScheme, nameof(AntdUI.Modal)).A;
                close_button.Switch = rect_close.Contains(e.X, e.Y);
                SetCursor(close_button.Switch);
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && config.CloseIcon && rect_close.Contains(e.X, e.Y))
            {
                base.OnMouseUp(e);
                return;
            }
            if (config.Draggable) DraggableMouseDown();
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && config.CloseIcon && rect_close.Contains(e.X, e.Y))
            {
                CloseModal(DialogResult.No, "CloseIcon");
                return;
            }
            base.OnMouseUp(e);
        }

        void btn_no_Click(object? sender, EventArgs e) => CloseModal(DialogResult.No, "Cancel");
        bool isclose = true;
        void btn_ok_Click(object? sender, EventArgs e)
        {
            if (config.OnOk == null && config.OnOkAsync == null) CloseModal(DialogResult.OK, "Ok");
            else
            {
                if (btn_ok == null) return;
                if (config.LoadingDisable)
                {
                    bool result = false;
                    try
                    {
                        result = config.OnOkAsync == null ? (config.OnOk?.Invoke(config) ?? false) : config.OnOkAsync(config).Result;
                    }
                    catch (Exception ex)
                    {
                        if (Config.ApplicationThreadException) ex.Throw();
                    }
                    if (result && IsHandleCreated && !IsDisposed) CloseModal(DialogResult.OK, "Ok");
                }
                else
                {
                    isclose = false;
                    btn_ok.Loading = true;
                    bool DisableCancel = false;
                    if (config.LoadingDisableCancel && btn_no != null)
                    {
                        btn_no.Enabled = false;
                        DisableCancel = true;
                    }
                    ITask.Run(() =>
                    {
                        bool result = false;
                        try
                        {
                            result = config.OnOkAsync == null ? (config.OnOk?.Invoke(config) ?? false) : config.OnOkAsync(config).Result;
                        }
                        catch (Exception ex) { RaiseCallbackError(ex); }
                        isclose = true;
                        btn_ok.Loading = false;
                        // 等待窗口关闭
                        if (IsHandleCreated && !IsDisposed)
                        {
                            if (result)
                            {
                                System.Threading.Thread.Sleep(10);
                                BeginInvoke(() =>
                                {
                                    if (IsHandleCreated && !IsDisposed) CloseModal(DialogResult.OK, "Ok");
                                });
                            }
                            else if (DisableCancel && btn_no != null)
                            {
                                BeginInvoke(() =>
                                {
                                    if (btn_no.IsHandleCreated && !btn_no.IsDisposed) btn_no.Enabled = true;
                                });
                            }
                        }
                    });
                }
            }
        }

        void CloseModal(DialogResult dialogResult, string? action)
        {
            // 关闭请求只受理一次：OnClosing 回调执行期间（其中可能再弹出 MessageBox/子窗口）
            // 或关闭动画进行中，重复的关闭请求直接丢弃，避免重入 OnClosing
            if (closingRequested) return;
            closingRequested = true;
            closeAction = action;
            DialogResult = dialogResult;
        }

        /// <summary>
        /// 回调异常交回 UI 线程重抛，走 Application.ThreadException 全局处理。
        /// 后台线程直接抛只会被 Task 吞掉，不会进全局处理。
        /// </summary>
        void RaiseCallbackError(Exception ex)
        {
            if (Config.ApplicationThreadException)
            {
                try { BeginInvoke(() => ex.Throw()); }
                catch { }
            }
        }

        Button? btn_ok, btn_no;

        #endregion

        public void SetOkText(string value)
        {
            if (btn_ok == null) return;
            btn_ok.Text = value;
        }

        public void SetCancelText(string? value)
        {
            if (btn_no == null)
            {
                if (panel_main == null) return;
                if (!string.IsNullOrEmpty(value))
                {
                    btn_no = new Button
                    {
                        AutoSizeMode = TAutoSize.Width,
                        BorderWidth = 1F,
                        Dock = DockStyle.Right,
                        Location = new Point(240, 0),
                        Name = "btn_no",
                        Size = new Size(64, config.BtnHeight),
                        TabIndex = 1,
                        Text = value
                    };
                    btn_no.Click += btn_no_Click;
                    if (config.CancelFont != null) btn_no.Font = config.CancelFont;
                    panel_main.Controls.Add(btn_no);
                    CancelButton = btn_no;
                    navigationButtons.Add(btn_no);
                }
                return;
            }
            if (string.IsNullOrEmpty(value)) btn_no.Visible = false;
            else
            {
                btn_no.Text = value;
                btn_no.Visible = true;
            }
        }

        #region 主题

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.AddListener();
        }

        public void HandleEvent(EventType id, object? tag)
        {
            switch (id)
            {
                case EventType.THEME:
                    BackColor = Colour.BgElevated.Get(config.ColorScheme, nameof(AntdUI.Modal));
                    ForeColor = Colour.TextBase.Get(config.ColorScheme, nameof(AntdUI.Modal));
                    break;
            }
        }

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, Keys keyData)
        {
            if (!config.ButtonArrowNavigation) return base.ProcessCmdKey(ref msg, keyData);

            var keyCode = keyData & Keys.KeyCode;
            if (keyCode != Keys.Left && keyCode != Keys.Right) return base.ProcessCmdKey(ref msg, keyData);

            int currentIndex = -1;

            for (int i = 0; i < navigationButtons.Count; i++)
            {
                if (navigationButtons[i].Focused || navigationButtons[i].ContainsFocus)
                {
                    currentIndex = i;
                    break;
                }
            }

            if (currentIndex < 0) return base.ProcessCmdKey(ref msg, keyData);

            int direction = keyCode == Keys.Left ? -1 : 1;

            for (int i = currentIndex + direction; i >= 0 && i < navigationButtons.Count; i += direction)
            {
                var button = navigationButtons[i];
                if (!button.Visible || !button.Enabled || !button.CanFocus) continue;

                button.Focus();
                return true;
            }

            return true;
        }

        #endregion
    }

    internal interface LayeredFormAsynLoad
    {
        bool IsLoad { get; set; }
        Action? LoadCompleted { get; set; }
    }
}