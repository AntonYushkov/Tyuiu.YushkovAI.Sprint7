namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    partial class FormPatient_YAI
    {
        private System.ComponentModel.IContainer components = null!;
        private ToolTip toolTipHelp_YAI = null!;
        private CheckBox checkBoxOutpatient_YAI = null!;
        private CheckBox checkBoxRegistered_YAI = null!;
        private Label labelNote_YAI = null!;
        private TextBox textBoxNote_YAI = null!;
        private Button buttonAccept_YAI = null!;
        private Button buttonCancel_YAI = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTipHelp_YAI = new ToolTip(components);
            checkBoxOutpatient_YAI = new CheckBox();
            checkBoxRegistered_YAI = new CheckBox();
            textBoxNote_YAI = new TextBox();
            buttonAccept_YAI = new Button();
            buttonCancel_YAI = new Button();
            labelNote_YAI = new Label();
            SuspendLayout();
            // 
            // checkBoxOutpatient_YAI
            // 
            checkBoxOutpatient_YAI.Location = new Point(14, 336);
            checkBoxOutpatient_YAI.Name = "checkBoxOutpatient_YAI";
            checkBoxOutpatient_YAI.Size = new Size(230, 25);
            checkBoxOutpatient_YAI.TabIndex = 10;
            checkBoxOutpatient_YAI.Text = "Амбулаторное лечение";
            toolTipHelp_YAI.SetToolTip(checkBoxOutpatient_YAI, "Необходимо амбулаторное лечение");
            // 
            // checkBoxRegistered_YAI
            // 
            checkBoxRegistered_YAI.Location = new Point(264, 336);
            checkBoxRegistered_YAI.Name = "checkBoxRegistered_YAI";
            checkBoxRegistered_YAI.Size = new Size(285, 25);
            checkBoxRegistered_YAI.TabIndex = 11;
            checkBoxRegistered_YAI.Text = "Состоит на диспансерном учёте";
            toolTipHelp_YAI.SetToolTip(checkBoxRegistered_YAI, "Отметка о диспансерном учёте");
            // 
            // textBoxNote_YAI
            // 
            textBoxNote_YAI.Location = new Point(202, 370);
            textBoxNote_YAI.Multiline = true;
            textBoxNote_YAI.Name = "textBoxNote_YAI";
            textBoxNote_YAI.ScrollBars = ScrollBars.Vertical;
            textBoxNote_YAI.Size = new Size(348, 58);
            textBoxNote_YAI.TabIndex = 12;
            toolTipHelp_YAI.SetToolTip(textBoxNote_YAI, "Дополнительные сведения о приёме");
            // 
            // buttonAccept_YAI
            // 
            buttonAccept_YAI.ForeColor = Color.Black;
            buttonAccept_YAI.Location = new Point(325, 442);
            buttonAccept_YAI.Name = "buttonAccept_YAI";
            buttonAccept_YAI.Size = new Size(110, 30);
            buttonAccept_YAI.TabIndex = 13;
            buttonAccept_YAI.Text = "Записать";
            toolTipHelp_YAI.SetToolTip(buttonAccept_YAI, "Внести данные в таблицу");
            buttonAccept_YAI.UseVisualStyleBackColor = true;
            buttonAccept_YAI.Click += buttonAccept_YAI_Click;
            // 
            // buttonCancel_YAI
            // 
            buttonCancel_YAI.DialogResult = DialogResult.Cancel;
            buttonCancel_YAI.ForeColor = Color.Black;
            buttonCancel_YAI.Location = new Point(441, 442);
            buttonCancel_YAI.Name = "buttonCancel_YAI";
            buttonCancel_YAI.Size = new Size(109, 30);
            buttonCancel_YAI.TabIndex = 14;
            buttonCancel_YAI.Text = "Отмена";
            toolTipHelp_YAI.SetToolTip(buttonCancel_YAI, "Закрыть без изменений");
            buttonCancel_YAI.UseVisualStyleBackColor = true;
            buttonCancel_YAI.Click += buttonCancel_YAI_Click;
            // 
            // labelNote_YAI
            // 
            labelNote_YAI.Location = new Point(14, 373);
            labelNote_YAI.Name = "labelNote_YAI";
            labelNote_YAI.Size = new Size(150, 22);
            labelNote_YAI.TabIndex = 12;
            labelNote_YAI.Text = "Примечание";
            // 
            // FormPatient_YAI
            // 
            AcceptButton = buttonAccept_YAI;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            CancelButton = buttonCancel_YAI;
            ClientSize = new Size(568, 485);
            Controls.Add(checkBoxOutpatient_YAI);
            Controls.Add(checkBoxRegistered_YAI);
            Controls.Add(labelNote_YAI);
            Controls.Add(textBoxNote_YAI);
            Controls.Add(buttonAccept_YAI);
            Controls.Add(buttonCancel_YAI);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPatient_YAI";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Карта пациента";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
