<template>
  <aside class="sidebar">
    <div class="sidebar-content">
      <!-- Logo Section -->
      <div class="logo-section">
        <img src="../assets/transitionTECH_logo.png" alt="TransitionTECH" class="logo" />
      </div>

      <!-- User Profile Section -->
      <div class="user-profile">
        <div class="user-avatar">
          <span>{{ userInitials }}</span>
        </div>
        <div class="user-info">
          <div class="user-name">{{ user?.username }}</div>
          <div class="user-role">{{ user?.role }}</div>
        </div>
      </div>

      <!-- Navigation Menu -->
      <nav class="nav-menu">
        <router-link 
          v-for="item in menuItems" 
          :key="item.path"
          :to="item.path"
          class="nav-item"
          :class="{ 'active': isActive(item.path) }"
        >
          <span class="nav-icon">{{ item.icon }}</span>
          <span class="nav-label">{{ item.label }}</span>
        </router-link>
      </nav>

      <!-- Account Section -->
      <div class="account-section">
        <div class="account-label">Account</div>
        <button class="account-item" @click="goToProfile">
          <span class="account-icon">👤</span>
          <span>Profile</span>
        </button>
        <button class="account-item" @click="goToSettings">
          <span class="account-icon">⚙️</span>
          <span>Settings</span>
        </button>
        <button class="account-item logout" @click="handleLogout">
          <span class="account-icon">🚪</span>
          <span>Logout</span>
        </button>
      </div>
    </div>
  </aside>
</template>

