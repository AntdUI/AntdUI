// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using Demo.Controls;
using System.Collections.Generic;

namespace Demo
{
    public class Select
    {
        public static List<ViewPage> Page(AntdUI.BaseForm form)
        {
            return new List<ViewPage> {
                new ViewPage("Select.dBasic", "基本使用", new ModuleSelect01(form)),
                new ViewPage("Select.dSearch", "带搜索框", new ModuleSelect02(form)),
                new ViewPage("Select.dCombo", "组合", new ModuleSelect03(form)),
                new ViewPage("Select.dAffix", "前后缀", new ModuleSelect04(form)),
                new ViewPage("Select.dShape", "形态变体", new ModuleSelect05(form)),
                new ViewPage("Select.dPlacement", "弹出位置", new ModuleSelect06(form)),
                new ViewPage("Select.dMore", "更多", new ModuleSelect07(form)),
                new ViewPage("SelectMultiple.dBasic", "多选使用", new ModuleSelectMultiple01(form)),
                new ViewPage("SelectMultiple.dTag", "标签样式", new ModuleSelectMultiple02(form)),
                new ViewPage("SelectMultiple.dCascade", "级联菜单", new ModuleSelectMultiple03(form))
            };
        }
    }
}
