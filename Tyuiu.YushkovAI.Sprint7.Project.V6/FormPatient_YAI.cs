using Tyuiu.YushkovAI.Sprint7.Project.V6.Lib;
namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    public partial class FormPatient_YAI : Form
    {
        private readonly NumericUpDown numericUpDownNumber_YAI = new NumericUpDown();
        private readonly TextBox textBoxLastName_YAI = new TextBox();
        private readonly TextBox textBoxFirstName_YAI = new TextBox();
        private readonly TextBox textBoxPatronymic_YAI = new TextBox();
        private readonly DateTimePicker dateTimePickerBirthDate_YAI = new DateTimePicker();
        private readonly TextBox textBoxDoctor_YAI = new TextBox();
        private readonly TextBox textBoxPosition_YAI = new TextBox();
        private readonly TextBox textBoxSpeciality_YAI = new TextBox();
        private readonly TextBox textBoxDiagnosis_YAI = new TextBox();
        private readonly NumericUpDown numericUpDownDays_YAI = new NumericUpDown();
        private readonly List<Patient> patients;
        private readonly Patient? previous;
        public Patient Result { get; private set; } = new Patient();

        public FormPatient_YAI(List<Patient> patients, Patient? previous)
        {
            InitializeComponent();
            this.patients = patients;
            this.previous = previous;
            numericUpDownNumber_YAI.Minimum = 1;
            numericUpDownNumber_YAI.Maximum = int.MaxValue;
            numericUpDownDays_YAI.Maximum = int.MaxValue;
            dateTimePickerBirthDate_YAI.Format = DateTimePickerFormat.Custom;
            dateTimePickerBirthDate_YAI.CustomFormat = "dd.MM.yyyy";
            dateTimePickerBirthDate_YAI.MinDate = new DateTime(1900, 1, 1);
            dateTimePickerBirthDate_YAI.MaxDate = DateTime.Today;
            AddField(0, "Номер карты", numericUpDownNumber_YAI, "Уникальный номер пациента");
            AddField(1, "Фамилия", textBoxLastName_YAI);
            AddField(2, "Имя", textBoxFirstName_YAI);
            AddField(3, "Отчество", textBoxPatronymic_YAI);
            AddField(4, "Дата рождения", dateTimePickerBirthDate_YAI);
            AddField(5, "ФИО врача", textBoxDoctor_YAI);
            AddField(6, "Должность врача", textBoxPosition_YAI);
            AddField(7, "Специализация", textBoxSpeciality_YAI);
            AddField(8, "Диагноз", textBoxDiagnosis_YAI);
            AddField(9, "Дней нетрудоспособности", numericUpDownDays_YAI, "Введите 0, если больничный не оформлялся");

            ActiveControl = numericUpDownNumber_YAI;

            if (previous == null)
            {
                Text = "Добавить пациента";
                int number = 1;
                foreach (Patient patient in patients)
                {
                    if (patient.Number >= number && patient.Number < int.MaxValue)
                        number = patient.Number + 1;
                }
                numericUpDownNumber_YAI.Value = number;
                dateTimePickerBirthDate_YAI.Value = DateTime.Today.AddYears(-18);
                return;
            }

            Text = "Изменить карту № " + previous.Number;
            numericUpDownNumber_YAI.Value = previous.Number;
            textBoxLastName_YAI.Text = previous.LastName;
            textBoxFirstName_YAI.Text = previous.FirstName;
            textBoxPatronymic_YAI.Text = previous.Patronymic;
            dateTimePickerBirthDate_YAI.Value = previous.BirthDate;
            textBoxDoctor_YAI.Text = previous.Doctor;
            textBoxPosition_YAI.Text = previous.Position;
            textBoxSpeciality_YAI.Text = previous.Speciality;
            textBoxDiagnosis_YAI.Text = previous.Diagnosis;
            numericUpDownDays_YAI.Value = previous.Days;
            checkBoxOutpatient_YAI.Checked = previous.Outpatient;
            checkBoxRegistered_YAI.Checked = previous.Registered;
            textBoxNote_YAI.Text = previous.Note;
        }

        private void AddField(int row, string title, Control field, string hint = "")
        {
            int y = 14 + row * 32;
            Label label = new Label();
            label.Text = title;
            label.SetBounds(14, y + 3, 180, 22);
            field.SetBounds(202, y, 348, 24);
            field.AccessibleName = title;
            field.TabIndex = row;
            toolTipHelp_YAI.SetToolTip(field, hint == "" ? title : hint);
            Controls.Add(label);
            Controls.Add(field);
        }

        private void buttonAccept_YAI_Click(object sender, EventArgs e)
        {
            Patient patient = new Patient
            {
                Number = (int)numericUpDownNumber_YAI.Value,
                LastName = textBoxLastName_YAI.Text.Trim(),
                FirstName = textBoxFirstName_YAI.Text.Trim(),
                Patronymic = textBoxPatronymic_YAI.Text.Trim(),
                BirthDate = dateTimePickerBirthDate_YAI.Value.Date,
                Doctor = textBoxDoctor_YAI.Text.Trim(),
                Position = textBoxPosition_YAI.Text.Trim(),
                Speciality = textBoxSpeciality_YAI.Text.Trim(),
                Diagnosis = textBoxDiagnosis_YAI.Text.Trim(),
                Days = (int)numericUpDownDays_YAI.Value,
                Outpatient = checkBoxOutpatient_YAI.Checked,
                Registered = checkBoxRegistered_YAI.Checked,
                Note = textBoxNote_YAI.Text.Trim()
            };

            DataService ds = new DataService();
            string error = ds.CheckPatient(patient, patients, previous);
            if (error != "")
            {
                MessageBox.Show(this, error, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Result = patient;
            DialogResult = DialogResult.OK;
        }

        private void buttonCancel_YAI_Click(object sender, EventArgs e)
        {

        }
    }
}
