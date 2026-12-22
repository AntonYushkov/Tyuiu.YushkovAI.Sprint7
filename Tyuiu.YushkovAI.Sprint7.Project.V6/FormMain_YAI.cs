using System.ComponentModel;
using Tyuiu.YushkovAI.Sprint7.Project.V6.Lib;
namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    public partial class FormMain_YAI : Form
    {
        public FormMain_YAI()
        {
            InitializeComponent();
            CreateColumns();
        }

        private readonly DataService ds = new DataService();
        private readonly string samplePath = Path.Combine(AppContext.BaseDirectory, "Patients.csv");
        private readonly string defaultPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Tyuiu.YushkovAI.Sprint7", "Patients.csv");

        private List<Patient> patients = new List<Patient>();
        private Statistics statistics = new Statistics();
        private string currentPath = "";
        private bool changed;

        private void CreateColumns()
        {
            AddColumn("columnName_YAI", "ФИО пациента", 188, typeof(string));
            AddColumn("columnBirthDate_YAI", "Дата рождения", 122, typeof(DateTime));
            AddColumn("columnNumber_YAI", "№", 46, typeof(int));
            AddColumn("columnDoctor_YAI", "Лечащий врач", 185, typeof(string));
            AddColumn("columnDiagnosis_YAI", "Диагноз", 167, typeof(string));
            AddColumn("columnDays_YAI", "Дней", 66, typeof(int));
            AddColumn("columnPosition_YAI", "Должность", 158, typeof(string));
            AddColumn("columnSpeciality_YAI", "Специализация", 150, typeof(string));
            AddColumn("columnOutpatient_YAI", "Амбулаторно", 120, typeof(string));
            AddColumn("columnRegistered_YAI", "Диспансерный учёт", 160, typeof(string));
            AddColumn("columnNote_YAI", "Примечание", 190, typeof(string));
            dataGridViewPatients_YAI.Columns["columnBirthDate_YAI"]!.DefaultCellStyle.Format = "dd.MM.yyyy";
        }

        private void AddColumn(string name, string title, int width, Type type)
        {
            int index = dataGridViewPatients_YAI.Columns.Add(name, title);
            DataGridViewColumn column = dataGridViewPatients_YAI.Columns[index];
            column.ValueType = type;
            column.MinimumWidth = width;
            column.FillWeight = width;
            column.SortMode = DataGridViewColumnSortMode.Automatic;
            column.ToolTipText = "Сортировать по столбцу «" + title + "»";
        }

        private void FormMain_YAI_Load(object? sender, EventArgs e)
        {
            ShowPatients();
            LoadFile(File.Exists(defaultPath) ? defaultPath : samplePath);
            ActiveControl = textBoxSearch_YAI;
        }

        private void LoadFile(string path)
        {
            try
            {
                patients = ds.LoadPatients(path);
                currentPath = path;
                changed = false;
                ClearFilters();
                ShowPatients();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is InvalidDataException)
            {
                MessageBox.Show(this, ex.Message, "Не удалось открыть список", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowPatients(Patient? select = null)
        {
            DataGridView grid = dataGridViewPatients_YAI;
            DataGridViewColumn? sorted = grid.SortedColumn;
            SortOrder direction = grid.SortOrder;
            List<Patient> visible = ds.FindPatients(patients, textBoxSearch_YAI.Text,
                menuOutpatient_YAI.Checked, menuRegistered_YAI.Checked, textBoxDate_YAI.Text);

            grid.Rows.Clear();
            foreach (Patient patient in visible)
            {
                int row = grid.Rows.Add(patient.FullName, patient.BirthDate, patient.Number,
                    patient.Doctor, patient.Diagnosis, patient.Days, patient.Position, patient.Speciality,
                    patient.Outpatient ? "Да" : "Нет", patient.Registered ? "Да" : "Нет", patient.Note);
                grid.Rows[row].Tag = patient;
            }
            if (sorted != null)
            {
                grid.Sort(sorted, direction == SortOrder.Descending
                    ? ListSortDirection.Descending : ListSortDirection.Ascending);
            }

            if (select != null)
            {
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.Tag == select)
                    {
                        grid.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }

            UpdateButtons();
            statistics = ds.GetStatistics(visible);
            labelCount_YAI.Text = $"Показано {visible.Count} из {patients.Count}";
            if (menuOutpatient_YAI.Checked || menuRegistered_YAI.Checked)
            {
                labelCount_YAI.Text += "   •   Включён фильтр";
            }
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            Text = "Поликлиника" + (changed ? " *" : "");
            if (currentPath != "" && currentPath != samplePath)
            {
                Text += " — " + currentPath;
            }
        }

        private void UpdateButtons()
        {
            bool selected = dataGridViewPatients_YAI.CurrentRow?.Tag is Patient;
            buttonEdit_YAI.Enabled = menuEdit_YAI.Enabled = selected;
            menuDelete_YAI.Enabled = selected;
        }

        // ПОИСК ПАЦИЕНТА
        private void buttonSearch_YAI_Click(object? sender, EventArgs e)
        {
            ShowPatients();
            if (dataGridViewPatients_YAI.Rows.Count > 0)
            {
                dataGridViewPatients_YAI.Focus();
            }
            else
            {
                MessageBox.Show(this, "Проверьте ФИО, дату рождения и фильтры.", "Пациент не найден");
            }
        }

        private void dataGridViewPatients_YAI_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                dataGridViewPatients_YAI.CurrentCell = dataGridViewPatients_YAI[e.ColumnIndex, e.RowIndex];
            }
        }

        private void dataGridViewPatients_YAI_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void dataGridViewPatients_YAI_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                buttonEdit_YAI_Click(sender, e);
            }
        }

        private void labelFilter_YAI_Click(object? sender, EventArgs e)
        {
            if (sender == labelSearch_YAI)
            {
                textBoxSearch_YAI.Focus();
            }
            else
            {
                textBoxDate_YAI.Focus();
            }
        }

        private void textBoxFilter_YAI_Enter(object? sender, EventArgs e)
        {
            if (sender is TextBox field)
            {
                field.BackColor = Color.White;
                field.ForeColor = Color.Black;
                panelLineSearch_YAI.Visible = field == textBoxSearch_YAI;
                panelLineDate_YAI.Visible = field == textBoxDate_YAI;
            }
        }

        private void textBoxFilter_YAI_Leave(object? sender, EventArgs e)
        {
            if (sender is TextBox field)
            {
                field.BackColor = Color.Gray;
                field.ForeColor = Color.White;
                panelLineSearch_YAI.Visible = false;
                panelLineDate_YAI.Visible = false;
            }
        }

        private void textBoxFilter_YAI_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is TextBox field && !field.Focused)
            {
                field.BackColor = Color.Gainsboro;
                field.ForeColor = Color.Black;
            }
        }

        private void textBoxFilter_YAI_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is TextBox field && !field.Focused)
            {
                field.BackColor = Color.Gray;
                field.ForeColor = Color.White;
            }
        }

        private void filter_YAI_Changed(object? sender, EventArgs e)
        {
            ShowPatients();
        }

        private void ClearFilters()
        {
            textBoxSearch_YAI.Clear();
            textBoxDate_YAI.Clear();
            menuOutpatient_YAI.Checked = false;
            menuRegistered_YAI.Checked = false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F10)
            {
                contextMenuMain_YAI.Show(panelTop_YAI, new Point(buttonEdit_YAI.Left, buttonEdit_YAI.Bottom));
                return true;
            }
            if (keyData == Keys.Enter && (textBoxSearch_YAI.Focused || textBoxDate_YAI.Focused))
            {
                buttonSearch_YAI.PerformClick();
                return true;
            }
            if (keyData == Keys.F1)
            {
                buttonGuide_YAI_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.Escape)
            {
                buttonReset_YAI_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void buttonReset_YAI_Click(object? sender, EventArgs e)
        {
            ClearFilters();
            textBoxSearch_YAI.Focus();
        }

        // ДОБАВЛЕНИЕ ПАЦИЕНТА
        private void buttonAdd_YAI_Click(object? sender, EventArgs e)
        {
            using FormPatient_YAI form = new FormPatient_YAI(patients, null);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            patients.Add(form.Result);
            changed = true;
            ClearFilters();
            ShowPatients(form.Result);
        }

        // ИЗМЕНЕНИЕ ДАННЫХ ПАЦИЕНТА
        private void buttonEdit_YAI_Click(object? sender, EventArgs e)
        {
            Patient? patient = dataGridViewPatients_YAI.CurrentRow?.Tag as Patient;
            if (patient == null)
            {
                return;
            }

            using FormPatient_YAI form = new FormPatient_YAI(patients, patient);
            if (form.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            patients[patients.IndexOf(patient)] = form.Result;
            changed = true;
            ShowPatients(form.Result);
        }

        private void buttonDelete_YAI_Click(object? sender, EventArgs e)
        {
            Patient? patient = dataGridViewPatients_YAI.CurrentRow?.Tag as Patient;
            if (patient == null)
            {
                return;
            }

            DialogResult answer = MessageBox.Show(this, $"Удалить карту № {patient.Number} ({patient.FullName})?",
                "Удаление карты", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (answer == DialogResult.Yes)
            {
                patients.Remove(patient);
                changed = true;
                ShowPatients();
            }
        }

        // СОХРАНЕНИЕ СПИСКА ПАЦИЕНТОВ
        private bool SaveFile(bool choosePath)
        {
            string path = currentPath;
            if (string.Equals(path, samplePath, StringComparison.OrdinalIgnoreCase) || path == "")
            {
                if (File.Exists(defaultPath))
                {
                    choosePath = true;
                }
                path = defaultPath;
            }
            if (choosePath)
            {
                saveFileDialogPatients_YAI.FileName = Path.GetFileName(path);
                if (saveFileDialogPatients_YAI.ShowDialog(this) != DialogResult.OK)
                {
                    return false;
                }
                path = saveFileDialogPatients_YAI.FileName;
                if (string.Equals(path, samplePath, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(this, "Выберите другое имя, чтобы сохранить учебный пример.", "Сохранение");
                    return false;
                }
            }
            try
            {
                if (path == defaultPath)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(defaultPath)!);
                }
                ds.SavePatients(path, patients);
                currentPath = path;
                changed = false;
                UpdateTitle();
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, "Не удалось сохранить список", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool CanCloseFile()
        {
            if (!changed)
            {
                return true;
            }

            DialogResult answer = MessageBox.Show(this, "Сохранить изменения в списке пациентов?",
                "Поликлиника", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                return SaveFile(false);
            }
            return answer == DialogResult.No;
        }

        private void buttonOpen_YAI_Click(object? sender, EventArgs e)
        {
            if (openFileDialogPatients_YAI.ShowDialog(this) == DialogResult.OK && CanCloseFile())
            {
                LoadFile(openFileDialogPatients_YAI.FileName);
            }
        }

        private void buttonSample_YAI_Click(object? sender, EventArgs e)
        {
            if (CanCloseFile())
            {
                LoadFile(samplePath);
            }
        }

        private void buttonSave_YAI_Click(object? sender, EventArgs e)
        {
            SaveFile(false);
        }

        private void buttonSaveAs_YAI_Click(object? sender, EventArgs e)
        {
            SaveFile(true);
        }

        private void FormMain_YAI_FormClosing(object? sender, FormClosingEventArgs e)
        {
            e.Cancel = !CanCloseFile();
        }

        private void buttonExit_YAI_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void buttonGuide_YAI_Click(object? sender, EventArgs e)
        {
            using FormGuide_YAI guide = new FormGuide_YAI();
            guide.ShowDialog(this);
        }

        private void buttonStatistics_YAI_Click(object? sender, EventArgs e)
        {
            using FormStatistics_YAI form = new FormStatistics_YAI(statistics);
            form.ShowDialog(this);
        }

        private void buttonAbout_YAI_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(this, "Поликлиника\r\nУчёт пациентов и сроков нетрудоспособности.\r\n\r\n" +
                "Спринт 7, вариант 6\r\nЮшков Антон Ильич, ПКТб-26-1",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
