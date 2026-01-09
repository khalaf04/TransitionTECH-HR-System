# Implementation Plan

- [x] 1. Set up backend project structure and database





  - Create .NET 8 solution with three projects: Api, Core, and Infrastructure
  - Configure Entity Framework Core with SQL Server
  - Create all domain models (Employee, Department, Attendance, Leave, Overtime, User)
  - Configure DbContext with entity relationships and constraints
  - Create initial database migration
  - Add connection string to appsettings.json
  - _Requirements: 9.1, 9.2, 9.3, 9.4, 9.5, 9.6_

- [x] 2. Implement authentication and authorization





  - Install JWT and BCrypt NuGet packages
  - Create User model and seed initial users (HRAdmin, Manager, Employee, PayrollOfficer)
  - Implement AuthController with login endpoint
  - Configure JWT authentication in Program.cs
  - Add authorization attributes to controllers based on roles
  - _Requirements: 1.1, 1.2, 1.3, 1.4, 1.5_

- [x] 3. Create DTOs and API controllers




- [x] 3.1 Create all DTO classes


  - Write EmployeeDto and CreateEmployeeDto
  - Write DepartmentDto and CreateDepartmentDto
  - Write AttendanceDto and CreateAttendanceDto
  - Write LeaveDto and CreateLeaveDto
  - Write OvertimeDto and CreateOvertimeDto
  - Write PayrollItemDto
  - Write LoginDto and LoginResponseDto
  - _Requirements: 2.1, 2.2, 3.1, 4.1, 5.1, 6.1, 7.1_

- [x] 3.2 Implement EmployeesController

  - Create GET /api/employees endpoint with department and attendance data
  - Create GET /api/employees/{id} endpoint with absent/late days calculation
  - Create POST /api/employees endpoint with HR Admin authorization
  - Create PUT /api/employees/{id} endpoint with HR Admin authorization
  - Create DELETE /api/employees/{id} endpoint (soft delete to Inactive status)
  - _Requirements: 2.1, 2.2, 2.3, 2.4, 2.5, 2.6_


- [x] 3.3 Implement DepartmentsController

  - Create GET /api/departments endpoint with employee count
  - Create GET /api/departments/{id} endpoint
  - Create GET /api/departments/{id}/employees endpoint
  - Create POST /api/departments endpoint with HR Admin authorization
  - Create PUT /api/departments/{id} endpoint with HR Admin authorization
  - Create DELETE /api/departments/{id} endpoint with cascade handling
  - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5_


- [x] 3.4 Implement AttendanceController

  - Create GET /api/attendance endpoint with filtering by employeeId, from, to
  - Create POST /api/attendance endpoint with Manager/HR Admin authorization
  - Create PUT /api/attendance/{id} endpoint with Manager/HR Admin authorization
  - Implement logic to set status based on check-in and late minutes
  - _Requirements: 4.1, 4.2, 4.3, 4.4, 4.5, 4.6, 4.7_


- [x] 3.5 Implement LeavesController

  - Create GET /api/leaves endpoint with filtering by employeeId
  - Create POST /api/leaves endpoint with HR Admin authorization
  - Create PUT /api/leaves/{id} endpoint with HR Admin authorization
  - Create DELETE /api/leaves/{id} endpoint with HR Admin authorization
  - Support all leave types (Annual, Sick, Maternity, Training, Hajj, Compassionate, Marriage, Unpaid)
  - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5_


- [x] 3.6 Implement OvertimeController

  - Create GET /api/overtime endpoint with filtering by employeeId, from, to
  - Create POST /api/overtime endpoint with Manager/HR Admin authorization
  - Create PUT /api/overtime/{id} endpoint with Manager/HR Admin authorization
  - Support Regular and Holiday overtime types
  - _Requirements: 6.1, 6.2, 6.3, 6.4_

- [x] 4. Implement payroll calculation service





  - Create PayrollService class in Infrastructure layer
  - Implement CalculatePayroll method with month parameter
  - Calculate hourly rate as baseSalary / (22 * 8)
  - Sum regular overtime hours and calculate OT125Amount (hours * rate * 1.25)
  - Sum holiday overtime hours and calculate OT150Amount (hours * rate * 1.50)
  - Calculate unpaid leave deductions (days * baseSalary / 22)
  - Calculate gross pay (base + OT125 + OT150 - deductions)
  - Return list of PayrollItemDto
  - _Requirements: 7.1, 7.2, 7.3, 7.4, 7.5_

