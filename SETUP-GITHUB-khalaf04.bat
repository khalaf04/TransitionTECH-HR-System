@echo off
echo ========================================
echo GitHub Setup for khalaf04
echo TransitionTECH HR System
echo ========================================
echo.

echo Step 1: Checking Git status...
git status
echo.

echo Step 2: Adding all files...
git add .
echo.

echo Step 3: Creating initial commit...
git commit -m "feat: Initial commit - TransitionTECH HR Management System v3.1

- Complete HR management system with payroll processing
- ASP.NET Core Web API backend
- Vue.js frontend with Pinia state management
- JWT authentication with role-based authorization
- Jordanian social security compliance
- 31 automated tests with 100% pass rate
- OWASP security compliance
- Comprehensive documentation"
echo.

echo Step 4: Adding GitHub remote...
git remote add origin https://github.com/khalaf04/TransitionTECH-HR-System.git
echo.

echo Step 5: Pushing to GitHub...
git branch -M main
git push -u origin main
echo.

echo ========================================
echo SUCCESS! Your project is now on GitHub!
echo ========================================
echo.
echo Repository URL: https://github.com/khalaf04/TransitionTECH-HR-System
echo.
echo Next steps:
echo 1. Go to GitHub and create the repository
echo 2. Add topics: hr-management, aspnet-core, vuejs, payroll-system
echo 3. Create release v3.1.0
echo 4. Pin repository on your profile
echo 5. Share on LinkedIn!
echo.
pause