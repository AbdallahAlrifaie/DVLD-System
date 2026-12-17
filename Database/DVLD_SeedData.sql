/* =====================================================================
   DVLD_DB - sample data (static lookup tables are NOT touched:
   Countries, ApplicationTypes, LicenseClasses, TestTypes)
   Run once on a database that has the original user (User1 / person N1).
   Everything runs in one transaction: any error rolls everything back.
   ===================================================================== */
USE [DVLD_DB];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF OBJECT_ID('tempdb..#AP') IS NOT NULL DROP TABLE #AP;
IF OBJECT_ID('tempdb..#LD') IS NOT NULL DROP TABLE #LD;
IF OBJECT_ID('tempdb..#TA') IS NOT NULL DROP TABLE #TA;
IF OBJECT_ID('tempdb..#TS') IS NOT NULL DROP TABLE #TS;
IF OBJECT_ID('tempdb..#LI') IS NOT NULL DROP TABLE #LI;
IF OBJECT_ID('tempdb..#DT') IS NOT NULL DROP TABLE #DT;
IF OBJECT_ID('tempdb..#IN') IS NOT NULL DROP TABLE #IN;
IF OBJECT_ID('tempdb..#AppMap') IS NOT NULL DROP TABLE #AppMap;
IF OBJECT_ID('tempdb..#LicMap') IS NOT NULL DROP TABLE #LicMap;
IF OBJECT_ID('tempdb..#TaMap') IS NOT NULL DROP TABLE #TaMap;

CREATE TABLE #AP (Tag varchar(8) COLLATE DATABASE_DEFAULT, PersonNo nvarchar(20) COLLATE DATABASE_DEFAULT, TypeID int, AppDate datetime, Status tinyint, LastDate datetime, Fees smallmoney);
CREATE TABLE #LD (Tag varchar(8) COLLATE DATABASE_DEFAULT, ClassID int);
CREATE TABLE #TA (Tag varchar(8) COLLATE DATABASE_DEFAULT, LTag varchar(8) COLLATE DATABASE_DEFAULT, TestTypeID int, ApptDate smalldatetime, Fees smallmoney, Locked bit, RetakeTag varchar(8) COLLATE DATABASE_DEFAULT);
CREATE TABLE #TS (ATag varchar(8) COLLATE DATABASE_DEFAULT, Passed bit, Notes nvarchar(500) COLLATE DATABASE_DEFAULT);
CREATE TABLE #LI (Tag varchar(8) COLLATE DATABASE_DEFAULT, AppTag varchar(8) COLLATE DATABASE_DEFAULT, PersonNo nvarchar(20) COLLATE DATABASE_DEFAULT, ClassID int, IssueDate datetime, ExpDate datetime, Notes nvarchar(500) COLLATE DATABASE_DEFAULT, Fees smallmoney, Active bit, Reason tinyint);
CREATE TABLE #DT (LTag varchar(8) COLLATE DATABASE_DEFAULT, DetainDate smalldatetime, Fine smallmoney, Released bit, RelDate smalldatetime, RelAppTag varchar(8) COLLATE DATABASE_DEFAULT);
CREATE TABLE #IN (AppTag varchar(8) COLLATE DATABASE_DEFAULT, PersonNo nvarchar(20) COLLATE DATABASE_DEFAULT, LTag varchar(8) COLLATE DATABASE_DEFAULT, IssueDate smalldatetime, ExpDate smalldatetime, Active bit);
CREATE TABLE #AppMap (Tag varchar(8) COLLATE DATABASE_DEFAULT, ApplicationID int);
CREATE TABLE #LicMap (Tag varchar(8) COLLATE DATABASE_DEFAULT, LicenseID int);
CREATE TABLE #TaMap (Tag varchar(8) COLLATE DATABASE_DEFAULT, TestAppointmentID int);

BEGIN TRY
BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM dbo.People WHERE NationalNo = N'N1')
    THROW 50001, 'Person N1 (the original person) was not found.', 1;
IF EXISTS (SELECT 1 FROM dbo.People WHERE NationalNo = N'N2')
    THROW 50002, 'Sample data already exists (person N2 found). Script stopped.', 1;

