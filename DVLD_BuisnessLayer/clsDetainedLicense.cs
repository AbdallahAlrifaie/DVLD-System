using DVLD_BuisnessLayer;
using System;
using System.Data;
using System.Security.Cryptography;

public class clsDetainedLicense
{
    public enum enMode { AddNew = 0, Update = 1 }
    public enMode Mode = enMode.AddNew;

    public int DetainID { get; set; }
    public int LicenseID { get; set; }
    public clsLicense LicenseInfo;
    public DateTime DetainDate { get; set; }
    public decimal FineFees { get; set; }
    public int CreatedByUserID { get; set; }
    public clsUsers CreatedByUserInfo;
    public bool IsReleased { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int ReleasedByUserID { get; set; }
    public clsUsers ReleasedByUserInfo;
    public int ReleaseApplicationID { get; set; }

    // كونستركتر عادي (وضع الإضافة)
    public clsDetainedLicense()
    {
        this.DetainID = -1;
        this.LicenseID = -1;
        this.DetainDate = DateTime.Now;
        this.FineFees = 0;
        this.CreatedByUserID = -1;
        this.IsReleased = false;
        this.ReleaseDate = DateTime.MaxValue;
        this.ReleasedByUserID = -1;
        this.ReleaseApplicationID = -1;

        Mode = enMode.AddNew;
    }

    // كونستركتر بالمتغيرات (وضع التحديث)
    private clsDetainedLicense(int DetainID, int LicenseID, DateTime DetainDate,
        decimal FineFees, int CreatedByUserID, bool IsReleased, DateTime ReleaseDate,
        int ReleasedByUserID, int ReleaseApplicationID)
    {
        this.DetainID = DetainID;
        this.LicenseID = LicenseID;
        LicenseInfo = clsLicense.FindByLicenseID(LicenseID);
        this.DetainDate = DetainDate;
        this.FineFees = FineFees;
        this.CreatedByUserID = CreatedByUserID;
        CreatedByUserInfo = clsUsers._FindByUserId(CreatedByUserID);
        this.IsReleased = IsReleased;
        this.ReleaseDate = ReleaseDate;
        this.ReleasedByUserID = ReleasedByUserID;
        ReleasedByUserInfo = clsUsers._FindByUserId(ReleasedByUserID);   // null إذا لم يُفرج عنها بعد
        this.ReleaseApplicationID = ReleaseApplicationID;

        Mode = enMode.Update;
    }

    private bool _AddNewDetainedLicense()
    {
        this.DetainID = clsDetainedLicenseData.AddNewDetainedLicense(
            this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUserID);

        return (this.DetainID != -1);
    }

    private bool _UpdateDetainedLicense()
    {
        return clsDetainedLicenseData.UpdateDetainedLicense(
            this.DetainID, this.LicenseID, this.DetainDate, this.FineFees,
            this.CreatedByUserID, this.IsReleased, this.ReleaseDate,
            this.ReleasedByUserID, this.ReleaseApplicationID);
    }

    public bool Save()
    {
        switch (Mode)
        {
            case enMode.AddNew:
                if (_AddNewDetainedLicense())
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;

            case enMode.Update:
                return _UpdateDetainedLicense();
        }
        return false;
    }

    public static clsDetainedLicense FindByDetainID(int DetainID)
    {
        int LicenseID = -1, CreatedByUserID = -1, ReleasedByUserID = -1, ReleaseApplicationID = -1;
        DateTime DetainDate = DateTime.Now, ReleaseDate = DateTime.MaxValue;
        decimal FineFees = 0;
        bool IsReleased = false;

        if (clsDetainedLicenseData.GetDetainedLicenseInfoByID(DetainID, ref LicenseID,
            ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased,
            ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
        {
            return new clsDetainedLicense(DetainID, LicenseID, DetainDate, FineFees,
                CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
        }
        else
            return null;
    }

    public static clsDetainedLicense FindByLicenseID(int LicenseID)
    {
        int DetainID = -1, CreatedByUserID = -1, ReleasedByUserID = -1, ReleaseApplicationID = -1;
        DateTime DetainDate = DateTime.Now, ReleaseDate = DateTime.MaxValue;
        decimal FineFees = 0;
        bool IsReleased = false;

        if (clsDetainedLicenseData.GetDetainedLicenseInfoByLicenseID(LicenseID, ref DetainID,
            ref DetainDate, ref FineFees, ref CreatedByUserID, ref IsReleased,
            ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
        {
            return new clsDetainedLicense(DetainID, LicenseID, DetainDate, FineFees,
                CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
        }
        else
            return null;
    }

    public static DataTable _GetDetainedLicensesView()
    {
        return clsDetainedLicenseData.GetDetainedLicensesView();
    }

    public static bool IsLicenseDetained(int LicenseID)
    {
        return clsDetainedLicenseData.IsLicenseDetained(LicenseID);
    }


    public static int DetainLicense(int LicenseID, decimal FineFees)
    {
        clsDetainedLicense obj = new clsDetainedLicense();

        obj.LicenseID = LicenseID;
        obj.DetainDate = DateTime.Now;
        obj.FineFees = FineFees;
        obj.CreatedByUserID = clsGlobal.CurrentUser.UserID;

        if (obj.Save())
            return obj.DetainID;
        else
            return -1;
    }

    public static bool ReleaseDetainedLicense(int LicenseID, ref int ApplicationID)
    {
        clsDetainedLicense objDetainedLicense = clsDetainedLicense.FindByLicenseID(LicenseID);
        if (objDetainedLicense == null || objDetainedLicense.IsReleased)
            return false;

        clsLicense objLicense = clsLicense.FindByLicenseID(LicenseID);
        if (objLicense == null)
            return false;

        clsApplication application = new clsApplication();

        application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
        application.ApplicationTypeID = clsApplication.enApplicationType.ReleaseDetainedDrivingLicsense;
        application.ApplicationDate = DateTime.Now;
        application.LastStatusDate = DateTime.Now;
        application.ApplicantPersonID = objLicense.DriverInfo.PersonID;
        application.CreatedByUserID = clsGlobal.CurrentUser.UserID;
        application.PaidFees = Convert.ToDecimal(clsApplicationTypes._FindApplicationTypesByID((int)application.ApplicationTypeID).ApplicationFees);

        if (!application._Save())
            return false;

        ApplicationID = application.ApplicationID;

        return clsDetainedLicenseData.ReleaseDetainedLicense(
            objDetainedLicense.DetainID, clsGlobal.CurrentUser.UserID, application.ApplicationID);
    }
}



