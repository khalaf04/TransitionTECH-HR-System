<template>
  <MainLayout>
    <div class="salary-detail-view">
      <!-- Breadcrumb Navigation -->
      <nav class="breadcrumb">
        <router-link to="/salary" class="breadcrumb-link">Salary Management</router-link>
        <span class="breadcrumb-separator">/</span>
        <span class="breadcrumb-current">Employee Salary Detail</span>
      </nav>

      <!-- Page Header -->
      <div class="page-header">
        <h1 class="page-title">
          {{ employeeName || 'Loading...' }}
          <span class="month-badge">{{ formattedMonth }}</span>
        </h1>
      </div>

      <!-- Loading State -->
      <div v-if="loading && !currentEmployeeSalary" class="loading-state">
        <div class="spinner"></div>
        <p>Loading salary details...</p>
      </div>

      <!-- Error State -->
      <div v-else-if="error" class="error-message">
        {{ error }}
      </div>

      <!-- Salary Details -->
      <div v-else-if="currentEmployeeSalary" class="content-wrapper">
        <!-- Salary Breakdown Card -->
        <div class="content-card salary-breakdown">
          <h2 class="section-title">Salary Breakdown</h2>
          
          <div class="breakdown-grid">
            <!-- Base Salary -->
            <div class="breakdown-item">
              <span class="item-label">Base Salary</span>
              <span class="item-value positive">{{ formatCurrency(currentEmployeeSalary.baseSalary) }}</span>
            </div>

            <!-- Social Security -->
            <div class="breakdown-section">
              <h3 class="subsection-title">Social Security</h3>
              <div class="breakdown-item">
                <span class="item-label">Employee SS (7.5%)</span>
                <span class="item-value negative">-{{ formatCurrency(currentEmployeeSalary.employeeSocialSecurity) }}</span>
              </div>
              <div class="breakdown-item info">
                <span class="item-label">Employer SS (14.25%)</span>
                <span class="item-value info-text">{{ formatCurrency(currentEmployeeSalary.employerSocialSecurity) }}</span>
              </div>
            </div>

            <!-- Overtime -->
            <div class="breakdown-section">
              <h3 class="subsection-title">Overtime</h3>
              <div class="breakdown-item">
                <span class="item-label">Regular OT ({{ formatHours(currentEmployeeSalary.overtimeNormalHours) }})</span>
                <span class="item-value positive">+{{ formatCurrency(currentEmployeeSalary.overtimeNormalAmount) }}</span>
              </div>
              <div class="breakdown-item">
                <span class="item-label">Holiday OT ({{ formatHours(currentEmployeeSalary.overtimeHolidayHours) }})</span>
                <span class="item-value positive">+{{ formatCurrency(currentEmployeeSalary.overtimeHolidayAmount) }}</span>
              </div>
            </div>

            <!-- Deductions -->
            <div class="breakdown-section">
              <h3 class="subsection-title">Deductions</h3>
              <div class="breakdown-item">
                <span class="item-label">Absence ({{ currentEmployeeSalary.absenceDays }} days)</span>
                <span class="item-value negative">-{{ formatCurrency(currentEmployeeSalary.absenceDeduction) }}</span>
              </div>
              <div class="breakdown-item">
                <span class="item-label">Late Arrival ({{ formatHours(currentEmployeeSalary.lateHours) }})</span>
                <span class="item-value negative">-{{ formatCurrency(currentEmployeeSalary.lateDeduction) }}</span>
              </div>
              <div class="breakdown-item">
                <span class="item-label">Short Leave ({{ formatHours(currentEmployeeSalary.shortLeaveHours) }})</span>
                <span class="item-value negative">-{{ formatCurrency(currentEmployeeSalary.shortLeaveDeduction) }}</span>
              </div>
              <div class="breakdown-item">
                <span class="item-label">Manual Deductions</span>
                <span class="item-value negative">-{{ formatCurrency(currentEmployeeSalary.totalDeductions) }}</span>
              </div>
            </div>

            <!-- Bonuses -->
            <div class="breakdown-section">
              <h3 class="subsection-title">Bonuses</h3>
              <div class="breakdown-item">
                <span class="item-label">Total Bonuses</span>
                <span class="item-value positive">+{{ formatCurrency(currentEmployeeSalary.totalBonuses) }}</span>
              </div>
            </div>

            <!-- Net Salary -->
            <div class="breakdown-item net-salary-item">
              <span class="item-label">Net Salary</span>
              <span class="item-value net-salary">{{ formatCurrency(currentEmployeeSalary.netSalary) }}</span>
            </div>
          </div>
        </div>

        <!-- Bonuses Management Card -->
        <div class="content-card">
          <div class="section-header">
            <h2 class="section-title">Bonuses</h2>
            <button 
              v-if="isHRAdmin"
              @click="openBonusModal()"
              class="btn btn-primary btn-sm"
            >
              + Add Bonus
            </button>
          </div>

          <div v-if="bonuses.length === 0" class="empty-state">
            <p>No bonuses for this month</p>
          </div>

          <div v-else class="data-table">
            <table>
              <thead>
                <tr>
                  <th>Amount</th>
                  <th>Reason</th>
                  <th>Date</th>
                  <th v-if="isHRAdmin" class="actions-column">Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="bonus in bonuses" :key="bonus.id">
                  <td class="amount-cell positive">{{ formatCurrency(bonus.amount) }}</td>
                  <td>{{ bonus.reason }}</td>
                  <td>{{ formatDate(bonus.date) }}</td>
                  <td v-if="isHRAdmin" class="actions-cell">
                    <button @click="openBonusModal(bonus)" class="action-btn edit-btn" title="Edit">
                      <span class="icon">✏️</span>
                    </button>
                    <button @click="handleDeleteBonus(bonus.id)" class="action-btn delete-btn" title="Delete">
                      <span class="icon">🗑️</span>
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <!-- Deductions Management Card -->
        <div class="content-card">
          <div class="section-header">
            <h2 class="section-title">Manual Deductions</h2>
            <button 
              v-if="isHRAdmin"
              @click="openDeductionModal()"
              class="btn btn-primary btn-sm"
            >
              + Add Deduction
            </button>
          </div>

          <div v-if="deductions.length === 0" class="empty-state">
            <p>No manual deductions for this month</p>
          </div>

          <div v-else class="data-table">
            <table>
              <thead>
                <tr>
                  <th>Amount</th>
                  <th>Type</th>
                  <th>Reason</th>
                  <th>Date</th>
                  <th v-if="isHRAdmin" class="actions-column">Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="deduction in deductions" :key="deduction.id">
                  <td class="amount-cell negative">{{ formatCurrency(deduction.amount) }}</td>
                  <td>{{ deduction.type }}</td>
                  <td>{{ deduction.reason || '-' }}</td>
                  <td>{{ formatDate(deduction.date) }}</td>
                  <td v-if="isHRAdmin" class="actions-cell">
                    <button @click="openDeductionModal(deduction)" class="action-btn edit-btn" title="Edit">
                      <span class="icon">✏️</span>
                    </button>
                    <button @click="handleDeleteDeduction(deduction.id)" class="action-btn delete-btn" title="Delete">
                      <span class="icon">🗑️</span>
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>

    <!-- Bonus Form Modal -->
    <Modal
      v-model="showBonusModal"
      :title="editingBonus ? 'Edit Bonus' : 'Add Bonus'"
      size="medium"
    >
      <form @submit.prevent="handleBonusSubmit" class="form">
        <div class="form-group">
          <label for="bonus-amount" class="form-label">Amount *</label>
          <input
            id="bonus-amount"
            v-model.number="bonusForm.amount"
            type="number"
            step="0.01"
            min="0.01"
            required
            class="form-input"
            placeholder="Enter amount"
          />
        </div>

        <div class="form-group">
          <label for="bonus-reason" class="form-label">Reason *</label>
          <textarea
            id="bonus-reason"
            v-model="bonusForm.reason"
            required
            rows="3"
            class="form-input"
            placeholder="Enter reason for bonus"
            maxlength="500"
          ></textarea>
        </div>

        <div class="form-group">
          <label for="bonus-date" class="form-label">Date *</label>
          <input
            id="bonus-date"
            v-model="bonusForm.date"
            type="date"
            required
            class="form-input"
          />
        </div>
      </form>

      <template #footer>
        <button @click="showBonusModal = false" type="button" class="btn btn-secondary">
          Cancel
        </button>
        <button @click="handleBonusSubmit" type="submit" class="btn btn-primary" :disabled="bonusLoading">
          {{ bonusLoading ? 'Saving...' : (editingBonus ? 'Update' : 'Add') }}
        </button>
      </template>
    </Modal>

    <!-- Deduction Form Modal -->
    <Modal
      v-model="showDeductionModal"
      :title="editingDeduction ? 'Edit Deduction' : 'Add Deduction'"
      size="medium"
    >
      <form @submit.prevent="handleDeductionSubmit" class="form">
        <div class="form-group">
          <label for="deduction-amount" class="form-label">Amount *</label>
          <input
            id="deduction-amount"
            v-model.number="deductionForm.amount"
            type="number"
            step="0.01"
            min="0.01"
            required
            class="form-input"
            placeholder="Enter amount"
          />
        </div>

        <div class="form-group">
          <label for="deduction-type" class="form-label">Type *</label>
          <input
            id="deduction-type"
            v-model="deductionForm.type"
            type="text"
            required
            class="form-input"
            placeholder="e.g., Loan, Advance, Fine"
            maxlength="200"
          />
        </div>

        <div class="form-group">
          <label for="deduction-reason" class="form-label">Reason</label>
          <textarea
            id="deduction-reason"
            v-model="deductionForm.reason"
            rows="3"
            class="form-input"
            placeholder="Enter reason for deduction (optional)"
            maxlength="500"
          ></textarea>
        </div>

        <div class="form-group">
          <label for="deduction-date" class="form-label">Date *</label>
          <input
            id="deduction-date"
            v-model="deductionForm.date"
            type="date"
            required
            class="form-input"
          />
        </div>
      </form>

      <template #footer>
        <button @click="showDeductionModal = false" type="button" class="btn btn-secondary">
          Cancel
        </button>
        <button @click="handleDeductionSubmit" type="submit" class="btn btn-primary" :disabled="deductionLoading">
          {{ deductionLoading ? 'Saving...' : (editingDeduction ? 'Update' : 'Add') }}
        </button>
      </template>
    </Modal>
  </MainLayout>
