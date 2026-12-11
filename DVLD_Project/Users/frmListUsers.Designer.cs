namespace DVLD_Project.Users
{
    partial class frmListUsers
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.icnTitle = new DVLD_Project.RoundedIcon();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.pnlToolbar = new DVLD_Project.RoundedPanel();
            this.icnFilter = new DVLD_Project.RoundedIcon();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxFilterBy = new DVLD_Project.ModernComboBox();
            this.textBoxFilterBy = new DVLD_Project.ModernTextBox();
            this.cbIsActiveFilter = new DVLD_Project.ModernComboBox();
            this.button1 = new DVLD_Project.RoundedButton();
            this.panel1 = new DVLD_Project.RoundedPanel();
            this.dataGridView = new DVLD_Project.ModernGrid();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClose = new DVLD_Project.RoundedButton();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripShowDetailse = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolStripAddNewUser = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuEditUser = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuDeleteUser = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuChangePass = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnFilter)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            //
            // icnTitle
            //
            this.icnTitle.BackTint = System.Drawing.Color.FromArgb(219, 234, 254);
            this.icnTitle.Glyph = "";
            this.icnTitle.IconColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.icnTitle.Location = new System.Drawing.Point(24, 20);
            this.icnTitle.Name = "icnTitle";
            this.icnTitle.Radius = 14;
            this.icnTitle.Size = new System.Drawing.Size(58, 58);
            this.icnTitle.TabIndex = 30;
            this.icnTitle.TabStop = false;
            //
            // label2 (العنوان)
            //
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.label2.Location = new System.Drawing.Point(94, 14);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(180, 37);
            this.label2.TabIndex = 20;
            this.label2.Text = "Manage Users";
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
            this.lblSubTitle.TabIndex = 31;
            this.lblSubTitle.Text = "Browse, search and manage system users. Right-click a row for actions.";
            //
            // pnlToolbar (بطاقة البحث)
            //
            this.pnlToolbar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.pnlToolbar.BorderSize = 1;
            this.pnlToolbar.Controls.Add(this.icnFilter);
            this.pnlToolbar.Controls.Add(this.label1);
            this.pnlToolbar.Controls.Add(this.comboBoxFilterBy);
            this.pnlToolbar.Controls.Add(this.textBoxFilterBy);
            this.pnlToolbar.Controls.Add(this.cbIsActiveFilter);
            this.pnlToolbar.Controls.Add(this.button1);
            this.pnlToolbar.Location = new System.Drawing.Point(16, 94);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Radius = 18;
            this.pnlToolbar.Size = new System.Drawing.Size(1232, 72);
            this.pnlToolbar.TabIndex = 32;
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
            this.icnFilter.TabIndex = 5;
            this.icnFilter.TabStop = false;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.label1.Location = new System.Drawing.Point(70, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 20);
            this.label1.TabIndex = 16;
            this.label1.Text = "Filter by";
            //
            // comboBoxFilterBy
            //
            this.comboBoxFilterBy.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxFilterBy.FormattingEnabled = true;
            this.comboBoxFilterBy.Items.AddRange(new object[] {
            "None",
            "Person id",
            "User id",
            "User name",
            "Full name",
            "Is active"});
            this.comboBoxFilterBy.Location = new System.Drawing.Point(146, 18);
            this.comboBoxFilterBy.Name = "comboBoxFilterBy";
            this.comboBoxFilterBy.Size = new System.Drawing.Size(180, 36);
            this.comboBoxFilterBy.TabIndex = 17;
            this.comboBoxFilterBy.SelectedIndexChanged += new System.EventHandler(this.comboBoxFilterBy_SelectedIndexChanged);
            //
            // textBoxFilterBy
            //
            this.textBoxFilterBy.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxFilterBy.Location = new System.Drawing.Point(338, 18);
            this.textBoxFilterBy.Name = "textBoxFilterBy";
            this.textBoxFilterBy.Size = new System.Drawing.Size(300, 36);
            this.textBoxFilterBy.TabIndex = 18;
            this.textBoxFilterBy.Visible = false;
            this.textBoxFilterBy.TextChanged += new System.EventHandler(this.textBoxFilterBy_TextChanged);
            this.textBoxFilterBy.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxFilterBy_KeyPress);
            //
            // cbIsActiveFilter
            //
            this.cbIsActiveFilter.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbIsActiveFilter.FormattingEnabled = true;
            this.cbIsActiveFilter.Items.AddRange(new object[] {
            "All",
            "Yes",
            "No"});
            this.cbIsActiveFilter.Location = new System.Drawing.Point(338, 18);
            this.cbIsActiveFilter.Name = "cbIsActiveFilter";
            this.cbIsActiveFilter.Size = new System.Drawing.Size(150, 36);
            this.cbIsActiveFilter.TabIndex = 26;
            this.cbIsActiveFilter.Visible = false;
            this.cbIsActiveFilter.SelectedIndexChanged += new System.EventHandler(this.cbIsActiveFilter_SelectedIndexChanged);
            //
            // button1 (إضافة مستخدم)
            //
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.button1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            this.button1.IconColor = System.Drawing.Color.White;
            this.button1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.button1.IconSize = 16;
            this.button1.Location = new System.Drawing.Point(1046, 14);
            this.button1.Name = "button1";
            this.button1.Radius = 10;
            this.button1.Size = new System.Drawing.Size(170, 44);
            this.button1.TabIndex = 19;
            this.button1.Text = "Add User";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // panel1 (بطاقة الجدول)
            //
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.panel1.BorderSize = 1;
            this.panel1.Controls.Add(this.dataGridView);
            this.panel1.Location = new System.Drawing.Point(16, 180);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(12);
            this.panel1.Radius = 18;
            this.panel1.Size = new System.Drawing.Size(1232, 472);
            this.panel1.TabIndex = 22;
            //
            // dataGridView
            //
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AllowUserToResizeRows = false;
            altStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dataGridView.AlternatingRowsDefaultCellStyle = altStyle;
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            headerStyle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dataGridView.ColumnHeadersHeight = 46;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cellStyle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView.DefaultCellStyle = cellStyle;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.EnableHeadersVisualStyles = false;
            this.dataGridView.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dataGridView.Location = new System.Drawing.Point(12, 12);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.RowTemplate.Height = 42;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(1208, 448);
            this.dataGridView.TabIndex = 0;
            //
            // label3
            //
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label3.Location = new System.Drawing.Point(20, 676);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 20);
            this.label3.TabIndex = 24;
            this.label3.Text = "Records:";
            //
            // label4
            //
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.label4.Location = new System.Drawing.Point(84, 676);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 20);
            this.label4.TabIndex = 25;
            this.label4.Text = "#";
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnClose.BorderSize = 1;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.btnClose.HoverColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnClose.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.btnClose.IconColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClose.IconSize = 18;
            this.btnClose.Location = new System.Drawing.Point(1088, 664);
            this.btnClose.Name = "btnClose";
            this.btnClose.PressColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnClose.Radius = 12;
            this.btnClose.Size = new System.Drawing.Size(160, 46);
            this.btnClose.TabIndex = 23;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // contextMenuStrip1
            //
            this.contextMenuStrip1.BackColor = System.Drawing.Color.White;
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripShowDetailse,
            this.toolStripSeparator1,
            this.ToolStripAddNewUser,
            this.ToolStripMenuEditUser,
            this.toolStripMenuDeleteUser,
            this.toolStripMenuChangePass,
            this.toolStripSeparator2,
            this.toolStripMenuItem3,
            this.toolStripMenuItem4});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Padding = new System.Windows.Forms.Padding(4);
            this.contextMenuStrip1.Size = new System.Drawing.Size(200, 254);
            //
            // toolStripShowDetailse
            //
            this.toolStripShowDetailse.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(37, 99, 235));
            this.toolStripShowDetailse.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripShowDetailse.Name = "toolStripShowDetailse";
            this.toolStripShowDetailse.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripShowDetailse.Size = new System.Drawing.Size(192, 34);
            this.toolStripShowDetailse.Text = "Show Details";
            this.toolStripShowDetailse.Click += new System.EventHandler(this.toolStripShowDetailse_Click);
            //
            // toolStripSeparator1
            //
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(189, 6);
            //
            // ToolStripAddNewUser
            //
            this.ToolStripAddNewUser.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(15, 110, 86));
            this.ToolStripAddNewUser.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ToolStripAddNewUser.Name = "ToolStripAddNewUser";
            this.ToolStripAddNewUser.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.ToolStripAddNewUser.Size = new System.Drawing.Size(192, 34);
            this.ToolStripAddNewUser.Text = "Add New User";
            this.ToolStripAddNewUser.Click += new System.EventHandler(this.ToolStripAddNewUser_Click);
            //
            // ToolStripMenuEditUser
            //
            this.ToolStripMenuEditUser.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(37, 99, 235));
            this.ToolStripMenuEditUser.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ToolStripMenuEditUser.Name = "ToolStripMenuEditUser";
            this.ToolStripMenuEditUser.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.ToolStripMenuEditUser.Size = new System.Drawing.Size(192, 34);
            this.ToolStripMenuEditUser.Text = "Edit User";
            this.ToolStripMenuEditUser.Click += new System.EventHandler(this.ToolStripMenuEditUser_Click);
            //
            // toolStripMenuDeleteUser
            //
            this.toolStripMenuDeleteUser.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.toolStripMenuDeleteUser.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(220, 38, 38));
            this.toolStripMenuDeleteUser.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripMenuDeleteUser.Name = "toolStripMenuDeleteUser";
            this.toolStripMenuDeleteUser.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripMenuDeleteUser.Size = new System.Drawing.Size(192, 34);
            this.toolStripMenuDeleteUser.Text = "Delete User";
            this.toolStripMenuDeleteUser.Click += new System.EventHandler(this.toolStripMenuDeleteUser_Click);
            //
            // toolStripMenuChangePass
            //
            this.toolStripMenuChangePass.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(180, 83, 9));
            this.toolStripMenuChangePass.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripMenuChangePass.Name = "toolStripMenuChangePass";
            this.toolStripMenuChangePass.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripMenuChangePass.Size = new System.Drawing.Size(192, 34);
            this.toolStripMenuChangePass.Text = "Change Password";
            this.toolStripMenuChangePass.Click += new System.EventHandler(this.toolStripMenuChangePass_Click);
            //
            // toolStripSeparator2
            //
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(189, 6);
            //
            // toolStripMenuItem3
            //
            this.toolStripMenuItem3.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(83, 74, 183));
            this.toolStripMenuItem3.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripMenuItem3.Size = new System.Drawing.Size(192, 34);
            this.toolStripMenuItem3.Text = "Send Email";
            //
            // toolStripMenuItem4
            //
            this.toolStripMenuItem4.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(83, 74, 183));
            this.toolStripMenuItem4.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripMenuItem4.Size = new System.Drawing.Size(192, 34);
            this.toolStripMenuItem4.Text = "Phone Call";
            //
            // frmListUsers
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1264, 724);
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.lblSubTitle);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.icnTitle);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "frmListUsers";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Users";
            this.Load += new System.EventHandler(this.frmListUsers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnFilter)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private DVLD_Project.RoundedButton btnClose;
        private DVLD_Project.RoundedPanel panel1;
        private DVLD_Project.ModernGrid dataGridView;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblSubTitle;
        private DVLD_Project.RoundedIcon icnTitle;
        private DVLD_Project.RoundedIcon icnFilter;
        private DVLD_Project.RoundedPanel pnlToolbar;
        private DVLD_Project.RoundedButton button1;
        private DVLD_Project.ModernTextBox textBoxFilterBy;
        private DVLD_Project.ModernComboBox comboBoxFilterBy;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripShowDetailse;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripAddNewUser;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuEditUser;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuDeleteUser;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4;
        private DVLD_Project.ModernComboBox cbIsActiveFilter;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuChangePass;
    }
}
