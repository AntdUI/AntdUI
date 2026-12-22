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
    public partial class ModuleTable07 : UserControl
    {
        AntdUI.BaseForm form;
        readonly List<EditCellRow> data;

        public ModuleTable07(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name"),
                new AntdUI.Column("age", "年龄").SetTitle("年龄", "Table.Column.age").SetAlign(),
                new AntdUI.Column("address", "住址").SetTitle("住址", "Table.Column.address"),
                new AntdUI.Column("date", "日期").SetTitle("日期", "Table.Column.date").SetDisplayFormat("yyyy-MM-dd"),
                new AntdUI.Column("btns", "操作").SetTitle("操作", "Table.Column.action")
            };

            data = new List<EditCellRow> {
                new EditCellRow(1, "John Brown", 32, "New York No. 1 Lake Park", new DateTime(1992, 5, 12)),
                new EditCellRow(2, "Jim Green", 42, "London No. 1 Lake Park", new DateTime(1982, 8, 23)),
                new EditCellRow(3, "Joe Black", 32, "Sydney No. 1 Lake Park", new DateTime(1992, 11, 2)),
                new EditCellRow(4, "Lucy White", 28, "Paris No. 1 Lake Park", new DateTime(1996, 2, 18))
            };

            selectEditMode.Items.AddRange(new AntdUI.SelectItem[] {
                new AntdUI.SelectItem(AntdUI.TEditMode.Click),
                new AntdUI.SelectItem(AntdUI.TEditMode.DoubleClick)
            });
            selectEditStyle.Items.AddRange(new AntdUI.SelectItem[] {
                new AntdUI.SelectItem(AntdUI.TEditInputStyle.Default),
                new AntdUI.SelectItem(AntdUI.TEditInputStyle.Full),
                new AntdUI.SelectItem(AntdUI.TEditInputStyle.Excel)
            });
            selectEditMode.SelectedIndex = 0;
            selectEditStyle.SelectedIndex = 0;

            table1.EditMode = AntdUI.TEditMode.Click;
            table1.EditInputStyle = AntdUI.TEditInputStyle.Default;
            table1.DataSource = data;
        }

        private void selectEditMode_SelectedValueChanged(object sender, AntdUI.ObjectNEventArgs e)
        {
            table1.EditMode = e.Value is AntdUI.TEditMode v ? v : AntdUI.TEditMode.Click;
        }

        private void selectEditStyle_SelectedValueChanged(object sender, AntdUI.ObjectNEventArgs e)
        {
            table1.EditInputStyle = e.Value is AntdUI.TEditInputStyle v ? v : AntdUI.TEditInputStyle.Default;
        }

        private bool table1_CellBeginEdit(object sender, AntdUI.TableEventArgs e)
        {
            if (e.Column == null) return true;
            return e.Column.Key != "btns";
        }

        private bool table1_CellEndEdit(object sender, AntdUI.TableEndEditEventArgs e)
        {
            if (e.Column != null && e.Record is EditCellRow)
            {
                AntdUI.Message.success(form, AntdUI.Localization.Get("Table.dEditCell.edited", "已修改") + " · " + e.Column.Title + " = " + e.Value);
            }
            return true;
        }

        private void table1_CellButtonClick(object sender, AntdUI.TableButtonEventArgs e)
        {
            if (e.Record is EditCellRow row && e.Btn.Id == "edit") table1.EnterEditMode(e.RowIndex, 2);
        }

        [TableRow]

        public partial class EditCellRow : AntdUI.NotifyProperty
        {
            public EditCellRow(int index, string name, int age, string address, DateTime date)
            {
                id = index;
                _name = name;
                _age = age;
                _address = address;
                _date = date;
                btns = new AntdUI.CellLink[] {
                    new AntdUI.CellButton("edit", AntdUI.Localization.Get("Table.dEditCell.edit", "编辑"), AntdUI.TTypeMini.Primary)
                };
            }

            public int id { get; set; }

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

            public AntdUI.CellLink[] btns { get; set; }
        }
    }
}
