namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    partial class FormPatient_YAI
    {
        private readonly System.ComponentModel.IContainer components = new System.ComponentModel.Container();
        private ToolTip toolTipHelp_YAI = null!;
        private Label labelNumber_YAI = null!;
        private NumericUpDown numericUpDownNumber_YAI = null!;
        private Label labelLastName_YAI = null!;
        private TextBox textBoxLastName_YAI = null!;
        private Label labelFirstName_YAI = null!;
        private TextBox textBoxFirstName_YAI = null!;
        private Label labelPatronymic_YAI = null!;
        private TextBox textBoxPatronymic_YAI = null!;
        private Label labelBirthDate_YAI = null!;
        private DateTimePicker dateTimePickerBirthDate_YAI = null!;
        private Label labelDoctor_YAI = null!;
        private TextBox textBoxDoctor_YAI = null!;
        private Label labelPosition_YAI = null!;
        private TextBox textBoxPosition_YAI = null!;
        private Label labelSpeciality_YAI = null!;
        private TextBox textBoxSpeciality_YAI = null!;
        private Label labelDiagnosis_YAI = null!;
        private TextBox textBoxDiagnosis_YAI = null!;
        private Label labelDays_YAI = null!;
        private NumericUpDown numericUpDownDays_YAI = null!;
        private CheckBox checkBoxOutpatient_YAI = null!;
        private CheckBox checkBoxRegistered_YAI = null!;
        private Label labelNote_YAI = null!;
        private TextBox textBoxNote_YAI = null!;
        private Button buttonAccept_YAI = null!;
        private Button buttonCancel_YAI = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            toolTipHelp_YAI = new ToolTip(components);
            labelNumber_YAI = new Label();
            numericUpDownNumber_YAI = new NumericUpDown();
            labelLastName_YAI = new Label();
            textBoxLastName_YAI = new TextBox();
            labelFirstName_YAI = new Label();
            textBoxFirstName_YAI = new TextBox();
            labelPatronymic_YAI = new Label();
            textBoxPatronymic_YAI = new TextBox();
            labelBirthDate_YAI = new Label();
            dateTimePickerBirthDate_YAI = new DateTimePicker();
            labelDoctor_YAI = new Label();
            textBoxDoctor_YAI = new TextBox();
            labelPosition_YAI = new Label();
            textBoxPosition_YAI = new TextBox();
            labelSpeciality_YAI = new Label();
            textBoxSpeciality_YAI = new TextBox();
            labelDiagnosis_YAI = new Label();
            textBoxDiagnosis_YAI = new TextBox();
            labelDays_YAI = new Label();
            numericUpDownDays_YAI = new NumericUpDown();
            checkBoxOutpatient_YAI = new CheckBox();
            checkBoxRegistered_YAI = new CheckBox();
            labelNote_YAI = new Label();
            textBoxNote_YAI = new TextBox();
            buttonAccept_YAI = new Button();
            buttonCancel_YAI = new Button();
            SuspendLayout();


            labelNumber_YAI.Name = "labelNumber_YAI";
            labelNumber_YAI.Location = new Point(14, 17);
            labelNumber_YAI.Size = new Size(180, 22);
            labelNumber_YAI.Text = "Номер карты";

            numericUpDownNumber_YAI.Name = "numericUpDownNumber_YAI";
            numericUpDownNumber_YAI.Location = new Point(202, 14);
            numericUpDownNumber_YAI.Size = new Size(348, 24);
            numericUpDownNumber_YAI.Minimum = 1;
            numericUpDownNumber_YAI.Maximum = int.MaxValue;
            numericUpDownNumber_YAI.Value = 1;
            numericUpDownNumber_YAI.TabIndex = 0;
            toolTipHelp_YAI.SetToolTip(numericUpDownNumber_YAI, "Уникальный номер пациента");

            labelLastName_YAI.Name = "labelLastName_YAI";
            labelLastName_YAI.Location = new Point(14, 49);
            labelLastName_YAI.Size = new Size(180, 22);
            labelLastName_YAI.Text = "Фамилия";

            textBoxLastName_YAI.Name = "textBoxLastName_YAI";
            textBoxLastName_YAI.Location = new Point(202, 46);
            textBoxLastName_YAI.Size = new Size(348, 24);
            textBoxLastName_YAI.TabIndex = 1;
            toolTipHelp_YAI.SetToolTip(textBoxLastName_YAI, "Фамилия");

            labelFirstName_YAI.Name = "labelFirstName_YAI";
            labelFirstName_YAI.Location = new Point(14, 81);
            labelFirstName_YAI.Size = new Size(180, 22);
            labelFirstName_YAI.Text = "Имя";

            textBoxFirstName_YAI.Name = "textBoxFirstName_YAI";
            textBoxFirstName_YAI.Location = new Point(202, 78);
            textBoxFirstName_YAI.Size = new Size(348, 24);
            textBoxFirstName_YAI.TabIndex = 2;
            toolTipHelp_YAI.SetToolTip(textBoxFirstName_YAI, "Имя");

            labelPatronymic_YAI.Name = "labelPatronymic_YAI";
            labelPatronymic_YAI.Location = new Point(14, 113);
            labelPatronymic_YAI.Size = new Size(180, 22);
            labelPatronymic_YAI.Text = "Отчество";

            textBoxPatronymic_YAI.Name = "textBoxPatronymic_YAI";
            textBoxPatronymic_YAI.Location = new Point(202, 110);
            textBoxPatronymic_YAI.Size = new Size(348, 24);
            textBoxPatronymic_YAI.TabIndex = 3;
            toolTipHelp_YAI.SetToolTip(textBoxPatronymic_YAI, "Отчество");

            labelBirthDate_YAI.Name = "labelBirthDate_YAI";
            labelBirthDate_YAI.Location = new Point(14, 145);
            labelBirthDate_YAI.Size = new Size(180, 22);
            labelBirthDate_YAI.Text = "Дата рождения";

            dateTimePickerBirthDate_YAI.Name = "dateTimePickerBirthDate_YAI";
            dateTimePickerBirthDate_YAI.Location = new Point(202, 142);
            dateTimePickerBirthDate_YAI.Size = new Size(348, 24);
            dateTimePickerBirthDate_YAI.Format = DateTimePickerFormat.Custom;
            dateTimePickerBirthDate_YAI.CustomFormat = "dd.MM.yyyy";
            dateTimePickerBirthDate_YAI.MinDate = new DateTime(1900, 1, 1);
            dateTimePickerBirthDate_YAI.TabIndex = 4;
            toolTipHelp_YAI.SetToolTip(dateTimePickerBirthDate_YAI, "Дата рождения");

            labelDoctor_YAI.Name = "labelDoctor_YAI";
            labelDoctor_YAI.Location = new Point(14, 177);
            labelDoctor_YAI.Size = new Size(180, 22);
            labelDoctor_YAI.Text = "ФИО врача";

            textBoxDoctor_YAI.Name = "textBoxDoctor_YAI";
            textBoxDoctor_YAI.Location = new Point(202, 174);
            textBoxDoctor_YAI.Size = new Size(348, 24);
            textBoxDoctor_YAI.TabIndex = 5;
            toolTipHelp_YAI.SetToolTip(textBoxDoctor_YAI, "ФИО врача");

            labelPosition_YAI.Name = "labelPosition_YAI";
            labelPosition_YAI.Location = new Point(14, 209);
            labelPosition_YAI.Size = new Size(180, 22);
            labelPosition_YAI.Text = "Должность врача";

            textBoxPosition_YAI.Name = "textBoxPosition_YAI";
            textBoxPosition_YAI.Location = new Point(202, 206);
            textBoxPosition_YAI.Size = new Size(348, 24);
            textBoxPosition_YAI.TabIndex = 6;
            toolTipHelp_YAI.SetToolTip(textBoxPosition_YAI, "Должность врача");

            labelSpeciality_YAI.Name = "labelSpeciality_YAI";
            labelSpeciality_YAI.Location = new Point(14, 241);
            labelSpeciality_YAI.Size = new Size(180, 22);
            labelSpeciality_YAI.Text = "Специализация";

            textBoxSpeciality_YAI.Name = "textBoxSpeciality_YAI";
            textBoxSpeciality_YAI.Location = new Point(202, 238);
            textBoxSpeciality_YAI.Size = new Size(348, 24);
            textBoxSpeciality_YAI.TabIndex = 7;
            toolTipHelp_YAI.SetToolTip(textBoxSpeciality_YAI, "Специализация");

            labelDiagnosis_YAI.Name = "labelDiagnosis_YAI";
            labelDiagnosis_YAI.Location = new Point(14, 273);
            labelDiagnosis_YAI.Size = new Size(180, 22);
            labelDiagnosis_YAI.Text = "Диагноз";

            textBoxDiagnosis_YAI.Name = "textBoxDiagnosis_YAI";
            textBoxDiagnosis_YAI.Location = new Point(202, 270);
            textBoxDiagnosis_YAI.Size = new Size(348, 24);
            textBoxDiagnosis_YAI.TabIndex = 8;
            toolTipHelp_YAI.SetToolTip(textBoxDiagnosis_YAI, "Диагноз");

            labelDays_YAI.Name = "labelDays_YAI";
            labelDays_YAI.Location = new Point(14, 305);
            labelDays_YAI.Size = new Size(180, 22);
            labelDays_YAI.Text = "Дней нетрудоспособности";

            numericUpDownDays_YAI.Name = "numericUpDownDays_YAI";
            numericUpDownDays_YAI.Location = new Point(202, 302);
            numericUpDownDays_YAI.Size = new Size(348, 24);
            numericUpDownDays_YAI.Maximum = int.MaxValue;
            numericUpDownDays_YAI.TabIndex = 9;
            toolTipHelp_YAI.SetToolTip(numericUpDownDays_YAI, "Введите 0, если больничный не оформлялся");

            checkBoxOutpatient_YAI.Name = "checkBoxOutpatient_YAI";
            checkBoxOutpatient_YAI.Location = new Point(14, 336);
            checkBoxOutpatient_YAI.Size = new Size(230, 25);
            checkBoxOutpatient_YAI.Text = "Амбулаторное лечение";
            checkBoxOutpatient_YAI.TabIndex = 10;
            toolTipHelp_YAI.SetToolTip(checkBoxOutpatient_YAI, "Необходимо амбулаторное лечение");

            checkBoxRegistered_YAI.Name = "checkBoxRegistered_YAI";
            checkBoxRegistered_YAI.Location = new Point(264, 336);
            checkBoxRegistered_YAI.Size = new Size(285, 25);
            checkBoxRegistered_YAI.Text = "Состоит на диспансерном учёте";
            checkBoxRegistered_YAI.TabIndex = 11;
            toolTipHelp_YAI.SetToolTip(checkBoxRegistered_YAI, "Отметка о диспансерном учёте");

            labelNote_YAI.Name = "labelNote_YAI";
            labelNote_YAI.Location = new Point(14, 373);
            labelNote_YAI.Size = new Size(150, 22);
            labelNote_YAI.Text = "Примечание";

            textBoxNote_YAI.Name = "textBoxNote_YAI";
            textBoxNote_YAI.Location = new Point(202, 370);
            textBoxNote_YAI.Size = new Size(348, 58);
            textBoxNote_YAI.Multiline = true;
            textBoxNote_YAI.ScrollBars = ScrollBars.Vertical;
            textBoxNote_YAI.TabIndex = 12;
            toolTipHelp_YAI.SetToolTip(textBoxNote_YAI, "Дополнительные сведения о приёме");

            buttonAccept_YAI.Name = "buttonAccept_YAI";
            buttonAccept_YAI.Location = new Point(325, 442);
            buttonAccept_YAI.Size = new Size(110, 30);
            buttonAccept_YAI.Text = "Записать";
            buttonAccept_YAI.TabIndex = 13;
            buttonAccept_YAI.Click += buttonAccept_YAI_Click;
            toolTipHelp_YAI.SetToolTip(buttonAccept_YAI, "Внести данные в таблицу");

            buttonCancel_YAI.Name = "buttonCancel_YAI";
            buttonCancel_YAI.Location = new Point(441, 442);
            buttonCancel_YAI.Size = new Size(109, 30);
            buttonCancel_YAI.Text = "Отмена";
            buttonCancel_YAI.TabIndex = 14;
            buttonCancel_YAI.DialogResult = DialogResult.Cancel;
            toolTipHelp_YAI.SetToolTip(buttonCancel_YAI, "Закрыть без изменений");

            Controls.Add(labelNumber_YAI);
            Controls.Add(numericUpDownNumber_YAI);
            Controls.Add(labelLastName_YAI);
            Controls.Add(textBoxLastName_YAI);
            Controls.Add(labelFirstName_YAI);
            Controls.Add(textBoxFirstName_YAI);
            Controls.Add(labelPatronymic_YAI);
            Controls.Add(textBoxPatronymic_YAI);
            Controls.Add(labelBirthDate_YAI);
            Controls.Add(dateTimePickerBirthDate_YAI);
            Controls.Add(labelDoctor_YAI);
            Controls.Add(textBoxDoctor_YAI);
            Controls.Add(labelPosition_YAI);
            Controls.Add(textBoxPosition_YAI);
            Controls.Add(labelSpeciality_YAI);
            Controls.Add(textBoxSpeciality_YAI);
            Controls.Add(labelDiagnosis_YAI);
            Controls.Add(textBoxDiagnosis_YAI);
            Controls.Add(labelDays_YAI);
            Controls.Add(numericUpDownDays_YAI);
            Controls.Add(checkBoxOutpatient_YAI);
            Controls.Add(checkBoxRegistered_YAI);
            Controls.Add(labelNote_YAI);
            Controls.Add(textBoxNote_YAI);
            Controls.Add(buttonAccept_YAI);
            Controls.Add(buttonCancel_YAI);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ForeColor = Color.White;
            buttonAccept_YAI.ForeColor = Color.Black;
            buttonAccept_YAI.UseVisualStyleBackColor = true;
            buttonCancel_YAI.ForeColor = Color.Black;
            buttonCancel_YAI.UseVisualStyleBackColor = true;
            ClientSize = new Size(568, 485);
            Name = "FormPatient_YAI";
            Text = "Карта пациента";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            AcceptButton = buttonAccept_YAI;
            CancelButton = buttonCancel_YAI;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
