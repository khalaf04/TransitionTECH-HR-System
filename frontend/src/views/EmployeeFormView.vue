<template>
  <MainLayout>
    <div class="employee-form-view">
      <div class="form-container">
        <div class="form-header">
          <button class="back-button" @click="goBack">← Back</button>
          <h1 class="form-title">{{ isEditMode ? 'Edit Employee' : 'Add New Employee' }}</h1>
        </div>

        <div v-if="loading" class="loading-state">Loading...</div>
        <form v-else @submit.prevent="handleSubmit" class="employee-form">
          <div class="form-grid">
            <!-- First Name -->
            <div class="form-group">
              <label for="firstName" class="form-label">First Name *</label>
              <input
                id="firstName"
                v-model="formData.firstName"
                type="text"
                class="form-input"
                :class="{ 'error': errors.firstName }"
                required
              />
              <span v-if="errors.firstName" class="error-message">{{ errors.firstName }}</span>
            </div>

            <!-- Last Name -->
            <div class="form-group">
              <label for="lastName" class="form-label">Last Name *</label>
              <input
                id="lastName"
                v-model="formData.lastName"
                type="text"
                class="form-input"
                :class="{ 'error': errors.lastName }"
                required
              />
              <span v-if="errors.lastName" class="error-message">{{ errors.lastName }}</span>
            </div>

            <!-- Email -->
            <div class="form-group">
              <label for="email" class="form-label">Email *</label>
              <input
                id="email"
                v-model="formData.email"
                type="email"
                class="form-input"
                :class="{ 'error': errors.email }"
                required
              />
              <span v-if="errors.email" class="error-message">{{ errors.email }}</span>
            </div>

            <!-- Phone -->
            <div class="form-group">
              <label for="phoneNumber" class="form-label">Phone</label>
              <input
                id="phoneNumber"
                v-model="formData.phoneNumber"
                type="tel"
                class="form-input"
              />
            </div>

            <!-- Address 1 -->
            <div class="form-group full-width">
              <label for="address1" class="form-label">Address 1</label>
              <input
                id="address1"
                v-model="formData.address1"
                type="text"
                class="form-input"
              />
            </div>

            <!-- Address 2 -->
            <div class="form-group full-width">
              <label for="address2" class="form-label">Address 2</label>
              <input
                id="address2"
                v-model="formData.address2"
                type="text"
                class="form-input"
              />
            </div>

            <!-- Department -->
            <div class="form-group">
              <label for="departmentId" class="form-label">Department</label>
              <select
                id="departmentId"
                v-model="formData.departmentId"
                class="form-input"
              >
                <option :value="null">No Department</option>
                <option 
                  v-for="dept in departments" 
                  :key="dept.id" 
                  :value="dept.id"
                >
                  {{ dept.name }}
                </option>
              </select>
            </div>

            <!-- Role -->
            <div class="form-group">
              <label for="role" class="form-label">Role *</label>
              <select
                id="role"
                v-model="formData.role"
                class="form-input"
                :class="{ 'error': errors.role }"
                required
              >
                <option value="">Select Role</option>
                <option value="Employee">Employee</option>
                <option value="Manager">Manager</option>
                <option value="HRAdmin">HR Admin</option>
                <option value="PayrollOfficer">Payroll Officer</option>
              </select>
              <span v-if="errors.role" class="error-message">{{ errors.role }}</span>
            </div>

            <!-- Start Date -->
            <div class="form-group">
              <label for="startDate" class="form-label">Start Date *</label>
              <input
                id="startDate"
                v-model="formData.startDate"
                type="date"
                class="form-input"
                :class="{ 'error': errors.startDate }"
                required
              />
              <span v-if="errors.startDate" class="error-message">{{ errors.startDate }}</span>
            </div>

            <!-- Salary -->
            <div class="form-group">
              <label for="salaryBase" class="form-label">Base Salary *</label>
              <input
                id="salaryBase"
                v-model.number="formData.salaryBase"
                type="number"
                step="0.01"
                min="0"
                class="form-input"
                :class="{ 'error': errors.salaryBase }"
                required
              />
              <span v-if="errors.salaryBase" class="error-message">{{ errors.salaryBase }}</span>
            </div>

            <!-- Social Security Enabled -->
            <div class="form-group checkbox-group">
              <label class="checkbox-label">
                <input
                  id="socialSecurityEnabled"
                  v-model="formData.socialSecurityEnabled"
                  type="checkbox"
                  class="form-checkbox"
                />
                <span class="checkbox-text">Social Security Enabled</span>
              </label>
              <span class="help-text">Employee contributes 7.5% to social security</span>
            </div>

            <!-- Hazardous Job -->
            <div class="form-group checkbox-group">
              <label class="checkbox-label">
                <input
                  id="isHazardousJob"
                  v-model="formData.isHazardousJob"
                  type="checkbox"
                  class="form-checkbox"
                />
                <span class="checkbox-text">Hazardous Job</span>
              </label>
              <span class="help-text">Employer contributes 15.25% instead of 14.25%</span>
            </div>

            <!-- Short Leave Allowance Hours -->
            <div class="form-group">
              <label for="shortLeaveAllowanceHours" class="form-label">Short Leave Allowance (Hours) *</label>
              <input
                id="shortLeaveAllowanceHours"
                v-model.number="formData.shortLeaveAllowanceHours"
                type="number"
                min="0"
                step="1"
                class="form-input"
                :class="{ 'error': errors.shortLeaveAllowanceHours }"
                required
              />
              <span class="help-text">Monthly allowance for short leaves (default: 4 hours)</span>
              <span v-if="errors.shortLeaveAllowanceHours" class="error-message">{{ errors.shortLeaveAllowanceHours }}</span>
            </div>
          </div>

          <!-- Form Actions -->
          <div class="form-actions">
            <button type="button" @click="goBack" class="cancel-button">Cancel</button>
            <button type="submit" class="submit-button" :disabled="submitting">
              {{ submitting ? 'Saving...' : (isEditMode ? 'Update Employee' : 'Create Employee') }}
            </button>
          </div>

          <div v-if="submitError" class="submit-error">{{ submitError }}</div>
        </form>
      </div>
    </div>
  </MainLayout>
