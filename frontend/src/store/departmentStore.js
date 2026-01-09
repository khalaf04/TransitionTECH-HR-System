import { defineStore } from 'pinia'
import departmentService from '../services/departmentService'
import { useToastStore } from './toastStore'

export const useDepartmentStore = defineStore('department', {
  state: () => ({
    departments: [],
    currentDepartment: null,
    departmentEmployees: [],
    loading: false,
    error: null
  }),

  getters: {
    getDepartmentById: (state) => (id) => {
      return state.departments.find(dept => dept.id === parseInt(id))
    }
  },

  actions: {
    async fetchDepartments() {
      this.loading = true
      this.error = null
      try {
        this.departments = await departmentService.getAll()
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to fetch departments'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async fetchDepartment(id) {
      this.loading = true
      this.error = null
      try {
        this.currentDepartment = await departmentService.getById(id)
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to fetch department'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async fetchDepartmentEmployees(id) {
      this.loading = true
      this.error = null
      try {
        this.departmentEmployees = await departmentService.getEmployees(id)
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to fetch department employees'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async createDepartment(data) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        const newDepartment = await departmentService.create(data)
        this.departments.push(newDepartment)
        toastStore.success('Department created successfully')
        return { success: true, data: newDepartment }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to create department'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async updateDepartment(id, data) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        const updatedDepartment = await departmentService.update(id, data)
        const index = this.departments.findIndex(dept => dept.id === parseInt(id))
        if (index !== -1) {
          this.departments[index] = updatedDepartment
        }
        if (this.currentDepartment?.id === parseInt(id)) {
          this.currentDepartment = updatedDepartment
        }
        toastStore.success('Department updated successfully')
        return { success: true, data: updatedDepartment }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to update department'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async deleteDepartment(id) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        await departmentService.delete(id)
        this.departments = this.departments.filter(dept => dept.id !== parseInt(id))
        if (this.currentDepartment?.id === parseInt(id)) {
          this.currentDepartment = null
        }
        toastStore.success('Department deleted successfully')
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to delete department'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    }
  }
})
