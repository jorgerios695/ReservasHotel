# 🚨 Sistema de Manejo de Errores

Sistema robusto de **excepciones personalizadas**, **behaviors** y **middlewares** para manejar errores de forma consistente.

## 📋 Componentes

### 1. Excepciones Personalizadas (`Core/Exceptions/`)

```csharp
// Excepción base
throw new PlanificacionException("Mensaje", "ERROR_CODE", 500);

// Validación
throw new ValidationException("Fallo validación", new Dictionary<string, string[]>
{
    { "email", new[] { "Email no válido" } }
});

// No encontrado
throw new NotFoundException("Proyecto", 123);  // "Proyecto con ID 123 no encontrado"

// No autorizado
throw new UnauthorizedException("No tienes permiso");

// Acceso denegado
throw new ForbiddenException("No puedes hacer esto");

// Conflicto (duplicado, etc.)
throw new ConflictException("Email ya existe");

// Operación inválida
throw new InvalidOperationException("No se puede eliminar");

// Error de BD
throw new DatabaseException("Error al guardar", innerException);
```

### 2. Patrón Response<T> (`Core/Results/`)

Respuesta estándar para todas las operaciones:

```csharp
// ✅ Éxito
return Response<ProyectoDto>.Ok(
    proyecto,
    "Proyecto creado",
    201
);

// ❌ Error genérico
return Response<ProyectoDto>.Error("Error interno", 500);

// ❌ Validación fallida
return Response<ProyectoDto>.ValidationError(
    new Dictionary<string, string[]> {
        { "email", new[] { "Email no válido" } }
    }
);

// ❌ No encontrado
return Response<ProyectoDto>.NotFound("Proyecto no existe");

// ❌ No autorizado
return Response<ProyectoDto>.Unauthorized();

// ❌ Acceso denegado
return Response<ProyectoDto>.Forbidden();

// ❌ Conflicto
return Response<ProyectoDto>.Conflict("Email duplicado");
```

### 3. Behaviors de MediatR

#### ExceptionHandlingBehavior

Atrapa excepciones en handlers y las convierte a Response:

```csharp
try
{
    return await next();
}
catch (Exception ex)
{
    // Convierte excepción a Response automáticamente
    return HandleException(ex);
}
```

#### LoggingBehavior

Registra tiempo de ejecución y errores:

```
[INICIO] CreateProyectoCommand
[ÉXITO] CreateProyectoCommand - 125ms

[INICIO] GetAllProyectosQuery
[ERROR] GetAllProyectosQuery - 50ms
```

### 4. Middleware Global

**ExceptionHandlingMiddleware** atrapa cualquier excepción no manejada:

```csharp
try
{
    await _next(context);
}
catch (Exception ex)
{
    // Respuesta JSON con error
    return HandleExceptionAsync(context, ex);
}
```

## 🎯 Flujo de Ejecución

```
Request HTTP
    ↓
Middleware ExceptionHandling (exterior)
    ↓
Controller/Handler
    ↓
Behavior Logging (start)
    ↓
Behavior ExceptionHandling (try/catch)
    ↓
Handler (lógica)
    ↓
Behavior ExceptionHandling (resultado)
    ↓
Behavior Logging (end + duración)
    ↓
Response JSON
    ↓
Middleware ExceptionHandling (captura cualquier excepción)
    ↓
Response al cliente
```

## 📝 Ejemplos de Uso

### Validación en Handler

```csharp
public class CreateProyectoHandler : IRequestHandler<CreateProyectoCommand, Response<CreateProyectoResponse>>
{
    public async Task<Response<CreateProyectoResponse>> Handle(CreateProyectoCommand request, CancellationToken cancellationToken)
    {
        // Validar
        if (string.IsNullOrWhiteSpace(request.Nombre))
            throw new ValidationException(
                "El nombre es requerido",
                new Dictionary<string, string[]>
                {
                    { "nombre", new[] { "El campo es obligatorio" } }
                }
            );

        if (request.Presupuesto <= 0)
            throw new ValidationException(
                "El presupuesto debe ser positivo",
                new Dictionary<string, string[]>
                {
                    { "presupuesto", new[] { "Debe ser > 0" } }
                }
            );

        // Crear
        var proyecto = request.Adapt<Proyecto>();
        await _repository.InsertAsync(proyecto);

        return Response<CreateProyectoResponse>.Ok(
            new CreateProyectoResponse { Id = proyecto.Id, Nombre = proyecto.Nombre },
            "Proyecto creado",
            201
        );
    }
}
```

### No Encontrado

```csharp
public class GetProyectoByIdHandler : IRequestHandler<GetProyectoByIdQuery, Response<ProyectoDto>>
{
    public async Task<Response<ProyectoDto>> Handle(GetProyectoByIdQuery request, CancellationToken cancellationToken)
    {
        var proyecto = await _repository.GetByIdAsync(request.Id);

        if (proyecto == null)
            throw new NotFoundException("Proyecto", request.Id);
            // Equivalente a: throw new NotFoundException("Proyecto con ID 123 no encontrado");

        return Response<ProyectoDto>.Ok(proyecto.Adapt<ProyectoDto>());
    }
}
```

### Error de Base de Datos

```csharp
try
{
    var id = await _repository.InsertAsync(proyecto);
}
catch (Exception ex)
{
    throw new DatabaseException("Error al guardar el proyecto en BD", ex);
}
```

### Acceso Denegado

