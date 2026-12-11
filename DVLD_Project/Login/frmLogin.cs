using DVLD_BuisnessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Login
{
    public partial class frmLogin : Form
    {
        clsUsers User;
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            string user = "", pass = "";
            if (clsGlobal.GetStoredCredential(ref user, ref pass))
            {
                txtUserName.Text = user;
                txtPassword.Text = pass;
                chkRememberMe.Checked = true;
            }
            else
            {
                chkRememberMe.Checked=false;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            User = clsUsers._FindByUserNameAndPassword(txtUserName.Text,txtPassword.Text);

            if (User != null)
            {

                if (chkRememberMe.Checked)
                {
                    clsGlobal.SaveCredentialInTxtfile(User.UserName, User.Password);
                    
                }
                else
                {
                    clsGlobal.SaveCredentialInTxtfile("","");
                }
                    

                if (!User.IsActive)
                {
                    AppMessageBox.Show("Your account is inactive. Please contact your administrator.","Account Inactive",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }



                clsGlobal.CurrentUser = User;
                this.Hide();
                MainForm frm = new MainForm(this);
                frm.ShowDialog();


            }
            else
            {
                AppMessageBox.Show("The username or password is incorrect.","Sign-in Failed",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        

        
    }
}
