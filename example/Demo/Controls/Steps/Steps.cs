// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using Demo.Controls;
using System.Collections.Generic;

namespace Demo
{
    public class Steps
    {
        public static List<ViewPage> Page(AntdUI.BaseForm form)
        {
            return new List<ViewPage> {
                new ViewPage("Steps.dBasic", "基本用法", new ModuleSteps01(form)),
                new ViewPage("Steps.dError", "步骤运行错误", new ModuleSteps02(form)),
                new ViewPage("Steps.dVertical", "竖直方向的步骤条", new ModuleSteps03(form)),
                new ViewPage("Steps.dIcon", "带图标的步骤条", new ModuleSteps04(form)),
                new ViewPage("Steps.dPlacement", "标签放置位置与进度", new ModuleSteps05(form)),
                new ViewPage("Steps.dDot", "点状步骤条", new ModuleSteps06(form)),
                new ViewPage("Steps.dMilestone", "里程碑模式", new ModuleSteps07(form))
            };
        }
    }
}
