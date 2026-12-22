// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable08 : UserControl
    {
        readonly AntdUI.BaseForm form;
        readonly BindingList<Person> data;

        public ModuleTable08(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            editableTable1.Columns = new AntdUI.ColumnCollection {
                new AntdUI.ColumnCheck("check").SetFixed(),                                             // 复选列（表头全选）
                new AntdUI.Column("id", "编号", AntdUI.ColumnAlign.Center),               // 只读列
                new AntdUI.Column("name", "姓名"),                                       // 文本编辑 + 必填
                new AntdUI.Column("online", "状态", AntdUI.ColumnAlign.Center),           // 徽标 CellBadge
                new AntdUI.ColumnSwitch("enable", "启用", AntdUI.ColumnAlign.Center),                  // 开关列
                new AntdUI.Column("age", "年龄").SetAlign(),                              // 数字编辑 + 范围
                new AntdUI.Column("salary", "工资").SetAlign(),                          // 数字编辑（小数）
                new AntdUI.ColumnSelect("city", "城市").SetItems(Table.GetCities()).SetWidthAuto().SetAlign(), // 下拉编辑（存编码显名称）
                new AntdUI.Column("date", "生日", AntdUI.ColumnAlign.Center).SetDisplayFormat("yyyy-MM-dd"), // 日期编辑
                new AntdUI.Column("address", "住址").SetEllipsis()                       // 文本编辑 + 最大长度
            };

            data = new BindingList<Person>(new List<Person> {
                new Person(1, "张三", 28) { salary = 6500.5m, city = 110000, address = "北京市海淀区" },
                new Person(2, "李四", 36) { salary = 8800m, city = 310000, address = "上海市浦东新区" },
                new Person(3, "王五", 45) { salary = 12000m, city = 440100, address = "广州市天河区" }
            });

            editableTable1.SetEditor("name", AntdUI.TEditorType.Text).SetRequired(true);
            editableTable1.SetEditor("age", AntdUI.TEditorType.Number).SetRequired(true).SetRange(1, 120);
            editableTable1.SetEditor("salary", AntdUI.TEditorType.Number).SetRange(0, 999999);
            editableTable1.SetEditor("city", AntdUI.TEditorType.Select).SetItems(Demo.Table.GetCities().ToArray());
            editableTable1.SetEditor("date", AntdUI.TEditorType.Date);
            editableTable1.SetEditor("address", AntdUI.TEditorType.Text).SetMaxLength(12);

            editableTable1.Binding(data);

            editableTable1.RowSaving += (s, e) =>
            {
                if (e.Record is Person p && p.name == "test")
                {
                    e.Cancel = true;
                    AntdUI.Message.warn(form, AntdUI.Localization.Get("Table.dEditRow.reject", "服务端校验失败：姓名不能为 test"));
                }
            };
            editableTable1.RowSaved += (s, e) => AntdUI.Message.success(form, AntdUI.Localization.Get("Table.dEditRow.saved", "已保存"));
            editableTable1.RowDeleted += (s, e) => AntdUI.Message.success(form, AntdUI.Localization.Get("Table.dEditRow.deleted", "已删除"));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            editableTable1.AddRecord(new Person(data.Count + 1, "", null));
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (data.Count > 0) editableTable1.BeginRowEdit(data[0]);
        }

        [TableRow]

        public partial class Person : AntdUI.NotifyProperty
        {
            public Person(int index, string name, int? age)
            {
                id = index;
                _name = name;
                _age = age;
                _date = DateTime.Now.AddDays(-index * 30);
                _enable = index % 2 == 1;
                _online = (index % 3) switch
                {
                    0 => new AntdUI.CellBadge(AntdUI.TState.Success, AntdUI.Localization.Get("Table.Data.Online", "在线")),
                    1 => new AntdUI.CellBadge(AntdUI.TState.Processing, AntdUI.Localization.Get("Table.Data.Online.Processing", "处置中")),
                    _ => new AntdUI.CellBadge(AntdUI.TState.Default, AntdUI.Localization.Get("Table.Data.Online.Default", "常规"))
                };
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

            AntdUI.CellBadge _online;
            public AntdUI.CellBadge online
            {
                get => _online;
                set
                {
                    _online = value;
                    OnPropertyChanged();
                }
            }

            bool _enable;
            public bool enable
            {
                get => _enable;
                set
                {
                    if (_enable == value) return;
                    _enable = value;
                    OnPropertyChanged();
                }
            }

            int? _age;
            public int? age
            {
                get => _age;
                set
                {
                    if (_age == value) return;
                    _age = value;
                    OnPropertyChanged();
                }
            }

            decimal? _salary;
            public decimal? salary
            {
                get => _salary;
                set
                {
                    if (_salary == value) return;
                    _salary = value;
                    OnPropertyChanged();
                }
            }

            int? _city;
            public int? city
            {
                get => _city;
                set
                {
                    if (_city == value) return;
                    _city = value;
                    OnPropertyChanged();
                }
            }

            DateTime? _date;
            public DateTime? date
            {
                get => _date;
                set
                {
                    if (_date == value) return;
                    _date = value;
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
