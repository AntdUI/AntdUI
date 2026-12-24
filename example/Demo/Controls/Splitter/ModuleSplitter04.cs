// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleSplitter04 : UserControl
    {
        AntdUI.BaseForm form;

        public ModuleSplitter04(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
        }

        private void switch1_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            splitter1.CollapseMotion = e.Value;
            splitter2.CollapseMotion = e.Value;
        }
    }
}
