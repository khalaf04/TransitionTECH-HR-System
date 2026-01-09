<template>
  <MainLayout>
    <div class="attendance-view">
      <div class="page-header">
        <h1 class="page-title">Attendance Records</h1>
        <button 
          v-if="canLogAttendance" 
          class="add-button"
          @click="navigateToLogAttendance"
        >
          <span class="button-icon">+</span>
          Log Attendance
        </button>
      </div>

      <!-- Filters -->
      <div class="filters-bar">
        <div class="filter-group">
          <label for="employeeFilter" class="filter-label">Employee</label>
          <select
            id="employeeFilter"
            v-model="filters.employeeId"
            class="filter-input"
            @change="applyFilters"
          >
            <option :value="null">All Employees</option>
            <option 
              v-for="emp in employees" 
              :key="emp.id" 
              :value="emp.id"
            >
              {{ emp.fullName }}
            </option>
          </select>
        </div>

        <div class="filter-group">
          <label for="fromDate" class="filter-label">From Date</label>
          <input
            id="fromDate"
            v-model="filters.from"
            type="date"
            class="filter-input"
            @change="applyFilters"
          />
        </div>

        <div class="filter-group">
          <label for="toDate" class="filter-label">To Date</label>
          <input
            id="toDate"
            v-model="filters.to"
            type="date"
            class="filter-input"
            @change="applyFilters"
          />
        </div>

        <button @click="clearFilters" class="clear-button">Clear Filters</button>
      </div>

      <div class="table-card">
        <div v-if="loading" class="loading-state">Loading attendance records...</div>
        <div v-else-if="error" class="error-state">{{ error }}</div>
        <DataTable
          v-else
          :columns="columns"
          :data="attendances"
          :actions="actions"
          @action="handleAction"
        >
          <template #cell-date="{ row }">
            {{ formatDate(row.date) }}
          </template>
          <template #cell-checkIn="{ row }">
            {{ formatTime(row.checkIn) }}
          </template>
          <template #cell-checkOut="{ row }">
            {{ formatTime(row.checkOut) }}
          </template>
          <template #cell-status="{ row }">
            <span :class="['status-badge', `status-${row.status?.toLowerCase()}`]">
              {{ row.status }}
            </span>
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
import { useAttendanceStore } from '../store/attendanceStore'
import { useAuthStore } from '../store/authStore'
import employeeService from '../services/employeeService'

export default {
  name: 'AttendanceView',
  components: {
    MainLayout,
    DataTable
  },
  setup() {
    const router = useRouter()
    const attendanceStore = useAttendanceStore()
    const authStore = useAuthStore()

    const employees = ref([])
    const filters = ref({
      employeeId: null,
      from: '',
      to: ''
    })

    const columns = [
      { key: 'employeeName', label: 'Employee Name', sortable: true },
      { key: 'date', label: 'Date', sortable: true },
      { key: 'checkIn', label: 'Check In', sortable: false },
      { key: 'checkOut', label: 'Check Out', sortable: false },
      { key: 'status', label: 'Status', sortable: true },
      { key: 'lateMinutes', label: 'Late Minutes', sortable: true }
    ]

    const actions = [
      { name: 'edit', icon: '✏️', label: 'Edit', class: 'view' }
    ]

    const canLogAttendance = computed(() => {
      const role = authStore.userRole
      return role === 'HRAdmin' || role === 'Manager'
    })

    const loading = computed(() => attendanceStore.loading)
    const error = computed(() => attendanceStore.error)
    const attendances = computed(() => attendanceStore.attendances)

    const formatDate = (dateString) => {
      if (!dateString) return '-'
      const date = new Date(dateString)
      return date.toLocaleDateString('en-US', { 
        year: 'numeric', 
        month: 'short', 
        day: 'numeric' 
      })
    }

    const formatTime = (timeString) => {
      if (!timeString) return '-'
      const date = new Date(timeString)
      return date.toLocaleTimeString('en-US', { 
        hour: '2-digit', 
        minute: '2-digit',
        hour12: true
      })
    }

    const applyFilters = async () => {
      const filterParams = {}
      if (filters.value.employeeId) {
        filterParams.employeeId = filters.value.employeeId
      }
      if (filters.value.from) {
        filterParams.from = filters.value.from
      }
      if (filters.value.to) {
        filterParams.to = filters.value.to
      }
      await attendanceStore.fetchAttendances(filterParams)
    }

    const clearFilters = async () => {
      filters.value = {
        employeeId: null,
        from: '',
        to: ''
      }
      await attendanceStore.fetchAttendances()
    }

    const handleAction = async ({ action, row }) => {
      if (action === 'edit') {
        router.push({ name: 'AttendanceForm', params: { id: row.id } })
      }
    }

    const navigateToLogAttendance = () => {
      router.push({ name: 'AttendanceForm' })
    }

    const loadEmployees = async () => {
      try {
        employees.value = await employeeService.getAll()
      } catch (error) {
        console.error('Failed to load employees:', error)
      }
    }

    onMounted(async () => {
      await loadEmployees()
      await attendanceStore.fetchAttendances()
    })

    return {
      filters,
      employees,
      attendances,
      columns,
      actions,
      loading,
      error,
      canLogAttendance,
      formatDate,
      formatTime,
      applyFilters,
      clearFilters,
      handleAction,
      navigateToLogAttendance
    }
  }
}
</script>

<style scoped>
.attendance-view {
  max-width: 1400px;
}

.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 24px;
}

.page-title {
  font-size: 32px;
  font-weight: 700;
  color: #212529;
  margin: 0;
}

.add-button {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 12px 24px;
  background-color: #667eea;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 14px;
  font-weight: 600;
  cursor: pointer;
  transition: background-color 0.2s;
}

.add-button:hover {
  background-color: #5568d3;
}

.button-icon {
  font-size: 18px;
}

.filters-bar {
  display: flex;
  gap: 16px;
  margin-bottom: 20px;
  flex-wrap: wrap;
  align-items: flex-end;
}

.filter-group {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.filter-label {
  font-size: 13px;
  font-weight: 600;
  color: #495057;
}

.filter-input {
  padding: 10px 14px;
  border: 1px solid #dee2e6;
  border-radius: 8px;
  font-size: 14px;
  min-width: 200px;
  transition: border-color 0.2s;
}

.filter-input:focus {
  outline: none;
  border-color: #667eea;
}

.clear-button {
  padding: 10px 20px;
  background: white;
  border: 1px solid #dee2e6;
  border-radius: 8px;
  font-size: 14px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.clear-button:hover {
  background-color: #f8f9fa;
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

.status-badge {
  padding: 4px 12px;
  border-radius: 12px;
  font-size: 12px;
  font-weight: 600;
  text-transform: uppercase;
}

.status-present {
  background-color: #d4edda;
  color: #155724;
}

.status-absent {
  background-color: #f8d7da;
  color: #721c24;
}

.status-late {
  background-color: #fff3cd;
  color: #856404;
}

.status-holiday {
  background-color: #d1ecf1;
  color: #0c5460;
}
</style>
