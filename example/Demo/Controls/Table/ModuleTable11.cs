// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable11 : UserControl
    {
        public ModuleTable11(AntdUI.BaseForm form)
        {
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name").SetStyle(null, AntdUI.Style.Db.Primary),
                new AntdUI.Column("age", "年龄").SetTitle("年龄", "Table.Column.age").SetAlign(),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address"),
                new AntdUI.Column("company", "公司").SetTitle("公司", "Table.Column.company"),
                new AntdUI.Column("email", "邮箱").SetTitle("邮箱", "Table.Column.email"),
                new AntdUI.Column("phone", "电话").SetTitle("电话", "Table.Column.phone"),
                new AntdUI.Column("city", "城市").SetTitle("城市", "Table.Column.city"),
                new AntdUI.Column("country", "国家").SetTitle("国家", "Table.Column.country")
            };

            table1.DataSource = new List<MergedRow> {
                new MergedRow(1, "John Brown", 32, "New York No.1", "Ant Design", "john@ex.com", "13800001001", "New York", "USA"),
                new MergedRow(2, "Jim Green", 42, "London No.1", "Tencent", "jim@ex.com", "13800001002", "London", "UK"),
                new MergedRow(3, "Joe Black", 32, "Sydney No.1", "Alibaba", "joe@ex.com", "13800001003", "Sydney", "Australia"),
                new MergedRow(4, "Jim Red", 32, "London No.2", "ByteDance", "jimr@ex.com", "13800001004", "London", "UK"),
                new MergedRow(5, "Lucy White", 28, "Paris No.1", "Baidu", "lucy@ex.com", "13800001005", "Paris", "France"),
                new MergedRow(6, "Tom Black", 35, "Tokyo No.1", "JD", "tom@ex.com", "13800001006", "Tokyo", "Japan"),
                new MergedRow(7, "Jack Green", 30, "Berlin No.1", "Meituan", "jack@ex.com", "13800001007", "Berlin", "Germany"),
                new MergedRow(8, "Mary Brown", 27, "Seoul No.1", "NetEase", "mary@ex.com", "13800001008", "Seoul", "Korea")
            };

            table1.AddMergedRegion(new AntdUI.CellRange(0, 0, 3, 4));
            table1.AddMergedRegion(new AntdUI.CellRange(2, 4, 1, 1));
            table1.AddMergedRegion(new AntdUI.CellRange(3, 6, 6, 7));
        }

        [TableRow]

        public partial class MergedRow
        {
            public MergedRow(int index, string name, int age, string address, string company, string email, string phone, string city, string country)
            {
                id = index;
                this.name = name;
                this.age = age;
                this.address = address;
                this.company = company;
                this.email = email;
                this.phone = phone;
                this.city = city;
                this.country = country;
            }

            public int id { get; set; }
            public string name { get; set; }
            public int age { get; set; }
            public string address { get; set; }
            public string company { get; set; }
            public string email { get; set; }
            public string phone { get; set; }
            public string city { get; set; }
            public string country { get; set; }
        }
    }
}
