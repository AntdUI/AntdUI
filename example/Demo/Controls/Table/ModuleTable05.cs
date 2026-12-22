// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable05 : UserControl
    {
        public ModuleTable05(AntdUI.BaseForm form)
        {
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name").SetFixed(),
                new AntdUI.Column("age", "年龄").SetTitle("年龄", "Table.Column.age"),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address"),
                new AntdUI.Column("company", "公司").SetTitle("公司", "Table.Column.company"),
                new AntdUI.Column("email", "邮箱").SetTitle("邮箱", "Table.Column.email"),
                new AntdUI.Column("phone", "电话").SetTitle("电话", "Table.Column.phone"),
                new AntdUI.Column("city", "城市").SetTitle("城市", "Table.Column.city"),
                new AntdUI.Column("country", "国家").SetTitle("国家", "Table.Column.country"),
                new AntdUI.Column("btns", "操作").SetTitle("操作", "Table.Column.action").SetFixed().SetWidthAuto()
            };
            string[] names = { "John Brown", "Jim Green", "Joe Black", "Jim Red", "Lucy White", "Tom Black", "Jack Green", "Mary Brown", "David Lee", "Anna Smith" };
            string[] companies = { "Ant Design", "Tencent", "Alibaba", "ByteDance", "Baidu", "JD", "Meituan", "NetEase", "Huawei", "Xiaomi" };
            string[] cities = { "New York", "London", "Sydney", "London", "Paris", "Berlin", "Tokyo", "Seoul", "Singapore", "Dubai" };
            string[] countries = { "USA", "UK", "Australia", "UK", "France", "Germany", "Japan", "Korea", "Singapore", "UAE" };
            var list = new List<FixedRow>(names.Length);
            for (int i = 0; i < names.Length; i++)
            {
                list.Add(new FixedRow(i + 1, names[i], 24 + i * 3, (i + 1) + " Lake Park Street", companies[i], names[i].Replace(" ", ".").ToLowerInvariant() + "@example.com", "1380000" + (1000 + i), cities[i], countries[i]));
            }
            table1.DataSource = list;
        }

        [TableRow]

        public partial class FixedRow
        {
            public FixedRow(int index, string name, int age, string address, string company, string email, string phone, string city, string country)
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
                btns = new AntdUI.CellLink[] { new AntdUI.CellButton("edit", "Edit", AntdUI.TTypeMini.Primary) };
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
            public AntdUI.CellLink[] btns { get; set; }
        }
    }
}
