# StaySync Database Schema

## Overview

StaySync uses a single SQLite database file named `StaySync.db`, stored at `%AppData%\StaySync\`. The schema is created automatically by `DatabaseInitializer` on first application launch.

## Entity Relationship Diagram

```
Users (standalone)

Rooms ──< Tenants
Tenants ──< Payments
Tenants ──< Complaints
```

## Tables

### Users

| Column | Type | Constraints |
|--------|------|-------------|
| UserID | INTEGER | PRIMARY KEY AUTOINCREMENT |
| Username | TEXT | NOT NULL UNIQUE |
| PasswordHash | TEXT | NOT NULL |
| Role | TEXT | NOT NULL |

### Rooms

| Column | Type | Constraints |
|--------|------|-------------|
| RoomID | INTEGER | PRIMARY KEY AUTOINCREMENT |
| RoomNumber | TEXT | NOT NULL UNIQUE |
| Capacity | INTEGER | NOT NULL CHECK (Capacity > 0) |
| MonthlyRent | REAL | NOT NULL CHECK (MonthlyRent >= 0) |
| Status | TEXT | NOT NULL CHECK (Status IN ('Available', 'Occupied')) |

### Tenants

| Column | Type | Constraints |
|--------|------|-------------|
| TenantID | INTEGER | PRIMARY KEY AUTOINCREMENT |
| FullName | TEXT | NOT NULL |
| NICPassport | TEXT | NOT NULL UNIQUE |
| Phone | TEXT | NOT NULL |
| Address | TEXT | NOT NULL |
| RoomID | INTEGER | NOT NULL, FK → Rooms(RoomID) |
| RegistrationDate | TEXT | NOT NULL (yyyy-MM-dd) |

### Payments

| Column | Type | Constraints |
|--------|------|-------------|
| PaymentID | INTEGER | PRIMARY KEY AUTOINCREMENT |
| TenantID | INTEGER | NOT NULL, FK → Tenants(TenantID) |
| Amount | REAL | NOT NULL CHECK (Amount > 0) |
| PaymentDate | TEXT | NOT NULL (yyyy-MM-dd) |
| Status | TEXT | NOT NULL CHECK (Status IN ('Paid', 'Pending')) |

### Complaints

| Column | Type | Constraints |
|--------|------|-------------|
| ComplaintID | INTEGER | PRIMARY KEY AUTOINCREMENT |
| TenantID | INTEGER | NOT NULL, FK → Tenants(TenantID) |
| Description | TEXT | NOT NULL |
| DateSubmitted | TEXT | NOT NULL (yyyy-MM-dd) |
| Status | TEXT | NOT NULL CHECK (Status IN ('Pending', 'InProgress', 'Resolved')) |

## Seed Data

On first launch, the application seeds:

- 1 admin user (`admin` / `admin123`)
- 6 rooms (mix of Available and Occupied)
- 4 tenants assigned to rooms
- 6 payments (including current-month Paid entries for dashboard income)
- 4 complaints (mix of statuses)

## Foreign Key Enforcement

SQLite foreign keys are enabled via `PRAGMA foreign_keys = ON` on every connection.

## Reference SQL

See `Database/InitSchema.sql` for the full CREATE TABLE script.
