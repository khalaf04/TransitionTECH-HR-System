import { defineStore } from 'pinia'
import employeeService from '../services/employeeService'
import { useToastStore } from './toastStore'

export const useEmployeeStore = defineStore('employee', {
  state: () => ({
    employees: [],
    currentEmployee: null,
    loading: false,
    error: null
  }),

  getters: {
    getEmployeeById: (state) => (id) => {
      return state.employees.find(emp => emp.id === parseInt(id))
    }
  },

  actions: {
    async fetchEmployees() {
      this.loading = true
      this.error = null
      try {
        this.employees = await employeeService.getAll()
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to fetch employees'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async fetchEmployee(id) {
      this.loading = true
      this.error = null
      try {
        this.currentEmployee = await employeeService.getById(id)
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to fetch employee'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async createEmployee(data) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        const newEmployee = await employeeService.create(data)
        this.employees.push(newEmployee)
        toastStore.success('Employee created successfully')
        return { success: true, data: newEmployee }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to create employee'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async updateEmployee(id, data) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        const updatedEmployee = await employeeService.update(id, data)
        const index = this.employees.findIndex(emp => emp.id === parseInt(id))
        if (index !== -1) {
          this.employees[index] = updatedEmployee
        }
        if (this.currentEmployee?.id === parseInt(id)) {
          this.currentEmployee = updatedEmployee
        }
        toastStore.success('Employee updated successfully')
        return { success: true, data: updatedEmployee }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to update employee'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async deleteEmployee(id) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        await employeeService.delete(id)
        this.employees = this.employees.filter(emp => emp.id !== parseInt(id))
        if (this.currentEmployee?.id === parseInt(id)) {
          this.currentEmployee = null
        }
        toastStore.success('Employee deactivated successfully')
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to delete employee'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    }
  }
})
