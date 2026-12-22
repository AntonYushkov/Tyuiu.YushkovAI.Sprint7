using System.ComponentModel;
using Tyuiu.YushkovAI.Sprint7.Project.V6.Lib;
namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    public partial class FormMain_YAI : Form
    {
        public FormMain_YAI()
        {
            InitializeComponent();
            CreateMenu();
            CreateColumns();
        }

        private readonly DataService ds = new DataService();
        private readonly string samplePath = Path.Combine(AppContext.BaseDirectory, "Patients.csv");
        private readonly string defaultPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Tyuiu.YushkovAI.Sprint7", "Patients.csv");

        private List<Patient> patients = new List<Patient>();
        private List<Patient> filteredPatients = new List<Patient>();
        private string currentPath = "";
        private bool changed;
        private bool resettingFilters;

        private readonly ToolStripMenuItem menuSaveAs_YAI = new ToolStripMenuItem("Сохранить как…");
        private readonly ToolStripMenuItem menuAdd_YAI = new ToolStripMenuItem("Добавить");
        private readonly ToolStripMenuItem menuEdit_YAI = new ToolStripMenuItem("Изменить");
        private readonly ToolStripMenuItem menuDelete_YAI = new ToolStripMenuItem("Удалить");
        private readonly ToolStripMenuItem menuOutpatient_YAI = new ToolStripMenuItem("Амбулаторное лечение");
        private readonly ToolStripMenuItem menuRegistered_YAI = new ToolStripMenuItem("На диспансерном учёте");

        private void CreateMenu()
        {
            ToolStripItemCollection menu = contextMenuMain_YAI.Items;
            ToolStripMenuItem file = new ToolStripMenuItem("Файл");
            file.ToolTipText = "Открыть или сохранить список пациентов";
            file.DropDownItems.Add(new ToolStripMenuItem("Открыть…", null, buttonOpen_YAI_Click, Keys.Control | Keys.O));
            file.DropDownItems.Add(new ToolStripMenuItem("Сохранить", null, buttonSave_YAI_Click, Keys.Control | Keys.S));
            menuSaveAs_YAI.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            menuSaveAs_YAI.Click += buttonSave_YAI_Click;
            file.DropDownItems.Add(menuSaveAs_YAI);
            file.DropDownItems.Add("Открыть учебный пример", null, buttonSample_YAI_Click);
            file.DropDownItems.Add("Выход", null, buttonExit_YAI_Click);
            menu.Add(file);

            ToolStripMenuItem cards = new ToolStripMenuItem("Пациенты");
            cards.ToolTipText = "Добавить, изменить или удалить карту";
            menuAdd_YAI.ShortcutKeys = Keys.Insert;
            menuEdit_YAI.ShortcutKeys = Keys.F2;
            menuAdd_YAI.Click += buttonPatient_YAI_Click;
            menuEdit_YAI.Click += buttonPatient_YAI_Click;
            menuEdit_YAI.Enabled = menuDelete_YAI.Enabled = false;
            menuDelete_YAI.Click += buttonDelete_YAI_Click;
            cards.DropDownItems.AddRange(new ToolStripItem[] { menuAdd_YAI, menuEdit_YAI, menuDelete_YAI });
            menu.Add(cards);

            ToolStripMenuItem filter = new ToolStripMenuItem("Фильтр");
            filter.ToolTipText = "Отобрать пациентов по лечению и учёту";
            foreach (ToolStripMenuItem item in new[] { menuOutpatient_YAI, menuRegistered_YAI })
            {
                item.CheckOnClick = true;
                item.CheckedChanged += filter_YAI_Changed;
                filter.DropDownItems.Add(item);
            }
            ToolStripMenuItem reset = new ToolStripMenuItem("Показать всех", null, buttonReset_YAI_Click);
            reset.ShortcutKeyDisplayString = "Esc";
            filter.DropDownItems.Add(reset);
            menu.Add(filter);
            menu.Add("Статистика", null, buttonStatistics_YAI_Click).ToolTipText = "Статистика и диаграмма по видимым записям";
            menu.Add("О программе", null, buttonAbout_YAI_Click).ToolTipText = "Сведения о программе и авторе";
        }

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
            ListSortDirection direction = grid.SortOrder == SortOrder.Descending
                ? ListSortDirection.Descending : ListSortDirection.Ascending;
            filteredPatients = ds.FindPatients(patients, textBoxSearch_YAI.Text,
                menuOutpatient_YAI.Checked, menuRegistered_YAI.Checked, textBoxDate_YAI.Text);

            grid.Rows.Clear();
            DataGridViewRow? selectedRow = null;
            foreach (Patient patient in filteredPatients)
            {
                int row = grid.Rows.Add(patient.FullName, patient.BirthDate, patient.Number,
                    patient.Doctor, patient.Diagnosis, patient.Days, patient.Position, patient.Speciality,
                    patient.Outpatient ? "Да" : "Нет", patient.Registered ? "Да" : "Нет", patient.Note);
                grid.Rows[row].Tag = patient;
                if (patient == select)
                    selectedRow = grid.Rows[row];
            }
            if (sorted != null)
                grid.Sort(sorted, direction);
            if (selectedRow != null)
                grid.CurrentCell = selectedRow.Cells[0];

            buttonEdit_YAI.Enabled = menuEdit_YAI.Enabled = menuDelete_YAI.Enabled = filteredPatients.Count > 0;
            labelCount_YAI.Text = $"Показано {filteredPatients.Count} из {patients.Count}";
            if (menuOutpatient_YAI.Checked || menuRegistered_YAI.Checked)
                labelCount_YAI.Text += "   •   Включён фильтр";
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            Text = "Поликлиника" + (changed ? " *" : "");
            if (currentPath != "" && !currentPath.Equals(samplePath, StringComparison.OrdinalIgnoreCase))
                Text += " — " + currentPath;
        }

        // ПОИСК ПАЦИЕНТА
        private void buttonSearch_YAI_Click(object? sender, EventArgs e)
        {
            if (filteredPatients.Count > 0)
                dataGridViewPatients_YAI.Focus();
            else
                MessageBox.Show(this, "Проверьте ФИО, дату рождения и фильтры.", "Пациент не найден");
        }

        private void dataGridViewPatients_YAI_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
                dataGridViewPatients_YAI.CurrentCell = dataGridViewPatients_YAI[e.ColumnIndex, e.RowIndex];
        }

        private void dataGridViewPatients_YAI_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                buttonEdit_YAI.PerformClick();
        }

        private void labelFilter_YAI_Click(object? sender, EventArgs e)
        {
            TextBox field = sender == labelSearch_YAI ? textBoxSearch_YAI : textBoxDate_YAI;
            field.Focus();
        }

        private void textBoxFilter_YAI_FocusChanged(object? sender, EventArgs e)
        {
            TextBox field = (TextBox)sender!;
            field.Cursor = field.Focused ? Cursors.IBeam : Cursors.Arrow;
            field.BackColor = field.Focused ? Color.White : Color.Gray;
            field.ForeColor = field.Focused ? Color.Black : Color.White;
        }

        private void filter_YAI_Changed(object? sender, EventArgs e)
        {
            if (!resettingFilters)
                ShowPatients();
        }

        private void ClearFilters(Patient? select = null)
        {
            resettingFilters = true;
            textBoxSearch_YAI.Clear();
            textBoxDate_YAI.Clear();
            menuOutpatient_YAI.Checked = false;
            menuRegistered_YAI.Checked = false;
            resettingFilters = false;
            ShowPatients(select);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F10:
                    contextMenuMain_YAI.Show(panelTop_YAI, buttonEdit_YAI.Left, buttonEdit_YAI.Bottom);
                    return true;
                case Keys.Enter when textBoxSearch_YAI.Focused || textBoxDate_YAI.Focused:
                    buttonSearch_YAI.PerformClick();
                    return true;
                case Keys.F1:
                    buttonGuide_YAI.PerformClick();
                    return true;
                case Keys.Escape:
                    buttonReset_YAI_Click(this, EventArgs.Empty);
                    return true;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        private void buttonReset_YAI_Click(object? sender, EventArgs e)
        {
            ClearFilters();
            textBoxSearch_YAI.Focus();
        }

        // ДОБАВЛЕНИЕ И ИЗМЕНЕНИЕ КАРТЫ
        private void buttonPatient_YAI_Click(object? sender, EventArgs e)
        {
            bool add = sender == buttonAdd_YAI || sender == menuAdd_YAI;
            Patient? previous = add ? null : dataGridViewPatients_YAI.CurrentRow?.Tag as Patient;
            if (!add && previous == null)
                return;

            using FormPatient_YAI form = new FormPatient_YAI(patients, previous);
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            changed = true;
            if (previous == null)
            {
                patients.Add(form.Result);
                ClearFilters(form.Result);
            }
            else
            {
                patients[patients.IndexOf(previous)] = form.Result;
                ShowPatients(form.Result);
            }
        }

        private void buttonDelete_YAI_Click(object? sender, EventArgs e)
        {
            Patient? patient = dataGridViewPatients_YAI.CurrentRow?.Tag as Patient;
            if (patient == null)
                return;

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
            if (path == "" || path.Equals(samplePath, StringComparison.OrdinalIgnoreCase))
            {
                choosePath = choosePath || File.Exists(defaultPath);
                path = defaultPath;
            }
            if (choosePath)
            {
                saveFileDialogPatients_YAI.FileName = Path.GetFileName(path);
                if (saveFileDialogPatients_YAI.ShowDialog(this) != DialogResult.OK)
                    return false;
                path = saveFileDialogPatients_YAI.FileName;
                if (path.Equals(samplePath, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(this, "Выберите другое имя, чтобы сохранить учебный пример.", "Сохранение");
                    return false;
                }
            }
            try
            {
                if (path == defaultPath)
                    Directory.CreateDirectory(Path.GetDirectoryName(defaultPath)!);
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
                return true;

            DialogResult answer = MessageBox.Show(this, "Сохранить изменения в списке пациентов?",
                "Поликлиника", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            return answer == DialogResult.No || (answer == DialogResult.Yes && SaveFile(false));
        }

        private void buttonOpen_YAI_Click(object? sender, EventArgs e)
        {
            if (openFileDialogPatients_YAI.ShowDialog(this) == DialogResult.OK && CanCloseFile())
                LoadFile(openFileDialogPatients_YAI.FileName);
        }

        private void buttonSample_YAI_Click(object? sender, EventArgs e)
        {
            if (CanCloseFile())
                LoadFile(samplePath);
        }

        private void buttonSave_YAI_Click(object? sender, EventArgs e)
        {
            SaveFile(sender == menuSaveAs_YAI);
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
            using FormStatistics_YAI form = new FormStatistics_YAI(ds.GetStatistics(filteredPatients));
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