</template>

<script>
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import MainLayout from '../components/MainLayout.vue'
import Modal from '../components/Modal.vue'
import { usePayrollStore } from '../store/payrollStore'
import { useBonusStore } from '../store/bonusStore'
import { useDeductionStore } from '../store/deductionStore'
import { useAuthStore } from '../store/authStore'
import { useToastStore } from '../store/toastStore'

export default {
  name: 'EmployeeSalaryDetailView',
  components: {
    MainLayout,
    Modal
  },
  setup() {
    const route = useRoute()
    const payrollStore = usePayrollStore()
    const bonusStore = useBonusStore()
    const deductionStore = useDeductionStore()
    const authStore = useAuthStore()
    const toastStore = useToastStore()

    const employeeId = ref(parseInt(route.params.employeeId))
    const month = ref(route.params.month)

    const loading = computed(() => payrollStore.loading)
    const error = computed(() => payrollStore.error)
    const currentEmployeeSalary = computed(() => payrollStore.currentEmployeeSalary)
    const bonuses = computed(() => bonusStore.bonuses)
    const deductions = computed(() => deductionStore.deductions)
    const isHRAdmin = computed(() => authStore.userRole === 'HRAdmin')

    const employeeName = computed(() => currentEmployeeSalary.value?.employeeName || '')
    const formattedMonth = computed(() => {
      if (!month.value) return ''
      const [year, monthNum] = month.value.split('-')
      const date = new Date(year, monthNum - 1)
      return date.toLocaleDateString('en-US', { year: 'numeric', month: 'long' })
    })

    // Bonus modal state
    const showBonusModal = ref(false)
    const editingBonus = ref(null)
    const bonusLoading = ref(false)
    const bonusForm = ref({
      amount: null,
      reason: '',
      date: new Date().toISOString().split('T')[0]
    })

    // Deduction modal state
    const showDeductionModal = ref(false)
    const editingDeduction = ref(null)
    const deductionLoading = ref(false)
    const deductionForm = ref({
      amount: null,
      type: '',
      reason: '',
      date: new Date().toISOString().split('T')[0]
    })

    const loadData = async () => {
      await payrollStore.fetchEmployeeSalary(employeeId.value, month.value)
      await bonusStore.fetchBonuses({ employeeId: employeeId.value, month: month.value })
      await deductionStore.fetchDeductions({ employeeId: employeeId.value, month: month.value })
    }

    const refreshSalary = async () => {
      await payrollStore.fetchEmployeeSalary(employeeId.value, month.value)
    }

    // Bonus handlers
    const openBonusModal = (bonus = null) => {
      if (bonus) {
        editingBonus.value = bonus
        bonusForm.value = {
          amount: bonus.amount,
          reason: bonus.reason,
          date: bonus.date.split('T')[0]
        }
      } else {
        editingBonus.value = null
        bonusForm.value = {
          amount: null,
          reason: '',
          date: new Date().toISOString().split('T')[0]
        }
      }
      showBonusModal.value = true
    }

    const handleBonusSubmit = async () => {
      bonusLoading.value = true
      try {
        const data = {
          employeeId: employeeId.value,
          amount: bonusForm.value.amount,
          reason: bonusForm.value.reason,
          date: bonusForm.value.date,
          month: month.value
        }

        let result
        if (editingBonus.value) {
          result = await bonusStore.updateBonus(editingBonus.value.id, data)
        } else {
          result = await bonusStore.createBonus(data)
        }

        if (result.success) {
          showBonusModal.value = false
          await refreshSalary()
        }
      } finally {
        bonusLoading.value = false
      }
    }

    const handleDeleteBonus = async (id) => {
      if (!confirm('Are you sure you want to delete this bonus?')) return

      const result = await bonusStore.deleteBonus(id)
      if (result.success) {
        await refreshSalary()
      }
    }

    // Deduction handlers
    const openDeductionModal = (deduction = null) => {
      if (deduction) {
        editingDeduction.value = deduction
        deductionForm.value = {
          amount: deduction.amount,
          type: deduction.type,
          reason: deduction.reason || '',
          date: deduction.date.split('T')[0]
        }
      } else {
        editingDeduction.value = null
        deductionForm.value = {
          amount: null,
          type: '',
          reason: '',
          date: new Date().toISOString().split('T')[0]
        }
      }
      showDeductionModal.value = true
    }

    const handleDeductionSubmit = async () => {
      deductionLoading.value = true
      try {
        const data = {
          employeeId: employeeId.value,
          amount: deductionForm.value.amount,
          type: deductionForm.value.type,
          reason: deductionForm.value.reason,
          date: deductionForm.value.date,
          month: month.value
        }

        let result
        if (editingDeduction.value) {
          result = await deductionStore.updateDeduction(editingDeduction.value.id, data)
        } else {
          result = await deductionStore.createDeduction(data)
        }

        if (result.success) {
          showDeductionModal.value = false
          await refreshSalary()
        }
      } finally {
        deductionLoading.value = false
      }
    }

    const handleDeleteDeduction = async (id) => {
      if (!confirm('Are you sure you want to delete this deduction?')) return

      const result = await deductionStore.deleteDeduction(id)
      if (result.success) {
        await refreshSalary()
      }
    }

    // Formatting helpers
    const formatCurrency = (value) => {
      if (value === null || value === undefined) return '$0.00'
      return new Intl.NumberFormat('en-US', {
        style: 'currency',
        currency: 'USD',
        minimumFractionDigits: 2
      }).format(value)
    }

    const formatHours = (value) => {
      if (value === null || value === undefined || value === 0) return '0 hrs'
      return `${value.toFixed(2)} hrs`
    }

    const formatDate = (dateString) => {
      if (!dateString) return '-'
      const date = new Date(dateString)
      return date.toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: 'numeric' })
    }

    onMounted(() => {
      loadData()
    })

    return {
      loading,
      error,
      currentEmployeeSalary,
      bonuses,
      deductions,
      isHRAdmin,
      employeeName,
      formattedMonth,
      showBonusModal,
      editingBonus,
      bonusLoading,
      bonusForm,
      showDeductionModal,
      editingDeduction,
      deductionLoading,
      deductionForm,
      openBonusModal,
      handleBonusSubmit,
      handleDeleteBonus,
      openDeductionModal,
      handleDeductionSubmit,
      handleDeleteDeduction,
      formatCurrency,
      formatHours,
      formatDate
    }
  }
}
</script>

