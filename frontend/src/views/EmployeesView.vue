<template>
  <MainLayout>
    <div class="employees-view">
      <div class="page-header">
        <h1 class="page-title">Onboarded Employees</h1>
        <button 
          v-if="isHRAdmin" 
          class="add-button"
          @click="navigateToAddEmployee"
        >
          <span class="button-icon">+</span>
          Add Employee
        </button>
      </div>

      <!-- Search and Filter -->
      <div class="search-filter-bar">
        <input
          v-model="searchQuery"
          type="text"
          placeholder="Search by name, email, or department..."
          class="search-input"
        />
      </div>

      <div class="table-card">
        <div v-if="loading" class="loading-state">Loading employees...</div>
        <div v-else-if="error" class="error-state">{{ error }}</div>
        <DataTable
          v-else
          :columns="columns"
          :data="filteredEmployees"
          :actions="actions"
          @action="handleAction"
        >
          <template #cell-fullName="{ row }">
            <span class="employee-name" @click="navigateToDetail(row.id)">
              {{ row.fullName }}
            </span>
          </template>
          <template #cell-email="{ row }">
            <div class="email-cell">
              <div class="email-primary">{{ row.email }}</div>
              <div class="email-secondary">
                <span class="role-badge">{{ row.role }}</span>
                <span class="department-text">{{ row.departmentName || 'No Department' }}</span>
              </div>
            </div>
          </template>
        </DataTable>
      </div>
    </div>
  </MainLayout>
</template>

<script>
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import MainLayout from '../components/MainLayout.vue'
import DataTable from '../components/DataTable.vue'
import { useEmployeeStore } from '../store/employeeStore'
import { useAuthStore } from '../store/authStore'

export default {
  name: 'EmployeesView',
  components: {
    MainLayout,
    DataTable
  },
  setup() {
    const router = useRouter()
    const employeeStore = useEmployeeStore()
    const authStore = useAuthStore()
    
    const searchQuery = ref('')

    const columns = [
      { key: 'id', label: 'ID', sortable: true },
      { key: 'fullName', label: 'Name', sortable: true },
      { key: 'email', label: 'Email address', sortable: true }
    ]

    const actions = [
      { name: 'view', icon: '👁️', label: 'View', class: 'view' },
      { name: 'delete', icon: '🗑️', label: 'Delete', class: 'delete' }
    ]

    const isHRAdmin = computed(() => authStore.userRole === 'HRAdmin')
    
    const loading = computed(() => employeeStore.loading)
    const error = computed(() => employeeStore.error)
    const employees = computed(() => employeeStore.employees)

    const filteredEmployees = computed(() => {
      if (!searchQuery.value) return employees.value

      const query = searchQuery.value.toLowerCase()
      return employees.value.filter(emp => 
        emp.fullName?.toLowerCase().includes(query) ||
        emp.email?.toLowerCase().includes(query) ||
        emp.departmentName?.toLowerCase().includes(query) ||
        emp.role?.toLowerCase().includes(query)
      )
    })

    const handleAction = async ({ action, row }) => {
      if (action === 'view') {
        navigateToDetail(row.id)
      } else if (action === 'delete') {
        if (confirm(`Are you sure you want to deactivate ${row.fullName}?`)) {
          const result = await employeeStore.deleteEmployee(row.id)
          if (result.success) {
            alert('Employee deactivated successfully')
          } else {
            alert(`Failed to deactivate employee: ${result.error}`)
          }
        }
      }
    }

    const navigateToDetail = (id) => {
      router.push({ name: 'EmployeeDetail', params: { id } })
    }

    const navigateToAddEmployee = () => {
      router.push({ name: 'EmployeeForm' })
    }

    onMounted(async () => {
      await employeeStore.fetchEmployees()
    })

    return {
      searchQuery,
      employees,
      filteredEmployees,
      columns,
      actions,
      loading,
      error,
      isHRAdmin,
      handleAction,
      navigateToDetail,
      navigateToAddEmployee
    }
  }
}
</script>

