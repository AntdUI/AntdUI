using AntdUI;
using System.Drawing;
using System.Windows.Forms;

namespace Demo.Controls
{
    partial class ModuleSteps07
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
            switch1 = new AntdUI.Switch();
            steps1 = new AntdUI.Steps();
            steps2 = new AntdUI.Steps();
            SuspendLayout();
            // 
            // switch1
            // 
            switch1.AutoSizeMode = AntdUI.TAutoSize.Auto;
            switch1.Checked = true;
            switch1.CheckedText = "当前处理中";
            switch1.Dock = DockStyle.Top;
            switch1.LocalizationCheckedText = "Steps.CurrentCompleted";
            switch1.LocalizationUnCheckedText = "Steps.CurrentProcessing";
            switch1.Location = new Point(0, 0);
            switch1.Name = "switch1";
            switch1.Size = new Size(106, 33);
            switch1.TabIndex = 0;
            switch1.UnCheckedText = "当前已完成";
            switch1.CheckedChanged += switch1_CheckedChanged;
            // 
            // steps1
            // 
            steps1.Current = 1;
            steps1.Dock = DockStyle.Top;
            stepsItem1.Description = "正式立项";
            stepsItem1.IconSvg = "AntDesignOutlined";
            stepsItem1.MilestoneTimePoint = new System.DateTime(2025, 1, 1, 10, 50, 25, 0);
            stepsItem1.Title = "出发";
            stepsItem2.Description = "项目开发完成";
            stepsItem2.IconSvg = "OpenAIOutlined";
            stepsItem2.MilestoneTimePoint = new System.DateTime(2025, 5, 15, 16, 51, 35, 0);
            stepsItem3.Description = "项目正式上线";
            stepsItem3.IconSvg = "CloudUploadOutlined";
            stepsItem3.MilestoneTimePoint = new System.DateTime(2025, 7, 15, 10, 51, 35, 0);
            stepsItem4.Description = "项目完成";
            stepsItem4.IconSvg = "DockerOutlined";
            stepsItem4.MilestoneTimePoint = new System.DateTime(2025, 12, 1, 10, 51, 35, 0);
            stepsItem4.Title = "到达";
            steps1.Items.Add(stepsItem1);
            steps1.Items.Add(stepsItem2);
            steps1.Items.Add(stepsItem3);
            steps1.Items.Add(stepsItem4);
            steps1.Location = new Point(0, 33);
            steps1.MilestoneTimeFormat = "yy-MM-dd";
            steps1.Name = "steps1";
            steps1.Padding = new Padding(4, 0, 4, 4);
            steps1.Size = new Size(845, 108);
            steps1.TabIndex = 1;
            steps1.Type = AntdUI.TStepType.Milestone;
            // 
            // steps2
            // 
            steps2.Current = 1;
            steps2.Dock = DockStyle.Left;
            stepsItem5.Description = "准备发车";
            stepsItem5.IconSvg = "FieldTimeOutlined";
            stepsItem5.MilestoneTimePoint = new System.DateTime(2025, 7, 13, 6, 30, 0, 0);
            stepsItem5.SubTitle = "机场南站";
            stepsItem5.Title = "发车";
            stepsItem6.Description = "即将到站";
            stepsItem6.IconSvg = "AimOutlined";
            stepsItem6.MilestoneTimePoint = new System.DateTime(2025, 7, 13, 6, 55, 25, 0);
            stepsItem6.SubTitle = "前海站";
            stepsItem6.Title = "进站";
            stepsItem7.Description = "还有一站";
            stepsItem7.IconSvg = "HeatMapOutlined";
            stepsItem7.MilestoneTimePoint = new System.DateTime(2025, 7, 13, 7, 15, 10, 0);
            stepsItem7.SubTitle = "南山科技园";
            stepsItem7.Title = "下一站";
            stepsItem8.Description = "还有两站";
            stepsItem8.IconSvg = "CompassOutlined";
            stepsItem8.MilestoneTimePoint = new System.DateTime(2025, 7, 13, 7, 40, 10, 0);
            stepsItem8.SubTitle = "福田CBD";
            stepsItem8.Title = "终点站";
            steps2.Items.Add(stepsItem5);
            steps2.Items.Add(stepsItem6);
            steps2.Items.Add(stepsItem7);
            steps2.Items.Add(stepsItem8);
            steps2.Location = new Point(0, 141);
            steps2.MilestoneTimeFormat = "HH:mm tt";
            steps2.MilestoneTimelineThickness = 12;
            steps2.MilestoneType = AntdUI.TMilestoneType.Time;
            steps2.Name = "steps2";
            steps2.Padding = new Padding(10, 0, 0, 0);
            steps2.Size = new Size(400, 439);
            steps2.TabIndex = 2;
            steps2.Type = AntdUI.TStepType.Milestone;
            steps2.Vertical = true;
            // 
            // ModuleSteps07
            // 
            Controls.Add(steps2);
            Controls.Add(steps1);
            Controls.Add(switch1);
            Name = "ModuleSteps07";
            Size = new Size(845, 580);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private AntdUI.Switch switch1;
        private AntdUI.Steps steps1;
        private AntdUI.Steps steps2;
    }
}