<style scoped>
.salary-detail-view {
  max-width: 1200px;
  animation: fadeIn 0.4s ease-in;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(10px); }
  to { opacity: 1; transform: translateY(0); }
}

/* Breadcrumb */
.breadcrumb {
  display: flex;
  align-items: center;
  gap: var(--spacing-sm);
  margin-bottom: var(--spacing-xl);
  font-size: var(--font-size-sm);
}

.breadcrumb-link {
  color: var(--color-primary);
  text-decoration: none;
  transition: color var(--transition-base);
}

.breadcrumb-link:hover {
  color: var(--color-primary-dark);
  text-decoration: underline;
}

.breadcrumb-separator {
  color: var(--color-gray-400);
}

.breadcrumb-current {
  color: var(--color-gray-600);
}

/* Page Header */
.page-header {
  margin-bottom: var(--spacing-2xl);
}

.page-title {
  font-size: var(--font-size-4xl);
  font-weight: 700;
  color: var(--color-gray-900);
  margin: 0;
  display: flex;
  align-items: center;
  gap: var(--spacing-lg);
  flex-wrap: wrap;
}

.month-badge {
  font-size: var(--font-size-lg);
  font-weight: 600;
  color: var(--color-primary);
  background: var(--color-primary-bg);
  padding: var(--spacing-xs) var(--spacing-lg);
  border-radius: var(--radius-full);
}

