import api from './api'

export interface BudgetDetail {
  month: number
  monthlyAmount: number
  notes: string | null
}

// Alineado con BudgetResponse del backend (campos planos, ya mapeados)
export interface MasterBudget {
  masterBudgetId: number
  fiscalYear: number
  accountId: number
  departmentId: number
  costCenterId: number
  annualBudget: number
  status: string
  approvedBy: string | null
  approvedAt: string | null
  approvalComments: string | null
  details: BudgetDetail[]
  accountName: string | null
  departmentName: string | null
  costCenterName: string | null
}

export interface BudgetCreatePayload {
  fiscalYear: number
  accountId: number
  departmentId: number
  costCenterId: number
  annualBudget: number
  createdBy: string
  details: { month: number; monthlyAmount: number; notes: string | null }[]
}

export interface BudgetUpdatePayload {
  fiscalYear: number
  accountId: number
  departmentId: number
  costCenterId: number
  annualBudget: number
  modifiedBy: string
  details: { month: number; monthlyAmount: number; notes: string | null }[]
}

export interface NotificationDto {
  notificationId: number
  type: string
  message: string
  isRead: boolean
  masterBudgetId: number | null
  createdAt: string
}

export const MONTH_NAMES = [
  'Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio',
  'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre',
]

export const MONTH_SHORT = [
  'Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun',
  'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic',
]

export const STATUS_MAP: Record<string, { label: string; color: string; bgClass: string }> = {
  Draft:    { label: 'Borrador',   color: 'slate',   bgClass: 'bg-slate-500/10 text-slate-400 ring-slate-500/20' },
  Pending:  { label: 'Pendiente',  color: 'amber',   bgClass: 'bg-amber-500/10 text-amber-400 ring-amber-500/20' },
  Approved: { label: 'Autorizado', color: 'emerald', bgClass: 'bg-emerald-500/10 text-emerald-400 ring-emerald-500/20' },
  Rejected: { label: 'Rechazado',  color: 'rose',    bgClass: 'bg-rose-500/10 text-rose-400 ring-rose-500/20' },
}

export const budgetService = {
  async getByFiscalYear(year: number): Promise<MasterBudget[]> {
    const { data } = await api.get<MasterBudget[]>(`/budgets/year/${year}`)
    return data
  },

  async getById(id: number): Promise<MasterBudget> {
    const { data } = await api.get<MasterBudget>(`/budgets/${id}`)
    return data
  },

  async create(payload: BudgetCreatePayload): Promise<MasterBudget> {
    const { data } = await api.post<MasterBudget>('/budgets', payload)
    return data
  },

  async update(id: number, payload: BudgetUpdatePayload): Promise<MasterBudget> {
    const { data } = await api.put<MasterBudget>(`/budgets/${id}`, payload)
    return data
  },

  async deleteBudget(id: number): Promise<void> {
    await api.delete(`/budgets/${id}`)
  },

  async submit(id: number, actorUser: string): Promise<void> {
    await api.patch(`/budgets/${id}/submit`, { actorUser })
  },

  async approve(id: number, actorUser: string, comments?: string): Promise<void> {
    await api.patch(`/budgets/${id}/approve`, { actorUser, comments })
  },

  async reject(id: number, actorUser: string, comments?: string): Promise<void> {
    await api.patch(`/budgets/${id}/reject`, { actorUser, comments })
  },

  async importBudgets(file: File, user: string): Promise<unknown> {
    const fd = new FormData()
    fd.append('file', file)
    const { data } = await api.post(
      `/budgets/import?user=${encodeURIComponent(user)}`, fd,
      { headers: { 'Content-Type': 'multipart/form-data' } },
    )
    return data
  },

  async getNotifications(recipient: string, unreadOnly = true): Promise<NotificationDto[]> {
    const { data } = await api.get<NotificationDto[]>(
      `/notifications?recipient=${encodeURIComponent(recipient)}&unread=${unreadOnly}`)
    return data
  },

  async markNotificationRead(id: number): Promise<void> {
    await api.patch(`/notifications/${id}/read`)
  },
}
