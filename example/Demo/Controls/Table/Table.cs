// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using Demo.Controls;
using System.Collections.Generic;

namespace Demo
{
    public class Table
    {
        public static List<ViewPage> Page(AntdUI.BaseForm form)
        {
            return new List<ViewPage> {
                new ViewPage("Table.dBasic", "基本用法", new ModuleTable01(form)),
                new ViewPage("Table.dSelect", "可选择", new ModuleTable02(form)),
                new ViewPage("Table.dFilter", "筛选和排序", new ModuleTable03(form)),
                new ViewPage("Table.dTree", "树形数据展示", new ModuleTable04(form)),
                new ViewPage("Table.dFixed", "固定列", new ModuleTable05(form)),
                new ViewPage("Table.dHide", "隐藏列", new ModuleTable06(form)),
                new ViewPage("Table.dEditCell", "可编辑单元格", new ModuleTable07(form)),
                new ViewPage("Table.dEditRow", "可编辑行", new ModuleTable08(form)),
                new ViewPage("Table.dDrag", "拖拽排序", new ModuleTable09(form)),
                new ViewPage("Table.dEllipsis", "单元格自动省略", new ModuleTable10(form)),
                new ViewPage("Table.dMerged", "合并单元格", new ModuleTable11(form)),
                new ViewPage("Table.dStacked", "堆叠表头", new ModuleTable12(form)),
                new ViewPage("Table.dSummary", "总结栏", new ModuleTable13(form)),
                new ViewPage("Table.dFlash", "呼吸焦点动画", new ModuleTable14(form)),
                new ViewPage("Table.dVirtual", "虚拟列表", new ModuleTable15(form)),
                new ViewPage("Table.dMore", "更多", new ModuleTable16(form))
            };
        }

        /// <summary>
        /// 爱好下拉项（ModuleTable07 / ModuleTable16 共用）
        /// </summary>
        public static List<AntdUI.SelectItem> GetEHobbies()
        {
            return new List<AntdUI.SelectItem> {
                new AntdUI.SelectItem(0).SetIcon("BookOutlined").SetText("读书", "Table.Data.Books"),
                new AntdUI.SelectItem(1).SetIcon("GlobalOutlined").SetText("旅游", "Table.Data.Travel"),
                new AntdUI.SelectItem(2).SetIcon("CommentOutlined").SetText("社交", "Table.Data.Social"),
                new AntdUI.SelectItem(3).SetIcon("DribbbleOutlined").SetText("运动", "Table.Data.Sports")
            };
        }

        /// <summary>
        /// 城市下拉项（可编辑行使用，存编码显示名称）
        /// </summary>
        public static List<AntdUI.SelectItem> GetCities()
        {
            return new List<AntdUI.SelectItem> {
                new AntdUI.SelectItem("北京", 110000),
                new AntdUI.SelectItem("上海", 310000),
                new AntdUI.SelectItem("广州", 440100),
                new AntdUI.SelectItem("深圳", 440300)
            };
        }
    }
}
