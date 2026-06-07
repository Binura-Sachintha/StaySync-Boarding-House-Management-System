# StaySync – Smart Boarding House Management System

## Project Overview

StaySync is a Windows Forms desktop application developed to simplify the management of boarding houses. The system provides a centralized platform for managing tenants, rooms, payments, complaints, reports, and administrative tasks through a user-friendly interface.

The application is built using C# and .NET 8 with SQLite as the local database engine. It follows a layered architecture to separate presentation, business logic, data access, and domain models.

---

## Features

### Authentication

* Secure administrator login
* Password masking
* Username and password management
* Session handling

### Dashboard

* Total tenants
* Total rooms
* Occupied rooms
* Available rooms
* Monthly income
* Pending complaints
* Occupancy chart
* Income chart
* Room occupancy heat map

### Tenant Management

* Add, edit, delete, and search tenants
* NIC validation
* Phone number validation
* Duplicate NIC prevention
* CSV import/export

### Room Management

* Add, edit, delete, and search rooms
* Room occupancy tracking

### Payment Management

* Record payments
* Update payment records
* Payment history management
* Payment status tracking

### Complaint Management

* Complaint registration and tracking
* Status management
* Search functionality

### Reports

* PDF reports
* CSV exports
* Printable reports

### Backup and Restore

* Database backup
* Database restoration

### Settings

* Application information
* Theme settings
* Account management
* Database information

---

## Technology Stack

| Component      | Technology           |
| -------------- | -------------------- |
| Language       | C#                   |
| Framework      | .NET 8 Windows Forms |
| Database       | SQLite               |
| Reporting      | QuestPDF             |
| CSV Processing | CsvHelper            |
| Charts         | LiveChartsCore       |
| Architecture   | Layered Architecture |

---

## Installation

### Prerequisites

* Windows 10 or Windows 11
* Visual Studio with .NET Desktop Development workload
* .NET 8 SDK

### Restore Packages

```powershell
dotnet restore
```

### Build

```powershell
dotnet build
```

### Run

```powershell
dotnet run --project StaySync.UI
```

Alternatively, open `StaySync.sln` in Visual Studio and run the application.

---

## First-Time Setup

On the first launch:

* The SQLite database is created automatically.
* Required tables are generated automatically.
* Sample data is inserted automatically.

### Default Login

| Username | Password |
| -------- | -------- |
| admin    | admin123 |

You can change the username and password later through:

```text
Settings → Account Settings
```

---

## Project Structure

```text
StaySync
│
├── StaySync.sln
├── Database
│   └── InitSchema.sql
│
├── docs
│   ├── Architecture.md
│   ├── DatabaseSchema.md
│   └── SetupGuide.md
│
├── StaySync.Common
├── StaySync.Models
├── StaySync.Data
├── StaySync.Services
└── StaySync.UI
```

---

## Documentation

Additional documentation is available in the `docs` folder:

* Architecture.md
* DatabaseSchema.md
* SetupGuide.md

---

## Screenshots

Recommended screenshots:

1. Login Screen
2. Dashboard
3. Tenant Management
4. Room Management
5. Payment Management
6. Complaint Management
7. Reports Module
8. Settings Page
9. Room Occupancy Heat Map

---

## Contributors

* Binura Sachintha
* Chamath Tharuka
* Yasandu Nimsana
* Nesandu Nimnada
---

## Libraries Used

* Microsoft.Data.Sqlite
* QuestPDF
* CsvHelper
* LiveChartsCore
