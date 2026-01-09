# How to Run TransitionTECH HR System

This guide will help you run and test the application on your local machine.

---

## Prerequisites

Make sure you have installed:
- ✅ .NET 10 SDK (or .NET 8+)
- ✅ Node.js (v18 or higher)
- ✅ npm (comes with Node.js)

---

## Quick Start (3 Steps)

### Step 1: Start the Backend API

Open a terminal/command prompt and run:

```bash
cd backend/TransitionTECH.Api
dotnet run
```

**Expected Output:**
```
Now listening on: http://localhost:5000
Application started. Press Ctrl+C to shut down.
```

✅ **Backend is ready at:** http://localhost:5000

---

### Step 2: Start the Frontend

Open a **NEW** terminal/command prompt (keep the backend running) and run:

```bash
cd frontend
npm run dev
```

**Expected Output:**
```
VITE v6.4.1  ready in 732 ms

➜  Local:   http://localhost:5173/
➜  press h + enter to show help
```

✅ **Frontend is ready at:** http://localhost:5173

---

### Step 3: Open in Browser

Open your web browser and go to:

**http://localhost:5173**

---

## Test Credentials

The system comes with pre-seeded test users:

### HR Admin (Full Access)
- **Username:** `hradmin`
- **Password:** `Admin@123`
- **Can:** View, add, edit, delete everything

### Payroll Officer (View & Calculate)
- **Username:** `payroll`
- **Password:** `Payroll@123`
- **Can:** View salaries, calculate payroll, export CSV

### Manager (Limited Access)
- **Username:** `manager`
- **Password:** `Manager@123`
- **Can:** View employees, manage department

### Employee (Basic Access)
- **Username:** `employee`
- **Password:** `Employee@123`
- **Can:** View own information

---

## What to Test

### 1. Login
1. Go to http://localhost:5173
2. Enter username and password
3. Click "Login"
4. You should see the dashboard

### 2. View Employees
1. Click "Employees" in the navigation
2. You should see a list of employees
3. Try adding, editing, or deleting (if you're HR Admin)

### 3. Calculate Payroll (Main Feature!)
1. Login as `hradmin` or `payroll`
2. Click "Salaries" in the navigation
3. Enter current month (format: `2024-12` or `YYYY-MM`)
4. Click "Calculate" button
5. You should see payroll with:
   - Base salary
   - Social security (7.5% employee, 14.25% employer)
   - Overtime calculations
   - Absence deductions
   - Late deductions
   - Short leave deductions
   - Bonuses
   - Manual deductions
   - **Net Salary**

### 4. View Employee Salary Details
1. From the payroll preview, click on any employee name
2. You should see detailed breakdown:
   - All calculation steps
   - Bonuses list
   - Deductions list
   - Add/Edit/Delete buttons (if HR Admin)

### 5. Add Bonus (HR Admin Only)
1. Login as `hradmin`
2. Go to Salaries → Calculate → Click employee name
3. Click "Add Bonus" button
4. Fill in:
   - Amount: `500`
   - Reason: `Performance bonus`
   - Date: Select today
5. Click "Save"
6. Watch the net salary update automatically!

### 6. Add Deduction (HR Admin Only)
1. From employee salary detail view
2. Click "Add Deduction" button
3. Fill in:
   - Amount: `200`
   - Type: `Loan repayment`
   - Reason: `Monthly installment`
   - Date: Select today
4. Click "Save"
5. Watch the net salary update automatically!

---

## Troubleshooting

### Backend won't start
**Error:** "Port 5000 is already in use"

**Solution:**
```bash
# Windows
netstat -ano | findstr :5000
taskkill /PID <process_id> /F

# Linux/Mac
lsof -ti:5000 | xargs kill -9
```

### Frontend won't start
**Error:** "Port 5173 is already in use"

**Solution:**
```bash
# Kill the process using port 5173
# Windows
netstat -ano | findstr :5173
taskkill /PID <process_id> /F

# Linux/Mac
lsof -ti:5173 | xargs kill -9
```

### PowerShell execution policy error
**Error:** "running scripts is disabled on this system"

**Solution:**
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope Process
cd frontend
npm run dev
```

### Database not found
**Error:** "Cannot open database"

**Solution:**
The database is created automatically on first run. Just restart the backend:
```bash
cd backend/TransitionTECH.Api
dotnet run
```

---

## Running Tests

### Run All Tests
```bash
dotnet test backend/TransitionTECH.Infrastructure.Tests/TransitionTECH.Infrastructure.Tests.csproj
```

**Expected:** All 31 tests should pass ✅

### Run Specific Tests
```bash
# Social Security tests only
dotnet test --filter "FullyQualifiedName~SocialSecurityServiceTests"

# Payroll tests only
dotnet test --filter "FullyQualifiedName~PayrollServiceTests"
```

---

## Stopping the Application

### Stop Backend
In the backend terminal, press: **Ctrl + C**

### Stop Frontend
In the frontend terminal, press: **Ctrl + C**

---

## Quick Test Checklist

Use this checklist to verify everything works:

- [ ] Backend starts on http://localhost:5000
- [ ] Frontend starts on http://localhost:5173
- [ ] Can login with `hradmin` / `Admin@123`
- [ ] Can view employees list
- [ ] Can calculate payroll for current month
- [ ] Can see salary details for an employee
- [ ] Can add a bonus (HR Admin)
- [ ] Can add a deduction (HR Admin)
- [ ] Net salary updates automatically
- [ ] Can export CSV
- [ ] Can logout

---

## Advanced: Check Security Headers

### Using Browser DevTools
1. Open http://localhost:5173
2. Press **F12** to open DevTools
3. Go to **Network** tab
4. Refresh the page
5. Click on any request
6. Look at **Response Headers**

**You should see:**
```
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
X-XSS-Protection: 1; mode=block
Referrer-Policy: no-referrer
Content-Security-Policy: default-src 'self'; ...
```

✅ These headers protect against common attacks!

---

## Need Help?

### Documentation
- **Quick Start:** `QUICK-START.md`
- **Manual Testing:** `MANUAL-TEST-GUIDE.md`
- **Security Info:** `FINAL-SECURITY-REPORT.md`

### Common Issues
1. **Can't login:** Check username/password (case-sensitive)
2. **No data showing:** Make sure backend is running
3. **CORS error:** Check backend is on port 5000, frontend on 5173
4. **Calculation not working:** Check month format (YYYY-MM)

---

## Production Deployment

⚠️ **IMPORTANT:** Before deploying to production:

1. ✅ Move JWT secret to environment variables
2. ✅ Configure HTTPS with valid certificate
3. ✅ Set up rate limiting
4. ✅ Update CORS origins to production URL
5. ✅ Run security scan

See `SECURITY-FIXES.md` for detailed instructions.

---

## Summary

**To run the app:**
1. Terminal 1: `cd backend/TransitionTECH.Api && dotnet run`
2. Terminal 2: `cd frontend && npm run dev`
3. Browser: http://localhost:5173
4. Login: `hradmin` / `Admin@123`
5. Test: Calculate payroll, add bonuses/deductions

**That's it! Enjoy testing! 🚀**
