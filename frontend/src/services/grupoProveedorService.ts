import api from './api'

export interface GrupoProveedor {
  clave: string
  nombre: string
  empresaRfc: string
  grupoPortal: string | null
}

export type GrupoProveedorPayload = GrupoProveedor

export const grupoProveedorService = {
  async getAll(): Promise<GrupoProveedor[]> {
    const { data } = await api.get<GrupoProveedor[]>('/grupo-proveedores')
    return data
  },

  async getByClave(clave: string): Promise<GrupoProveedor> {
    const { data } = await api.get<GrupoProveedor>(`/grupo-proveedores/${clave}`)
    return data
  },

  async create(payload: GrupoProveedorPayload): Promise<GrupoProveedor> {
    const { data } = await api.post<GrupoProveedor>('/grupo-proveedores', payload)
    return data
  },

  async update(clave: string, payload: GrupoProveedorPayload): Promise<void> {
    await api.put(`/grupo-proveedores/${clave}`, payload)
  },

  async remove(clave: string): Promise<void> {
    await api.delete(`/grupo-proveedores/${clave}`)
  },
}
