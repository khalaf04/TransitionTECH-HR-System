import { defineStore } from 'pinia'
import deductionService from '../services/deductionService'
import { useToastStore } from './toastStore'

export const useDeductionStore = defineStore('deduction', {
  state: () => ({
    deductions: [],
    loading: false,
    error: null
  }),

  actions: {
    async fetchDeductions(filters = {}) {
      this.loading = true
      this.error = null
      try {
        this.deductions = await deductionService.getAll(filters)
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to fetch deductions'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async createDeduction(data) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        const deduction = await deductionService.create(data)
        this.deductions.push(deduction)
        toastStore.success('Deduction added successfully')
        return { success: true, data: deduction }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to create deduction'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async updateDeduction(id, data) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        const updatedDeduction = await deductionService.update(id, data)
        const index = this.deductions.findIndex(d => d.id === id)
        if (index !== -1) {
          this.deductions[index] = updatedDeduction
        }
        toastStore.success('Deduction updated successfully')
        return { success: true, data: updatedDeduction }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to update deduction'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async deleteDeduction(id) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        await deductionService.delete(id)
        this.deductions = this.deductions.filter(d => d.id !== id)
        toastStore.success('Deduction deleted successfully')
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to delete deduction'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    }
  }
})
