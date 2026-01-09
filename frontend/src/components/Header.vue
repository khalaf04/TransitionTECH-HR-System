<template>
  <header class="header">
    <div class="header-content">
      <!-- Search Bar -->
      <div class="search-container">
        <input 
          type="text" 
          v-model="searchQuery"
          placeholder="Search for something"
          class="search-input"
          @input="handleSearch"
        />
        <span class="search-icon">🔍</span>
      </div>

      <!-- Right Section -->
      <div class="header-right">
        <!-- Date and Time -->
        <div class="datetime">
          {{ currentDateTime }}
        </div>

        <!-- Icons -->
        <button class="icon-button" title="Messages">
          <span class="icon">✉️</span>
        </button>
        <button class="icon-button" title="Notifications">
          <span class="icon">🔔</span>
        </button>
      </div>
    </div>
  </header>
</template>

<script>
import { ref, onMounted, onUnmounted } from 'vue'

export default {
  name: 'Header',
  setup() {
    const searchQuery = ref('')
    const currentDateTime = ref('')
    let intervalId = null

    const updateDateTime = () => {
      const now = new Date()
      const options = { 
        hour: '2-digit', 
        minute: '2-digit',
        hour12: true,
        day: 'numeric',
        month: 'long',
        year: 'numeric'
      }
      const timeStr = now.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit', hour12: true })
      const dateStr = now.toLocaleDateString('en-US', { day: 'numeric', month: 'long', year: 'numeric' })
      currentDateTime.value = `${timeStr}, ${dateStr}`
    }

    const handleSearch = () => {
      // Emit search event or handle search logic
      console.log('Search query:', searchQuery.value)
    }

    onMounted(() => {
      updateDateTime()
      intervalId = setInterval(updateDateTime, 60000) // Update every minute
    })

    onUnmounted(() => {
      if (intervalId) {
        clearInterval(intervalId)
      }
    })

    return {
      searchQuery,
      currentDateTime,
      handleSearch
    }
  }
}
</script>

<style scoped>
.header {
  height: var(--header-height);
  background: var(--color-white);
  border-bottom: 1px solid var(--color-gray-200);
  position: fixed;
  top: 0;
  left: var(--sidebar-width);
  right: 0;
  z-index: 100;
  transition: left var(--transition-slow);
  box-shadow: var(--shadow-sm);
}

.header-content {
  height: 100%;
  padding: 0 var(--spacing-4xl);
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: var(--spacing-xl);
}

.search-container {
  position: relative;
  flex: 1;
  max-width: 500px;
}

.search-input {
  width: 100%;
  padding: var(--spacing-md) 45px var(--spacing-md) var(--spacing-lg);
  border: 1px solid var(--color-gray-200);
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-family: var(--font-family);
  background-color: var(--color-gray-50);
  transition: all var(--transition-base);
}

.search-input:focus {
  outline: none;
  border-color: var(--color-primary);
  background-color: var(--color-white);
  box-shadow: 0 0 0 3px var(--color-primary-bg);
}

.search-input::placeholder {
  color: var(--color-gray-500);
}

.search-icon {
  position: absolute;
  right: var(--spacing-lg);
  top: 50%;
  transform: translateY(-50%);
  font-size: var(--font-size-lg);
  color: var(--color-gray-600);
  pointer-events: none;
  transition: color var(--transition-base);
}

.search-input:focus ~ .search-icon {
  color: var(--color-primary);
}

.header-right {
  display: flex;
  align-items: center;
  gap: var(--spacing-2xl);
}

.datetime {
  font-size: var(--font-size-sm);
  color: var(--color-gray-600);
  white-space: nowrap;
  font-weight: 500;
  padding: var(--spacing-sm) var(--spacing-md);
  background: var(--color-gray-50);
  border-radius: var(--radius-md);
  transition: all var(--transition-base);
}

.datetime:hover {
  background: var(--color-gray-100);
  color: var(--color-gray-700);
}

.icon-button {
  width: 40px;
  height: 40px;
  border: none;
  background: none;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: var(--radius-lg);
  transition: all var(--transition-base);
  position: relative;
}

.icon-button:hover {
  background-color: var(--color-gray-100);
  transform: translateY(-2px);
}

.icon-button:active {
  transform: translateY(0);
}

.icon {
  font-size: var(--font-size-xl);
  transition: transform var(--transition-base);
}

.icon-button:hover .icon {
  transform: scale(1.1);
}

/* Notification badge (optional enhancement) */
.icon-button::after {
  content: '';
  position: absolute;
  top: 8px;
  right: 8px;
  width: 8px;
  height: 8px;
  background: var(--color-danger);
  border-radius: var(--radius-full);
  border: 2px solid var(--color-white);
  opacity: 0;
  transform: scale(0);
  transition: all var(--transition-base);
}

.icon-button.has-notification::after {
  opacity: 1;
  transform: scale(1);
}

/* Responsive Design */
@media (max-width: 992px) {
  .header {
    left: var(--sidebar-width);
  }
  
  .header-content {
    padding: 0 var(--spacing-2xl);
  }
  
  .search-container {
    max-width: 300px;
  }
}

@media (max-width: 768px) {
  .header-content {
    padding: 0 var(--spacing-lg);
    gap: var(--spacing-md);
  }
  
  .datetime {
    display: none;
  }
  
  .header-right {
    gap: var(--spacing-sm);
  }
}

@media (max-width: 576px) {
  .header {
    left: 0;
  }
  
  .search-container {
    max-width: 200px;
  }
  
  .search-input {
    font-size: var(--font-size-sm);
    padding: var(--spacing-sm) 35px var(--spacing-sm) var(--spacing-md);
  }
}
</style>
