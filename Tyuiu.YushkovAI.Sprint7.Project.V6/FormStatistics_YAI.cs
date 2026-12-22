using Tyuiu.YushkovAI.Sprint7.Project.V6.Lib;
namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    public partial class FormStatistics_YAI : Form
    {
        private readonly Statistics statistics;

        public FormStatistics_YAI(Statistics data)
        {
            InitializeComponent();
            statistics = data;
            string details = statistics.Count == 0 ? "Нет данных" :
                $"Сумма: {statistics.Sum}    Среднее: {statistics.Average:0.##}\r\n" +
                $"Минимум: {statistics.Minimum}    Максимум: {statistics.Maximum}";
            labelStatistics_YAI.Text = $"Пациентов: {statistics.Count}\r\n" + details;
        }

        private void panelChart_YAI_Resize(object? sender, EventArgs e)
        {
            panelChart_YAI.Invalidate();
        }

        private void panelChart_YAI_Paint(object? sender, PaintEventArgs e)
        {
            string[] labels = { "0", "1–7", "8–14", "15+" };
            int width = panelChart_YAI.ClientSize.Width;
            int height = panelChart_YAI.ClientSize.Height;
            int step = height / labels.Length;
            int maximum = 1;
            foreach (int count in statistics.Groups)
            {
                maximum = Math.Max(maximum, count);
            }

            for (int i = 0; i < labels.Length; i++)
            {
                int y = i * step + step / 2;
                int left = width / 4;
                int bar = (int)((width * 0.55) * statistics.Groups[i] / maximum);
                e.Graphics.DrawString(labels[i], Font, SystemBrushes.ControlText, 3, y - Font.Height / 2);
                e.Graphics.FillRectangle(Brushes.SteelBlue, left, y - step / 4, bar, step / 2);
                e.Graphics.DrawString(statistics.Groups[i].ToString(), Font, SystemBrushes.ControlText,
                    left + bar + 4, y - Font.Height / 2);
            }
        }
    }
}
