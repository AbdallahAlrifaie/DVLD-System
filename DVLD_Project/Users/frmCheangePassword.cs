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
    public partial class frmCheangePassword : Form
    {
        private int UserID=-1;
        private clsUsers User;
        public frmCheangePassword(int userID)
        {
            InitializeComponent();
            this.AutoValidate = AutoValidate.EnableAllowFocusChange;

            UserID = userID;
        }


        public void FillWhithData()
        {
            User=clsUsers._FindByUserId(UserID);
            if (User == null)
            {
                AppMessageBox.Show("The requested user could not be found." + User, "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            ctrlUserCard1.LodeUserData(UserID);
        }
        private void frmCheangePassword_Load(object sender, EventArgs e)
        {
            FillWhithData();    
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                AppMessageBox.Show("Some fields need your attention. Hover over the red icons to see what needs to be fixed.",
                    "Please check the form", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsUsers._ChangePassword(UserID, txtNewPassword.Text))
            {
                AppMessageBox.Show("Password changed successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }else
            {
                AppMessageBox.Show("The password could not be changed. Please try again.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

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

            if (string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "This field is required.");
            }
            else if(txtConfirmPassword.Text != txtNewPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtConfirmPassword, "Passwords do not match.");
            }
            else
                errorProvider1.SetError(txtConfirmPassword, null);

        }
        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "This field is required.");
            }
            else if (txtCurrentPassword.Text != User.Password)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCurrentPassword, "The current password is incorrect.");
            }
            else
                errorProvider1.SetError(txtCurrentPassword, null);

        }
    }
}
