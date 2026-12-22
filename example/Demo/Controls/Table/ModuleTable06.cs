// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable06 : UserControl
    {
        public ModuleTable06(AntdUI.BaseForm form)
        {
            InitializeComponent();
            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("col1", "列 1").SetTitle("列 1", "Table.Column.column1"),
                new AntdUI.Column("col2", "列 2").SetTitle("列 2", "Table.Column.column2"),
                new AntdUI.Column("col3", "列 3").SetTitle("列 3", "Table.Column.column3"),
                new AntdUI.Column("col4", "列 4").SetTitle("列 4", "Table.Column.column4"),
                new AntdUI.Column("col5", "列 5").SetTitle("列 5", "Table.Column.column5"),
                new AntdUI.Column("col6", "列 6").SetTitle("列 6", "Table.Column.column6"),
                new AntdUI.Column("col7", "列 7").SetTitle("列 7", "Table.Column.column7"),
                new AntdUI.Column("col8", "列 8").SetTitle("列 8", "Table.Column.column8")
            };
            table1.DataSource = new List<HideRow> {
                new HideRow("Park A"),
                new HideRow("Park B")
            };
        }

        private void check_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            if (sender is AntdUI.Checkbox cb && cb.Tag is string key)
            {
                var column = table1.Columns[key];
                if (column != null) column.Visible = e.Value;
            }
        }

        [TableRow]

        public partial class HideRow
        {
            public HideRow(string value)
            {
                col1 = col2 = col3 = col4 = col5 = col6 = col7 = col8 = value;
            }

            public string col1 { get; set; }
            public string col2 { get; set; }
            public string col3 { get; set; }
            public string col4 { get; set; }
            public string col5 { get; set; }
            public string col6 { get; set; }
            public string col7 { get; set; }
            public string col8 { get; set; }
        }
    }
}
