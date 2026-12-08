using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSteps02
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
            steps1 = new AntdUI.Steps();
            SuspendLayout();
            // 
            // steps1
            // 
            steps1.Current = 1;
            steps1.Dock = DockStyle.Top;
            stepsItem1.Description = "This is a content";
            stepsItem1.Title = "Finished";
            stepsItem2.Description = "This is a content";
            stepsItem2.Title = "In Process";
            stepsItem3.Description = "This is a content";
            stepsItem3.Title = "Waiting";
            steps1.Items.Add(stepsItem1);
            steps1.Items.Add(stepsItem2);
            steps1.Items.Add(stepsItem3);
            steps1.Location = new Point(0, 0);
            steps1.Name = "steps1";
            steps1.Size = new Size(845, 80);
            steps1.Status = AntdUI.TStepState.Error;
            steps1.TabIndex = 0;
            steps1.Click += steps_Click;
            // 
            // ModuleSteps02
            // 
            Controls.Add(steps1);
            Name = "ModuleSteps02";
            Size = new Size(845, 86);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Steps steps1;
    }
}
