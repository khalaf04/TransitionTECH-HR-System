<template>
  <div class="login-container">
    <div class="login-card">
      <div class="logo-section">
        <img src="../assets/transitionTECH_logo.png" alt="TransitionTECH Logo" class="logo" />
        <h1>HR System</h1>
      </div>

      <form @submit.prevent="handleLogin" class="login-form">
        <div class="form-group">
          <label for="username">Username</label>
          <input
            id="username"
            v-model="username"
            type="text"
            placeholder="Enter your username"
            :class="{ 'error': errors.username }"
            @input="clearError('username')"
          />
          <span v-if="errors.username" class="error-message">{{ errors.username }}</span>
        </div>

        <div class="form-group">
          <label for="password">Password</label>
          <input
            id="password"
            v-model="password"
            type="password"
            placeholder="Enter your password"
            :class="{ 'error': errors.password }"
            @input="clearError('password')"
          />
          <span v-if="errors.password" class="error-message">{{ errors.password }}</span>
        </div>

        <div v-if="loginError" class="login-error">
          {{ loginError }}
        </div>

        <button type="submit" class="login-button" :disabled="loading">
          {{ loading ? 'Logging in...' : 'Login' }}
        </button>
      </form>
    </div>
  </div>
</template>

<script>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../store/authStore'

export default {
  name: 'LoginView',
  setup() {
    const router = useRouter()
    const authStore = useAuthStore()

    const username = ref('')
    const password = ref('')
    const errors = ref({})
    const loginError = ref('')
    const loading = ref(false)

    const validateForm = () => {
      errors.value = {}
      let isValid = true

      if (!username.value.trim()) {
        errors.value.username = 'Username is required'
        isValid = false
      }

      if (!password.value.trim()) {
        errors.value.password = 'Password is required'
        isValid = false
      }

      return isValid
    }

    const clearError = (field) => {
      if (errors.value[field]) {
        delete errors.value[field]
      }
      loginError.value = ''
    }

    const handleLogin = async () => {
      if (!validateForm()) {
        return
      }

      loading.value = true
      loginError.value = ''

      const result = await authStore.login(username.value, password.value)

      loading.value = false

      if (result.success) {
        router.push('/dashboard')
      } else {
        loginError.value = result.error
      }
    }

    return {
      username,
      password,
      errors,
      loginError,
      loading,
      handleLogin,
      clearError
    }
  }
}
</script>

<style scoped>
.login-container {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
  background: var(--bg-gradient-primary);
  padding: var(--spacing-xl);
  position: relative;
  overflow: hidden;
}

.login-container::before {
  content: '';
  position: absolute;
  top: -50%;
  right: -50%;
  width: 100%;
  height: 100%;
  background: radial-gradient(circle, rgba(255,255,255,0.1) 0%, transparent 70%);
  animation: float 20s ease-in-out infinite;
}

@keyframes float {
  0%, 100% { transform: translate(0, 0) rotate(0deg); }
  50% { transform: translate(-20px, 20px) rotate(180deg); }
}

.login-card {
  background: var(--color-white);
  border-radius: var(--radius-xl);
  box-shadow: var(--shadow-2xl);
  padding: var(--spacing-4xl);
  width: 100%;
  max-width: 420px;
  position: relative;
  z-index: 1;
  animation: slideUp 0.6s ease-out;
}

@keyframes slideUp {
  from {
    opacity: 0;
    transform: translateY(30px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.logo-section {
  text-align: center;
  margin-bottom: var(--spacing-3xl);
}

.logo {
  width: 120px;
  height: auto;
  margin-bottom: var(--spacing-lg);
  transition: transform var(--transition-base);
}

.logo:hover {
  transform: scale(1.05);
}

.logo-section h1 {
  font-size: var(--font-size-3xl);
  font-weight: 700;
  color: var(--color-gray-900);
  margin: 0;
  background: var(--bg-gradient-primary);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.login-form {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-xl);
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: var(--spacing-sm);
}

.form-group label {
  font-size: var(--font-size-base);
  font-weight: 600;
  color: var(--color-gray-700);
}

.form-group input {
  padding: var(--spacing-md) var(--spacing-lg);
  border: 1px solid var(--color-gray-300);
  border-radius: var(--radius-lg);
  font-size: var(--font-size-base);
  font-family: var(--font-family);
  transition: all var(--transition-base);
}

.form-group input:focus {
  outline: none;
  border-color: var(--color-primary);
  box-shadow: 0 0 0 3px var(--color-primary-bg);
}

.form-group input.error {
  border-color: var(--color-danger);
}

.form-group input.error:focus {
  box-shadow: 0 0 0 3px var(--color-danger-light);
}

.error-message {
  font-size: var(--font-size-sm);
  color: var(--color-danger);
  font-weight: 500;
}

.login-error {
  padding: var(--spacing-md);
  background-color: var(--color-danger-light);
  border: 1px solid var(--color-danger);
  border-radius: var(--radius-lg);
  color: #721c24;
  font-size: var(--font-size-base);
  text-align: center;
  animation: shake 0.4s ease-in-out;
}

@keyframes shake {
  0%, 100% { transform: translateX(0); }
  25% { transform: translateX(-10px); }
  75% { transform: translateX(10px); }
}

.login-button {
  padding: var(--spacing-lg);
  background: var(--bg-gradient-primary);
  color: var(--color-white);
  border: none;
  border-radius: var(--radius-lg);
  font-size: var(--font-size-lg);
  font-weight: 600;
  font-family: var(--font-family);
  cursor: pointer;
  transition: all var(--transition-base);
  box-shadow: var(--shadow-md);
}

.login-button:hover:not(:disabled) {
  transform: translateY(-2px);
  box-shadow: var(--shadow-lg);
}

.login-button:active:not(:disabled) {
  transform: translateY(0);
}

.login-button:disabled {
  background: var(--color-gray-400);
  cursor: not-allowed;
  box-shadow: none;
}

/* Responsive Design */
@media (max-width: 576px) {
  .login-card {
    padding: var(--spacing-2xl);
  }
  
  .logo {
    width: 100px;
  }
  
  .logo-section h1 {
    font-size: var(--font-size-2xl);
  }
}
</style>
