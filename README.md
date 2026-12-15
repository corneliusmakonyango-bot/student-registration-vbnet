# Student Registration System (VB.NET & SQL Server)

A Windows Forms desktop application built with **VB.NET** and **Microsoft SQL Server** featuring user authentication and student record management.

## Features
* **User Login System:** Validates credentials against a SQL Server authentication database (`DB`).
* **Student Management:** Add, view, update, and manage student registration records (`kazikwisha` database).
* **SQL Server Integration:** Uses ADO.NET (`System.Data.SqlClient`) for database connectivity.

## Tech Stack
* **Language:** Visual Basic .NET (VB.NET)
* **Framework:** .NET Windows Forms
* **Database:** Microsoft SQL Server / SSMS

## Demo Login Credentials
Use these test credentials after setting up the database:
* **Username:** `admin`
* **Password:** `1234`

## How to Run Locally
1. **Prerequisites:** Install [Visual Studio](https://microsoft.com) (with the *.NET desktop development* workload) and [SQL Server Express / SSMS](https://microsoft.com).
2. **Restore the Databases:**
   * Open SQL Server Management Studio (SSMS) and connect to `localhost\SQLEXPRESS`.
   * Create two empty databases named `DB` and `kazikwisha`.
   * Open `DB_backup.sql` and click **Execute** to create the login table and demo user.
   * Open `kazikwisha_backup.sql` and click **Execute** to create the student records table.
3. **Update Connection String (if needed):**
   * Open `DB.vb` and verify the `Data Source` matches your local SQL Server instance name.
4. **Run the App:**
   * Open `MyInterface.slnx` in Visual Studio and press **F5** (or click **Start**).
