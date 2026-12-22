using Tyuiu.YushkovAI.Sprint7.Project.V6.Lib;
namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    public partial class FormPatient_YAI : Form
    {
        private readonly List<Patient> patients;
        private readonly Patient? previous;
        public Patient Result { get; private set; } = new Patient();

        public FormPatient_YAI(List<Patient> patients, Patient? previous)
        {
            InitializeComponent();
            this.patients = patients;
            this.previous = previous;
            dateTimePickerBirthDate_YAI.MaxDate = DateTime.Today;

            if (previous == null)
            {
                Text = "Добавить пациента";
                int number = 1;
                foreach (Patient patient in patients)
                {
                    if (patient.Number >= number && patient.Number < int.MaxValue)
                    {
                        number = patient.Number + 1;
                    }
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
    }
}
