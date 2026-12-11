using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace DVLD_Project.Applications.International_License
{
    public partial class frmInternationalLicenseInfo : Form
    {
        int InternationalLicenseID = -1;
        public frmInternationalLicenseInfo(int internationalLicenseID)
        {
            InitializeComponent();
            InternationalLicenseID = internationalLicenseID;
        }

        private void frmInternationalLicenseInfo_Load(object sender, EventArgs e)
        {
            ctrlInternationalLicenseInfo1.LodeLicenseInfoWithInternationalLicenseID(InternationalLicenseID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
