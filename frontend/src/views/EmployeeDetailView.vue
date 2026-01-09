<template>
  <MainLayout>
    <div class="employee-detail-view">
      <div v-if="loading" class="loading-state">Loading employee details...</div>
      <div v-else-if="error" class="error-state">{{ error }}</div>
      <div v-else-if="employee" class="detail-container">
        <!-- Header with actions -->
        <div class="detail-header">
          <button class="back-button" @click="goBack">← Back to Employees</button>
          <div v-if="isHRAdmin" class="action-buttons">
            <button class="edit-button" @click="editEmployee">Edit Profile</button>
            <button class="deactivate-button" @click="deactivateEmployee">Deactivate</button>
          </div>
        </div>

        <!-- Employee Profile -->
        <div class="profile-section">
          <div class="profile-photo">
            <div class="photo-placeholder">
              {{ getInitials(employee.fullName) }}
            </div>
          </div>
          <div class="profile-info">
            <h1 class="employee-name">{{ employee.fullName }}</h1>
            <p class="employee-role">{{ employee.role }}</p>
          </div>
        </div>

        <!-- Information Cards -->
        <div class="info-grid">
          <!-- Personal Information -->
          <div class="info-card">
            <h2 class="card-title">Personal Information</h2>
            <div class="info-row">
              <span class="info-label">Employee ID:</span>
              <span class="info-value">{{ employee.id }}</span>
            </div>
            <div class="info-row">
              <span class="info-label">Full Name:</span>
              <span class="info-value">{{ employee.fullName }}</span>
            </div>
            <div class="info-row">
              <span class="info-label">Email:</span>
              <span class="info-value">{{ employee.email }}</span>
            </div>
            <div class="info-row">
              <span class="info-label">Phone:</span>
              <span class="info-value">{{ employee.phoneNumber || 'N/A' }}</span>
            </div>
            <div class="info-row">
              <span class="info-label">Base Salary:</span>
              <span class="info-value">${{ formatSalary(employee.salaryBase) }}</span>
            </div>
          </div>

          <!-- Job Information -->
          <div class="info-card">
            <h2 class="card-title">Job Information</h2>
            <div class="info-row">
              <span class="info-label">Start Date:</span>
              <span class="info-value">{{ formatDate(employee.startDate) }}</span>
            </div>
            <div class="info-row">
              <span class="info-label">Department:</span>
              <span class="info-value">{{ employee.departmentName || 'No Department' }}</span>
            </div>
            <div class="info-row">
              <span class="info-label">Role:</span>
              <span class="info-value">{{ employee.role }}</span>
            </div>
            <div class="info-row">
              <span class="info-label">Status:</span>
              <span class="info-value">
                <span :class="['status-badge', employee.status?.toLowerCase()]">
                  {{ employee.status || 'Active' }}
                </span>
              </span>
            </div>
          </div>

          <!-- Attendance Summary -->
          <div class="info-card attendance-card">
            <h2 class="card-title">Attendance Summary</h2>
            <div class="attendance-stats">
              <div class="stat-item">
                <div class="stat-value absent">{{ employee.absentDays || 0 }}</div>
                <div class="stat-label">Absent Days</div>
              </div>
              <div class="stat-divider"></div>
              <div class="stat-item">
                <div class="stat-value late">{{ employee.lateDays || 0 }}</div>
                <div class="stat-label">Late Days</div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </MainLayout>
</template>

