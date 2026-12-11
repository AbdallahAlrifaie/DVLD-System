namespace DVLD_Project.TestAppointments
{
    partial class frmListTestAppointments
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
            this.pictureBox1 = new DVLD_Project.RoundedPictureBox();
            this.lblTitel = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.ctrlLocalDrivingLicenseApplicationInfo1 = new DVLD_Project.Applications.LocalDrivingLicenseApplication.Controls.ctrlLocalDrivingLicenseApplicationInfo();
            this.panel1 = new DVLD_Project.RoundedPanel();
            this.dataGridView = new DVLD_Project.ModernGrid();
            this.button1 = new DVLD_Project.RoundedButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClose = new DVLD_Project.RoundedButton();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolStripMenuEditAppointment = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripTakeTest = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            this.contextMenuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            //
            // pictureBox1
            //
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox1.Location = new System.Drawing.Point(24, 20);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Padding = new System.Windows.Forms.Padding(6);
            this.pictureBox1.Radius = 14;
            this.pictureBox1.Size = new System.Drawing.Size(58, 58);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabStop = false;
            //
            // lblTitel
            //
            this.lblTitel.AutoSize = true;
            this.lblTitel.BackColor = System.Drawing.Color.Transparent;
            this.lblTitel.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblTitel.Location = new System.Drawing.Point(94, 14);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(600, 37);
            this.lblTitel.Text = "Test Appointments";
            //
            // lblSubTitle
            //
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubTitle.Location = new System.Drawing.Point(97, 54);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(600, 20);
            this.lblSubTitle.Text = "Appointments for this application. Right-click a row to edit it or take the test.";
            //
            // ctrlLocalDrivingLicenseApplicationInfo1
            //
            this.ctrlLocalDrivingLicenseApplicationInfo1.Location = new System.Drawing.Point(13, 88);
            this.ctrlLocalDrivingLicenseApplicationInfo1.Name = "ctrlLocalDrivingLicenseApplicationInfo1";
            this.ctrlLocalDrivingLicenseApplicationInfo1.Size = new System.Drawing.Size(1226, 474);
            this.ctrlLocalDrivingLicenseApplicationInfo1.TabIndex = 0;
            //
            // panel1
            //
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.panel1.BorderSize = 1;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.dataGridView);
            this.panel1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.panel1.HeaderText = "Appointments";
            this.panel1.Location = new System.Drawing.Point(16, 572);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(12, 60, 12, 12);
            this.panel1.Radius = 18;
            this.panel1.Size = new System.Drawing.Size(1220, 236);
            //
            // button1
            //
            this.button1.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.IconColor = System.Drawing.Color.White;
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.IconChar = FontAwesome.Sharp.IconChar.CalendarPlus;
            this.button1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.button1.IconSize = 18;
            this.button1.Location = new System.Drawing.Point(990, 10);
            this.button1.Name = "button1";
            this.button1.Radius = 12;
            this.button1.Size = new System.Drawing.Size(214, 42);
            this.button1.Text = "New Appointment";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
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
            this.dataGridView.Location = new System.Drawing.Point(12, 60);
            this.dataGridView.Size = new System.Drawing.Size(1196, 164);
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label3.Location = new System.Drawing.Point(20, 836);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 20);
            this.label3.Text = "Records:";
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.label4.Location = new System.Drawing.Point(84, 836);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 20);
            this.label4.Text = "#";
            //
            // btnClose
            //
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
            this.btnClose.Location = new System.Drawing.Point(1076, 822);
            this.btnClose.Name = "btnClose";
            this.btnClose.Radius = 12;
            this.btnClose.Size = new System.Drawing.Size(160, 46);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // contextMenuStrip2
            //
            this.contextMenuStrip2.BackColor = System.Drawing.Color.White;
            this.contextMenuStrip2.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuEditAppointment,
            this.toolStripTakeTest});
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Padding = new System.Windows.Forms.Padding(4);
            this.contextMenuStrip2.Size = new System.Drawing.Size(220, 100);
            this.contextMenuStrip2.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip2_Opening);
            this.contextMenuStrip2.Opened += new System.EventHandler(this.contextMenuStrip2_Opened);
            this.contextMenuStrip2.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.contextMenuStrip2_ItemClicked);
            this.contextMenuStrip2.Click += new System.EventHandler(this.contextMenuStrip2_Click);
            //
            // ToolStripMenuEditAppointment
            //
            this.ToolStripMenuEditAppointment.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(24, 95, 165));
            this.ToolStripMenuEditAppointment.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ToolStripMenuEditAppointment.Name = "ToolStripMenuEditAppointment";
            this.ToolStripMenuEditAppointment.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.ToolStripMenuEditAppointment.Size = new System.Drawing.Size(212, 34);
            this.ToolStripMenuEditAppointment.Text = "Edit Appointment";
            this.ToolStripMenuEditAppointment.Click += new System.EventHandler(this.ToolStripMenuEditAppointment_Click);
            //
            // toolStripTakeTest
            //
            this.toolStripTakeTest.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(24, 95, 165));
            this.toolStripTakeTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripTakeTest.Name = "toolStripTakeTest";
            this.toolStripTakeTest.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripTakeTest.Size = new System.Drawing.Size(212, 34);
            this.toolStripTakeTest.Text = "Take Test";
            this.toolStripTakeTest.Click += new System.EventHandler(this.toolStripTakeTest_Click);
            //
            // frmListTestAppointments
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1252, 884);
            this.ContextMenuStrip = this.contextMenuStrip2;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ctrlLocalDrivingLicenseApplicationInfo1);
            this.Controls.Add(this.lblSubTitle);
            this.Controls.Add(this.lblTitel);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmListTestAppointments";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Test Appointments";
            this.Load += new System.EventHandler(this.frmListTestAppointments_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.contextMenuStrip2.ResumeLayout(false);
            this.contextMenuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DVLD_Project.RoundedPictureBox pictureBox1;
        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.Label lblSubTitle;
        private DVLD_Project.Applications.LocalDrivingLicenseApplication.Controls.ctrlLocalDrivingLicenseApplicationInfo ctrlLocalDrivingLicenseApplicationInfo1;
        private DVLD_Project.RoundedPanel panel1;
        private DVLD_Project.ModernGrid dataGridView;
        private DVLD_Project.RoundedButton button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private DVLD_Project.RoundedButton btnClose;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuEditAppointment;
        private System.Windows.Forms.ToolStripMenuItem toolStripTakeTest;
    }
}
