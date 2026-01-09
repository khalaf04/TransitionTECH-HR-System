<template>
  <MainLayout>
    <div class="dashboard-view">
      <h1 class="page-title">Dashboard</h1>
      <div class="welcome-card">
        <h2>Welcome to TransitionTECH HR System</h2>
        <p>User: <strong>{{ user?.username }}</strong> ({{ user?.role }})</p>
      </div>
    </div>
  </MainLayout>
</template>

<script>
import { computed } from 'vue'
import { useAuthStore } from '../store/authStore'
import MainLayout from '../components/MainLayout.vue'

export default {
  name: 'DashboardView',
  components: {
    MainLayout
  },
  setup() {
    const authStore = useAuthStore()
    const user = computed(() => authStore.currentUser)

    return {
      user
    }
  }
}
</script>

<style scoped>
.dashboard-view {
  max-width: 1200px;
  animation: fadeIn 0.4s ease-in;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(10px); }
  to { opacity: 1; transform: translateY(0); }
}

.page-title {
  font-size: var(--font-size-5xl);
  font-weight: 700;
  color: var(--color-gray-900);
  margin-bottom: var(--spacing-2xl);
  position: relative;
  padding-bottom: var(--spacing-sm);
}

.page-title::after {
  content: '';
  position: absolute;
  bottom: 0;
  left: 0;
  width: 60px;
  height: 4px;
  background: var(--bg-gradient-primary);
  border-radius: var(--radius-full);
}

.welcome-card {
  background: var(--color-white);
  border-radius: var(--radius-xl);
  padding: var(--spacing-4xl);
  box-shadow: var(--shadow-lg);
  transition: all var(--transition-base);
  position: relative;
  overflow: hidden;
}

.welcome-card::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  height: 4px;
  background: var(--bg-gradient-primary);
}

.welcome-card:hover {
  box-shadow: var(--shadow-xl);
  transform: translateY(-2px);
}

.welcome-card h2 {
  font-size: var(--font-size-3xl);
  color: var(--color-gray-900);
  margin-bottom: var(--spacing-md);
  font-weight: 600;
}

.welcome-card p {
  font-size: var(--font-size-lg);
  color: var(--color-gray-600);
  line-height: 1.6;
}

.welcome-card strong {
  color: var(--color-primary);
  font-weight: 600;
}

/* Responsive Design */
@media (max-width: 768px) {
  .page-title {
    font-size: var(--font-size-4xl);
  }
  
  .welcome-card {
    padding: var(--spacing-2xl);
  }
  
  .welcome-card h2 {
    font-size: var(--font-size-2xl);
  }
  
  .welcome-card p {
    font-size: var(--font-size-base);
  }
}
</style>