- [x] 5. Implement PayrollController





  - Create GET /api/payroll/preview endpoint with month query parameter
  - Create GET /api/payroll/export endpoint that returns CSV file
  - Add Payroll Officer and HR Admin authorization
  - Format CSV with UTF-8 encoding for proper name display
  - Include headers: Employee ID, Employee Name, Month, Base Salary, Regular OT Hours, Holiday OT Hours, OT 125% Amount, OT 150% Amount, Unpaid Deductions, Gross Pay
  - _Requirements: 7.6, 7.7_

- [x] 6. Add error handling and validation





  - Create global exception handling middleware
  - Add model validation to all DTOs
  - Return standardized error responses (400, 401, 403, 404, 500)
  - Add try-catch blocks in controllers for database operations
  - _Requirements: 1.3_


- [x] 7. Seed database with test data




  - Create database seeding method in DbContext
  - Seed 4 users (one per role) with hashed passwords
  - Seed 10 departments with managers
  - Seed 80 employees across departments
  - Seed random attendance records for last 3 months
  - Seed sample overtime and leave records
  - Run seeding on application startup in development mode
  - _Requirements: 9.1, 9.2, 9.3, 9.4, 9.5_

- [x] 8. Set up frontend project structure





  - Create Vue 3 project with Vite
  - Install dependencies: vue-router, pinia, axios
  - Create folder structure: components, views, store, services, router, assets
  - Configure Vite with proxy for API calls
  - Add company logo to assets folder
  - Create .env file with API base URL
  - _Requirements: 10.1, 10.2_

- [x] 9. Implement frontend authentication




- [x] 9.1 Create auth store and service


  - Create authStore with Pinia (state: user, token, isAuthenticated)
  - Create authService with login and logout methods
  - Store JWT token in localStorage
  - Add token to axios request interceptor
  - Handle 401 responses by redirecting to login
  - _Requirements: 1.1, 1.2_

- [x] 9.2 Create login view


  - Create LoginView.vue with username and password fields
  - Add form validation
  - Call authService.login on submit
  - Redirect to dashboard on success
  - Display error message on failure
  - _Requirements: 1.1_

- [x] 9.3 Create router with auth guards


  - Configure Vue Router with routes for all views
  - Add navigation guard to check authentication
  - Redirect to login if not authenticated
  - Protect routes based on user role
  - _Requirements: 1.2, 1.3_

- [x] 10. Create layout components


- [x] 10.1 Create Sidebar component


  - Display company logo at top
  - Add navigation menu items (Employees, Departments, Salaries)
  - Show user profile section at bottom
  - Add logout button
  - Highlight active route
  - _Requirements: 10.1, 10.2, 10.3_

- [x] 10.2 Create Header component


  - Add search bar
  - Display current date and time
  - Add notification and mail icons
  - _Requirements: 10.4, 10.5_

- [x] 10.3 Create reusable components


  - Create DataTable component with props for columns, data, actions
  - Create Modal component for dialogs
  - Add pagination support to DataTable
  - Add sort functionality to DataTable
  - _Requirements: 10.7_

- [x] 11. Implement employees module



- [x] 11.1 Create employee store and service


  - Create employeeStore with Pinia
  - Create employeeService with API methods (getAll, getById, create, update, delete)
  - Add loading state management
  - _Requirements: 2.1, 2.2, 2.5_

- [x] 11.2 Create EmployeesView


  - Display employees in DataTable with columns: ID, Name, Email, Role, Department, Actions
  - Show Role and Department next to Email column
  - Add search and filter functionality
  - Add "Add Employee" button (visible to HR Admin only)
  - Handle click on employee name to navigate to detail view
  - Add view and delete action icons
  - _Requirements: 2.1, 2.2, 2.5_

- [x] 11.3 Create EmployeeDetailView


  - Display employee profile with photo placeholder
  - Show Personal Information section (ID, Name, Email, Salary)
  - Show Job Information section (Start Date, Department, Role)
  - Display Attendance Summary with Absent Days and Late Days counts
  - Add "Edit Profile" and "Deactivate" buttons (HR Admin only)
  - _Requirements: 2.3, 2.4, 2.6_


