// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable10 : UserControl
    {
        public ModuleTable10(AntdUI.BaseForm form)
        {
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("id", "编号").SetTitle("编号", "Table.Column.id").SetWidth(60).SetAlign(),
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name").SetWidth(110).SetEllipsis(),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address").SetWidth(160).SetEllipsis(),
                new AntdUI.Column("description", "描述").SetTitle("描述", "Table.Column.description").SetWidth(190).SetEllipsis(),
                new AntdUI.Column("remark", "备注").SetTitle("备注", "Table.Column.remark").SetWidth(150).SetEllipsis(),
                new AntdUI.Column("email", "邮箱").SetTitle("邮箱", "Table.Column.email").SetWidth(160).SetEllipsis()
            };
            table1.DataSource = new List<EllipsisRow> {
                new EllipsisRow(1, "John Brown", "New York No. 1 Lake Park, Long Island, New York, United States of America",
                    "这是一段很长的单元格描述文本，用于演示超出列宽后自动省略并在鼠标悬浮时显示完整内容。",
                    "备注信息很长很长很长很长很长很长很长很长很长很长很长很长", "john.brown.example@example.com"),
                new EllipsisRow(2, "Jim Green", "London No. 1 Lake Park, Westminster, London, United Kingdom",
                    "Ant Design Table supports automatic ellipsis for cells whose content exceeds the column width.",
                    "这是一条非常非常长的备注信息，用来测试自动省略的效果", "jim.green.example@example.com"),
                new EllipsisRow(3, "Joe Black", "Sydney No. 1 Lake Park, New South Wales, Australia",
                    "单元格内容超出列宽时会自动省略，鼠标移入后可以查看完整的文本提示。",
                    "Another long remark that should be truncated with an ellipsis in the table cell", "joe.black.example@example.com"),
                new EllipsisRow(4, "Lucy White", "Paris No. 1 Lake Park, Champs-Elysees, Paris, France",
                    "通过列的 SetEllipsis 方法开启自动省略，通过 LineBreak 可以切换为自动换行。",
                    "备注文本继续很长很长很长很长很长很长很长很长很长很长", "lucy.white.example@example.com"),
                new EllipsisRow(5, "Tom Black", "Tokyo No. 1 Lake Park, Shibuya, Tokyo, Japan",
                    "Table 支持 ShowTip 控制悬浮提示，配合自动省略可以为用户提供完整内容。",
                    "This is a very long remark text that should be automatically truncated by the table column", "tom.black.example@example.com")
            };
        }

        private void checkEllipsis_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            foreach (var col in table1.Columns)
            {
                if (col.Key == "id") continue;
                col.Ellipsis = e.Value;
            }
            table1.Refresh();
        }

        private void checkLineBreak_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            foreach (var col in table1.Columns)
            {
                if (col.Key == "id") continue;
                col.LineBreak = e.Value;
            }
            table1.Refresh();
        }

        private void checkShowTip_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            table1.ShowTip = e.Value;
        }

        [TableRow]

        public partial class EllipsisRow
        {
            public EllipsisRow(int index, string name, string address, string description, string remark, string email)
            {
                id = index;
                this.name = name;
                this.address = address;
                this.description = description;
                this.remark = remark;
                this.email = email;
            }

            public int id { get; set; }
            public string name { get; set; }
            public string address { get; set; }
            public string description { get; set; }
            public string remark { get; set; }
            public string email { get; set; }
        }
    }
}
