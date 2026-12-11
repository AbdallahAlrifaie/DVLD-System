using System;
using System.Data;

public class clsTests
{
    public enum enMode { AddNew = 0, Update = 1 }
    public enMode Mode = enMode.AddNew;

    public int TestID { get; set; }
    public int TestAppointmentID { get; set; }
    public clsTestAppointment testAppointmentInfo;
    public bool TestResult { get; set; }
    public string Notes { get; set; }
    public int CreatedByUserID { get; set; }

    // كونستركتر عادي (وضع الإضافة)
    public clsTests()
    {
        this.TestID = -1;
        this.TestAppointmentID = -1;
        this.TestResult = false;
        this.Notes = "";
        this.CreatedByUserID = -1;

        Mode = enMode.AddNew;
    }

    // كونستركتر بالمتغيرات (وضع التحديث)
    private clsTests(int TestID, int TestAppointmentID, bool TestResult,
        string Notes, int CreatedByUserID)
    {
        this.TestID = TestID;
        this.TestAppointmentID = TestAppointmentID;
        this.testAppointmentInfo = clsTestAppointment.Find(TestAppointmentID);
        this.TestResult = TestResult;
        this.Notes = Notes;
        this.CreatedByUserID = CreatedByUserID;

        Mode = enMode.Update;
    }

    private bool _AddNewTest()
    {
        this.TestID = clsTestsData.AddNewTest(this.TestAppointmentID,
            this.TestResult, this.Notes, this.CreatedByUserID);

        return (this.TestID != -1);
    }

    private bool _UpdateTest()
    {
        return clsTestsData.UpdateTest(this.TestID, this.TestAppointmentID,
            this.TestResult, this.Notes, this.CreatedByUserID);
    }

    public bool Save()
    {
        switch (Mode)
        {
            case enMode.AddNew:
                if (_AddNewTest())
                {
                    Mode = enMode.Update;
                    return true;
                }
                return false;

            case enMode.Update:
                return _UpdateTest();
        }
        return false;
    }

    public static clsTests FindByTestID(int TestID)
    {
        int TestAppointmentID = -1, CreatedByUserID = -1;
        bool TestResult = false;
        string Notes = "";

        if (clsTestsData.GetTestInfoByTestID(TestID, ref TestAppointmentID,
            ref TestResult, ref Notes, ref CreatedByUserID))
        {
            return new clsTests(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
        }
        else
            return null;
    }

    public static clsTests FindByTestAppointmentID(int TestAppointmentID)
    {
        int TestID = -1, CreatedByUserID = -1;
        bool TestResult = false;
        string Notes = "";

        if (clsTestsData.GetTestInfoByAppointmentID(TestAppointmentID, ref TestID,
            ref TestResult, ref Notes, ref CreatedByUserID))
        {
            return new clsTests(TestID, TestAppointmentID, TestResult, Notes, CreatedByUserID);
        }
        else
            return null;
    }

    public static DataTable GetAllTests()
    {
        return clsTestsData.GetAllTests();
    }

    public static bool _IsTestExistByTestAppointmentID(int TestAppointmentID)
    {
        return clsTestsData.IsTestExistByTestAppointmentID(TestAppointmentID);
    }
}