DECLARE @Admin int = (SELECT UserID FROM dbo.Users WHERE UserName = N'User1');
IF @Admin IS NULL THROW 50003, 'User1 was not found.', 1;

-- ================= People (9 new + the existing one = 10) =================
INSERT INTO dbo.People (NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath)
SELECT v.NationalNo, v.FirstName, v.SecondName, v.ThirdName, v.LastName, v.DOB, v.Gendor, v.Address, v.Phone, v.Email,
       (SELECT TOP 1 CountryID FROM dbo.Countries WHERE CountryName = v.Country), NULL
FROM (VALUES
  (N'N2', N'Ahmad', N'Khaled', N'Yousef', N'Haddad', CONVERT(datetime,'1994-03-12T00:00:00',126), 1, N'Damascus - Mazzeh', N'0944112233', N'ahmad.haddad@example.com', N'Syria'),
  (N'N3', N'Sara', N'Ali', N'Nasser', N'Khoury', CONVERT(datetime,'1997-08-25T00:00:00',126), 0, N'Aleppo - Al Aziziyah', N'0955223344', N'sara.khoury@example.com', N'Syria'),
  (N'N4', N'Omar', N'Samir', N'Fadi', N'Mansour', CONVERT(datetime,'1990-11-02T00:00:00',126), 1, N'Beirut - Hamra', N'0961334455', N'omar.mansour@example.com', N'Lebanon'),
  (N'N5', N'Lina', N'Hussein', N'Adel', N'Darwish', CONVERT(datetime,'1999-01-17T00:00:00',126), 0, N'Amman - Abdoun', N'0962445566', NULL, N'Jordan'),
  (N'N6', N'Mahmoud', N'Tarek', N'Ziad', N'Saleh', CONVERT(datetime,'1988-06-30T00:00:00',126), 1, N'Cairo - Nasr City', N'0201556677', N'mahmoud.saleh@example.com', N'Egypt'),
  (N'N7', N'Rania', N'Walid', N'Bassam', N'Nahas', CONVERT(datetime,'1993-09-09T00:00:00',126), 0, N'Homs - Al Waer', N'0933667788', N'rania.nahas@example.com', N'Syria'),
  (N'N8', N'Yazan', N'Majed', NULL, N'Ibrahim', CONVERT(datetime,'2000-04-21T00:00:00',126), 1, N'Riyadh - Al Olaya', N'0966778899', N'yazan.ibrahim@example.com', N'Saudi Arabia'),
  (N'N9', N'Hiba', N'Nabil', N'Kareem', N'Othman', CONVERT(datetime,'1995-12-05T00:00:00',126), 0, N'Baghdad - Karrada', N'0964889900', NULL, N'Iraq'),
  (N'N10', N'Karim', N'Fouad', N'Marwan', N'Sabbagh', CONVERT(datetime,'1986-02-14T00:00:00',126), 1, N'Istanbul - Fatih', N'0905990011', N'karim.sabbagh@example.com', N'Turkey')
) AS v(NationalNo, FirstName, SecondName, ThirdName, LastName, DOB, Gendor, Address, Phone, Email, Country);

-- ================= Users (9 new + User1 = 10) =================
INSERT INTO dbo.Users (PersonID, UserName, Password, IsActive)
SELECT p.PersonID, v.UserName, N'1234', v.IsActive
FROM (VALUES
  (N'N2', N'ahmad.h', 1),
  (N'N3', N'sara.k', 1),
  (N'N4', N'omar.m', 1),
  (N'N5', N'lina.d', 1),
  (N'N6', N'mahmoud.s', 1),
  (N'N7', N'rania.n', 1),
  (N'N8', N'yazan.i', 1),
  (N'N9', N'hiba.o', 0),
  (N'N10', N'karim.s', 1)
) AS v(NationalNo, UserName, IsActive)
JOIN dbo.People p ON p.NationalNo = v.NationalNo;

