// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTreeSelectMultiple01 : UserControl
    {
        AntdUI.BaseForm form;
        public ModuleTreeSelectMultiple01(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            var zhejiang = new AntdUI.TreeSelectItem().SetText("浙江", "TreeSelect.Node.Zhejiang").SetExpand();
            zhejiang.Items.Add(new AntdUI.TreeSelectItem().SetText("杭州", "TreeSelect.Node.Hangzhou").SetChecked());
            zhejiang.Items.Add(new AntdUI.TreeSelectItem().SetText("宁波", "TreeSelect.Node.Ningbo"));

            var jiangsu = new AntdUI.TreeSelectItem().SetText("江苏", "TreeSelect.Node.Jiangsu").SetExpand();
            jiangsu.Items.Add(new AntdUI.TreeSelectItem().SetText("南京", "TreeSelect.Node.Nanjing").SetChecked());
            jiangsu.Items.Add(new AntdUI.TreeSelectItem().SetText("苏州", "TreeSelect.Node.Suzhou"));

            var guangdong = new AntdUI.TreeSelectItem().SetText("广东", "TreeSelect.Node.Guangdong");
            guangdong.Items.Add(new AntdUI.TreeSelectItem().SetText("广州", "TreeSelect.Node.Guangzhou"));
            guangdong.Items.Add(new AntdUI.TreeSelectItem().SetText("深圳", "TreeSelect.Node.Shenzhen"));

            tree.Items.Add(zhejiang);
            tree.Items.Add(jiangsu);
            tree.Items.Add(guangdong);
        }
    }
}
