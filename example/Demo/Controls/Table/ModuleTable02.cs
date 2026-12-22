// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable02 : UserControl
    {
        AntdUI.BaseForm form;
        readonly List<SelectRow> data;
        bool useCheck = true;

        public ModuleTable02(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();

            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.ColumnCheck("check").SetWidth(60),
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name").SetStyle(null, AntdUI.Style.Db.Primary),
                new AntdUI.Column("age", "年龄").SetTitle("年龄", "Table.Column.age").SetWidth(100),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address")
            };
            data = new List<SelectRow> {
                new SelectRow(1, "John Brown", 32, "New York No. 1 Lake Park"),
                new SelectRow(2, "Jim Green", 42, "London No. 1 Lake Park"),
                new SelectRow(3, "Joe Black", 32, "Sydney No. 1 Lake Park"),
                new SelectRow(4, "Disabled User", 99, "Sydney No. 1 Lake Park")
            };
            RebuildColumns();
        }

        void RebuildColumns()
        {
            table1.Columns = new AntdUI.ColumnCollection {
                useCheck ? new AntdUI.ColumnCheck("check").SetWidth(60) : new AntdUI.ColumnRadio("radio", "单选").SetTitle("单选", "Table.Column.radio").SetWidth(60),
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name").SetStyle(null, AntdUI.Style.Db.Primary),
                new AntdUI.Column("age", "年龄").SetTitle("年龄", "Table.Column.age").SetWidth(100),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address")
            };
            table1.DataSource = data;
            table1.SetRowEnable(data[data.Count - 1], false);
        }

        private void radioMode_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (!e.Value) return;
            useCheck = sender == rbCheck;
            foreach (var row in data)
            {
                row.check = false;
                row.radio = false;
            }
            RebuildColumns();
        }

        private void btnRandom_Click(object sender, EventArgs e)
        {
            if (data.Count <= 1) return;
            int index = Random.Shared.Next(data.Count - 1);
            foreach (var row in data)
            {
                row.check = false;
                row.radio = false;
            }
            if (useCheck) data[index].check = true;
            else data[index].radio = true;
            table1.SetSelected(index);
            AntdUI.Message.info(form, AntdUI.Localization.Get("Table.dSelect.randomInfo", "选中了第 {0} 行").Replace("{0}", (index + 1).ToString()));
        }

        [TableRow]

        public partial class SelectRow : AntdUI.NotifyProperty
        {
            public SelectRow(int index, string name, int age, string address)
            {
                id = index;
                _name = name;
                _age = age;
                _address = address;
            }

            public int id { get; set; }

            bool _check;
            public bool check
            {
                get => _check;
                set
                {
                    if (_check == value) return;
                    _check = value;
                    OnPropertyChanged();
                }
            }

            bool _radio;
            public bool radio
            {
                get => _radio;
                set
                {
                    if (_radio == value) return;
                    _radio = value;
                    OnPropertyChanged();
                }
            }

            string _name;
            public string name
            {
                get => _name;
                set
                {
                    if (_name == value) return;
                    _name = value;
                    OnPropertyChanged();
                }
            }

            int _age;
            public int age
            {
                get => _age;
                set
                {
                    if (_age == value) return;
                    _age = value;
                    OnPropertyChanged();
                }
            }

            string _address;
            public string address
            {
                get => _address;
                set
                {
                    if (_address == value) return;
                    _address = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
