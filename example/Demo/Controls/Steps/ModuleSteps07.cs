// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleSteps07 : UserControl
    {
        public ModuleSteps07(AntdUI.BaseForm form)
        {
            InitializeComponent();
        }

        private void switch1_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            steps1.MilestoneCurrentCompleted = steps2.MilestoneCurrentCompleted = !e.Value;
        }
    }
}
