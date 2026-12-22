namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    partial class FormStatistics_YAI
    {
        private Label labelStatistics_YAI = null!;
        private Panel panelChart_YAI = null!;
        private GroupBox groupBoxChart_YAI = null!;

        private void InitializeComponent()
        {
            labelStatistics_YAI = new Label();
            panelChart_YAI = new Panel();
            groupBoxChart_YAI = new GroupBox();
            SuspendLayout();

            labelStatistics_YAI.Name = "labelStatistics_YAI";
            labelStatistics_YAI.Dock = DockStyle.Top;
            labelStatistics_YAI.Height = 96;
            labelStatistics_YAI.Padding = new Padding(12, 8, 0, 0);
            labelStatistics_YAI.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            labelStatistics_YAI.ForeColor = Color.White;

            panelChart_YAI.Name = "panelChart_YAI";
            panelChart_YAI.BackColor = Color.White;
            panelChart_YAI.Dock = DockStyle.Fill;
            panelChart_YAI.Paint += panelChart_YAI_Paint;
            panelChart_YAI.Resize += panelChart_YAI_Resize;

            groupBoxChart_YAI.Name = "groupBoxChart_YAI";
            groupBoxChart_YAI.ForeColor = Color.White;
            groupBoxChart_YAI.Text = "Число пациентов по дням нетрудоспособности";
            groupBoxChart_YAI.Dock = DockStyle.Fill;
            groupBoxChart_YAI.Controls.Add(panelChart_YAI);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(480, 340);
            MinimumSize = new Size(410, 320);
            Padding = new Padding(8);
            Controls.Add(groupBoxChart_YAI);
            Controls.Add(labelStatistics_YAI);
            Name = "FormStatistics_YAI";
            Text = "Дни нетрудоспособности по выбранным записям";
            StartPosition = FormStartPosition.CenterParent;
            ResumeLayout(false);
        }
    }
}