- [x] 11.4 Create EmployeeFormView

  - Create form for adding/editing employees
  - Add fields: First Name, Last Name, Email, Phone, Address 1, Address 2, Department (dropdown), Role (dropdown), Start Date, Salary
  - Add client-side validation
  - Call employeeService.create or update on submit
  - Navigate back to employees list on success
  - _Requirements: 2.5, 2.6_

- [x] 12. Implement departments module




- [x] 12.1 Create department store and service


  - Create departmentStore with Pinia
  - Create departmentService with API methods (getAll, getById, getEmployees, create, update, delete)
  - Add loading state management
  - _Requirements: 3.1, 3.2, 3.3_

- [x] 12.2 Create DepartmentsView


  - Display departments in DataTable with columns: ID, Department Name, Manager, Date of Join, Actions
  - Handle click on department name to navigate to department employees view
  - Add "Add Department" button (visible to HR Admin only)
  - Add view and delete action icons
  - _Requirements: 3.1, 3.2, 3.3_

- [x] 12.3 Create DepartmentEmployeesView


  - Display all employees in selected department
  - Use same table format as EmployeesView
  - Add breadcrumb navigation back to departments
  - Show department name in page title
  - _Requirements: 3.2_

- [x] 12.4 Create DepartmentFormView


  - Create form for adding/editing departments
  - Add fields: Department Name, Manager
  - Add client-side validation
  - Call departmentService.create or update on submit
  - Navigate back to departments list on success
  - _Requirements: 3.3_

- [x] 13. Implement attendance module




- [x] 13.1 Create attendance store and service


  - Create attendanceStore with Pinia
  - Create attendanceService with API methods (getAll, create, update)
  - Add loading state management
  - _Requirements: 4.1, 4.4, 4.5_

- [x] 13.2 Create AttendanceView


  - Add date range picker for filtering
  - Add employee selector dropdown
  - Display attendance records in DataTable
  - Show columns: Employee Name, Date, Check In, Check Out, Status, Late Minutes
  - Add "Log Attendance" button (visible to Manager/HR Admin)
  - _Requirements: 4.1, 4.4, 4.5_

- [x] 13.3 Create AttendanceFormView


  - Create form for logging/editing attendance
  - Add fields: Employee (dropdown), Date, Check In, Check Out, Status (dropdown), Late Minutes
  - Add client-side validation
  - Call attendanceService.create or update on submit
  - Navigate back to attendance list on success
  - _Requirements: 4.4_

- [x] 14. Implement salary/payroll module




- [x] 14.1 Create payroll store and service


  - Create payrollStore with Pinia
  - Create payrollService with API methods (preview, export)
  - Add loading state management
  - _Requirements: 7.6, 7.7_

- [x] 14.2 Create SalaryView


  - Add month selector (YYYY-MM format)
  - Add "Calculate" button to preview payroll
  - Display payroll items in DataTable
  - Show columns: Employee Name, Base Salary, Regular OT Hours, Holiday OT Hours, OT 125% Amount, OT 150% Amount, Unpaid Deductions, Gross Pay
  - Add "Export CSV" button
  - Handle CSV download
  - _Requirements: 7.6, 7.7_

- [x] 15. Apply UI styling and theme





  - Implement color scheme from Figma (blue primary, red delete, soft backgrounds)
  - Style sidebar with logo and navigation
  - Style header with search and icons
  - Style tables with consistent formatting
  - Style buttons and forms
  - Add hover effects and transitions
  - Ensure responsive design for different screen sizes
  - _Requirements: 10.1, 10.2, 10.3, 10.4, 10.5, 10.6, 10.7_

- [x] 16. Add error handling and notifications





  - Create toast notification component
  - Add error interceptor to axios for API errors
  - Display toast on 403 Forbidden errors
  - Display toast on 404 Not Found errors
  - Display toast on 500 Server errors
  - Display success toast on CRUD operations
  - Add form validation error messages
  - _Requirements: 1.3_

