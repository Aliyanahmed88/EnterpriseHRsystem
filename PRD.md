# Product Requirements Document (PRD)
## EnterpriseHR System

---

### 1. Overview

EnterpriseHR System is a web-based Human Resources management tool that allows an organization to manage its departments and employees through a secure, role-restricted dashboard. It replaces manual/spreadsheet-based HR tracking with a centralized, permission-controlled system.

---

### 2. Objective

Provide a lightweight internal tool that lets HR staff:
- Maintain an accurate list of departments and employees
- Control who can view vs. edit HR data
- Let employees self-serve basic information about their own record

without requiring a large enterprise HRMS.

---

### 3. Target Users

| User Type | Description |
|---|---|
| **Admin** | System owner. Manages departments, employees, and controls who has Admin/HR Manager access. |
| **HR Manager** | Day-to-day HR staff. Manages departments and employee records. |
| **Employee** | General staff member. Can view company directory and their own profile only. |

---

### 4. User Roles & Permissions

| Capability | Admin | HR Manager | Employee |
|---|:---:|:---:|:---:|
| View department list | ✅ | ✅ | ✅ |
| Create / edit / delete department | ✅ | ✅ | ❌ |
| View employee list & details | ✅ | ✅ | ✅ |
| Create / edit / delete employee | ✅ | ✅ | ❌ |
| Search employees | ✅ | ✅ | ✅ |
| View dashboard stats | ✅ | ✅ | ✅ |
| View own HR profile | — | — | ✅ |
| Change another user's role | ✅ | ❌ | ❌ |
| Register a new login account | Public (self-service, defaults to Employee role) |

---

### 5. Functional Requirements

#### 5.1 Department Management
- FR1: Users with Admin/HR Manager role can create a department with Name, Code, Description, and Active status.
- FR2: All authenticated users can view the department list and detail page.
- FR3: Admin/HR Manager can edit or delete a department.
- FR4: Department name is required; code and description are optional.

#### 5.2 Employee Management
- FR5: Admin/HR Manager can add an employee with Name, Email, Phone, Address, Salary, Department, Joining Date, and Active status.
- FR6: Employee must be assigned to exactly one department.
- FR7: All authenticated users can view the employee list and detail page.
- FR8: Admin/HR Manager can edit or delete an employee.
- FR9: The employee list displays the associated department name.

#### 5.3 Search
- FR10: Users can search employees by name, email, or phone (partial match).
- FR11: Users can filter search results by department.
- FR12: Search and department filter can be combined.

#### 5.4 Dashboard
- FR13: Dashboard displays total departments, total employees, active employee count, and inactive employee count.
- FR14: Dashboard displays a per-department employee count breakdown.
- FR15: Dashboard provides quick-action shortcuts (Add Department, Add Employee, Search, View Departments).

#### 5.5 Authentication & Authorization
- FR16: Users can register an account with Full Name, Email, and Password.
- FR17: New registrations are automatically assigned the Employee role.
- FR18: Users can log in and log out.
- FR19: Unauthorized access to a restricted action redirects to an Access Denied page.
- FR20: Role changes apply immediately without requiring the affected user to log out and back in.

#### 5.6 User Management (Admin only)
- FR21: Admin can view a list of all registered users with their current role.
- FR22: Admin can change any user's role, except the protected default System Admin account.
- FR23: The system prevents demoting the last remaining Admin.
- FR24: The default System Admin (seeded account) can never be demoted or have its role changed, by anyone, including itself.

#### 5.7 Employee–Account Linking
- FR25: When a user registers with an email matching an existing Employee record (with no linked account), the system links them automatically.
- FR26: When Admin/HR Manager creates an Employee record with an email matching an existing user account, the system links them automatically.
- FR27: Admin can see which registered users are linked vs. not linked to an Employee record, and create a profile directly from that view.

#### 5.8 My Profile
- FR28: An Employee-role user can view their own linked Employee record (read-only).
- FR29: If no Employee record is linked yet, the user sees a message directing them to contact HR.

---

### 6. Non-Functional Requirements

- **NFR1 — Security:** Passwords are hashed via ASP.NET Core Identity; all write actions require anti-forgery tokens.
- **NFR2 — Responsiveness:** UI must be usable on mobile screens (collapsible sidebar, scrollable tables, non-overflowing layout).
- **NFR3 — Data Integrity:** Deleting a department does not orphan employee records silently (handled via FK constraints).
- **NFR4 — Usability:** Form validation errors are shown inline in plain language.
- **NFR5 — Performance:** Standard CRUD and search operations should return within normal request/response time for a single-organization dataset (not built for large-scale/multi-tenant load).

---

### 7. Out of Scope (Current Version)

- Attendance tracking
- Leave management
- Payroll processing
- Email notifications / password reset via email
- Reporting exports (PDF/Excel)
- Audit logging of changes
- Multi-organization / multi-tenant support

---

### 8. Future Enhancements (Backlog)

- Attendance and leave request modules
- Password reset via email
- Exportable reports (PDF/Excel)
- Audit trail for record changes
- Employee self-service edits (e.g., update phone/address, pending HR approval)

---

### 9. Assumptions & Constraints

- Single organization/tenant per deployment.
- Admin accounts are created only by promoting an existing registered user (no separate admin-only signup flow).
- HR Manager and Admin roles are considered system operators and are not expected to have an Employee profile.
