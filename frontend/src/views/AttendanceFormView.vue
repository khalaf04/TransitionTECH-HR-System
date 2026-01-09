<template>
  <MainLayout>
    <div class="attendance-form-view">
      <div class="form-container">
        <div class="form-header">
          <button class="back-button" @click="goBack">← Back</button>
          <h1 class="form-title">{{ isEditMode ? 'Edit Attendance' : 'Log Attendance' }}</h1>
        </div>

        <div v-if="loading" class="loading-state">Loading...</div>
        <form v-else @submit.prevent="handleSubmit" class="attendance-form">
          <div class="form-grid">
            <!-- Employee -->
            <div class="form-group">
              <label for="employeeId" class="form-label">Employee *</label>
              <select
                id="employeeId"
                v-model="formData.employeeId"
                class="form-input"
                :class="{ 'error': errors.employeeId }"
                required
              >
                <option :value="null">Select Employee</option>
                <option 
                  v-for="emp in employees" 
                  :key="emp.id" 
                  :value="emp.id"
                >
                  {{ emp.fullName }}
                </option>
              </select>
              <span v-if="errors.employeeId" class="error-message">{{ errors.employeeId }}</span>
            </div>

            <!-- Date -->
            <div class="form-group">
              <label for="date" class="form-label">Date *</label>
              <input
                id="date"
                v-model="formData.date"
                type="date"
                class="form-input"
                :class="{ 'error': errors.date }"
                required
              />
              <span v-if="errors.date" class="error-message">{{ errors.date }}</span>
            </div>

            <!-- Check In -->
            <div class="form-group">
              <label for="checkIn" class="form-label">Check In</label>
              <input
                id="checkIn"
                v-model="formData.checkIn"
                type="time"
                class="form-input"
              />
            </div>

            <!-- Check Out -->
            <div class="form-group">
              <label for="checkOut" class="form-label">Check Out</label>
              <input
                id="checkOut"
                v-model="formData.checkOut"
                type="time"
                class="form-input"
              />
            </div>

            <!-- Status -->
            <div class="form-group">
              <label for="status" class="form-label">Status *</label>
              <select
                id="status"
                v-model="formData.status"
                class="form-input"
                :class="{ 'error': errors.status }"
                required
              >
                <option value="">Select Status</option>
                <option value="Present">Present</option>
                <option value="Absent">Absent</option>
                <option value="Late">Late</option>
                <option value="Holiday">Holiday</option>
              </select>
              <span v-if="errors.status" class="error-message">{{ errors.status }}</span>
            </div>

            <!-- Late Minutes -->
            <div class="form-group">
              <label for="lateMinutes" class="form-label">Late Minutes</label>
              <input
                id="lateMinutes"
                v-model.number="formData.lateMinutes"
                type="number"
                min="0"
                class="form-input"
              />
            </div>
          </div>

          <!-- Form Actions -->
          <div class="form-actions">
            <button type="button" @click="goBack" class="cancel-button">Cancel</button>
            <button type="submit" class="submit-button" :disabled="submitting">
              {{ submitting ? 'Saving...' : (isEditMode ? 'Update Attendance' : 'Log Attendance') }}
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
import { useAttendanceStore } from '../store/attendanceStore'
import employeeService from '../services/employeeService'
import attendanceService from '../services/attendanceService'