- [x] 17. Test and validate complete application




  - Verify login with all four user roles
  - Test employee CRUD operations with role permissions
  - Test department CRUD operations with role permissions
  - Verify attendance logging and absent/late day calculations
  - Test payroll calculation with overtime and deductions
  - Verify CSV export opens correctly in Excel with UTF-8 names
  - Test navigation and routing
  - Verify all authorization rules are enforced
  - _Requirements: 1.1, 1.2, 1.3, 2.1, 2.2, 2.3, 2.4, 2.5, 2.6, 3.1, 3.2, 3.3, 4.1, 4.2, 4.3, 4.4, 4.5, 4.6, 4.7, 7.1, 7.2, 7.3, 7.4, 7.5, 7.6, 7.7_


---

# Version 3.1 Updates - Jordanian Social Security & Enhanced Salary Module

- [x] 18. Update database schema for v3.1 features






- [x] 18.1 Add new fields to Employee model

  - Add SocialSecurityEnabled (bool, default true)
  - Add IsHazardousJob (bool, default false)
  - Add ShortLeaveAllowanceHours (int, default 4)
  - _Requirements: PRD v3.1 Section 7_




- [x] 18.2 Create Salary table





  - Create Salary model with all fields from PRD v3.1
  - Configure relationship with Employee (one-to-many)
  - Add unique constraint on EmployeeId + Month
  - _Requirements: PRD v3.1 Section 7_




- [x] 18.3 Create Bonus table





  - Create Bonus model with fields: Amount, Reason, Date, Month, CreatedBy
  - Configure relationship with Employee (cascade delete)
  - Add index on EmployeeId and Month
  - _Requirements: PRD v3.1 Section 6.1_


- [x] 18.4 Create Deduction table

  - Create Deduction model with fields: Amount, Type, Reason, Date, Month, CreatedBy
  - Configure relationship with Employee (cascade delete)
  - Add index on EmployeeId and Month
  - _Requirements: PRD v3.1 Section 6.2_

- [x] 18.5 Update Leave model


  - Add Hours field (decimal, nullable) for short leaves
  - Update Type enum to include "ShortLeave"
  - _Requirements: PRD v3.1 Section 5.5_


- [x] 18.6 Update Attendance model

  - Add LateHours field (decimal, calculated as LateMinutes / 60)
  - Update seed data to calculate LateHours
  - _Requirements: PRD v3.1 Section 5.4_


- [x] 18.7 Create and apply database migration

  - Generate EF Core migration for all schema changes
  - Test migration on development database
  - Update seed data method to include new fields
  - _Requirements: PRD v3.1 Section 7_

- [x] 19. Implement Social Security Service




- [x] 19.1 Create SocialSecurityService class


  - Implement CalculateEmployeeContribution(baseSalary) → 7.5%
  - Implement CalculateEmployerContribution(baseSalary, isHazardous) → 14.25% or 15.25%
  - Implement GetTotalContribution(baseSalary, isHazardous) → 21.75% or 22.75%
  - Add unit tests for all calculation methods
  - _Requirements: PRD v3.1 Section 5.1_

- [x] 20. Update PayrollService with new formulas





- [x] 20.1 Update hourly rate calculation


  - Change from baseSalary / (22 * 8) to baseSalary / 30 / 8
  - _Requirements: PRD v3.1 Section 5.2_

- [x] 20.2 Add social security calculations


  - Calculate employee SS contribution (7.5%)
  - Calculate employer SS contribution (14.25% or 15.25%)
  - Store both values in Salary record
  - _Requirements: PRD v3.1 Section 5.1_

- [x] 20.3 Add absence deduction calculation


  - Calculate as (baseSalary / 30) * absenceDays
  - Count absence days from Attendance table for the month
  - _Requirements: PRD v3.1 Section 5.3_

- [x] 20.4 Add late arrival deduction calculation


  - Sum total late hours from Attendance table for the month
  - Calculate as (totalLateHours / 2) * (baseSalary / 30)
  - _Requirements: PRD v3.1 Section 5.4_

- [x] 20.5 Add short leave deduction calculation


  - Sum short leave hours from Leave table for the month
  - Calculate extra hours beyond allowance (default 4 hours)
  - Calculate as (extraHours / 2) * (baseSalary / 30)
  - _Requirements: PRD v3.1 Section 5.5_

- [x] 20.6 Add bonus aggregation


  - Sum all bonuses for employee in the month
  - Include in net salary calculation
  - _Requirements: PRD v3.1 Section 5.6_

- [x] 20.7 Add manual deduction aggregation


  - Sum all manual deductions for employee in the month
  - Include in net salary calculation
  - _Requirements: PRD v3.1 Section 6.2_