<script>
import { computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import MainLayout from '../components/MainLayout.vue'
import { useEmployeeStore } from '../store/employeeStore'
import { useAuthStore } from '../store/authStore'

export default {
  name: 'EmployeeDetailView',
  components: {
    MainLayout
  },
  setup() {
    const route = useRoute()
    const router = useRouter()
    const employeeStore = useEmployeeStore()
    const authStore = useAuthStore()

    const employeeId = computed(() => route.params.id)
    const employee = computed(() => employeeStore.currentEmployee)
    const loading = computed(() => employeeStore.loading)
    const error = computed(() => employeeStore.error)
    const isHRAdmin = computed(() => authStore.userRole === 'HRAdmin')

    const getInitials = (name) => {
      if (!name) return '?'
      const parts = name.split(' ')
      if (parts.length >= 2) {
        return `${parts[0][0]}${parts[1][0]}`.toUpperCase()
      }
      return name.substring(0, 2).toUpperCase()
    }

    const formatDate = (dateString) => {
      if (!dateString) return 'N/A'
      const date = new Date(dateString)
      return date.toLocaleDateString('en-US', { 
        year: 'numeric', 
        month: 'long', 
        day: 'numeric' 
      })
    }

    const formatSalary = (salary) => {
      if (!salary) return '0.00'
      return parseFloat(salary).toLocaleString('en-US', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
      })
    }

    const goBack = () => {
      router.push({ name: 'Employees' })
    }

    const editEmployee = () => {
      router.push({ name: 'EmployeeFormEdit', params: { id: employeeId.value } })
    }

    const deactivateEmployee = async () => {
      if (confirm(`Are you sure you want to deactivate ${employee.value.fullName}?`)) {
        const result = await employeeStore.deleteEmployee(employeeId.value)
        if (result.success) {
          alert('Employee deactivated successfully')
          goBack()
        } else {
          alert(`Failed to deactivate employee: ${result.error}`)
        }
      }
    }

    onMounted(async () => {
      await employeeStore.fetchEmployee(employeeId.value)
    })

    return {
      employee,
      loading,
      error,
      isHRAdmin,
      getInitials,
      formatDate,
      formatSalary,
      goBack,
      editEmployee,
      deactivateEmployee
    }
  }
}
</script>

<style scoped>
.employee-detail-view {
  max-width: 1200px;
  animation: fadeIn 0.4s ease-in;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(10px); }
  to { opacity: 1; transform: translateY(0); }
}

.loading-state,
.error-state {
  padding: var(--spacing-4xl);
  text-align: center;
  color: var(--color-gray-600);
  font-size: var(--font-size-base);
}

.error-state {
  color: var(--color-danger);
  font-weight: 500;
}

.detail-container {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-2xl);
}

.detail-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  flex-wrap: wrap;
  gap: var(--spacing-lg);
}

.back-button {
  padding: var(--spacing-sm) var(--spacing-xl);
  background: var(--color-white);
  border: 1px solid var(--color-gray-300);
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-family: var(--font-family);
  font-weight: 500;
  cursor: pointer;
  transition: all var(--transition-base);
  color: var(--color-gray-700);
}

.back-button:hover {
  background-color: var(--color-gray-50);
  border-color: var(--color-gray-400);
  transform: translateX(-4px);
}

.action-buttons {
  display: flex;
  gap: var(--spacing-md);
}

.edit-button,
.deactivate-button {
  padding: var(--spacing-sm) var(--spacing-xl);
  border: none;
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-weight: 600;
  font-family: var(--font-family);
  cursor: pointer;
  transition: all var(--transition-base);
  box-shadow: var(--shadow-md);
}

.edit-button {
  background: var(--bg-gradient-primary);
  color: var(--color-white);
}

.edit-button:hover {
  transform: translateY(-2px);
  box-shadow: var(--shadow-lg);
}

.deactivate-button {
  background: linear-gradient(135deg, var(--color-danger) 0%, #c82333 100%);
  color: var(--color-white);
}

.deactivate-button:hover {
  transform: translateY(-2px);
  box-shadow: 0 4px 16px rgba(220, 53, 69, 0.3);
}

.profile-section {
  display: flex;
  align-items: center;
  gap: var(--spacing-2xl);
  padding: var(--spacing-4xl);
  background: var(--color-white);
  border-radius: var(--radius-xl);
  box-shadow: var(--shadow-lg);
  transition: all var(--transition-base);
  position: relative;
  overflow: hidden;
}

.profile-section::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 4px;
  background: var(--bg-gradient-primary);
}

.profile-section:hover {
  box-shadow: var(--shadow-xl);
  transform: translateY(-2px);
}

.profile-photo {
  flex-shrink: 0;
}

.photo-placeholder {
  width: 120px;
  height: 120px;
  border-radius: var(--radius-full);
  background: var(--bg-gradient-primary);
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: var(--font-size-5xl);
  font-weight: 700;
  color: var(--color-white);
  box-shadow: var(--shadow-lg);
  transition: transform var(--transition-base);
}

