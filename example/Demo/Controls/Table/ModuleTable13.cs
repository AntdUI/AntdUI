// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable13 : UserControl
    {
        readonly AntdUI.BaseForm form;
        readonly List<SummaryRow> data;

        public ModuleTable13(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.ColumnCheck("check").SetFixed(),
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name"),
                new AntdUI.Column("age", "年龄").SetTitle("年龄", "Table.Column.age").SetStyle(AntdUI.Style.Db.WarningBg).SetColStyle(AntdUI.Style.Db.WarningBg).SetAlign().SetSummaryItem(AntdUI.TSummaryType.AVG),
                new AntdUI.ColumnSelect("hobby", "爱好").SetItems(Table.GetEHobbies()).SetWidthAuto().SetTitle("爱好", "Table.Column.hobby").SetAlign(),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address"),
                new AntdUI.Column("date", "日期").SetTitle("日期", "Table.Column.date").SetDisplayFormat("yyyy-MM-dd").SetSummaryItem(AntdUI.TSummaryType.Custom, AntdUI.Localization.Get("Table.dSummary.customFormat", "20后 {0:0} 位"))
            };

            data = new List<SummaryRow>();
            string[] names = { "胡彦斌", "吴彦祖", "胡彦祖", "张三", "李四", "王五", "赵六", "钱七", "孙八", "周九" };
            string[] addresses = { "北京市海淀区", "上海市浦东新区", "广州市天河区", "深圳市南山区", "杭州市西湖区", "成都市武侯区", "南京市玄武区", "武汉市洪山区", "西安市雁塔区", "重庆市渝北区" };
            for (int i = 0; i < names.Length; i++)
            {
                data.Add(new SummaryRow(i + 1, names[i], 20 + i * 3, i % 4, addresses[i], new DateTime(2000 + i, 1 + i % 12, 1 + i)));
            }
            table1.DataSource = data;

            //设置总结栏
            SummarySet();
            table1.CustomSummaryCalculate += table1_CustomSummaryCalculate;
        }

        private void checkCustomSummary_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            table1.MultipleRows = e.Value;
            table1.SummaryCustomize = e.Value;
            SummarySet();
        }

        private void table1_CustomSummaryCalculate(object sender, AntdUI.TableCustomSummaryEventArgs e)
        {
            if (!e.Finalize && e.Record is SummaryRow item && item.date.Year > 1999)
            {
                e.TotalValue = 1;
            }
        }

        void SummarySet()
        {
            if (table1.SummaryCustomize)
            {
                table1.OnUpdateSummaries();
                return;
            }
            table1.Summary = new Dictionary<string, object>
            {
                { "age", data.Any() ? (int)data.Average(x => x.age) : 0 },
                { "address", FormatSummaryStr(data.Sum(x => string.IsNullOrEmpty(x.address) ? 0 : x.address.Split('\n').Length), "address", "地址") },
                { "hobby", FormatSummaryStr(data.Select(x => x.hobby).Distinct().Count(), "hobby", "爱好") },
                { "date", string.Format(AntdUI.Localization.Get("Table.dSummary.customFormat", "20后 {0:0} 位"), data.Count(x => x.date.Year > 1999)) }
            };
        }

        string FormatSummaryStr(int count, string id, string text)
            => string.Format(AntdUI.Localization.Get("Table.Data.FormatSummary", "共{0}种{1}"), count, AntdUI.Localization.Get("Table.Column." + id, text));

        [TableRow]

        public partial class SummaryRow : AntdUI.NotifyProperty
        {
            public SummaryRow(int index, string name, int age, int hobby, string address, DateTime date)
            {
                id = index;
                _name = name;
                _age = age;
                _hobby = hobby;
                _address = address;
                _date = date;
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

            DateTime _date;
            public DateTime date
            {
                get => _date;
                set
                {
                    if (_date == value) return;
                    _date = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