-- ================= plan tables (staging) =================
INSERT INTO #AP (Tag, PersonNo, TypeID, AppDate, Status, LastDate, Fees) VALUES
  (N'L01', N'N1', 1, '2025-02-03T09:00:00', 3, '2025-03-05T09:00:00', 15),
  (N'L02', N'N2', 1, '2022-03-16T09:00:00', 3, '2022-04-15T09:00:00', 15),
  (N'L03', N'N3', 1, '2020-05-16T09:00:00', 3, '2020-06-15T09:00:00', 15),
  (N'L04', N'N4', 1, '2021-08-02T09:00:00', 3, '2021-09-01T09:00:00', 15),
  (N'L05', N'N5', 1, '2022-12-21T09:00:00', 3, '2023-01-20T09:00:00', 15),
  (N'L06', N'N6', 1, '2019-04-10T09:00:00', 3, '2019-05-10T09:00:00', 15),
  (N'L07', N'N7', 1, '2023-10-03T09:00:00', 3, '2023-11-02T09:00:00', 15),
  (N'L08', N'N8', 1, '2024-05-19T09:00:00', 3, '2024-06-18T09:00:00', 15),
  (N'T08', N'N8', 7, '2024-06-10T09:00:00', 3, '2024-06-10T09:00:00', 5),
  (N'L09', N'N9', 1, '2024-09-05T09:00:00', 3, '2024-10-05T09:00:00', 15),
  (N'L10', N'N10', 1, '2018-02-10T09:00:00', 3, '2018-03-12T09:00:00', 15),
  (N'L11', N'N1', 1, '2026-11-20T09:00:00', 1, '2026-11-20T09:00:00', 15),
  (N'L12', N'N2', 1, '2026-10-05T09:00:00', 2, '2026-10-12T09:00:00', 15),
  (N'RN03', N'N3', 2, '2025-07-01T09:00:00', 3, '2025-07-01T09:00:00', 7),
  (N'RP06', N'N6', 3, '2024-08-14T09:00:00', 3, '2024-08-14T09:00:00', 10),
  (N'I01', N'N2', 6, '2023-01-10T09:00:00', 3, '2023-01-10T09:00:00', 51),
  (N'I02', N'N2', 6, '2024-02-01T09:00:00', 3, '2024-02-01T09:00:00', 51),
  (N'I03', N'N2', 6, '2025-03-01T09:00:00', 3, '2025-03-01T09:00:00', 51),
  (N'I04', N'N2', 6, '2026-06-01T09:00:00', 3, '2026-06-01T09:00:00', 51),
  (N'I05', N'N6', 6, '2022-07-01T09:00:00', 3, '2022-07-01T09:00:00', 51),
  (N'I06', N'N6', 6, '2025-09-01T09:00:00', 3, '2025-09-01T09:00:00', 51),
  (N'I07', N'N10', 6, '2019-02-10T09:00:00', 3, '2019-02-10T09:00:00', 51),
  (N'I08', N'N10', 6, '2026-10-01T09:00:00', 3, '2026-10-01T09:00:00', 51),
  (N'I09', N'N1', 6, '2026-08-01T09:00:00', 3, '2026-08-01T09:00:00', 51),
  (N'I10', N'N8', 6, '2026-09-01T09:00:00', 3, '2026-09-01T09:00:00', 51),
  (N'R01', N'N4', 5, '2022-03-15T09:00:00', 3, '2022-03-15T09:00:00', 15),
  (N'R02', N'N5', 5, '2023-06-04T09:00:00', 3, '2023-06-04T09:00:00', 15),
  (N'R03', N'N6', 5, '2020-09-20T09:00:00', 3, '2020-09-20T09:00:00', 15),
  (N'R04', N'N10', 5, '2019-01-22T09:00:00', 3, '2019-01-22T09:00:00', 15),
  (N'R05', N'N2', 5, '2023-08-07T09:00:00', 3, '2023-08-07T09:00:00', 15),
  (N'R06', N'N7', 5, '2024-05-13T09:00:00', 3, '2024-05-13T09:00:00', 15),
  (N'R07', N'N9', 5, '2025-02-10T09:00:00', 3, '2025-02-10T09:00:00', 15),
  (N'R08', N'N1', 5, '2025-11-05T09:00:00', 3, '2025-11-05T09:00:00', 15),
  (N'R09', N'N3', 5, '2026-02-16T09:00:00', 3, '2026-02-16T09:00:00', 15);