- [x] 20.8 Update net salary formula


  - Implement master formula: Base - EmployeeSS - Absences - Lates - ShortLeaves - Deductions + Bonuses + OTNormal + OTHoliday
  - Store calculated Salary record in database
  - Return updated PayrollItemDto with all new fields
  - _Requirements: PRD v3.1 Section 5.7_

- [x] 21. Implement Bonus API










- [x] 21.1 Create BonusController




  - Implement GET /api/bonus with filtering by employeeId and month
  - Implement POST /api/bonus (HR Admin only)
  - Implement PUT /api/bonus/{id} (HR Admin only)
  - Implement DELETE /api/bonus/{id} (HR Admin only)
  - Add validation for amount > 0 and required reason
  - _Requirements: PRD v3.1 Section 6.1, 8_

- [x] 22. Implement Deduction API






- [x] 22.1 Create DeductionController




  - Implement GET /api/deduction with filtering by employeeId and month
  - Implement POST /api/deduction (HR Admin only)
  - Implement PUT /api/deduction/{id} (HR Admin only)
  - Implement DELETE /api/deduction/{id} (HR Admin only)
  - Add validation for amount > 0 and required type
  - _Requirements: PRD v3.1 Section 6.2, 8_

- [x] 23. Update PayrollController
- [x] 23.1 Update preview endpoint
  - Update to use new PayrollService calculations
  - Return all new fields in response
  - Ensure auto-sync: all active employees appear in results
  - _Requirements: PRD v3.1 Section 4, 8_

- [x] 23.2 Update export endpoint





  - Add new columns to CSV: Employee SS, Employer SS, Absence Deduction, Late Deduction, Short Leave Deduction, Bonuses, Manual Deductions, Net Salary
  - Ensure UTF-8 encoding for Arabic names
  - _Requirements: PRD v3.1 Section 8_

- [x] 23.3 Add employee salary detail endpoint





  - Implement GET /api/payroll/{employeeId}?month=YYYY-MM
  - Return detailed salary breakdown for one employee
  - Include all calculation steps and line items
  - _Requirements: PRD v3.1 Section 8_

- [x] 24. Create frontend services and stores for bonuses and deductions




- [x] 24.1 Create bonusService.js


  - Implement getAll(filters), create(data), update(id, data), delete(id)
  - Add error handling
  - _Requirements: PRD v3.1 Section 6.1_

- [x] 24.2 Create deductionService.js


  - Implement getAll(filters), create(data), update(id, data), delete(id)
  - Add error handling
  - _Requirements: PRD v3.1 Section 6.2_

- [x] 24.3 Create bonusStore.js


  - Add state: bonuses, loading, error
  - Add actions: fetchBonuses, createBonus, updateBonus, deleteBonus
  - _Requirements: PRD v3.1 Section 6.1_

- [x] 24.4 Create deductionStore.js


  - Add state: deductions, loading, error
  - Add actions: fetchDeductions, createDeduction, updateDeduction, deleteDeduction
  - _Requirements: PRD v3.1 Section 6.2_

- [x] 24.5 Update payrollService.js


  - Add getEmployeeSalary(employeeId, month) method
  - _Requirements: PRD v3.1 Section 8_

- [x] 24.6 Update payrollStore.js


  - Add state: currentEmployeeSalary
  - Add action: fetchEmployeeSalary(employeeId, month)
  - _Requirements: PRD v3.1 Section 8_

- [x] 25. Update SalaryView.vue with v3.1 columns




- [x] 25.1 Update payroll table columns


  - Add columns: Employee SS, Employer SS, Absence Days, Absence Deduction, Late Hours, Late Deduction, Short Leave Hours, Short Leave Deduction, Bonuses, Manual Deductions, Net Salary
  - Make employee name clickable to navigate to employee salary detail view
  - Format all currency and numeric values properly
  - _Requirements: PRD v3.1 Section 4_

- [x] 26. Create EmployeeSalaryDetailView.vue







- [x] 26.1 Create salary detail page layout


  - Display employee name and month at top
  - Show detailed salary breakdown with all calculation steps
  - Display base salary, social security, overtime, all deductions, bonuses, and net salary
  - Add breadcrumb navigation back to salary list
  - Add route to router: /salary/:employeeId/:month
  - _Requirements: PRD v3.1 Section 4_

