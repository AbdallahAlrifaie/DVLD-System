namespace DVLD_Project.Login
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClose = new DVLD_Project.RoundedButton();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.pictureBox2 = new DVLD_Project.RoundedIcon();
            this.txtUserName = new DVLD_Project.ModernTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.pictureBox3 = new DVLD_Project.RoundedIcon();
            this.txtPassword = new DVLD_Project.ModernTextBox();
            this.chkRememberMe = new System.Windows.Forms.CheckBox();
            this.btnLogin = new DVLD_Project.RoundedButton();
            this.pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            //
            // pnlBrand
            //
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.pnlBrand.Controls.Add(this.label2);
            this.pnlBrand.Controls.Add(this.label1);
            this.pnlBrand.Controls.Add(this.pictureBox1);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(420, 560);
            //
            // pictureBox1
            //
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(70, 60);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(280, 210);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabStop = false;
            //
            // label1
            //
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.label1.Location = new System.Drawing.Point(20, 296);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(380, 120);
            this.label1.Text = "Driving & Vehicle\r\nLicense Department";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.UseMnemonic = false;
            //
            // label2
            //
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.label2.Location = new System.Drawing.Point(20, 512);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(380, 22);
            this.label2.Text = "Version 1.1";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.btnClose.Location = new System.Drawing.Point(900, 14);
            this.btnClose.Name = "btnClose";
            this.btnClose.Radius = 12;
            this.btnClose.Size = new System.Drawing.Size(44, 44);
            this.btnClose.Text = "";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            //
            // lblWelcome
            //
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblWelcome.Location = new System.Drawing.Point(478, 96);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(300, 45);
            this.lblWelcome.Text = "Welcome back";
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label3.Location = new System.Drawing.Point(482, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(300, 20);
            this.label3.Text = "Sign in to your account to continue";
            //
            // label10
            //
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label10.Location = new System.Drawing.Point(540, 204);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(300, 22);
            this.label10.Text = "USERNAME";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pictureBox2
            //
            this.pictureBox2.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox2.Glyph = "";
            this.pictureBox2.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox2.Location = new System.Drawing.Point(480, 225);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Radius = 12;
            this.pictureBox2.Size = new System.Drawing.Size(46, 46);
            this.pictureBox2.TabStop = false;
            //
            // txtUserName
            //
            this.txtUserName.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserName.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtUserName.Location = new System.Drawing.Point(540, 228);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(380, 40);
            //
            // label9
            //
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label9.Location = new System.Drawing.Point(540, 284);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(300, 22);
            this.label9.Text = "PASSWORD";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pictureBox3
            //
            this.pictureBox3.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox3.Glyph = "";
            this.pictureBox3.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox3.Location = new System.Drawing.Point(480, 305);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Radius = 12;
            this.pictureBox3.Size = new System.Drawing.Size(46, 46);
            this.pictureBox3.TabStop = false;
            //
            // txtPassword
            //
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtPassword.Location = new System.Drawing.Point(540, 308);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(380, 40);
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // chkRememberMe
            //
            this.chkRememberMe.AutoSize = true;
            this.chkRememberMe.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRememberMe.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.chkRememberMe.Location = new System.Drawing.Point(540, 364);
            this.chkRememberMe.Name = "chkRememberMe";
            this.chkRememberMe.Text = "Remember me";
            this.chkRememberMe.UseVisualStyleBackColor = true;
            //
            // btnLogin
            //
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.IconColor = System.Drawing.Color.White;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.IconChar = FontAwesome.Sharp.IconChar.RightToBracket;
            this.btnLogin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnLogin.IconSize = 18;
            this.btnLogin.Location = new System.Drawing.Point(540, 410);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Radius = 12;
            this.btnLogin.Size = new System.Drawing.Size(380, 50);
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            //
            // frmLogin
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.btnLogin;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(960, 560);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.chkRememberMe);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.Load += new System.EventHandler(this.frmLogin_Load);
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private DVLD_Project.RoundedButton btnClose;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label10;
        private DVLD_Project.RoundedIcon pictureBox2;
        private DVLD_Project.ModernTextBox txtUserName;
        private System.Windows.Forms.Label label9;
        private DVLD_Project.RoundedIcon pictureBox3;
        private DVLD_Project.ModernTextBox txtPassword;
        private System.Windows.Forms.CheckBox chkRememberMe;
        private DVLD_Project.RoundedButton btnLogin;
    }
}