INSERT INTO #LD (Tag, ClassID) VALUES
  (N'L01', 3),
  (N'L02', 3),
  (N'L03', 1),
  (N'L04', 3),
  (N'L05', 2),
  (N'L06', 3),
  (N'L07', 4),
  (N'L08', 3),
  (N'L09', 5),
  (N'L10', 3),
  (N'L11', 2),
  (N'L12', 5);

INSERT INTO #TA (Tag, LTag, TestTypeID, ApptDate, Fees, Locked, RetakeTag) VALUES
  (N'A01', N'L01', 1, '2025-02-10T09:00:00', 10, 1, NULL),
  (N'A02', N'L01', 2, '2025-02-17T09:00:00', 20, 1, NULL),
  (N'A03', N'L01', 3, '2025-02-24T09:00:00', 35, 1, NULL),
  (N'A04', N'L02', 1, '2022-03-23T09:00:00', 10, 1, NULL),
  (N'A05', N'L02', 2, '2022-03-30T09:00:00', 20, 1, NULL),
  (N'A06', N'L02', 3, '2022-04-06T09:00:00', 35, 1, NULL),
  (N'A07', N'L03', 1, '2020-05-23T09:00:00', 10, 1, NULL),
  (N'A08', N'L03', 2, '2020-05-30T09:00:00', 20, 1, NULL),
  (N'A09', N'L03', 3, '2020-06-06T09:00:00', 35, 1, NULL),
  (N'A10', N'L04', 1, '2021-08-09T09:00:00', 10, 1, NULL),
  (N'A11', N'L04', 2, '2021-08-16T09:00:00', 20, 1, NULL),
  (N'A12', N'L04', 3, '2021-08-23T09:00:00', 35, 1, NULL),
  (N'A13', N'L05', 1, '2022-12-28T09:00:00', 10, 1, NULL),
  (N'A14', N'L05', 2, '2023-01-04T09:00:00', 20, 1, NULL),
  (N'A15', N'L05', 3, '2023-01-11T09:00:00', 35, 1, NULL),
  (N'A16', N'L06', 1, '2019-04-17T09:00:00', 10, 1, NULL),
  (N'A17', N'L06', 2, '2019-04-24T09:00:00', 20, 1, NULL),
  (N'A18', N'L06', 3, '2019-05-01T09:00:00', 35, 1, NULL),
  (N'A19', N'L07', 1, '2023-10-10T09:00:00', 10, 1, NULL),
  (N'A20', N'L07', 2, '2023-10-17T09:00:00', 20, 1, NULL),
  (N'A21', N'L07', 3, '2023-10-24T09:00:00', 35, 1, NULL),
  (N'A22', N'L08', 1, '2024-05-26T09:00:00', 10, 1, NULL),
  (N'A23', N'L08', 2, '2024-06-02T09:00:00', 20, 1, NULL),
  (N'A24', N'L08', 3, '2024-06-09T09:00:00', 35, 1, NULL),
  (N'A25', N'L08', 3, '2024-06-16T09:00:00', 35, 1, N'T08'),
  (N'A26', N'L09', 1, '2024-09-12T09:00:00', 10, 1, NULL),
  (N'A27', N'L09', 2, '2024-09-19T09:00:00', 20, 1, NULL),
  (N'A28', N'L09', 3, '2024-09-26T09:00:00', 35, 1, NULL),
  (N'A29', N'L10', 1, '2018-02-17T09:00:00', 10, 1, NULL),
  (N'A30', N'L10', 2, '2018-02-24T09:00:00', 20, 1, NULL),
  (N'A31', N'L10', 3, '2018-03-03T09:00:00', 35, 1, NULL),
  (N'A32', N'L11', 1, '2026-11-27T09:00:00', 10, 1, NULL),
  (N'A33', N'L11', 2, '2026-12-22T09:00:00', 20, 0, NULL),
  (N'A34', N'L12', 1, '2026-10-10T09:00:00', 10, 1, NULL);