</template>

<script>
import { ref, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import MainLayout from '../components/MainLayout.vue'
import { useEmployeeStore } from '../store/employeeStore'
import departmentService from '../services/departmentService'

export default {
  name: 'EmployeeFormView',
  components: {
    MainLayout
  },
  setup() {
    const route = useRoute()
    const router = useRouter()
    const employeeStore = useEmployeeStore()

    const employeeId = computed(() => route.params.id)
    const isEditMode = computed(() => !!employeeId.value)

    const formData = ref({
      firstName: '',
      lastName: '',
      email: '',
      phoneNumber: '',
      address1: '',
      address2: '',
      departmentId: null,
      role: '',
      startDate: '',
      salaryBase: 0,
      socialSecurityEnabled: true,
      isHazardousJob: false,
      shortLeaveAllowanceHours: 4
    })

    const departments = ref([])
    const errors = ref({})
    const loading = ref(false)
    const submitting = ref(false)
    const submitError = ref('')

    const validateForm = () => {
      errors.value = {}

      if (!formData.value.firstName?.trim()) {
        errors.value.firstName = 'First name is required'
      }

      if (!formData.value.lastName?.trim()) {
        errors.value.lastName = 'Last name is required'
      }

      if (!formData.value.email?.trim()) {
        errors.value.email = 'Email is required'
      } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.value.email)) {
        errors.value.email = 'Invalid email format'
      }

      if (!formData.value.role) {
        errors.value.role = 'Role is required'
      }

      if (!formData.value.startDate) {
        errors.value.startDate = 'Start date is required'
      }

      if (!formData.value.salaryBase || formData.value.salaryBase <= 0) {
        errors.value.salaryBase = 'Base salary must be greater than 0'
      }

      if (formData.value.shortLeaveAllowanceHours === null || formData.value.shortLeaveAllowanceHours === undefined || formData.value.shortLeaveAllowanceHours < 0) {
        errors.value.shortLeaveAllowanceHours = 'Short leave allowance must be 0 or greater'
      }

      return Object.keys(errors.value).length === 0
    }

    const handleSubmit = async () => {
      if (!validateForm()) {
        return
      }

      submitting.value = true
      submitError.value = ''

      try {
        const result = isEditMode.value
          ? await employeeStore.updateEmployee(employeeId.value, formData.value)
          : await employeeStore.createEmployee(formData.value)

        if (result.success) {
          router.push({ name: 'Employees' })
        } else {
          submitError.value = result.error || 'Failed to save employee'
        }
      } catch (error) {
        submitError.value = 'An unexpected error occurred'
      } finally {
        submitting.value = false
      }
    }

    const goBack = () => {
      router.push({ name: 'Employees' })
    }

    const loadDepartments = async () => {
      try {
        departments.value = await departmentService.getAll()
      } catch (error) {
        console.error('Failed to load departments:', error)
      }
    }

    const loadEmployee = async () => {
      if (!isEditMode.value) return

      loading.value = true
      try {
        const result = await employeeStore.fetchEmployee(employeeId.value)
        if (result.success && employeeStore.currentEmployee) {
          const emp = employeeStore.currentEmployee
          formData.value = {
            firstName: emp.firstName || '',
            lastName: emp.lastName || '',
            email: emp.email || '',
            phoneNumber: emp.phoneNumber || '',
            address1: emp.address1 || '',
            address2: emp.address2 || '',
            departmentId: emp.departmentId || null,
            role: emp.role || '',
            startDate: emp.startDate ? emp.startDate.split('T')[0] : '',
            salaryBase: emp.salaryBase || 0,
            socialSecurityEnabled: emp.socialSecurityEnabled !== undefined ? emp.socialSecurityEnabled : true,
            isHazardousJob: emp.isHazardousJob || false,
            shortLeaveAllowanceHours: emp.shortLeaveAllowanceHours !== undefined ? emp.shortLeaveAllowanceHours : 4
          }
        }
      } catch (error) {
        console.error('Failed to load employee:', error)
      } finally {
        loading.value = false
      }
    }

    onMounted(async () => {
      await loadDepartments()
      await loadEmployee()
    })

    return {
      formData,
      departments,
      errors,
      loading,
      submitting,
      submitError,
      isEditMode,
      handleSubmit,
      goBack
    }
  }
}
</script>