/* Loading and Error States */
.loading-state {
  text-align: center;
  padding: var(--spacing-4xl);
  color: var(--color-gray-600);
}

.spinner {
  width: 48px;
  height: 48px;
  border: 4px solid var(--color-gray-200);
  border-top-color: var(--color-primary);
  border-radius: 50%;
  animation: spin 1s linear infinite;
  margin: 0 auto var(--spacing-lg);
}

@keyframes spin {
  to { transform: rotate(360deg); }
}

.error-message {
  padding: var(--spacing-lg) var(--spacing-xl);
  background-color: var(--color-danger-light);
  color: #721c24;
  border: 1px solid var(--color-danger);
  border-radius: var(--radius-lg);
  margin-bottom: var(--spacing-2xl);
}

/* Content Wrapper */
.content-wrapper {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-2xl);
}

/* Content Card */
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

/* Section Header */
.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: var(--spacing-2xl);
  padding-bottom: var(--spacing-lg);
  border-bottom: 2px solid var(--color-gray-200);
}

.section-title {
  font-size: var(--font-size-2xl);
  font-weight: 600;
  color: var(--color-gray-900);
  margin: 0;
}

.subsection-title {
  font-size: var(--font-size-lg);
  font-weight: 600;
  color: var(--color-gray-700);
  margin: var(--spacing-lg) 0 var(--spacing-md);
  padding-bottom: var(--spacing-xs);
  border-bottom: 1px solid var(--color-gray-200);
}

