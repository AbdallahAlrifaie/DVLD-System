using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_BuisnessLayer;
using DVLD_Project.Applications.LocalDrivingLicenseApplication;
using DVLD_Project.Login;
using DVLD_Project.People;
using DVLD_Project.Users;

namespace DVLD_Project
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
       {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin());
            //Application.Run(new frmAddEditLocalDrivingLicenseApplication());
            //Application.Run(new Add_Edit_PersonInfo());
        }
    }
}
