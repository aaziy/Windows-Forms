# Windows Forms Admin Dashboard

A Visual Studio Windows Forms desktop application for managing core admin workflows in a simple business management interface.

## Features

- Admin dashboard shell
- Staff management screen
- Product management screen
- Separate reusable user controls for dashboard sections
- SQL Server-backed add staff workflow

## Project Structure

- `WindowsFormsApp1.sln` - Visual Studio solution
- `WindowsFormsApp1/Program.cs` - application entry point
- `WindowsFormsApp1/AdminMainForm.cs` - main admin window
- `WindowsFormsApp1/AddStaff.cs` - staff management user control
- `WindowsFormsApp1/AddProducts.cs` - product management user control
- `WindowsFormsApp1/AdminDashBoardForm.cs` - dashboard user control

## Requirements

- Visual Studio 2019 or later
- .NET Framework 4.7.2
- SQL Server Express or a compatible SQL Server instance for the staff insert workflow

## Run Locally

1. Open `WindowsFormsApp1.sln` in Visual Studio.
2. Restore any missing dependencies if prompted.
3. Build the solution.
4. Run the application from Visual Studio.

## Notes

- The project is organized around Windows Forms designer files and code-behind files.
- Build outputs and Visual Studio user files are ignored through `.gitignore`.
- The SQL connection string in the staff form should be updated to match your local database server before use.
