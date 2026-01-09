import apiClient from './apiClient'

const deductionService = {
  async getAll(filters = {}) {
    try {
      const params = new URLSearchParams()
      if (filters.employeeId) params.append('employeeId', filters.employeeId)
      if (filters.month) params.append('month', filters.month)
      
      const queryString = params.toString()
      const url = queryString ? `/deduction?${queryString}` : '/deduction'
      
      const response = await apiClient.get(url)
      return response.data
    } catch (error) {
      throw error
    }
  },

  async create(data) {
    try {
      const response = await apiClient.post('/deduction', data)
      return response.data
    } catch (error) {
      throw error
    }
  },

  async update(id, data) {
    try {
      const response = await apiClient.put(`/deduction/${id}`, data)
      return response.data
    } catch (error) {
      throw error
    }
  },

  async delete(id) {
    try {
      const response = await apiClient.delete(`/deduction/${id}`)
      return response.data
    } catch (error) {
      throw error
    }
  }
}

export default deductionService
