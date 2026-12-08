using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleDescriptions05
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
            AntdUI.DescriptionsItem descriptionsItem8 = new AntdUI.DescriptionsItem();
            AntdUI.DescriptionsItem descriptionsItem9 = new AntdUI.DescriptionsItem();
            AntdUI.DescriptionsItem descriptionsItem10 = new AntdUI.DescriptionsItem();
            descriptions1 = new AntdUI.Descriptions();
            SuspendLayout();
            // 
            // descriptions1
            // 
            descriptions1.Bordered = true;
            descriptions1.Dock = DockStyle.Fill;
            descriptions1.ItemLayout = AntdUI.TDescriptionsLayout.Vertical;
            descriptionsItem1.Label = "Product";
            descriptionsItem1.Text = "Cloud Database";
            descriptionsItem2.Label = "Billing Mode";
            descriptionsItem2.Text = "Prepaid";
            descriptionsItem3.Label = "Automatic Renewal";
            descriptionsItem3.Text = "YES";
            descriptionsItem4.Label = "Order time";
            descriptionsItem4.Text = "2018-04-24 18:00:00";
            descriptionsItem5.Label = "Usage Time";
            descriptionsItem5.Span = 2;
            descriptionsItem5.Text = "2019-04-24 18:00:00";
            descriptionsItem6.ContentType = AntdUI.TDescriptionsContentType.Badge;
            descriptionsItem6.Label = "Status";
            descriptionsItem6.Span = 3;
            descriptionsItem6.State = AntdUI.TState.Processing;
            descriptionsItem6.Text = "Running";
            descriptionsItem7.Label = "Negotiated Amount";
            descriptionsItem7.Text = "$80.00";
            descriptionsItem8.Label = "Discount";
            descriptionsItem8.Text = "$20.00";
            descriptionsItem9.Label = "Official Receipts";
            descriptionsItem9.Text = "$60.00";
            descriptionsItem10.Label = "Config Info";
            descriptionsItem10.Span = 3;
            descriptionsItem10.Text = "Data disk type: MongoDB\nDatabase version: 3.4\nPackage: dds.mongo.mid\nStorage space: 10 GB\nReplication factor: 3\nRegion: East China 1";
            descriptions1.Items.Add(descriptionsItem1);
            descriptions1.Items.Add(descriptionsItem2);
            descriptions1.Items.Add(descriptionsItem3);
            descriptions1.Items.Add(descriptionsItem4);
            descriptions1.Items.Add(descriptionsItem5);
            descriptions1.Items.Add(descriptionsItem6);
            descriptions1.Items.Add(descriptionsItem7);
            descriptions1.Items.Add(descriptionsItem8);
            descriptions1.Items.Add(descriptionsItem9);
            descriptions1.Items.Add(descriptionsItem10);
            descriptions1.Location = new Point(0, 0);
            descriptions1.Name = "descriptions1";
            descriptions1.Padding = new Padding(4);
            descriptions1.Size = new Size(800, 478);
            descriptions1.TabIndex = 0;
            descriptions1.Title = "User Info";
            // 
            // ModuleDescriptions05
            // 
            Controls.Add(descriptions1);
            Name = "ModuleDescriptions05";
            Size = new Size(800, 478);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Descriptions descriptions1;
    }
}
