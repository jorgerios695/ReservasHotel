# 🔐 Autenticación con ASP.NET Identity

## Descripción

El proyecto usa **ASP.NET Identity** para seguridad completa con JWT tokens para API.

---

## 🏗️ Estructura

### **Entidades**
- **AppUser** - Usuario personalizado (hereda de `IdentityUser<int>`)
  - FirstName, LastName
  - LastLogin, IsActive
  - Creada por Identity automáticamente

- **AppRole** - Rol personalizado (hereda de `IdentityRole<int>`)
  - Description
  - Creados por Identity automáticamente

### **Servicios**
- **IAuthService** / **AuthService**
  - `RegisterAsync(RegisterDto)` → Registro de usuarios
  - `LoginAsync(LoginDto)` → Autenticación y JWT token
  - `RefreshTokenAsync(token)` → Renovar token
  - `GenerateJwtToken(user, roles)` → Generación de JWT

### **Features**
```
Auth/
├── Commands/
│   ├── Register/
│   │   ├── RegisterCommand.cs
│   │   └── RegisterHandler.cs
│   └── Login/
│       ├── LoginCommand.cs
│       └── LoginHandler.cs
├── Validators/
│   └── RegisterValidator.cs
└── Dtos/
    └── RegisterDto.cs, LoginDto.cs, AuthResponseDto.cs
```

---

## 📝 API Endpoints

### **Registro**
```bash
POST /api/auth/register
Content-Type: application/json

{
  "email": "usuario@example.com",
  "userName": "usuario",
  "firstName": "Juan",
  "lastName": "Pérez",
  "password": "Pass123",
  "confirmPassword": "Pass123"
}
```

**Response (201)**
```json
{
  "success": true,
  "statusCode": 201,
  "message": "Registro exitoso",
  "data": {
    "userId": 1,
    "userName": "usuario",
    "email": "usuario@example.com",
    "firstName": "Juan",
    "lastName": "Pérez",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "roles": ["User"]
  }
}
```

### **Login**
```bash
POST /api/auth/login
Content-Type: application/json

{
  "email": "usuario@example.com",
  "password": "Pass123"
}
```

**Response (200)**
```json
{
  "success": true,
  "statusCode": 200,
  "message": "Login exitoso",
  "data": {
    "userId": 1,
    "userName": "usuario",
    "email": "usuario@example.com",
    "firstName": "Juan",
    "lastName": "Pérez",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "roles": ["User", "Admin"]
  }
}
```

---

## 🔒 Usando el Token

### **En Headers (API)**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### **En Controladores (Proteger)**
```csharp
[ApiController]
[Route("api/[controller]")]
public class ProyectosController : ControllerBase
{
    [HttpGet]
    [Authorize]  // Requiere token válido
    public async Task<IActionResult> GetAll()
    {
        // Solo usuarios autenticados
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]  // Solo Admin
    public async Task<IActionResult> AdminOnly()
    {
        // Solo administradores
    }

    [HttpPost]
    [AllowAnonymous]  // Sin autenticación
    public async Task<IActionResult> PublicEndpoint()
    {
        // Acceso público
    }
}
```

---

## 🔑 Configuración JWT

### **appsettings.json**
```json
{
  "Jwt": {
    "Key": "this-is-a-very-long-secret-key-min-32-chars-for-jwt-signing!!!",
    "Issuer": "PruebaTecnica",
    "Audience": "PruebaTecnicaUsers"
  }
}
```

**⚠️ IMPORTANTE**: Cambiar la Key en producción a algo seguro.

---

## 🔐 Reglas de Contraseña

```csharp
options.Password.RequireDigit = true;           // Debe contener números
options.Password.RequireLowercase = false;      // No requiere minúsculas
options.Password.RequireNonAlphanumeric = false; // No requiere caracteres especiales
options.Password.RequireUppercase = true;       // Debe contener mayúsculas
options.Password.RequiredLength = 6;            // Mínimo 6 caracteres
```

---

## 👤 Acceder al Usuario Actual

```csharp
public class ProyectosController : ControllerBase
{
    [Authorize]
    [HttpGet("my-projects")]
    public async Task<IActionResult> MyProjects()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var roles = User.FindAll(ClaimTypes.Role);

        // userId, email, roles están disponibles
        return Ok();
    }
}
```

---

## 📦 FluentValidation

### **RegisterValidator**
```csharp
RuleFor(x => x.Email)
    .NotEmpty()
    .EmailAddress();

RuleFor(x => x.Password)
    .MinimumLength(6)
    .Matches(@"[A-Z]")  // Mayúsculas
    .Matches(@"[0-9]"); // Números
```

---

## 🗄️ Base de Datos

### **Tablas Creadas por Identity**
- AspNetUsers (AppUser)
- AspNetRoles (AppRole)
- AspNetUserRoles (Relación)
- AspNetUserClaims
- AspNetRoleClaims
- AspNetUserLogins
- AspNetUserTokens

---

## 🚀 Crear Admin al Iniciar

```csharp
public async Task InitializeAsync(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<AppRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();

    // Crear roles
    if (!await roleManager.RoleExistsAsync("Admin"))
        await roleManager.CreateAsync(new AppRole { Name = "Admin" });

    if (!await roleManager.RoleExistsAsync("User"))
        await roleManager.CreateAsync(new AppRole { Name = "User" });

    // Crear admin
    var adminUser = new AppUser 
    { 
        UserName = "admin", 
        Email = "admin@example.com" 
    };
    var result = await userManager.CreateAsync(adminUser, "Admin123");
    if (result.Succeeded)
        await userManager.AddToRoleAsync(adminUser, "Admin");
}
```

---

## ⚙️ Flujo de Autenticación

```
1. Usuario envía credenciales → /api/auth/register
2. RegisterCommand → RegisterHandler
3. Valida con RegisterValidator
4. AuthService.RegisterAsync()
5. UserManager.CreateAsync() crea usuario
6. Genera JWT token
7. Response con token
8. Cliente guarda token
9. Cliente envía: Authorization: Bearer {token}
10. Middleware valida token
11. Request autorizado ✅
```

---

## 🔑 Cambiar Contraseña

```csharp
[Authorize]
[HttpPost("change-password")]
public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
{
    var user = await _userManager.GetUserAsync(User);
    var result = await _userManager.ChangePasswordAsync(user, request.OldPassword, request.NewPassword);
    
    if (!result.Succeeded)
        return BadRequest(result.Errors);
    
    return Ok("Contraseña cambiada");
}
```

---

## 📝 Notas de Seguridad

- ✅ Contraseñas hasheadas con PBKDF2
- ✅ JWT firmado con clave simétrica
- ✅ Tokens válidos por 1 hora
- ✅ Refresh token disponible
- ✅ Soft delete con IsActive flag
- ✅ LastLogin tracking
- ⚠️ HTTPS requerido en producción
- ⚠️ Cambiar JWT Key en producción

---

## 🎓 Próximos Pasos

1. Implementar refresh tokens con duración extendida
2. Agregar two-factor authentication (2FA)
3. Implementar OAuth2/Google Login
4. Email confirmation
5. Password reset via email
6. Audit logging

