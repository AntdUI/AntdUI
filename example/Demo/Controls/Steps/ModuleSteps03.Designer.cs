using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSteps03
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
            AntdUI.StepsItem stepsItem1 = new AntdUI.StepsItem();
            AntdUI.StepsItem stepsItem2 = new AntdUI.StepsItem();
            AntdUI.StepsItem stepsItem3 = new AntdUI.StepsItem();
            AntdUI.StepsItem stepsItem4 = new AntdUI.StepsItem();
            AntdUI.StepsItem stepsItem5 = new AntdUI.StepsItem();
            AntdUI.StepsItem stepsItem6 = new AntdUI.StepsItem();
            steps1 = new AntdUI.Steps();
            steps2 = new AntdUI.Steps();
            SuspendLayout();
            // 
            // steps1
            // 
            steps1.Current = 1;
            steps1.Dock = DockStyle.Left;
            stepsItem1.Description = "This is a content.";
            stepsItem1.Title = "Finished";
            stepsItem2.Description = "This is a content.";
            stepsItem2.Title = "In Progress";
            stepsItem3.Description = "This is a content.";
            stepsItem3.Title = "Waiting";
            steps1.Items.Add(stepsItem1);
            steps1.Items.Add(stepsItem2);
            steps1.Items.Add(stepsItem3);
            steps1.Location = new Point(220, 0);
            steps1.Name = "steps1";
            steps1.Padding = new Padding(10, 0, 0, 0);
            steps1.Size = new Size(220, 226);
            steps1.TabIndex = 0;
            steps1.Vertical = true;
            steps1.Click += steps_Click;
            // 
            // steps2
            // 
            steps2.Current = 1;
            steps2.Dock = DockStyle.Left;
            stepsItem4.Description = "This is a content.";
            stepsItem4.Title = "Finished";
            stepsItem5.Description = "This is a content.";
            stepsItem5.Title = "In Progress";
            stepsItem6.Description = "This is a content.";
            stepsItem6.Title = "Waiting";
            steps2.Items.Add(stepsItem4);
            steps2.Items.Add(stepsItem5);
            steps2.Items.Add(stepsItem6);
            steps2.Location = new Point(0, 0);
            steps2.Name = "steps2";
            steps2.Padding = new Padding(10, 0, 0, 0);
            steps2.Size = new Size(220, 226);
            steps2.TabIndex = 1;
            steps2.Vertical = true;
            steps2.Click += steps_Click;
            // 
            // ModuleSteps03
            // 
            Controls.Add(steps1);
            Controls.Add(steps2);
            Name = "ModuleSteps03";
            Size = new Size(845, 226);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Steps steps1;
        private AntdUI.Steps steps2;
    }
}
