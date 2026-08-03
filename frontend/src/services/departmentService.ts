import api from './api'

export interface Department {
  departmentId: number
  departmentCode: string
  departmentName: string
  manager: string | null
  isActive: boolean
  createdBy: string
  createdAt: string
  lastModifiedBy: string | null
  lastModifiedAt: string | null
}

export type DepartmentPayload = Omit<Department, 'departmentId' | 'createdAt' | 'lastModifiedAt'>

export const departmentService = {
  async getAll(): Promise<Department[]> {
    const { data } = await api.get<Department[]>('/departments')
    return data
  },

  async getById(id: number): Promise<Department> {
    const { data } = await api.get<Department>(`/departments/${id}`)
    return data
  },

  async create(payload: DepartmentPayload): Promise<Department> {
    const { data } = await api.post<Department>('/departments', payload)
    return data
  },

  async update(id: number, payload: DepartmentPayload): Promise<void> {
    await api.put(`/departments/${id}`, payload)
  },

  async remove(id: number): Promise<void> {
    await api.delete(`/departments/${id}`)
  },
}
