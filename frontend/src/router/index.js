import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../store/authStore'

const routes = [
  {
    path: '/',
    name: 'Home',
    redirect: '/dashboard'
  },
  {
    path: '/login',
    name: 'Login',
    component: () => import('../views/LoginView.vue'),
    meta: { requiresAuth: false }
  },
  {
    path: '/dashboard',
    name: 'Dashboard',
    component: () => import('../views/DashboardView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/employees',
    name: 'Employees',
    component: () => import('../views/EmployeesView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/employees/new',
    name: 'EmployeeForm',
    component: () => import('../views/EmployeeFormView.vue'),
    meta: { requiresAuth: true, roles: ['HRAdmin'] }
  },
  {
    path: '/employees/:id',
    name: 'EmployeeDetail',
    component: () => import('../views/EmployeeDetailView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/employees/:id/edit',
    name: 'EmployeeFormEdit',
    component: () => import('../views/EmployeeFormView.vue'),
    meta: { requiresAuth: true, roles: ['HRAdmin'] }
  },
  {
    path: '/departments',
    name: 'Departments',
    component: () => import('../views/DepartmentsView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/departments/new',
    name: 'DepartmentForm',
    component: () => import('../views/DepartmentFormView.vue'),
    meta: { requiresAuth: true, roles: ['HRAdmin'] }
  },
  {
    path: '/departments/:id',
    name: 'DepartmentDetail',
    component: () => import('../views/DepartmentFormView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/departments/:id/edit',
    name: 'DepartmentFormEdit',
    component: () => import('../views/DepartmentFormView.vue'),
    meta: { requiresAuth: true, roles: ['HRAdmin'] }
  },
  {
    path: '/departments/:id/employees',
    name: 'DepartmentEmployees',
    component: () => import('../views/DepartmentEmployeesView.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/attendance',
    name: 'Attendance',
    component: () => import('../views/AttendanceView.vue'),
    meta: { requiresAuth: true, roles: ['HRAdmin', 'Manager'] }
  },
  {
    path: '/attendance/new',
    name: 'AttendanceForm',
    component: () => import('../views/AttendanceFormView.vue'),
    meta: { requiresAuth: true, roles: ['HRAdmin', 'Manager'] }
  },
  {
    path: '/attendance/:id/edit',
    name: 'AttendanceFormEdit',
    component: () => import('../views/AttendanceFormView.vue'),
    meta: { requiresAuth: true, roles: ['HRAdmin', 'Manager'] }
  },
  {
    path: '/salary',
    name: 'Salary',
    component: () => import('../views/SalaryView.vue'),
    meta: { requiresAuth: true, roles: ['HRAdmin', 'PayrollOfficer'] }
  },
  {
    path: '/salary/:employeeId/:month',
    name: 'EmployeeSalaryDetail',
    component: () => import('../views/EmployeeSalaryDetailView.vue'),
    meta: { requiresAuth: true, roles: ['HRAdmin', 'PayrollOfficer'] }
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// Navigation guard to check authentication
router.beforeEach((to, from, next) => {
  const authStore = useAuthStore()
  const requiresAuth = to.meta.requiresAuth !== false
  const requiredRoles = to.meta.roles

  // Check if route requires authentication
  if (requiresAuth) {
    // Check if user is authenticated
    if (!authStore.isAuthenticated) {
      // Redirect to login
      next({ name: 'Login', query: { redirect: to.fullPath } })
      return
    }

    // Check role-based access
    if (requiredRoles && requiredRoles.length > 0) {
      const userRole = authStore.userRole
      if (!requiredRoles.includes(userRole)) {
        // User doesn't have required role, redirect to dashboard
        next({ name: 'Dashboard' })
        return
      }
    }
  } else {
    // If user is authenticated and trying to access login, redirect to dashboard
    if (to.name === 'Login' && authStore.isAuthenticated) {
      next({ name: 'Dashboard' })
      return
    }
  }

  next()
})

export default router
