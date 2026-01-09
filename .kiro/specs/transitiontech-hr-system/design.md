# Design Document

## Overview

The TransitionTECH HR System follows a modern three-tier architecture with a .NET 8 Web API backend, Vue 3 frontend, and SQL Server database. The system is designed for maintainability, scalability, and clear separation of concerns.

**Version:** 3.1 (Updated with Jordanian Social Security Laws)

**Technology Stack:**
- Backend: .NET 8 (ASP.NET Core Web API)
- Frontend: Vue 3 with Vite
- Database: SQL Server with Entity Framework Core
- State Management: Pinia
- HTTP Client: Axios
- Routing: Vue Router
- Authentication: JWT Bearer tokens

**Key Features (v3.1):**
- Jordanian Social Security compliance (7.5% employee, 14.25% employer)
- Advanced salary calculations with bonuses and deductions
- Late arrival deductions (2 hours = 1 day)
- Short leave tracking (4 hours monthly allowance)
- Auto-sync employees to salary table
- Comprehensive payroll engine

## Architecture

### High-Level Architecture

```
┌─────────────────┐         ┌──────────────────┐         ┌─────────────────┐
│   Vue 3 SPA     │ ◄─────► │  .NET 8 Web API  │ ◄─────► │  SQL Server DB  │
│  (Frontend)     │  HTTPS  │    (Backend)     │   EF    │   (Database)    │
└─────────────────┘  JSON   └──────────────────┘  Core   └─────────────────┘
```

### Backend Architecture (Layered)

```
TransitionTECH.Api (Presentation Layer)
├── Controllers/          # API endpoints
├── Middleware/          # Auth, error handling
└── Program.cs           # App configuration

TransitionTECH.Core (Domain Layer)
├── Models/              # Domain entities
└── DTOs/                # Data transfer objects

TransitionTECH.Infrastructure (Data Layer)
├── Data/                # DbContext
├── Services/            # Business logic
└── Migrations/          # EF migrations
```

### Frontend Architecture

```
transitiontech-ui/
├── src/
│   ├── components/      # Reusable UI components
│   ├── views/           # Page components
│   ├── store/           # Pinia state stores
│   ├── services/        # API service layer
│   ├── router/          # Vue Router config
│   ├── assets/          # Static assets (logo, images)
│   └── App.vue          # Root component
```

## Components and Interfaces

### Backend Components

#### 1. API Controllers

**AuthController**
- `POST /api/auth/login` - Authenticate user and return JWT token
- Validates credentials against User table
- Generates JWT with username and role claims

**EmployeesController**
- `GET /api/employees` - List all employees with department and attendance summary
- `GET /api/employees/{id}` - Get employee details with absent/late days
- `POST /api/employees` - Create new employee (HR Admin only)
- `PUT /api/employees/{id}` - Update employee (HR Admin only)
- `DELETE /api/employees/{id}` - Deactivate employee (HR Admin only)

**DepartmentsController**
- `GET /api/departments` - List all departments with employee count
- `GET /api/departments/{id}` - Get department details
- `GET /api/departments/{id}/employees` - Get all employees in department
- `POST /api/departments` - Create department (HR Admin only)
- `PUT /api/departments/{id}` - Update department (HR Admin only)
- `DELETE /api/departments/{id}` - Delete department (HR Admin only)

**AttendanceController**
- `GET /api/attendance?employeeId=&from=&to=` - Query attendance records
- `POST /api/attendance` - Log attendance (HR Admin/Manager)
- `PUT /api/attendance/{id}` - Update attendance (HR Admin/Manager)

**LeavesController**
- `GET /api/leaves?employeeId=` - Query leave requests
- `POST /api/leaves` - Create leave request (HR Admin)
- `PUT /api/leaves/{id}` - Update leave request (HR Admin)
- `DELETE /api/leaves/{id}` - Delete leave request (HR Admin)

**OvertimeController**
- `GET /api/overtime?employeeId=&from=&to=` - Query overtime records
- `POST /api/overtime` - Create overtime entry (HR Admin/Manager)
- `PUT /api/overtime/{id}` - Update overtime entry (HR Admin/Manager)

**PayrollController**
- `GET /api/payroll/preview?month=YYYY-MM` - Calculate payroll for month
- `GET /api/payroll/export?month=YYYY-MM` - Export payroll as CSV
- `GET /api/payroll/{employeeId}?month=YYYY-MM` - Get salary details for specific employee

**BonusController** (NEW in v3.1)
- `GET /api/bonus?employeeId=&month=` - Query bonuses
- `POST /api/bonus` - Add bonus to employee (HR Admin only)
- `PUT /api/bonus/{id}` - Update bonus (HR Admin only)
- `DELETE /api/bonus/{id}` - Delete bonus (HR Admin only)

