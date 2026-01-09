<template>
  <div class="main-layout">
    <Sidebar />
    <div class="main-content">
      <Header />
      <div class="content-area">
        <slot></slot>
      </div>
    </div>
  </div>
</template>

<script>
import Sidebar from './Sidebar.vue'
import Header from './Header.vue'

export default {
  name: 'MainLayout',
  components: {
    Sidebar,
    Header
  }
}
</script>

<style scoped>
.main-layout {
  display: flex;
  min-height: 100vh;
  background: var(--bg-gradient-light);
  position: relative;
}

.main-content {
  flex: 1;
  margin-left: var(--sidebar-width);
  display: flex;
  flex-direction: column;
  transition: margin-left var(--transition-slow);
  min-width: 0;
}

.content-area {
  margin-top: var(--header-height);
  padding: var(--spacing-3xl) var(--spacing-4xl);
  min-height: calc(100vh - var(--header-height));
  animation: fadeIn var(--transition-slow) ease-in;
}

@keyframes fadeIn {
  from {
    opacity: 0;
    transform: translateY(10px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

/* Responsive Design */
@media (max-width: 992px) {
  .main-content {
    margin-left: var(--sidebar-width);
  }
  
  .content-area {
    padding: var(--spacing-2xl) var(--spacing-3xl);
  }
}

@media (max-width: 768px) {
  .content-area {
    padding: var(--spacing-xl) var(--spacing-2xl);
  }
}

@media (max-width: 576px) {
  .main-content {
    margin-left: 0;
  }
  
  .content-area {
    padding: var(--spacing-lg);
  }
}
</style>
