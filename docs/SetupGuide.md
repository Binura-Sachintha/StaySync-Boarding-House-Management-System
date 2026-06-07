# StaySync Setup Guide

## Step 1: Install Prerequisites

Install the following software:

* Visual Studio with .NET Desktop Development workload
* .NET 8 SDK

Verify the SDK installation:

```powershell
dotnet --version
```

The installed .NET SDK version should be displayed.

---

## Step 2: Open the Solution

1. Open the project folder.
2. Open `StaySync.sln` in Visual Studio.
3. Wait for NuGet package restoration to complete.

---

## Step 3: Restore NuGet Packages

If packages are not restored automatically:

```powershell
dotnet restore
```

### Required Packages

| Package                               | Project           |
| ------------------------------------- | ----------------- |
| Microsoft.Data.Sqlite                 | StaySync.Data     |
| QuestPDF                              | StaySync.Services |
| CsvHelper                             | StaySync.Services |
| LiveChartsCore.SkiaSharpView.WinForms | StaySync.UI       |

---

## Step 4: Set Startup Project

1. Open Solution Explorer.
2. Right-click **StaySync.UI**.
3. Select **Set as Startup Project**.

---

## Step 5: Build the Solution

```powershell
dotnet build
```

Or press:

```text
Ctrl + Shift + B
```

inside Visual Studio.

---

## Step 6: Run the Application

Run the application using:

```powershell
dotnet run --project StaySync.UI
```

Or press:

```text
F5
```

inside Visual Studio.

---

## First Login

Use the default administrator account:

| Username | Password |
| -------- | -------- |
| admin    | admin123 |

The username and password can be changed later through:

```text
Settings → Account Settings
```

---

## Automatic Database Creation

During the first launch:

* StaySync.db is created automatically.
* Required database tables are generated.
* Sample data is inserted automatically.

---

## Feature Verification

| Feature                  | Verification                           |
| ------------------------ | -------------------------------------- |
| Login                    | Test valid and invalid credentials     |
| Dashboard                | Verify KPI cards, charts, and heat map |
| Tenant NIC Validation    | Test valid and invalid NIC formats     |
| Phone Validation         | Test valid and invalid phone numbers   |
| Duplicate NIC Prevention | Attempt to add an existing NIC         |
| Reports                  | Generate PDF and CSV reports           |
| CSV Import               | Import tenant records                  |
| Backup                   | Create a database backup               |
| Restore                  | Restore a backup database              |
| Account Settings         | Update username and password           |

---

## WinForms Designer

All forms follow the standard WinForms Designer structure:

```text
FormName.cs
FormName.Designer.cs
FormName.resx
```

Forms can be opened directly in the Visual Studio Designer for drag-and-drop editing.

---

## Backup and Restore

### Create Backup

1. Open Settings.
2. Select Backup Database.
3. Choose a save location.

### Restore Backup

1. Open Settings.
2. Select Restore Database.
3. Choose a backup file.
4. Restart the application after restoration.

---

## Troubleshooting

### Database Locked

Ensure all running instances of StaySync are closed before performing restore operations.

### Designer Not Loading

* Rebuild the solution.
* Verify that Windows Forms support is installed.
* Ensure the startup project is set correctly.

### Build Errors

Run:

```powershell
dotnet restore
dotnet build
```

and verify that all required NuGet packages are installed.

---

## Deployment

Publish the application:

```powershell
dotnet publish StaySync.UI\StaySync.UI.csproj -c Release -r win-x64 --self-contained false
```

Published files will be available in the publish output folder.

The SQLite database will be created automatically for each user on first launch.
