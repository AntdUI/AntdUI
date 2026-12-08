using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleDescriptions03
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
            AntdUI.DescriptionsItem descriptionsItem1 = new AntdUI.DescriptionsItem();
            AntdUI.DescriptionsItem descriptionsItem2 = new AntdUI.DescriptionsItem();
            AntdUI.DescriptionsItem descriptionsItem3 = new AntdUI.DescriptionsItem();
            AntdUI.DescriptionsItem descriptionsItem4 = new AntdUI.DescriptionsItem();
            AntdUI.DescriptionsItem descriptionsItem5 = new AntdUI.DescriptionsItem();
            AntdUI.DescriptionsItem descriptionsItem6 = new AntdUI.DescriptionsItem();
            AntdUI.DescriptionsItem descriptionsItem7 = new AntdUI.DescriptionsItem();
            rbLarge = new AntdUI.Radio();
            rbMedium = new AntdUI.Radio();
            rbSmall = new AntdUI.Radio();
            btnEdit = new AntdUI.Button();
            descriptions1 = new AntdUI.Descriptions();
            panel1 = new System.Windows.Forms.Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // rbLarge
            // 
            rbLarge.AutoSizeMode = AntdUI.TAutoSize.Width;
            rbLarge.Checked = true;
            rbLarge.Dock = DockStyle.Left;
            rbLarge.Location = new Point(0, 0);
            rbLarge.Name = "rbLarge";
            rbLarge.Size = new Size(61, 40);
            rbLarge.TabIndex = 0;
            rbLarge.Text = "large";
            rbLarge.CheckedChanged += size_CheckedChanged;
            // 
            // rbMedium
            // 
            rbMedium.AutoSizeMode = AntdUI.TAutoSize.Width;
            rbMedium.Dock = DockStyle.Left;
            rbMedium.Location = new Point(61, 0);
            rbMedium.Name = "rbMedium";
            rbMedium.Size = new Size(80, 40);
            rbMedium.TabIndex = 1;
            rbMedium.Text = "medium";
            rbMedium.CheckedChanged += size_CheckedChanged;
            // 
            // rbSmall
            // 
            rbSmall.AutoSizeMode = AntdUI.TAutoSize.Width;
            rbSmall.Dock = DockStyle.Left;
            rbSmall.Location = new Point(141, 0);
            rbSmall.Name = "rbSmall";
            rbSmall.Size = new Size(62, 40);
            rbSmall.TabIndex = 2;
            rbSmall.Text = "small";
            rbSmall.CheckedChanged += size_CheckedChanged;
            // 
            // btnEdit
            // 
            btnEdit.AutoSizeMode = AntdUI.TAutoSize.Width;
            btnEdit.Dock = DockStyle.Right;
            btnEdit.Location = new Point(799, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(46, 40);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit";
            btnEdit.Type = AntdUI.TTypeMini.Primary;
            btnEdit.Click += btnEdit_Click;
            // 
            // descriptions1
            // 
            descriptions1.Bordered = true;
            descriptions1.Dock = DockStyle.Fill;
            descriptionsItem1.Label = "Product";
            descriptionsItem1.Text = "Cloud Database";
            descriptionsItem2.Label = "Billing";
            descriptionsItem2.Text = "Prepaid";
            descriptionsItem3.Label = "Time";
            descriptionsItem3.Text = "18:00:00";
            descriptionsItem4.Label = "Amount";
            descriptionsItem4.Text = "$80.00";
            descriptionsItem5.Label = "Discount";
            descriptionsItem5.Text = "$20.00";
            descriptionsItem6.Label = "Official";
            descriptionsItem6.Text = "$60.00";
            descriptionsItem7.Label = "Config Info";
            descriptionsItem7.Span = 3;
            descriptionsItem7.Text = "Data disk type: MongoDB\nDatabase version: 3.4\nPackage: dds.mongo.mid\nStorage space: 10 GB\nReplication factor: 3\nRegion: East China 1";
            descriptions1.Items.Add(descriptionsItem1);
            descriptions1.Items.Add(descriptionsItem2);
            descriptions1.Items.Add(descriptionsItem3);
            descriptions1.Items.Add(descriptionsItem4);
            descriptions1.Items.Add(descriptionsItem5);
            descriptions1.Items.Add(descriptionsItem6);
            descriptions1.Items.Add(descriptionsItem7);
            descriptions1.Location = new Point(0, 40);
            descriptions1.Name = "descriptions1";
            descriptions1.Padding = new Padding(4);
            descriptions1.Size = new Size(845, 225);
            descriptions1.TabIndex = 1;
            descriptions1.Title = "Custom Size";
            // 
            // panel1
            // 
            panel1.Controls.Add(rbSmall);
            panel1.Controls.Add(rbMedium);
            panel1.Controls.Add(rbLarge);
            panel1.Controls.Add(btnEdit);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(845, 40);
            panel1.TabIndex = 0;
            // 
            // ModuleDescriptions03
            // 
            Controls.Add(descriptions1);
            Controls.Add(panel1);
            Name = "ModuleDescriptions03";
            Size = new Size(845, 265);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Radio rbLarge;
        private AntdUI.Radio rbMedium;
        private AntdUI.Radio rbSmall;
        private AntdUI.Button btnEdit;
        private AntdUI.Descriptions descriptions1;
        private System.Windows.Forms.Panel panel1;
    }
}
