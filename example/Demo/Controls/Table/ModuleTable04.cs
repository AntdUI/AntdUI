// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable04 : UserControl
    {
        public ModuleTable04(AntdUI.BaseForm form)
        {
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name").SetTree("Sub"),
                new AntdUI.Column("age", "年龄").SetTitle("年龄", "Table.Column.age"),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address")
            };
            table1.DataSource = new List<TreeRow> {
                new TreeRow("John Brown", 32, "New York No. 1 Lake Park") {
                    Sub = new List<TreeRow> {
                        new TreeRow("John Brown Jr.", 12, "New York No. 1 Lake Park") {
                            Sub = new List<TreeRow> {
                                new TreeRow("Emily Brown", 8, "New York No. 1 Lake Park")
                            }
                        },
                        new TreeRow("Lily Brown", 10, "New York No. 2 Lake Park")
                    }
                },
                new TreeRow("Jim Green", 42, "London No. 1 Lake Park") {
                    Sub = new List<TreeRow> {
                        new TreeRow("Jack Green", 18, "London No. 1 Lake Park")
                    }
                },
                new TreeRow("Joe Black", 32, "Sydney No. 1 Lake Park") {
                    Sub = new List<TreeRow> {
                        new TreeRow("Joe Black Jr.", 6, "Sydney No. 1 Lake Park")
                    }
                }
            };
        }

        [TableRow]

        public partial class TreeRow
        {
            public TreeRow(string name, int age, string address)
            {
                this.name = name;
                this.age = age;
                this.address = address;
            }

            public string name { get; set; }
            public int age { get; set; }
            public string address { get; set; }
            public List<TreeRow> Sub { get; set; }
        }
    }
}