```csharp
public class DeleteProyectoHandler : IRequestHandler<DeleteProyectoCommand, Response>
{
    public async Task<Response> Handle(DeleteProyectoCommand request, CancellationToken cancellationToken)
    {
        var proyecto = await _repository.GetByIdAsync(request.Id);

        if (proyecto == null)
            throw new NotFoundException("Proyecto", request.Id);

        // Verificar permiso (ej: solo el responsable puede eliminar)
        if (proyecto.ResponsableId != currentUserId)
            throw new ForbiddenException("No tienes permiso para eliminar este proyecto");

        await _repository.DeleteAsync(request.Id);

        return Response.Ok("Proyecto eliminado");
    }
}
```

## 📊 Respuesta JSON

### ✅ Éxito

```json
{
  "success": true,
  "statusCode": 201,
  "message": "Proyecto creado exitosamente",
  "data": {
    "id": 1,
    "nombre": "Mi Proyecto"
  },
  "errors": null,
  "timestamp": "2026-05-17T10:30:15.123Z",
  "traceId": "0HMVB3MGCPMA6:00000001"
}
```

### ❌ Validación

```json
{
  "success": false,
  "statusCode": 400,
  "message": "Validación fallida",
  "data": null,
  "errors": {
    "nombre": ["El campo es obligatorio"],
    "presupuesto": ["Debe ser positivo"]
  },
  "timestamp": "2026-05-17T10:30:15.123Z",
  "traceId": "0HMVB3MGCPMA6:00000001"
}
```

### ❌ No Encontrado

```json
{
  "success": false,
  "statusCode": 404,
  "message": "Proyecto con ID 999 no encontrado",
  "data": null,
  "errors": null,
  "timestamp": "2026-05-17T10:30:15.123Z",
  "traceId": "0HMVB3MGCPMA6:00000001"
}
```

### ❌ No Autorizado

```json
{
  "success": false,
  "statusCode": 401,
  "message": "No autorizado",
  "data": null,
  "errors": null,
  "timestamp": "2026-05-17T10:30:15.123Z",
  "traceId": "0HMVB3MGCPMA6:00000001"
}
```

### ❌ Acceso Denegado

```json
{
  "success": false,
  "statusCode": 403,
  "message": "No tienes permiso para eliminar este proyecto",
  "data": null,
  "errors": null,
  "timestamp": "2026-05-17T10:30:15.123Z",
  "traceId": "0HMVB3MGCPMA6:00000001"
}
```

### ❌ Conflicto

```json
{
  "success": false,
  "statusCode": 409,
  "message": "Email ya está registrado",
  "data": null,
  "errors": null,
  "timestamp": "2026-05-17T10:30:15.123Z",
  "traceId": "0HMVB3MGCPMA6:00000001"
}
```

## 🔧 Códigos de Error

| Excepción | Status | Código |
|-----------|--------|--------|
| ValidationException | 400 | VALIDATION_ERROR |
| NotFoundException | 404 | NOT_FOUND |
| UnauthorizedException | 401 | UNAUTHORIZED |
| ForbiddenException | 403 | FORBIDDEN |
| ConflictException | 409 | CONFLICT |
| InvalidOperationException | 400 | INVALID_OPERATION |
| DatabaseException | 500 | DATABASE_ERROR |
| PlanificacionException | 500 | INTERNAL_ERROR |

## 🔍 Orden de Behaviors

En `Program.cs`:

```csharp
cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));          // 1. Registra inicio
cfg.AddOpenBehavior(typeof(ExceptionHandlingBehavior<,>)); // 2. Atrapa excepciones
```

Los behaviors se ejecutan en orden **FIFO** para Up y **LIFO** para Down:

```
Request
  ↓
LoggingBehavior (START)
  ↓
ExceptionHandlingBehavior (try)
  ↓
Handler
  ↓
ExceptionHandlingBehavior (resultado/catch)
  ↓
LoggingBehavior (END)
  ↓
Response
```

## 🚀 Checklist al Crear Handlers

- [ ] Validar inputs → throw `ValidationException`
- [ ] Buscar por ID → throw `NotFoundException` si no existe
- [ ] Verificar permisos → throw `ForbiddenException` si denegado
- [ ] Verificar duplicados → throw `ConflictException` si existe
- [ ] BD en try/catch → throw `DatabaseException` si error
- [ ] Retornar `Response<T>.Ok()` en éxito
- [ ] Logging automático con behavior

## 📚 Archivos

```
Core/Exceptions/
└── PlanificacionException.cs  ← Todas las excepciones

Core/Results/
└── Response.cs                ← Patrón Response<T>

Application/Common/Behaviors/
├── ExceptionHandlingBehavior.cs
└── LoggingBehavior.cs

Infrastructure/Middlewares/
└── ExceptionHandlingMiddleware.cs
```

## 💡 Tips

✓ **Siempre valida en handlers**
```csharp
if (invalid)
    throw new ValidationException("...", errors);
```

✓ **Usa NotFoundException para búsquedas**
```csharp
var item = await _repo.GetByIdAsync(id);
if (item == null)
    throw new NotFoundException("Proyecto", id);
```

✓ **Atrapa BD en try/catch**
```csharp
try { await _repo.InsertAsync(entity); }
catch (Exception ex) { throw new DatabaseException("...", ex); }
```

✓ **Retorna Response<T> en handlers**
```csharp
return Response<T>.Ok(data, "mensaje", statusCode);
```

---

**El sistema maneja todo automáticamente. Solo lanza excepciones en los handlers.**