- [x] 26.2 Add bonus management section

  - Display list of bonuses for the employee and month
  - Add "Add Bonus" button (HR Admin only)
  - Show bonus amount, reason, and date in table format
  - Add edit and delete action icons for each bonus
  - _Requirements: PRD v3.1 Section 6.1_

- [x] 26.3 Add deduction management section

  - Display list of manual deductions for the employee and month
  - Add "Add Deduction" button (HR Admin only)
  - Show deduction amount, type, reason, and date in table format
  - Add edit and delete action icons for each deduction
  - _Requirements: PRD v3.1 Section 6.2_

- [x] 26.4 Implement real-time salary recalculation

  - Automatically recalculate and refresh salary after adding/editing/deleting bonus
  - Automatically recalculate and refresh salary after adding/editing/deleting deduction
  - Show loading state during recalculation
  - Display success toast notification after updates
  - _Requirements: PRD v3.1 Section 6.3_

- [x] 27. Create bonus and deduction form modals





- [x] 27.1 Create BonusFormModal.vue


  - Add fields: Amount (number), Reason (text), Date (date picker)
  - Add validation: amount > 0, reason required
  - Call bonusStore.createBonus or updateBonus on submit
  - Close modal and emit success event on completion
  - _Requirements: PRD v3.1 Section 6.1_

- [x] 27.2 Create DeductionFormModal.vue


  - Add fields: Amount (number), Type (text), Reason (text), Date (date picker)
  - Add validation: amount > 0, type required
  - Call deductionStore.createDeduction or updateDeduction on submit
  - Close modal and emit success event on completion
  - _Requirements: PRD v3.1 Section 6.2_

- [x] 28. Update EmployeeFormView.vue with v3.1 fields




- [x] 28.1 Add new employee fields to form


  - Add checkbox: Social Security Enabled (default checked)
  - Add checkbox: Hazardous Job (default unchecked)
  - Add number input: Short Leave Allowance Hours (default 4)
  - Update form validation and submission logic
  - _Requirements: PRD v3.1 Section 2.1, 7_

- [x] 29. Test v3.1 features end-to-end





- [x]* 29.1 Test social security calculations


  - Verify employee contribution is exactly 7.5%
  - Verify employer contribution is 14.25% for normal jobs
  - Verify employer contribution is 15.25% for hazardous jobs
  - Test with various salary amounts
  - _Requirements: PRD v3.1 Section 5.1_

- [x]* 29.2 Test deduction calculations


  - Verify absence deduction: (salary / 30) * days
  - Verify late deduction: (lateHours / 2) * (salary / 30)
  - Verify short leave deduction: (extraHours / 2) * (salary / 30)
  - Test edge cases: 0 absences, 0 lates, within allowance
  - _Requirements: PRD v3.1 Section 5.3, 5.4, 5.5_

- [x]* 29.3 Test bonus and deduction CRUD operations

  - Test adding bonus to employee via UI
  - Test editing bonus amount and reason
  - Test deleting bonus
  - Test adding manual deduction
  - Test editing deduction
  - Test deleting deduction
  - Verify net salary recalculates after each operation
  - _Requirements: PRD v3.1 Section 6.1, 6.2, 6.3_

- [x]* 29.4 Test complete payroll workflow

  - Calculate payroll for a month with all types of data
  - Verify all active employees appear (auto-sync)
  - Verify net salary formula is correct
  - Export CSV and verify all new columns are present
  - Test with employee who has: absences, lates, short leaves, bonuses, deductions, overtime
  - _Requirements: PRD v3.1 Section 5.7, 10_

- [x]* 29.5 Test employee salary detail view

  - Navigate to detailed salary breakdown for employee
  - Add bonus and verify immediate recalculation
  - Add deduction and verify immediate recalculation
  - Edit bonus and verify update
  - Delete deduction and verify update
  - Verify all calculation steps are displayed correctly
  - _Requirements: PRD v3.1 Section 4, 6.3_

- [x]* 29.6 Test authorization for v3.1 endpoints

  - Verify only HR Admin can add/edit/delete bonuses
  - Verify only HR Admin can add/edit/delete deductions
  - Verify Payroll Officer can view salary details
  - Verify Employee cannot access bonus/deduction endpoints
  - _Requirements: PRD v3.1 Section 8_