.profile-section:hover .photo-placeholder {
  transform: scale(1.05);
}

.profile-info {
  flex: 1;
}

.employee-name {
  font-size: var(--font-size-5xl);
  font-weight: 700;
  color: var(--color-gray-900);
  margin: 0 0 var(--spacing-sm) 0;
}

.employee-role {
  font-size: var(--font-size-xl);
  color: var(--color-gray-600);
  margin: 0;
  font-weight: 500;
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(350px, 1fr));
  gap: var(--spacing-2xl);
}

.info-card {
  background: var(--color-white);
  border-radius: var(--radius-xl);
  padding: var(--spacing-2xl);
  box-shadow: var(--shadow-md);
  transition: all var(--transition-base);
}

.info-card:hover {
  box-shadow: var(--shadow-lg);
  transform: translateY(-2px);
}

.card-title {
  font-size: var(--font-size-2xl);
  font-weight: 600;
  color: var(--color-gray-900);
  margin: 0 0 var(--spacing-xl) 0;
  padding-bottom: var(--spacing-md);
  border-bottom: 2px solid var(--color-gray-100);
}

.info-row {
  display: flex;
  justify-content: space-between;
  padding: var(--spacing-md) 0;
  border-bottom: 1px solid var(--color-gray-50);
  transition: background-color var(--transition-base);
}

.info-row:hover {
  background-color: var(--color-gray-50);
  padding-left: var(--spacing-sm);
  padding-right: var(--spacing-sm);
  margin-left: calc(-1 * var(--spacing-sm));
  margin-right: calc(-1 * var(--spacing-sm));
  border-radius: var(--radius-md);
}

.info-row:last-child {
  border-bottom: none;
}

.info-label {
  font-size: var(--font-size-base);
  color: var(--color-gray-600);
  font-weight: 500;
}

.info-value {
  font-size: var(--font-size-base);
  color: var(--color-gray-900);
  font-weight: 600;
}

.status-badge {
  padding: var(--spacing-xs) var(--spacing-md);
  border-radius: var(--radius-full);
  font-size: var(--font-size-xs);
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.status-badge.active {
  background-color: var(--color-success-light);
  color: #155724;
}

.status-badge.inactive {
  background-color: var(--color-danger-light);
  color: #721c24;
}

.attendance-card {
  grid-column: span 1;
}

.attendance-stats {
  display: flex;
  align-items: center;
  justify-content: space-around;
  padding: var(--spacing-xl) 0;
}

.stat-item {
  text-align: center;
  transition: transform var(--transition-base);
}

.stat-item:hover {
  transform: scale(1.05);
}

.stat-value {
  font-size: var(--font-size-5xl);
  font-weight: 700;
  margin-bottom: var(--spacing-sm);
  line-height: 1;
}

.stat-value.absent {
  color: var(--color-danger);
}

.stat-value.late {
  color: var(--color-warning);
}

.stat-label {
  font-size: var(--font-size-base);
  color: var(--color-gray-600);
  font-weight: 500;
}

.stat-divider {
  width: 1px;
  height: 60px;
  background-color: var(--color-gray-200);
}

/* Responsive Design */
@media (max-width: 768px) {
  .profile-section {
    flex-direction: column;
    text-align: center;
    padding: var(--spacing-2xl);
  }
  
  .employee-name {
    font-size: var(--font-size-4xl);
  }
  
  .info-grid {
    grid-template-columns: 1fr;
  }
  
  .detail-header {
    flex-direction: column;
    align-items: stretch;
  }
  
  .action-buttons {
    width: 100%;
  }
  
  .edit-button,
  .deactivate-button {
    flex: 1;
  }
}

@media (max-width: 576px) {
  .photo-placeholder {
    width: 100px;
    height: 100px;
    font-size: var(--font-size-4xl);
  }
  
  .attendance-stats {
    flex-direction: column;
    gap: var(--spacing-2xl);
  }
  
  .stat-divider {
    width: 60px;
    height: 1px;
  }
}
</style>
