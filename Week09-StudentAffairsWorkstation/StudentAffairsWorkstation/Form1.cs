using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace StudentAffairsWorkstation
{
    public class Student
    {
        public string Name { get; set; }
        public string Department { get; set; }
        public string Email { get; set; }
        public int Level { get; set; }
        public double GPA { get; set; }
        public DateTime EnrolledDate { get; set; }
    }

    public partial class Form1 : Form
    {
        // Group 4: Data-Bound Controls
        private BindingList<Student> studentList;
        private BindingSource bindingSource;
        private BindingNavigator bindingNavigator;
        private DataGridView dgvStudents;

        // Group 3: Menus & Toolbars
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private ToolStripStatusLabel lblCount;
        private ToolStripStatusLabel lblClock;
        private ToolStripProgressBar progressBar;
        private ContextMenuStrip ctxGrid;

        // Group 2: Containers
        private TabControl tabControl;
        private SplitContainer splitContainer;

        // Group 1: Standard Controls
        private TextBox txtSearch;
        private ComboBox cmbDeptFilter;
        private TextBox txtName;
        private ComboBox cmbDepartment;
        private TextBox txtEmail;
        private NumericUpDown numLevel;
        private NumericUpDown numGPA;
        private DateTimePicker dtpEnrolled;
        private TextBox txtNotes;

        // Group 5: Dialogs
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private FontDialog fontDialog;
        private ColorDialog colorDialog;

        // Group 6: Non-Visual Components
        private System.Windows.Forms.Timer timerClock;
        private BackgroundWorker bgwImport;
        private ErrorProvider errorProvider;
        private ToolTip toolTip;
        private NotifyIcon notifyIcon;

        // Group 7: Printing
        private PrintDocument printDocument;
        private PrintPreviewDialog printPreviewDialog;
        private int printRowIndex = 0;

        public Form1()
        {
            InitializeComponent();
            InitializeData();
            SetupWorkstationUI();
            BindDataTriangle();
            StartBackgroundServices();
        }

        private void InitializeData()
        {
            studentList = new BindingList<Student>
            {
                new Student { Name = "Mert Yildiz", Department = "EENG", Email = "mert.yildiz@ogrenci.karabuk.edu.tr", Level = 3, GPA = 2.95, EnrolledDate = new DateTime(2024, 9, 19) },
                new Student { Name = "Elif Ozturk", Department = "CENG", Email = "elif.ozturk@ogrenci.karabuk.edu.tr", Level = 2, GPA = 3.74, EnrolledDate = new DateTime(2025, 9, 15) },
                new Student { Name = "Kaan Karaca", Department = "MENG", Email = "kaan.karaca@ogrenci.karabuk.edu.tr", Level = 4, GPA = 3.10, EnrolledDate = new DateTime(2023, 9, 12) },
                new Student { Name = "Nisa Polat", Department = "IENG", Email = "nisa.polat@ogrenci.karabuk.edu.tr", Level = 1, GPA = 3.52, EnrolledDate = new DateTime(2026, 9, 14) },
                new Student { Name = "Omer Faruk", Department = "CENG", Email = "omer.faruk@ogrenci.karabuk.edu.tr", Level = 3, GPA = 2.48, EnrolledDate = new DateTime(2024, 9, 18) }
            };
        }

        private void SetupWorkstationUI()
        {
            this.Text = "KBU Student Affairs Workstation - Lab & Assignment 9";
            this.Size = new Size(980, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F);

            // Group 6: Components initialization
            errorProvider = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
            toolTip = new ToolTip { IsBalloon = true, InitialDelay = 400 };
            timerClock = new System.Windows.Forms.Timer { Interval = 1000 };
            bgwImport = new BackgroundWorker { WorkerReportsProgress = true };
            notifyIcon = new NotifyIcon
            {
                Icon = SystemIcons.Application,
                Text = "KBU Student Affairs Workstation",
                Visible = true
            };

            // Group 5: Dialogs initialization
            openFileDialog = new OpenFileDialog { Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*" };
            saveFileDialog = new SaveFileDialog { Filter = "CSV Files (*.csv)|*.csv", DefaultExt = "csv", OverwritePrompt = true };
            fontDialog = new FontDialog { ShowColor = true };
            colorDialog = new ColorDialog { AllowFullOpen = true };

            // Group 7: Printing initialization
            printDocument = new PrintDocument { DocumentName = "KBU Student Report" };
            printDocument.BeginPrint += (s, e) => { printRowIndex = 0; };
            printDocument.PrintPage += PrintDocument_PrintPage;
            printPreviewDialog = new PrintPreviewDialog { Document = printDocument, Width = 800, Height = 600 };

            // Group 3: MenuStrip
            menuStrip = new MenuStrip();
            var mnuFile = new ToolStripMenuItem("&File");
            var mnuImport = new ToolStripMenuItem("&Import CSV...", null, (s, e) => ImportCsvWithDialog()) { ShortcutKeys = Keys.Control | Keys.O };
            var mnuExport = new ToolStripMenuItem("&Export CSV...", null, (s, e) => ExportCsvWithDialog()) { ShortcutKeys = Keys.Control | Keys.S };
            var mnuPreview = new ToolStripMenuItem("Print &Preview...", null, (s, e) => printPreviewDialog.ShowDialog(this)) { ShortcutKeys = Keys.Control | Keys.P };
            var mnuTray = new ToolStripMenuItem("Minimize to &Tray", null, (s, e) => { this.Hide(); notifyIcon.ShowBalloonTip(2000, "Workstation", "Running in system tray. Double-click to restore.", ToolTipIcon.Info); });
            var mnuExit = new ToolStripMenuItem("E&xit", null, (s, e) => Application.Exit()) { ShortcutKeys = Keys.Control | Keys.X };
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuImport, mnuExport, new ToolStripSeparator(), mnuPreview, mnuTray, new ToolStripSeparator(), mnuExit });

            var mnuView = new ToolStripMenuItem("&Preferences");
            var mnuFont = new ToolStripMenuItem("Notes &Font...", null, (s, e) => ChangeNotesFont());
            var mnuColor = new ToolStripMenuItem("Theme &Color...", null, (s, e) => ChangeThemeColor());
            mnuView.DropDownItems.AddRange(new ToolStripItem[] { mnuFont, mnuColor });
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuFile, mnuView });

            // Group 3: ToolStrip
            toolStrip = new ToolStrip();
            var btnTsImport = new ToolStripButton("Import CSV", null, (s, e) => ImportCsvWithDialog()) { ToolTipText = "Import students from CSV (Ctrl+O)" };
            var btnTsExport = new ToolStripButton("Export CSV", null, (s, e) => ExportCsvWithDialog()) { ToolTipText = "Export grid to CSV (Ctrl+S)" };
            var btnTsPrint = new ToolStripButton("Print Preview", null, (s, e) => printPreviewDialog.ShowDialog(this)) { ToolTipText = "Preview student report (Ctrl+P)" };
            toolStrip.Items.AddRange(new ToolStripItem[] { btnTsImport, btnTsExport, new ToolStripSeparator(), btnTsPrint });

            // Group 3: StatusStrip
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel("Ready") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            progressBar = new ToolStripProgressBar { Width = 120, Visible = false };
            lblCount = new ToolStripStatusLabel("Records: 0");
            lblClock = new ToolStripStatusLabel(DateTime.Now.ToLongTimeString());
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, progressBar, lblCount, lblClock });

            // Group 2: TabControl
            tabControl = new TabControl { Dock = DockStyle.Fill };
            TabPage tabData = new TabPage("Data Management");
            TabPage tabPrefs = new TabPage("Preferences & Notes");

            // Group 2: SplitContainer inside tabData
            splitContainer = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 530 };

            // Left Panel: Filter + BindingNavigator + DataGridView
            Panel pnlFilter = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(5) };
            Label lblSearch = new Label { Text = "Search:", Location = new Point(5, 11), AutoSize = true };
            txtSearch = new TextBox { Name = "txtSearch", Location = new Point(60, 8), Width = 180 };
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            toolTip.SetToolTip(txtSearch, "Type student name to filter dynamically");

            Label lblDeptF = new Label { Text = "Dept:", Location = new Point(255, 11), AutoSize = true };
            cmbDeptFilter = new ComboBox { Name = "cmbDeptFilter", Location = new Point(298, 8), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDeptFilter.Items.AddRange(new string[] { "ALL", "CENG", "EENG", "MENG", "IENG" });
            cmbDeptFilter.SelectedIndex = 0;
            cmbDeptFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
            pnlFilter.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblDeptF, cmbDeptFilter });

            bindingNavigator = new BindingNavigator(true) { Dock = DockStyle.Top };
            dgvStudents = new DataGridView
            {
                Name = "dgvStudents",
                Dock = DockStyle.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true
            };

            // Group 3: Adaptive ContextMenuStrip
            ctxGrid = new ContextMenuStrip();
            var ctxDelete = new ToolStripMenuItem("Delete Selected Student", null, (s, e) => { if (bindingSource.Current != null) { bindingSource.RemoveCurrent(); UpdateRecordCount("Student deleted."); } });
            var ctxPreview = new ToolStripMenuItem("Print Preview Report", null, (s, e) => printPreviewDialog.ShowDialog(this));
            ctxGrid.Items.AddRange(new ToolStripItem[] { ctxDelete, ctxPreview });
            ctxGrid.Opening += (s, e) => { ctxDelete.Enabled = dgvStudents.SelectedRows.Count > 0; };
            dgvStudents.ContextMenuStrip = ctxGrid;

            splitContainer.Panel1.Controls.Add(dgvStudents);
            splitContainer.Panel1.Controls.Add(bindingNavigator);
            splitContainer.Panel1.Controls.Add(pnlFilter);

            // Right Panel: Details GroupBox
            GroupBox grpDetails = new GroupBox { Text = "Student Details (Master-Detail)", Dock = DockStyle.Fill, Padding = new Padding(10) };

            Label l1 = new Label { Text = "Full Name:", Location = new Point(15, 35), AutoSize = true };
            txtName = new TextBox { Name = "txtName", Location = new Point(115, 32), Width = 220 };

            Label l2 = new Label { Text = "Department:", Location = new Point(15, 75), AutoSize = true };
            cmbDepartment = new ComboBox { Name = "cmbDepartment", Location = new Point(115, 72), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDepartment.Items.AddRange(new string[] { "CENG", "EENG", "MENG", "IENG" });

            Label l3 = new Label { Text = "E-Mail:", Location = new Point(15, 115), AutoSize = true };
            txtEmail = new TextBox { Name = "txtEmail", Location = new Point(115, 112), Width = 220 };
            txtEmail.TextChanged += (s, e) => ValidateFields();
            toolTip.SetToolTip(txtEmail, "Must contain '@' and '.' (e.g., name@uni.edu)");

            Label l4 = new Label { Text = "Level (1-4):", Location = new Point(15, 155), AutoSize = true };
            numLevel = new NumericUpDown { Name = "numLevel", Location = new Point(115, 152), Width = 100, Minimum = 1, Maximum = 4, Value = 1 };

            Label l5 = new Label { Text = "GPA (0.0-4.0):", Location = new Point(15, 195), AutoSize = true };
            numGPA = new NumericUpDown { Name = "numGPA", Location = new Point(115, 192), Width = 100, Minimum = -1, Maximum = 5, DecimalPlaces = 2, Increment = 0.10M };
            numGPA.ValueChanged += (s, e) => ValidateFields();
            toolTip.SetToolTip(numGPA, "Semantic rule: GPA must be strictly between 0.00 and 4.00");

            Label l6 = new Label { Text = "Enrolled Date:", Location = new Point(15, 235), AutoSize = true };
            dtpEnrolled = new DateTimePicker { Name = "dtpEnrolled", Location = new Point(115, 232), Width = 220, Format = DateTimePickerFormat.Short };

            Button btnSaveEdit = new Button { Text = "Commit Changes", Location = new Point(115, 280), Width = 130, Height = 34, BackColor = Color.FromArgb(128, 0, 32), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSaveEdit.Click += (s, e) =>
            {
                if (!ValidateFields())
                {
                    MessageBox.Show("Please fix validation errors marked with red icons.", "Validation Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                bindingSource.EndEdit();
                dgvStudents.Refresh();
                UpdateRecordCount("Changes committed successfully.");
            };

            grpDetails.Controls.AddRange(new Control[] { l1, txtName, l2, cmbDepartment, l3, txtEmail, l4, numLevel, l5, numGPA, l6, dtpEnrolled, btnSaveEdit });
            splitContainer.Panel2.Controls.Add(grpDetails);
            tabData.Controls.Add(splitContainer);

            // Second Tab: Preferences & Notes
            GroupBox grpPrefs = new GroupBox { Text = "Workspace Customization & Administrative Notes", Dock = DockStyle.Fill, Padding = new Padding(15) };
            Button btnFont = new Button { Text = "Choose Notes Font (FontDialog)", Location = new Point(20, 30), Size = new Size(220, 35) };
            btnFont.Click += (s, e) => ChangeNotesFont();

            Button btnColor = new Button { Text = "Choose Accent Color (ColorDialog)", Location = new Point(260, 30), Size = new Size(220, 35) };
            btnColor.Click += (s, e) => ChangeThemeColor();

            txtNotes = new TextBox
            {
                Name = "txtNotes",
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Location = new Point(20, 80),
                Size = new Size(880, 360),
                Text = "Administrative Notes:\r\n- All 7 Windows Forms control groups are integrated.\r\n- Use File > Export CSV or Import CSV for round-trip persistence."
            };
            grpPrefs.Controls.AddRange(new Control[] { btnFont, btnColor, txtNotes });
            tabPrefs.Controls.Add(grpPrefs);

            tabControl.TabPages.AddRange(new TabPage[] { tabData, tabPrefs });

            // Add main layout controls in proper dock order
            this.Controls.Add(tabControl);
            this.Controls.Add(toolStrip);
            this.Controls.Add(menuStrip);
            this.Controls.Add(statusStrip);
            this.MainMenuStrip = menuStrip;
        }

        private void BindDataTriangle()
        {
            bindingSource = new BindingSource { DataSource = studentList };
            dgvStudents.DataSource = bindingSource;
            bindingNavigator.BindingSource = bindingSource;

            txtName.DataBindings.Add("Text", bindingSource, "Name", true, DataSourceUpdateMode.OnPropertyChanged);
            cmbDepartment.DataBindings.Add("Text", bindingSource, "Department", true, DataSourceUpdateMode.OnPropertyChanged);
            txtEmail.DataBindings.Add("Text", bindingSource, "Email", true, DataSourceUpdateMode.OnPropertyChanged);
            numLevel.DataBindings.Add("Value", bindingSource, "Level", true, DataSourceUpdateMode.OnPropertyChanged);
            numGPA.DataBindings.Add("Value", bindingSource, "GPA", true, DataSourceUpdateMode.OnPropertyChanged);
            dtpEnrolled.DataBindings.Add("Value", bindingSource, "EnrolledDate", true, DataSourceUpdateMode.OnPropertyChanged);

            bindingSource.CurrentChanged += (s, e) => ValidateFields();
            bindingSource.ListChanged += (s, e) => UpdateRecordCount("List updated.");
            UpdateRecordCount("Ready.");
        }

        private void StartBackgroundServices()
        {
            timerClock.Tick += (s, e) => { lblClock.Text = DateTime.Now.ToLongTimeString(); };
            timerClock.Start();

            notifyIcon.DoubleClick += (s, e) =>
            {
                this.Show();
                this.WindowState = FormWindowState.Normal;
            };

            // Group 6: BackgroundWorker for non-blocking CSV import
            bgwImport.DoWork += (s, e) =>
            {
                string filePath = e.Argument.ToString();
                string[] lines = File.ReadAllLines(filePath);
                var imported = new List<Student>();
                int total = Math.Max(1, lines.Length - 1);

                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;
                    string[] p = lines[i].Split(',');
                    if (p.Length >= 6)
                    {
                        imported.Add(new Student
                        {
                            Name = p[0].Trim(),
                            Department = p[1].Trim(),
                            Email = p[2].Trim(),
                            Level = int.TryParse(p[3], out int lvl) ? lvl : 1,
                            GPA = double.TryParse(p[4], out double gpa) ? gpa : 0.0,
                            EnrolledDate = DateTime.TryParse(p[5], out DateTime dt) ? dt : DateTime.Today
                        });
                    }
                    Thread.Sleep(40); // Simulate workload to demonstrate responsive UI
                    bgwImport.ReportProgress(Math.Min(100, (i * 100) / total));
                }
                e.Result = imported;
            };

            bgwImport.ProgressChanged += (s, e) =>
            {
                progressBar.Value = e.ProgressPercentage;
                lblStatus.Text = $"Importing CSV... {e.ProgressPercentage}%";
            };

            bgwImport.RunWorkerCompleted += (s, e) =>
            {
                progressBar.Visible = false;
                if (e.Error != null)
                {
                    MessageBox.Show("Import error: " + e.Error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                var imported = e.Result as List<Student>;
                if (imported != null)
                {
                    studentList.Clear();
                    foreach (var st in imported) studentList.Add(st);
                    UpdateRecordCount($"Imported {imported.Count} records via BackgroundWorker.");
                }
            };
        }

        private bool ValidateFields()
        {
            bool valid = true;

            // Validation 1: E-mail format
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                errorProvider.SetError(txtEmail, "Invalid e-mail format (must contain '@' and '.').");
                valid = false;
            }
            else
            {
                errorProvider.SetError(txtEmail, "");
            }

            // Validation 2: Semantic GPA range (0.00 to 4.00)
            if (numGPA.Value < 0.00M || numGPA.Value > 4.00M)
            {
                errorProvider.SetError(numGPA, "GPA must be between 0.00 and 4.00.");
                valid = false;
            }
            else
            {
                errorProvider.SetError(numGPA, "");
            }

            return valid;
        }

        private void ApplyFilter()
        {
            string query = txtSearch.Text.Trim().ToLower();
            string dept = cmbDeptFilter.SelectedItem?.ToString() ?? "ALL";

            var filtered = studentList.Where(st =>
                (string.IsNullOrEmpty(query) || (st.Name != null && st.Name.ToLower().Contains(query))) &&
                (dept == "ALL" || st.Department == dept)).ToList();

            bindingSource.DataSource = new BindingList<Student>(filtered);
            lblCount.Text = $"Records: {filtered.Count}";
        }

        private void ExportCsvWithDialog()
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                var lines = new List<string> { "Name,Department,Email,Level,GPA,EnrolledDate" };
                foreach (var s in studentList)
                {
                    lines.Add($"{s.Name},{s.Department},{s.Email},{s.Level},{s.GPA},{s.EnrolledDate:yyyy-MM-dd}");
                }
                File.WriteAllLines(saveFileDialog.FileName, lines);
                UpdateRecordCount("Exported CSV to " + Path.GetFileName(saveFileDialog.FileName));
            }
        }

        private void ImportCsvWithDialog()
        {
            if (bgwImport.IsBusy) return;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                progressBar.Value = 0;
                progressBar.Visible = true;
                bgwImport.RunWorkerAsync(openFileDialog.FileName);
            }
        }

        private void ChangeNotesFont()
        {
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                txtNotes.Font = fontDialog.Font;
                txtNotes.ForeColor = fontDialog.Color;
                lblStatus.Text = "Notes font updated.";
            }
        }

        private void ChangeThemeColor()
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                statusStrip.BackColor = colorDialog.Color;
                lblStatus.Text = "Accent color updated.";
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            float y = e.MarginBounds.Top;
            Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            Font bodyFont = new Font("Segoe UI", 10);

            // Header on every page
            e.Graphics.DrawString("Karabuk University - Student Affairs Report", titleFont, Brushes.DarkRed, e.MarginBounds.Left, y);
            y += 35;
            e.Graphics.DrawLine(Pens.Gray, e.MarginBounds.Left, y, e.MarginBounds.Right, y);
            y += 15;

            while (printRowIndex < studentList.Count)
            {
                var st = studentList[printRowIndex];
                string line = $"{printRowIndex + 1}. {st.Name} | {st.Department} | Level: {st.Level} | GPA: {st.GPA:F2} | {st.Email}";
                e.Graphics.DrawString(line, bodyFont, Brushes.Black, e.MarginBounds.Left, y);
                y += 25;
                printRowIndex++;

                if (y + 30 > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            e.HasMorePages = false;
        }

        private void UpdateRecordCount(string message)
        {
            lblStatus.Text = message;
            lblCount.Text = $"Records: {bindingSource.Count}";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            notifyIcon.Visible = false;
            notifyIcon.Dispose();
            base.OnFormClosed(e);
        }
    }
}