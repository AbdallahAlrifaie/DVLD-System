using DVLD_BuisnessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Users
{
    public partial class frmAddUpdateUser : Form
    {

        enum enMode { AddNew = 0, Update = 1 }
        enMode Mode = enMode.AddNew;

        int UserID=-1;
        clsUsers User;

        public frmAddUpdateUser()
        {
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddUpdateUser(int UserID)
        {
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;
            InitializeComponent();
            this.UserID = UserID;
            Mode = enMode.Update;
        }

        
        public void LodeData()
        {
            tabPage2.Enabled = false;

            if (Mode == enMode.AddNew)
            {
                lblTitel.Text = "Add New User";
                this.Text = "Add New User";
                User = new clsUsers();
                return;
            }
            else
            {
                User = clsUsers._FindByUserId(UserID);
                lblTitel.Text = "Edit User";
                this.Text = "Edit User";
                btnSave.Enabled = true;
                tabPage2.Enabled = true;

                if (User == null)
                {
                    AppMessageBox.Show("The requested user could not be found." + User, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }
                ctrlPersonCardWithFilter1.FilterEnabel = false;
                ctrlPersonCardWithFilter1.LodePersonInfo(User.PersonID);
                
                
                    lblUserID.Text = User.UserID.ToString();
                    txtUserName.Text = User.UserName;
                    txtPassword.Text = User.Password;
                    txtConfirmPass.Text=User.Password;
                    chkIsActive.Checked = User.IsActive;
                
            }

        }
        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            LodeData();
        }

        

        

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tabPage2.Enabled = true;
                tabControl1.SelectedTab = tabPage2;
                return;
            }


            if(ctrlPersonCardWithFilter1.PersonID != -1)
            {
                if (clsUsers._IsUserExistForPersonId(ctrlPersonCardWithFilter1.PersonID))
                {
                    AppMessageBox.Show("The selected person already has a user account.", "Person Already a User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tabPage2.Enabled = false;
                }
                else
                {
                    btnSave.Enabled = true;
                    tabPage2.Enabled = true;
                    tabControl1.SelectedTab = tabPage2;
                    ctrlPersonCardWithFilter1.FilterEnabel=false;
                    
                }
            }
            else
            {
                AppMessageBox.Show("Please select a person first.", "Select a Person", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
            
            
            
            
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                AppMessageBox.Show("Some fields need your attention. Hover over the red icons to see what needs to be fixed.",
                    "Please check the form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            User.PersonID = ctrlPersonCardWithFilter1.PersonID;
            User.UserName = txtUserName.Text;
            User.Password = txtPassword.Text;
            User.IsActive = chkIsActive.Checked;




            if (User.Save())
            {
                AppMessageBox.Show("Data saved successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblUserID.Text = User.UserID.ToString();
                Mode = enMode.Update;
                lblTitel.Text = "Edit User";
                this.Text= "Edit User";
                ctrlPersonCardWithFilter1.FilterEnabel = false;
                // إرسال الـ ID بعد نجاح الحفظ
                //DataBack?.Invoke(this, Person.PersonID);
            }
            else
            {
                AppMessageBox.Show("The data could not be saved. Please try again.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void ValidateEmptyTextBoxses(object sender, CancelEventArgs e)
        {
            TextBox temp = ((TextBox)sender);
            if (string.IsNullOrEmpty(temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(temp, "This field is required.");

            }
            else
            {
                errorProvider1.SetError(temp, null);
            }
        }
        private void txtConfirmPass_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtConfirmPass.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPass, "This field is required.");
            }
            else
                errorProvider1.SetError(txtConfirmPass, null);



            if (txtConfirmPass.Text != txtPassword.Text)
            {
                    e.Cancel = true;
                    errorProvider1.SetError(txtConfirmPass, "Passwords do not match.");
            }
            else
                errorProvider1.SetError(txtConfirmPass, null);
        }

        
    }
}