/* Salary Breakdown */
.salary-breakdown {
  background: linear-gradient(135deg, #f8f9fa 0%, #ffffff 100%);
}

.breakdown-grid {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-md);
}

.breakdown-section {
  margin-top: var(--spacing-lg);
}

.breakdown-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: var(--spacing-md) var(--spacing-lg);
  background: var(--color-white);
  border-radius: var(--radius-lg);
  border: 1px solid var(--color-gray-200);
  transition: all var(--transition-base);
}

.breakdown-item:hover {
  border-color: var(--color-gray-300);
  box-shadow: var(--shadow-sm);
}

.breakdown-item.info {
  background: var(--color-gray-50);
  border-style: dashed;
}

.breakdown-item.net-salary-item {
  margin-top: var(--spacing-xl);
  padding: var(--spacing-lg) var(--spacing-xl);
  background: linear-gradient(135deg, var(--color-success-light) 0%, var(--color-success-bg) 100%);
  border: 2px solid var(--color-success);
  box-shadow: var(--shadow-md);
}

.item-label {
  font-size: var(--font-size-base);
  color: var(--color-gray-700);
  font-weight: 500;
}

.item-value {
  font-size: var(--font-size-lg);
  font-weight: 600;
}

.item-value.positive {
  color: var(--color-success);
}

.item-value.negative {
  color: var(--color-danger);
}

.item-value.info-text {
  color: var(--color-gray-600);
  font-style: italic;
}