<style scoped>
.employee-form-view {
  max-width: 900px;
  margin: 0 auto;
  animation: fadeIn 0.4s ease-in;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(10px); }
  to { opacity: 1; transform: translateY(0); }
}

.form-container {
  background: var(--color-white);
  border-radius: var(--radius-xl);
  box-shadow: var(--shadow-lg);
  padding: var(--spacing-3xl);
  transition: box-shadow var(--transition-base);
}

.form-container:hover {
  box-shadow: var(--shadow-xl);
}

.form-header {
  margin-bottom: var(--spacing-3xl);
}

.back-button {
  padding: var(--spacing-sm) var(--spacing-lg);
  background: var(--color-white);
  border: 1px solid var(--color-gray-300);
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-family: var(--font-family);
  font-weight: 500;
  cursor: pointer;
  transition: all var(--transition-base);
  margin-bottom: var(--spacing-lg);
  color: var(--color-gray-700);
}

.back-button:hover {
  background-color: var(--color-gray-50);
  border-color: var(--color-gray-400);
  transform: translateX(-4px);
}

.form-title {
  font-size: var(--font-size-4xl);
  font-weight: 700;
  color: var(--color-gray-900);
  margin: 0;
  position: relative;
  padding-bottom: var(--spacing-sm);
}

.form-title::after {
  content: '';
  position: absolute;
  bottom: 0;
  left: 0;
  width: 60px;
  height: 4px;
  background: var(--bg-gradient-primary);
  border-radius: var(--radius-full);
}

