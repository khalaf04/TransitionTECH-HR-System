<template>
  <MainLayout>
    <div class="salary-view">
      <div class="page-header">
        <h1 class="page-title">Salary Management</h1>
      </div>

      <div class="content-card">
        <!-- Month Selector and Actions -->
        <div class="controls-section">
          <div class="month-selector">
            <label for="month-input">Select Month:</label>
            <input 
              id="month-input"
              type="month" 
              v-model="selectedMonth"
              class="month-input"
            />
          </div>
          
          <div class="action-buttons">
            <button 
              @click="handleCalculate" 
              :disabled="loading || !selectedMonth"
              class="btn btn-primary"
            >
              {{ loading ? 'Calculating...' : 'Calculate' }}
            </button>
            
            <button 
              @click="handleExport" 
              :disabled="loading || payrollItems.length === 0"
              class="btn btn-success"
            >
              Export CSV
            </button>
          </div>
        </div>

        <!-- Error Message -->
        <div v-if="error" class="error-message">
          {{ error }}
        </div>

        <!-- Payroll Table -->
        <div v-if="payrollItems.length > 0" class="table-section">
          <DataTable
            :columns="columns"
            :data="payrollItems"
            :pagination="true"
            :pageSize="20"
          >
            <!-- Clickable employee name -->
            <template #cell-employeeName="{ value, row }">
              <a 
                @click.prevent="navigateToEmployeeSalary(row.employeeId, selectedMonth)"
                class="employee-link"
              >
                {{ value }}
              </a>
            </template>
            
            <!-- Custom formatting for currency columns -->
            <template #cell-baseSalary="{ value }">
              {{ formatCurrency(value) }}
            </template>
            <template #cell-employeeSocialSecurity="{ value }">
              {{ formatCurrency(value) }}
            </template>
            <template #cell-employerSocialSecurity="{ value }">
              {{ formatCurrency(value) }}
            </template>
            <template #cell-ot125Amount="{ value }">
              {{ formatCurrency(value) }}
            </template>
            <template #cell-ot150Amount="{ value }">
              {{ formatCurrency(value) }}
            </template>
            <template #cell-absenceDeduction="{ value }">
              {{ formatCurrency(value) }}
            </template>
            <template #cell-lateDeduction="{ value }">
              {{ formatCurrency(value) }}
            </template>
            <template #cell-shortLeaveDeduction="{ value }">
              {{ formatCurrency(value) }}
            </template>
            <template #cell-totalBonuses="{ value }">
              {{ formatCurrency(value) }}
            </template>
            <template #cell-totalDeductions="{ value }">
              {{ formatCurrency(value) }}
            </template>
            <template #cell-netSalary="{ value }">
              <strong class="net-salary">{{ formatCurrency(value) }}</strong>
            </template>
            
            <!-- Custom formatting for hours -->
            <template #cell-regularOTHours="{ value }">
              {{ formatHours(value) }}
            </template>
            <template #cell-holidayOTHours="{ value }">
              {{ formatHours(value) }}
            </template>
            <template #cell-lateHours="{ value }">
              {{ formatHours(value) }}
            </template>
            <template #cell-shortLeaveHours="{ value }">
              {{ formatHours(value) }}
            </template>
            
            <!-- Custom formatting for numeric columns -->
            <template #cell-absenceDays="{ value }">
              {{ formatNumber(value) }}
            </template>
          </DataTable>
        </div>

        <!-- Empty State -->
        <div v-else-if="!loading" class="empty-state">
          <p>Select a month and click "Calculate" to preview payroll</p>
        </div>
      </div>
    </div>
  </MainLayout>
</template>

<script>
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import MainLayout from '../components/MainLayout.vue'
import DataTable from '../components/DataTable.vue'
import { usePayrollStore } from '../store/payrollStore'

export default {
  name: 'SalaryView',
  components: {
    MainLayout,
    DataTable
  },
  setup() {
    const payrollStore = usePayrollStore()
    const router = useRouter()
    
    // Get current month in YYYY-MM format
    const getCurrentMonth = () => {
      const now = new Date()
      const year = now.getFullYear()
      const month = String(now.getMonth() + 1).padStart(2, '0')
      return `${year}-${month}`
    }
    
    const selectedMonth = ref(getCurrentMonth())
    
    const loading = computed(() => payrollStore.loading)
    const error = computed(() => payrollStore.error)
    const payrollItems = computed(() => payrollStore.payrollItems)
    
    const columns = [
      { key: 'employeeName', label: 'Employee Name', sortable: true, clickable: true },
      { key: 'baseSalary', label: 'Base Salary', sortable: true },
      { key: 'employeeSocialSecurity', label: 'Employee SS', sortable: true },
      { key: 'employerSocialSecurity', label: 'Employer SS', sortable: true },
      { key: 'regularOTHours', label: 'Regular OT Hours', sortable: true },
      { key: 'holidayOTHours', label: 'Holiday OT Hours', sortable: true },
      { key: 'ot125Amount', label: 'OT 125% Amount', sortable: true },
      { key: 'ot150Amount', label: 'OT 150% Amount', sortable: true },
      { key: 'absenceDays', label: 'Absence Days', sortable: true },
      { key: 'absenceDeduction', label: 'Absence Deduction', sortable: true },
      { key: 'lateHours', label: 'Late Hours', sortable: true },
      { key: 'lateDeduction', label: 'Late Deduction', sortable: true },
      { key: 'shortLeaveHours', label: 'Short Leave Hours', sortable: true },
      { key: 'shortLeaveDeduction', label: 'Short Leave Deduction', sortable: true },
      { key: 'totalBonuses', label: 'Bonuses', sortable: true },
      { key: 'totalDeductions', label: 'Manual Deductions', sortable: true },
      { key: 'netSalary', label: 'Net Salary', sortable: true }
    ]
    
    const handleCalculate = async () => {
      if (!selectedMonth.value) return
      
      const result = await payrollStore.calculatePayroll(selectedMonth.value)
      if (!result.success) {
        console.error('Failed to calculate payroll:', result.error)
      }
    }
    
    const handleExport = async () => {
      if (!selectedMonth.value || payrollItems.value.length === 0) return
      
      const result = await payrollStore.exportPayroll(selectedMonth.value)
      if (!result.success) {
        console.error('Failed to export payroll:', result.error)
      }
    }
    
    const formatCurrency = (value) => {
      if (value === null || value === undefined) return '-'
      return new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: 'USD',
        minimumFractionDigits: 2
      }).format(value)
    }
    
    const formatHours = (value) => {
      if (value === null || value === undefined || value === 0) return '-'
      return `${value.toFixed(2)} hrs`
    }
    
    const formatNumber = (value) => {
      if (value === null || value === undefined) return '-'
      return value.toString()
    }
    
    const navigateToEmployeeSalary = (employeeId, month) => {
      router.push(`/salary/${employeeId}/${month}`)
    }
    
    return {
      selectedMonth,
      loading,
      error,
      payrollItems,
      columns,
      handleCalculate,
      handleExport,
      formatCurrency,
      formatHours,
      formatNumber,
      navigateToEmployeeSalary
    }
  }
}
</script>

