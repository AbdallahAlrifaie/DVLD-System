using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLD_BuisnessLayer
{
    public class clsLicense
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public enum enIssueReason { FirstTime = 1, Renew = 2, ReplacementForDamaged = 3, ReplacementForLost = 4 }

        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public clsApplication ApplicationInfo;
        public int DriverID { get; set; }
        public clsDriver DriverInfo;
        public int LicenseClass { get; set; }
        public clsLicenseClass licenseClassInfo;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enIssueReason IssueReason { get; set; }
        public int CreatedByUserID { get; set; }

        // كونستركتر عادي (وضع الإضافة)
        public clsLicense()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = true;
            this.IssueReason = enIssueReason.FirstTime;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }

        // كونستركتر بالمتغيرات (وضع التحديث)
        private clsLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClass,
            DateTime IssueDate, DateTime ExpirationDate, string Notes,
            decimal PaidFees, bool IsActive, enIssueReason IssueReason, int CreatedByUserID)
        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.ApplicationInfo = clsApplication._FindBaseApplication(ApplicationID);
            this.DriverID = DriverID;
            this.DriverInfo=clsDriver.FindByDriverID(DriverID);
            this.LicenseClass = LicenseClass;
            this.licenseClassInfo=clsLicenseClass._FindById(LicenseID);
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;

            Mode = enMode.Update;
        }

        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicenseData.AddNewLicense(
                this.ApplicationID, this.DriverID, this.LicenseClass,
                this.IssueDate, this.ExpirationDate, this.Notes,
                this.PaidFees, this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);

            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {
            return clsLicenseData.UpdateLicense(
                this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClass,
                this.IssueDate, this.ExpirationDate, this.Notes,
                this.PaidFees, this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateLicense();
            }
            return false;
        }

        public static clsLicense FindByLicenseID(int LicenseID)
        {
            int ApplicationID = -1, DriverID = -1, LicenseClass = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            string Notes = "";
            decimal PaidFees = 0;
            bool IsActive = true;
            byte IssueReason = 1;

            if (clsLicenseData.GetLicenseInfoByID(LicenseID, ref ApplicationID, ref DriverID,
                ref LicenseClass, ref IssueDate, ref ExpirationDate, ref Notes,
                ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClass,
                    IssueDate, ExpirationDate, Notes, PaidFees, IsActive,
                    (enIssueReason)IssueReason, CreatedByUserID);
            }
            else
                return null;
        }

        public static clsLicense FindByApplicationID(int ApplicationID)
        {
            int LicenseID = -1, DriverID = -1, LicenseClass = -1, CreatedByUserID = -1;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            string Notes = "";
            decimal PaidFees = 0;
            bool IsActive = true;
            byte IssueReason = 1;

            if (clsLicenseData.GetLicenseInfoByApplicationID(ApplicationID, ref LicenseID, ref DriverID,
                ref LicenseClass, ref IssueDate, ref ExpirationDate, ref Notes,
                ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicense(LicenseID, ApplicationID, DriverID, LicenseClass,
                    IssueDate, ExpirationDate, Notes, PaidFees, IsActive,
                    (enIssueReason)IssueReason, CreatedByUserID);
            }
            else
                return null;
        }

        public static DataTable GetAllLicenses()
        {
            return clsLicenseData.GetAllLicenses();
        }

        public static bool _IsLicenseExistByPersonId(int PersonID, int LicenseClass)
        {
            return (clsLicenseData.IsLicenseExistByPersonId(PersonID, LicenseClass));
        }



        public int _RenewLocalDrivingLicense(string Notes)
        {
            

            clsApplication application = new clsApplication();

            application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            application.ApplicationTypeID = clsApplication.enApplicationType.RenewDrivingLicenseService;
            application.ApplicationDate=DateTime.Now;
            application.LastStatusDate = DateTime.Now;
            application.ApplicantPersonID =this.ApplicationInfo.ApplicantPersonID;
            application.CreatedByUserID=clsGlobal.CurrentUser.UserID;
            application.PaidFees=(decimal)clsApplicationTypes._FindApplicationTypesByID((int)clsApplication.enApplicationType.RenewDrivingLicenseService).ApplicationFees;

            if (!application._Save())
                return -1;

            clsLicense objNewLicense = new clsLicense();

            objNewLicense.ApplicationID=application.ApplicationID;
            objNewLicense.DriverID=this.DriverID;
            objNewLicense.LicenseClass=this.LicenseClass;
            objNewLicense.IssueDate=DateTime.Now;
            objNewLicense.ExpirationDate= DateTime.Now.AddYears(clsLicenseClass._FindById(this.LicenseClass).DefaultValidityLength);
            objNewLicense.Notes=Notes;
            objNewLicense.PaidFees= (decimal)clsLicenseClass._FindById(this.LicenseClass).ClassFees;
            objNewLicense.IsActive=true;
            objNewLicense.IssueReason= clsLicense.enIssueReason.Renew;
            objNewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (objNewLicense.Save())
            {
                this._UpdateActiveToFalse();
                return objNewLicense.LicenseID;
            }
            else
            {
                return -1;
            }







        }

        public int _ReplacmentForDamagedLocalDrivingLicense()
        {


            clsApplication application = new clsApplication();

            application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            application.ApplicationTypeID = clsApplication.enApplicationType.ReplacementForADamagedDrivingLicense;
            application.ApplicationDate = DateTime.Now;
            application.LastStatusDate = DateTime.Now;
            application.ApplicantPersonID = this.ApplicationInfo.ApplicantPersonID;
            application.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            application.PaidFees = (decimal)clsApplicationTypes._FindApplicationTypesByID((int)application.ApplicationTypeID).ApplicationFees;

            if (!application._Save())
                return -1;

            clsLicense objNewLicense = new clsLicense();

            objNewLicense.ApplicationID = application.ApplicationID;
            objNewLicense.DriverID = this.DriverID;
            objNewLicense.LicenseClass = this.LicenseClass;
            objNewLicense.IssueDate = this.IssueDate;
            objNewLicense.ExpirationDate = this.ExpirationDate;
            objNewLicense.PaidFees = 0;
            objNewLicense.IsActive = true;
            objNewLicense.IssueReason = clsLicense.enIssueReason.ReplacementForDamaged;
            objNewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (objNewLicense.Save())
            {
                this._UpdateActiveToFalse();
                return objNewLicense.LicenseID;
            }
            else
            {
                return -1;
            }







        }
        public int _ReplacmentForLostLocalDrivingLicense()
        {


            clsApplication application = new clsApplication();

            application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
            application.ApplicationTypeID = clsApplication.enApplicationType.ReplacementforALostDrivingLicense;
            application.ApplicationDate = DateTime.Now;
            application.LastStatusDate = DateTime.Now;
            application.ApplicantPersonID = this.ApplicationInfo.ApplicantPersonID;
            application.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            application.PaidFees = (decimal)clsApplicationTypes._FindApplicationTypesByID((int)application.ApplicationTypeID).ApplicationFees;

            if (!application._Save())
                return -1;

            clsLicense objNewLicense = new clsLicense();

            objNewLicense.ApplicationID = application.ApplicationID;
            objNewLicense.DriverID = this.DriverID;
            objNewLicense.LicenseClass = this.LicenseClass;
            objNewLicense.IssueDate = this.IssueDate;
            objNewLicense.ExpirationDate = this.ExpirationDate;
            objNewLicense.PaidFees = 0;
            objNewLicense.IsActive = true;
            objNewLicense.IssueReason = clsLicense.enIssueReason.ReplacementForLost;
            objNewLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            if (objNewLicense.Save())
            {
                this._UpdateActiveToFalse();
                return objNewLicense.LicenseID;
            }
            else
            {
                return -1;
            }







        }

        public bool _UpdateActiveToFalse()
        {
            return clsLicenseData.UpdateActiveToFalse(this.LicenseID);
        }
        public bool _UpdateActiveToTrue()
        {
            return clsLicenseData.UpdateActiveToTrue(this.LicenseID);
        }



    }
}
