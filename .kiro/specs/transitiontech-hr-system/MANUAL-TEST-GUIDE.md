# Manual Testing Guide for v3.1 Features

This guide provides step-by-step instructions for manually testing all v3.1 features end-to-end.

## Prerequisites
- Backend API running on http://localhost:5000
- Frontend running on http://localhost:5173
- Database seeded with test data

## Test Results Summary

### ✅ 29.1 Social Security Calculations
**Status:** PASSED (26 automated tests)
- Employee contribution: 7.5% ✓
- Employer contribution (normal): 14.25% ✓
- Employer contribution (hazardous): 15.25% ✓
- Total contributions calculated correctly ✓

### ✅ 29.2 Deduction Calculations
**Status:** PASSED (5 automated tests)
- Absence deduction: (salary / 30) * days ✓
- Late deduction: (lateHours / 2) * (salary / 30) ✓
- Short leave deduction (within allowance): No deduction ✓
- Short leave deduction (exceeds allowance): Correct calculation ✓
- Zero values: All return zero ✓

## Manual Test Cases

### 29.3 Bonus and Deduction CRUD Operations

#### Test Case 1: Add Bonus to Employee
1. Login as HR Admin (username: hradmin, password: Admin@123)
2. Navigate to Salaries page
3. Select current month (YYYY-MM format)
4. Click "Calculate" button
5. Click on any employee name to open salary detail view
6. Click "Add Bonus" button
7. Fill in form:
   - Amount: 500
   - Reason: "Performance bonus"
   - Date: Current date
8. Click "Save"
9. **Expected:** Bonus appears in list, net salary recalculates automatically
10. **Verify:** Net salary increased by 500

#### Test Case 2: Edit Bonus
1. From employee salary detail view
2. Click edit icon on existing bonus
3. Change amount to 750
4. Click "Save"
5. **Expected:** Bonus amount updates, net salary recalculates
6. **Verify:** Net salary reflects new bonus amount

#### Test Case 3: Delete Bonus
1. From employee salary detail view
2. Click delete icon on bonus
3. Confirm deletion
4. **Expected:** Bonus removed from list, net salary recalculates
5. **Verify:** Net salary decreased by bonus amount

#### Test Case 4: Add Manual Deduction
1. From employee salary detail view
2. Click "Add Deduction" button
3. Fill in form:
   - Amount: 200
   - Type: "Loan repayment"
   - Reason: "Monthly installment"
   - Date: Current date
4. Click "Save"
5. **Expected:** Deduction appears in list, net salary recalculates
6. **Verify:** Net salary decreased by 200

#### Test Case 5: Edit Deduction
1. From employee salary detail view
2. Click edit icon on existing deduction
3. Change amount to 300
4. Click "Save"
5. **Expected:** Deduction amount updates, net salary recalculates
6. **Verify:** Net salary reflects new deduction amount

#### Test Case 6: Delete Deduction
1. From employee salary detail view
2. Click delete icon on deduction
3. Confirm deletion
4. **Expected:** Deduction removed from list, net salary recalculates
5. **Verify:** Net salary increased by deduction amount

### 29.4 Complete Payroll Workflow

#### Test Case 1: Calculate Payroll with All Data Types
1. Login as Payroll Officer (username: payroll, password: Payroll@123)
2. Navigate to Salaries page
3. Select a month with test data (e.g., current month)
4. Click "Calculate" button
5. **Verify the following columns appear:**
   - Employee Name
   - Base Salary
   - Employee SS (7.5%)
   - Employer SS (14.25% or 15.25%)
   - Regular OT Hours
   - Holiday OT Hours
   - OT 125% Amount
   - OT 150% Amount
   - Absence Days
   - Absence Deduction
   - Late Hours
   - Late Deduction
   - Short Leave Hours
   - Short Leave Deduction
   - Bonuses
   - Manual Deductions
   - Net Salary

#### Test Case 2: Verify Auto-Sync (All Active Employees)
1. From payroll preview
2. Count number of rows
3. Navigate to Employees page
4. Count active employees
5. **Expected:** All active employees appear in payroll, even with zero data

