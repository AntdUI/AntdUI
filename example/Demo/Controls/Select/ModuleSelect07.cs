// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleSelect07 : UserControl
    {
        AntdUI.BaseForm form;
        public ModuleSelect07(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            InitCascade();
            InitStyleItems();
        }

        void InitCascade()
        {
            var data = GetSubItem("First", 6);
            foreach (var it in data)
            {
                var data_sub = GetSubItem(it.Text + "-Second", 10);
                foreach (var item in data_sub) item.Sub = GetSubItem(item.Text + "-Third", 10);
                it.Sub = data_sub;
            }
            cascade.Items.AddRange(data);
        }

        AntdUI.SelectItem[] GetSubItem(string text, int count)
        {
            var list = new AntdUI.SelectItem[count];
            for (int i = 0; i < count; i++) list[i] = new AntdUI.SelectItem(text + (i + 1));
            return list;
        }

        void InitStyleItems()
        {
            styled.Items.AddRange(new AntdUI.ISelectItem[] {
                new AntdUI.SelectItem("Lucy", "lucy") { IconSvg = "UserOutlined", Fore = Color.FromArgb(22, 119, 255) },
                new AntdUI.SelectItem("Tom", "tom") { IconSvg = "UserOutlined", Online = 1 },
                new AntdUI.SelectItem("AduSkin", "aduskin") { IconSvg = "CrownOutlined", Online = 2 },
                new AntdUI.DividerSelectItem(),
                new AntdUI.SelectItem("Disabled", "disabled") { Enable = false }
            });
        }
    }
}
