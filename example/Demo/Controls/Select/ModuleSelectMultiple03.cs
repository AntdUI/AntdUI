// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleSelectMultiple03 : UserControl
    {
        AntdUI.BaseForm form;
        public ModuleSelectMultiple03(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            InitCascade();
        }

        void InitCascade()
        {
            cascade.Items.AddRange(BuildCascade());
            checkCascade.Items.AddRange(BuildCascade());
        }

        AntdUI.SelectItem[] BuildCascade()
        {
            var data = GetSubItem("First", 6);
            foreach (var it in data)
            {
                var data_sub = GetSubItem(it.Text + "-Second", 10);
                foreach (var item in data_sub) item.Sub = GetSubItem(item.Text + "-Third", 10);
                it.Sub = data_sub;
            }
            return data;
        }

        AntdUI.SelectItem[] GetSubItem(string text, int count)
        {
            var list = new AntdUI.SelectItem[count];
            for (int i = 0; i < count; i++) list[i] = new AntdUI.SelectItem(text + (i + 1));
            return list;
        }
    }
}
