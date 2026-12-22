using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleTable01
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            table1 = new AntdUI.Table();
            SuspendLayout();
            // 
            // table1
            // 
            table1.AutoSizeColumnsMode = AntdUI.ColumnsMode.Fill;
            table1.Bordered = true;
            table1.Dock = DockStyle.Fill;
            table1.Location = new Point(0, 0);
            table1.Name = "table1";
            table1.Radius = 6;
            table1.Size = new Size(732, 200);
            table1.TabIndex = 0;
            table1.CellClick += table1_CellClick;
            table1.CellButtonClick += table1_CellButtonClick;
            // 
            // ModuleTable01
            // 
            Controls.Add(table1);
            Name = "ModuleTable01";
            Size = new Size(732, 200);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Table table1;
    }
}
