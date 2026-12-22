// Copyright (C) Tom <17379620>. All Rights Reserved.
// AntdUI WinForm Library | Licensed under Apache-2.0 License
// Gitee: https://gitee.com/AntdUI/AntdUI
// GitHub: https://github.com/AntdUI/AntdUI
// GitCode: https://gitcode.com/AntdUI/AntdUI

using System.Collections.Generic;
using System.Windows.Forms;

namespace Demo.Controls
{
    public partial class ModuleTable01 : UserControl
    {
        AntdUI.BaseForm form;
        readonly List<BasicRow> data;

        public ModuleTable01(AntdUI.BaseForm _form)
        {
            form = _form;
            InitializeComponent();

            table1.Columns = new AntdUI.ColumnCollection {
                new AntdUI.Column("name", "Name").SetStyle(null, AntdUI.Style.Db.Primary),
                new AntdUI.Column("age", "Age"),
                new AntdUI.Column("address", "Address"),
                new AntdUI.Column("tags", "Tags"),
                new AntdUI.Column("action", "Action").SetRender((value,record,i)=>new AntdUI.CellLink[] {
                    new AntdUI.CellLink("invite", "Invite " + ((BasicRow)record).name),
                    new AntdUI.CellLink("delete", "Delete")
                })
            };
            data = new List<BasicRow> {
                new BasicRow(1, "John Brown", 32, "New York No. 1 Lake Park", new AntdUI.CellTag[] {
                    new AntdUI.CellTag("NICE", AntdUI.TTypeMini.Success),
                    new AntdUI.CellTag("DEVELOPER", AntdUI.TTypeMini.Info)
                }),
                new BasicRow(2, "Jim Green", 42, "London No. 1 Lake Park", new AntdUI.CellTag[] {
                    new AntdUI.CellTag("KAWAI", AntdUI.TTypeMini.Warn)
                }),
                new BasicRow(3, "Joe Black", 32, "Sydney No. 1 Lake Park", new AntdUI.CellTag[] {
                    new AntdUI.CellTag("COOL", AntdUI.TTypeMini.Success),
                    new AntdUI.CellTag("TEACHER", AntdUI.TTypeMini.Info)
                })
            };
            table1.DataSource = data;
        }

        private void table1_CellClick(object sender, AntdUI.TableClickEventArgs e)
        {
            if (e.Column?.Key == "name" && e.Record is BasicRow row) AntdUI.Message.info(form, row.name);
        }

        private void table1_CellButtonClick(object sender, AntdUI.TableButtonEventArgs e)
        {
            if (e.Record is not BasicRow row) return;
            if (e.Btn.Id == "invite")
            {
                AntdUI.Message.info(form, AntdUI.Localization.Get("Table.dBasic.invited", "已邀请") + " " + row.name);
            }
            else if (e.Btn.Id == "delete")
            {
                data.Remove(row);
                table1.DataSource = data;
                AntdUI.Message.success(form, AntdUI.Localization.Get("Table.dBasic.deleted", "已删除") + " " + row.name);
            }
        }

        [TableRow]

        public partial class BasicRow
        {
            public BasicRow(int index, string name, int age, string address, AntdUI.CellTag[] tags)
            {
                id = index;
                this.name = name;
                this.age = age;
                this.address = address;
                this.tags = tags;
            }

            public int id { get; set; }
            public string name { get; set; }
            public int age { get; set; }
            public string address { get; set; }
            public AntdUI.CellTag[] tags { get; set; }
        }
    }
}
