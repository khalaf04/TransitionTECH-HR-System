import { defineStore } from 'pinia'
import payrollService from '../services/payrollService'

export const usePayrollStore = defineStore('payroll', {
  state: () => ({
    payrollItems: [],
    currentEmployeeSalary: null,
    loading: false,
    error: null
  }),

  actions: {
    async calculatePayroll(month) {
      this.loading = true
      this.error = null
      try {
        this.payrollItems = await payrollService.preview(month)
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to calculate payroll'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async exportPayroll(month) {
      this.loading = true
      this.error = null
      try {
        const blob = await payrollService.export(month)
        
        // Create download link
        const url = window.URL.createObjectURL(blob)
        const link = document.createElement('a')
        link.href = url
        link.download = `payroll_${month}.csv`
        document.body.appendChild(link)
        link.click()
        document.body.removeChild(link)
        window.URL.revokeObjectURL(url)
        
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to export payroll'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async fetchEmployeeSalary(employeeId, month) {
      this.loading = true
      this.error = null
      try {
        this.currentEmployeeSalary = await payrollService.getEmployeeSalary(employeeId, month)
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to fetch employee salary'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    }
  }
})
