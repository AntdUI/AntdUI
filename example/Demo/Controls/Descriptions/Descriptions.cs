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
                new ViewPage("Descriptions.dBasic", "基本", new MDescriptions01(form)) { H = 175 },
                new ViewPage("Descriptions.dBordered", "带边框的", new MDescriptions02(form)) { H = 330 },
                new ViewPage("Descriptions.dCustomSize", "自定义尺寸", new MDescriptions03(form)) { H = 270 },
                new ViewPage("Descriptions.dVertical", "垂直", new MDescriptions04(form)) { H = 210 },
                new ViewPage("Descriptions.dVerticalBordered", "垂直带边框的", new MDescriptions05(form)) { H = 380 },
                new ViewPage("Descriptions.dWholeRow", "整行", new MDescriptions06(form)) { H = 220 }
            };
        }
    }
}
