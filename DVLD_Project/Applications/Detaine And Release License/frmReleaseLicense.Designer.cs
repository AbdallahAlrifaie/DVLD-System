namespace DVLD_Project.Applications.DetaineAndReleaseLicense
{
    partial class frmReleaseLicense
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
            this.ctrlLicenseInfoWithFilter1 = new DVLD_Project.License.Controls.ctrlLicenseInfoWithFilter();
            this.panel1 = new DVLD_Project.RoundedPanel();
            this.pictureBox7 = new DVLD_Project.RoundedIcon();
            this.label3 = new System.Windows.Forms.Label();
            this.lblDetaineID = new DVLD_Project.RoundedLabel();
            this.pictureBox4 = new DVLD_Project.RoundedIcon();
            this.label10 = new System.Windows.Forms.Label();
            this.lblDetaineDate = new DVLD_Project.RoundedLabel();
            this.pictureBox3 = new DVLD_Project.RoundedIcon();
            this.label2 = new System.Windows.Forms.Label();
            this.lblLicenseID = new DVLD_Project.RoundedLabel();
            this.pictureBox6 = new DVLD_Project.RoundedIcon();
            this.label5 = new System.Windows.Forms.Label();
            this.lblCreatedBy = new DVLD_Project.RoundedLabel();
            this.pictureBox5 = new DVLD_Project.RoundedIcon();
            this.label1 = new System.Windows.Forms.Label();
            this.lblApplicationID = new DVLD_Project.RoundedLabel();
            this.pictureBox8 = new DVLD_Project.RoundedIcon();
            this.label8 = new System.Windows.Forms.Label();
            this.lblFineFees = new DVLD_Project.RoundedLabel();
            this.pictureBox1 = new DVLD_Project.RoundedIcon();
            this.label4 = new System.Windows.Forms.Label();
            this.lblApplicationFees = new DVLD_Project.RoundedLabel();
            this.pictureBox2 = new DVLD_Project.RoundedIcon();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTotalFees = new DVLD_Project.RoundedLabel();
            this.icnHistory = new DVLD_Project.RoundedIcon();
            this.lblShowlicenseHitory = new System.Windows.Forms.LinkLabel();
            this.icnNewLicense = new DVLD_Project.RoundedIcon();
            this.lblShowNewLicense = new System.Windows.Forms.LinkLabel();
            this.btnClose = new DVLD_Project.RoundedButton();
            this.btnRelease = new DVLD_Project.RoundedButton();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icnHistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.icnNewLicense)).BeginInit();
            this.SuspendLayout();
            //
            // icnTitle
            //
            this.icnTitle.BackTint = System.Drawing.Color.FromArgb(219, 234, 254);
            this.icnTitle.Glyph = "";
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
            this.lblTitel.Text = "Release Detained License";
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
            this.lblSubTitle.Text = "Find the detained license, review the fees and release it";
            //
            // ctrlLicenseInfoWithFilter1
            //
            this.ctrlLicenseInfoWithFilter1.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ctrlLicenseInfoWithFilter1.FilterEnabled = true;
            this.ctrlLicenseInfoWithFilter1.Location = new System.Drawing.Point(6, 88);
            this.ctrlLicenseInfoWithFilter1.Name = "ctrlLicenseInfoWithFilter1";
            this.ctrlLicenseInfoWithFilter1.Size = new System.Drawing.Size(1134, 644);
            this.ctrlLicenseInfoWithFilter1.TabIndex = 0;
            this.ctrlLicenseInfoWithFilter1.OnLicenseSelected += new System.Action<int>(this.ctrlLicenseInfoWithFilter1_OnLicenseSelected);
            //
            // panel1
            //
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.panel1.BorderSize = 1;
            this.panel1.Controls.Add(this.pictureBox7);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblDetaineID);
            this.panel1.Controls.Add(this.pictureBox4);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.lblDetaineDate);
            this.panel1.Controls.Add(this.pictureBox3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblLicenseID);
            this.panel1.Controls.Add(this.pictureBox6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.lblCreatedBy);
            this.panel1.Controls.Add(this.pictureBox5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblApplicationID);
            this.panel1.Controls.Add(this.pictureBox8);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.lblFineFees);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.lblApplicationFees);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.lblTotalFees);
            this.panel1.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.panel1.HeaderText = "Release Info";
            this.panel1.Location = new System.Drawing.Point(1147, 91);
            this.panel1.Name = "panel1";
            this.panel1.Radius = 18;
            this.panel1.Size = new System.Drawing.Size(520, 618);
            //
            // pictureBox7
            //
            this.pictureBox7.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox7.Glyph = "";
            this.pictureBox7.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox7.Location = new System.Drawing.Point(24, 64);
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
            this.label3.Location = new System.Drawing.Point(84, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(175, 22);
            this.label3.Text = "DETAIN ID";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblDetaineID
            //
            this.lblDetaineID.BackColor = System.Drawing.Color.White;
            this.lblDetaineID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetaineID.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblDetaineID.Location = new System.Drawing.Point(82, 84);
            this.lblDetaineID.Name = "lblDetaineID";
            this.lblDetaineID.Radius = 9;
            this.lblDetaineID.Size = new System.Drawing.Size(180, 30);
            this.lblDetaineID.Text = "????";
            //
            // pictureBox4
            //
            this.pictureBox4.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox4.Glyph = "";
            this.pictureBox4.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox4.Location = new System.Drawing.Point(272, 64);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Radius = 12;
            this.pictureBox4.Size = new System.Drawing.Size(46, 46);
            this.pictureBox4.TabStop = false;
            //
            // label10
            //
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label10.Location = new System.Drawing.Point(332, 62);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(175, 22);
            this.label10.Text = "DETAIN DATE";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblDetaineDate
            //
            this.lblDetaineDate.BackColor = System.Drawing.Color.White;
            this.lblDetaineDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetaineDate.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblDetaineDate.Location = new System.Drawing.Point(330, 84);
            this.lblDetaineDate.Name = "lblDetaineDate";
            this.lblDetaineDate.Radius = 9;
            this.lblDetaineDate.Size = new System.Drawing.Size(180, 30);
            this.lblDetaineDate.Text = "????";
            //
            // pictureBox3
            //
            this.pictureBox3.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox3.Glyph = "";
            this.pictureBox3.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox3.Location = new System.Drawing.Point(24, 138);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Radius = 12;
            this.pictureBox3.Size = new System.Drawing.Size(46, 46);
            this.pictureBox3.TabStop = false;
            //
            // label2
            //
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label2.Location = new System.Drawing.Point(84, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(175, 22);
            this.label2.Text = "LICENSE ID";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLicenseID
            //
            this.lblLicenseID.BackColor = System.Drawing.Color.White;
            this.lblLicenseID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLicenseID.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblLicenseID.Location = new System.Drawing.Point(82, 158);
            this.lblLicenseID.Name = "lblLicenseID";
            this.lblLicenseID.Radius = 9;
            this.lblLicenseID.Size = new System.Drawing.Size(180, 30);
            this.lblLicenseID.Text = "????";
            //
            // pictureBox6
            //
            this.pictureBox6.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox6.Glyph = "";
            this.pictureBox6.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox6.Location = new System.Drawing.Point(272, 138);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Radius = 12;
            this.pictureBox6.Size = new System.Drawing.Size(46, 46);
            this.pictureBox6.TabStop = false;
            //
            // label5
            //
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label5.Location = new System.Drawing.Point(332, 136);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(175, 22);
            this.label5.Text = "CREATED BY";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCreatedBy
            //
            this.lblCreatedBy.BackColor = System.Drawing.Color.White;
            this.lblCreatedBy.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatedBy.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblCreatedBy.Location = new System.Drawing.Point(330, 158);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Radius = 9;
            this.lblCreatedBy.Size = new System.Drawing.Size(180, 30);
            this.lblCreatedBy.Text = "????";
            //
            // pictureBox5
            //
            this.pictureBox5.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox5.Glyph = "";
            this.pictureBox5.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox5.Location = new System.Drawing.Point(24, 212);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Radius = 12;
            this.pictureBox5.Size = new System.Drawing.Size(46, 46);
            this.pictureBox5.TabStop = false;
            //
            // label1
            //
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label1.Location = new System.Drawing.Point(84, 210);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 22);
            this.label1.Text = "APPLICATION ID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblApplicationID
            //
            this.lblApplicationID.BackColor = System.Drawing.Color.White;
            this.lblApplicationID.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationID.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblApplicationID.Location = new System.Drawing.Point(82, 232);
            this.lblApplicationID.Name = "lblApplicationID";
            this.lblApplicationID.Radius = 9;
            this.lblApplicationID.Size = new System.Drawing.Size(180, 30);
            this.lblApplicationID.Text = "????";
            //
            // pictureBox8
            //
            this.pictureBox8.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox8.Glyph = "";
            this.pictureBox8.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox8.Location = new System.Drawing.Point(272, 212);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Radius = 12;
            this.pictureBox8.Size = new System.Drawing.Size(46, 46);
            this.pictureBox8.TabStop = false;
            //
            // label8
            //
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label8.Location = new System.Drawing.Point(332, 210);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(175, 22);
            this.label8.Text = "FINE FEES";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblFineFees
            //
            this.lblFineFees.BackColor = System.Drawing.Color.White;
            this.lblFineFees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFineFees.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblFineFees.Location = new System.Drawing.Point(330, 232);
            this.lblFineFees.Name = "lblFineFees";
            this.lblFineFees.Radius = 9;
            this.lblFineFees.Size = new System.Drawing.Size(180, 30);
            this.lblFineFees.Text = "????";
            //
            // pictureBox1
            //
            this.pictureBox1.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox1.Glyph = "";
            this.pictureBox1.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox1.Location = new System.Drawing.Point(24, 286);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Radius = 12;
            this.pictureBox1.Size = new System.Drawing.Size(46, 46);
            this.pictureBox1.TabStop = false;
            //
            // label4
            //
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label4.Location = new System.Drawing.Point(84, 284);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(175, 22);
            this.label4.Text = "APPLICATION FEES";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblApplicationFees
            //
            this.lblApplicationFees.BackColor = System.Drawing.Color.White;
            this.lblApplicationFees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApplicationFees.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblApplicationFees.Location = new System.Drawing.Point(82, 306);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Radius = 9;
            this.lblApplicationFees.Size = new System.Drawing.Size(180, 30);
            this.lblApplicationFees.Text = "????";
            //
            // pictureBox2
            //
            this.pictureBox2.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox2.Glyph = "";
            this.pictureBox2.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox2.Location = new System.Drawing.Point(272, 286);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Radius = 12;
            this.pictureBox2.Size = new System.Drawing.Size(46, 46);
            this.pictureBox2.TabStop = false;
            //
            // label6
            //
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label6.Location = new System.Drawing.Point(332, 284);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(175, 22);
            this.label6.Text = "TOTAL FEES";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTotalFees
            //
            this.lblTotalFees.BackColor = System.Drawing.Color.White;
            this.lblTotalFees.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalFees.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblTotalFees.Location = new System.Drawing.Point(330, 306);
            this.lblTotalFees.Name = "lblTotalFees";
            this.lblTotalFees.Radius = 9;
            this.lblTotalFees.Size = new System.Drawing.Size(180, 30);
            this.lblTotalFees.Text = "????";
            //
            // icnHistory
            //
            this.icnHistory.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.icnHistory.Glyph = "";
            this.icnHistory.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.icnHistory.Location = new System.Drawing.Point(16, 735);
            this.icnHistory.Name = "icnHistory";
            this.icnHistory.Radius = 9;
            this.icnHistory.Size = new System.Drawing.Size(34, 34);
            this.icnHistory.TabStop = false;
            //
            // lblShowlicenseHitory
            //
            this.lblShowlicenseHitory.ActiveLinkColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.lblShowlicenseHitory.BackColor = System.Drawing.Color.Transparent;
            this.lblShowlicenseHitory.DisabledLinkColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblShowlicenseHitory.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShowlicenseHitory.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblShowlicenseHitory.LinkColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblShowlicenseHitory.Location = new System.Drawing.Point(58, 737);
            this.lblShowlicenseHitory.Name = "lblShowlicenseHitory";
            this.lblShowlicenseHitory.Size = new System.Drawing.Size(190, 30);
            this.lblShowlicenseHitory.TabStop = true;
            this.lblShowlicenseHitory.Text = "Show License History";
            this.lblShowlicenseHitory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblShowlicenseHitory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkShowLicenseHistory_LinkClicked);
            //
            // icnNewLicense
            //
            this.icnNewLicense.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.icnNewLicense.Glyph = "";
            this.icnNewLicense.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.icnNewLicense.Location = new System.Drawing.Point(272, 735);
            this.icnNewLicense.Name = "icnNewLicense";
            this.icnNewLicense.Radius = 9;
            this.icnNewLicense.Size = new System.Drawing.Size(34, 34);
            this.icnNewLicense.TabStop = false;
            //
            // lblShowNewLicense
            //
            this.lblShowNewLicense.ActiveLinkColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.lblShowNewLicense.BackColor = System.Drawing.Color.Transparent;
            this.lblShowNewLicense.DisabledLinkColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblShowNewLicense.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShowNewLicense.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lblShowNewLicense.LinkColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblShowNewLicense.Location = new System.Drawing.Point(314, 737);
            this.lblShowNewLicense.Name = "lblShowNewLicense";
            this.lblShowNewLicense.Size = new System.Drawing.Size(170, 30);
            this.lblShowNewLicense.TabStop = true;
            this.lblShowNewLicense.Text = "Show License Info";
            this.lblShowNewLicense.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblShowNewLicense.Enabled = false;
            this.lblShowNewLicense.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkShowLicenseInfo_LinkClicked);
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
            this.btnClose.Location = new System.Drawing.Point(1295, 725);
            this.btnClose.Name = "btnClose";
            this.btnClose.Radius = 12;
            this.btnClose.Size = new System.Drawing.Size(180, 50);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // btnRelease
            //
            this.btnRelease.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnRelease.ForeColor = System.Drawing.Color.White;
            this.btnRelease.IconColor = System.Drawing.Color.White;
            this.btnRelease.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRelease.IconChar = FontAwesome.Sharp.IconChar.LockOpen;
            this.btnRelease.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRelease.IconSize = 18;
            this.btnRelease.Location = new System.Drawing.Point(1487, 725);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Radius = 12;
            this.btnRelease.Size = new System.Drawing.Size(180, 50);
            this.btnRelease.Text = "Release";
            this.btnRelease.UseVisualStyleBackColor = false;
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
            //
            // frmReleaseLicense
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1683, 791);
            this.Controls.Add(this.btnRelease);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblShowlicenseHitory);
            this.Controls.Add(this.icnHistory);
            this.Controls.Add(this.lblShowNewLicense);
            this.Controls.Add(this.icnNewLicense);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ctrlLicenseInfoWithFilter1);
            this.Controls.Add(this.lblSubTitle);
            this.Controls.Add(this.lblTitel);
            this.Controls.Add(this.icnTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReleaseLicense";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Release License";
            this.Load += new System.EventHandler(this.frmReleaseDetainedLicense_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icnHistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.icnNewLicense)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DVLD_Project.RoundedIcon icnTitle;
        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.Label lblSubTitle;
        private DVLD_Project.License.Controls.ctrlLicenseInfoWithFilter ctrlLicenseInfoWithFilter1;
        private DVLD_Project.RoundedPanel panel1;
        private DVLD_Project.RoundedIcon pictureBox7;
        private System.Windows.Forms.Label label3;
        private DVLD_Project.RoundedLabel lblDetaineID;
        private DVLD_Project.RoundedIcon pictureBox4;
        private System.Windows.Forms.Label label10;
        private DVLD_Project.RoundedLabel lblDetaineDate;
        private DVLD_Project.RoundedIcon pictureBox3;
        private System.Windows.Forms.Label label2;
        private DVLD_Project.RoundedLabel lblLicenseID;
        private DVLD_Project.RoundedIcon pictureBox6;
        private System.Windows.Forms.Label label5;
        private DVLD_Project.RoundedLabel lblCreatedBy;
        private DVLD_Project.RoundedIcon pictureBox5;
        private System.Windows.Forms.Label label1;
        private DVLD_Project.RoundedLabel lblApplicationID;
        private DVLD_Project.RoundedIcon pictureBox8;
        private System.Windows.Forms.Label label8;
        private DVLD_Project.RoundedLabel lblFineFees;
        private DVLD_Project.RoundedIcon pictureBox1;
        private System.Windows.Forms.Label label4;
        private DVLD_Project.RoundedLabel lblApplicationFees;
        private DVLD_Project.RoundedIcon pictureBox2;
        private System.Windows.Forms.Label label6;
        private DVLD_Project.RoundedLabel lblTotalFees;
        private DVLD_Project.RoundedIcon icnHistory;
        private System.Windows.Forms.LinkLabel lblShowlicenseHitory;
        private DVLD_Project.RoundedIcon icnNewLicense;
        private System.Windows.Forms.LinkLabel lblShowNewLicense;
        private DVLD_Project.RoundedButton btnClose;
        private DVLD_Project.RoundedButton btnRelease;
    }
}
