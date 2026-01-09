import apiClient from './apiClient'

const departmentService = {
  async getAll() {
    const response = await apiClient.get('/departments')
    return response.data
  },

  async getById(id) {
    const response = await apiClient.get(`/departments/${id}`)
    return response.data
  },

  async getEmployees(id) {
    const response = await apiClient.get(`/departments/${id}/employees`)
    return response.data
  },

  async create(data) {
    const response = await apiClient.post('/departments', data)
    return response.data
  },

  async update(id, data) {
    const response = await apiClient.put(`/departments/${id}`, data)
    return response.data
  },

  async delete(id) {
    const response = await apiClient.delete(`/departments/${id}`)
    return response.data
  }
}

export default departmentService
