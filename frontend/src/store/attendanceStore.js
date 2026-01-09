import { defineStore } from 'pinia'
import attendanceService from '../services/attendanceService'
import { useToastStore } from './toastStore'

export const useAttendanceStore = defineStore('attendance', {
  state: () => ({
    attendances: [],
    loading: false,
    error: null
  }),

  actions: {
    async fetchAttendances(filters = {}) {
      this.loading = true
      this.error = null
      try {
        this.attendances = await attendanceService.getAll(filters)
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to fetch attendance records'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async createAttendance(data) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        const newAttendance = await attendanceService.create(data)
        this.attendances.push(newAttendance)
        toastStore.success('Attendance logged successfully')
        return { success: true, data: newAttendance }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to create attendance record'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async updateAttendance(id, data) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        const updatedAttendance = await attendanceService.update(id, data)
        const index = this.attendances.findIndex(att => att.id === parseInt(id))
        if (index !== -1) {
          this.attendances[index] = updatedAttendance
        }
        toastStore.success('Attendance updated successfully')
        return { success: true, data: updatedAttendance }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to update attendance record'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    }
  }
})