<style scoped>
.salary-view {
  max-width: 1400px;
  animation: fadeIn 0.4s ease-in;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(10px); }
  to { opacity: 1; transform: translateY(0); }
}

.page-header {
  margin-bottom: var(--spacing-2xl);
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

.content-card {
  background: var(--color-white);
  border-radius: var(--radius-xl);
  padding: var(--spacing-3xl);
  box-shadow: var(--shadow-lg);
  transition: box-shadow var(--transition-base);
}

.content-card:hover {
  box-shadow: var(--shadow-xl);
}

.controls-section {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: var(--spacing-2xl);
  padding-bottom: var(--spacing-2xl);
  border-bottom: 1px solid var(--color-gray-200);
  flex-wrap: wrap;
  gap: var(--spacing-lg);
}

.month-selector {
  display: flex;
  align-items: center;
  gap: var(--spacing-md);
}

.month-selector label {
  font-size: var(--font-size-base);
  font-weight: 600;
  color: var(--color-gray-700);
  white-space: nowrap;
}

.month-input {
  padding: var(--spacing-sm) var(--spacing-lg);
  border: 1px solid var(--color-gray-300);
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-family: var(--font-family);
  color: var(--color-gray-900);
  background: var(--color-white);
  cursor: pointer;
  transition: all var(--transition-base);
  min-width: 160px;
}

.month-input:focus {
  outline: none;
  border-color: var(--color-primary);
  box-shadow: 0 0 0 3px var(--color-primary-bg);
}

.action-buttons {
  display: flex;
  gap: var(--spacing-md);
  flex-wrap: wrap;
}

.btn {
  padding: var(--spacing-sm) var(--spacing-2xl);
  border: none;
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-weight: 600;
  font-family: var(--font-family);
  cursor: pointer;
  transition: all var(--transition-base);
  box-shadow: var(--shadow-md);
}

.btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
  box-shadow: none;
}

.btn-primary {
  background: var(--bg-gradient-primary);
  color: var(--color-white);
}

.btn-primary:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: var(--shadow-lg);
}

.btn-primary:active:not(:disabled) {
  transform: translateY(0);
}

.btn-success {
  background: linear-gradient(135deg, var(--color-success) 0%, #218838 100%);
  color: var(--color-white);
}

.btn-success:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: 0 4px 16px rgba(40, 167, 69, 0.3);
}

.btn-success:active:not(:disabled) {
  transform: translateY(0);
}

.error-message {
  padding: var(--spacing-md) var(--spacing-lg);
  background-color: var(--color-danger-light);
  color: #721c24;
  border: 1px solid var(--color-danger);
  border-radius: var(--radius-lg);
  margin-bottom: var(--spacing-2xl);
  font-size: var(--font-size-base);
  animation: shake 0.4s ease-in-out;
}

@keyframes shake {
  0%, 100% { transform: translateX(0); }
  25% { transform: translateX(-10px); }
  75% { transform: translateX(10px); }
}

.table-section {
  margin-top: var(--spacing-2xl);
}

.empty-state {
  text-align: center;
  padding: var(--spacing-4xl) var(--spacing-xl);
  color: var(--color-gray-600);
  font-size: var(--font-size-lg);
  font-style: italic;
}

.employee-link {
  color: var(--color-primary);
  text-decoration: none;
  font-weight: 600;
  cursor: pointer;
  transition: all var(--transition-base);
  border-bottom: 2px solid transparent;
}

.employee-link:hover {
  color: var(--color-primary-dark);
  border-bottom-color: var(--color-primary);
}

.net-salary {
  color: var(--color-success);
  font-size: var(--font-size-lg);
}

/* Responsive Design */
@media (max-width: 768px) {
  .page-title {
    font-size: var(--font-size-4xl);
  }
  
  .content-card {
    padding: var(--spacing-2xl);
  }
  
  .controls-section {
    flex-direction: column;
    align-items: stretch;
  }
  
  .month-selector {
    width: 100%;
  }
  
  .month-input {
    flex: 1;
  }
  
  .action-buttons {
    width: 100%;
  }
  
  .btn {
    flex: 1;
  }
}

@media (max-width: 576px) {
  .content-card {
    padding: var(--spacing-lg);
  }
  
  .action-buttons {
    flex-direction: column;
  }
  
  .btn {
    width: 100%;
  }
}
</style>