INSERT INTO #TS (ATag, Passed, Notes) VALUES
  (N'A01', 1, N'Vision OK'),
  (N'A02', 1, N'Passed written test'),
  (N'A03', 1, N'Passed practical test'),
  (N'A04', 1, N'Vision OK'),
  (N'A05', 1, N'Passed written test'),
  (N'A06', 1, N'Passed practical test'),
  (N'A07', 1, N'Vision OK'),
  (N'A08', 1, N'Passed written test'),
  (N'A09', 1, N'Passed practical test'),
  (N'A10', 1, N'Vision OK'),
  (N'A11', 1, N'Passed written test'),
  (N'A12', 1, N'Passed practical test'),
  (N'A13', 1, N'Vision OK'),
  (N'A14', 1, N'Passed written test'),
  (N'A15', 1, N'Passed practical test'),
  (N'A16', 1, N'Vision OK'),
  (N'A17', 1, N'Passed written test'),
  (N'A18', 1, N'Passed practical test'),
  (N'A19', 1, N'Vision OK'),
  (N'A20', 1, N'Passed written test'),
  (N'A21', 1, N'Passed practical test'),
  (N'A22', 1, N'Vision OK'),
  (N'A23', 1, N'Passed written test'),
  (N'A24', 0, N'Failed - parking mistakes'),
  (N'A25', 1, N'Passed on retake'),
  (N'A26', 1, N'Vision OK'),
  (N'A27', 1, N'Passed written test'),
  (N'A28', 1, N'Passed practical test'),
  (N'A29', 1, N'Vision OK'),
  (N'A30', 1, N'Passed written test'),
  (N'A31', 1, N'Passed practical test'),
  (N'A32', 1, N'Vision OK'),
  (N'A34', 0, N'Failed vision test');

INSERT INTO #LI (Tag, AppTag, PersonNo, ClassID, IssueDate, ExpDate, Notes, Fees, Active, Reason) VALUES
  (N'LC01', N'L01', N'N1', 3, '2025-03-05T09:00:00', '2035-03-05T09:00:00', NULL, 20, 1, 1),
  (N'LC02', N'L02', N'N2', 3, '2022-04-15T09:00:00', '2032-04-15T09:00:00', N'First issue', 20, 1, 1),
  (N'LC03', N'L03', N'N3', 1, '2020-06-15T09:00:00', '2025-06-15T09:00:00', NULL, 15, 0, 1),
  (N'LC04', N'L04', N'N4', 3, '2021-09-01T09:00:00', '2031-09-01T09:00:00', N'First issue', 20, 1, 1),
  (N'LC05', N'L05', N'N5', 2, '2023-01-20T09:00:00', '2028-01-20T09:00:00', NULL, 30, 1, 1),
  (N'LC06', N'L06', N'N6', 3, '2019-05-10T09:00:00', '2029-05-10T09:00:00', N'First issue', 20, 0, 1),
  (N'LC07', N'L07', N'N7', 4, '2023-11-02T09:00:00', '2033-11-02T09:00:00', NULL, 200, 1, 1),
  (N'LC08', N'L08', N'N8', 3, '2024-06-18T09:00:00', '2034-06-18T09:00:00', N'First issue', 20, 1, 1),
  (N'LC09', N'L09', N'N9', 5, '2024-10-05T09:00:00', '2034-10-05T09:00:00', NULL, 50, 1, 1),
  (N'LC10', N'L10', N'N10', 3, '2018-03-12T09:00:00', '2028-03-12T09:00:00', N'First issue', 20, 1, 1),
  (N'LC11', N'RN03', N'N3', 1, '2025-07-01T09:00:00', '2030-07-01T09:00:00', N'Renewed after expiry', 15, 1, 2),
  (N'LC12', N'RP06', N'N6', 3, '2024-08-14T09:00:00', '2029-05-10T09:00:00', N'Replacement for lost license', 10, 1, 4);

