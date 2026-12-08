using AntdUI;
using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSteps04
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
            steps1 = new AntdUI.Steps();
            SuspendLayout();
            // 
            // steps1
            // 
            steps1.Current = 2;
            steps1.Dock = DockStyle.Top;
            stepsItem1.IconSvg = "UserOutlined";
            stepsItem1.Title = "Login";
            stepsItem2.IconSvg = "IdcardOutlined";
            stepsItem2.Title = "Verification";
            stepsItem3.IconSvg = "PayCircleOutlined";
            stepsItem3.Title = "Pay";
            stepsItem4.Disabled = true;
            stepsItem4.IconSvg = "CheckCircleOutlined";
            stepsItem4.Title = "Done";
            steps1.Items.Add(stepsItem1);
            steps1.Items.Add(stepsItem2);
            steps1.Items.Add(stepsItem3);
            steps1.Items.Add(stepsItem4);
            steps1.Location = new Point(0, 0);
            steps1.Name = "steps1";
            steps1.Size = new Size(845, 84);
            steps1.TabIndex = 0;
            // 
            // ModuleSteps04
            // 
            Controls.Add(steps1);
            Name = "ModuleSteps04";
            Size = new Size(845, 90);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Steps steps1;
    }
}