export default {
  name: 'AttendanceFormView',
  components: {
    MainLayout
  },
  setup() {
    const route = useRoute()
    const router = useRouter()
    const attendanceStore = useAttendanceStore()

    const attendanceId = computed(() => route.params.id)
    const isEditMode = computed(() => !!attendanceId.value)

    const formData = ref({
      employeeId: null,
      date: '',
      checkIn: '',
      checkOut: '',
      status: '',
      lateMinutes: 0
    })

    const employees = ref([])
    const errors = ref({})
    const loading = ref(false)
    const submitting = ref(false)
    const submitError = ref('')

    const validateForm = () => {
      errors.value = {}

      if (!formData.value.employeeId) {
        errors.value.employeeId = 'Employee is required'
      }

      if (!formData.value.date) {
        errors.value.date = 'Date is required'
      }

      if (!formData.value.status) {
        errors.value.status = 'Status is required'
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
        // Prepare data for submission
        const submitData = {
          employeeId: formData.value.employeeId,
          date: formData.value.date,
          checkIn: formData.value.checkIn ? `${formData.value.date}T${formData.value.checkIn}:00` : null,
          checkOut: formData.value.checkOut ? `${formData.value.date}T${formData.value.checkOut}:00` : null,
          status: formData.value.status,
          lateMinutes: formData.value.lateMinutes || 0
        }

        const result = isEditMode.value
          ? await attendanceStore.updateAttendance(attendanceId.value, submitData)
          : await attendanceStore.createAttendance(submitData)

        if (result.success) {
          router.push({ name: 'Attendance' })
        } else {
          submitError.value = result.error || 'Failed to save attendance record'
        }
      } catch (error) {
        submitError.value = 'An unexpected error occurred'
      } finally {
        submitting.value = false
      }
    }

    const goBack = () => {
      router.push({ name: 'Attendance' })
    }

    const loadEmployees = async () => {
      try {
        employees.value = await employeeService.getAll()
      } catch (error) {
        console.error('Failed to load employees:', error)
      }
    }

    const loadAttendance = async () => {
      if (!isEditMode.value) return

      loading.value = true
      try {
        const attendance = await attendanceService.getAll({ id: attendanceId.value })
        if (attendance && attendance.length > 0) {
          const att = attendance[0]
          
          // Extract time from datetime strings
          const extractTime = (dateTimeString) => {
            if (!dateTimeString) return ''
            const date = new Date(dateTimeString)
            return date.toTimeString().slice(0, 5) // HH:MM format
          }

          formData.value = {
            employeeId: att.employeeId || null,
            date: att.date ? att.date.split('T')[0] : '',
            checkIn: extractTime(att.checkIn),
            checkOut: extractTime(att.checkOut),
            status: att.status || '',
            lateMinutes: att.lateMinutes || 0
          }
        }
      } catch (error) {
        console.error('Failed to load attendance:', error)
      } finally {
        loading.value = false
      }
    }

    onMounted(async () => {
      await loadEmployees()
      await loadAttendance()
    })

    return {
      formData,
      employees,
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
.attendance-form-view {
  max-width: 900px;
  margin: 0 auto;
}

.form-container {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  padding: 32px;
}

.form-header {
  margin-bottom: 32px;
}

.back-button {
  padding: 8px 16px;
  background: white;
  border: 1px solid #dee2e6;
  border-radius: 8px;
  font-size: 14px;
  cursor: pointer;
  transition: all 0.2s;
  margin-bottom: 16px;
}

.back-button:hover {
  background-color: #f8f9fa;
}

.form-title {
  font-size: 28px;
  font-weight: 700;
  color: #212529;
  margin: 0;
}

.loading-state {
  padding: 40px;
  text-align: center;
  color: #6c757d;
}

.attendance-form {
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.form-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 20px;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.form-label {
  font-size: 14px;
  font-weight: 600;
  color: #495057;
}

.form-input {
  padding: 12px 16px;
  border: 1px solid #dee2e6;
  border-radius: 8px;
  font-size: 14px;
  transition: border-color 0.2s;
}

.form-input:focus {
  outline: none;
  border-color: #667eea;
}

.form-input.error {
  border-color: #dc3545;
}

.error-message {
  font-size: 12px;
  color: #dc3545;
}

.form-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  padding-top: 20px;
  border-top: 1px solid #e9ecef;
}

.cancel-button,
.submit-button {
  padding: 12px 24px;
  border: none;
  border-radius: 8px;
  font-size: 14px;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s;
}

.cancel-button {
  background: white;
  border: 1px solid #dee2e6;
  color: #495057;
}

.cancel-button:hover {
  background-color: #f8f9fa;
}

.submit-button {
  background-color: #667eea;
  color: white;
}

.submit-button:hover:not(:disabled) {
  background-color: #5568d3;
}

.submit-button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.submit-error {
  padding: 12px;
  background-color: #f8d7da;
  color: #721c24;
  border-radius: 8px;
  font-size: 14px;
  text-align: center;
}
</style>
