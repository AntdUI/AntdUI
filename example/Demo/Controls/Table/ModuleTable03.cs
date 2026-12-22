// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable03 : UserControl
    {
        AntdUI.BaseForm form;

        public ModuleTable03(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name").SetDefaultFilter(typeof(string)).SetSortOrder(),
                new AntdUI.ColumnSelect("hobby", "爱好").SetItems(Table.GetEHobbies()).SetDefaultFilter(typeof(int)).SetAlign().SetWidthAuto().SetLocalizationTitleID("Table.Column."),
                new AntdUI.Column("age", "年龄").SetTitle("年龄", "Table.Column.age").SetSortOrder(),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address").SetDefaultFilter(typeof(string))
            };
            table1.DataSource = new List<FilterRow> {
                new FilterRow(1, "Jim Green", 42, "London No. 1 Lake Park"),
                new FilterRow(2, "John Brown", 32, "New York No. 1 Lake Park"),
                new FilterRow(3, "Joe Black", 32, "Sydney No. 1 Lake Park"),
                new FilterRow(4, "Jim Red", 32, "London No. 2 Lake Park")
            };
        }

        private void table1_FilterPopupEnd(object sender, AntdUI.TableFilterPopupEndEventArgs e)
        {
            AntdUI.Notification.info(form,
                AntdUI.Localization.Get("Table.dFilter.result", "筛选结果"),
                AntdUI.Localization.Get("Table.dFilter.count", "共筛选到 {0} 条结果。").Replace("{0}", (e.Records == null ? 0 : e.Records.Length).ToString()),
                AntdUI.TAlignFrom.Top);
        }

        [TableRow]

        public partial class FilterRow : AntdUI.NotifyProperty
        {
            public FilterRow(int index, string name, int age, string address)
            {
                id = index;
                _hobby = index;
                if (_hobby > 3) _hobby = _hobby - 3;
                this.name = name;
                this.age = age;
                this.address = address;
            }

            public int id { get; set; }
            public string name { get; set; }
            public int age { get; set; }
            int _hobby;
            public int hobby
            {
                get => _hobby;
                set
                {
                    if (_hobby == value) return;
                    _hobby = value;
                    OnPropertyChanged();
                }
            }
            public string address { get; set; }
        }
    }
}
