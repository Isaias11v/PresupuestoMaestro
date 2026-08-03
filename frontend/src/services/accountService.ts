import api from './api'

export interface Account {
  accountId: number
  accountCode: string
  accountName: string
  description: string | null
  nature: string
  level: number
  parentAccountId: number | null
  isActive: boolean
  createdBy: string
  createdAt: string
}

export type AccountPayload = Omit<Account, 'accountId' | 'createdAt'>

export const accountService = {
  async getAll(): Promise<Account[]> {
    const { data } = await api.get<Account[]>('/accounts')
    return data
  },

  async getById(id: number): Promise<Account> {
    const { data } = await api.get<Account>(`/accounts/${id}`)
    return data
  },

  async create(payload: AccountPayload): Promise<Account> {
    const { data } = await api.post<Account>('/accounts', payload)
    return data
  },

  async update(id: number, payload: AccountPayload): Promise<void> {
    await api.put(`/accounts/${id}`, payload)
  },

  async remove(id: number): Promise<void> {
    await api.delete(`/accounts/${id}`)
  },
}
