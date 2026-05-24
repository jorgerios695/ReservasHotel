# 🔍 FluentValidation y PaginatedResult

Sistema integrado de validación con **FluentValidation** y paginación con **PaginatedResult**.

## 📦 FluentValidation Integration

### 1. Instalado

```xml
<PackageReference Include="FluentValidation" Version="11.9.1" />
<PackageReference Include="FluentValidation.DependencyInjectionExtensions" Version="11.9.1" />
```

### 2. Registrado en Program.cs

```csharp
// FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Behavior de validación (ejecuta primero)
cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
```

### 3. Flujo Automático

```
Request
  ↓
ValidationBehavior
  ├─ Busca validadores para TRequest
  ├─ Ejecuta todos los validadores
  ├─ Si hay errores → throw ValidationException
  └─ Si es válido → continúa
  ↓
Handler (lógica)
```

## ✍️ Crear Validador

### Estructura

```csharp
using FluentValidation;

public class CreateProyectoValidator : AbstractValidator<CreateProyectoCommand>
{
    public CreateProyectoValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty()
            .WithMessage("Nombre requerido")
            .MinimumLength(3)
            .WithMessage("Mínimo 3 caracteres");

        RuleFor(x => x.Presupuesto)
            .GreaterThan(0)
            .WithMessage("Debe ser positivo");
    }
}
```

### Ubicación

```
Application/Features/[Entidad]/Commands/[Comando]/[ComandoValidator].cs
```

Ejemplo:
```
Application/Features/Proyectos/Commands/Create/CreateProyectoValidator.cs
```

### Validador Automáticamente Descubierto

```csharp
// En Program.cs
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
// ↑ Encuentra automáticamente todos los validadores
```

## 📝 Ejemplos de Reglas

### Campo Requerido

```csharp
RuleFor(x => x.Nombre)
    .NotEmpty()
    .WithMessage("El nombre es requerido");
```

### Longitud Mínima/Máxima

```csharp
RuleFor(x => x.Nombre)
    .MinimumLength(3)
    .WithMessage("Mínimo 3 caracteres")
    .MaximumLength(255)
    .WithMessage("Máximo 255 caracteres");
```

### Rangos Numéricos

```csharp
RuleFor(x => x.Presupuesto)
    .GreaterThan(0)
    .WithMessage("Debe ser > 0")
    .LessThanOrEqualTo(999999999)
    .WithMessage("Máximo 999,999,999");
```

### Fechas

```csharp
RuleFor(x => x.FechaInicio)
    .GreaterThanOrEqualTo(DateTime.Today)
    .WithMessage("No puede ser en el pasado");

RuleFor(x => x.FechaFin)
    .GreaterThan(x => x.FechaInicio)
    .WithMessage("Debe ser posterior a FechaInicio")
    .When(x => x.FechaFin.HasValue);
```

### Validación Condicional

```csharp
RuleFor(x => x.Email)
    .EmailAddress()
    .WithMessage("Email no válido")
    .When(x => !string.IsNullOrEmpty(x.Email));
```

### Validación Personalizada

```csharp
RuleFor(x => x.Email)
    .Custom((email, context) =>
    {
        if (email.EndsWith("@spam.com"))
            context.AddFailure("Email de spam no permitido");
    });
```

## 🚀 Cómo Funciona

### 1. Request llega

```csharp
var cmd = new CreateProyectoCommand
{
    Nombre = "",  // ❌ Inválido
    Presupuesto = -100
};
```

### 2. ValidationBehavior intercepta

```csharp
// Busca CreateProyectoValidator
// Ejecuta validaciones
// Encuentra errores
```

### 3. Lanza ValidationException

```csharp
throw new ValidationException(
    "Una o más validaciones fallaron",
    new Dictionary<string, string[]>
    {
        { "nombre", new[] { "El nombre es requerido" } },
        { "presupuesto", new[] { "Debe ser > 0" } }
    }
);
```

### 4. ExceptionHandlingBehavior atrapa

```csharp
catch (ValidationException validationEx)
{
    // Convierte a respuesta JSON
}
```

### 5. Respuesta al cliente

```json
{
  "success": false,
  "statusCode": 400,
  "message": "Una o más validaciones fallaron",
  "errors": {
    "nombre": ["El nombre es requerido"],
    "presupuesto": ["Debe ser > 0"]
  },
  "timestamp": "2026-05-17T10:30:15Z"
}
```

## 📄 PaginatedResult

Resultado paginado sin envolver en Response.

### Estructura

```csharp
public class PaginatedResult<T>
{
    public IEnumerable<T> Items { get; set; }      // Datos
    public int TotalCount { get; set; }            // Total de registros
    public int PageNumber { get; set; }            // Página actual
    public int PageSize { get; set; }              // Registros por página
    public int TotalPages { get; set; }            // Total de páginas
    public bool HasPreviousPage { get; set; }      // ¿Hay página anterior?
    public bool HasNextPage { get; set; }          // ¿Hay página siguiente?
}
```

### Crear

