import axios from 'axios'
import { useToastStore } from '../store/toastStore'

const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

// Request interceptor: Add JWT token to headers
apiClient.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

// Response interceptor: Handle errors and display toasts
apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    const toastStore = useToastStore()
    
    if (error.response) {
      const status = error.response.status
      const message = error.response.data?.error || error.response.data?.message || error.message
      
      switch (status) {
        case 401:
          // Clear token and redirect to login
          localStorage.removeItem('token')
          localStorage.removeItem('user')
          window.location.href = '/login'
          break
          
        case 403:
          toastStore.error('Access Denied: You do not have permission to perform this action')
          break
          
        case 404:
          toastStore.error('Not Found: The requested resource could not be found')
          break
          
        case 500:
          toastStore.error('Server Error: An unexpected error occurred. Please try again later')
          break
          
        case 400:
          // Bad request - show specific validation errors if available
          if (typeof message === 'string') {
            toastStore.error(message)
          } else {
            toastStore.error('Invalid request. Please check your input and try again')
          }
          break
          
        default:
          toastStore.error(message || 'An error occurred. Please try again')
      }
    } else if (error.request) {
      // Network error
      toastStore.error('Network Error: Unable to connect to the server')
    } else {
      // Other errors
      toastStore.error(error.message || 'An unexpected error occurred')
    }
    
    return Promise.reject(error)
  }
)

export default apiClient
