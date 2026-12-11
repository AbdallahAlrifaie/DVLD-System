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

namespace DVLD_Project.License.Controls
{
    public partial class ctrlLicenseInfoWithFilter : UserControl
    {
        public event Action<int> OnLicenseSelected;

        int LocalDrivingID = -1;
        int LicenseID = -1;
        clsLicense objLicense;

        public int _LicenseId {get {return LicenseID; }} 
        public clsLicense LicenseInfo { get {return objLicense;} }

        private bool _FilterEnabled=true;
        public bool FilterEnabled
        {
            get {return _FilterEnabled;}

            set { _FilterEnabled = value;
                panel1.Enabled = _FilterEnabled;
            }
        }

        public ctrlLicenseInfoWithFilter()
        {
            InitializeComponent();
        }


        public void LodeLicenseInfo(int LicenseId)
        {
            objLicense=clsLicense.FindByLicenseID(LicenseId);
            

            if (objLicense != null)
            {
                ctrlLicenseInfo1.LodeLicenseInfoWithLicenseID(objLicense.LicenseID);
                LicenseID = objLicense.LicenseID;

                txtFilterBy.Text = LicenseId.ToString();
                panel1.Enabled = false;

                if (OnLicenseSelected != null)
                    OnLicenseSelected(LicenseID);
            }

        }

        private void LodeInfo()
        {
                ctrlLicenseInfo1.LodeLicenseInfoWithLicenseID(objLicense.LicenseID);
                LicenseID=objLicense.LicenseID;

            if (OnLicenseSelected != null)
                OnLicenseSelected(LicenseID);
        }
        private void Filter()
        {

            if (!string.IsNullOrEmpty(txtFilterBy.Text))
            {
                objLicense = clsLicense.FindByLicenseID(int.Parse(txtFilterBy.Text));

            }
            else
                AppMessageBox.Show("Enter the license ID you want to find.", "Please confirm", MessageBoxButtons.OK, MessageBoxIcon.Information);



        }
        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {


            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;


            if (e.KeyChar == (char)13)
            {
                btnSearch.PerformClick();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            Filter();

            if (objLicense == null)
            {
                AppMessageBox.Show("License not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LodeInfo();
        }

        private void ctrlLicenseInfoWithFilter_Load(object sender, EventArgs e)
        {

        }
    }
}
