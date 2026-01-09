
# TransitionTECH HR Web App – Product Requirements Document (PRD)
### Version: 3.1 (Updated With Full Salary Formulas)
### Tech Stack: .NET 8 API • Vue 3 • SQL Server • EF Core • Pinia • Axios
### Company: TransitionTECH

---

# 1. Overview
This PRD defines the complete requirements for the TransitionTECH HR Web System.  
This version (3.1) includes all *salary-related formulas*, fully aligned with **Jordanian Social Security and Labor Laws**, and updates to the Employee, Department, and Salary modules.

---

# 2. Employee Module (Updated)
## 2.1 Employee List
Employee list displays all employees with:
- Name  
- Email  
- Role / Job Title (NEW)  
- Department (NEW)  
- Status (Active / On Leave / Resigned)  

## 2.2 Employee Detail View
When clicking an employee:
- Full profile  
- Salary info  
- Attendance statistics  
- Absence days  
- Late arrival hours  
- HR notes  
- Overtime hours  
- Department assignment  

---

# 3. Departments Module (Updated)
## 3.1 Departments Page
Shows:
- Department name  
- Number of employees  
- Manager  
- Description  

## 3.2 Department Details (Popup or New Page)
- Full employee list under this department  
- Attendance overview  
- Current budget / headcount  

---

# 4. Salary Module (Major Update)
The salary tab lists:
- Base salary  
- Social Security  
- Deductions  
- Bonuses  
- Overtime  
- Net Salary  

### Auto-sync:
When creating a new employee → they automatically appear in the Salary Table.

---

# 5. Salary Formulas (Updated and Complete)

## 5.1 Social Security Calculations (Jordan)
### Employee contribution (7.5%)
```
Employee_Social_Security = Base_Salary * 0.075
```

### Employer contribution (14.25%)
```
Employer_Social_Security = Base_Salary * 0.1425
```

### Total contribution (21.75%)
```
Total_Social_Security = Base_Salary * 0.2175
```

### Hazardous job (+1% employer)
```
Employer_Social_Security_Hazard = Base_Salary * 0.1525
```

---

## 5.2 Overtime Calculations

### Hourly rate formula
```
Hourly_Rate = Base_Salary / 30 / 8
```

### Regular day overtime (125%)
```
Overtime_Rate_Normal = Hourly_Rate * 1.25
Overtime_Pay_Normal = Overtime_Hours * Overtime_Rate_Normal
```

### Holiday / Friday overtime (150%)
```
Overtime_Rate_Holiday = Hourly_Rate * 1.50
Overtime_Pay_Holiday = Holiday_Hours * Overtime_Rate_Holiday
```

---

## 5.3 Absence Deduction
```
Absence_Deduction = (Base_Salary / 30) * Absence_Days
```

---

## 5.4 Late Arrival Deduction
Company rule → every **2 hours late = 1 day salary deducted**

```
Late_Deduction = (Total_Late_Hours / 2) * (Base_Salary / 30)
```

---

## 5.5 Short Leaves Over Allowance
Each employee gets **4 hours personal leave monthly**

Any additional:
- For each **2 extra hours → deduct 1 day**

```
Short_Leave_Deduction = (Extra_Short_Leave_Hours / 2) * (Base_Salary / 30)
```

---

## 5.6 Bonuses / Rewards Formula
```
Total_Bonus = SUM(All_Bonuses_Added)
```

---

## 5.7 Final Net Salary Formula (Master Formula)

```
Net_Salary =
Base_Salary
- Employee_Social_Security
- Absence_Deduction
- Late_Deduction
- Short_Leave_Deduction
+ Total_Bonus
+ Overtime_Pay_Normal
+ Overtime_Pay_Holiday
```

---

# 6. Salary Tab Features (Updated)
## 6.1 Add Bonus Button
- Amount  
- Reason  
- Date  

## 6.2 Add Deduction Button
- Amount  
- Type  
- Date  

## 6.3 Auto-Recalculate
Every action triggers a recalculation of:
- Social security  
- Net salary  
- Overtime  
- Deductions  
- Bonuses  

---

# 7. Database Tables (Updated)

## Employees Table
```
EmployeeId (PK)
FullName
Email
Phone
Role
DepartmentId (FK)
BaseSalary
HireDate
Status
SocialSecurityEnabled (bool)
```

## Salary Table
```
SalaryId (PK)
EmployeeId (FK)
BaseSalary
SocialSecurityEmployee
SocialSecurityEmployer
OvertimeNormal
OvertimeHoliday
Bonuses
Deductions
NetSalary
Month
Year
```

## Department Table
```
DepartmentId (PK)
DepartmentName
ManagerId (FK)
Description
```

---

# 8. API Endpoints (Updated)

## Salary API
```
GET /api/salary
POST /api/salary/calculate/{id}
POST /api/bonus
POST /api/deduction
POST /api/overtime
```

---

# 9. Development Phases

### Phase 1 – Database + API Setup  
### Phase 2 – Employees + Departments  
### Phase 3 – Attendance, Leaves, Overtime  
### Phase 4 – Salary Engine  
### Phase 5 – Vue Frontend  
### Phase 6 – Testing & Deployment  

---

# 10. Acceptance Criteria
✔ Salary must match Jordanian laws  
✔ Net salary must update automatically  
✔ New employees must appear in Salary instantly  
✔ All formulas must be applied correctly  

---

# END OF PRD
