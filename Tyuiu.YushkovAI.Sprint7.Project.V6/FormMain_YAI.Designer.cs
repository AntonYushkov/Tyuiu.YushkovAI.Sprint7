namespace Tyuiu.YushkovAI.Sprint7.Project.V6
{
    partial class FormMain_YAI
    {
        private System.ComponentModel.IContainer components = null!;
        private ToolTip toolTipHelp_YAI = null!;
        private OpenFileDialog openFileDialogPatients_YAI = null!;
        private SaveFileDialog saveFileDialogPatients_YAI = null!;
        private ContextMenuStrip contextMenuMain_YAI = null!;
        private Panel panelTop_YAI = null!;
        private Button buttonEdit_YAI = null!;
        private Button buttonSave_YAI = null!;
        private Button buttonAdd_YAI = null!;
        private Button buttonGuide_YAI = null!;
        private GroupBox groupBoxSearch_YAI = null!;
        private Label labelSearch_YAI = null!;
        private TextBox textBoxSearch_YAI = null!;
        private Label labelDate_YAI = null!;
        private TextBox textBoxDate_YAI = null!;
        private Panel panelNote_YAI = null!;
        private Label labelNote_YAI = null!;
        private Button buttonSearch_YAI = null!;
        private Splitter splitterPanels_YAI = null!;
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
            panelTop_YAI = new Panel();
            buttonEdit_YAI = new Button();
            buttonSave_YAI = new Button();
            buttonAdd_YAI = new Button();
            buttonGuide_YAI = new Button();
            groupBoxSearch_YAI = new GroupBox();
            labelSearch_YAI = new Label();
            textBoxSearch_YAI = new TextBox();
            labelDate_YAI = new Label();
            textBoxDate_YAI = new TextBox();
            panelNote_YAI = new Panel();
            labelNote_YAI = new Label();
            buttonSearch_YAI = new Button();
            splitterPanels_YAI = new Splitter();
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

            contextMenuMain_YAI.Name = "contextMenuMain_YAI";
            contextMenuMain_YAI.ShowItemToolTips = true;

            panelTop_YAI.Name = "panelTop_YAI";
            panelTop_YAI.Location = new Point(0, 0);
            panelTop_YAI.Size = new Size(798, 92);
            panelTop_YAI.Dock = DockStyle.Top;
            panelTop_YAI.TabIndex = 2;
            panelTop_YAI.ContextMenuStrip = contextMenuMain_YAI;
            toolTipHelp_YAI.SetToolTip(panelTop_YAI, "Меню — правая кнопка мыши или F10");
            panelTop_YAI.Controls.Add(buttonEdit_YAI);
            panelTop_YAI.Controls.Add(buttonSave_YAI);
            panelTop_YAI.Controls.Add(buttonAdd_YAI);
            panelTop_YAI.Controls.Add(buttonGuide_YAI);

            buttonEdit_YAI.Enabled = false;
            buttonEdit_YAI.Name = "buttonEdit_YAI";
            buttonEdit_YAI.Location = new Point(9, 11);
            buttonEdit_YAI.Size = new Size(70, 70);
            buttonEdit_YAI.AccessibleName = "Изменить карту пациента";
            toolTipHelp_YAI.SetToolTip(buttonEdit_YAI, "Изменить карту пациента");
            buttonEdit_YAI.BackgroundImage = (Image)resources.GetObject("buttonEdit_YAI.BackgroundImage")!;
            buttonEdit_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonEdit_YAI.FlatAppearance.BorderSize = 0;
            buttonEdit_YAI.FlatStyle = FlatStyle.Flat;
            buttonEdit_YAI.Click += buttonPatient_YAI_Click;

            buttonSave_YAI.Name = "buttonSave_YAI";
            buttonSave_YAI.Location = new Point(91, 11);
            buttonSave_YAI.Size = new Size(70, 70);
            buttonSave_YAI.AccessibleName = "Сохранить список пациентов";
            toolTipHelp_YAI.SetToolTip(buttonSave_YAI, "Сохранить список пациентов");
            buttonSave_YAI.BackgroundImage = (Image)resources.GetObject("buttonSave_YAI.BackgroundImage")!;
            buttonSave_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonSave_YAI.FlatAppearance.BorderSize = 0;
            buttonSave_YAI.FlatStyle = FlatStyle.Flat;
            buttonSave_YAI.Click += buttonSave_YAI_Click;

            buttonAdd_YAI.Name = "buttonAdd_YAI";
            buttonAdd_YAI.Location = new Point(173, 11);
            buttonAdd_YAI.Size = new Size(70, 70);
            buttonAdd_YAI.AccessibleName = "Добавить пациента";
            toolTipHelp_YAI.SetToolTip(buttonAdd_YAI, "Добавить пациента");
            buttonAdd_YAI.BackgroundImage = (Image)resources.GetObject("buttonAdd_YAI.BackgroundImage")!;
            buttonAdd_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonAdd_YAI.FlatAppearance.BorderSize = 0;
            buttonAdd_YAI.FlatStyle = FlatStyle.Flat;
            buttonAdd_YAI.Click += buttonPatient_YAI_Click;

            buttonGuide_YAI.Name = "buttonGuide_YAI";
            buttonGuide_YAI.Location = new Point(719, 11);
            buttonGuide_YAI.Size = new Size(70, 70);
            buttonGuide_YAI.AccessibleName = "Справка";
            toolTipHelp_YAI.SetToolTip(buttonGuide_YAI, "Как пользоваться программой (F1)");
            buttonGuide_YAI.BackgroundImage = (Image)resources.GetObject("buttonGuide_YAI.BackgroundImage")!;
            buttonGuide_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonGuide_YAI.FlatAppearance.BorderSize = 0;
            buttonGuide_YAI.FlatStyle = FlatStyle.Flat;
            buttonGuide_YAI.Click += buttonGuide_YAI_Click;
            buttonGuide_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            groupBoxSearch_YAI.Name = "groupBoxSearch_YAI";
            groupBoxSearch_YAI.Location = new Point(0, 92);
            groupBoxSearch_YAI.Size = new Size(393, 319);
            groupBoxSearch_YAI.Dock = DockStyle.Left;
            groupBoxSearch_YAI.TabIndex = 0;
            groupBoxSearch_YAI.ForeColor = Color.White;
            groupBoxSearch_YAI.Controls.Add(labelSearch_YAI);
            groupBoxSearch_YAI.Controls.Add(textBoxSearch_YAI);
            groupBoxSearch_YAI.Controls.Add(labelDate_YAI);
            groupBoxSearch_YAI.Controls.Add(textBoxDate_YAI);
            groupBoxSearch_YAI.Controls.Add(panelNote_YAI);
            groupBoxSearch_YAI.Controls.Add(buttonSearch_YAI);

            labelSearch_YAI.Name = "labelSearch_YAI";
            labelSearch_YAI.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold);
            labelSearch_YAI.Location = new Point(13, 32);
            labelSearch_YAI.Size = new Size(368, 29);
            labelSearch_YAI.Text = "Введите ФИО пациента:";
            labelSearch_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelSearch_YAI.Cursor = Cursors.IBeam;
            labelSearch_YAI.Click += labelFilter_YAI_Click;
            toolTipHelp_YAI.SetToolTip(labelSearch_YAI, "Введите часть ФИО, диагноза или другого поля");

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
            textBoxSearch_YAI.GotFocus += textBoxFilter_YAI_FocusChanged;
            textBoxSearch_YAI.LostFocus += textBoxFilter_YAI_FocusChanged;
            textBoxSearch_YAI.TextChanged += filter_YAI_Changed;

            labelDate_YAI.Name = "labelDate_YAI";
            labelDate_YAI.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold);
            labelDate_YAI.Location = new Point(13, 103);
            labelDate_YAI.Size = new Size(371, 29);
            labelDate_YAI.Text = "Введите дату рождения пациента:";
            labelDate_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelDate_YAI.Cursor = Cursors.IBeam;
            labelDate_YAI.Click += labelFilter_YAI_Click;
            toolTipHelp_YAI.SetToolTip(labelDate_YAI, "Введите дату или её часть, например 1998");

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
            textBoxDate_YAI.GotFocus += textBoxFilter_YAI_FocusChanged;
            textBoxDate_YAI.LostFocus += textBoxFilter_YAI_FocusChanged;
            textBoxDate_YAI.TextChanged += filter_YAI_Changed;

            panelNote_YAI.Name = "panelNote_YAI";
            panelNote_YAI.Location = new Point(12, 176);
            panelNote_YAI.Size = new Size(292, 90);
            panelNote_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelNote_YAI.BackColor = Color.White;
            panelNote_YAI.Padding = new Padding(1);
            panelNote_YAI.Controls.Add(labelNote_YAI);

            labelNote_YAI.Name = "labelNote_YAI";
            labelNote_YAI.Dock = DockStyle.Fill;
            labelNote_YAI.BackColor = Color.FromArgb(64, 64, 64);
            labelNote_YAI.ForeColor = Color.White;
            labelNote_YAI.Padding = new Padding(4, 0, 4, 0);
            labelNote_YAI.TextAlign = ContentAlignment.MiddleLeft;
            labelNote_YAI.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            labelNote_YAI.Text = "Для поиска достаточно части ФИО.\r\nДату можно указать не полностью.\r\nПример: Иванова, 1998.\r\nEsc — сброс. F10 — меню.";

            buttonSearch_YAI.Name = "buttonSearch_YAI";
            buttonSearch_YAI.Location = new Point(312, 190);
            buttonSearch_YAI.Size = new Size(63, 61);
            buttonSearch_YAI.AccessibleName = "Найти пациента";
            toolTipHelp_YAI.SetToolTip(buttonSearch_YAI, "Найти пациента");
            buttonSearch_YAI.BackgroundImage = (Image)resources.GetObject("buttonSearch_YAI.BackgroundImage")!;
            buttonSearch_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonSearch_YAI.FlatAppearance.BorderSize = 0;
            buttonSearch_YAI.FlatStyle = FlatStyle.Flat;
            buttonSearch_YAI.Click += buttonSearch_YAI_Click;
            buttonSearch_YAI.TabIndex = 2;
            buttonSearch_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            splitterPanels_YAI.Name = "splitterPanels_YAI";
            splitterPanels_YAI.Location = new Point(393, 92);
            splitterPanels_YAI.Size = new Size(3, 319);
            splitterPanels_YAI.MinSize = 393;
            splitterPanels_YAI.MinExtra = 398;
            splitterPanels_YAI.TabStop = false;

            groupBoxPatients_YAI.Name = "groupBoxPatients_YAI";
            groupBoxPatients_YAI.Location = new Point(396, 92);
            groupBoxPatients_YAI.Size = new Size(402, 319);
            groupBoxPatients_YAI.Dock = DockStyle.Fill;
            groupBoxPatients_YAI.TabIndex = 1;
            groupBoxPatients_YAI.Controls.Add(labelPatients_YAI);
            groupBoxPatients_YAI.Controls.Add(dataGridViewPatients_YAI);
            groupBoxPatients_YAI.Controls.Add(buttonConfirm_YAI);
            groupBoxPatients_YAI.Controls.Add(labelCount_YAI);

            labelPatients_YAI.Name = "labelPatients_YAI";
            labelPatients_YAI.Location = new Point(13, 32);
            labelPatients_YAI.Size = new Size(376, 29);
            labelPatients_YAI.Font = new Font("Segoe UI Black", 14.25F, FontStyle.Bold);
            labelPatients_YAI.ForeColor = Color.White;
            labelPatients_YAI.Text = "Данные о пациенте:";
            labelPatients_YAI.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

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
            dataGridViewPatients_YAI.CellMouseDown += dataGridViewPatients_YAI_CellMouseDown;
            dataGridViewPatients_YAI.CellDoubleClick += dataGridViewPatients_YAI_CellDoubleClick;
            toolTipHelp_YAI.SetToolTip(dataGridViewPatients_YAI, "Двойной щелчок — открыть карту. Правая кнопка мыши — меню.");

            buttonConfirm_YAI.Name = "buttonConfirm_YAI";
            buttonConfirm_YAI.Location = new Point(339, 257);
            buttonConfirm_YAI.Size = new Size(51, 50);
            buttonConfirm_YAI.AccessibleName = "Записать изменения в файл";
            toolTipHelp_YAI.SetToolTip(buttonConfirm_YAI, "Записать изменения в файл");
            buttonConfirm_YAI.BackgroundImage = (Image)resources.GetObject("buttonConfirm_YAI.BackgroundImage")!;
            buttonConfirm_YAI.BackgroundImageLayout = ImageLayout.Center;
            buttonConfirm_YAI.FlatAppearance.BorderSize = 0;
            buttonConfirm_YAI.FlatStyle = FlatStyle.Flat;
            buttonConfirm_YAI.Click += buttonSave_YAI_Click;
            buttonConfirm_YAI.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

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
            Controls.Add(groupBoxPatients_YAI);
            Controls.Add(splitterPanels_YAI);
            Controls.Add(groupBoxSearch_YAI);
            Controls.Add(panelTop_YAI);
            ContextMenuStrip = contextMenuMain_YAI;
            MinimumSize = new Size(814, 450);
            Icon = (Icon)resources.GetObject("$this.Icon")!;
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