```csharp
var result = PaginatedResult<ProyectoDto>.Create(
    items: proyectos,
    totalCount: 150,
    pageNumber: 1,
    pageSize: 10
);

// O vacío
var empty = PaginatedResult<ProyectoDto>.Empty(pageNumber: 1, pageSize: 10);
```

### Uso en Handler

```csharp
public class GetProyectosPaginadosHandler : IRequestHandler<GetProyectosPaginadosQuery, PaginatedResult<ProyectoDto>>
{
    public async Task<PaginatedResult<ProyectoDto>> Handle(GetProyectosPaginadosQuery request, CancellationToken ct)
    {
        var proyectos = await _repository.GetAllAsync();

        var totalCount = proyectos.Count();
        var items = proyectos
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Adapt<IEnumerable<ProyectoDto>>();

        return PaginatedResult<ProyectoDto>.Create(items, totalCount, request.PageNumber, request.PageSize);
    }
}
```

### Uso en Controller

```csharp
[HttpGet("paginated")]
public async Task<IActionResult> GetPaginated([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
{
    var query = new GetProyectosPaginadosQuery { PageNumber = pageNumber, PageSize = pageSize };
    var result = await _mediator.Send(query);
    return Ok(result);
}
```

### Respuesta JSON

```json
{
  "items": [
    { "id": 1, "nombre": "Proyecto A" },
    { "id": 2, "nombre": "Proyecto B" },
    ...
  ],
  "totalCount": 150,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 15,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

## 📊 Diferencia: Response vs PaginatedResult vs Result

| Tipo | Uso | Ejemplo |
|------|-----|---------|
| **Response<T>** | Respuestas envueltas | Crear, Actualizar, Obtener uno |
| **PaginatedResult<T>** | Resultados paginados | Listar con paginación |
| **Result<T>** | Resultado simple | Operaciones sin paginación |

```csharp
// Response (envuelto)
IRequest<Response<CreateProyectoResponse>>

// PaginatedResult (paginado directo)
IRequest<PaginatedResult<ProyectoDto>>

// Result (sin envolver)
IRequest<Result<ProyectoDto>>
```

## 🔄 Flujo de Behaviors

```
Request
  ↓
ValidationBehavior (1)      ← Valida con FluentValidation
  ↓
LoggingBehavior (2)          ← Registra inicio
  ↓
ExceptionHandlingBehavior (3) ← try/catch
  ↓
Handler (lógica)
  ↓
ExceptionHandlingBehavior    ← resultado o excepción
  ↓
LoggingBehavior              ← duración
  ↓
Response JSON
```

## 📋 Checklist: Nuevo Comando

1. ✅ Crear Command en `Commands/[Accion]/`
2. ✅ Crear Validator en `Commands/[Accion]/[ComandoValidator].cs`
3. ✅ Crear Handler en `Commands/[Accion]/[ComandoHandler].cs`
4. ✅ Handler retorna `IRequest<Response<T>>`
5. ✅ Validator se auto-descubre

## 💡 Tips

✓ **FluentValidation se ejecuta automáticamente**
```csharp
// No necesitas validar manualmente en handlers
// El ValidationBehavior lo hace por ti
```

✓ **Usa PaginatedResult para listas**
```csharp
// Para paginación
IRequest<PaginatedResult<T>>

// Para un solo elemento
IRequest<Response<T>>
```

✓ **Errores son automáticamente formateados**
```csharp
// FluentValidation los agrupa por propiedad
{
  "errors": {
    "campo1": ["error1", "error2"],
    "campo2": ["error3"]
  }
}
```

## 🎓 Ejemplo Completo

### 1. Comando

```csharp
public class UpdateProyectoCommand : IRequest<Response<ProyectoDto>>
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public decimal Presupuesto { get; set; }
}
```

### 2. Validador

```csharp
public class UpdateProyectoValidator : AbstractValidator<UpdateProyectoCommand>
{
    public UpdateProyectoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Nombre).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Presupuesto).GreaterThan(0);
    }
}
```

### 3. Handler

```csharp
public class UpdateProyectoHandler : IRequestHandler<UpdateProyectoCommand, Response<ProyectoDto>>
{
    public async Task<Response<ProyectoDto>> Handle(UpdateProyectoCommand request, CancellationToken ct)
    {
        // Validaciones ya pasaron (FluentValidation)
        var proyecto = await _repository.GetByIdAsync(request.Id);

        if (proyecto == null)
            throw new NotFoundException("Proyecto", request.Id);

        proyecto.Nombre = request.Nombre;
        proyecto.Presupuesto = request.Presupuesto;

        await _repository.UpdateAsync(proyecto);

        return Response<ProyectoDto>.Ok(proyecto.Adapt<ProyectoDto>());
    }
}
```

### 4. Se ejecuta así

```
Request → Validador (FluentValidation) → ✅ OK → Handler → Response
       → Validador (FluentValidation) → ❌ Errores → ValidationException → Response 400
```

---

**Listo para usar. Las validaciones se ejecutan automáticamente.**