**DeductionController** (NEW in v3.1)
- `GET /api/deduction?employeeId=&month=` - Query deductions
- `POST /api/deduction` - Add deduction to employee (HR Admin only)
- `PUT /api/deduction/{id}` - Update deduction (HR Admin only)
- `DELETE /api/deduction/{id}` - Delete deduction (HR Admin only)

#### 2. Services

**PayrollService** (UPDATED in v3.1)
- `CalculatePayroll(month)` - Computes payroll for all active employees using Jordanian formulas
  - Calculates hourly rate: baseSalary / 30 / 8 (30 days per month)
  - Calculates employee social security: baseSalary * 0.075 (7.5%)
  - Calculates employer social security: baseSalary * 0.1425 (14.25%)
  - Sums regular overtime hours and applies 125% rate
  - Sums holiday overtime hours and applies 150% rate
  - Calculates absence deduction: (baseSalary / 30) * absenceDays
  - Calculates late deduction: (totalLateHours / 2) * (baseSalary / 30)
  - Calculates short leave deduction: (extraShortLeaveHours / 2) * (baseSalary / 30)
  - Sums all bonuses for the month
  - Sums all manual deductions for the month
  - Calculates net salary: baseSalary - employeeSS - absences - lates - shortLeaves - deductions + bonuses + overtimeNormal + overtimeHoliday
  - Returns list of PayrollItemDto

**SocialSecurityService** (NEW in v3.1)
- `CalculateEmployeeContribution(baseSalary)` - Returns 7.5% of base salary
- `CalculateEmployerContribution(baseSalary, isHazardous)` - Returns 14.25% (or 15.25% for hazardous jobs)
- `GetTotalContribution(baseSalary, isHazardous)` - Returns total SS contribution

#### 3. Authentication & Authorization

**JWT Configuration**
- Token expiration: 8 hours
- Claims: Username, Role
- Signing algorithm: HMAC-SHA256
- Stored in appsettings.json (Key, Issuer, Audience)

**Authorization Policies**
- HR Admin: Full access to all endpoints
- Manager: Read access + attendance/overtime management
- Employee: Read-only access to own profile
- Payroll Officer: Read access + payroll preview/export

### Frontend Components

#### 1. Views (Pages)

**LoginView.vue**
- Login form with username/password
- Calls AuthService.login()
- Stores JWT token in localStorage
- Redirects to dashboard on success

**DashboardView.vue**
- Displays summary cards: total employees, departments, pending leaves
- Quick navigation to main modules

**EmployeesView.vue**
- Data table with columns: ID, Name, Email, Role, Department, Actions
- Search and filter functionality
- Click name → navigate to employee detail
- "Add Employee" button (HR Admin only)

**EmployeeDetailView.vue**
- Employee profile with photo placeholder
- Personal Information section
- Job Information section
- Attendance Summary: Absent Days, Late Days
- Edit Profile and Deactivate buttons (HR Admin only)

**EmployeeFormView.vue**
- Form for creating/editing employees
- Fields: First Name, Last Name, Email, Phone, Address, Department, Role, Start Date, Salary
- Validation for required fields

**DepartmentsView.vue**
- Data table with columns: ID, Department Name, Manager, Date of Join, Actions
- Click department name → navigate to department employees
- "Add Department" button (HR Admin only)

**DepartmentEmployeesView.vue**
- Shows all employees in selected department
- Same table format as EmployeesView
- Breadcrumb navigation back to departments

**AttendanceView.vue**
- Date range picker
- Employee selector
- Attendance log table
- "Log Attendance" button (HR Admin/Manager)

**SalaryView.vue** (UPDATED in v3.1)
- Month selector (YYYY-MM format)
- "Calculate" button to preview payroll
- Data table showing payroll items with new columns:
  - Employee Name
  - Base Salary
  - Employee SS (7.5%)
  - Employer SS (14.25%)
  - Regular OT Hours
  - Holiday OT Hours
  - OT 125% Amount
  - OT 150% Amount
  - Absence Deduction
  - Late Deduction
  - Short Leave Deduction
  - Bonuses
  - Manual Deductions
  - Net Salary
- "Export CSV" button
- Click employee row to see detailed salary breakdown

**EmployeeSalaryDetailView.vue** (NEW in v3.1)
- Shows detailed salary breakdown for one employee
- Displays all calculation steps
- "Add Bonus" button
- "Add Deduction" button
- List of bonuses with edit/delete actions
- List of deductions with edit/delete actions
- Real-time net salary recalculation

**SettingsView.vue**
- User management (future)
- Company profile settings (future)

#### 2. Components

**Sidebar.vue**
- Company logo at top
- Navigation menu items
- User profile section at bottom
- Logout button

**Header.vue**
- Search bar
- Current date/time display
- Notification icon
- Mail icon

**DataTable.vue**
- Reusable table component
- Props: columns, data, actions
- Pagination support
- Sort functionality

