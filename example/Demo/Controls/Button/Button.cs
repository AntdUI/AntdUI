// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using Demo.Controls;
using System.Collections.Generic;

namespace Demo
{
    public class Button
    {
        public static List<ViewPage> Page(AntdUI.BaseForm form)
        {
            return new List<ViewPage> {
                new ViewPage("Button.dType", "按钮类型", new ModuleButton01(form)),
                new ViewPage("Button.dIcon", "按钮图标", new ModuleButton02(form)),
                new ViewPage("Button.dShape", "按钮形状", new ModuleButton03(form)),
                new ViewPage("Button.dLink", "连接按钮", new ModuleButton04(form)),
                new ViewPage("Button.dIconPosition", "图标位置", new ModuleButton05(form)),
                new ViewPage("Button.dCombo", "组合按钮", new ModuleButton06(form)),
                new ViewPage("Button.dGradient", "渐变按钮", new ModuleButton07(form)),
                new ViewPage("Button.dToggle", "切换按钮", new ModuleButton08(form)),
                new ViewPage("Button.dAnimate", "动画按钮", new ModuleButton09(form)),
                new ViewPage("Button.dWaveAnimate", "波浪动画", new ModuleButton10(form))
            };
        }
    }
}