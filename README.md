# EnterpriseHR System

A role-based Human Resources management web application built with ASP.NET Core MVC. Manage departments, employees, and system users with a secure, permission-controlled dashboard.

---

## Features

- **Department Management** — Create, view, edit, and delete departments
- **Employee Management** — Full CRUD with department assignment, salary, contact details, and active/inactive status
- **Search** — Find employees by name, email, phone, or department
- **Dashboard** — Live stats (total departments, total/active/inactive employees), department breakdown, and quick actions
- **Authentication** — Secure login/registration powered by ASP.NET Core Identity
- **Role-Based Access Control** — Three roles with distinct permissions:
  - **Admin** — Full system access, manages user roles
  - **HR Manager** — Manages departments and employees
  - **Employee** — Read-only access, can view their own profile
- **User Management** — Admins can promote/demote users between roles from the UI
- **Protected System Admin** — The default admin account cannot be demoted or removed
- **Employee-Account Linking** — Registered users are automatically linked to their Employee record by email
- **My Profile** — Employees can view their own HR record
- **Responsive UI** — Sidebar navigation that collapses on mobile

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET) |
| ORM | Entity Framework Core |
| Database | SQL Server |
| Auth | ASP.NET Core Identity |
| Frontend | Razor Views, Bootstrap 5, custom CSS |
| Fonts | Sora (headings), Inter (body) — via Google Fonts |

---

## Prerequisites

- Visual Studio 2022 or later (or VS 2026)
- .NET SDK (matching the project's target framework)
- SQL Server (Express edition is sufficient) or LocalDB

---

## Getting Started

### 1. Clone / Open the Project

Open `EnterpriseHRsystem.sln` in Visual Studio.

### 2. Configure the Connection String

Open `appsettings.json` and update the `connect` key with your SQL Server instance:

```json
{
  "ConnectionStrings": {
    "connect": "Server=.\\SQLEXPRESS;Database=EnterpriseHRDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 3. Install NuGet Packages

Restore automatically on build, or run manually in the Package Manager Console:

```
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package Microsoft.EntityFrameworkCore.Design
Install-Package Microsoft.AspNetCore.Identity.EntityFrameworkCore
```

### 4. Apply Migrations

In the Package Manager Console:

```
Update-Database
```

This creates the database, all tables (Departments, Employees, Identity tables), and seeds:
- 5 default departments (Human Resources, Information Technology, Finance, Marketing, Sales)
- 3 roles (Admin, HRManager, Employee)
- 1 default Admin account

### 5. Run the Project

Press `F5` or `Ctrl+F5` in Visual Studio.

---

## Default Login (System Admin)

| Field | Value |
|---|---|
| Email | `admin@enterprisehr.com` |
| Password | `Admin@123` |

⚠️ This account is permanently protected and cannot be demoted from Admin. Change the password after first login if deploying beyond local/practice use.

---

## Roles & Permissions Summary

| Action | Admin | HR Manager | Employee |
|---|:---:|:---:|:---:|
| View departments / employees | ✅ | ✅ | ✅ |
| Add / edit / delete departments | ✅ | ✅ | ❌ |
| Add / edit / delete employees | ✅ | ✅ | ❌ |
| Search employees | ✅ | ✅ | ✅ |
| View own profile ("My Profile") | ❌* | ❌* | ✅ |
| Manage user roles | ✅ | ❌ | ❌ |

*Admin and HR Manager are system operators, not HR records, so they don't have an Employee profile by default.

---

## How New Employees Get Onboarded

1. The person registers an account (`/Account/Register`) → gets the **Employee** role automatically.
2. HR/Admin adds their full HR details via **Employees → Add New Employee**, using the same email.
3. The system automatically links the login account to the Employee record (matching works in either order — register-first or HR-first).
4. The employee can now see their details under **My Profile**.

---

## Project Structure (Key Folders)

```
Controllers/       → Department, Employee, Account, UserManagement, Profile, Home
Models/             → Department, Employee, ApplicationUser, AppDbContext, ViewModels
Views/              → Razor views per controller
wwwroot/css/        → EnterpriseHRsystem.css (main stylesheet)
Migrations/         → EF Core migrations
```

---

## Notes

- Changing a user's role takes effect immediately (no logout required) via `SecurityStampValidatorOptions.ValidationInterval = TimeSpan.Zero`.
- There must always be at least one Admin in the system — the last remaining Admin cannot be demoted.
