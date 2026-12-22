// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable15 : UserControl
    {
        public ModuleTable15(AntdUI.BaseForm form)
        {
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.ColumnCheck("check").SetFixed(),
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name").SetStyle(null, AntdUI.Style.Db.Primary),
                new AntdUI.Column("age", "年龄").SetTitle("年龄", "Table.Column.age").SetAlign(),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address"),
                new AntdUI.Column("company", "公司").SetTitle("公司", "Table.Column.company"),
                new AntdUI.Column("city", "城市").SetTitle("城市", "Table.Column.city")
            };
            table1.DataSource = BuildFlat();
            UpdateCount();
        }

        List<VirtualRow> BuildFlat()
        {
            string[] companies = { "Ant Design", "Tencent", "Alibaba", "ByteDance", "Baidu", "JD", "Meituan", "NetEase" };
            string[] cities = { "北京", "上海", "广州", "深圳", "杭州", "成都", "南京", "武汉" };
            string name = AntdUI.Localization.Get("Table.Data.Name3", "胡彦祖");
            var list = new List<VirtualRow>(10000);
            for (int i = 0; i < 10000; i++)
            {
                list.Add(new VirtualRow(i + 1, name + " " + (i + 1), 20 + i % 40, (i + 1) + " Lake Park Street", companies[i % companies.Length], cities[i % cities.Length]));
            }
            return list;
        }

        List<VirtualRow> BuildTree()
        {
            string[] companies = { "Ant Design", "Tencent", "Alibaba", "ByteDance", "Baidu", "JD", "Meituan", "NetEase" };
            string[] cities = { "北京", "上海", "广州", "深圳", "杭州", "成都", "南京", "武汉" };
            string name = AntdUI.Localization.Get("Table.Data.Name3", "胡彦祖");
            var list = new List<VirtualRow>(300);
            int id = 1;
            for (int i = 0; i < 300; i++)
            {
                var parent = new VirtualRow(id, name + " " + id, 20 + i % 40, (i + 1) + " Lake Park Street", companies[i % companies.Length], cities[i % cities.Length])
                {
                    Sub = new List<VirtualRow>()
                };
                id++;
                for (int j = 0; j < 5; j++)
                {
                    parent.Sub.Add(new VirtualRow(id, name + " " + id, 18 + j * 4, (i + 1) + " Lake Park Street", companies[i % companies.Length], cities[i % cities.Length]));
                    id++;
                }
                list.Add(parent);
            }
            return list;
        }

        void UpdateCount()
        {
            int count = 0;
            if (table1.DataSource is IEnumerable<VirtualRow> list)
            {
                foreach (var it in list)
                {
                    count++;
                    if (it.Sub != null) count += it.Sub.Count;
                }
            }
            labelCount.Text = string.Format(AntdUI.Localization.Get("Table.dVirtual.count", "共 {0} 行"), count);
        }

        private void switchTree_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            var name = table1.Columns["name"];
            if (name != null) name.SetTree(e.Value ? "Sub" : null);
            table1.DefaultExpand = false;
            table1.DataSource = e.Value ? BuildTree() : BuildFlat();
            UpdateCount();
            table1.Refresh();
        }

        [TableRow]

        public partial class VirtualRow
        {
            public VirtualRow(int index, string name, int age, string address, string company, string city)
            {
                id = index;
                this.name = name;
                this.age = age;
                this.address = address;
                this.company = company;
                this.city = city;
            }

            public bool check { get; set; }
            public int id { get; set; }
            public string name { get; set; }
            public int age { get; set; }
            public string address { get; set; }
            public string company { get; set; }
            public string city { get; set; }
            public List<VirtualRow> Sub { get; set; }
        }
    }
}
