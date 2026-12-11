namespace DVLD_Project.Users.Controls
{
    partial class ctrlUserCard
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ctrlPersonCard1 = new DVLD_Project.People.Controls.ctrlPersonCard();
            this.groupBox1 = new DVLD_Project.RoundedPanel();
            this.pictureBox1 = new DVLD_Project.RoundedIcon();
            this.label2 = new System.Windows.Forms.Label();
            this.lblUserId = new System.Windows.Forms.Label();
            this.pictureBox2 = new DVLD_Project.RoundedIcon();
            this.label3 = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.pictureBox3 = new DVLD_Project.RoundedIcon();
            this.label5 = new System.Windows.Forms.Label();
            this.lblIsActive = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            //
            // ctrlPersonCard1
            //
            this.ctrlPersonCard1.Location = new System.Drawing.Point(3, 3);
            this.ctrlPersonCard1.Name = "ctrlPersonCard1";
            this.ctrlPersonCard1.Size = new System.Drawing.Size(1162, 511);
            this.ctrlPersonCard1.TabIndex = 0;
            //
            // groupBox1 (بطاقة بيانات الدخول — بنفس نمط بطاقة الشخص)
            //
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.groupBox1.BorderSize = 1;
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lblUserId);
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lblUserName);
            this.groupBox1.Controls.Add(this.pictureBox3);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.lblIsActive);
            this.groupBox1.HeaderText = "Login Information";
            this.groupBox1.Location = new System.Drawing.Point(6, 520);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Radius = 21;
            this.groupBox1.Size = new System.Drawing.Size(1155, 124);
            this.groupBox1.TabIndex = 1;
            //
            // pictureBox1 / label2 / lblUserId
            //
            this.pictureBox1.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox1.Glyph = "";
            this.pictureBox1.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox1.Location = new System.Drawing.Point(32, 56);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Radius = 14;
            this.pictureBox1.Size = new System.Drawing.Size(53, 53);
            this.pictureBox1.TabIndex = 37;
            this.pictureBox1.TabStop = false;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label2.Location = new System.Drawing.Point(101, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(250, 25);
            this.label2.TabIndex = 35;
            this.label2.Text = "USER ID";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUserId.AutoSize = true;
            this.lblUserId.Font = new System.Drawing.Font("Segoe UI", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserId.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblUserId.Location = new System.Drawing.Point(99, 79);
            this.lblUserId.Name = "lblUserId";
            this.lblUserId.Size = new System.Drawing.Size(48, 28);
            this.lblUserId.TabIndex = 36;
            this.lblUserId.Text = "????";
            //
            // pictureBox2 / label3 / lblUserName
            //
            this.pictureBox2.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.pictureBox2.Glyph = "";
            this.pictureBox2.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.pictureBox2.Location = new System.Drawing.Point(404, 56);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Radius = 14;
            this.pictureBox2.Size = new System.Drawing.Size(53, 53);
            this.pictureBox2.TabIndex = 40;
            this.pictureBox2.TabStop = false;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label3.Location = new System.Drawing.Point(473, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(250, 25);
            this.label3.TabIndex = 38;
            this.label3.Text = "USERNAME";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new System.Drawing.Font("Segoe UI", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblUserName.Location = new System.Drawing.Point(471, 79);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(48, 28);
            this.lblUserName.TabIndex = 39;
            this.lblUserName.Text = "????";
            //
            // pictureBox3 / label5 / lblIsActive
            //
            this.pictureBox3.BackTint = System.Drawing.Color.FromArgb(225, 245, 238);
            this.pictureBox3.Glyph = "";
            this.pictureBox3.IconColor = System.Drawing.Color.FromArgb(15, 110, 86);
            this.pictureBox3.Location = new System.Drawing.Point(776, 56);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Radius = 14;
            this.pictureBox3.Size = new System.Drawing.Size(53, 53);
            this.pictureBox3.TabIndex = 43;
            this.pictureBox3.TabStop = false;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label5.Location = new System.Drawing.Point(845, 54);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(250, 25);
            this.label5.TabIndex = 41;
            this.label5.Text = "IS ACTIVE";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblIsActive.AutoSize = true;
            this.lblIsActive.Font = new System.Drawing.Font("Segoe UI", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIsActive.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.lblIsActive.Location = new System.Drawing.Point(843, 79);
            this.lblIsActive.Name = "lblIsActive";
            this.lblIsActive.Size = new System.Drawing.Size(48, 28);
            this.lblIsActive.TabIndex = 42;
            this.lblIsActive.Text = "????";
            //
            // ctrlUserCard
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ctrlPersonCard1);
            this.Name = "ctrlUserCard";
            this.Size = new System.Drawing.Size(1170, 650);
            this.Load += new System.EventHandler(this.ctrlUserCard_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private People.Controls.ctrlPersonCard ctrlPersonCard1;
        private DVLD_Project.RoundedPanel groupBox1;
        private DVLD_Project.RoundedIcon pictureBox1;
        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.Label label2;
        private DVLD_Project.RoundedIcon pictureBox3;
        private System.Windows.Forms.Label lblIsActive;
        private System.Windows.Forms.Label label5;
        private DVLD_Project.RoundedIcon pictureBox2;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label label3;
    }
}
