import { createRouter, createWebHistory } from 'vue-router'
import type { RouteRecordRaw } from 'vue-router'
import { useAuthStore } from '../stores/authStore'

const routes: RouteRecordRaw[] = [
  {
    path: '/login',
    name: 'Login',
    component: () => import('../views/LoginView.vue'),
    meta: { title: 'Iniciar Sesión', public: true },
  },
  {
    path: '/',
    name: 'Dashboard',
    component: () => import('../views/DashboardView.vue'),
    meta: { title: 'Panel de Control', icon: 'home' },
  },
  {
    path: '/departments',
    name: 'Departments',
    component: () => import('../views/DepartmentsView.vue'),
    meta: { title: 'Departamentos', icon: 'building', requiresAdmin: true },
  },
  {
    path: '/accounts',
    name: 'Accounts',
    component: () => import('../views/AccountsView.vue'),
    meta: { title: 'Cuentas Contables', icon: 'calculator', requiresAdmin: true },
  },
  {
    path: '/cost-centers',
    name: 'CostCenters',
    component: () => import('../views/CostCentersView.vue'),
    meta: { title: 'Centros de Costo', icon: 'target', requiresAdmin: true },
  },
  {
    path: '/budgets',
    name: 'Budgets',
    component: () => import('../views/BudgetsView.vue'),
    meta: { title: 'Presupuestos', icon: 'chart' },
  },
  {
    path: '/budget-edit',
    name: 'BudgetEdit',
    component: () => import('../views/BudgetEditView.vue'),
    meta: { title: 'Editar Presupuestos', icon: 'pencil' },
  },
  {
    path: '/grupo-proveedores',
    name: 'GrupoProveedores',
    component: () => import('../views/GrupoProveedoresView.vue'),
    meta: { title: 'Grupos de Proveedores', icon: 'truck', requiresAdmin: true },
  },
  {
    path: '/excel-import',
    name: 'ExcelImport',
    component: () => import('../views/ExcelImportView.vue'),
    meta: { title: 'Importar Excel', icon: 'upload', requiresAdmin: true },
  },
  {
    path: '/users',
    name: 'Users',
    component: () => import('../views/UsersView.vue'),
    meta: { title: 'Usuarios', icon: 'users', requiresAdmin: true },
  },
  // RUTA /monthly-expenses ELIMINADA: gestionaba gastos reales/facturación,
  // fuera del alcance del anteproyecto (ejecución presupuestal).
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

router.beforeEach((to, _from, next) => {
  document.title = `${to.meta.title || 'PresupuestoMaestro'} — PresupuestoMaestro`

  const auth = useAuthStore()

  if (!auth.isAuthenticated) {
    auth.restoreSession()
  }

  if (to.meta.public) {
    if (auth.isAuthenticated) {
      return next({ name: 'Dashboard' })
    }
    return next()
  }

  if (!auth.isAuthenticated) {
    return next({ name: 'Login' })
  }

  if (to.meta.requiresAdmin && !auth.isAdmin) {
    return next({ name: 'Dashboard' })
  }

  next()
})

export default router
