import apiClient from './apiClient'

const payrollService = {
  async preview(month) {
    const response = await apiClient.get(`/payroll/preview?month=${month}`)
    return response.data
  },

  async export(month) {
    const response = await apiClient.get(`/payroll/export?month=${month}`, {
      responseType: 'blob'
    })
    return response.data
  },

  async getEmployeeSalary(employeeId, month) {
    const response = await apiClient.get(`/payroll/${employeeId}?month=${month}`)
    return response.data
  }
}

export default payrollService
