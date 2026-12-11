using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_BuisnessLayer
{
    public class clsApplication
    {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public enum enApplicationType
        {
            NewLocalDrivingLicenseService = 1, RenewDrivingLicenseService = 2,
            ReplacementforALostDrivingLicense = 3, ReplacementForADamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5,
            NewInternationalLicense = 6, RetakeTest = 7
        }

        public enum enApplicationStatus { New = 1, Cancelled = 2, Completed = 3 }


        public int ApplicationID { get; set; }
        public int ApplicantPersonID { get; set; }
        public clsPerson PersonInfo;
        public string FullName {  get; set; }
        public DateTime ApplicationDate { get; set; }
        public enApplicationType ApplicationTypeID { get; set; }
        public clsApplicationTypes ApplicationTypesInfo;
        public enApplicationStatus ApplicationStatus { get; set; }
        public DateTime LastStatusDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }
        public clsUsers UserInfo;


        public clsApplication()
        {
            this.ApplicationID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = enApplicationType.NewLocalDrivingLicenseService;
            this.ApplicationStatus = enApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }


        private clsApplication(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate,
       enApplicationType ApplicationTypeID, enApplicationStatus ApplicationStatus, DateTime LastStatusDate,
       decimal PaidFees, int CreatedByUserID)
        {
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.PersonInfo = clsPerson.Find(ApplicantPersonID);
            this.FullName= PersonInfo.FirstName + " " + PersonInfo.SecondName + " " + PersonInfo.ThirdName+ " "+ PersonInfo.LastName;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationTypesInfo = clsApplicationTypes._FindApplicationTypesByID((int)ApplicationTypeID);
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            UserInfo = clsUsers._FindByUserId(CreatedByUserID);

            Mode = enMode.Update;

        }




        private bool _AddNewApplication()
        {
            this.ApplicationID = clsApplicationData.AddNewApplication(
                this.ApplicantPersonID, this.ApplicationDate, (int)this.ApplicationTypeID,
                (byte)this.ApplicationStatus, this.LastStatusDate,
                this.PaidFees, this.CreatedByUserID);

            return (this.ApplicationID != -1);
        }

        private bool _UpdateApplication()
        {
            return clsApplicationData.UpdateApplication(
                this.ApplicationID, this.ApplicantPersonID, this.ApplicationDate,
                (int)this.ApplicationTypeID, (byte)this.ApplicationStatus,
                this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
        }

        public bool _Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplication())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateApplication();
            }
            return false;
        }

        public static clsApplication _FindBaseApplication(int ApplicationID)
        {
            int ApplicantPersonID = -1, CreatedByUserID = -1;
            DateTime ApplicationDate = DateTime.Now, LastStatusDate = DateTime.Now;
            byte ApplicationStatus = 1;
            decimal PaidFees = 0;
            int ApplicationTypeID = 0;

            if (clsApplicationData.GetApplicationInfoByID(ApplicationID, ref ApplicantPersonID,
                ref ApplicationDate, ref ApplicationTypeID, ref ApplicationStatus,
                ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
            {
                return new clsApplication(ApplicationID, ApplicantPersonID, ApplicationDate,
                    (enApplicationType)ApplicationTypeID, (enApplicationStatus)ApplicationStatus,
                    LastStatusDate, PaidFees, CreatedByUserID);
            }
            else
                return null;
        }

        public static DataTable _GetAllApplications()
        {
            return clsApplicationData.GetAllApplications();
        }

        public bool _DeleteApplication(int ApplicationID)
        {
            return clsApplicationData.DeleteApplication(ApplicationID);
        }

        public static bool _IsApplicationExist(int ApplicationID)
        {
            return clsApplicationData.IsApplicationExist(ApplicationID);
        }

        public static int _GetActiveApplicationID(int PersonID, enApplicationType ApplicationTypeID)
        {
            return clsApplicationData.GetActiveApplicationsId(PersonID, (int)ApplicationTypeID);
        }

        public static bool _DoesPersonHaveActiveApplication(int PersonID, enApplicationType ApplicationTypeID)
        {
            return clsApplicationData.DosePersonHaveActiveApplication(PersonID, (int)ApplicationTypeID);
        }

        public static int _GetActiveApplicationIDForLicenseClass(int PersonID,
            enApplicationType ApplicationTypeID, int LicenseClassID)
        {
            return clsApplicationData.GetActiveApplicationsIdForLicenseClass(PersonID,
                (int)ApplicationTypeID, LicenseClassID);
        }

        public static bool _SetStatusCancel(int ApplicationID)
        {
            return clsApplicationData.UpdateStatus(ApplicationID, (short)enApplicationStatus.Cancelled);
        }

        public static bool _SetStatusComplete(int ApplicationID)
        {
            return clsApplicationData.UpdateStatus(ApplicationID, (short)enApplicationStatus.Completed);
        }













    }
}
