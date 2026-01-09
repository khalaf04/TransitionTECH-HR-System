import apiClient from './apiClient'

const attendanceService = {
  async getAll(filters = {}) {
    const params = new URLSearchParams()
    if (filters.employeeId) params.append('employeeId', filters.employeeId)
    if (filters.from) params.append('from', filters.from)
    if (filters.to) params.append('to', filters.to)
    
    const queryString = params.toString()
    const url = queryString ? `/attendance?${queryString}` : '/attendance'
    
    const response = await apiClient.get(url)
    return response.data
  },

  async create(data) {
    const response = await apiClient.post('/attendance', data)
    return response.data
  },

  async update(id, data) {
    const response = await apiClient.put(`/attendance/${id}`, data)
    return response.data
  }
}

export default attendanceService
