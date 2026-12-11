using DVLD_BuisnessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.Users.Controls
{
    public partial class ctrlUserCard : UserControl
    {
        
        private int UserID = -1;
        private clsUsers User;
        public ctrlUserCard()
        {
            InitializeComponent();
            
        }

        public int UserId
        {
            get { return UserID; }
        }

        public clsUsers UserInfo
        {
            get { return User; }
        }

        public void LodeUserData(int UserID)
        {
            User=clsUsers._FindByUserId(UserID);

            if (User == null)
            {
                AppMessageBox.Show("No user information was found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            UserID=User.UserID;

            ctrlPersonCard1.LodePersonInfo(User.PersonID);
            lblUserId.Text=User.UserID.ToString();
            lblUserName.Text=User.UserName.ToString();

            if (User.IsActive == true)
                lblIsActive.Text = "Yes";
            else
                lblIsActive.Text = "No";


        }

        private void ctrlUserCard_Load(object sender, EventArgs e)
        {

        }
    }
}