<style scoped>
.employees-view {
  max-width: 1400px;
  animation: fadeIn 0.4s ease-in;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(10px); }
  to { opacity: 1; transform: translateY(0); }
}

.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: var(--spacing-2xl);
  flex-wrap: wrap;
  gap: var(--spacing-lg);
}

.page-title {
  font-size: var(--font-size-5xl);
  font-weight: 700;
  color: var(--color-gray-900);
  margin: 0;
  position: relative;
  padding-bottom: var(--spacing-sm);
}

.page-title::after {
  content: '';
  position: absolute;
  bottom: 0;
  left: 0;
  width: 60px;
  height: 4px;
  background: var(--bg-gradient-primary);
  border-radius: var(--radius-full);
}

.add-button {
  display: flex;
  align-items: center;
  gap: var(--spacing-sm);
  padding: var(--spacing-md) var(--spacing-2xl);
  background: var(--bg-gradient-primary);
  color: var(--color-white);
  border: none;
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-weight: 600;
  font-family: var(--font-family);
  cursor: pointer;
  transition: all var(--transition-base);
  box-shadow: var(--shadow-md);
}

.add-button:hover {
  transform: translateY(-2px);
  box-shadow: var(--shadow-lg);
}

.add-button:active {
  transform: translateY(0);
}

.button-icon {
  font-size: var(--font-size-xl);
  font-weight: bold;
}

.search-filter-bar {
  margin-bottom: var(--spacing-xl);
}

.search-input {
  width: 100%;
  max-width: 400px;
  padding: var(--spacing-md) var(--spacing-lg);
  border: 1px solid var(--color-gray-300);
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-family: var(--font-family);
  background: var(--color-white);
  transition: all var(--transition-base);
  box-shadow: var(--shadow-sm);
}

.search-input:focus {
  outline: none;
  border-color: var(--color-primary);
  box-shadow: 0 0 0 3px var(--color-primary-bg);
}

.search-input::placeholder {
  color: var(--color-gray-500);
}

.table-card {
  background: var(--color-white);
  border-radius: var(--radius-xl);
  box-shadow: var(--shadow-md);
  overflow: hidden;
  transition: box-shadow var(--transition-base);
}

.table-card:hover {
  box-shadow: var(--shadow-lg);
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

.employee-name {
  color: var(--color-primary);
  cursor: pointer;
  font-weight: 600;
  transition: all var(--transition-base);
  position: relative;
  display: inline-block;
}

.employee-name::after {
  content: '';
  position: absolute;
  bottom: -2px;
  left: 0;
  width: 0;
  height: 2px;
  background: var(--color-primary);
  transition: width var(--transition-base);
}

.employee-name:hover {
  color: var(--color-primary-dark);
}

.employee-name:hover::after {
  width: 100%;
}

.email-cell {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-xs);
}

.email-primary {
  font-size: var(--font-size-base);
  color: var(--color-gray-900);
  font-weight: 500;
}

.email-secondary {
  display: flex;
  gap: var(--spacing-md);
  font-size: var(--font-size-sm);
  align-items: center;
}

.role-badge {
  padding: 2px var(--spacing-sm);
  background-color: #e7f3ff;
  color: #0066cc;
  border-radius: var(--radius-sm);
  font-weight: 600;
  font-size: var(--font-size-xs);
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.department-text {
  color: var(--color-gray-600);
  font-weight: 500;
}

/* Responsive Design */
@media (max-width: 768px) {
  .page-title {
    font-size: var(--font-size-4xl);
  }
  
  .search-input {
    max-width: 100%;
  }
}

@media (max-width: 576px) {
  .page-header {
    flex-direction: column;
    align-items: stretch;
  }
  
  .add-button {
    width: 100%;
    justify-content: center;
  }
}
</style>
