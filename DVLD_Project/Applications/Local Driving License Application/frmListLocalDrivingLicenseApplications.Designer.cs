namespace DVLD_Project.Applications.LocalDrivingLicenseApplication
{
    partial class frmListLocalDrivingLicenseApplications
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle gheader = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle gcell = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle galt = new System.Windows.Forms.DataGridViewCellStyle();
            this.icnTitle = new DVLD_Project.RoundedIcon();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.pnlToolbar = new DVLD_Project.RoundedPanel();
            this.icnFilter = new DVLD_Project.RoundedIcon();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxFilterBy = new DVLD_Project.ModernComboBox();
            this.textBoxFilterBy = new DVLD_Project.ModernTextBox();
            this.cbStatusFilter = new DVLD_Project.ModernComboBox();
            this.button1 = new DVLD_Project.RoundedButton();
            this.panel1 = new DVLD_Project.RoundedPanel();
            this.dataGridView = new DVLD_Project.ModernGrid();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClose = new DVLD_Project.RoundedButton();
            this.cmsAplication = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripShowDetailse = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolStripMenuEditAplication = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuDeleteApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolStripCancelApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuSechduleTest = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSechduleVisionTest = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSechduleWrittenTest = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSechduleStreetTest = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripIssueDrivingLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripShowLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripShowPersonLicenseHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlToolbar.SuspendLayout();
            this.panel1.SuspendLayout();
            this.cmsAplication.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icnFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            //
            // icnTitle
            //
            this.icnTitle.BackTint = System.Drawing.Color.FromArgb(219, 234, 254);
            this.icnTitle.Glyph = "";
            this.icnTitle.IconColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.icnTitle.Location = new System.Drawing.Point(24, 20);
            this.icnTitle.Name = "icnTitle";
            this.icnTitle.Radius = 14;
            this.icnTitle.Size = new System.Drawing.Size(58, 58);
            this.icnTitle.TabStop = false;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.label2.Location = new System.Drawing.Point(94, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(300, 37);
            this.label2.Text = "Local Driving License Applications";
            //
            // lblSubTitle
            //
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubTitle.Location = new System.Drawing.Point(97, 54);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(300, 20);
            this.lblSubTitle.Text = "Track applications, schedule tests and issue licenses. Right-click a row for actions.";
            //
            // pnlToolbar
            //
            this.pnlToolbar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.pnlToolbar.BorderSize = 1;
            this.pnlToolbar.Controls.Add(this.icnFilter);
            this.pnlToolbar.Controls.Add(this.label1);
            this.pnlToolbar.Controls.Add(this.comboBoxFilterBy);
            this.pnlToolbar.Controls.Add(this.textBoxFilterBy);
            this.pnlToolbar.Controls.Add(this.cbStatusFilter);
            this.pnlToolbar.Controls.Add(this.button1);
            this.pnlToolbar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.pnlToolbar.Location = new System.Drawing.Point(16, 94);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Radius = 18;
            this.pnlToolbar.Size = new System.Drawing.Size(1232, 72);
            //
            // icnFilter
            //
            this.icnFilter.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.icnFilter.Glyph = "";
            this.icnFilter.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.icnFilter.Location = new System.Drawing.Point(18, 15);
            this.icnFilter.Name = "icnFilter";
            this.icnFilter.Radius = 12;
            this.icnFilter.Size = new System.Drawing.Size(42, 42);
            this.icnFilter.TabStop = false;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.label1.Location = new System.Drawing.Point(70, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 20);
            this.label1.Text = "Filter by";
            //
            // comboBoxFilterBy
            //
            this.comboBoxFilterBy.BackColor = System.Drawing.Color.White;
            this.comboBoxFilterBy.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxFilterBy.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.comboBoxFilterBy.FormattingEnabled = true;
            this.comboBoxFilterBy.Items.AddRange(new object[] {
            "None",
            "Local App ID",
            "National No",
            "Full name",
            "Status"});
            this.comboBoxFilterBy.Location = new System.Drawing.Point(146, 18);
            this.comboBoxFilterBy.Name = "comboBoxFilterBy";
            this.comboBoxFilterBy.Size = new System.Drawing.Size(190, 36);
            this.comboBoxFilterBy.TextChanged += new System.EventHandler(this.comboBoxFilterBy_SelectedIndexChanged);
            //
            // textBoxFilterBy
            //
            this.textBoxFilterBy.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxFilterBy.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.textBoxFilterBy.Location = new System.Drawing.Point(348, 18);
            this.textBoxFilterBy.Name = "textBoxFilterBy";
            this.textBoxFilterBy.Size = new System.Drawing.Size(300, 36);
            this.textBoxFilterBy.Visible = false;
            this.textBoxFilterBy.TextChanged += new System.EventHandler(this.textBoxFilterBy_TextChanged);
            this.textBoxFilterBy.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxFilterBy_KeyPress);
            //
            // cbStatusFilter
            //
            this.cbStatusFilter.BackColor = System.Drawing.Color.White;
            this.cbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbStatusFilter.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cbStatusFilter.FormattingEnabled = true;
            this.cbStatusFilter.Items.AddRange(new object[] {
            "All",
            "New",
            "Cancelde",
            "Completed"});
            this.cbStatusFilter.Location = new System.Drawing.Point(348, 18);
            this.cbStatusFilter.Name = "cbStatusFilter";
            this.cbStatusFilter.Size = new System.Drawing.Size(170, 36);
            this.cbStatusFilter.Visible = false;
            this.cbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.cbStatusFilter_SelectedIndexChanged);
            //
            // button1
            //
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.IconColor = System.Drawing.Color.White;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.IconChar = FontAwesome.Sharp.IconChar.FileCirclePlus;
            this.button1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.button1.IconSize = 18;
            this.button1.Location = new System.Drawing.Point(1046, 14);
            this.button1.Name = "button1";
            this.button1.Radius = 12;
            this.button1.Size = new System.Drawing.Size(170, 44);
            this.button1.Text = "New Application";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // panel1
            //
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.panel1.BorderSize = 1;
            this.panel1.Controls.Add(this.dataGridView);
            this.panel1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.panel1.Location = new System.Drawing.Point(16, 180);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(12);
            this.panel1.Radius = 18;
            this.panel1.Size = new System.Drawing.Size(1232, 472);
            //
            // dataGridView
            //
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            galt.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dataGridView.AlternatingRowsDefaultCellStyle = galt;
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            gheader.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            gheader.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            gheader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            gheader.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            gheader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            gheader.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            gheader.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            gheader.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView.ColumnHeadersDefaultCellStyle = gheader;
            this.dataGridView.ColumnHeadersHeight = 46;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gcell.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            gcell.BackColor = System.Drawing.Color.White;
            gcell.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            gcell.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            gcell.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            gcell.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            gcell.SelectionForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            gcell.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView.DefaultCellStyle = gcell;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowTemplate.Height = 42;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Location = new System.Drawing.Point(12, 12);
            this.dataGridView.Size = new System.Drawing.Size(1208, 448);
            this.dataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_CellContentClick);
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label3.Location = new System.Drawing.Point(20, 676);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 20);
            this.label3.Text = "Records:";
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.label4.Location = new System.Drawing.Point(84, 676);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 20);
            this.label4.Text = "#";
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnClose.BorderSize = 1;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.btnClose.HoverColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnClose.IconColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.btnClose.PressColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClose.IconSize = 18;
            this.btnClose.Location = new System.Drawing.Point(1088, 664);
            this.btnClose.Name = "btnClose";
            this.btnClose.Radius = 12;
            this.btnClose.Size = new System.Drawing.Size(160, 46);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // cmsAplication
            //
            this.cmsAplication.BackColor = System.Drawing.Color.White;
            this.cmsAplication.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmsAplication.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripShowDetailse,
            this.toolStripSeparator1,
            this.ToolStripMenuEditAplication,
            this.toolStripMenuDeleteApplication,
            this.toolStripSeparator2,
            this.ToolStripCancelApplication,
            this.toolStripMenuSechduleTest,
            this.toolStripSeparator3,
            this.toolStripIssueDrivingLicense,
            this.toolStripSeparator4,
            this.toolStripShowLicense,
            this.toolStripSeparator5,
            this.toolStripShowPersonLicenseHistory});
            this.cmsAplication.Name = "cmsAplication";
            this.cmsAplication.Padding = new System.Windows.Forms.Padding(4);
            this.cmsAplication.Size = new System.Drawing.Size(300, 100);
            this.cmsAplication.Opening += new System.ComponentModel.CancelEventHandler(this.cmsAplication_Opening);
            //
            // toolStripShowDetailse
            //
            this.toolStripShowDetailse.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(37, 99, 235));
            this.toolStripShowDetailse.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripShowDetailse.Name = "toolStripShowDetailse";
            this.toolStripShowDetailse.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripShowDetailse.Size = new System.Drawing.Size(292, 34);
            this.toolStripShowDetailse.Text = "Show Application Details";
            this.toolStripShowDetailse.Click += new System.EventHandler(this.toolStripShowDetailse_Click);
            //
            // toolStripSeparator1
            //
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(292, 6);
            //
            // ToolStripMenuEditAplication
            //
            this.ToolStripMenuEditAplication.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(37, 99, 235));
            this.ToolStripMenuEditAplication.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ToolStripMenuEditAplication.Name = "ToolStripMenuEditAplication";
            this.ToolStripMenuEditAplication.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.ToolStripMenuEditAplication.Size = new System.Drawing.Size(292, 34);
            this.ToolStripMenuEditAplication.Text = "Edit Application";
            this.ToolStripMenuEditAplication.Click += new System.EventHandler(this.ToolStripMenuEditAplication_Click);
            //
            // toolStripMenuDeleteApplication
            //
            this.toolStripMenuDeleteApplication.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.toolStripMenuDeleteApplication.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(220, 38, 38));
            this.toolStripMenuDeleteApplication.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripMenuDeleteApplication.Name = "toolStripMenuDeleteApplication";
            this.toolStripMenuDeleteApplication.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripMenuDeleteApplication.Size = new System.Drawing.Size(292, 34);
            this.toolStripMenuDeleteApplication.Text = "Delete Application";
            this.toolStripMenuDeleteApplication.Click += new System.EventHandler(this.toolStripMenuDeleteApplication_Click);
            //
            // toolStripSeparator2
            //
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(292, 6);
            //
            // ToolStripCancelApplication
            //
            this.ToolStripCancelApplication.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(180, 83, 9));
            this.ToolStripCancelApplication.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ToolStripCancelApplication.Name = "ToolStripCancelApplication";
            this.ToolStripCancelApplication.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.ToolStripCancelApplication.Size = new System.Drawing.Size(292, 34);
            this.ToolStripCancelApplication.Text = "Cancel Application";
            this.ToolStripCancelApplication.Click += new System.EventHandler(this.ToolStripCancelApplication_Click);
            //
            // toolStripMenuSechduleTest
            //
            this.toolStripMenuSechduleTest.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSechduleVisionTest,
            this.toolStripSechduleWrittenTest,
            this.toolStripSechduleStreetTest});
            this.toolStripMenuSechduleTest.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(83, 74, 183));
            this.toolStripMenuSechduleTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripMenuSechduleTest.Name = "toolStripMenuSechduleTest";
            this.toolStripMenuSechduleTest.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripMenuSechduleTest.Size = new System.Drawing.Size(292, 34);
            this.toolStripMenuSechduleTest.Text = "Schedule Test";
            //
            // toolStripSechduleVisionTest
            //
            this.toolStripSechduleVisionTest.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(83, 74, 183));
            this.toolStripSechduleVisionTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripSechduleVisionTest.Name = "toolStripSechduleVisionTest";
            this.toolStripSechduleVisionTest.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripSechduleVisionTest.Size = new System.Drawing.Size(292, 34);
            this.toolStripSechduleVisionTest.Text = "Schedule Vision Test";
            this.toolStripSechduleVisionTest.Click += new System.EventHandler(this.toolStripSechduleVisionTest_Click);
            //
            // toolStripSechduleWrittenTest
            //
            this.toolStripSechduleWrittenTest.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(83, 74, 183));
            this.toolStripSechduleWrittenTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripSechduleWrittenTest.Name = "toolStripSechduleWrittenTest";
            this.toolStripSechduleWrittenTest.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripSechduleWrittenTest.Size = new System.Drawing.Size(292, 34);
            this.toolStripSechduleWrittenTest.Text = "Schedule Written Test";
            this.toolStripSechduleWrittenTest.Click += new System.EventHandler(this.toolStripSechduleWrittenTest_Click);
            //
            // toolStripSechduleStreetTest
            //
            this.toolStripSechduleStreetTest.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(83, 74, 183));
            this.toolStripSechduleStreetTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripSechduleStreetTest.Name = "toolStripSechduleStreetTest";
            this.toolStripSechduleStreetTest.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripSechduleStreetTest.Size = new System.Drawing.Size(292, 34);
            this.toolStripSechduleStreetTest.Text = "Schedule Street Test";
            this.toolStripSechduleStreetTest.Click += new System.EventHandler(this.toolStripSechduleStreetTest_Click);
            //
            // toolStripSeparator3
            //
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(292, 6);
            //
            // toolStripIssueDrivingLicense
            //
            this.toolStripIssueDrivingLicense.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(15, 110, 86));
            this.toolStripIssueDrivingLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripIssueDrivingLicense.Name = "toolStripIssueDrivingLicense";
            this.toolStripIssueDrivingLicense.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripIssueDrivingLicense.Size = new System.Drawing.Size(292, 34);
            this.toolStripIssueDrivingLicense.Text = "Issue Driving License (First Time)";
            this.toolStripIssueDrivingLicense.Click += new System.EventHandler(this.toolStripIssueDrivingLicense_Click);
            //
            // toolStripSeparator4
            //
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(292, 6);
            //
            // toolStripShowLicense
            //
            this.toolStripShowLicense.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(37, 99, 235));
            this.toolStripShowLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripShowLicense.Name = "toolStripShowLicense";
            this.toolStripShowLicense.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripShowLicense.Size = new System.Drawing.Size(292, 34);
            this.toolStripShowLicense.Text = "Show License";
            this.toolStripShowLicense.Click += new System.EventHandler(this.toolStripShowLicense_Click);
            //
            // toolStripSeparator5
            //
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(292, 6);
            //
            // toolStripShowPersonLicenseHistory
            //
            this.toolStripShowPersonLicenseHistory.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(37, 99, 235));
            this.toolStripShowPersonLicenseHistory.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripShowPersonLicenseHistory.Name = "toolStripShowPersonLicenseHistory";
            this.toolStripShowPersonLicenseHistory.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripShowPersonLicenseHistory.Size = new System.Drawing.Size(292, 34);
            this.toolStripShowPersonLicenseHistory.Text = "Show Person License History";
            this.toolStripShowPersonLicenseHistory.Click += new System.EventHandler(this.toolStripShowPersonLicenseHistory_Click);
            //
            // frmListLocalDrivingLicenseApplications
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1264, 724);
            this.ContextMenuStrip = this.cmsAplication;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.lblSubTitle);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.icnTitle);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "frmListLocalDrivingLicenseApplications";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Local Driving License Applications";
            this.Load += new System.EventHandler(this.frmListLocalDrivingLicenseApplications_Load);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.cmsAplication.ResumeLayout(false);
            this.cmsAplication.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icnFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DVLD_Project.RoundedIcon icnTitle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblSubTitle;
        private DVLD_Project.RoundedPanel pnlToolbar;
        private DVLD_Project.RoundedIcon icnFilter;
        private System.Windows.Forms.Label label1;
        private DVLD_Project.ModernComboBox comboBoxFilterBy;
        private DVLD_Project.ModernTextBox textBoxFilterBy;
        private DVLD_Project.ModernComboBox cbStatusFilter;
        private DVLD_Project.RoundedButton button1;
        private DVLD_Project.RoundedPanel panel1;
        private DVLD_Project.ModernGrid dataGridView;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private DVLD_Project.RoundedButton btnClose;
        private System.Windows.Forms.ContextMenuStrip cmsAplication;
        private System.Windows.Forms.ToolStripMenuItem toolStripShowDetailse;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuEditAplication;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuDeleteApplication;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem ToolStripCancelApplication;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuSechduleTest;
        private System.Windows.Forms.ToolStripMenuItem toolStripSechduleVisionTest;
        private System.Windows.Forms.ToolStripMenuItem toolStripSechduleWrittenTest;
        private System.Windows.Forms.ToolStripMenuItem toolStripSechduleStreetTest;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem toolStripIssueDrivingLicense;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem toolStripShowLicense;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem toolStripShowPersonLicenseHistory;
    }
}
