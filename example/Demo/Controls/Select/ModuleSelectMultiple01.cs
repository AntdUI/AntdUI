// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleSelectMultiple01 : UserControl
    {
        AntdUI.BaseForm form;
        public ModuleSelectMultiple01(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            s1.SelectedValue = new object[] { "Tom", "AduSkin" };
            s2.SelectedValue = new object[] { "Lucy", "Tom", "HUAWEI" };
            s3.SelectedValue = new object[] { "Lucy", "Tom" };
            s4.SelectedValue = new object[] { "AduSkin", "WangLi" };
        }
    }
}
