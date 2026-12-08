// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleSteps02 : UserControl
    {
        public ModuleSteps02(AntdUI.BaseForm form)
        {
            InitializeComponent();
        }

        private void steps_Click(object sender, System.EventArgs e)
        {
            if (sender is AntdUI.Steps step)
            {
                if (step.Current >= step.Items.Count - 1) step.Current = 0;
                else step.Current++;
            }
        }
    }
}
