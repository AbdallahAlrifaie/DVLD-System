namespace DVLD_Project.People.Controls
{
    partial class ctrlPersonCardWithFilter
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
            this.components = new System.ComponentModel.Container();
            this.ctrlPersonInCard1 = new DVLD_Project.People.Controls.ctrlPersonCard();
            this.groupBox1 = new DVLD_Project.RoundedPanel();
            this.icnFilter = new DVLD_Project.RoundedIcon();
            this.btnAddPerson = new DVLD_Project.RoundedButton();
            this.btnSearch = new DVLD_Project.RoundedButton();
            this.txtFilterBy = new DVLD_Project.ModernTextBox();
            this.comboBoxFilterBy = new DVLD_Project.ModernComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            //
            // ctrlPersonInCard1
            //
            this.ctrlPersonInCard1.Location = new System.Drawing.Point(5, 111);
            this.ctrlPersonInCard1.Name = "ctrlPersonInCard1";
            this.ctrlPersonInCard1.Size = new System.Drawing.Size(1162, 511);
            this.ctrlPersonInCard1.TabIndex = 5;
            //
            // groupBox1 (بطاقة البحث)
            //
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.BorderColor = System.Drawing.Color.FromArgb(214, 226, 245);
            this.groupBox1.BorderSize = 1;
            this.groupBox1.Controls.Add(this.icnFilter);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.comboBoxFilterBy);
            this.groupBox1.Controls.Add(this.txtFilterBy);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.btnAddPerson);
            this.groupBox1.Location = new System.Drawing.Point(8, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Radius = 18;
            this.groupBox1.Size = new System.Drawing.Size(1156, 90);
            this.groupBox1.TabIndex = 1;
            //
            // icnFilter
            //
            this.icnFilter.BackTint = System.Drawing.Color.FromArgb(230, 241, 251);
            this.icnFilter.Glyph = "";
            this.icnFilter.IconColor = System.Drawing.Color.FromArgb(24, 95, 165);
            this.icnFilter.Location = new System.Drawing.Point(22, 22);
            this.icnFilter.Name = "icnFilter";
            this.icnFilter.Radius = 12;
            this.icnFilter.Size = new System.Drawing.Size(46, 46);
            this.icnFilter.TabIndex = 6;
            this.icnFilter.TabStop = false;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.label1.Location = new System.Drawing.Point(80, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Find by";
            //
            // comboBoxFilterBy
            //
            this.comboBoxFilterBy.BackColor = System.Drawing.Color.White;
            this.comboBoxFilterBy.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxFilterBy.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.comboBoxFilterBy.FormattingEnabled = true;
            this.comboBoxFilterBy.Items.AddRange(new object[] {
            "PersonID",
            "NationalNo"});
            this.comboBoxFilterBy.Location = new System.Drawing.Point(152, 27);
            this.comboBoxFilterBy.Name = "comboBoxFilterBy";
            this.comboBoxFilterBy.Size = new System.Drawing.Size(170, 36);
            this.comboBoxFilterBy.TabIndex = 1;
            this.comboBoxFilterBy.SelectedValueChanged += new System.EventHandler(this.comboBoxFilterBy_SelectedValueChanged);
            //
            // txtFilterBy
            //
            this.txtFilterBy.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilterBy.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtFilterBy.Location = new System.Drawing.Point(334, 27);
            this.txtFilterBy.Name = "txtFilterBy";
            this.txtFilterBy.Size = new System.Drawing.Size(300, 36);
            this.txtFilterBy.TabIndex = 2;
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
            this.btnSearch.Location = new System.Drawing.Point(648, 22);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Radius = 10;
            this.btnSearch.Size = new System.Drawing.Size(130, 44);
            this.btnSearch.TabIndex = 3;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            //
            // btnAddPerson
            //
            this.btnAddPerson.BackColor = System.Drawing.Color.White;
            this.btnAddPerson.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAddPerson.BorderSize = 1;
            this.btnAddPerson.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPerson.ForeColor = System.Drawing.Color.FromArgb(15, 42, 92);
            this.btnAddPerson.HoverColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnAddPerson.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            this.btnAddPerson.IconColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAddPerson.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAddPerson.IconSize = 16;
            this.btnAddPerson.Location = new System.Drawing.Point(790, 22);
            this.btnAddPerson.Name = "btnAddPerson";
            this.btnAddPerson.PressColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnAddPerson.Radius = 10;
            this.btnAddPerson.Size = new System.Drawing.Size(160, 44);
            this.btnAddPerson.TabIndex = 4;
            this.btnAddPerson.Text = "Add Person";
            this.btnAddPerson.UseVisualStyleBackColor = false;
            this.btnAddPerson.Click += new System.EventHandler(this.btnAddPerson_Click);
            //
            // errorProvider1
            //
            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.Icon = DVLD_Project.ValidationIcon.Default;
            //
            // ctrlPersonCardWithFilter
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ctrlPersonInCard1);
            this.Name = "ctrlPersonCardWithFilter";
            this.Size = new System.Drawing.Size(1176, 629);
            this.Load += new System.EventHandler(this.ctrlPersonInfoWithFilterCard_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.icnFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlPersonCard ctrlPersonInCard1;
        private DVLD_Project.RoundedPanel groupBox1;
        private DVLD_Project.RoundedIcon icnFilter;
        private DVLD_Project.ModernTextBox txtFilterBy;
        private DVLD_Project.ModernComboBox comboBoxFilterBy;
        private System.Windows.Forms.Label label1;
        private DVLD_Project.RoundedButton btnSearch;
        private DVLD_Project.RoundedButton btnAddPerson;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
