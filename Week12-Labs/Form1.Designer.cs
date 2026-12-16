namespace Week12_Labs
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabCrud;
        private System.Windows.Forms.TabPage tabScene;
        private System.Windows.Forms.TabPage tabBall;

        // Lab 1 & 2 Controls
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtDept;
        private System.Windows.Forms.TextBox txtGpa;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.Label lblGpa;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblTotal;

        // Lab 3 Controls & Timer
        private DoubleBufferedPanel pnlScene;
        private System.Windows.Forms.Timer timerCar;

        // Lab 4 Controls & Timer
        private DoubleBufferedPanel pnlBall;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.TrackBar trkSpeed;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Timer timerBall;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabCrud = new System.Windows.Forms.TabPage();
            this.tabScene = new System.Windows.Forms.TabPage();
            this.tabBall = new System.Windows.Forms.TabPage();

            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtDept = new System.Windows.Forms.TextBox();
            this.txtGpa = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblDept = new System.Windows.Forms.Label();
            this.lblGpa = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();

            this.pnlScene = new DoubleBufferedPanel();
            this.timerCar = new System.Windows.Forms.Timer(this.components);

            this.pnlBall = new DoubleBufferedPanel();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.trkSpeed = new System.Windows.Forms.TrackBar();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.timerBall = new System.Windows.Forms.Timer(this.components);

            this.tabControl1.SuspendLayout();
            this.tabCrud.SuspendLayout();
            this.tabScene.SuspendLayout();
            this.tabBall.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkSpeed)).BeginInit();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Controls.Add(this.tabCrud);
            this.tabControl1.Controls.Add(this.tabScene);
            this.tabControl1.Controls.Add(this.tabBall);
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);

            // ================= TAB 1: LAB 1 & 2 (DATABASE CRUD) =================
            this.tabCrud.Text = "Lab 1 & 2: Database CRUD";
            this.tabCrud.Controls.Add(this.dgvStudents);
            this.tabCrud.Controls.Add(this.lblSearch);
            this.tabCrud.Controls.Add(this.txtSearch);
            this.tabCrud.Controls.Add(this.lblTotal);
            this.tabCrud.Controls.Add(this.lblName);
            this.tabCrud.Controls.Add(this.txtName);
            this.tabCrud.Controls.Add(this.lblDept);
            this.tabCrud.Controls.Add(this.txtDept);
            this.tabCrud.Controls.Add(this.lblGpa);
            this.tabCrud.Controls.Add(this.txtGpa);
            this.tabCrud.Controls.Add(this.btnAdd);
            this.tabCrud.Controls.Add(this.btnUpdate);
            this.tabCrud.Controls.Add(this.btnDelete);
            this.tabCrud.Controls.Add(this.btnClear);

            this.lblSearch.Location = new System.Drawing.Point(15, 15);
            this.lblSearch.Size = new System.Drawing.Size(110, 22);
            this.lblSearch.Text = "Search Name:";

            this.txtSearch.Location = new System.Drawing.Point(125, 12);
            this.txtSearch.Size = new System.Drawing.Size(345, 25);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.dgvStudents.Location = new System.Drawing.Point(15, 48);
            this.dgvStudents.Size = new System.Drawing.Size(455, 260);
            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudents_CellClick);

            this.lblTotal.Location = new System.Drawing.Point(15, 318);
            this.lblTotal.Size = new System.Drawing.Size(250, 22);
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Text = "Total Students: 0";

            this.lblName.Location = new System.Drawing.Point(490, 48);
            this.lblName.Size = new System.Drawing.Size(150, 20);
            this.lblName.Text = "Full Name:";

            this.txtName.Location = new System.Drawing.Point(490, 70);
            this.txtName.Size = new System.Drawing.Size(220, 25);

            this.lblDept.Location = new System.Drawing.Point(490, 108);
            this.lblDept.Size = new System.Drawing.Size(150, 20);
            this.lblDept.Text = "Department:";

            this.txtDept.Location = new System.Drawing.Point(490, 130);
            this.txtDept.Size = new System.Drawing.Size(220, 25);

            this.lblGpa.Location = new System.Drawing.Point(490, 168);
            this.lblGpa.Size = new System.Drawing.Size(150, 20);
            this.lblGpa.Text = "GPA (0.00 - 4.00):";

            this.txtGpa.Location = new System.Drawing.Point(490, 190);
            this.txtGpa.Size = new System.Drawing.Size(220, 25);

            this.btnAdd.Location = new System.Drawing.Point(490, 232);
            this.btnAdd.Size = new System.Drawing.Size(105, 32);
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnUpdate.Location = new System.Drawing.Point(605, 232);
            this.btnUpdate.Size = new System.Drawing.Size(105, 32);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.Location = new System.Drawing.Point(490, 274);
            this.btnDelete.Size = new System.Drawing.Size(105, 32);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnClear.Location = new System.Drawing.Point(605, 274);
            this.btnClear.Size = new System.Drawing.Size(105, 32);
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // ================= TAB 2: LAB 3 (GRAPHICS DRAWING) =================
            this.tabScene.Text = "Lab 3: Scene & Moving Car";
            this.tabScene.Controls.Add(this.pnlScene);

            this.pnlScene.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScene.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlScene.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlScene_Paint);

            this.timerCar.Interval = 30;
            this.timerCar.Tick += new System.EventHandler(this.timerCar_Tick);

            // ================= TAB 3: LAB 4 (BOUNCING BALL) =================
            this.tabBall.Text = "Lab 4: Bouncing Ball";
            this.tabBall.Controls.Add(this.pnlBall);
            this.tabBall.Controls.Add(this.btnStart);
            this.tabBall.Controls.Add(this.btnStop);
            this.tabBall.Controls.Add(this.lblSpeed);
            this.tabBall.Controls.Add(this.trkSpeed);

            this.pnlBall.Location = new System.Drawing.Point(15, 15);
            this.pnlBall.Size = new System.Drawing.Size(700, 275);
            this.pnlBall.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlBall.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBall.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBall_Paint);

            this.btnStart.Location = new System.Drawing.Point(15, 305);
            this.btnStart.Size = new System.Drawing.Size(95, 32);
            this.btnStart.Text = "Start";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

            this.btnStop.Location = new System.Drawing.Point(120, 305);
            this.btnStop.Size = new System.Drawing.Size(95, 32);
            this.btnStop.Text = "Stop";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

            this.lblSpeed.Location = new System.Drawing.Point(245, 312);
            this.lblSpeed.Size = new System.Drawing.Size(110, 22);
            this.lblSpeed.Text = "Speed: 5";

            this.trkSpeed.Location = new System.Drawing.Point(360, 302);
            this.trkSpeed.Size = new System.Drawing.Size(220, 40);
            this.trkSpeed.Minimum = 1;
            this.trkSpeed.Maximum = 15;
            this.trkSpeed.Value = 5;
            this.trkSpeed.Scroll += new System.EventHandler(this.trkSpeed_Scroll);

            this.timerBall.Interval = 25;
            this.timerBall.Tick += new System.EventHandler(this.timerBall_Tick);

            // Form1
            this.ClientSize = new System.Drawing.Size(740, 385);
            this.Controls.Add(this.tabControl1);
            this.Text = "CPE 317 — Labs 1, 2, 3 & 4 (Database + Graphics)";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form1_Load);

            this.tabControl1.ResumeLayout(false);
            this.tabCrud.ResumeLayout(false);
            this.tabCrud.PerformLayout();
            this.tabScene.ResumeLayout(false);
            this.tabBall.ResumeLayout(false);
            this.tabBall.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkSpeed)).EndInit();
            this.ResumeLayout(false);
        }
    }
}