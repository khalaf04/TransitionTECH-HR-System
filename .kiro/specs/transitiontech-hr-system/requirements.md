# Requirements Document

## Introduction

The TransitionTECH HR System is a web-based application designed to manage employees, departments, attendance, and salary calculations for a company. The system enforces company working hours and leave policies, provides role-based access control, and enables HR administrators to efficiently manage workforce data and payroll processing.

## Glossary

- **HR_System**: The TransitionTECH HR web application
- **HR_Admin**: User with full administrative access to all modules
- **Manager**: User who can view their department and approve attendance changes
- **Employee_User**: User with read-only access to their own profile
- **Payroll_Officer**: User with access to salary module and export capabilities
- **Attendance_Record**: A log entry of employee check-in/check-out times
- **Overtime_Entry**: A record of extra hours worked beyond standard schedule
- **Leave_Request**: A formal request for time off from work
- **Payroll_Item**: Calculated salary information for an employee for a specific month
- **Department**: An organizational unit within the company
- **Working_Day**: Saturday through Thursday (Friday is weekly rest)

## Requirements

### Requirement 1: User Authentication and Authorization

**User Story:** As an HR administrator, I want users to authenticate with role-based permissions, so that access to sensitive HR data is controlled and secure.

#### Acceptance Criteria

1. WHEN a user submits valid credentials, THE HR_System SHALL generate a JWT token with role claims
2. WHEN a user attempts to access a protected route, THE HR_System SHALL verify the JWT token and role permissions
3. IF a user lacks required permissions, THEN THE HR_System SHALL return a 403 Forbidden response
4. THE HR_System SHALL support four distinct roles: HR_Admin, Manager, Employee_User, and Payroll_Officer
5. WHEN a JWT token expires after 8 hours, THE HR_System SHALL require re-authentication

### Requirement 2: Employee Management

**User Story:** As an HR administrator, I want to create, view, update, and deactivate employee records, so that I can maintain accurate workforce information.

#### Acceptance Criteria

1. THE HR_System SHALL display employee records with ID, name, email, role, department, and action columns
2. WHEN displaying employee email, THE HR_System SHALL show role and department fields adjacent to the email field
3. WHEN a user clicks an employee name, THE HR_System SHALL open an employee detail view showing personal info, job info, and attendance summary
4. THE HR_System SHALL calculate and display absent days count and late days count in the employee detail view
5. WHERE the user has HR_Admin role, THE HR_System SHALL allow creating, updating, and deactivating employee records
6. WHEN an employee is deactivated, THE HR_System SHALL set the status to "Inactive" without deleting the record

### Requirement 3: Department Management

**User Story:** As an HR administrator, I want to manage departments and view their employees, so that I can organize the workforce by organizational units.

#### Acceptance Criteria

1. THE HR_System SHALL display department records with ID, department name, manager, created date, and action columns
2. WHEN a user clicks a department name, THE HR_System SHALL open a new view displaying all employees in that department
3. WHERE the user has HR_Admin role, THE HR_System SHALL allow creating, updating, and deleting department records
4. THE HR_System SHALL display the employee count for each department
5. WHEN a department is deleted, THE HR_System SHALL set employee department references to null

### Requirement 4: Attendance Tracking

**User Story:** As a manager, I want to log and adjust employee attendance records, so that I can track presence, absences, and late arrivals accurately.

#### Acceptance Criteria

1. THE HR_System SHALL record attendance with employee ID, date, check-in time, check-out time, status, and late minutes
2. WHEN check-in time is missing, THE HR_System SHALL set attendance status to "Absent"
3. WHEN late minutes exceed zero, THE HR_System SHALL set attendance status to "Late"
4. WHERE the user has HR_Admin or Manager role, THE HR_System SHALL allow creating and updating attendance records
5. THE HR_System SHALL support filtering attendance records by employee ID, start date, and end date
6. THE HR_System SHALL calculate absent days as the count of attendance records with status "Absent"
7. THE HR_System SHALL calculate late days as the count of attendance records with late minutes greater than zero

### Requirement 5: Leave Management

**User Story:** As an employee, I want to request different types of leave, so that I can take time off according to company policies.

#### Acceptance Criteria

