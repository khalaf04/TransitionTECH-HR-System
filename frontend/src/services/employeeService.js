import apiClient from './apiClient'

const employeeService = {
  async getAll() {
    const response = await apiClient.get('/employees')
    return response.data
  },

  async getById(id) {
    const response = await apiClient.get(`/employees/${id}`)
    return response.data
  },

  async create(data) {
    const response = await apiClient.post('/employees', data)
    return response.data
  },

  async update(id, data) {
    const response = await apiClient.put(`/employees/${id}`, data)
    return response.data
  },

  async delete(id) {
    const response = await apiClient.delete(`/employees/${id}`)
    return response.data
  }
}

export default employeeService
