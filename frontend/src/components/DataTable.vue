<template>
  <div class="data-table-container">
    <table class="data-table">
      <thead>
        <tr>
          <th 
            v-for="column in columns" 
            :key="column.key"
            @click="column.sortable !== false ? handleSort(column.key) : null"
            :class="{ 'sortable': column.sortable !== false }"
          >
            {{ column.label }}
            <span v-if="column.sortable !== false && sortKey === column.key" class="sort-indicator">
              {{ sortOrder === 'asc' ? '▲' : '▼' }}
            </span>
          </th>
          <th v-if="actions && actions.length > 0" class="actions-column">Action</th>
        </tr>
      </thead>
      <tbody>
        <tr v-if="sortedData.length === 0">
          <td :colspan="columns.length + (actions ? 1 : 0)" class="no-data">
            No data available
          </td>
        </tr>
        <tr v-for="(row, index) in paginatedData" :key="index">
          <td v-for="column in columns" :key="column.key">
            <slot :name="`cell-${column.key}`" :row="row" :value="row[column.key]">
              {{ formatCell(row[column.key], column) }}
            </slot>
          </td>
          <td v-if="actions && actions.length > 0" class="actions-cell">
            <button
              v-for="action in actions"
              :key="action.name"
              @click="handleAction(action.name, row)"
              :class="['action-button', action.class]"
              :title="action.label"
            >
              {{ action.icon }}
            </button>
          </td>
        </tr>
      </tbody>
    </table>

    <!-- Pagination -->
    <div v-if="pagination && totalPages > 1" class="pagination">
      <button 
        @click="goToPage(currentPage - 1)" 
        :disabled="currentPage === 1"
        class="pagination-button"
      >
        Previous
      </button>
      
      <div class="pagination-info">
        Page {{ currentPage }} of {{ totalPages }}
      </div>

      <button 
        @click="goToPage(currentPage + 1)" 
        :disabled="currentPage === totalPages"
        class="pagination-button"
      >
        Next
      </button>
    </div>
  </div>
</template>

<script>
import { ref, computed } from 'vue'

export default {
  name: 'DataTable',
  props: {
    columns: {
      type: Array,
      required: true
    },
    data: {
      type: Array,
      required: true
    },
    actions: {
      type: Array,
      default: () => []
    },
    pagination: {
      type: Boolean,
      default: true
    },
    pageSize: {
      type: Number,
      default: 10
    }
  },
  emits: ['action'],
  setup(props, { emit }) {
    const sortKey = ref('')
    const sortOrder = ref('asc')
    const currentPage = ref(1)

    const sortedData = computed(() => {
      if (!sortKey.value) return props.data

      return [...props.data].sort((a, b) => {
        const aVal = a[sortKey.value]
        const bVal = b[sortKey.value]

        if (aVal === bVal) return 0

        const comparison = aVal > bVal ? 1 : -1
        return sortOrder.value === 'asc' ? comparison : -comparison
      })
    })

    const totalPages = computed(() => {
      if (!props.pagination) return 1
      return Math.ceil(sortedData.value.length / props.pageSize)
    })

    const paginatedData = computed(() => {
      if (!props.pagination) return sortedData.value

      const start = (currentPage.value - 1) * props.pageSize
      const end = start + props.pageSize
      return sortedData.value.slice(start, end)
    })

    const handleSort = (key) => {
      if (sortKey.value === key) {
        sortOrder.value = sortOrder.value === 'asc' ? 'desc' : 'asc'
      } else {
        sortKey.value = key
        sortOrder.value = 'asc'
      }
    }

    const handleAction = (actionName, row) => {
      emit('action', { action: actionName, row })
    }

    const goToPage = (page) => {
      if (page >= 1 && page <= totalPages.value) {
        currentPage.value = page
      }
    }

    const formatCell = (value, column) => {
      if (column.format) {
        return column.format(value)
      }
      return value ?? '-'
    }

    return {
      sortKey,
      sortOrder,
      currentPage,
      sortedData,
      paginatedData,
      totalPages,
      handleSort,
      handleAction,
      goToPage,
      formatCell
    }
  }
}
</script>

<style scoped>
.data-table-container {
  background: var(--color-white);
  border-radius: var(--radius-xl);
  overflow: hidden;
  box-shadow: var(--shadow-md);
  transition: box-shadow var(--transition-base);
}

.data-table-container:hover {
  box-shadow: var(--shadow-lg);
}

.data-table {
  width: 100%;
  border-collapse: collapse;
}

.data-table thead {
  background: linear-gradient(180deg, var(--color-gray-50) 0%, var(--color-gray-100) 100%);
}

