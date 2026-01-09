<template>
  <MainLayout>
    <div class="departments-view">
      <div class="page-header">
        <h1 class="page-title">Departments</h1>
        <button 
          v-if="isHRAdmin" 
          class="add-button"
          @click="navigateToAddDepartment"
        >
          <span class="button-icon">+</span>
          Add Department
        </button>
      </div>

      <div class="table-card">
        <div v-if="loading" class="loading-state">Loading departments...</div>
        <div v-else-if="error" class="error-state">{{ error }}</div>
        <DataTable
          v-else
          :columns="columns"
          :data="departments"
          :actions="actions"
          @action="handleAction"
        >
          <template #cell-name="{ row }">
            <span class="department-name" @click="navigateToDepartmentEmployees(row.id)">
              {{ row.name }}
            </span>
          </template>
          <template #cell-createdAt="{ row }">
            {{ formatDate(row.createdAt) }}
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
import { useDepartmentStore } from '../store/departmentStore'
import { useAuthStore } from '../store/authStore'

export default {
  name: 'DepartmentsView',
  components: {
    MainLayout,
    DataTable
  },
  setup() {
    const router = useRouter()
    const departmentStore = useDepartmentStore()
    const authStore = useAuthStore()

    const columns = [
      { key: 'id', label: 'ID', sortable: true },
      { key: 'name', label: 'Department Name', sortable: true },
      { key: 'manager', label: 'Manager', sortable: true },
      { key: 'createdAt', label: 'Date of Join', sortable: true }
    ]

    const actions = [
      { name: 'view', icon: '👁️', label: 'View', class: 'view' },
      { name: 'delete', icon: '🗑️', label: 'Delete', class: 'delete' }
    ]

    const isHRAdmin = computed(() => authStore.userRole === 'HRAdmin')
    
    const loading = computed(() => departmentStore.loading)
    const error = computed(() => departmentStore.error)
    const departments = computed(() => departmentStore.departments)

    const formatDate = (dateString) => {
      if (!dateString) return '-'
      const date = new Date(dateString)
      return date.toLocaleDateString('en-US', { 
        year: 'numeric', 
        month: 'short', 
        day: 'numeric' 
      })
    }

    const handleAction = async ({ action, row }) => {
      if (action === 'view') {
        navigateToDepartmentEmployees(row.id)
      } else if (action === 'delete') {
        if (confirm(`Are you sure you want to delete ${row.name}?`)) {
          const result = await departmentStore.deleteDepartment(row.id)
          if (result.success) {
            alert('Department deleted successfully')
          } else {
            alert(`Failed to delete department: ${result.error}`)
          }
        }
      }
    }

    const navigateToDepartmentEmployees = (id) => {
      router.push({ name: 'DepartmentEmployees', params: { id } })
    }

    const navigateToAddDepartment = () => {
      router.push({ name: 'DepartmentForm' })
    }

    onMounted(async () => {
      await departmentStore.fetchDepartments()
    })

    return {
      departments,
      columns,
      actions,
      loading,
      error,
      isHRAdmin,
      handleAction,
      navigateToDepartmentEmployees,
      navigateToAddDepartment,
      formatDate
    }
  }
}
</script>

<style scoped>
.departments-view {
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

.department-name {
  color: var(--color-primary);
  cursor: pointer;
  font-weight: 600;
  transition: all var(--transition-base);
  position: relative;
  display: inline-block;
}

.department-name::after {
  content: '';
  position: absolute;
  bottom: -2px;
  left: 0;
  width: 0;
  height: 2px;
  background: var(--color-primary);
  transition: width var(--transition-base);
}

.department-name:hover {
  color: var(--color-primary-dark);
}

.department-name:hover::after {
  width: 100%;
}

/* Responsive Design */
@media (max-width: 768px) {
  .page-title {
    font-size: var(--font-size-4xl);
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
