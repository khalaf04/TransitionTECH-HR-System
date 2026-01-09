import { defineStore } from 'pinia'
import authService from '../services/authService'
import { useToastStore } from './toastStore'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    user: JSON.parse(localStorage.getItem('user')) || null,
    token: localStorage.getItem('token') || null
  }),

  getters: {
    isAuthenticated: (state) => !!state.token,
    currentUser: (state) => state.user,
    userRole: (state) => state.user?.role || null
  },

  actions: {
    async login(username, password) {
      const toastStore = useToastStore()
      try {
        const data = await authService.login(username, password)
        
        this.token = data.token
        this.user = {
          username: data.username,
          role: data.role
        }

        // Store in localStorage
        localStorage.setItem('token', data.token)
        localStorage.setItem('user', JSON.stringify(this.user))

        toastStore.success(`Welcome back, ${data.username}!`)
        return { success: true }
      } catch (error) {
        return {
          success: false,
          error: error.response?.data?.error || 'Login failed'
        }
      }
    },

    logout() {
      authService.logout()
      this.token = null
      this.user = null
    },

    checkAuth() {
      const token = localStorage.getItem('token')
      const user = localStorage.getItem('user')
      
      if (token && user) {
        this.token = token
        this.user = JSON.parse(user)
        return true
      }
      
      return false
    }
  }
})
