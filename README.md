# Sistema de Reservas FODUN
### Prueba Técnica — Analista Desarrollador .NET

Sistema web de gestión de reservas para las sedes recreativas y apartamentos del Fondo de Docentes de la Universidad Nacional (FODUN), desarrollado con ASP.NET Core 3.1 MVC bajo arquitectura limpia.

---

## Tabla de contenido

1. [Tecnologías](#tecnologías)
2. [Arquitectura](#arquitectura)
3. [Estructura del proyecto](#estructura-del-proyecto)
4. [Requisitos previos](#requisitos-previos)
5. [Configuración y ejecución](#configuración-y-ejecución)
6. [Base de datos](#base-de-datos)
7. [Datos semilla](#datos-semilla)
8. [Módulos del sistema](#módulos-del-sistema)
9. [Patrones y convenciones](#patrones-y-convenciones)
10. [Flujo principal de reserva](#flujo-principal-de-reserva)

---

## Tecnologías

| Componente | Tecnología |
|---|---|
| Framework | ASP.NET Core 3.1 MVC |
| Lenguaje | C# 9 (LangVersion latest) |
| ORM principal | Entity Framework Core 3.1 |
| ORM procedimientos almacenados | Dapper |
| Base de datos | SQL Server |
| Autenticación | ASP.NET Core Identity |
| Mensajería interna | MediatR (CQRS) |
| Validación | FluentValidation |
| Email | MailKit (SMTP / Gmail) |
| UI | Bootstrap 5.3 · Font Awesome 6.5 · SweetAlert2 |

---

## Arquitectura

El proyecto implementa **Clean Architecture** estricta en 4 capas sin dependencias hacia afuera:

```
┌─────────────────────────────────────────┐
│           Presentation (MVC)            │  Controllers · Views · Layout
├─────────────────────────────────────────┤
│              Application                │  Commands · Queries · Handlers · DTOs · Validators
├─────────────────────────────────────────┤
│             Infrastructure              │  EF Core · Dapper · Identity · Email · Audit
├─────────────────────────────────────────┤
│                  Core                   │  Entities · Enums · Exceptions · Results
└─────────────────────────────────────────┘
```

### Patrón CQRS con MediatR

Todas las operaciones de negocio pasan por MediatR:

**Commands:**
- `CreateReservaCommand` · `CancelReservaCommand` · `ConfirmarReservaCommand`
- `LoginCommand` · `RegisterCommand` · `ForgotPasswordCommand` · `ResetPasswordCommand`

**Queries:**
- `GetHabitacionesDisponiblesQuery` · `GetTarifasQuery` · `CalcularTarifaQuery`
- `GetAllSedesQuery` · `GetSedeByIdQuery`
- `GetReservasByUsuarioQuery` · `GetReservaByIdQuery`

### Wrappers de resultado

| Clase | Uso |
|---|---|
| `Response<T>` | Todas las operaciones con datos — Success, StatusCode, Message, Data, Errors |
| `PaginatedResult<T>` | Listados paginados — Items, TotalCount, PageNumber, PageSize, TotalPages, HasPreviousPage, HasNextPage |
| `Response` | Operaciones sin retorno de dato (Cancel, Confirm) |

### Excepciones personalizadas

Jerarquía bajo `PruebaTecnicaException`:

| Excepción | Uso |
|---|---|
| `AppValidationException` | Reglas de negocio incumplidas |
| `NotFoundException` | Entidad no encontrada |
| `UnauthorizedException` | Credenciales inválidas |
| `ForbiddenException` | Sin permiso para la operación |
| `ConflictException` | Estado inconsistente (ya cancelado, ya confirmado) |
| `DatabaseException` | Fallo de persistencia en EF |

El `ExceptionHandlingMiddleware` intercepta estas excepciones: responde JSON para peticiones AJAX/API y re-lanza preservando el stack trace para vistas MVC (el `DeveloperExceptionPage` lo captura en desarrollo).

---

## Estructura del proyecto

```
PruebaTecnica.sln
└── src/
    ├── Core/
    │   ├── Entities/         AppUser, AppRole, Sede, Alojamiento, Habitacion,
    │   │                     Temporada, Tarifa, Reserva, DetalleReserva,
    │   │                     LogAcceso, LogReserva
    │   ├── Enums/            TipoSede, TipoAlojamiento, TipoTemporada, EstadoReserva
    │   ├── Exceptions/       PruebaTecnicaException y derivadas
    │   └── Results/          Response<T>, PaginatedResult<T>
    │
    ├── Application/
    │   ├── Common/
    │   │   ├── Interfaces/   IGenericRepository<T>, IReservasDbContext
    │   │   └── Services/     IAuthService, IReservaQueryService,
    │   │                     IEmailService, IAuditService
    │   └── Features/
    │       ├── Auth/         Login, Register, ForgotPassword, ResetPassword
    │       ├── Disponibilidad/ GetHabitacionesDisponibles, GetTarifas, CalcularTarifa
    │       ├── Reservas/     Create, Cancel, Confirm, GetById, GetByUsuario
    │       └── Sedes/        GetAll, GetById
    │
    ├── Infrastructure/
    │   ├── Persistence/
    │   │   ├── Context/      ReservasDbContext (extiende IdentityDbContext)
    │   │   ├── Configurations/ Configuraciones Fluent API por entidad
    │   │   ├── Repositories/ GenericRepository<T>
    │   │   └── Seeders/      DataSeeder (sedes, alojamientos, temporadas, tarifas, roles)
    │   ├── Services/         AuthService, ReservaQueryService, EmailService, AuditService
    │   └── Middlewares/      ExceptionHandlingMiddleware
    │
    └── Presentation/
        ├── Controllers/      Auth, Home, Sedes, Disponibilidad, Reservas,
        │                     Admin, AdminSedes, AdminAlojamientos, AdminTemporadas,
        │                     AdminTarifas, AdminUsuarios, AdminRoles,
        │                     AdminReservas, AdminAuditorias
        └── Views/            Una carpeta por controlador + Shared/_Layout.cshtml
```

---

## Requisitos previos

- [.NET Core 3.1 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/3.1)
- SQL Server 2019 o superior (o SQL Server Express)
- Cuenta de Gmail con **contraseña de aplicación** habilitada (para notificaciones por email)
- Visual Studio 2019/2022 o VS Code

---

## Configuración y ejecución

### 1. Clonar el repositorio

```bash
git clone <url-repositorio>
cd "Prueba Tecnica"
```

### 2. Crear la base de datos

Ejecutar en SQL Server el script incluido en el anexo `RESERVAS_AnexoPruebaTecnica_mayo2026.pdf` que crea:
- Los esquemas `SEG`, `PAR`, `OPE`, `AUD`
- Todas las tablas de Identity y del dominio
- Los 4 stored procedures requeridos

### 3. Configurar credenciales

Crear el archivo `src/Presentation/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<SERVIDOR>;Database=PruebaHotelera;User Id=<USUARIO>;Password=<CONTRASEÑA>;TrustServerCertificate=True"
  },
  "Smtp": {
    "Host": "smtp.gmail.com",
    "Port": "587",
    "User": "<correo@gmail.com>",
    "Password": "<contraseña-de-aplicacion>",
    "From": "<correo@gmail.com>",
    "SenderName": "Sistema de Reservas FODUN"
  }
}
```

> **Seguridad:** `appsettings.Development.json` está en `.gitignore`. El archivo `appsettings.json` contiene solo valores de ejemplo y es seguro incluirlo en el repositorio.

### 4. Ejecutar

```bash
cd src/Presentation
dotnet run
```

O desde Visual Studio: proyecto de inicio `PruebaTecnica.Presentation` → F5.

Al iniciar, el `DataSeeder` se ejecuta automáticamente y carga todos los datos de referencia si la base de datos está vacía. Las fechas de temporada se actualizan al año en curso en cada inicio.

### 5. Primer acceso

Registrar el primer usuario en `/Auth/Register`. Para asignarle rol de **Administrador**, actualizar directamente la tabla `SEG.UsuarioRoles` o usar otro admin existente desde **Gestión de Usuarios**.

---

## Base de datos

### Esquemas

| Esquema | Tablas |
|---|---|
| `SEG` | Usuarios, UsuarioRoles, UsuarioClaims, UsuarioLogins, UsuarioTokens, LogsAcceso |
| `PAR` | Roles, RoleClaims, Sedes, Alojamientos, Habitaciones, Temporadas, Tarifas |
| `OPE` | Reservas, DetalleReservas |
| `AUD` | LogsReserva |

### Stored Procedures

| Procedimiento | Descripción |
|---|---|
| `sp_HabitacionesDisponibles` | Habitaciones sin reserva activa en el rango de fechas |
| `sp_HabitacionesDisponiblesPorPersonas` | Igual que el anterior filtrando por capacidad mínima |
| `sp_VerTarifas` | Tarifas activas con filtros opcionales de sede, temporada y personas |
| `sp_CalcularTarifa` | Calcula el total de una reserva según temporada vigente y número de personas |

---

## Datos semilla

El `DataSeeder` crea automáticamente al primer inicio:

### Sedes (8 en total)

| Sede | Ciudad | Tipo |
|---|---|---|
| Villeta | Villeta | Sede Recreativa |
| El Placer | Fusagasugá | Sede Recreativa |
| Gonzalo Morante | Chinchiná | Sede Recreativa |
| Tablones | Palmira | Sede Recreativa |
| Manguruma | Santa fe de Antioquia | Sede Recreativa |
| Federman | Bogotá | Sede Recreativa |
| Suramericana | Medellín | Apartamento |
| El Rodadero | Santa Marta | Apartamento |

### Temporadas

| Temporada | Tipo | Período |
|---|---|---|
| Baja Temporada | Baja | 1 Ene – 31 Dic |
| Alta Temporada | Alta | 15 Jun – 15 Ago |
| Tarifa Especial Lun-Jue | Especial | 1 Ene – 31 Dic |

### Roles

| Rol | Descripción |
|---|---|
| `Administrador` | Acceso completo al panel de administración |
| `Cliente` | Acceso al portal de reservas |

---

## Módulos del sistema

### Portal — Usuario autenticado

| Módulo | Funcionalidad |
|---|---|
| **Sedes** | Listado de sedes con tipo, ciudad y capacidad · Vista de detalle |
| **Disponibilidad** | Búsqueda por rango de fechas y número de personas · Resultados en tiempo real |
| **Tarifas** | Consulta paginada (10/20/30) con filtro por sede y número de personas |
| **Calcular tarifa** | Total exacto para un alojamiento, fechas y personas determinadas |
| **Mis Reservas** | Listado paginado · Ver detalle · Cancelar |
| **Crear reserva** | Formulario con cálculo automático de total vía stored procedure |

### Administración — Rol Administrador

| Módulo | Funcionalidad |
|---|---|
| **Panel Admin** | Dashboard de acceso rápido |
| **Sedes** | CRUD completo + activar/desactivar |
| **Alojamientos** | CRUD + paginación (10/20/30) + filtro por sede |
| **Temporadas** | CRUD completo |
| **Tarifas** | CRUD + paginación (10/20/30) + filtro por sede |
| **Usuarios** | Listado · Activar/desactivar · Cambiar rol (Admin ↔ Cliente) |
| **Roles** | Visualización de roles del sistema con conteo de usuarios asignados |
| **Gestión de Reservas** | Todas las reservas paginadas + filtros por estado y sede · **Confirmar** reservas Pendientes |
| **Auditorías** | Log de accesos (exitosos/fallidos) · Log de cambios de reservas — ambos paginados con filtros |

### Notificaciones por email

| Evento | Destinatario | Contenido |
|---|---|---|
| Recuperación de contraseña | Usuario | Enlace de reset (expira en 1 hora) |
| Reserva creada | Usuario | Sede, alojamiento, fechas, total y estado Pendiente |
| Reserva cancelada | Usuario | Detalle completo de la reserva cancelada |

> Los fallos de email en reservas son **no-bloqueantes**: la reserva se guarda aunque el email no se envíe. El error se registra en la consola del servidor.

### Auditoría automática

| Log | Se registra cuando... |
|---|---|
| `LogAcceso` | Cada intento de login — guarda email, resultado, IP, user-agent y motivo de fallo |
| `LogReserva` | Cada cambio de estado — guarda usuario, acción (Creada/Confirmada/Cancelada), estado anterior/nuevo y total |

---

## Patrones y convenciones

### Repositorio genérico

```csharp
IGenericRepository<T> {
    GetByIdAsync, GetAllAsync, FirstOrDefaultAsync,
    GetPagedAsync,       // paginación con filtro y ordenamiento
    AddAsync, Update, BulkDeleteAsync, SaveChangesAsync
}
```

Implementado sobre EF Core. Los errores de `DbUpdateException` se envuelven en `DatabaseException`.

### Pipeline de validación

Cada Command pasa por un `ValidationBehavior<TRequest, TResponse>` de MediatR que ejecuta los validadores de FluentValidation antes de llegar al Handler. Si hay errores, lanza `AppValidationException`.

### Flujo completo de un comando

```
Controller (POST)
  → Command { datos + UsuarioId + UsuarioEmail }
    → FluentValidation pipeline
      → Handler
          → Validaciones de negocio  →  AppValidationException si falla
          → Repositorio / DbContext  →  DatabaseException si falla persistencia
          → AuditService             →  registra en la misma transacción
          → EmailService             →  notifica (fallo no bloquea)
              → Response<T>.Ok(dto)
```

### Estados de una reserva

```
Reserva creada → [Pendiente]
                    │
                    ├─── Admin confirma ──→ [Confirmada]
                    │
                    └─── Usuario cancela ─→ [Cancelada]
```

### Paginación

Todos los listados con volumen de datos usan `PaginatedResult<T>`. Los filtros activos se preservan en cada enlace de página mediante parámetros en la URL (`asp-route-*`).

---

## Flujo principal de reserva

```
1. Buscar disponibilidad
   GET /Disponibilidad/Index  →  ingresar fechas y número de personas

2. Ver alojamientos disponibles
   GET /Disponibilidad/Buscar  →  ejecuta sp_HabitacionesDisponibles

3. Consultar tarifa estimada
   GET /Disponibilidad/Calcular  →  ejecuta sp_CalcularTarifa

4. Crear la reserva
   POST /Reservas/Create
     →  guarda Reserva en estado Pendiente
     →  registra en LogReserva ("Creada")
     →  envía email de confirmación al usuario

5. Administrador revisa y confirma
   GET  /AdminReservas/Index    →  listado de reservas pendientes
   POST /AdminReservas/Confirmar
     →  cambia estado a Confirmada
     →  registra en LogReserva ("Confirmada")

6. Usuario puede cancelar en cualquier momento
   POST /Reservas/Cancel
     →  cambia estado a Cancelada
     →  registra en LogReserva ("Cancelada")
     →  envía email de cancelación al usuario
```

---

## Autor

**Jorge Rios**
Prueba Técnica — Analista Desarrollador .NET
Mayo 2026