.data-table th {
  padding: var(--spacing-lg);
  text-align: left;
  font-size: var(--font-size-sm);
  font-weight: 600;
  color: var(--color-gray-700);
  border-bottom: 2px solid var(--color-gray-200);
  user-select: none;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  white-space: nowrap;
}

.data-table th.sortable {
  cursor: pointer;
  transition: all var(--transition-base);
  position: relative;
}

.data-table th.sortable:hover {
  background-color: var(--color-gray-200);
  color: var(--color-primary);
}

.data-table th.sortable::after {
  content: '';
  position: absolute;
  bottom: 0;
  left: 0;
  right: 0;
  height: 2px;
  background: var(--color-primary);
  transform: scaleX(0);
  transition: transform var(--transition-base);
}

.data-table th.sortable:hover::after {
  transform: scaleX(1);
}

.sort-indicator {
  margin-left: var(--spacing-sm);
  font-size: var(--font-size-xs);
  color: var(--color-primary);
  font-weight: bold;
}

.data-table td {
  padding: var(--spacing-lg);
  font-size: var(--font-size-base);
  color: var(--color-gray-900);
  border-bottom: 1px solid var(--color-gray-100);
  transition: background-color var(--transition-base);
}

.data-table tbody tr {
  transition: all var(--transition-base);
}

.data-table tbody tr:hover {
  background-color: var(--color-gray-50);
  transform: scale(1.001);
}

.data-table tbody tr:last-child td {
  border-bottom: none;
}

.no-data {
  text-align: center;
  color: var(--color-gray-600);
  padding: var(--spacing-4xl) !important;
  font-size: var(--font-size-base);
  font-style: italic;
}

.actions-column {
  width: 120px;
  text-align: center;
}

.actions-cell {
  display: flex;
  gap: var(--spacing-sm);
  justify-content: center;
  align-items: center;
}

.action-button {
  width: 32px;
  height: 32px;
  border: none;
  background: none;
  cursor: pointer;
  border-radius: var(--radius-md);
  font-size: var(--font-size-lg);
  transition: all var(--transition-base);
  display: flex;
  align-items: center;
  justify-content: center;
  position: relative;
}

.action-button:hover {
  background-color: var(--color-gray-100);
  transform: translateY(-2px) scale(1.1);
}

.action-button:active {
  transform: translateY(0) scale(1);
}

.action-button.view:hover {
  background-color: var(--color-primary-bg);
  color: var(--color-primary);
}

.action-button.delete:hover {
  background-color: rgba(220, 53, 69, 0.1);
  color: var(--color-danger);
}

.pagination {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: var(--spacing-lg);
  padding: var(--spacing-xl);
  border-top: 1px solid var(--color-gray-200);
  background: var(--color-gray-50);
}

.pagination-button {
  padding: var(--spacing-sm) var(--spacing-lg);
  border: 1px solid var(--color-gray-300);
  background: var(--color-white);
  border-radius: var(--radius-md);
  font-size: var(--font-size-base);
  font-weight: 500;
  font-family: var(--font-family);
  cursor: pointer;
  transition: all var(--transition-base);
  min-width: 80px;
}

.pagination-button:hover:not(:disabled) {
  background-color: var(--color-primary);
  color: var(--color-white);
  border-color: var(--color-primary);
  transform: translateY(-2px);
  box-shadow: var(--shadow-md);
}

.pagination-button:active:not(:disabled) {
  transform: translateY(0);
}

.pagination-button:disabled {
  opacity: 0.4;
  cursor: not-allowed;
  background-color: var(--color-gray-100);
}

.pagination-info {
  font-size: var(--font-size-base);
  color: var(--color-gray-700);
  font-weight: 500;
  padding: var(--spacing-sm) var(--spacing-lg);
  background: var(--color-white);
  border-radius: var(--radius-md);
  border: 1px solid var(--color-gray-200);
}

/* Responsive Design */
@media (max-width: 768px) {
  .data-table th,
  .data-table td {
    padding: var(--spacing-md);
    font-size: var(--font-size-sm);
  }
  
  .action-button {
    width: 28px;
    height: 28px;
    font-size: var(--font-size-base);
  }
  
  .pagination {
    padding: var(--spacing-lg);
    gap: var(--spacing-md);
  }
  
  .pagination-button {
    padding: var(--spacing-sm) var(--spacing-md);
    font-size: var(--font-size-sm);
    min-width: 60px;
  }
}

@media (max-width: 576px) {
  .data-table-container {
    overflow-x: auto;
  }
  
  .data-table {
    min-width: 600px;
  }
}
</style>