**Modal.vue**
- Reusable modal dialog
- Props: title, visible, width
- Slots for content and footer

#### 3. Stores (Pinia)

**authStore**
- State: user, token, isAuthenticated
- Actions: login(), logout(), checkAuth()
- Getters: currentUser, userRole

**employeeStore**
- State: employees, currentEmployee, loading
- Actions: fetchEmployees(), fetchEmployee(id), createEmployee(), updateEmployee(), deleteEmployee()

**departmentStore**
- State: departments, currentDepartment, loading
- Actions: fetchDepartments(), fetchDepartment(id), createDepartment(), updateDepartment(), deleteDepartment()

**attendanceStore**
- State: attendances, loading
- Actions: fetchAttendances(filters), createAttendance(), updateAttendance()

**payrollStore** (UPDATED in v3.1)
- State: payrollItems, currentEmployeeSalary, loading
- Actions: calculatePayroll(month), exportPayroll(month), getEmployeeSalary(employeeId, month)

**bonusStore** (NEW in v3.1)
- State: bonuses, loading
- Actions: fetchBonuses(filters), createBonus(), updateBonus(), deleteBonus()

**deductionStore** (NEW in v3.1)
- State: deductions, loading
- Actions: fetchDeductions(filters), createDeduction(), updateDeduction(), deleteDeduction()

#### 4. Services (API Layer)

**apiClient.js**
- Axios instance with base URL
- Request interceptor: adds JWT token to headers
- Response interceptor: handles 401/403 errors

**authService.js**
- login(username, password)
- logout()

**employeeService.js**
- getAll(), getById(id), create(data), update(id, data), delete(id)

**departmentService.js**
- getAll(), getById(id), getEmployees(id), create(data), update(id, data), delete(id)

**attendanceService.js**
- getAll(filters), create(data), update(id, data)

**payrollService.js** (UPDATED in v3.1)
- preview(month), export(month), getEmployeeSalary(employeeId, month)

**bonusService.js** (NEW in v3.1)
- getAll(filters), create(data), update(id, data), delete(id)

**deductionService.js** (NEW in v3.1)
- getAll(filters), create(data), update(id, data), delete(id)

## Data Models

### Database Schema

**Employee** (UPDATED in v3.1)
```
Id: int (PK)
FirstName: string (required, max 100)
LastName: string (required, max 100)
Email: string (required, max 200, unique)
Role: string (required)
DepartmentId: int? (FK to Department)
SalaryBase: decimal(18,2)
StartDate: datetime
Status: string (default "Active")
PhoneNumber: string?
Address1: string?
Address2: string?
SocialSecurityEnabled: bool (default true) -- NEW in v3.1
IsHazardousJob: bool (default false) -- NEW in v3.1
ShortLeaveAllowanceHours: int (default 4) -- NEW in v3.1
```

**Department**
```
Id: int (PK)
Name: string (required, max 200)
Manager: string?
CreatedAt: datetime (default UTC now)
```

**Attendance** (UPDATED in v3.1)
```
Id: int (PK)
EmployeeId: int (FK to Employee, cascade delete)
Date: datetime
CheckIn: datetime?
CheckOut: datetime?
Status: string (Present/Absent/Late/Holiday)
LateMinutes: int
LateHours: decimal(18,2) -- NEW: calculated as LateMinutes / 60
ApprovedBy: string?
```

**Leave** (UPDATED in v3.1)
```
Id: int (PK)
EmployeeId: int (FK to Employee, cascade delete)
Type: string (Annual/Sick/Maternity/Training/Hajj/Compassionate/Marriage/Unpaid/ShortLeave)
StartDate: datetime
EndDate: datetime
Hours: decimal(18,2)? -- NEW: for short leaves (in hours)
ApprovedBy: string?
Notes: string?
```

**Overtime**
```
Id: int (PK)
EmployeeId: int (FK to Employee, cascade delete)
Date: datetime
Hours: decimal(18,2)
Type: string (Regular/Holiday)
ApprovedBy: string?
```

**User**
```
Id: int (PK)
Username: string (required, max 100, unique)
PasswordHash: string (required)
Role: string (HRAdmin/Manager/Employee/PayrollOfficer)
EmployeeId: int?
```

### DTOs

**EmployeeDto**
- Includes calculated fields: FullName, DepartmentName, AbsentDays, LateDays
- Used for GET responses

**CreateEmployeeDto**
- Subset of fields for POST/PUT requests
- Excludes calculated and system-managed fields

**PayrollItemDto**
- Computed payroll data for display and export
- Not persisted to database

## Error Handling

### Backend Error Handling

**Global Exception Middleware**
- Catches unhandled exceptions
- Returns standardized error response:
  ```json
  {
    "error": "Error message",
    "statusCode": 500
  }
  ```

