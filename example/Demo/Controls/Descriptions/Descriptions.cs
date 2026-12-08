// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using Demo.Controls;
using System.Collections.Generic;

namespace Demo
{
    public class Descriptions
    {
        public static List<ViewPage> Page(AntdUI.BaseForm form)
        {
            return new List<ViewPage> {
                new ViewPage("Descriptions.dBasic", "基本", new ModuleDescriptions01(form)),
                new ViewPage("Descriptions.dBordered", "带边框的", new ModuleDescriptions02(form)),
                new ViewPage("Descriptions.dCustomSize", "自定义尺寸", new ModuleDescriptions03(form)),
                new ViewPage("Descriptions.dVertical", "垂直", new ModuleDescriptions04(form)),
                new ViewPage("Descriptions.dVerticalBordered", "垂直带边框的", new ModuleDescriptions05(form)),
                new ViewPage("Descriptions.dWholeRow", "整行", new ModuleDescriptions06(form))
            };
        }
    }
}
