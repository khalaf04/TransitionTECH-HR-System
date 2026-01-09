<template>
  <MainLayout>
    <div class="department-form-view">
      <div class="form-container">
        <div class="form-header">
          <button class="back-button" @click="goBack">← Back</button>
          <h1 class="form-title">{{ isEditMode ? 'Edit Department' : 'Add New Department' }}</h1>
        </div>

        <div v-if="loading" class="loading-state">Loading...</div>
        <form v-else @submit.prevent="handleSubmit" class="department-form">
          <div class="form-grid">
            <!-- Department Name -->
            <div class="form-group full-width">
              <label for="name" class="form-label">Department Name *</label>
              <input
                id="name"
                v-model="formData.name"
                type="text"
                class="form-input"
                :class="{ 'error': errors.name }"
                required
              />
              <span v-if="errors.name" class="error-message">{{ errors.name }}</span>
            </div>

            <!-- Manager -->
            <div class="form-group full-width">
              <label for="manager" class="form-label">Manager</label>
              <input
                id="manager"
                v-model="formData.manager"
                type="text"
                class="form-input"
                placeholder="Optional"
              />
            </div>
          </div>

          <!-- Form Actions -->
          <div class="form-actions">
            <button type="button" @click="goBack" class="cancel-button">Cancel</button>
            <button type="submit" class="submit-button" :disabled="submitting">
              {{ submitting ? 'Saving...' : (isEditMode ? 'Update Department' : 'Create Department') }}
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
import { useDepartmentStore } from '../store/departmentStore'

export default {
  name: 'DepartmentFormView',
  components: {
    MainLayout
  },
  setup() {
    const route = useRoute()
    const router = useRouter()
    const departmentStore = useDepartmentStore()

    const departmentId = computed(() => route.params.id)
    const isEditMode = computed(() => !!departmentId.value)

    const formData = ref({
      name: '',
      manager: ''
    })

    const errors = ref({})
    const loading = ref(false)
    const submitting = ref(false)
    const submitError = ref('')

    const validateForm = () => {
      errors.value = {}

      if (!formData.value.name?.trim()) {
        errors.value.name = 'Department name is required'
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
          ? await departmentStore.updateDepartment(departmentId.value, formData.value)
          : await departmentStore.createDepartment(formData.value)

        if (result.success) {
          router.push({ name: 'Departments' })
        } else {
          submitError.value = result.error || 'Failed to save department'
        }
      } catch (error) {
        submitError.value = 'An unexpected error occurred'
      } finally {
        submitting.value = false
      }
    }

    const goBack = () => {
      router.push({ name: 'Departments' })
    }

    const loadDepartment = async () => {
      if (!isEditMode.value) return

      loading.value = true
      try {
        const result = await departmentStore.fetchDepartment(departmentId.value)
        if (result.success && departmentStore.currentDepartment) {
          const dept = departmentStore.currentDepartment
          formData.value = {
            name: dept.name || '',
            manager: dept.manager || ''
          }
        }
      } catch (error) {
        console.error('Failed to load department:', error)
      } finally {
        loading.value = false
      }
    }

    onMounted(async () => {
      await loadDepartment()
    })

    return {
      formData,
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
.department-form-view {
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

.department-form {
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

.form-group.full-width {
  grid-column: span 2;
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
