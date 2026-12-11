namespace DVLD_Project.Applications.LocalDrivingLicenseApplication
{
    partial class frmAddEditLocalDrivingLicenseApplication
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
            this.lblTitel = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.tabControl1 = new DVLD_Project.ModernTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.ctrlPersonCardWithFilter1 = new DVLD_Project.People.Controls.ctrlPersonCardWithFilter();
            this.btnNext = new DVLD_Project.RoundedButton();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel1 = new DVLD_Project.RoundedPanel();
            this.pictureBox7 = new DVLD_Project.RoundedIcon();
            this.label3 = new System.Windows.Forms.Label();
            this.lblD_L_ApplicationID = new DVLD_Project.RoundedLabel();
            this.pictureBox1 = new DVLD_Project.RoundedIcon();
            this.label10 = new System.Windows.Forms.Label();
            this.lblApplicationDate = new DVLD_Project.RoundedLabel();
            this.pictureBox2 = new DVLD_Project.RoundedIcon();
            this.label9 = new System.Windows.Forms.Label();
            this.cbLicenseClass = new DVLD_Project.ModernComboBox();
            this.pictureBox3 = new DVLD_Project.RoundedIcon();
            this.label8 = new System.Windows.Forms.Label();
            this.lblApplicationFees = new DVLD_Project.RoundedLabel();
            this.pictureBox4 = new DVLD_Project.RoundedIcon();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCreatedBy = new DVLD_Project.RoundedLabel();
            this.btnClose = new DVLD_Project.RoundedButton();
            this.btnSave = new DVLD_Project.RoundedButton();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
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
            // lblTitel
            //
            this.lblTitel.AutoSize = true;
            this.lblTitel.BackColor = System.Drawing.Color.Transparent;
            this.lblTitel.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblTitel.Location = new System.Drawing.Point(94, 14);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(300, 37);
            this.lblTitel.Text = "Local Driving License Application";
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
            this.lblSubTitle.Text = "Choose the applicant, then the license class to apply for";
            //
            // tabControl1
            //
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(10, 92);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1176, 752);
            this.tabControl1.TabIndex = 0;
            //
            // tabPage1
            //
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.tabPage1.Controls.Add(this.btnNext);
            this.tabPage1.Controls.Add(this.ctrlPersonCardWithFilter1);
            this.tabPage1.Location = new System.Drawing.Point(0, 60);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(1176, 692);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Personal Info";
            //
            // ctrlPersonCardWithFilter1
            //
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(0, 0);
            this.ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            this.ctrlPersonCardWithFilter1.Size = new System.Drawing.Size(1176, 629);
            this.ctrlPersonCardWithFilter1.TabIndex = 0;
            //
            // btnNext
            //
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.IconColor = System.Drawing.Color.White;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            this.btnNext.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnNext.IconSize = 18;
            this.btnNext.Location = new System.Drawing.Point(1008, 640);
            this.btnNext.Name = "btnNext";
            this.btnNext.Radius = 12;
            this.btnNext.Size = new System.Drawing.Size(160, 46);
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            this.btnNext.IconAfterText = true;
            //
            // tabPage2
            //
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Location = new System.Drawing.Point(0, 60);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(1176, 692);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Application Info";
            //
            // panel1
            //
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.panel1.BorderSize = 1;
            this.panel1.Controls.Add(this.pictureBox7);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblD_L_ApplicationID);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.lblApplicationDate);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.cbLicenseClass);
            this.panel1.Controls.Add(this.pictureBox3);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.lblApplicationFees);
            this.panel1.Controls.Add(this.pictureBox4);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblCreatedBy);
            this.panel1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.panel1.HeaderText = "Application Information";
            this.panel1.Location = new System.Drawing.Point(308, 0);
            this.panel1.Name = "panel1";
            this.panel1.Radius = 21;
            this.panel1.Size = new System.Drawing.Size(560, 490);
            //
            // pictureBox7
            //
            this.pictureBox7.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox7.Glyph = "";
            this.pictureBox7.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox7.Location = new System.Drawing.Point(28, 72);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Radius = 12;
            this.pictureBox7.Size = new System.Drawing.Size(46, 46);
            this.pictureBox7.TabStop = false;
            //
            // label3
            //
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label3.Location = new System.Drawing.Point(88, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(400, 22);
            this.label3.Text = "D.L. APPLICATION ID";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblD_L_ApplicationID
            //
            this.lblD_L_ApplicationID.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblD_L_ApplicationID.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblD_L_ApplicationID.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblD_L_ApplicationID.Location = new System.Drawing.Point(86, 86);
            this.lblD_L_ApplicationID.Name = "lblD_L_ApplicationID";
            this.lblD_L_ApplicationID.Padding = new System.Windows.Forms.Padding(12, 1, 7, 1);
            this.lblD_L_ApplicationID.Radius = 9;
            this.lblD_L_ApplicationID.Size = new System.Drawing.Size(440, 36);
            this.lblD_L_ApplicationID.Text = "???";
            //
            // pictureBox1
            //
            this.pictureBox1.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox1.Glyph = "";
            this.pictureBox1.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox1.Location = new System.Drawing.Point(28, 156);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Radius = 12;
            this.pictureBox1.Size = new System.Drawing.Size(46, 46);
            this.pictureBox1.TabStop = false;
            //
            // label10
            //
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label10.Location = new System.Drawing.Point(88, 146);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(400, 22);
            this.label10.Text = "APPLICATION DATE";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblApplicationDate
            //
            this.lblApplicationDate.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblApplicationDate.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationDate.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblApplicationDate.Location = new System.Drawing.Point(86, 170);
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Padding = new System.Windows.Forms.Padding(12, 1, 7, 1);
            this.lblApplicationDate.Radius = 9;
            this.lblApplicationDate.Size = new System.Drawing.Size(440, 36);
            this.lblApplicationDate.Text = "???";
            //
            // pictureBox2
            //
            this.pictureBox2.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox2.Glyph = "";
            this.pictureBox2.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox2.Location = new System.Drawing.Point(28, 240);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Radius = 12;
            this.pictureBox2.Size = new System.Drawing.Size(46, 46);
            this.pictureBox2.TabStop = false;
            //
            // label9
            //
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label9.Location = new System.Drawing.Point(88, 230);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(400, 22);
            this.label9.Text = "LICENSE CLASS";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cbLicenseClass
            //
            this.cbLicenseClass.BackColor = System.Drawing.Color.White;
            this.cbLicenseClass.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbLicenseClass.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cbLicenseClass.FormattingEnabled = true;
            this.cbLicenseClass.Location = new System.Drawing.Point(88, 254);
            this.cbLicenseClass.Name = "cbLicenseClass";
            this.cbLicenseClass.Size = new System.Drawing.Size(438, 36);
            this.cbLicenseClass.SelectedIndexChanged += new System.EventHandler(this.cbLicenseClass_SelectedIndexChanged);
            //
            // pictureBox3
            //
            this.pictureBox3.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox3.Glyph = "";
            this.pictureBox3.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox3.Location = new System.Drawing.Point(28, 324);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Radius = 12;
            this.pictureBox3.Size = new System.Drawing.Size(46, 46);
            this.pictureBox3.TabStop = false;
            //
            // label8
            //
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label8.Location = new System.Drawing.Point(88, 314);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(400, 22);
            this.label8.Text = "APPLICATION FEES";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblApplicationFees
            //
            this.lblApplicationFees.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblApplicationFees.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationFees.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblApplicationFees.Location = new System.Drawing.Point(86, 338);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Padding = new System.Windows.Forms.Padding(12, 1, 7, 1);
            this.lblApplicationFees.Radius = 9;
            this.lblApplicationFees.Size = new System.Drawing.Size(440, 36);
            this.lblApplicationFees.Text = "???";
            //
            // pictureBox4
            //
            this.pictureBox4.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox4.Glyph = "";
            this.pictureBox4.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox4.Location = new System.Drawing.Point(28, 408);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Radius = 12;
            this.pictureBox4.Size = new System.Drawing.Size(46, 46);
            this.pictureBox4.TabStop = false;
            //
            // label1
            //
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label1.Location = new System.Drawing.Point(88, 398);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(400, 22);
            this.label1.Text = "CREATED BY";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCreatedBy
            //
            this.lblCreatedBy.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblCreatedBy.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatedBy.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblCreatedBy.Location = new System.Drawing.Point(86, 422);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Padding = new System.Windows.Forms.Padding(12, 1, 7, 1);
            this.lblCreatedBy.Radius = 9;
            this.lblCreatedBy.Size = new System.Drawing.Size(440, 36);
            this.lblCreatedBy.Text = "???";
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
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClose.IconSize = 18;
            this.btnClose.Location = new System.Drawing.Point(846, 856);
            this.btnClose.Name = "btnClose";
            this.btnClose.Radius = 12;
            this.btnClose.Size = new System.Drawing.Size(160, 50);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 18;
            this.btnSave.Location = new System.Drawing.Point(1018, 856);
            this.btnSave.Name = "btnSave";
            this.btnSave.Radius = 12;
            this.btnSave.Size = new System.Drawing.Size(160, 50);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnSave.Enabled = false;
            //
            // frmAddEditLocalDrivingLicenseApplication
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1196, 918);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.lblSubTitle);
            this.Controls.Add(this.lblTitel);
            this.Controls.Add(this.icnTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddEditLocalDrivingLicenseApplication";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Local Driving License Application";
            this.Load += new System.EventHandler(this.frmAddEditLocalDrivingLicenseApplication_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabControl1.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DVLD_Project.RoundedIcon icnTitle;
        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.Label lblSubTitle;
        private DVLD_Project.ModernTabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private DVLD_Project.People.Controls.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
        private DVLD_Project.RoundedButton btnNext;
        private System.Windows.Forms.TabPage tabPage2;
        private DVLD_Project.RoundedPanel panel1;
        private DVLD_Project.RoundedIcon pictureBox7;
        private System.Windows.Forms.Label label3;
        private DVLD_Project.RoundedLabel lblD_L_ApplicationID;
        private DVLD_Project.RoundedIcon pictureBox1;
        private System.Windows.Forms.Label label10;
        private DVLD_Project.RoundedLabel lblApplicationDate;
        private DVLD_Project.RoundedIcon pictureBox2;
        private System.Windows.Forms.Label label9;
        private DVLD_Project.ModernComboBox cbLicenseClass;
        private DVLD_Project.RoundedIcon pictureBox3;
        private System.Windows.Forms.Label label8;
        private DVLD_Project.RoundedLabel lblApplicationFees;
        private DVLD_Project.RoundedIcon pictureBox4;
        private System.Windows.Forms.Label label1;
        private DVLD_Project.RoundedLabel lblCreatedBy;
        private DVLD_Project.RoundedButton btnClose;
        private DVLD_Project.RoundedButton btnSave;
    }
}
