using AntdUI;
using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSteps06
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
            AntdUI.StepsItem stepsItem7 = new AntdUI.StepsItem();
            AntdUI.StepsItem stepsItem8 = new AntdUI.StepsItem();
            AntdUI.StepsItem stepsItem9 = new AntdUI.StepsItem();
            AntdUI.StepsItem stepsItem10 = new AntdUI.StepsItem();
            AntdUI.StepsItem stepsItem11 = new AntdUI.StepsItem();
            AntdUI.StepsItem stepsItem12 = new AntdUI.StepsItem();
            steps1 = new AntdUI.Steps();
            steps2 = new AntdUI.Steps();
            steps3 = new AntdUI.Steps();
            steps4 = new AntdUI.Steps();
            SuspendLayout();
            // 
            // steps1
            // 
            steps1.Current = 1;
            steps1.Dock = DockStyle.Top;
            stepsItem1.Description = "This is a content.";
            stepsItem1.Title = "Finished";
            stepsItem2.Description = "This is a content.";
            stepsItem2.SubTitle = "Left 00:00:08";
            stepsItem2.Title = "In Progress";
            stepsItem3.Description = "This is a content.";
            stepsItem3.Title = "Waiting";
            steps1.Items.Add(stepsItem1);
            steps1.Items.Add(stepsItem2);
            steps1.Items.Add(stepsItem3);
            steps1.Location = new Point(0, 0);
            steps1.Name = "steps1";
            steps1.Size = new Size(845, 78);
            steps1.TabIndex = 0;
            steps1.Type = AntdUI.TStepType.Dot;
            steps1.Click += steps_Click;
            // 
            // steps2
            // 
            steps2.Current = 1;
            steps2.Dock = DockStyle.Top;
            stepsItem4.Description = "This is a content.";
            stepsItem4.Title = "Finished";
            stepsItem5.Description = "This is a content.";
            stepsItem5.SubTitle = "Left 00:00:08";
            stepsItem5.Title = "In Progress";
            stepsItem6.Description = "This is a content.";
            stepsItem6.Title = "Waiting";
            steps2.Items.Add(stepsItem4);
            steps2.Items.Add(stepsItem5);
            steps2.Items.Add(stepsItem6);
            steps2.Location = new Point(0, 78);
            steps2.Name = "steps2";
            steps2.Size = new Size(845, 78);
            steps2.Status = AntdUI.TStepState.Wait;
            steps2.TabIndex = 1;
            steps2.Type = AntdUI.TStepType.Dot;
            steps2.Click += steps_Click;
            // 
            // steps3
            // 
            steps3.Current = 1;
            steps3.Dock = DockStyle.Left;
            stepsItem7.Description = "This is a content.";
            stepsItem7.Title = "Finished";
            stepsItem8.Description = "This is a content.";
            stepsItem8.SubTitle = "Left 00:00:08";
            stepsItem8.Title = "In Progress";
            stepsItem9.Description = "This is a content.";
            stepsItem9.Title = "Waiting";
            steps3.Items.Add(stepsItem7);
            steps3.Items.Add(stepsItem8);
            steps3.Items.Add(stepsItem9);
            steps3.Location = new Point(0, 156);
            steps3.Name = "steps3";
            steps3.Padding = new Padding(10, 0, 0, 0);
            steps3.Size = new Size(220, 184);
            steps3.TabIndex = 2;
            steps3.Type = AntdUI.TStepType.Dot;
            steps3.Vertical = true;
            steps3.Click += steps_Click;
            // 
            // steps4
            // 
            steps4.Current = 1;
            steps4.Dock = DockStyle.Left;
            stepsItem10.Description = "This is a content.";
            stepsItem10.Title = "Finished";
            stepsItem11.Description = "This is a content.";
            stepsItem11.SubTitle = "Left 00:00:08";
            stepsItem11.Title = "In Progress";
            stepsItem12.Description = "This is a content.";
            stepsItem12.Title = "Waiting";
            steps4.Items.Add(stepsItem10);
            steps4.Items.Add(stepsItem11);
            steps4.Items.Add(stepsItem12);
            steps4.Location = new Point(220, 156);
            steps4.Name = "steps4";
            steps4.Padding = new Padding(10, 0, 0, 0);
            steps4.Size = new Size(220, 184);
            steps4.Status = AntdUI.TStepState.Wait;
            steps4.TabIndex = 3;
            steps4.Type = AntdUI.TStepType.Dot;
            steps4.Vertical = true;
            steps4.Click += steps_Click;
            // 
            // ModuleSteps06
            // 
            Controls.Add(steps4);
            Controls.Add(steps3);
            Controls.Add(steps2);
            Controls.Add(steps1);
            Name = "ModuleSteps06";
            Size = new Size(845, 340);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Steps steps1;
        private AntdUI.Steps steps2;
        private AntdUI.Steps steps3;
        private AntdUI.Steps steps4;
    }
}
