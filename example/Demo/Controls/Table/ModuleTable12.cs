// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable12 : UserControl
    {
        public ModuleTable12(AntdUI.BaseForm form)
        {
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("name", "姓名").SetTitle("姓名", "Table.Column.name"),
                new AntdUI.ColumnCheck("checkTitle", "不全选标题").SetColAlign().SetLocalizationTitleID("Table.Column."),
                new AntdUI.ColumnRadio("radio", "单选").SetLocalizationTitleID("Table.Column."),
                new AntdUI.Column("online", "状态", AntdUI.ColumnAlign.Center).SetLocalizationTitleID("Table.Column."),
                new AntdUI.Column("age", "年龄").SetAlign().SetLocalizationTitleID("Table.Column."),
                new AntdUI.Column("address", "住址").SetLocalizationTitleID("Table.Column.")
            };

            table1.StackedHeaderRows = new AntdUI.StackedHeaderRow[] {
                new AntdUI.StackedHeaderRow(
                    new AntdUI.StackedColumn("checkTitle,radio", AntdUI.Localization.Get("Table.dStacked.group1", "嘻嘻哈哈")).SetForeColor(Color.Red),
                    new AntdUI.StackedColumn("online,age", AntdUI.Localization.Get("Table.dStacked.group2", "牛马来了")))
            };

            table1.DataSource = new List<StackedRow> {
                new StackedRow("John Brown", false, false, AntdUI.TState.Success, 32, "New York No. 1 Lake Park"),
                new StackedRow("Jim Green", true, true, AntdUI.TState.Processing, 42, "London No. 1 Lake Park"),
                new StackedRow("Joe Black", false, false, AntdUI.TState.Default, 32, "Sydney No. 1 Lake Park"),
                new StackedRow("Jim Red", false, false, AntdUI.TState.Warn, 32, "London No. 2 Lake Park"),
                new StackedRow("Lucy White", false, false, AntdUI.TState.Success, 28, "Paris No. 1 Lake Park"),
                new StackedRow("Tom Black", false, false, AntdUI.TState.Error, 35, "Tokyo No. 1 Lake Park")
            };
        }

        [TableRow]

        public partial class StackedRow : AntdUI.NotifyProperty
        {
            public StackedRow(string name, bool checkTitle, bool radio, AntdUI.TState online, int age, string address)
            {
                _name = name;
                _checkTitle = checkTitle;
                _radio = radio;
                string text = online switch
                {
                    AntdUI.TState.Success => AntdUI.Localization.Get("Table.Data.Online", "在线"),
                    AntdUI.TState.Processing => AntdUI.Localization.Get("Table.Data.Online.Processing", "处置中"),
                    AntdUI.TState.Warn => AntdUI.Localization.Get("Table.Data.Online.Warn", "离开"),
                    AntdUI.TState.Error => AntdUI.Localization.Get("Table.Data.Online.Error", "离线"),
                    _ => AntdUI.Localization.Get("Table.Data.Online.Default", "常规")
                };
                _online = new AntdUI.CellBadge(online, text);
                _age = age;
                _address = address;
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

            bool _checkTitle;
            public bool checkTitle
            {
                get => _checkTitle;
                set
                {
                    if (_checkTitle == value) return;
                    _checkTitle = value;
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