1. THE HR_System SHALL support leave types: Annual, Sick, Maternity, Training, Hajj, Compassionate, Marriage, and Unpaid
2. THE HR_System SHALL record leave requests with employee ID, type, start date, end date, approver, and notes
3. WHERE the user has HR_Admin role, THE HR_System SHALL allow creating, updating, and deleting leave records
4. THE HR_System SHALL support filtering leave records by employee ID
5. WHEN calculating payroll, THE HR_System SHALL identify unpaid leave days within the payroll period

### Requirement 6: Overtime Tracking

**User Story:** As a manager, I want to record approved overtime hours, so that employees are compensated correctly for extra work.

#### Acceptance Criteria

1. THE HR_System SHALL record overtime with employee ID, date, hours, type (Regular or Holiday), and approver
2. WHERE the user has HR_Admin or Manager role, THE HR_System SHALL allow creating and updating overtime records
3. THE HR_System SHALL support filtering overtime records by employee ID, start date, and end date
4. THE HR_System SHALL distinguish between Regular overtime and Holiday overtime for different compensation rates

### Requirement 7: Payroll Calculation

**User Story:** As a payroll officer, I want to calculate monthly salaries with overtime and deductions, so that employees are paid accurately according to company policies.

#### Acceptance Criteria

1. THE HR_System SHALL calculate hourly rate as base salary divided by 176 hours (22 days times 8 hours)
2. THE HR_System SHALL calculate regular overtime amount as regular overtime hours times hourly rate times 1.25
3. THE HR_System SHALL calculate holiday overtime amount as holiday overtime hours times hourly rate times 1.50
4. THE HR_System SHALL calculate unpaid leave deduction as unpaid days times daily rate (base salary divided by 22)
5. THE HR_System SHALL calculate gross pay as base salary plus overtime amounts minus unpaid deductions
6. WHERE the user has HR_Admin or Payroll_Officer role, THE HR_System SHALL allow previewing payroll for a specified month
7. WHERE the user has HR_Admin or Payroll_Officer role, THE HR_System SHALL allow exporting payroll data as CSV format

### Requirement 8: Working Hours Policy Enforcement

**User Story:** As an HR administrator, I want the system to enforce company working hours policies, so that attendance and overtime calculations are consistent with regulations.

#### Acceptance Criteria

1. THE HR_System SHALL define standard working hours as 8 hours per day
2. THE HR_System SHALL define standard workdays as Saturday through Thursday
3. THE HR_System SHALL define standard work schedule as 8:30 to 17:30 with break from 14:00 to 15:00
4. THE HR_System SHALL define Friday as the weekly rest day
5. THE HR_System SHALL apply 125 percent compensation rate for regular overtime on working days
6. THE HR_System SHALL apply 150 percent compensation rate for work on weekly rest or official holidays

### Requirement 9: Data Persistence and Integrity

**User Story:** As a system administrator, I want all HR data stored reliably in a database, so that information is preserved and relationships are maintained.

#### Acceptance Criteria

1. THE HR_System SHALL persist employee records with foreign key relationship to departments
2. THE HR_System SHALL persist attendance records with foreign key relationship to employees
3. THE HR_System SHALL persist leave records with foreign key relationship to employees
4. THE HR_System SHALL persist overtime records with foreign key relationship to employees
5. WHEN an employee is deleted, THE HR_System SHALL cascade delete related attendance, leave, and overtime records
6. WHEN a department is deleted, THE HR_System SHALL set employee department references to null without deleting employees

### Requirement 10: User Interface Consistency

**User Story:** As a user, I want a consistent and intuitive interface, so that I can navigate and use the system efficiently.

#### Acceptance Criteria

1. THE HR_System SHALL display the company logo in the navigation sidebar
2. THE HR_System SHALL provide navigation menu items for Employees, Departments, and Salaries
3. THE HR_System SHALL display user profile information in the sidebar
4. THE HR_System SHALL provide a search bar in the header
5. THE HR_System SHALL display current date and time in the header
6. THE HR_System SHALL use consistent color scheme with blue primary actions, red delete actions, and soft background colors
7. THE HR_System SHALL display data in table format with view and delete action icons