INSERT INTO #DT (LTag, DetainDate, Fine, Released, RelDate, RelAppTag) VALUES
  (N'LC04', '2022-03-10T09:00:00', 150, 1, '2022-03-15T09:00:00', N'R01'),
  (N'LC05', '2023-06-01T09:00:00', 100, 1, '2023-06-04T09:00:00', N'R02'),
  (N'LC06', '2020-09-12T09:00:00', 200, 1, '2020-09-20T09:00:00', N'R03'),
  (N'LC10', '2019-01-20T09:00:00', 100, 1, '2019-01-22T09:00:00', N'R04'),
  (N'LC02', '2023-08-05T09:00:00', 150, 1, '2023-08-07T09:00:00', N'R05'),
  (N'LC07', '2024-05-11T09:00:00', 200, 1, '2024-05-13T09:00:00', N'R06'),
  (N'LC09', '2025-02-03T09:00:00', 100, 1, '2025-02-10T09:00:00', N'R07'),
  (N'LC01', '2025-11-02T09:00:00', 150, 1, '2025-11-05T09:00:00', N'R08'),
  (N'LC11', '2026-02-14T09:00:00', 200, 1, '2026-02-16T09:00:00', N'R09'),
  (N'LC04', '2026-12-01T09:00:00', 200, 0, NULL, NULL);

INSERT INTO #IN (AppTag, PersonNo, LTag, IssueDate, ExpDate, Active) VALUES
  (N'I01', N'N2', N'LC02', '2023-01-10T09:00:00', '2024-01-10T09:00:00', 0),
  (N'I02', N'N2', N'LC02', '2024-02-01T09:00:00', '2025-02-01T09:00:00', 0),
  (N'I03', N'N2', N'LC02', '2025-03-01T09:00:00', '2026-03-01T09:00:00', 0),
  (N'I04', N'N2', N'LC02', '2026-06-01T09:00:00', '2027-06-01T09:00:00', 1),
  (N'I05', N'N6', N'LC06', '2022-07-01T09:00:00', '2023-07-01T09:00:00', 0),
  (N'I06', N'N6', N'LC12', '2025-09-01T09:00:00', '2026-09-01T09:00:00', 0),
  (N'I07', N'N10', N'LC10', '2019-02-10T09:00:00', '2020-02-10T09:00:00', 0),
  (N'I08', N'N10', N'LC10', '2026-10-01T09:00:00', '2027-10-01T09:00:00', 1),
  (N'I09', N'N1', N'LC01', '2026-08-01T09:00:00', '2027-08-01T09:00:00', 1),
  (N'I10', N'N8', N'LC08', '2026-09-01T09:00:00', '2027-09-01T09:00:00', 1);

