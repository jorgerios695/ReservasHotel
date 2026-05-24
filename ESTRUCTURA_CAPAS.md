# 🏗️ PruebaTecnica - Estructura en Capas

## 📂 Estructura del Proyecto

```
PruebaTecnica/
│
├── PruebaTecnica.sln                  ← Solución Visual Studio (4 proyectos)
│
├── src/
│   ├── Core/                          ← Capa de Negocio (sin dependencias)
│   │   ├── PruebaTecnica.Core.csproj
│   │   ├── Entities/
│   │   │   ├── EntityBase.cs          ← Base con Id, CreatedAt, UpdatedAt, IsActive
│   │   │   └── Proyecto.cs            ← Entidad de dominio
│   │   ├── Exceptions/
│   │   │   └── PruebaTecnicaException.cs  ← Jerarquía de excepciones personalizadas
│   │   └── Results/
│   │       ├── Response.cs            ← Response<T> y Response (envueltos)
│   │       └── PaginatedResult.cs     ← PaginatedResult<T>, Result<T>, Result (directos)
│   │
│   ├── Application/                   ← Capa de Lógica de Aplicación
│   │   ├── PruebaTecnica.Application.csproj
│   │   ├── Common/
│   │   │   ├── Behaviors/
│   │   │   │   ├── ValidationBehavior.cs    ← Pipeline MediatR #1 (Validación)
│   │   │   │   ├── LoggingBehavior.cs       ← Pipeline MediatR #2 (Logging)
│   │   │   │   └── ExceptionHandlingBehavior.cs ← Pipeline MediatR #3 (Excepciones)
│   │   │   └── Mappings/
│   │   │       └── ProyectoMapping.cs       ← Mapster config
│   │   └── Features/
│   │       └── Proyectos/
│   │           ├── Dtos/
│   │           │   └── ProyectoDto.cs
│   │           ├── Commands/
│   │           │   └── Create/
│   │           │       ├── CreateProyectoCommand.cs
│   │           │       ├── CreateProyectoValidator.cs
│   │           │       └── CreateProyectoHandler.cs
│   │           └── Queries/
│   │               ├── GetAll/
│   │               │   ├── GetAllProyectosQuery.cs
│   │               │   └── GetAllProyectosHandler.cs
│   │               └── GetPaginated/
│   │                   ├── GetProyectosPaginadosQuery.cs
│   │                   └── GetProyectosPaginadosHandler.cs
│   │
│   ├── Infrastructure/                ← Capa Técnica
│   │   ├── PruebaTecnica.Infrastructure.csproj
│   │   ├── Persistence/
│   │   │   ├── Context/
│   │   │   │   ├── IPlanificacionDbContext.cs
│   │   │   │   └── PlanificacionDbContext.cs  ← SqlConnection a SQL Server
│   │   │   └── Repositories/
│   │   │       ├── IGenericRepository.cs
│   │   │       └── GenericRepository.cs       ← Dapper con SQL dinámico
│   │   ├── Middlewares/
│   │   │   └── ExceptionHandlingMiddleware.cs ← Middleware global
│   │   └── Extensions/
│   │       └── MediatRExtensions.cs           ← DI para MediatR + Behaviors
│   │
│   └── Presentation/                  ← Capa MVC Web
│       ├── PruebaTecnica.Presentation.csproj  ← Proyecto Web
│       ├── Program.cs                 ← Startup clásico .NET Core 3.1
│       ├── appsettings.json           ← Configuración
│       ├── Controllers/
│       │   └── ProyectosController.cs ← API endpoints
│       ├── Views/                     ← Vistas Razor (opcional)
│       ├── Models/                    ← ViewModels (opcional)
│       └── Shared/                    ← Layouts comunes (opcional)
│
├── ESTRUCTURA_CAPAS.md                ← Este archivo
├── CLAUDE.md                          ← Guía de convenciones
├── RESUMEN_PROYECTO.md                ← Documentación completa
└── MANEJO_ERRORES.md                  ← Guía de excepciones
```

---

## 🔀 Dependencias Entre Capas

```
Presentation → Application → Infrastructure
    ↓              ↓              ↓
 Controllers    Features       Repositories
    ↓              ↓              ↓
 MediatR       Behaviors      Dapper
    ↓              ↓              ↓
  Core      (valida, mapea)    Context
    ↓              ↓              ↓
 Entidades   Excepciones     Conexión BD
```

**Reglas:**
- ✅ Presentation depende de Application e Infrastructure
- ✅ Application depende de Core
- ✅ Infrastructure depende de Core
- ❌ Core NO depende de nada

---

## 📦 NuGet Packages por Capa

### **Core** (sin dependencias)
```xml
<!-- Solo System.* -->
```

### **Application**
```xml
<PackageReference Include="MediatR" Version="9.0.0" />
<PackageReference Include="Mapster" Version="7.3.0" />
<PackageReference Include="FluentValidation" Version="10.4.0" />
```

### **Infrastructure**
```xml
<PackageReference Include="Dapper" Version="2.0.123" />
<PackageReference Include="System.Data.SqlClient" Version="4.8.6" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="3.1.32" />
```

### **Presentation**
```xml
<!-- Depende de las 3 capas anteriores -->
```

---

## 🔄 Flujo de una Solicitud HTTP

```
POST /api/proyectos
│
├─ ExceptionHandlingMiddleware (global) [try/catch]
│
├─ ProyectosController.Create()
│  └─ await _mediator.Send(new CreateProyectoCommand {...})
│
├─ ValidationBehavior [1] 
│  ├─ Busca CreateProyectoValidator
│  ├─ Ejecuta validaciones FluentValidation
│  └─ Si hay errores → throw ValidationException
│
├─ LoggingBehavior [2]
│  ├─ Log: [INICIO] CreateProyectoCommand
│  └─ Inicia Stopwatch
│
├─ ExceptionHandlingBehavior [3]
│  └─ try { await next() } catch { HandleException }
│
├─ CreateProyectoHandler
│  ├─ Mapea command → Proyecto (Mapster)
│  ├─ Inserta en BD (Dapper + GenericRepository)
│  └─ Retorna Response<CreateProyectoResponse>
│
└─ HTTP 201 (Created)
   {
     "success": true,
     "statusCode": 201,
     "message": "Proyecto creado exitosamente",
     "data": { "id": 1, "nombre": "..." }
   }
```

---

## ✅ Checklist para Nueva Funcionalidad

1. **Core** → Crear entidad en `Entities/`
2. **Application** → Crear Commands/Queries en `Features/`
3. **Application** → Crear DTO en `Dtos/`
4. **Application** → Registrar Mapster en `Mappings/`
5. **Presentation** → Crear Controller + endpoints
6. **Listo** → Función completa en todas las capas

---

## 🚀 Iniciar Proyecto

```bash
# Restaurar paquetes
dotnet restore

# Construir solución
dotnet build PruebaTecnica.sln

# Ejecutar (desde src/Presentation)
cd src/Presentation
dotnet run
```

La app estará disponible en `https://localhost:5001`

---

## 📝 Notas Importantes

- **Core**: Completamente desacoplado, reutilizable en cualquier contexto
- **Application**: Contiene toda la lógica, sin detalles técnicos
- **Infrastructure**: Implementa detalles técnicos (BD, APIs, etc.)
- **Presentation**: Solo orquesta requests, delega a Application

Esto es **Clean Architecture pura**.
