using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleDescriptions04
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
            descriptions1 = new AntdUI.Descriptions();
            SuspendLayout();
            // 
            // descriptions1
            // 
            descriptions1.Dock = DockStyle.Fill;
            descriptions1.ItemLayout = AntdUI.TDescriptionsLayout.Vertical;
            descriptionsItem1.Label = "UserName";
            descriptionsItem1.Text = "Zhou Maomao";
            descriptionsItem2.Label = "Telephone";
            descriptionsItem2.Text = "18100000000";
            descriptionsItem3.Label = "Live";
            descriptionsItem3.Text = "Hangzhou, Zhejiang";
            descriptionsItem4.Label = "Address";
            descriptionsItem4.Span = 2;
            descriptionsItem4.Text = "No. 18, Wantang Road, Xihu District, Hangzhou, Zhejiang, China";
            descriptionsItem5.Label = "Remark";
            descriptionsItem5.Text = "empty";
            descriptions1.Items.Add(descriptionsItem1);
            descriptions1.Items.Add(descriptionsItem2);
            descriptions1.Items.Add(descriptionsItem3);
            descriptions1.Items.Add(descriptionsItem4);
            descriptions1.Items.Add(descriptionsItem5);
            descriptions1.Location = new Point(0, 0);
            descriptions1.Name = "descriptions1";
            descriptions1.Padding = new Padding(4);
            descriptions1.Size = new Size(845, 128);
            descriptions1.TabIndex = 0;
            descriptions1.Title = "User Info";
            // 
            // ModuleDescriptions04
            // 
            Controls.Add(descriptions1);
            Name = "ModuleDescriptions04";
            Size = new Size(845, 128);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Descriptions descriptions1;
    }
}
