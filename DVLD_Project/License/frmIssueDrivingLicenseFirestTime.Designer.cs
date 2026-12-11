namespace DVLD_Project.License
{
    partial class frmIssueDrivingLicenseFirestTime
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
            this.icnTitle = new DVLD_Project.RoundedIcon();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.ctrlLocalDrivingLicenseApplicationInfo1 = new DVLD_Project.Applications.LocalDrivingLicenseApplication.Controls.ctrlLocalDrivingLicenseApplicationInfo();
            this.pnlNotes = new DVLD_Project.RoundedPanel();
            this.pictureBox9 = new DVLD_Project.RoundedIcon();
            this.label5 = new System.Windows.Forms.Label();
            this.txtNote = new DVLD_Project.ModernTextBox();
            this.btnIssue = new DVLD_Project.RoundedButton();
            this.btnClose = new DVLD_Project.RoundedButton();
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).BeginInit();
            this.pnlNotes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            this.SuspendLayout();
            //
            // icnTitle
            //
            this.icnTitle.BackTint = System.Drawing.Color.FromArgb(219, 234, 254);
            this.icnTitle.Glyph = "";
            this.icnTitle.IconColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.icnTitle.Location = new System.Drawing.Point(24, 20);
            this.icnTitle.Name = "icnTitle";
            this.icnTitle.Radius = 14;
            this.icnTitle.Size = new System.Drawing.Size(58, 58);
            this.icnTitle.TabIndex = 40;
            this.icnTitle.TabStop = false;
            //
            // lblTitle (العنوان)
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblTitle.Location = new System.Drawing.Point(94, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 37);
            this.lblTitle.TabIndex = 41;
            this.lblTitle.Text = "Issue Driving License";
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
            this.lblSubTitle.TabIndex = 42;
            this.lblSubTitle.Text = "First-time license for a completed local driving license application";
            //
            // ctrlLocalDrivingLicenseApplicationInfo1
            //
            this.ctrlLocalDrivingLicenseApplicationInfo1.BackColor = System.Drawing.Color.White;
            this.ctrlLocalDrivingLicenseApplicationInfo1.Location = new System.Drawing.Point(11, 91);
            this.ctrlLocalDrivingLicenseApplicationInfo1.Name = "ctrlLocalDrivingLicenseApplicationInfo1";
            this.ctrlLocalDrivingLicenseApplicationInfo1.Size = new System.Drawing.Size(1226, 492);
            this.ctrlLocalDrivingLicenseApplicationInfo1.TabIndex = 1;
            //
            // pnlNotes (بطاقة الملاحظات)
            //
            this.pnlNotes.BackColor = System.Drawing.Color.White;
            this.pnlNotes.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.pnlNotes.BorderSize = 1;
            this.pnlNotes.Controls.Add(this.pictureBox9);
            this.pnlNotes.Controls.Add(this.label5);
            this.pnlNotes.Controls.Add(this.txtNote);
            this.pnlNotes.Location = new System.Drawing.Point(11, 595);
            this.pnlNotes.Name = "pnlNotes";
            this.pnlNotes.Radius = 18;
            this.pnlNotes.Size = new System.Drawing.Size(1226, 150);
            this.pnlNotes.TabIndex = 2;
            //
            // pictureBox9
            //
            this.pictureBox9.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox9.Glyph = "";
            this.pictureBox9.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox9.Location = new System.Drawing.Point(22, 20);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Radius = 12;
            this.pictureBox9.Size = new System.Drawing.Size(46, 46);
            this.pictureBox9.TabIndex = 124;
            this.pictureBox9.TabStop = false;
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.label5.Location = new System.Drawing.Point(80, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 20);
            this.label5.TabIndex = 123;
            this.label5.Text = "Notes";
            //
            // txtNote
            //
            this.txtNote.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNote.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtNote.Location = new System.Drawing.Point(80, 46);
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNote.Size = new System.Drawing.Size(1124, 86);
            this.txtNote.TabIndex = 125;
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
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClose.IconSize = 18;
            this.btnClose.Location = new System.Drawing.Point(889, 761);
            this.btnClose.Name = "btnClose";
            this.btnClose.Radius = 12;
            this.btnClose.Size = new System.Drawing.Size(160, 50);
            this.btnClose.TabIndex = 126;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // btnIssue
            //
            this.btnIssue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIssue.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnIssue.ForeColor = System.Drawing.Color.White;
            this.btnIssue.IconColor = System.Drawing.Color.White;
            this.btnIssue.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssue.IconChar = FontAwesome.Sharp.IconChar.IdCard;
            this.btnIssue.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnIssue.IconSize = 18;
            this.btnIssue.Location = new System.Drawing.Point(1061, 761);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Radius = 12;
            this.btnIssue.Size = new System.Drawing.Size(176, 50);
            this.btnIssue.TabIndex = 127;
            this.btnIssue.Text = "Issue License";
            this.btnIssue.UseVisualStyleBackColor = false;
            this.btnIssue.Click += new System.EventHandler(this.btnSave_Click);
            //
            // frmIssueDrivingLicenseFirestTime
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1249, 826);
            this.Controls.Add(this.btnIssue);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlNotes);
            this.Controls.Add(this.ctrlLocalDrivingLicenseApplicationInfo1);
            this.Controls.Add(this.lblSubTitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.icnTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmIssueDrivingLicenseFirestTime";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Issue Driving License";
            this.Load += new System.EventHandler(this.frmIssueDrivingLicenseFirestTime_Load);
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).EndInit();
            this.pnlNotes.ResumeLayout(false);
            this.pnlNotes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Applications.LocalDrivingLicenseApplication.Controls.ctrlLocalDrivingLicenseApplicationInfo ctrlLocalDrivingLicenseApplicationInfo1;
        private DVLD_Project.RoundedIcon icnTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private DVLD_Project.RoundedPanel pnlNotes;
        private DVLD_Project.ModernTextBox txtNote;
        private System.Windows.Forms.Label label5;
        private DVLD_Project.RoundedIcon pictureBox9;
        private DVLD_Project.RoundedButton btnIssue;
        private DVLD_Project.RoundedButton btnClose;
    }
}