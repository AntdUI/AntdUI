using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleDescriptions06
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
            descriptions1 = new AntdUI.Descriptions();
            SuspendLayout();
            // 
            // descriptions1
            // 
            descriptions1.Bordered = true;
            descriptions1.Column = 2;
            descriptions1.Dock = DockStyle.Fill;
            descriptionsItem1.Label = "UserName";
            descriptionsItem1.Text = "Zhou Maomao";
            descriptionsItem2.Label = "Live";
            descriptionsItem2.Text = "Hangzhou, Zhejiang";
            descriptionsItem3.Label = "Remark";
            descriptionsItem3.Span = 2;
            descriptionsItem3.Text = "empty";
            descriptionsItem4.Label = "Address";
            descriptionsItem4.Span = 2;
            descriptionsItem4.Text = "No. 18, Wantang Road, Xihu District, Hangzhou, Zhejiang, China";
            descriptions1.Items.Add(descriptionsItem1);
            descriptions1.Items.Add(descriptionsItem2);
            descriptions1.Items.Add(descriptionsItem3);
            descriptions1.Items.Add(descriptionsItem4);
            descriptions1.Location = new Point(0, 0);
            descriptions1.Name = "descriptions1";
            descriptions1.Padding = new Padding(4);
            descriptions1.Size = new Size(800, 150);
            descriptions1.TabIndex = 0;
            descriptions1.Title = "User Info";
            // 
            // ModuleDescriptions06
            // 
            Controls.Add(descriptions1);
            Name = "ModuleDescriptions06";
            Size = new Size(800, 150);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Descriptions descriptions1;
    }
}
