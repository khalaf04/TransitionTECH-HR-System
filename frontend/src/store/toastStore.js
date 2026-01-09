import { defineStore } from 'pinia'

export const useToastStore = defineStore('toast', {
  state: () => ({
    toasts: [],
    nextId: 1
  }),
  
  actions: {
    addToast(message, type = 'info', duration = 5000) {
      const id = this.nextId++
      const toast = {
        id,
        message,
        type
      }
      
      this.toasts.push(toast)
      
      // Auto-remove toast after duration
      if (duration > 0) {
        setTimeout(() => {
          this.removeToast(id)
        }, duration)
      }
      
      return id
    },
    
    removeToast(id) {
      const index = this.toasts.findIndex(t => t.id === id)
      if (index > -1) {
        this.toasts.splice(index, 1)
      }
    },
    
    success(message, duration = 5000) {
      return this.addToast(message, 'success', duration)
    },
    
    error(message, duration = 7000) {
      return this.addToast(message, 'error', duration)
    },
    
    warning(message, duration = 6000) {
      return this.addToast(message, 'warning', duration)
    },
    
    info(message, duration = 5000) {
      return this.addToast(message, 'info', duration)
    },
    
    clearAll() {
      this.toasts = []
    }
  }
})
