namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    partial class FormMain_YAI
    {
        private System.ComponentModel.IContainer components = null!;
        private ToolTip toolTipHelp_YAI = null!;
        private OpenFileDialog openFileDialogPatients_YAI = null!;
        private SaveFileDialog saveFileDialogPatients_YAI = null!;
        private ContextMenuStrip contextMenuMain_YAI = null!;
        private ToolStripMenuItem menuFile_YAI = null!;
        private ToolStripMenuItem menuCards_YAI = null!;
        private ToolStripMenuItem menuFilter_YAI = null!;
        private ToolStripMenuItem menuOpen_YAI = null!;
        private ToolStripMenuItem menuSave_YAI = null!;
        private ToolStripMenuItem menuSaveAs_YAI = null!;
        private ToolStripMenuItem menuSample_YAI = null!;
        private ToolStripMenuItem menuExit_YAI = null!;
        private ToolStripMenuItem menuAdd_YAI = null!;
        private ToolStripMenuItem menuEdit_YAI = null!;
        private ToolStripMenuItem menuDelete_YAI = null!;
        private ToolStripMenuItem menuReset_YAI = null!;
        private ToolStripMenuItem menuAbout_YAI = null!;
        private ToolStripMenuItem menuStatistics_YAI = null!;
        private ToolStripMenuItem menuOutpatient_YAI = null!;
        private ToolStripMenuItem menuRegistered_YAI = null!;
        private Panel panelTop_YAI = null!;
        private Button buttonEdit_YAI = null!;
        private Button buttonSave_YAI = null!;
        private Button buttonAdd_YAI = null!;
        private Button buttonGuide_YAI = null!;
        private Panel panelLeft_YAI = null!;
        private GroupBox groupBoxSearch_YAI = null!;
        private Panel panelLineSearch_YAI = null!;
        private Label labelSearch_YAI = null!;
        private TextBox textBoxSearch_YAI = null!;
        private Panel panelLineDate_YAI = null!;
        private Label labelDate_YAI = null!;
        private TextBox textBoxDate_YAI = null!;
        private Panel panelNote_YAI = null!;
        private Label labelNote_YAI = null!;
        private Button buttonSearch_YAI = null!;
        private Splitter splitterPanels_YAI = null!;
        private Panel panelPatients_YAI = null!;
        private GroupBox groupBoxPatients_YAI = null!;
        private Label labelPatients_YAI = null!;
        private DataGridView dataGridViewPatients_YAI = null!;
        private Button buttonConfirm_YAI = null!;
        private Label labelCount_YAI = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_YAI));
            toolTipHelp_YAI = new ToolTip(components);
            openFileDialogPatients_YAI = new OpenFileDialog();
            saveFileDialogPatients_YAI = new SaveFileDialog();
            contextMenuMain_YAI = new ContextMenuStrip(components);
            menuFile_YAI = new ToolStripMenuItem();
            menuCards_YAI = new ToolStripMenuItem();
            menuFilter_YAI = new ToolStripMenuItem();
            menuOpen_YAI = new ToolStripMenuItem();
            menuSave_YAI = new ToolStripMenuItem();
            menuSaveAs_YAI = new ToolStripMenuItem();
            menuSample_YAI = new ToolStripMenuItem();
            menuExit_YAI = new ToolStripMenuItem();
            menuAdd_YAI = new ToolStripMenuItem();
            menuEdit_YAI = new ToolStripMenuItem();
            menuDelete_YAI = new ToolStripMenuItem();
            menuReset_YAI = new ToolStripMenuItem();
            menuAbout_YAI = new ToolStripMenuItem();
            menuStatistics_YAI = new ToolStripMenuItem();
            menuOutpatient_YAI = new ToolStripMenuItem();
            menuRegistered_YAI = new ToolStripMenuItem();
            panelTop_YAI = new Panel();
            buttonEdit_YAI = new Button();
            buttonSave_YAI = new Button();
            buttonAdd_YAI = new Button();
            buttonGuide_YAI = new Button();
            panelLeft_YAI = new Panel();
            groupBoxSearch_YAI = new GroupBox();
            panelLineSearch_YAI = new Panel();
            labelSearch_YAI = new Label();
            textBoxSearch_YAI = new TextBox();
            panelLineDate_YAI = new Panel();
            labelDate_YAI = new Label();
            textBoxDate_YAI = new TextBox();
            panelNote_YAI = new Panel();
            labelNote_YAI = new Label();
            buttonSearch_YAI = new Button();
            splitterPanels_YAI = new Splitter();
            panelPatients_YAI = new Panel();
            groupBoxPatients_YAI = new GroupBox();
            labelPatients_YAI = new Label();
            dataGridViewPatients_YAI = new DataGridView();
            buttonConfirm_YAI = new Button();
            labelCount_YAI = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPatients_YAI).BeginInit();
            SuspendLayout();

            toolTipHelp_YAI.ToolTipTitle = "Подсказка";
            toolTipHelp_YAI.InitialDelay = 400;
            toolTipHelp_YAI.ReshowDelay = 100;
            toolTipHelp_YAI.ShowAlways = true;
            openFileDialogPatients_YAI.Title = "Открыть список пациентов";
            openFileDialogPatients_YAI.Filter = "Файлы CSV (*.csv)|*.csv";
            saveFileDialogPatients_YAI.Title = "Сохранить список пациентов";
            saveFileDialogPatients_YAI.Filter = "Файлы CSV (*.csv)|*.csv";
            saveFileDialogPatients_YAI.DefaultExt = "csv";

            // contextMenuMain_YAI
            contextMenuMain_YAI.Name = "contextMenuMain_YAI";
            contextMenuMain_YAI.ShowItemToolTips = true;
            contextMenuMain_YAI.Items.AddRange(new ToolStripItem[] { menuFile_YAI, menuCards_YAI, menuFilter_YAI, menuStatistics_YAI, menuAbout_YAI });

            // menuFile_YAI
            menuFile_YAI.Name = "menuFile_YAI";
            menuFile_YAI.ToolTipText = "Открыть или сохранить список пациентов";
            menuFile_YAI.Text = "Файл";
            menuFile_YAI.DropDownItems.AddRange(new ToolStripItem[] { menuOpen_YAI, menuSave_YAI, menuSaveAs_YAI, menuSample_YAI, menuExit_YAI });

            // menuCards_YAI
            menuCards_YAI.Name = "menuCards_YAI";
            menuCards_YAI.ToolTipText = "Добавить, изменить или удалить карту";
            menuCards_YAI.Text = "Пациенты";
            menuCards_YAI.DropDownItems.AddRange(new ToolStripItem[] { menuAdd_YAI, menuEdit_YAI, menuDelete_YAI });

            // menuFilter_YAI
            menuFilter_YAI.Name = "menuFilter_YAI";
            menuFilter_YAI.ToolTipText = "Отобрать пациентов по лечению и учёту";
            menuFilter_YAI.Text = "Фильтр";
            menuFilter_YAI.DropDownItems.AddRange(new ToolStripItem[] { menuOutpatient_YAI, menuRegistered_YAI, menuReset_YAI });

            // menuOpen_YAI
            menuOpen_YAI.Name = "menuOpen_YAI";
            menuOpen_YAI.Text = "Открыть…";
            menuOpen_YAI.Click += buttonOpen_YAI_Click;
            menuOpen_YAI.ShortcutKeys = Keys.Control | Keys.O;

            // menuSave_YAI
            menuSave_YAI.Name = "menuSave_YAI";
            menuSave_YAI.Text = "Сохранить";
            menuSave_YAI.Click += buttonSave_YAI_Click;
            menuSave_YAI.ShortcutKeys = Keys.Control | Keys.S;

            // menuSaveAs_YAI
            menuSaveAs_YAI.Name = "menuSaveAs_YAI";
            menuSaveAs_YAI.Text = "Сохранить как…";
            menuSaveAs_YAI.Click += buttonSaveAs_YAI_Click;
            menuSaveAs_YAI.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;

            // menuSample_YAI
            menuSample_YAI.Name = "menuSample_YAI";
            menuSample_YAI.Text = "Открыть учебный пример";
            menuSample_YAI.Click += buttonSample_YAI_Click;

            // menuExit_YAI
            menuExit_YAI.Name = "menuExit_YAI";
            menuExit_YAI.Text = "Выход";
            menuExit_YAI.Click += buttonExit_YAI_Click;

            // menuAdd_YAI
            menuAdd_YAI.Name = "menuAdd_YAI";
            menuAdd_YAI.Text = "Добавить";
            menuAdd_YAI.Click += buttonAdd_YAI_Click;
            menuAdd_YAI.ShortcutKeys = Keys.Insert;

            // menuEdit_YAI
            menuEdit_YAI.Name = "menuEdit_YAI";
            menuEdit_YAI.Text = "Изменить";
            menuEdit_YAI.Click += buttonEdit_YAI_Click;
            menuEdit_YAI.ShortcutKeys = Keys.F2;

            // menuDelete_YAI
            menuDelete_YAI.Name = "menuDelete_YAI";
            menuDelete_YAI.Text = "Удалить";
            menuDelete_YAI.Click += buttonDelete_YAI_Click;

            // menuReset_YAI
            menuReset_YAI.Name = "menuReset_YAI";
            menuReset_YAI.Text = "Показать всех";
            menuReset_YAI.Click += buttonReset_YAI_Click;
            menuReset_YAI.ShortcutKeyDisplayString = "Esc";

            // menuAbout_YAI
            menuAbout_YAI.Name = "menuAbout_YAI";
            menuAbout_YAI.ToolTipText = "Сведения о программе и авторе";
            menuAbout_YAI.Text = "О программе";
            menuAbout_YAI.Click += buttonAbout_YAI_Click;

            // menuStatistics_YAI
            menuStatistics_YAI.Name = "menuStatistics_YAI";
            menuStatistics_YAI.ToolTipText = "Посмотреть статистику и диаграмму по видимым записям";
            menuStatistics_YAI.Text = "Статистика";
            menuStatistics_YAI.Click += buttonStatistics_YAI_Click;

            // menuOutpatient_YAI
            menuOutpatient_YAI.Name = "menuOutpatient_YAI";
            menuOutpatient_YAI.Text = "Амбулаторное лечение";
            menuOutpatient_YAI.CheckOnClick = true;
            menuOutpatient_YAI.CheckedChanged += filter_YAI_Changed;

            // menuRegistered_YAI
            menuRegistered_YAI.Name = "menuRegistered_YAI";
            menuRegistered_YAI.Text = "На диспансерном учёте";
            menuRegistered_YAI.CheckOnClick = true;
            menuRegistered_YAI.CheckedChanged += filter_YAI_Changed;

            // panelTop_YAI
            panelTop_YAI.Name = "panelTop_YAI";
            panelTop_YAI.Location = new Point(0, 0);
            panelTop_YAI.Size = new Size(798, 92);
            panelTop_YAI.BackColor = Color.FromArgb(64, 64, 64);
            panelTop_YAI.Dock = DockStyle.Top;
            panelTop_YAI.TabIndex = 2;
            panelTop_YAI.ContextMenuStrip = contextMenuMain_YAI;
            toolTipHelp_YAI.SetToolTip(panelTop_YAI, "Меню — правая кнопка мыши или F10");
            panelTop_YAI.Controls.Add(buttonEdit_YAI);
            panelTop_YAI.Controls.Add(buttonSave_YAI);
            panelTop_YAI.Controls.Add(buttonAdd_YAI);
            panelTop_YAI.Controls.Add(buttonGuide_YAI);

            // buttonEdit_YAI
            buttonEdit_YAI.Name = "buttonEdit_YAI";
            buttonEdit_YAI.Location = new Point(9, 11);
            buttonEdit_YAI.Size = new Size(70, 70);
            buttonEdit_YAI.AccessibleName = "Изменить карту пациента";
            toolTipHelp_YAI.SetToolTip(buttonEdit_YAI, "Изменить карту пациента");
            buttonEdit_YAI.BackgroundImage = (Image)resources.GetObject("buttonEdit_YAI.BackgroundImage")!;
            buttonEdit_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonEdit_YAI.BackColor = Color.Transparent;
            buttonEdit_YAI.ForeColor = Color.White;
            buttonEdit_YAI.FlatAppearance.BorderSize = 0;
            buttonEdit_YAI.FlatAppearance.MouseOverBackColor = Color.FromArgb(85, 85, 85);
            buttonEdit_YAI.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 100, 100);
            buttonEdit_YAI.FlatStyle = FlatStyle.Flat;
            buttonEdit_YAI.Click += buttonEdit_YAI_Click;

            // buttonSave_YAI
            buttonSave_YAI.Name = "buttonSave_YAI";
            buttonSave_YAI.Location = new Point(91, 11);
            buttonSave_YAI.Size = new Size(70, 70);
            buttonSave_YAI.AccessibleName = "Сохранить список пациентов";
            toolTipHelp_YAI.SetToolTip(buttonSave_YAI, "Сохранить список пациентов");
            buttonSave_YAI.BackgroundImage = (Image)resources.GetObject("buttonSave_YAI.BackgroundImage")!;
            buttonSave_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonSave_YAI.BackColor = Color.Transparent;
            buttonSave_YAI.ForeColor = Color.White;
            buttonSave_YAI.FlatAppearance.BorderSize = 0;
            buttonSave_YAI.FlatAppearance.MouseOverBackColor = Color.FromArgb(85, 85, 85);
            buttonSave_YAI.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 100, 100);
            buttonSave_YAI.FlatStyle = FlatStyle.Flat;
            buttonSave_YAI.Click += buttonSave_YAI_Click;

            // buttonAdd_YAI
            buttonAdd_YAI.Name = "buttonAdd_YAI";
            buttonAdd_YAI.Location = new Point(173, 11);
            buttonAdd_YAI.Size = new Size(70, 70);
            buttonAdd_YAI.AccessibleName = "Добавить пациента";
            toolTipHelp_YAI.SetToolTip(buttonAdd_YAI, "Добавить пациента");
            buttonAdd_YAI.BackgroundImage = (Image)resources.GetObject("buttonAdd_YAI.BackgroundImage")!;
            buttonAdd_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonAdd_YAI.BackColor = Color.Transparent;
            buttonAdd_YAI.ForeColor = Color.White;
            buttonAdd_YAI.FlatAppearance.BorderSize = 0;
            buttonAdd_YAI.FlatAppearance.MouseOverBackColor = Color.FromArgb(85, 85, 85);
            buttonAdd_YAI.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 100, 100);
            buttonAdd_YAI.FlatStyle = FlatStyle.Flat;
            buttonAdd_YAI.Click += buttonAdd_YAI_Click;

            // buttonGuide_YAI
            buttonGuide_YAI.Name = "buttonGuide_YAI";
            buttonGuide_YAI.Location = new Point(719, 11);
            buttonGuide_YAI.Size = new Size(70, 70);
            buttonGuide_YAI.AccessibleName = "Справка";
            toolTipHelp_YAI.SetToolTip(buttonGuide_YAI, "Как пользоваться программой (F1)");
            buttonGuide_YAI.BackgroundImage = (Image)resources.GetObject("buttonGuide_YAI.BackgroundImage")!;
            buttonGuide_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonGuide_YAI.BackColor = Color.Transparent;
            buttonGuide_YAI.ForeColor = Color.White;
            buttonGuide_YAI.FlatAppearance.BorderSize = 0;
            buttonGuide_YAI.FlatAppearance.MouseOverBackColor = Color.FromArgb(85, 85, 85);
            buttonGuide_YAI.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 100, 100);
            buttonGuide_YAI.FlatStyle = FlatStyle.Flat;
            buttonGuide_YAI.Click += buttonGuide_YAI_Click;
            buttonGuide_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // panelLeft_YAI
            panelLeft_YAI.Name = "panelLeft_YAI";
            panelLeft_YAI.Location = new Point(0, 92);
            panelLeft_YAI.Size = new Size(393, 319);
            panelLeft_YAI.Dock = DockStyle.Left;
            panelLeft_YAI.TabIndex = 0;
            panelLeft_YAI.Controls.Add(groupBoxSearch_YAI);

            // groupBoxSearch_YAI
            groupBoxSearch_YAI.Name = "groupBoxSearch_YAI";
            groupBoxSearch_YAI.Location = new Point(0, 0);
            groupBoxSearch_YAI.Size = new Size(393, 319);
            groupBoxSearch_YAI.Dock = DockStyle.Fill;
            groupBoxSearch_YAI.ForeColor = Color.White;
            groupBoxSearch_YAI.Controls.Add(labelSearch_YAI);
            groupBoxSearch_YAI.Controls.Add(textBoxSearch_YAI);
            groupBoxSearch_YAI.Controls.Add(panelLineSearch_YAI);
            groupBoxSearch_YAI.Controls.Add(labelDate_YAI);
            groupBoxSearch_YAI.Controls.Add(textBoxDate_YAI);
            groupBoxSearch_YAI.Controls.Add(panelLineDate_YAI);
            groupBoxSearch_YAI.Controls.Add(panelNote_YAI);
            groupBoxSearch_YAI.Controls.Add(buttonSearch_YAI);

            // labelSearch_YAI
            labelSearch_YAI.Name = "labelSearch_YAI";
            labelSearch_YAI.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold);
            labelSearch_YAI.Location = new Point(13, 32);
            labelSearch_YAI.Size = new Size(368, 29);
            labelSearch_YAI.Text = "Введите ФИО пациента:";
            labelSearch_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelSearch_YAI.Cursor = Cursors.IBeam;
            labelSearch_YAI.Click += labelFilter_YAI_Click;
            toolTipHelp_YAI.SetToolTip(labelSearch_YAI, "Введите часть ФИО, диагноза или другого поля");

            // panelLineSearch_YAI
            panelLineSearch_YAI.Name = "panelLineSearch_YAI";
            panelLineSearch_YAI.Location = new Point(12, 99);
            panelLineSearch_YAI.Size = new Size(368, 2);
            panelLineSearch_YAI.BackColor = Color.DeepSkyBlue;
            panelLineSearch_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelLineSearch_YAI.Visible = false;

            // textBoxSearch_YAI
            textBoxSearch_YAI.Name = "textBoxSearch_YAI";
            textBoxSearch_YAI.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold);
            textBoxSearch_YAI.Location = new Point(12, 64);
            textBoxSearch_YAI.Size = new Size(368, 33);
            textBoxSearch_YAI.TabIndex = 0;
            textBoxSearch_YAI.BorderStyle = BorderStyle.FixedSingle;
            textBoxSearch_YAI.BackColor = Color.Gray;
            textBoxSearch_YAI.ForeColor = Color.White;
            textBoxSearch_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            toolTipHelp_YAI.SetToolTip(textBoxSearch_YAI, "Введите часть ФИО, диагноза или другого поля");
            textBoxSearch_YAI.Cursor = Cursors.IBeam;
            textBoxSearch_YAI.Enter += textBoxFilter_YAI_Enter;
            textBoxSearch_YAI.Leave += textBoxFilter_YAI_Leave;
            textBoxSearch_YAI.MouseEnter += textBoxFilter_YAI_MouseEnter;
            textBoxSearch_YAI.MouseLeave += textBoxFilter_YAI_MouseLeave;
            textBoxSearch_YAI.TextChanged += filter_YAI_Changed;

            // labelDate_YAI
            labelDate_YAI.Name = "labelDate_YAI";
            labelDate_YAI.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold);
            labelDate_YAI.Location = new Point(13, 103);
            labelDate_YAI.Size = new Size(371, 29);
            labelDate_YAI.Text = "Введите дату рождения пациента:";
            labelDate_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelDate_YAI.Cursor = Cursors.IBeam;
            labelDate_YAI.Click += labelFilter_YAI_Click;
            toolTipHelp_YAI.SetToolTip(labelDate_YAI, "Введите дату или её часть, например 1998");

            // panelLineDate_YAI
            panelLineDate_YAI.Name = "panelLineDate_YAI";
            panelLineDate_YAI.Location = new Point(12, 170);
            panelLineDate_YAI.Size = new Size(368, 2);
            panelLineDate_YAI.BackColor = Color.DeepSkyBlue;
            panelLineDate_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelLineDate_YAI.Visible = false;

            // textBoxDate_YAI
            textBoxDate_YAI.Name = "textBoxDate_YAI";
            textBoxDate_YAI.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold);
            textBoxDate_YAI.Location = new Point(12, 135);
            textBoxDate_YAI.Size = new Size(368, 33);
            textBoxDate_YAI.TabIndex = 1;
            textBoxDate_YAI.BorderStyle = BorderStyle.FixedSingle;
            textBoxDate_YAI.BackColor = Color.Gray;
            textBoxDate_YAI.ForeColor = Color.White;
            textBoxDate_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            toolTipHelp_YAI.SetToolTip(textBoxDate_YAI, "Введите дату или её часть, например 1998");
            textBoxDate_YAI.Cursor = Cursors.IBeam;
            textBoxDate_YAI.Enter += textBoxFilter_YAI_Enter;
            textBoxDate_YAI.Leave += textBoxFilter_YAI_Leave;
            textBoxDate_YAI.MouseEnter += textBoxFilter_YAI_MouseEnter;
            textBoxDate_YAI.MouseLeave += textBoxFilter_YAI_MouseLeave;
            textBoxDate_YAI.TextChanged += filter_YAI_Changed;

            // panelNote_YAI
            panelNote_YAI.Name = "panelNote_YAI";
            panelNote_YAI.Location = new Point(12, 176);
            panelNote_YAI.Size = new Size(292, 90);
            panelNote_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelNote_YAI.BackColor = Color.White;
            panelNote_YAI.Padding = new Padding(1);
            panelNote_YAI.Controls.Add(labelNote_YAI);

            // labelNote_YAI
            labelNote_YAI.Name = "labelNote_YAI";
            labelNote_YAI.Dock = DockStyle.Fill;
            labelNote_YAI.BackColor = Color.FromArgb(64, 64, 64);
            labelNote_YAI.ForeColor = Color.White;
            labelNote_YAI.Padding = new Padding(4, 0, 4, 0);
            labelNote_YAI.TextAlign = ContentAlignment.MiddleLeft;
            labelNote_YAI.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            labelNote_YAI.Text = "Для поиска достаточно части ФИО.\r\nДату можно указать не полностью.\r\nПример: Иванова, 1998.\r\nEsc — сброс. F10 — меню.";

            // buttonSearch_YAI
            buttonSearch_YAI.Name = "buttonSearch_YAI";
            buttonSearch_YAI.Location = new Point(312, 190);
            buttonSearch_YAI.Size = new Size(63, 61);
            buttonSearch_YAI.AccessibleName = "Найти пациента";
            toolTipHelp_YAI.SetToolTip(buttonSearch_YAI, "Найти пациента");
            buttonSearch_YAI.BackgroundImage = (Image)resources.GetObject("buttonSearch_YAI.BackgroundImage")!;
            buttonSearch_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonSearch_YAI.BackColor = Color.Transparent;
            buttonSearch_YAI.ForeColor = Color.White;
            buttonSearch_YAI.FlatAppearance.BorderSize = 0;
            buttonSearch_YAI.FlatAppearance.MouseOverBackColor = Color.FromArgb(85, 85, 85);
            buttonSearch_YAI.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 100, 100);
            buttonSearch_YAI.FlatStyle = FlatStyle.Flat;
            buttonSearch_YAI.Click += buttonSearch_YAI_Click;
            buttonSearch_YAI.TabIndex = 2;
            buttonSearch_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // splitterPanels_YAI
            splitterPanels_YAI.Name = "splitterPanels_YAI";
            splitterPanels_YAI.Location = new Point(393, 92);
            splitterPanels_YAI.Size = new Size(3, 319);
            splitterPanels_YAI.MinSize = 393;
            splitterPanels_YAI.MinExtra = 398;
            splitterPanels_YAI.TabStop = false;

            // panelPatients_YAI
            panelPatients_YAI.Name = "panelPatients_YAI";
            panelPatients_YAI.Location = new Point(396, 92);
            panelPatients_YAI.Size = new Size(402, 319);
            panelPatients_YAI.Dock = DockStyle.Fill;
            panelPatients_YAI.TabIndex = 1;
            panelPatients_YAI.Controls.Add(groupBoxPatients_YAI);

            // groupBoxPatients_YAI
            groupBoxPatients_YAI.Name = "groupBoxPatients_YAI";
            groupBoxPatients_YAI.Location = new Point(0, 0);
            groupBoxPatients_YAI.Size = new Size(402, 319);
            groupBoxPatients_YAI.Dock = DockStyle.Fill;
            groupBoxPatients_YAI.Controls.Add(labelPatients_YAI);
            groupBoxPatients_YAI.Controls.Add(dataGridViewPatients_YAI);
            groupBoxPatients_YAI.Controls.Add(buttonConfirm_YAI);
            groupBoxPatients_YAI.Controls.Add(labelCount_YAI);

            // labelPatients_YAI
            labelPatients_YAI.Name = "labelPatients_YAI";
            labelPatients_YAI.Location = new Point(13, 32);
            labelPatients_YAI.Size = new Size(376, 29);
            labelPatients_YAI.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold);
            labelPatients_YAI.ForeColor = Color.White;
            labelPatients_YAI.Text = "Данные о пациенте:";
            labelPatients_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            // dataGridViewPatients_YAI
            dataGridViewPatients_YAI.Name = "dataGridViewPatients_YAI";
            dataGridViewPatients_YAI.Location = new Point(13, 64);
            dataGridViewPatients_YAI.Size = new Size(376, 187);
            dataGridViewPatients_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dataGridViewPatients_YAI.ReadOnly = true;
            dataGridViewPatients_YAI.AllowUserToAddRows = false;
            dataGridViewPatients_YAI.AllowUserToDeleteRows = false;
            dataGridViewPatients_YAI.AllowUserToResizeRows = false;
            dataGridViewPatients_YAI.MultiSelect = false;
            dataGridViewPatients_YAI.RowHeadersVisible = false;
            dataGridViewPatients_YAI.RowTemplate.Height = 20;
            dataGridViewPatients_YAI.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dataGridViewPatients_YAI.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPatients_YAI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPatients_YAI.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPatients_YAI.ContextMenuStrip = contextMenuMain_YAI;
            dataGridViewPatients_YAI.CellMouseDown += dataGridViewPatients_YAI_CellMouseDown;
            dataGridViewPatients_YAI.SelectionChanged += dataGridViewPatients_YAI_SelectionChanged;
            dataGridViewPatients_YAI.CellDoubleClick += dataGridViewPatients_YAI_CellDoubleClick;
            toolTipHelp_YAI.SetToolTip(dataGridViewPatients_YAI, "Двойной щелчок — открыть карту. Правая кнопка мыши — меню.");

            // buttonConfirm_YAI
            buttonConfirm_YAI.Name = "buttonConfirm_YAI";
            buttonConfirm_YAI.Location = new Point(339, 257);
            buttonConfirm_YAI.Size = new Size(51, 50);
            buttonConfirm_YAI.AccessibleName = "Записать изменения в файл";
            toolTipHelp_YAI.SetToolTip(buttonConfirm_YAI, "Записать изменения в файл");
            buttonConfirm_YAI.BackgroundImage = (Image)resources.GetObject("buttonConfirm_YAI.BackgroundImage")!;
            buttonConfirm_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonConfirm_YAI.BackColor = Color.Transparent;
            buttonConfirm_YAI.ForeColor = Color.White;
            buttonConfirm_YAI.FlatAppearance.BorderSize = 0;
            buttonConfirm_YAI.FlatAppearance.MouseOverBackColor = Color.FromArgb(85, 85, 85);
            buttonConfirm_YAI.FlatAppearance.MouseDownBackColor = Color.FromArgb(100, 100, 100);
            buttonConfirm_YAI.FlatStyle = FlatStyle.Flat;
            buttonConfirm_YAI.Click += buttonSave_YAI_Click;
            buttonConfirm_YAI.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            // labelCount_YAI
            labelCount_YAI.Name = "labelCount_YAI";
            labelCount_YAI.Location = new Point(13, 266);
            labelCount_YAI.Size = new Size(314, 35);
            labelCount_YAI.ForeColor = Color.White;
            labelCount_YAI.TextAlign = ContentAlignment.MiddleLeft;
            labelCount_YAI.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(798, 411);
            Controls.Add(panelPatients_YAI);
            Controls.Add(splitterPanels_YAI);
            Controls.Add(panelLeft_YAI);
            Controls.Add(panelTop_YAI);
            ContextMenuStrip = contextMenuMain_YAI;
            MinimumSize = new Size(814, 450);
            Name = "FormMain_YAI";
            Text = "Поликлиника";
            StartPosition = FormStartPosition.CenterScreen;
            Load += FormMain_YAI_Load;
            FormClosing += FormMain_YAI_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dataGridViewPatients_YAI).EndInit();
            ResumeLayout(false);
        }
    }
}