.item-value.net-salary {
  font-size: var(--font-size-3xl);
  color: var(--color-success);
}

/* Data Table */
.data-table {
  overflow-x: auto;
}

.data-table table {
  width: 100%;
  border-collapse: collapse;
}

.data-table th {
  text-align: left;
  padding: var(--spacing-md) var(--spacing-lg);
  background: var(--color-gray-50);
  color: var(--color-gray-700);
  font-weight: 600;
  font-size: var(--font-size-sm);
  text-transform: uppercase;
  letter-spacing: 0.5px;
  border-bottom: 2px solid var(--color-gray-200);
}

.data-table td {
  padding: var(--spacing-md) var(--spacing-lg);
  border-bottom: 1px solid var(--color-gray-200);
  color: var(--color-gray-900);
}

.data-table tbody tr {
  transition: background-color var(--transition-base);
}

.data-table tbody tr:hover {
  background-color: var(--color-gray-50);
}

.amount-cell {
  font-weight: 600;
  font-size: var(--font-size-base);
}

.amount-cell.positive {
  color: var(--color-success);
}

.amount-cell.negative {
  color: var(--color-danger);
}

.actions-column {
  width: 100px;
  text-align: center;
}

.actions-cell {
  display: flex;
  gap: var(--spacing-sm);
  justify-content: center;
}

.action-btn {
  padding: var(--spacing-xs) var(--spacing-sm);
  border: none;
  background: none;
  cursor: pointer;
  border-radius: var(--radius-md);
  transition: all var(--transition-base);
  font-size: var(--font-size-lg);
}

.action-btn:hover {
  background-color: var(--color-gray-100);
  transform: scale(1.1);
}

.edit-btn:hover {
  background-color: var(--color-primary-bg);
}

.delete-btn:hover {
  background-color: var(--color-danger-light);
}

/* Empty State */
.empty-state {
  text-align: center;
  padding: var(--spacing-3xl) var(--spacing-xl);
  color: var(--color-gray-500);
  font-style: italic;
}

/* Buttons */
.btn {
  padding: var(--spacing-sm) var(--spacing-xl);
  border: none;
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-weight: 600;
  cursor: pointer;
  transition: all var(--transition-base);
  font-family: var(--font-family);
}

.btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.btn-sm {
  padding: var(--spacing-xs) var(--spacing-lg);
  font-size: var(--font-size-sm);
}

.btn-primary {
  background: var(--bg-gradient-primary);
  color: var(--color-white);
  box-shadow: var(--shadow-md);
}

.btn-primary:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: var(--shadow-lg);
}

.btn-secondary {
  background: var(--color-gray-200);
  color: var(--color-gray-700);
}

.btn-secondary:hover:not(:disabled) {
  background: var(--color-gray-300);
}

/* Form Styles */
.form {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-lg);
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-xs);
}

.form-label {
  font-size: var(--font-size-sm);
  font-weight: 600;
  color: var(--color-gray-700);
}

.form-input {
  padding: var(--spacing-sm) var(--spacing-md);
  border: 1px solid var(--color-gray-300);
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-family: var(--font-family);
  transition: all var(--transition-base);
}

.form-input:focus {
  outline: none;
  border-color: var(--color-primary);
  box-shadow: 0 0 0 3px var(--color-primary-bg);
}

textarea.form-input {
  resize: vertical;
  min-height: 80px;
}

/* Responsive Design */
@media (max-width: 768px) {
  .content-card {
    padding: var(--spacing-xl);
  }

  .page-title {
    font-size: var(--font-size-3xl);
  }

  .section-title {
    font-size: var(--font-size-xl);
  }

  .breakdown-item {
    flex-direction: column;
    align-items: flex-start;
    gap: var(--spacing-xs);
  }

  .item-value.net-salary {
    font-size: var(--font-size-2xl);
  }

  .data-table {
    font-size: var(--font-size-sm);
  }

  .data-table th,
  .data-table td {
    padding: var(--spacing-sm);
  }
}

@media (max-width: 576px) {
  .content-card {
    padding: var(--spacing-lg);
  }

  .section-header {
    flex-direction: column;
    align-items: flex-start;
    gap: var(--spacing-md);
  }

  .btn-sm {
    width: 100%;
  }
}
</style>
