<template>
  <MainLayout>
    <div class="department-employees-view">
      <!-- Breadcrumb Navigation -->
      <div class="breadcrumb">
        <span class="breadcrumb-link" @click="navigateToDepartments">Departments</span>
        <span class="breadcrumb-separator">/</span>
        <span class="breadcrumb-current">{{ departmentName }}</span>
      </div>

      <div class="page-header">
        <h1 class="page-title">{{ departmentName }} - Employees</h1>
      </div>

      <div class="table-card">
        <div v-if="loading" class="loading-state">Loading employees...</div>
        <div v-else-if="error" class="error-state">{{ error }}</div>
        <DataTable
          v-else
          :columns="columns"
          :data="employees"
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
import { useRouter, useRoute } from 'vue-router'
import MainLayout from '../components/MainLayout.vue'
import DataTable from '../components/DataTable.vue'
import { useDepartmentStore } from '../store/departmentStore'

export default {
  name: 'DepartmentEmployeesView',
  components: {
    MainLayout,
    DataTable
  },
  setup() {
    const router = useRouter()
    const route = useRoute()
    const departmentStore = useDepartmentStore()
    
    const departmentId = computed(() => route.params.id)
    const departmentName = ref('Department')

    const columns = [
      { key: 'id', label: 'ID', sortable: true },
      { key: 'fullName', label: 'Name', sortable: true },
      { key: 'email', label: 'Email address', sortable: true }
    ]

    const actions = [
      { name: 'view', icon: '👁️', label: 'View', class: 'view' }
    ]

    const loading = computed(() => departmentStore.loading)
    const error = computed(() => departmentStore.error)
    const employees = computed(() => departmentStore.departmentEmployees)

    const handleAction = ({ action, row }) => {
      if (action === 'view') {
        navigateToDetail(row.id)
      }
    }

    const navigateToDetail = (id) => {
      router.push({ name: 'EmployeeDetail', params: { id } })
    }

    const navigateToDepartments = () => {
      router.push({ name: 'Departments' })
    }

    onMounted(async () => {
      // Fetch department details to get the name
      const deptResult = await departmentStore.fetchDepartment(departmentId.value)
      if (deptResult.success && departmentStore.currentDepartment) {
        departmentName.value = departmentStore.currentDepartment.name
      }
      
      // Fetch employees for this department
      await departmentStore.fetchDepartmentEmployees(departmentId.value)
    })

    return {
      departmentName,
      employees,
      columns,
      actions,
      loading,
      error,
      handleAction,
      navigateToDetail,
      navigateToDepartments
    }
  }
}
</script>

<style scoped>
.department-employees-view {
  max-width: 1400px;
}

.breadcrumb {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 16px;
  font-size: 14px;
}

.breadcrumb-link {
  color: #667eea;
  cursor: pointer;
  transition: color 0.2s;
}

.breadcrumb-link:hover {
  color: #5568d3;
  text-decoration: underline;
}

.breadcrumb-separator {
  color: #6c757d;
}

.breadcrumb-current {
  color: #212529;
  font-weight: 500;
}

.page-header {
  margin-bottom: 24px;
}

.page-title {
  font-size: 32px;
  font-weight: 700;
  color: #212529;
  margin: 0;
}

.table-card {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  overflow: hidden;
}

.loading-state,
.error-state {
  padding: 40px;
  text-align: center;
  color: #6c757d;
}

.error-state {
  color: #dc3545;
}

.employee-name {
  color: #667eea;
  cursor: pointer;
  font-weight: 500;
  transition: color 0.2s;
}

.employee-name:hover {
  color: #5568d3;
  text-decoration: underline;
}

.email-cell {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.email-primary {
  font-size: 14px;
  color: #212529;
}

.email-secondary {
  display: flex;
  gap: 12px;
  font-size: 12px;
}

.role-badge {
  padding: 2px 8px;
  background-color: #e7f3ff;
  color: #0066cc;
  border-radius: 4px;
  font-weight: 500;
}

.department-text {
  color: #6c757d;
}
</style>