.loading-state {
  padding: var(--spacing-4xl);
  text-align: center;
  color: var(--color-gray-600);
  font-size: var(--font-size-base);
}

.employee-form {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-2xl);
}

.form-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: var(--spacing-xl);
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-sm);
}

.form-group.full-width {
  grid-column: span 2;
}

.form-label {
  font-size: var(--font-size-base);
  font-weight: 600;
  color: var(--color-gray-700);
}

.form-input {
  padding: var(--spacing-md) var(--spacing-lg);
  border: 1px solid var(--color-gray-300);
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-family: var(--font-family);
  transition: all var(--transition-base);
  background: var(--color-white);
}

.form-input:focus {
  outline: none;
  border-color: var(--color-primary);
  box-shadow: 0 0 0 3px var(--color-primary-bg);
}

.form-input.error {
  border-color: var(--color-danger);
}

.form-input.error:focus {
  box-shadow: 0 0 0 3px var(--color-danger-light);
}

.error-message {
  font-size: var(--font-size-sm);
  color: var(--color-danger);
  font-weight: 500;
}

.help-text {
  font-size: var(--font-size-sm);
  color: var(--color-gray-600);
  font-style: italic;
  margin-top: -4px;
}

.checkbox-group {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-xs);
  padding-top: var(--spacing-md);
}

.checkbox-label {
  display: flex;
  align-items: center;
  gap: var(--spacing-sm);
  cursor: pointer;
  font-size: var(--font-size-base);
  font-weight: 600;
  color: var(--color-gray-700);
}

.form-checkbox {
  width: 20px;
  height: 20px;
  cursor: pointer;
  accent-color: var(--color-primary);
}

.checkbox-text {
  user-select: none;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: var(--spacing-md);
  padding-top: var(--spacing-xl);
  border-top: 1px solid var(--color-gray-200);
  margin-top: var(--spacing-lg);
}

.cancel-button,
.submit-button {
  padding: var(--spacing-md) var(--spacing-2xl);
  border: none;
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-weight: 600;
  font-family: var(--font-family);
  cursor: pointer;
  transition: all var(--transition-base);
}

.cancel-button {
  background: var(--color-white);
  border: 1px solid var(--color-gray-300);
  color: var(--color-gray-700);
}

.cancel-button:hover {
  background-color: var(--color-gray-50);
  border-color: var(--color-gray-400);
}

.submit-button {
  background: var(--bg-gradient-primary);
  color: var(--color-white);
  box-shadow: var(--shadow-md);
}

.submit-button:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: var(--shadow-lg);
}

.submit-button:active:not(:disabled) {
  transform: translateY(0);
}

.submit-button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
  box-shadow: none;
}

.submit-error {
  padding: var(--spacing-md);
  background-color: var(--color-danger-light);
  color: #721c24;
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  text-align: center;
  border: 1px solid var(--color-danger);
  animation: shake 0.4s ease-in-out;
}

@keyframes shake {
  0%, 100% { transform: translateX(0); }
  25% { transform: translateX(-10px); }
  75% { transform: translateX(10px); }
}

/* Responsive Design */
@media (max-width: 768px) {
  .form-container {
    padding: var(--spacing-2xl);
  }
  
  .form-grid {
    grid-template-columns: 1fr;
    gap: var(--spacing-lg);
  }
  
  .form-group.full-width {
    grid-column: span 1;
  }
  
  .form-title {
    font-size: var(--font-size-3xl);
  }
}

@media (max-width: 576px) {
  .form-container {
    padding: var(--spacing-lg);
  }
  
  .form-actions {
    flex-direction: column-reverse;
  }
  
  .cancel-button,
  .submit-button {
    width: 100%;
  }
}
</style>
