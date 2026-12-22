namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    partial class FormGuide_YAI
    {
        private System.ComponentModel.IContainer components = null!;
        private ToolTip toolTipGuide_YAI = null!;
        private Label labelTitle_YAI = null!;
        private Label labelDescription_YAI = null!;
        private Button buttonBack_YAI = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTipGuide_YAI = new ToolTip(components);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGuide_YAI));
            labelTitle_YAI = new Label();
            labelDescription_YAI = new Label();
            buttonBack_YAI = new Button();
            SuspendLayout();

            labelTitle_YAI.Name = "labelTitle_YAI";
            labelTitle_YAI.Font = new Font("Segoe UI Black", 20.25F, FontStyle.Bold);
            labelTitle_YAI.Location = new Point(29, 30);
            labelTitle_YAI.Size = new Size(460, 42);
            labelTitle_YAI.Text = "Справка";

            labelDescription_YAI.Name = "labelDescription_YAI";
            labelDescription_YAI.Location = new Point(29, 88);
            labelDescription_YAI.Size = new Size(675, 350);
            labelDescription_YAI.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold);
            labelDescription_YAI.Text = resources.GetString("labelDescription_YAI.Text");

            buttonBack_YAI.Name = "buttonBack_YAI";
            buttonBack_YAI.AccessibleName = "Назад";
            buttonBack_YAI.Location = new Point(718, 368);
            buttonBack_YAI.Size = new Size(70, 70);
            buttonBack_YAI.BackgroundImage = (Image)resources.GetObject("buttonBack_YAI.BackgroundImage")!;
            buttonBack_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonBack_YAI.BackColor = Color.Transparent;
            buttonBack_YAI.ForeColor = Color.White;
            buttonBack_YAI.FlatAppearance.BorderSize = 0;
            buttonBack_YAI.FlatAppearance.MouseOverBackColor = Color.FromArgb(85, 85, 85);
            buttonBack_YAI.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 100, 100);
            buttonBack_YAI.FlatStyle = FlatStyle.Flat;
            toolTipGuide_YAI.SetToolTip(buttonBack_YAI, "Вернуться к списку пациентов");
            buttonBack_YAI.DialogResult = DialogResult.Cancel;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ForeColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonBack_YAI);
            Controls.Add(labelDescription_YAI);
            Controls.Add(labelTitle_YAI);
            CancelButton = buttonBack_YAI;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormGuide_YAI";
            Text = "Справка";
            StartPosition = FormStartPosition.CenterParent;
            ResumeLayout(false);
        }
    }
}