<script>
import { computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../store/authStore'

export default {
  name: 'Sidebar',
  setup() {
    const router = useRouter()
    const route = useRoute()
    const authStore = useAuthStore()

    const user = computed(() => authStore.currentUser)
    
    const userInitials = computed(() => {
      if (!user.value?.username) return '?'
      return user.value.username.substring(0, 2).toUpperCase()
    })

    const menuItems = computed(() => {
      const items = [
        { path: '/employees', label: 'Employees', icon: '👥' }
      ]

      // Add Departments for all authenticated users
      items.push({ path: '/departments', label: 'Departments', icon: '🏢' })

      // Add Salaries only for HR Admin and Payroll Officer
      if (user.value?.role === 'HRAdmin' || user.value?.role === 'PayrollOfficer') {
        items.push({ path: '/salary', label: 'Salaries', icon: '💰' })
      }

      return items
    })

    const isActive = (path) => {
      return route.path.startsWith(path)
    }

    const goToProfile = () => {
      router.push('/profile')
    }

    const goToSettings = () => {
      router.push('/settings')
    }

    const handleLogout = () => {
      authStore.logout()
      router.push('/login')
    }

    return {
      user,
      userInitials,
      menuItems,
      isActive,
      goToProfile,
      goToSettings,
      handleLogout
    }
  }
}
</script>

<style scoped>
.sidebar {
  width: var(--sidebar-width);
  height: 100vh;
  background: var(--bg-gradient-sidebar);
  border-right: 1px solid var(--color-gray-300);
  display: flex;
  flex-direction: column;
  position: fixed;
  left: 0;
  top: 0;
  z-index: 200;
  transition: width var(--transition-slow), transform var(--transition-slow);
  overflow-x: hidden;
  overflow-y: auto;
}

.sidebar-content {
  display: flex;
  flex-direction: column;
  height: 100%;
  padding: var(--spacing-xl) 0;
}

.logo-section {
  padding: 0 var(--spacing-xl) var(--spacing-xl);
  text-align: center;
  border-bottom: 1px solid var(--color-gray-300);
  transition: padding var(--transition-base);
}

.logo {
  width: 100px;
  height: auto;
  transition: transform var(--transition-base);
}

.logo:hover {
  transform: scale(1.05);
}

.user-profile {
  padding: var(--spacing-xl);
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: var(--spacing-md);
  border-bottom: 1px solid var(--color-gray-300);
  transition: padding var(--transition-base);
}

.user-avatar {
  width: 48px;
  height: 48px;
  border-radius: var(--radius-full);
  background: var(--bg-gradient-primary);
  display: flex;
  align-items: center;
  justify-content: center;
  color: var(--color-white);
  font-weight: 600;
  font-size: var(--font-size-lg);
  box-shadow: var(--shadow-md);
  transition: transform var(--transition-base), box-shadow var(--transition-base);
}

.user-avatar:hover {
  transform: scale(1.1);
  box-shadow: var(--shadow-lg);
}

.user-info {
  text-align: center;
  min-width: 0;
}

.user-name {
  font-size: var(--font-size-base);
  font-weight: 600;
  color: var(--color-gray-900);
  margin-bottom: 2px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
}

.user-role {
  font-size: var(--font-size-xs);
  color: var(--color-gray-600);
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.nav-menu {
  flex: 1;
  padding: var(--spacing-xl) 0;
  display: flex;
  flex-direction: column;
  gap: var(--spacing-xs);
}

.nav-item {
  display: flex;
  align-items: center;
  gap: var(--spacing-md);
  padding: var(--spacing-md) var(--spacing-xl);
  color: var(--color-gray-700);
  text-decoration: none;
  transition: all var(--transition-base);
  font-size: var(--font-size-base);
  border-left: 3px solid transparent;
  position: relative;
}

.nav-item::before {
  content: '';
  position: absolute;
  left: 0;
  top: 0;
  bottom: 0;
  width: 3px;
  background: var(--color-primary);
  transform: scaleY(0);
  transition: transform var(--transition-base);
}

.nav-item:hover {
  background-color: var(--color-primary-bg);
  color: var(--color-primary);
  padding-left: calc(var(--spacing-xl) + 4px);
}

.nav-item.active {
  background-color: var(--color-primary-bg);
  color: var(--color-primary);
  font-weight: 600;
}

.nav-item.active::before {
  transform: scaleY(1);
}

.nav-icon {
  font-size: var(--font-size-xl);
  flex-shrink: 0;
  transition: transform var(--transition-base);
}

.nav-item:hover .nav-icon {
  transform: scale(1.15);
}

.nav-label {
  font-size: var(--font-size-base);
  white-space: nowrap;
}

.account-section {
  padding: var(--spacing-xl) 0 0;
  border-top: 1px solid var(--color-gray-300);
}

.account-label {
  padding: 0 var(--spacing-xl) var(--spacing-md);
  font-size: var(--font-size-xs);
  font-weight: 600;
  color: var(--color-gray-600);
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.account-item {
  width: 100%;
  display: flex;
  align-items: center;
  gap: var(--spacing-md);
  padding: var(--spacing-sm) var(--spacing-xl);
  background: none;
  border: none;
  color: var(--color-gray-700);
  font-size: var(--font-size-base);
  font-family: var(--font-family);
  cursor: pointer;
  transition: all var(--transition-base);
  text-align: left;
}

.account-item:hover {
  background-color: var(--color-primary-bg);
  color: var(--color-primary);
  padding-left: calc(var(--spacing-xl) + 4px);
}

.account-item.logout:hover {
  background-color: rgba(220, 53, 69, 0.1);
  color: var(--color-danger);
}

.account-icon {
  font-size: var(--font-size-lg);
  flex-shrink: 0;
  transition: transform var(--transition-base);
}

.account-item:hover .account-icon {
  transform: scale(1.15);
}

/* Responsive Design */
@media (max-width: 992px) {
  .logo {
    width: 60px;
  }
  
  .nav-label,
  .user-info,
  .account-label {
    display: none;
  }
  
  .nav-item,
  .account-item {
    justify-content: center;
    padding-left: var(--spacing-xl);
    padding-right: var(--spacing-xl);
  }
  
  .nav-item:hover,
  .account-item:hover {
    padding-left: var(--spacing-xl);
  }
}

@media (max-width: 576px) {
  .sidebar {
    transform: translateX(-100%);
  }
  
  .sidebar.mobile-open {
    transform: translateX(0);
  }
}
</style>
