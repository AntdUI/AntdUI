// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable09 : UserControl
    {
        readonly AntdUI.BaseForm form;

        public ModuleTable09(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.ColumnSort(),
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name"),
                new AntdUI.Column("age", "年龄").SetTitle("年龄", "Table.Column.age").SetAlign(),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address"),
                new AntdUI.Column("company", "公司").SetTitle("公司", "Table.Column.company"),
                new AntdUI.Column("email", "邮箱").SetTitle("邮箱", "Table.Column.email"),
                new AntdUI.Column("phone", "电话").SetTitle("电话", "Table.Column.phone")
            };
            string[] names = { "John Brown", "Jim Green", "Joe Black", "Jim Red", "Lucy White", "Tom Black", "Jack Green", "Mary Brown", "David Lee", "Anna Smith" };
            string[] companies = { "Ant Design", "Tencent", "Alibaba", "ByteDance", "Baidu", "JD", "Meituan", "NetEase", "Huawei", "Xiaomi" };
            var list = new List<DragRow>(names.Length);
            for (int i = 0; i < names.Length; i++)
            {
                list.Add(new DragRow(i + 1, names[i], 24 + i * 3, (i + 1) + " Lake Park Street", companies[i], names[i].Replace(" ", ".").ToLowerInvariant() + "@example.com", "1380000" + (1000 + i)));
            }
            table1.DataSource = list;
        }

        private void checkColumnDrag_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            table1.ColumnDragSort = e.Value;
        }

        private void checkRowDrag_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (e.Value)
            {
                if (table1.Columns["tsort"] == null) table1.Columns.Insert(0, new AntdUI.ColumnSort().SetFixed().SetWidth(46));
            }
            else
            {
                var sort = table1.Columns["tsort"];
                if (sort != null) table1.Columns.Remove(sort);
            }
            table1.Refresh();
        }

        private void table1_ColumnEndDragging(object sender, AntdUI.ColumnEndDraggingEventArgs e)
        {
            if (e.IndexOrigin == e.IndexNew) return;
            AntdUI.Message.info(form, AntdUI.Localization.Get("Table.dDrag.colMoved", "列顺序已调整"));
        }

        private void table1_RowEndDragging(object sender, AntdUI.RowEndDraggingEventArgs e)
        {
            if (e.IndexOrigin == e.IndexNew) return;
            AntdUI.Message.info(form, AntdUI.Localization.Get("Table.dDrag.rowMoved", "行顺序已调整"));
        }

        [TableRow]

        public partial class DragRow
        {
            public DragRow(int index, string name, int age, string address, string company, string email, string phone)
            {
                id = index;
                this.name = name;
                this.age = age;
                this.address = address;
                this.company = company;
                this.email = email;
                this.phone = phone;
            }

            public int id { get; set; }
            public string name { get; set; }
            public int age { get; set; }
            public string address { get; set; }
            public string company { get; set; }
            public string email { get; set; }
            public string phone { get; set; }
        }
    }
}