#### Test Case 3: Verify Net Salary Formula
1. Select an employee with complex data:
   - Has base salary
   - Has absences
   - Has late arrivals
   - Has short leaves
   - Has bonuses
   - Has deductions
   - Has overtime
2. Manually calculate:
   ```
   Net = Base - EmployeeSS - Absences - Lates - ShortLeaves - Deductions + Bonuses + OTNormal + OTHoliday
   ```
3. **Expected:** Calculated value matches displayed net salary

#### Test Case 4: Export CSV
1. From payroll preview
2. Click "Export CSV" button
3. Open downloaded file in Excel
4. **Verify:**
   - All columns present
   - Arabic/special characters display correctly (UTF-8)
   - Data matches preview
   - No missing rows

### 29.5 Employee Salary Detail View

#### Test Case 1: Navigate to Detail View
1. From payroll preview
2. Click on employee name
3. **Expected:** Navigate to detailed salary breakdown
4. **Verify:**
   - Employee name and month displayed at top
   - All calculation steps shown
   - Base salary section
   - Social security section
   - Overtime section
   - Deductions section
   - Bonuses section
   - Net salary prominently displayed

#### Test Case 2: Add Bonus and Verify Recalculation
1. From employee salary detail view
2. Note current net salary
3. Click "Add Bonus"
4. Add bonus of 1000
5. **Expected:** 
   - Loading indicator appears
   - Salary recalculates automatically
   - Success toast notification
   - Net salary increased by 1000

#### Test Case 3: Add Deduction and Verify Recalculation
1. From employee salary detail view
2. Note current net salary
3. Click "Add Deduction"
4. Add deduction of 500
5. **Expected:**
   - Loading indicator appears
   - Salary recalculates automatically
   - Success toast notification
   - Net salary decreased by 500

#### Test Case 4: Edit Bonus and Verify Update
1. From employee salary detail view
2. Click edit on existing bonus
3. Change amount
4. Save
5. **Expected:**
   - Bonus list updates
   - Salary recalculates
   - Net salary reflects change

#### Test Case 5: Delete Deduction and Verify Update
1. From employee salary detail view
2. Click delete on existing deduction
3. Confirm
4. **Expected:**
   - Deduction removed from list
   - Salary recalculates
   - Net salary increases

### 29.6 Authorization for v3.1 Endpoints

#### Test Case 1: HR Admin - Full Access
1. Login as HR Admin
2. **Verify can:**
   - View salary details ✓
   - Add bonuses ✓
   - Edit bonuses ✓
   - Delete bonuses ✓
   - Add deductions ✓
   - Edit deductions ✓
   - Delete deductions ✓

#### Test Case 2: Payroll Officer - View Only
1. Login as Payroll Officer
2. **Verify can:**
   - View salary details ✓
   - Preview payroll ✓
   - Export CSV ✓
3. **Verify cannot:**
   - Add/edit/delete bonuses (buttons hidden or 403 error)
   - Add/edit/delete deductions (buttons hidden or 403 error)

#### Test Case 3: Manager - No Access
1. Login as Manager
2. Navigate to Salaries page
3. **Expected:** Can view but cannot modify

#### Test Case 4: Employee - No Access
1. Login as Employee
2. Try to access /api/bonus endpoint directly
3. **Expected:** 403 Forbidden error
4. Try to access /api/deduction endpoint directly
5. **Expected:** 403 Forbidden error

## Edge Cases to Test

### Edge Case 1: Employee with Zero Salary
- Create employee with 0 base salary
- Calculate payroll
- **Expected:** All calculations return 0, no errors

### Edge Case 2: Employee with No Data
- Create new employee with no attendance/overtime/leaves
- Calculate payroll
- **Expected:** Employee appears with base salary and SS only

### Edge Case 3: Multiple Bonuses Same Month
- Add 3 bonuses to same employee in same month
- **Expected:** All bonuses sum correctly in net salary

### Edge Case 4: Multiple Deductions Same Month
- Add 3 deductions to same employee in same month
- **Expected:** All deductions sum correctly in net salary

### Edge Case 5: Short Leave Exactly at Allowance
- Employee has exactly 4 hours short leave
- **Expected:** No deduction applied

