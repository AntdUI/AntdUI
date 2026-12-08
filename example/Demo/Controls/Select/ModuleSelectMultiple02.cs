// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleSelectMultiple02 : UserControl
    {
        AntdUI.BaseForm form;
        public ModuleSelectMultiple02(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            s4.TagPlaceholder = AntdUI.Localization.Get("SelectMultiple.TagPlaceholder", "等 {0} 项");
            s1.SelectedValue = new object[] { "Lucy", "Tom", "AduSkin", "HUAWEI" };
            s2.SelectedValue = new object[] { "AduSkin", "HUAWEI", "XIAOMI" };
            s3.SelectedValue = new object[] { "Lucy", "Tom" };
            s4.SelectedValue = new object[] { "Lucy", "Tom", "AduSkin", "WangLi" };
            s5.SelectedValue = new object[] { "Lucy", "Tom", "AduSkin", "WangLi" };
            s6.SelectedValue = new object[] { "Lucy", "Tom", "AduSkin" };
        }

        void TagDraw(object sender, AntdUI.TagDrawEventArgs e)
        {
            if (e.Item.Text == "Lucy")
            {
                e.Back = Color.FromArgb(250, 173, 20);
                e.Fore = Color.White;
            }
            else if (e.Item.Text == "Tom")
            {
                e.Back = Color.FromArgb(230, 247, 237);
                e.Fore = Color.FromArgb(19, 129, 75);
            }
        }
    }
}
