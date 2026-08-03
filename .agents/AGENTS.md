# PresupuestoMaestro — Contexto del Proyecto

## Descripción General
Sistema de **Control y Planeación Financiera Multidimensional** (Presupuesto Maestro).
Permite crear, gestionar y aprobar presupuestos anuales desglosados por cuenta contable, departamento y centro de costo, con distribución mensual y flujo de aprobación jerárquico.

## Arquitectura

### Backend — .NET 8 (Clean Architecture)
```
src/
├── PresupuestoMaestro.API          → Controllers REST, Program.cs, JWT Auth, Swagger
├── PresupuestoMaestro.Application  → Casos de uso (Auth, Budgets, Users, Notifications)
├── PresupuestoMaestro.Domain       → Entidades, Enums, Common (AuditableEntity)
└── PresupuestoMaestro.Infrastructure → EF Core, Persistence, Repositories, Excel, Migrations
```

- **Base de datos**: PostgreSQL (host: campeche.tangentemexico.com, DB: control_presupuestal, schema: admindb)
- **ORM**: Entity Framework Core con migraciones
- **Autenticación**: JWT Bearer (clave en appsettings.json, expiración 8h)
- **Password hashing**: BCrypt
- **Seed**: Se crea usuario admin por defecto (admin / Admin1234!)
- **CORS**: Permite localhost:5173, 5174, 3000
- **Puerto API**: http://localhost:5269

### Frontend — Vue 3 + TypeScript + Vite
```
frontend/src/
├── App.vue              → Punto de entrada, layout condicional (login vs app)
├── main.ts              → Monta app con Pinia + Router
├── style.css            → Estilos globales
├── router/index.ts      → Rutas con guards de autenticación y roles
├── stores/authStore.ts  → Estado de autenticación (Pinia)
├── services/            → Capa de comunicación con API (axios)
│   ├── api.ts           → Instancia axios con baseURL /api y proxy a 5269
│   ├── accountService.ts
│   ├── budgetService.ts
│   ├── costCenterService.ts
│   ├── departmentService.ts
│   ├── grupoProveedorService.ts
│   └── userService.ts
├── views/               → Páginas principales
│   ├── LoginView.vue
│   ├── DashboardView.vue
│   ├── AccountsView.vue
│   ├── BudgetsView.vue
│   ├── CostCentersView.vue
│   ├── DepartmentsView.vue
│   ├── ExcelImportView.vue
│   ├── GrupoProveedoresView.vue
│   └── UsersView.vue
├── components/          → Componentes reutilizables
│   ├── SidebarNav.vue
│   ├── BudgetGrid.vue
│   ├── ApprovalWorkflow.vue
│   ├── ModalDialog.vue
│   └── StatCard.vue
└── layouts/
    └── AppLayout.vue    → Layout principal con sidebar
```

- **CSS**: Tailwind CSS v4 (plugin @tailwindcss/vite)
- **Estado**: Pinia
- **HTTP Client**: Axios con proxy de Vite (/api → localhost:5269)
- **Iconos**: @heroicons/vue
- **Excel**: xlsx (SheetJS) para importación
- **Puerto frontend**: http://localhost:5173

## Entidades del Dominio

| Entidad | Tabla (schema admindb) | Descripción |
|---------|----------------------|-------------|
| MasterBudget | Presupuesto_Maestro | Presupuesto anual por cuenta+depto+CC |
| BudgetDetail | (detalles mensuales) | 12 registros mensuales por presupuesto |
| Account | (cuentas contables) | Catálogo de cuentas con código y nombre |
| Department | (departamentos) | Catálogo de departamentos |
| CostCenter | (centros de costo) | Catálogo de centros de costo |
| GrupoProveedor | (grupos proveedores) | Agrupación de proveedores |
| AppUser | (usuarios) | Usuarios del sistema |
| Notification | (notificaciones) | Notificaciones del flujo de aprobación |
| BudgetStatusHistory | (historial estados) | Bitácora de cambios de estado |

## Roles del Sistema
- **Admin** (1): Acceso total, gestiona catálogos y usuarios
- **Autorizador** (2): Aprueba/rechaza presupuestos
- **Capturador** (3): Crea y edita borradores de presupuesto

## Flujo de Aprobación
```
Draft → Pending → Approved / Rejected
(Borrador → Pendiente → Autorizado / Rechazado)
```

## Rutas del Frontend
| Ruta | Vista | Requiere Admin |
|------|-------|----------------|
| /login | LoginView | No (pública) |
| / | DashboardView | No |
| /departments | DepartmentsView | Sí |
| /accounts | AccountsView | Sí |
| /cost-centers | CostCentersView | Sí |
| /budgets | BudgetsView | No |
| /grupo-proveedores | GrupoProveedoresView | Sí |
| /excel-import | ExcelImportView | Sí |
| /users | UsersView | Sí |

## Convenciones de Código
- Los controllers siguen patrón CRUD estándar con atributos [Route("api/[controller]")]
- Las entidades usan Data Annotations con nombres de columna en español
- El frontend usa Composition API con `<script setup lang="ts">`
- Servicios del frontend siguen patrón: crear función por operación CRUD
- JSON serialization: ReferenceHandler.IgnoreCycles habilitado
- La ruta /monthly-expenses fue eliminada (fuera del alcance del anteproyecto)

## Cómo ejecutar
1. **Backend**: `dotnet run` en `src/PresupuestoMaestro.API/` (puerto 5269)
2. **Frontend**: `npm run dev` en `frontend/` (puerto 5173, proxy a API)
3. **Nota**: git no está en el PATH del sistema

## Notas Importantes
- El proyecto NO tiene git accesible desde PowerShell (no está en el PATH)
- La solución tiene 4 proyectos .NET: API, Application, Domain, Infrastructure
- El archivo de solución es `PresupuestoMaestro.sln`
- Existe un archivo `repomix-output.xml` en la raíz (exportación del repo)