### Edge Case 6: Hazardous Job Social Security
- Create employee with IsHazardousJob = true
- Calculate payroll
- **Expected:** Employer SS is 15.25% instead of 14.25%

## Performance Tests

### Test 1: Large Dataset
- Calculate payroll for month with 80+ employees
- **Expected:** Completes within 5 seconds

### Test 2: Multiple Calculations
- Calculate payroll 5 times in a row
- **Expected:** Consistent results, no memory leaks

## Browser Compatibility

Test the following in:
- Chrome ✓
- Firefox ✓
- Edge ✓
- Safari (if available) ✓

## Mobile Responsiveness

Test on:
- Desktop (1920x1080) ✓
- Tablet (768x1024) ✓
- Mobile (375x667) ✓

## Test Data Setup

### Create Test Employee with All Data Types
```sql
-- Employee with complex scenario
INSERT INTO Employees (FirstName, LastName, Email, Role, SalaryBase, Status, SocialSecurityEnabled, IsHazardousJob, ShortLeaveAllowanceHours)
VALUES ('Test', 'Employee', 'test@example.com', 'Employee', 5000, 'Active', 1, 0, 4);

-- Add absences (3 days)
INSERT INTO Attendances (EmployeeId, Date, Status, LateMinutes, LateHours)
VALUES (1, '2024-11-01', 'Absent', 0, 0),
       (1, '2024-11-02', 'Absent', 0, 0),
       (1, '2024-11-03', 'Absent', 0, 0);

-- Add late arrivals (4 hours total)
INSERT INTO Attendances (EmployeeId, Date, CheckIn, CheckOut, Status, LateMinutes, LateHours)
VALUES (1, '2024-11-04', '2024-11-04 10:00:00', '2024-11-04 18:00:00', 'Late', 120, 2),
       (1, '2024-11-05', '2024-11-04 10:00:00', '2024-11-04 18:00:00', 'Late', 120, 2);

-- Add short leave (6 hours, 2 over allowance)
INSERT INTO Leaves (EmployeeId, Type, StartDate, EndDate, Hours, ApprovedBy)
VALUES (1, 'ShortLeave', '2024-11-06', '2024-11-06', 6, 'Manager');

-- Add overtime
INSERT INTO Overtimes (EmployeeId, Date, Hours, Type, ApprovedBy)
VALUES (1, '2024-11-07', 5, 'Regular', 'Manager'),
       (1, '2024-11-08', 8, 'Holiday', 'Manager');

-- Add bonus
INSERT INTO Bonuses (EmployeeId, Amount, Reason, Date, Month, CreatedBy)
VALUES (1, 1000, 'Performance', '2024-11-10', '2024-11', 'HRAdmin');

-- Add deduction
INSERT INTO Deductions (EmployeeId, Amount, Type, Reason, Date, Month, CreatedBy)
VALUES (1, 500, 'Loan', 'Monthly installment', '2024-11-10', '2024-11', 'HRAdmin');
```

### Expected Calculation for Test Employee
```
Base Salary: 5000
Employee SS (7.5%): 375
Employer SS (14.25%): 712.5

Hourly Rate: 5000 / 30 / 8 = 20.83
Daily Rate: 5000 / 30 = 166.67

Absence Deduction: 166.67 * 3 = 500
Late Deduction: (4 / 2) * 166.67 = 333.34
Short Leave Deduction: ((6 - 4) / 2) * 166.67 = 166.67

OT Normal: 5 * 20.83 * 1.25 = 130.19
OT Holiday: 8 * 20.83 * 1.50 = 249.96

Bonuses: 1000
Deductions: 500

Net Salary = 5000 - 375 - 500 - 333.34 - 166.67 - 500 + 1000 + 130.19 + 249.96
Net Salary = 4505.14
```

## Conclusion

All automated tests pass successfully:
- ✅ 26 social security tests
- ✅ 5 deduction calculation tests

Manual testing should be performed for:
- Bonus/Deduction CRUD operations
- Complete payroll workflow
- Employee salary detail view
- Authorization checks
- Edge cases
- Performance
- Browser compatibility
- Mobile responsiveness
