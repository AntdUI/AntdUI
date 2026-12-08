// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleDescriptions03 : UserControl
    {
        AntdUI.BaseForm form;
        public ModuleDescriptions03(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
        }

        private void size_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (!e.Value) return;
            if (sender == rbLarge) descriptions1.SizeMode = AntdUI.TSizeMode.Default;
            else if (sender == rbMedium) descriptions1.SizeMode = AntdUI.TSizeMode.Middle;
            else if (sender == rbSmall) descriptions1.SizeMode = AntdUI.TSizeMode.Small;
        }

        private void btnEdit_Click(object sender, System.EventArgs e)
        {
            AntdUI.Message.info(form, "Edit custom size");
        }
    }
}
