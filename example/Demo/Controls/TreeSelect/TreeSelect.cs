// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using Demo.Controls;
using System.Collections.Generic;

namespace Demo
{
    public class TreeSelect
    {
        public static List<ViewPage> Page(AntdUI.BaseForm form)
        {
            return new List<ViewPage> {
                new ViewPage("TreeSelect.dBasic", "基本使用", new ModuleTreeSelect01(form)),
                new ViewPage("TreeSelect.dLoad", "异步加载", new ModuleTreeSelect02(form)),
                new ViewPage("TreeSelectMultiple.dBasic", "多选使用", new ModuleTreeSelectMultiple01(form)),
                new ViewPage("TreeSelectMultiple.dStrictly", "父子独立勾选", new ModuleTreeSelectMultiple02(form))
            };
        }
    }
}
