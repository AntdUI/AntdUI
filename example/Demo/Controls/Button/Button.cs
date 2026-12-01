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
                new ViewPage("Button.dType", "按钮类型", new MButton01(form)),
                new ViewPage("Button.dIcon", "按钮图标", new MButton02(form)),
                new ViewPage("Button.dShape", "按钮形状", new MButton03(form)),
                new ViewPage("Button.dLink", "连接按钮", new MButton04(form)),
                new ViewPage("Button.dIconPosition", "图标位置", new MButton05(form)),
                new ViewPage("Button.dCombo", "组合按钮", new MButton06(form)),
                new ViewPage("Button.dGradient", "渐变按钮", new MButton07(form)),
                new ViewPage("Button.dToggle", "切换按钮", new MButton08(form)),
                new ViewPage("Button.dAnimate", "动画按钮", new MButton09(form)),
                new ViewPage("Button.dWaveAnimate", "波浪动画", new MButton10(form))
            };
        }
    }
}