namespace DVLD_Project.Users
{
    partial class frmCheangePassword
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.ctrlUserCard1 = new DVLD_Project.Users.Controls.ctrlUserCard();
            this.panel1 = new DVLD_Project.RoundedPanel();
            this.pictureBox1 = new DVLD_Project.RoundedIcon();
            this.label10 = new System.Windows.Forms.Label();
            this.txtCurrentPassword = new DVLD_Project.ModernTextBox();
            this.pictureBox2 = new DVLD_Project.RoundedIcon();
            this.label9 = new System.Windows.Forms.Label();
            this.txtNewPassword = new DVLD_Project.ModernTextBox();
            this.pictureBox3 = new DVLD_Project.RoundedIcon();
            this.label8 = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new DVLD_Project.ModernTextBox();
            this.btnSave = new DVLD_Project.RoundedButton();
            this.btnClose = new DVLD_Project.RoundedButton();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            //
            // icnTitle
            //
            this.icnTitle.BackTint = System.Drawing.Color.FromArgb(219, 234, 254);
            this.icnTitle.Glyph = "";
            this.icnTitle.IconColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.icnTitle.Location = new System.Drawing.Point(24, 20);
            this.icnTitle.Name = "icnTitle";
            this.icnTitle.Radius = 14;
            this.icnTitle.Size = new System.Drawing.Size(58, 58);
            this.icnTitle.TabIndex = 60;
            this.icnTitle.TabStop = false;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblTitle.Location = new System.Drawing.Point(94, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(210, 37);
            this.lblTitle.TabIndex = 61;
            this.lblTitle.Text = "Change Password";
            //
            // lblSubTitle
            //
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubTitle.Location = new System.Drawing.Point(97, 54);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Size = new System.Drawing.Size(300, 20);
            this.lblSubTitle.TabIndex = 62;
            this.lblSubTitle.Text = "Enter the current password, then the new one twice";
            //
            // ctrlUserCard1
            //
            this.ctrlUserCard1.Location = new System.Drawing.Point(11, 91);
            this.ctrlUserCard1.Name = "ctrlUserCard1";
            this.ctrlUserCard1.Size = new System.Drawing.Size(1170, 650);
            this.ctrlUserCard1.TabIndex = 0;
            //
            // panel1 (بطاقة كلمة المرور)
            //
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.panel1.BorderSize = 1;
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.txtCurrentPassword);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.txtNewPassword);
            this.panel1.Controls.Add(this.pictureBox3);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.txtConfirmPassword);
            this.panel1.HeaderText = "Change Password";
            this.panel1.Location = new System.Drawing.Point(17, 752);
            this.panel1.Name = "panel1";
            this.panel1.Radius = 21;
            this.panel1.Size = new System.Drawing.Size(1155, 146);
            this.panel1.TabIndex = 54;
            //
            // pictureBox1 / label10 / txtCurrentPassword
            //
            this.pictureBox1.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox1.Glyph = "";
            this.pictureBox1.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox1.Location = new System.Drawing.Point(32, 56);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Radius = 7;
            this.pictureBox1.Size = new System.Drawing.Size(26, 26);
            this.pictureBox1.TabIndex = 53;
            this.pictureBox1.TabStop = false;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label10.Location = new System.Drawing.Point(66, 56);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(250, 26);
            this.label10.TabIndex = 47;
            this.label10.Text = "CURRENT PASSWORD";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentPassword.Location = new System.Drawing.Point(32, 88);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(340, 36);
            this.txtCurrentPassword.TabIndex = 49;
            this.txtCurrentPassword.UseSystemPasswordChar = true;
            this.txtCurrentPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtCurrentPassword_Validating);
            //
            // pictureBox2 / label9 / txtNewPassword
            //
            this.pictureBox2.BackTint = System.Drawing.Color.FromArgb(254, 243, 199);
            this.pictureBox2.Glyph = "";
            this.pictureBox2.IconColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.pictureBox2.Location = new System.Drawing.Point(404, 56);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Radius = 7;
            this.pictureBox2.Size = new System.Drawing.Size(26, 26);
            this.pictureBox2.TabIndex = 48;
            this.pictureBox2.TabStop = false;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label9.Location = new System.Drawing.Point(438, 56);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(250, 26);
            this.label9.TabIndex = 46;
            this.label9.Text = "NEW PASSWORD";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNewPassword.Location = new System.Drawing.Point(404, 88);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(340, 36);
            this.txtNewPassword.TabIndex = 50;
            this.txtNewPassword.UseSystemPasswordChar = true;
            this.txtNewPassword.Validating += new System.ComponentModel.CancelEventHandler(this.ValidateEmptyTextBoxses);
            //
            // pictureBox3 / label8 / txtConfirmPassword
            //
            this.pictureBox3.BackTint = System.Drawing.Color.FromArgb(254, 243, 199);
            this.pictureBox3.Glyph = "";
            this.pictureBox3.IconColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.pictureBox3.Location = new System.Drawing.Point(776, 56);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Radius = 7;
            this.pictureBox3.Size = new System.Drawing.Size(26, 26);
            this.pictureBox3.TabIndex = 51;
            this.pictureBox3.TabStop = false;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.label8.Location = new System.Drawing.Point(810, 56);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(250, 26);
            this.label8.TabIndex = 45;
            this.label8.Text = "CONFIRM PASSWORD";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConfirmPassword.Location = new System.Drawing.Point(776, 88);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(340, 36);
            this.txtConfirmPassword.TabIndex = 52;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            this.txtConfirmPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtConfirmPass_Validating);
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
            this.btnClose.Location = new System.Drawing.Point(840, 912);
            this.btnClose.Name = "btnClose";
            this.btnClose.PressColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnClose.Radius = 12;
            this.btnClose.Size = new System.Drawing.Size(160, 48);
            this.btnClose.TabIndex = 55;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // btnSave
            //
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 18;
            this.btnSave.Location = new System.Drawing.Point(1012, 912);
            this.btnSave.Name = "btnSave";
            this.btnSave.Radius = 12;
            this.btnSave.Size = new System.Drawing.Size(160, 48);
            this.btnSave.TabIndex = 56;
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
            // frmCheangePassword
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1190, 974);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ctrlUserCard1);
            this.Controls.Add(this.lblSubTitle);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.icnTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCheangePassword";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Change Password";
            this.Load += new System.EventHandler(this.frmCheangePassword_Load);
            ((System.ComponentModel.ISupportInitialize)(this.icnTitle)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.ctrlUserCard ctrlUserCard1;
        private DVLD_Project.RoundedIcon icnTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private DVLD_Project.RoundedIcon pictureBox1;
        private DVLD_Project.RoundedIcon pictureBox3;
        private DVLD_Project.ModernTextBox txtConfirmPassword;
        private DVLD_Project.ModernTextBox txtNewPassword;
        private DVLD_Project.RoundedIcon pictureBox2;
        private DVLD_Project.ModernTextBox txtCurrentPassword;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private DVLD_Project.RoundedPanel panel1;
        private DVLD_Project.RoundedButton btnSave;
        private DVLD_Project.RoundedButton btnClose;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