**Validation Errors**
- Model validation returns 400 Bad Request
- Includes field-level error messages

**Authorization Errors**
- 401 Unauthorized: Missing or invalid token
- 403 Forbidden: Insufficient permissions

**Not Found Errors**
- 404 Not Found: Resource doesn't exist

### Frontend Error Handling

**API Error Interceptor**
- 401: Redirect to login, clear token
- 403: Show "Access Denied" toast
- 404: Show "Not Found" toast
- 500: Show "Server Error" toast

**Form Validation**
- Client-side validation before API call
- Display inline error messages
- Disable submit button until valid

## Testing Strategy

### Backend Testing

**Unit Tests** (Optional)
- Test PayrollService calculations
- Test business logic in isolation
- Mock DbContext dependencies

**Integration Tests** (Optional)
- Test API endpoints with test database
- Verify authentication and authorization
- Test CRUD operations end-to-end

**Manual Testing**
- Use Swagger UI for API testing
- Verify all endpoints return correct data
- Test role-based access control

### Frontend Testing

**Component Tests** (Optional)
- Test individual Vue components
- Mock API responses
- Verify UI interactions

**E2E Tests** (Optional)
- Test complete user workflows
- Login → Navigate → CRUD operations
- Use Playwright or Cypress

**Manual Testing**
- Test all views and navigation
- Verify data displays correctly
- Test responsive design

### Test Data

**Seed Data**
- 4 users (one per role)
- 10 departments
- 80 employees across departments
- Random attendance records (last 3 months)
- Sample overtime and leave records

## Security Considerations

1. **Password Storage**: Use BCrypt for hashing (cost factor 11)
2. **JWT Security**: Use strong secret key (min 32 characters)
3. **HTTPS Only**: Enforce HTTPS in production
4. **CORS Policy**: Restrict to frontend origin only
5. **SQL Injection**: Use parameterized queries (EF Core handles this)
6. **XSS Protection**: Vue 3 escapes output by default
7. **Input Validation**: Validate all inputs on backend
8. **Rate Limiting**: Consider adding rate limiting middleware (future)

## Performance Considerations

1. **Database Indexing**
   - Index on Employee.Email (unique)
   - Index on User.Username (unique)
   - Index on Attendance.EmployeeId, Attendance.Date

2. **Pagination**
   - Implement server-side pagination for large datasets
   - Default page size: 20 records

3. **Lazy Loading**
   - Use EF Core Include() for related data
   - Avoid N+1 query problems

4. **Caching** (Future)
   - Cache department list (rarely changes)
   - Cache user roles after login

5. **Frontend Optimization**
   - Code splitting by route
   - Lazy load components
   - Optimize bundle size with Vite

## Deployment Strategy

### Development Environment
- Backend: `dotnet run` on localhost:5000
- Frontend: `npm run dev` on localhost:5173
- Database: Local SQL Server or SQL Server Express

### Production Environment
- Backend: Deploy to IIS or Azure App Service
- Frontend: Build static files, deploy to CDN or web server
- Database: Azure SQL Database or on-premise SQL Server
- Environment variables for connection strings and JWT secrets

### Configuration Management
- Backend: appsettings.json (Development) + appsettings.Production.json
- Frontend: .env.development + .env.production
- Never commit secrets to source control

**Salary** (NEW in v3.1)
```
Id: int (PK)
EmployeeId: int (FK to Employee)
Month: string (YYYY-MM format)
Year: int
BaseSalary: decimal(18,2)
EmployeeSocialSecurity: decimal(18,2)
EmployerSocialSecurity: decimal(18,2)
OvertimeNormalHours: decimal(18,2)
OvertimeHolidayHours: decimal(18,2)
OvertimeNormalAmount: decimal(18,2)
OvertimeHolidayAmount: decimal(18,2)
AbsenceDays: int
AbsenceDeduction: decimal(18,2)
LateHours: decimal(18,2)
LateDeduction: decimal(18,2)
ShortLeaveHours: decimal(18,2)
ShortLeaveDeduction: decimal(18,2)
TotalBonuses: decimal(18,2)
TotalDeductions: decimal(18,2)
NetSalary: decimal(18,2)
CalculatedAt: datetime
```

**Bonus** (NEW in v3.1)
```
Id: int (PK)
EmployeeId: int (FK to Employee, cascade delete)
Amount: decimal(18,2)
Reason: string (required, max 500)
Date: datetime
Month: string (YYYY-MM format)
CreatedBy: string
CreatedAt: datetime
```

**Deduction** (NEW in v3.1)
```
Id: int (PK)
EmployeeId: int (FK to Employee, cascade delete)
Amount: decimal(18,2)
Type: string (required, max 200)
Reason: string? (max 500)
Date: datetime
Month: string (YYYY-MM format)
CreatedBy: string
CreatedAt: datetime
```
