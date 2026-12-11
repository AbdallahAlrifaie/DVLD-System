using DVLD_BuisnessLayer;
using System;
using System.Data;

public class clsInternationalLicense
{
    public enum enMode { AddNew = 0, Update = 1 }
    public enMode Mode = enMode.AddNew;

    public int InternationalLicenseID { get; set; }
    public int ApplicationID { get; set; }
    public clsApplication ApplicationInfo;
    public int DriverID { get; set; }
    public clsDriver DriverInfo;
    public int IssuedUsingLocalLicenseID { get; set; }
    public clsLicense LicenseInfo;
    public DateTime IssueDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public bool IsActive { get; set; }
    public int CreatedByUserID { get; set; }
    public clsUsers UserInfo;

    // كونستركتر عادي (وضع الإضافة)
    public clsInternationalLicense()
    {
        this.InternationalLicenseID = -1;
        this.ApplicationID = -1;
        this.DriverID = -1;
        this.IssuedUsingLocalLicenseID = -1;
        this.IssueDate = DateTime.Now;
        this.ExpirationDate = DateTime.Now;
        this.IsActive = true;
        this.CreatedByUserID = -1;

        Mode = enMode.AddNew;
    }

    // كونستركتر بالمتغيرات (وضع التحديث)
    private clsInternationalLicense(int InternationalLicenseID, int ApplicationID, int DriverID,
        int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate,
        bool IsActive, int CreatedByUserID)
    {
        this.InternationalLicenseID = InternationalLicenseID;
        this.ApplicationID = ApplicationID;
        ApplicationInfo = clsApplication._FindBaseApplication(ApplicationID);
        this.DriverID = DriverID;
        DriverInfo = clsDriver.FindByDriverID(DriverID);
        this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
        this.LicenseInfo = clsLicense.FindByLicenseID(IssuedUsingLocalLicenseID);
        this.IssueDate = IssueDate;
        this.ExpirationDate = ExpirationDate;
        this.IsActive = IsActive;
        this.CreatedByUserID = CreatedByUserID;
        this.UserInfo = clsUsers._FindByUserId(CreatedByUserID);

        Mode = enMode.Update;
    }

    private bool _AddNewInternationalLicense()
    {


        this.InternationalLicenseID = clsInternationalLicenseData.AddNewInternationalLicense(
            this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID,
            this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);

        return (this.InternationalLicenseID != -1);
    }

    private bool _UpdateInternationalLicense()
    {
        return clsInternationalLicenseData.UpdateInternationalLicense(
            this.InternationalLicenseID, this.ApplicationID, this.DriverID,
            this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate,
            this.IsActive, this.CreatedByUserID);
    }

    public bool Save()
    {
        switch (Mode)
        {
            case enMode.AddNew:
                if (_AddNewInternationalLicense())
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;

            case enMode.Update:
                return _UpdateInternationalLicense();
        }
        return false;
    }

    public static clsInternationalLicense Find(int InternationalLicenseID)
    {
        int ApplicationID = -1, DriverID = -1, IssuedUsingLocalLicenseID = -1, CreatedByUserID = -1;
        DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
        bool IsActive = true;

        if (clsInternationalLicenseData.GetInternationalLicenseInfoByID(InternationalLicenseID,
            ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID,
            ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID))
        {
            return new clsInternationalLicense(InternationalLicenseID, ApplicationID, DriverID,
                IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID);
        }
        else
            return null;
    }

    public static DataTable GetAllInternationalLicenses()
    {
        return clsInternationalLicenseData.GetAllInternationalLicenses();
    }

    public static DataTable GetDriverInternationalLicenses(int DriverID)
    {
        return clsInternationalLicenseData.GetDriverInternationalLicenses(DriverID);
    }

    public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
    {
        return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(DriverID);
    }


    public static int IssueInternationalLicense(clsLicense LocalLicense)
    {
        // 1. الطلب
        clsApplication application = new clsApplication();

        application.ApplicantPersonID = LocalLicense.DriverInfo.PersonID;
        application.ApplicationDate = DateTime.Now;
        application.ApplicationTypeID = clsApplication.enApplicationType.NewInternationalLicense;
        application.ApplicationStatus = clsApplication.enApplicationStatus.Completed;
        application.LastStatusDate = DateTime.Now;
        application.PaidFees = Convert.ToDecimal(
            clsApplicationTypes._FindApplicationTypesByID((int)application.ApplicationTypeID).ApplicationFees);
        application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

        if (!application._Save())
            return -1;

        // 2. الرخصة الدولية
        clsInternationalLicense obj = new clsInternationalLicense();

        obj.ApplicationID = application.ApplicationID;
        obj.DriverID = LocalLicense.DriverID;
        obj.IssuedUsingLocalLicenseID = LocalLicense.LicenseID;
        obj.IssueDate = DateTime.Now;
        obj.ExpirationDate = DateTime.Now.AddYears(1);
        obj.IsActive = true;
        obj.CreatedByUserID = clsGlobal.CurrentUser.UserID;

        if (obj.Save())
            return obj.InternationalLicenseID;
        else
            return -1;
    }
}