namespace DVLD_Project.Users
{
    partial class frmAddUpdateUser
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
            this.icnTitle = new DVLD_Project.RoundedIcon();
            this.lblTitel = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.tabControl1 = new DVLD_Project.ModernTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnNext = new DVLD_Project.RoundedButton();
            this.ctrlPersonCardWithFilter1 = new DVLD_Project.People.Controls.ctrlPersonCardWithFilter();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.pnlLogin = new DVLD_Project.RoundedPanel();
            this.pictureBox7 = new DVLD_Project.RoundedIcon();
            this.label3 = new System.Windows.Forms.Label();
            this.lblUserID = new System.Windows.Forms.Label();
            this.pictureBox1 = new DVLD_Project.RoundedIcon();
            this.label10 = new System.Windows.Forms.Label();
            this.txtUserName = new DVLD_Project.ModernTextBox();
            this.pictureBox2 = new DVLD_Project.RoundedIcon();
            this.label9 = new System.Windows.Forms.Label();
            this.txtPassword = new DVLD_Project.ModernTextBox();
            this.pictureBox3 = new DVLD_Project.RoundedIcon();
            this.label8 = new System.Windows.Forms.Label();
            this.txtConfirmPass = new DVLD_Project.ModernTextBox();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.btnClose = new DVLD_Project.RoundedButton();
            this.btnSave = new DVLD_Project.RoundedButton();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            //
            // icnTitle
            //
            this.icnTitle.BackTint = System.Drawing.Color.FromArgb(219, 234, 254);
            this.icnTitle.Glyph = "";
            this.icnTitle.IconColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.icnTitle.Location = new System.Drawing.Point(24, 20);
            this.icnTitle.Name = "icnTitle";
            this.icnTitle.Radius = 14;
            this.icnTitle.Size = new System.Drawing.Size(58, 58);
            this.icnTitle.TabIndex = 20;
            this.icnTitle.TabStop = false;
            //
            // lblTitel
            //
            this.lblTitel.AutoSize = true;
            this.lblTitel.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblTitel.Location = new System.Drawing.Point(94, 14);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(160, 37);
            this.lblTitel.TabIndex = 15;
            this.lblTitel.Text = "Add New User";
            //
            // lblSubTitle
            //
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubTitle.Location = new System.Drawing.Point(97, 54);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(320, 20);
            this.lblSubTitle.TabIndex = 21;
            this.lblSubTitle.Text = "Choose a person, then fill in the login information";
            //
            // tabControl1 (خطوات)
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
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Personal Info";
            //
            // ctrlPersonCardWithFilter1
            //
            this.ctrlPersonCardWithFilter1.FilterEnabel = true;
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(0, 0);
            this.ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            this.ctrlPersonCardWithFilter1.Size = new System.Drawing.Size(1176, 629);
            this.ctrlPersonCardWithFilter1.TabIndex = 0;
            //
            // btnNext
            //
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnNext.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.IconAfterText = true;
            this.btnNext.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            this.btnNext.IconColor = System.Drawing.Color.White;
            this.btnNext.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnNext.IconSize = 18;
            this.btnNext.Location = new System.Drawing.Point(1008, 640);
            this.btnNext.Name = "btnNext";
            this.btnNext.Radius = 12;
            this.btnNext.Size = new System.Drawing.Size(160, 46);
            this.btnNext.TabIndex = 15;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            //
            // tabPage2
            //
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.tabPage2.Controls.Add(this.pnlLogin);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Login Info";
            //
            // pnlLogin (بطاقة بيانات الدخول)
            //
            this.pnlLogin.BackColor = System.Drawing.Color.White;
            this.pnlLogin.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.pnlLogin.BorderSize = 1;
            this.pnlLogin.Controls.Add(this.pictureBox7);
            this.pnlLogin.Controls.Add(this.label3);
            this.pnlLogin.Controls.Add(this.lblUserID);
            this.pnlLogin.Controls.Add(this.pictureBox1);
            this.pnlLogin.Controls.Add(this.label10);
            this.pnlLogin.Controls.Add(this.txtUserName);
            this.pnlLogin.Controls.Add(this.pictureBox2);
            this.pnlLogin.Controls.Add(this.label9);
            this.pnlLogin.Controls.Add(this.txtPassword);
            this.pnlLogin.Controls.Add(this.pictureBox3);
            this.pnlLogin.Controls.Add(this.label8);
            this.pnlLogin.Controls.Add(this.txtConfirmPass);
            this.pnlLogin.Controls.Add(this.chkIsActive);
            this.pnlLogin.HeaderText = "Login Information";
            this.pnlLogin.Location = new System.Drawing.Point(308, 0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Radius = 18;
            this.pnlLogin.Size = new System.Drawing.Size(560, 440);
            this.pnlLogin.TabIndex = 0;
            //
            // pictureBox7 / label3 / lblUserID (رقم المستخدم)
            //
            this.pictureBox7.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox7.Glyph = "";
            this.pictureBox7.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox7.Location = new System.Drawing.Point(24, 62);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Radius = 7;
            this.pictureBox7.Size = new System.Drawing.Size(26, 26);
            this.pictureBox7.TabIndex = 40;
            this.pictureBox7.TabStop = false;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label3.Location = new System.Drawing.Point(58, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(200, 26);
            this.label3.TabIndex = 16;
            this.label3.Text = "USER ID";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUserID.AutoSize = true;
            this.lblUserID.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserID.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblUserID.Location = new System.Drawing.Point(22, 92);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(42, 25);
            this.lblUserID.TabIndex = 45;
            this.lblUserID.Text = "N/A";
            //
            // pictureBox1 / label10 / txtUserName
            //
            this.pictureBox1.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox1.Glyph = "";
            this.pictureBox1.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox1.Location = new System.Drawing.Point(24, 136);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Radius = 7;
            this.pictureBox1.Size = new System.Drawing.Size(26, 26);
            this.pictureBox1.TabIndex = 44;
            this.pictureBox1.TabStop = false;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label10.Location = new System.Drawing.Point(58, 136);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(200, 26);
            this.label10.TabIndex = 19;
            this.label10.Text = "USERNAME";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtUserName.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserName.Location = new System.Drawing.Point(24, 168);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(500, 36);
            this.txtUserName.TabIndex = 39;
            this.txtUserName.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBoxses);
            //
            // pictureBox2 / label9 / txtPassword
            //
            this.pictureBox2.BackTint = System.Drawing.Color.FromArgb(254, 243, 199);
            this.pictureBox2.Glyph = "";
            this.pictureBox2.IconColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.pictureBox2.Location = new System.Drawing.Point(24, 220);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Radius = 7;
            this.pictureBox2.Size = new System.Drawing.Size(26, 26);
            this.pictureBox2.TabIndex = 38;
            this.pictureBox2.TabStop = false;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label9.Location = new System.Drawing.Point(58, 220);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(200, 26);
            this.label9.TabIndex = 18;
            this.label9.Text = "PASSWORD";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(24, 252);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(500, 36);
            this.txtPassword.TabIndex = 41;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBoxses);
            //
            // pictureBox3 / label8 / txtConfirmPass
            //
            this.pictureBox3.BackTint = System.Drawing.Color.FromArgb(254, 243, 199);
            this.pictureBox3.Glyph = "";
            this.pictureBox3.IconColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.pictureBox3.Location = new System.Drawing.Point(24, 304);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Radius = 7;
            this.pictureBox3.Size = new System.Drawing.Size(26, 26);
            this.pictureBox3.TabIndex = 42;
            this.pictureBox3.TabStop = false;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label8.Location = new System.Drawing.Point(58, 304);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(200, 26);
            this.label8.TabIndex = 17;
            this.label8.Text = "CONFIRM PASSWORD";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtConfirmPass.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirmPass.Location = new System.Drawing.Point(24, 336);
            this.txtConfirmPass.Name = "txtConfirmPass";
            this.txtConfirmPass.Size = new System.Drawing.Size(500, 36);
            this.txtConfirmPass.TabIndex = 43;
            this.txtConfirmPass.UseSystemPasswordChar = true;
            this.txtConfirmPass.Validating += new System.ComponentModel.CancelEventHandler(this.txtConfirmPass_Validating);
            //
            // chkIsActive
            //
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsActive.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.chkIsActive.Location = new System.Drawing.Point(26, 394);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(78, 24);
            this.chkIsActive.TabIndex = 46;
            this.chkIsActive.Text = "Is Active";
            this.chkIsActive.UseVisualStyleBackColor = true;
            //
            // btnClose
            //
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnClose.BorderSize = 1;
            this.btnClose.CausesValidation = false;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.btnClose.HoverColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnClose.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            this.btnClose.IconColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClose.IconSize = 18;
            this.btnClose.Location = new System.Drawing.Point(846, 856);
            this.btnClose.Name = "btnClose";
            this.btnClose.PressColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnClose.Radius = 12;
            this.btnClose.Size = new System.Drawing.Size(160, 48);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSave.Enabled = false;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 18;
            this.btnSave.Location = new System.Drawing.Point(1018, 856);
            this.btnSave.Name = "btnSave";
            this.btnSave.Radius = 12;
            this.btnSave.Size = new System.Drawing.Size(160, 48);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // errorProvider1
            //
            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.Icon = DVLD_Project.ValidationIcon.Default;
            //
            // frmAddUpdateUser
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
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
            this.Name = "frmAddUpdateUser";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "User";
            this.Load += new System.EventHandler(this.frmAddUpdateUser_Load);
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DVLD_Project.ModernTabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private People.Controls.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
        private System.Windows.Forms.TabPage tabPage2;
        private DVLD_Project.RoundedPanel pnlLogin;
        private DVLD_Project.RoundedButton btnClose;
        private DVLD_Project.RoundedButton btnNext;
        private DVLD_Project.RoundedButton btnSave;
        private DVLD_Project.RoundedIcon icnTitle;
        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label3;
        private DVLD_Project.RoundedIcon pictureBox1;
        private DVLD_Project.RoundedIcon pictureBox3;
        private DVLD_Project.RoundedIcon pictureBox7;
        private DVLD_Project.RoundedIcon pictureBox2;
        private DVLD_Project.ModernTextBox txtConfirmPass;
        private DVLD_Project.ModernTextBox txtPassword;
        private DVLD_Project.ModernTextBox txtUserName;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
