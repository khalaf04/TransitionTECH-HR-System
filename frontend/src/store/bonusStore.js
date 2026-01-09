import { defineStore } from 'pinia'
import bonusService from '../services/bonusService'
import { useToastStore } from './toastStore'

export const useBonusStore = defineStore('bonus', {
  state: () => ({
    bonuses: [],
    loading: false,
    error: null
  }),

  actions: {
    async fetchBonuses(filters = {}) {
      this.loading = true
      this.error = null
      try {
        this.bonuses = await bonusService.getAll(filters)
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to fetch bonuses'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async createBonus(data) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        const bonus = await bonusService.create(data)
        this.bonuses.push(bonus)
        toastStore.success('Bonus added successfully')
        return { success: true, data: bonus }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to create bonus'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async updateBonus(id, data) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        const updatedBonus = await bonusService.update(id, data)
        const index = this.bonuses.findIndex(b => b.id === id)
        if (index !== -1) {
          this.bonuses[index] = updatedBonus
        }
        toastStore.success('Bonus updated successfully')
        return { success: true, data: updatedBonus }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to update bonus'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    },

    async deleteBonus(id) {
      this.loading = true
      this.error = null
      const toastStore = useToastStore()
      try {
        await bonusService.delete(id)
        this.bonuses = this.bonuses.filter(b => b.id !== id)
        toastStore.success('Bonus deleted successfully')
        return { success: true }
      } catch (error) {
        this.error = error.response?.data?.error || 'Failed to delete bonus'
        return { success: false, error: this.error }
      } finally {
        this.loading = false
      }
    }
  }
})