-- ================= Applications =================
MERGE dbo.Applications AS t
USING (SELECT a.Tag, p.PersonID, a.TypeID, a.AppDate, a.Status, a.LastDate, a.Fees
       FROM #AP a JOIN dbo.People p ON p.NationalNo = a.PersonNo) AS s
ON 1 = 0
WHEN NOT MATCHED THEN
    INSERT (ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
    VALUES (s.PersonID, s.AppDate, s.TypeID, s.Status, s.LastDate, s.Fees, @Admin)
    OUTPUT s.Tag, inserted.ApplicationID INTO #AppMap (Tag, ApplicationID);

-- ================= LocalDrivingLicenseApplications =================
INSERT INTO dbo.LocalDrivingLicenseApplications (ApplicationID, LicenseClassID)
SELECT m.ApplicationID, l.ClassID FROM #LD l JOIN #AppMap m ON m.Tag = l.Tag ORDER BY m.ApplicationID;

-- ================= Drivers (one per person who got a license) =================
INSERT INTO dbo.Drivers (PersonID, CreatedByUserID, CreatedDate)
SELECT p.PersonID, @Admin, MIN(l.IssueDate)
FROM #LI l JOIN dbo.People p ON p.NationalNo = l.PersonNo
GROUP BY p.PersonID;

-- ================= Licenses =================
MERGE dbo.Licenses AS t
USING (SELECT l.Tag, m.ApplicationID, d.DriverID, l.ClassID, l.IssueDate, l.ExpDate, l.Notes, l.Fees, l.Active, l.Reason
       FROM #LI l
       JOIN #AppMap m ON m.Tag = l.AppTag
       JOIN dbo.People p ON p.NationalNo = l.PersonNo
       JOIN dbo.Drivers d ON d.PersonID = p.PersonID) AS s
ON 1 = 0
WHEN NOT MATCHED THEN
    INSERT (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID)
    VALUES (s.ApplicationID, s.DriverID, s.ClassID, s.IssueDate, s.ExpDate, s.Notes, s.Fees, s.Active, s.Reason, @Admin)
    OUTPUT s.Tag, inserted.LicenseID INTO #LicMap (Tag, LicenseID);

-- ================= TestAppointments =================
MERGE dbo.TestAppointments AS t
USING (SELECT a.Tag, a.TestTypeID, ld.LocalDrivingLicenseApplicationID AS LdID, a.ApptDate, a.Fees, a.Locked, rm.ApplicationID AS RetakeAppID
       FROM #TA a
       JOIN #AppMap am ON am.Tag = a.LTag
       JOIN dbo.LocalDrivingLicenseApplications ld ON ld.ApplicationID = am.ApplicationID
       LEFT JOIN #AppMap rm ON rm.Tag = a.RetakeTag) AS s
ON 1 = 0
WHEN NOT MATCHED THEN
    INSERT (TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserID, IsLocked, RetakeTestApplicationID)
    VALUES (s.TestTypeID, s.LdID, s.ApptDate, s.Fees, @Admin, s.Locked, s.RetakeAppID)
    OUTPUT s.Tag, inserted.TestAppointmentID INTO #TaMap (Tag, TestAppointmentID);

-- ================= Tests =================
INSERT INTO dbo.Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID)
SELECT m.TestAppointmentID, s.Passed, s.Notes, @Admin
FROM #TS s JOIN #TaMap m ON m.Tag = s.ATag;

-- ================= DetainedLicenses =================
INSERT INTO dbo.DetainedLicenses (LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID)
SELECT lm.LicenseID, d.DetainDate, d.Fine, @Admin, d.Released, d.RelDate,
       CASE WHEN d.Released = 1 THEN @Admin END, rm.ApplicationID
FROM #DT d
JOIN #LicMap lm ON lm.Tag = d.LTag
LEFT JOIN #AppMap rm ON rm.Tag = d.RelAppTag;

-- ================= InternationalLicenses =================
INSERT INTO dbo.InternationalLicenses (ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID)
SELECT am.ApplicationID, dr.DriverID, lm.LicenseID, i.IssueDate, i.ExpDate, i.Active, @Admin
FROM #IN i
JOIN #AppMap am ON am.Tag = i.AppTag
JOIN dbo.People p ON p.NationalNo = i.PersonNo
JOIN dbo.Drivers dr ON dr.PersonID = p.PersonID
JOIN #LicMap lm ON lm.Tag = i.LTag;

COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

-- ================= row counts =================
SELECT 'People' AS TableName, COUNT(*) AS Rows FROM dbo.People
UNION ALL SELECT 'Users', COUNT(*) FROM dbo.Users
UNION ALL SELECT 'Drivers', COUNT(*) FROM dbo.Drivers
UNION ALL SELECT 'Applications', COUNT(*) FROM dbo.Applications
UNION ALL SELECT 'LocalDrivingLicenseApplications', COUNT(*) FROM dbo.LocalDrivingLicenseApplications
UNION ALL SELECT 'TestAppointments', COUNT(*) FROM dbo.TestAppointments
UNION ALL SELECT 'Tests', COUNT(*) FROM dbo.Tests
UNION ALL SELECT 'Licenses', COUNT(*) FROM dbo.Licenses
UNION ALL SELECT 'DetainedLicenses', COUNT(*) FROM dbo.DetainedLicenses
UNION ALL SELECT 'InternationalLicenses', COUNT(*) FROM dbo.InternationalLicenses;

DROP TABLE #AP, #LD, #TA, #TS, #LI, #DT, #IN, #AppMap, #LicMap, #TaMap;
