# StaySync Architecture

## Layered Architecture

StaySync follows a clean layered architecture with strict separation of concerns.

```
┌─────────────────────────────────────────┐
│           StaySync.UI                   │
│  Forms, UserControls, Helpers           │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│         StaySync.Services               │
│  Business logic, validation, reports    │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│          StaySync.Data                  │
│  Repositories, DatabaseInitializer      │
└─────────────────┬───────────────────────┘
                  │
┌─────────────────▼───────────────────────┐
│    StaySync.Models + StaySync.Common    │
│  Entities, enums, utilities             │
└─────────────────────────────────────────┘
```

## Project Responsibilities

### StaySync.Models

Entity classes and enums: `User`, `Room`, `Tenant`, `Payment`, `Complaint`, `DashboardStats`, and status enums.

### StaySync.Common

Cross-cutting utilities:

- `ValidationHelper` – NIC and phone regex validation
- `PasswordHasher` – SHA256 salted password hashing
- `SessionManager` – Login session and remember-me persistence
- `ThemeManager` – Light/Dark WinForms theming
- `AppPaths` – Application data and database paths
- `OperationResult` – Standardized service response type

### StaySync.Data

- `DatabaseContext` – SQLite connection factory
- `DatabaseInitializer` – Schema creation and seed data
- Repositories – Parameterized CRUD and search for all entities

### StaySync.Services

| Service | Responsibility |
|---------|----------------|
| `AuthService` | Login and credential updates |
| `TenantService` | Tenant CRUD with NIC/phone/duplicate validation |
| `RoomService` | Room CRUD and occupancy status sync |
| `PaymentService` | Payment CRUD |
| `ComplaintService` | Complaint CRUD |
| `DashboardService` | Stats and chart data (shared income source) |
| `ReportService` | PDF and CSV report generation (QuestPDF, CsvHelper) |
| `ImportExportService` | Tenant CSV import and data export |
| `BackupService` | Database backup and restore |
| `ServiceContainer` | Singleton wiring and initialization |

### StaySync.UI

Windows Forms presentation layer using the Visual Studio Designer pattern:

- Each form has `.cs`, `.Designer.cs`, and `.resx`
- Business logic in code-behind only
- Control layout and event wiring in Designer files
- `FormNavigationHelper` embeds child forms in `MainForm`
- `RoomOccupancyHeatMapControl` provides dashboard heat map visualization

## Key Design Decisions

### Dashboard Income Consistency

`DashboardService.GetDashboardStats()` calls `GetMonthlyIncomeData()` and reads the current month's amount from that same list. The Monthly Income card and Income chart always display matching values.

### Room Status Synchronization

`TenantService` updates room status to `Occupied` when a tenant is assigned and `Available` when a room becomes vacant.

### Validation at Service Layer

NIC (`^(\d{9}[VX]|\d{12})$`) and phone (`^07\d{8}$`) validation is enforced in `TenantService` for both create and update operations.

### Security

Passwords are hashed with SHA256 and a random salt before storage. Plain-text passwords are never persisted.

## Data Flow Example (Login)

1. `LoginForm` collects credentials
2. `AuthService.Login()` validates input
3. `UserRepository.GetByUsername()` retrieves user
4. `PasswordHasher.VerifyPassword()` checks hash
5. `SessionManager` stores current user and optional remember-me
6. `MainForm` loads with sidebar navigation

## Dependency Direction

- UI → Services, Models, Common
- Services → Data, Models, Common
- Data → Models, Common
- Common → Models (for theme/session types)

No layer references UI. Repositories do not contain business rules.
