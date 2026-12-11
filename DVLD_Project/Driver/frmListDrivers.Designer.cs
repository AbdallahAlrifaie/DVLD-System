namespace DVLD_Project.Driver
{
    partial class frmListDrivers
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
            this.panel1 = new DVLD_Project.RoundedPanel();
            this.dataGridView = new DVLD_Project.ModernGrid();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClose = new DVLD_Project.RoundedButton();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripShowDetailse = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripShowPersonLicenseHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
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
            this.icnTitle.Glyph = "";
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
            this.label2.Size = new System.Drawing.Size(200, 37);
            this.label2.TabIndex = 20;
            this.label2.Text = "Manage Drivers";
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
            this.lblSubTitle.Text = "Browse and search licensed drivers. Right-click a row for actions.";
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
            "Driver ID",
            "Person ID",
            "National No",
            "Full Name"});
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
            this.ToolStripShowPersonLicenseHistory,
            this.toolStripSeparator1,
            this.toolStripSeparator2});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Padding = new System.Windows.Forms.Padding(4);
            this.contextMenuStrip1.Size = new System.Drawing.Size(260, 92);
            //
            // toolStripShowDetailse
            //
            this.toolStripShowDetailse.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(37, 99, 235));
            this.toolStripShowDetailse.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripShowDetailse.Name = "toolStripShowDetailse";
            this.toolStripShowDetailse.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.toolStripShowDetailse.Size = new System.Drawing.Size(252, 34);
            this.toolStripShowDetailse.Text = "Show Person Info";
            this.toolStripShowDetailse.Click += new System.EventHandler(this.toolStripShowDetailse_Click);
            //
            // ToolStripShowPersonLicenseHistory
            //
            this.ToolStripShowPersonLicenseHistory.Image = DVLD_Project.FluentIcon.Get("", 20, System.Drawing.Color.FromArgb(83, 74, 183));
            this.ToolStripShowPersonLicenseHistory.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ToolStripShowPersonLicenseHistory.Name = "ToolStripShowPersonLicenseHistory";
            this.ToolStripShowPersonLicenseHistory.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.ToolStripShowPersonLicenseHistory.Size = new System.Drawing.Size(252, 34);
            this.ToolStripShowPersonLicenseHistory.Text = "Show Person License History";
            this.ToolStripShowPersonLicenseHistory.Click += new System.EventHandler(this.ToolStripShowPersonLicenseHistory_Click);
            //
            // toolStripSeparator1
            //
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(249, 6);
            this.toolStripSeparator1.Visible = false;
            //
            // toolStripSeparator2
            //
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(249, 6);
            this.toolStripSeparator2.Visible = false;
            //
            // frmListDrivers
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
            this.Name = "frmListDrivers";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage Drivers";
            this.Load += new System.EventHandler(this.frmListDrivers_Load);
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
        private DVLD_Project.ModernTextBox textBoxFilterBy;
        private DVLD_Project.ModernComboBox comboBoxFilterBy;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripShowDetailse;
        private System.Windows.Forms.ToolStripMenuItem ToolStripShowPersonLicenseHistory;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    }
}