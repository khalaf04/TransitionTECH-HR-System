<template>
  <Modal
    v-model="isOpen"
    :title="isEditMode ? 'Edit Deduction' : 'Add Deduction'"
    size="medium"
    @close="handleClose"
  >
    <form @submit.prevent="handleSubmit" class="deduction-form">
      <div class="form-group">
        <label for="amount" class="form-label">Amount *</label>
        <input
          id="amount"
          v-model.number="formData.amount"
          type="number"
          step="0.01"
          min="0.01"
          class="form-input"
          :class="{ 'error': errors.amount }"
          required
        />
        <span v-if="errors.amount" class="error-message">{{ errors.amount }}</span>
      </div>

      <div class="form-group">
        <label for="type" class="form-label">Type *</label>
        <input
          id="type"
          v-model="formData.type"
          type="text"
          class="form-input"
          :class="{ 'error': errors.type }"
          maxlength="200"
          placeholder="e.g., Loan Repayment, Advance Deduction"
          required
        />
        <span v-if="errors.type" class="error-message">{{ errors.type }}</span>
      </div>

      <div class="form-group">
        <label for="reason" class="form-label">Reason</label>
        <textarea
          id="reason"
          v-model="formData.reason"
          class="form-input form-textarea"
          rows="3"
          maxlength="500"
          placeholder="Optional additional details"
        ></textarea>
      </div>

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

      <div v-if="submitError" class="submit-error">{{ submitError }}</div>
    </form>

    <template #footer>
      <button type="button" @click="handleClose" class="cancel-button">Cancel</button>
      <button type="submit" @click="handleSubmit" class="submit-button" :disabled="submitting">
        {{ submitting ? 'Saving...' : (isEditMode ? 'Update Deduction' : 'Add Deduction') }}
      </button>
    </template>
  </Modal>
</template>

<script>
import { ref, watch, computed } from 'vue'
import Modal from './Modal.vue'
import { useDeductionStore } from '../store/deductionStore'

export default {
  name: 'DeductionFormModal',
  components: {
    Modal
  },
  props: {
    modelValue: {
      type: Boolean,
      required: true
    },
    deduction: {
      type: Object,
      default: null
    },
    employeeId: {
      type: Number,
      required: true
    },
    month: {
      type: String,
      required: true
    }
  },
  emits: ['update:modelValue', 'success'],
  setup(props, { emit }) {
    const deductionStore = useDeductionStore()

    const isOpen = computed({
      get: () => props.modelValue,
      set: (value) => emit('update:modelValue', value)
    })

    const isEditMode = computed(() => !!props.deduction)

    const formData = ref({
      amount: 0,
      type: '',
      reason: '',
      date: new Date().toISOString().split('T')[0]
    })

    const errors = ref({})
    const submitting = ref(false)
    const submitError = ref('')

    // Watch for deduction prop changes to populate form in edit mode
    watch(() => props.deduction, (newDeduction) => {
      if (newDeduction) {
        formData.value = {
          amount: newDeduction.amount || 0,
          type: newDeduction.type || '',
          reason: newDeduction.reason || '',
          date: newDeduction.date ? newDeduction.date.split('T')[0] : new Date().toISOString().split('T')[0]
        }
      }
    }, { immediate: true })

    // Reset form when modal opens/closes
    watch(isOpen, (newValue) => {
      if (newValue && !props.deduction) {
        resetForm()
      }
      if (!newValue) {
        errors.value = {}
        submitError.value = ''
      }
    })

    const resetForm = () => {
      formData.value = {
        amount: 0,
        type: '',
        reason: '',
        date: new Date().toISOString().split('T')[0]
      }
      errors.value = {}
      submitError.value = ''
    }

    const validateForm = () => {
      errors.value = {}

      if (!formData.value.amount || formData.value.amount <= 0) {
        errors.value.amount = 'Amount must be greater than 0'
      }

      if (!formData.value.type?.trim()) {
        errors.value.type = 'Type is required'
      }

      if (!formData.value.date) {
        errors.value.date = 'Date is required'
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
        const payload = {
          employeeId: props.employeeId,
          amount: formData.value.amount,
          type: formData.value.type.trim(),
          reason: formData.value.reason?.trim() || null,
          date: formData.value.date,
          month: props.month
        }

        const result = isEditMode.value
          ? await deductionStore.updateDeduction(props.deduction.id, payload)
          : await deductionStore.createDeduction(payload)

        if (result.success) {
          emit('success')
          isOpen.value = false
          resetForm()
        } else {
          submitError.value = result.error || 'Failed to save deduction'
        }
      } catch (error) {
        submitError.value = 'An unexpected error occurred'
      } finally {
        submitting.value = false
      }
    }

    const handleClose = () => {
      isOpen.value = false
    }

    return {
      isOpen,
      isEditMode,
      formData,
      errors,
      submitting,
      submitError,
      handleSubmit,
      handleClose
    }
  }
}
</script>

<style scoped>
.deduction-form {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-xl);
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-sm);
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

.form-textarea {
  resize: vertical;
  min-height: 80px;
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

.submit-error {
  padding: var(--spacing-md);
  background-color: var(--color-danger-light);
  color: #721c24;
  border-radius: var(--radius-lg);
  font-size: var(--font-size-sm);
  text-align: center;
  border: 1px solid var(--color-danger);
  animation: shake 0.4s ease-in-out;
}

@keyframes shake {
  0%, 100% { transform: translateX(0); }
  25% { transform: translateX(-10px); }
  75% { transform: translateX(10px); }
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
</style>
