using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Project.License
{
    public partial class frmLicensesHistory : Form
    {

        clsDriver objDriverID ;
        int PersonID = -1;
        public frmLicensesHistory(int personID)
        {
            InitializeComponent();
            PersonID = personID;
        }
        public frmLicensesHistory()
        {
            InitializeComponent();
            
        }

        private void frmLicensesHistory_Load(object sender, EventArgs e)
        {
            if (PersonID != -1)
            {
                objDriverID=clsDriver.FindByPersonID(PersonID);
                if (objDriverID == null)
                    return;

                ctrlPersonCardWithFilter1.LodePersonInfo(PersonID);
                ctrlPersonCardWithFilter1.FilterEnabel=false;

                ctrlLicenseHistory1.ListLocalLicensesForDrivers(objDriverID.DriverID);
                ctrlLicenseHistory1.ListInternationalLicensesForDrivers(objDriverID.DriverID);

            }
            else
            {
                if (ctrlPersonCardWithFilter1.PersonID != -1)
                {
                    objDriverID=clsDriver.FindByPersonID(PersonID);
                    if (objDriverID == null)
                        return;
                    ctrlLicenseHistory1.ListLocalLicensesForDrivers(objDriverID.DriverID);
                    ctrlLicenseHistory1.ListInternationalLicensesForDrivers(objDriverID.DriverID);
                }
            }
            
            
                
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlLicenseHistory1_Load(object sender, EventArgs e)
        {

        }
    }
}
