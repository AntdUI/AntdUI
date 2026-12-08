// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTreeSelect02 : UserControl
    {
        AntdUI.BaseForm form;
        public ModuleTreeSelect02(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            // IsLeaf = false：没有子节点时也显示展开箭头，展开时触发 LoadData
            for (int i = 0; i < 4; i++)
            {
                tree.Items.Add(new AntdUI.TreeSelectItem("Country " + (i + 1), "country-" + i).SetLeaf(false).SetIcon("FolderOutlined"));
            }

            tree.LoadData += (sender, e) =>
            {
                var node = e.Item;
                // 模拟网络请求：加载完成后下拉高度自动变化，超出 DropDownMaxHeight 后出现滚动条
                Task.Run(async () =>
                {
                    await Task.Delay(600);
                    var list = new List<AntdUI.TreeSelectItem>(20);
                    for (int i = 0; i < 20; i++)
                    {
                        list.Add(new AntdUI.TreeSelectItem("City " + (i + 1), node.Value + "-" + i).SetLeaf(true).SetIcon("EnvironmentOutlined"));
                    }
                    e.Complete(list);
                });
            };
        }
    }
}
