# DVLD - Driving & Vehicle License Department
 
This is a personal educational project. It is not affiliated with or endorsed by any government.
A Windows desktop application for managing driving license services: applications, tests, licenses, drivers and users. Built with C# and Windows Forms on a three-layer architecture.

## Features

- **People:** add, edit, search and view personal records.
- **Users:** manage system users, change passwords and sign in with a "Remember me" option.
- **Local driving licenses:** create applications, schedule vision, written and street tests (including retakes), and issue licenses.
- **License services:** renew, replace a lost or damaged license, detain and release.
- **International licenses:** issue and list international driving licenses.
- **Drivers:** list drivers and view their license history.
- **Settings:** manage application types and test types, including their fees.

## Screenshots

Shown with sample data.

### Sign in
![Sign in](screenshots/login.png)

### Main window
![Main window](screenshots/main.png)

### People
![Manage people](screenshots/people.png)

### Local license applications
![Local driving license applications](screenshots/applications.png)

### License information
![Driving license information](screenshots/license-info.png)

### License renewal
![Renew license](screenshots/renew-license.png)

## Project structure

| Folder | Layer |
| --- | --- |
| `DVLD_Project` | Presentation (Windows Forms) |
| `DVLD_BuisnessLayer` | Business logic |
| `DVLD_DataAccessLayer` | Data access (ADO.NET, SQL Server) |

## Requirements

- Windows 10 or later
- Visual Studio 2022
- .NET Framework 4.8
- SQL Server with a database named `DVLD_DB`
- [FontAwesome.Sharp](https://www.nuget.org/packages/FontAwesome.Sharp/) 6.6.0 (restored by NuGet)

## Getting started

1. Clone the repository and open `DVLD_Project.sln` in Visual Studio.
2. Create the database by running `Database/DVLD_SeedData.sql` in SQL Server Management Studio. It creates `DVLD_DB` with its tables, views, lookup data and one administrator account.
3. Set your server name in `DVLD_DataAccessLayer/clsDataAccessSettings.cs`:

   ```csharp
   public static string ConnectionString = "Server=YOUR_SERVER;Database=DVLD_DB;Trusted_Connection=True;TrustServerCertificate=True;";
   ```

4. Update the `path` value used by "Remember me" in `DVLD_BuisnessLayer/clsGlobal.cs` to a folder that exists on your machine.
5. Set `DVLD_PresentationLayer` as the startup project, then build and run.

Sign in with the user name `User1`. Its starting password is in the `Users` insert near the end of the database script; change it after the first sign-in.

## Known limitations

- Passwords are stored as plain text, both in the database and in the "Remember me" file. Do not use real passwords.
