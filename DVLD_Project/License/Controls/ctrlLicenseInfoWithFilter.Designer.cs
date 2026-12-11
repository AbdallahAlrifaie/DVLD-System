namespace DVLD_Project.License.Controls
{
    partial class ctrlLicenseInfoWithFilter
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.ctrlLicenseInfo1 = new DVLD_Project.License.ctrlLicenseInfo();
            this.panel1 = new DVLD_Project.RoundedPanel();
            this.icnFind = new DVLD_Project.RoundedIcon();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFilterBy = new DVLD_Project.ModernTextBox();
            this.btnSearch = new DVLD_Project.RoundedButton();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnFind)).BeginInit();
            this.SuspendLayout();
            //
            // ctrlLicenseInfo1
            //
            this.ctrlLicenseInfo1.Location = new System.Drawing.Point(7, 92);
            this.ctrlLicenseInfo1.Name = "ctrlLicenseInfo1";
            this.ctrlLicenseInfo1.Size = new System.Drawing.Size(1121, 535);
            this.ctrlLicenseInfo1.TabIndex = 0;
            //
            // panel1 (بطاقة البحث)
            //
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.panel1.BorderSize = 1;
            this.panel1.Controls.Add(this.icnFind);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txtFilterBy);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Location = new System.Drawing.Point(10, 3);
            this.panel1.Name = "panel1";
            this.panel1.Radius = 18;
            this.panel1.Size = new System.Drawing.Size(1115, 84);
            this.panel1.TabIndex = 1;
            //
            // icnFind
            //
            this.icnFind.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.icnFind.Glyph = "\uE721";
            this.icnFind.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.icnFind.Location = new System.Drawing.Point(22, 19);
            this.icnFind.Name = "icnFind";
            this.icnFind.Radius = 12;
            this.icnFind.Size = new System.Drawing.Size(46, 46);
            this.icnFind.TabIndex = 9;
            this.icnFind.TabStop = false;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.label1.Location = new System.Drawing.Point(80, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Find by License ID";
            //
            // txtFilterBy
            //
            this.txtFilterBy.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilterBy.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtFilterBy.Location = new System.Drawing.Point(244, 24);
            this.txtFilterBy.Name = "txtFilterBy";
            this.txtFilterBy.Size = new System.Drawing.Size(300, 36);
            this.txtFilterBy.TabIndex = 6;
            this.txtFilterBy.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterBy_KeyPress);
            //
            // btnSearch
            //
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnSearch.IconColor = System.Drawing.Color.White;
            this.btnSearch.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSearch.IconSize = 16;
            this.btnSearch.Location = new System.Drawing.Point(558, 20);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Radius = 10;
            this.btnSearch.Size = new System.Drawing.Size(130, 44);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // ctrlLicenseInfoWithFilter
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ctrlLicenseInfo1);
            this.Name = "ctrlLicenseInfoWithFilter";
            this.Size = new System.Drawing.Size(1134, 644);
            this.Load += new System.EventHandler(this.ctrlLicenseInfoWithFilter_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnFind)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlLicenseInfo ctrlLicenseInfo1;
        private DVLD_Project.RoundedPanel panel1;
        private DVLD_Project.RoundedIcon icnFind;
        private DVLD_Project.RoundedButton btnSearch;
        private DVLD_Project.ModernTextBox txtFilterBy;
        private System.Windows.Forms.Label label1;
    }
}