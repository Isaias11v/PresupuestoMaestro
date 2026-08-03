import api from './api'

export interface CostCenter {
  costCenterId: number
  costCenterCode: string
  costCenterName: string
  departmentId: number
  isActive: boolean
  createdBy: string
  createdAt: string
}

export type CostCenterPayload = Omit<CostCenter, 'costCenterId' | 'createdAt'>

export const costCenterService = {
  async getAll(): Promise<CostCenter[]> {
    const { data } = await api.get<CostCenter[]>('/costcenters')
    return data
  },

  async getById(id: number): Promise<CostCenter> {
    const { data } = await api.get<CostCenter>(`/costcenters/${id}`)
    return data
  },

  async create(payload: CostCenterPayload): Promise<CostCenter> {
    const { data } = await api.post<CostCenter>('/costcenters', payload)
    return data
  },

  async update(id: number, payload: CostCenterPayload): Promise<void> {
    await api.put(`/costcenters/${id}`, payload)
  },

  async remove(id: number): Promise<void> {
    await api.delete(`/costcenters/${id}`)
  },
}
