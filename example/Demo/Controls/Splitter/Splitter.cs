// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using Demo.Controls;
using System.Collections.Generic;

namespace Demo
{
    public class Splitter
    {
        public static List<ViewPage> Page(AntdUI.BaseForm form)
        {
            return new List<ViewPage> {
                new ViewPage("Splitter.dBasic", "基础用法", new ModuleSplitter01(form)),
                new ViewPage("Splitter.dControlled", "受控模式", new ModuleSplitter02(form)),
                new ViewPage("Splitter.dVertical", "垂直", new ModuleSplitter03(form)),
                new ViewPage("Splitter.dCollapsible", "可折叠", new ModuleSplitter04(form)),
                new ViewPage("Splitter.dMulti", "多面板", new ModuleSplitter05(form)),
                new ViewPage("Splitter.dComplex", "复杂组合", new ModuleSplitter06(form)),
                new ViewPage("Splitter.dLazy", "延迟渲染模式", new ModuleSplitter07(form))
            };
        }
    }
}
