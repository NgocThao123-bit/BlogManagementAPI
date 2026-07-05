# 📚 BLOG MANAGEMENT SYSTEM - STEP-BY-STEP GUIDE

**Vai trò:** Sếp giao task  
**Yêu cầu:** Implement Blog Management API theo requirements  
**Timeline:** 7 days (5-7 hours/day)  
**Target:** Production-ready API

---

## 📌 HƯỚNG DẪN CHUNG

1. **Làm từng bước theo guide**
2. **Commit code sau mỗi milestone**
3. **Test mỗi feature ngay khi xong**
4. **Khi xong, gửi code cho mình review**

---

## 🎯 PHASE 1: PROJECT SETUP (DAY 1)

### **Task 1.1: Create Project Structure**

```bash
# 1. Create main project
dotnet new webapi -n BlogManagementAPI
cd BlogManagementAPI

# 2. Create folder structure
mkdir 1_Presentation 2_Application 3_Infrastructure 4_Domain
mkdir 1_Presentation/Controllers 1_Presentation/Middlewares
mkdir 2_Application/Services 2_Application/Validators 2_Application/Interfaces
mkdir 3_Infrastructure/Data 3_Infrastructure/Repositories
mkdir 4_Domain/Entities 4_Domain/DTOs 4_Domain/Exceptions 4_Domain/Settings

# 3. Move default files
# (Move any default files to appropriate folders)

# 4. Create test project
dotnet new xunit -n BlogManagementAPI.Tests
cd ..
```

### **Task 1.2: Install NuGet Packages**

```bash
# Entity Framework Core
Install-Package Microsoft.EntityFrameworkCore
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools

# JWT & Authentication
Install-Package System.IdentityModel.Tokens.Jwt
Install-Package Microsoft.AspNetCore.Authentication.JwtBearer

# Validation
Install-Package FluentValidation
Install-Package FluentValidation.DependencyInjectionExtensions

# Logging
Install-Package Serilog
Install-Package Serilog.AspNetCore
Install-Package Serilog.Sinks.Console
Install-Package Serilog.Sinks.File

# API Versioning
Install-Package Microsoft.AspNetCore.Mvc.Versioning

# Swagger
Install-Package Swashbuckle.AspNetCore

# Testing
Install-Package xunit
Install-Package Moq
Install-Package Microsoft.EntityFrameworkCore.InMemory
```

### **Task 1.3: Create Entity Classes**

Create `4_Domain/Entities/`:

**User.cs**
```csharp
public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; } = "User"; // User, Moderator, Admin
    public DateTime CreatedAt { get; set; }
    
    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
```

**Category.cs**
```csharp
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    public ICollection<Post> Posts { get; set; } = new List<Post>();
}
```

**Post.cs**
```csharp
public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string Status { get; set; } = "Draft"; // Draft, Published
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    public User Author { get; set; }
    public Category Category { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
```

**Comment.cs**
```csharp
public class Comment
{
    public int Id { get; set; }
    public string Content { get; set; }
    public int PostId { get; set; }
    public int AuthorId { get; set; }
    public int? ParentCommentId { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
    public DateTime CreatedAt { get; set; }
    
    public Post Post { get; set; }
    public User Author { get; set; }
    public Comment ParentComment { get; set; }
    public ICollection<Comment> Replies { get; set; } = new List<Comment>();
}
```

### **Task 1.4: Create DbContext**

Create `3_Infrastructure/Data/ApplicationDbContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using BlogManagementAPI._4_Domain.Entities;

public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Category> Categories { get; set; }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Indexes
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Post>()
            .HasIndex(p => p.AuthorId);

        modelBuilder.Entity<Comment>()
            .HasIndex(c => c.PostId);

        // Relationships
        modelBuilder.Entity<Post>()
            .HasOne(p => p.Author)
            .WithMany(u => u.Posts)
            .HasForeignKey(p => p.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Post>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Posts)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Post)
            .WithMany(p => p.Comments)
            .HasForeignKey(c => c.PostId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Comment>()
            .HasOne(c => c.ParentComment)
            .WithMany(c => c.Replies)
            .HasForeignKey(c => c.ParentCommentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
```

### **Task 1.5: Create Initial Migration**

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 🔐 PHASE 2: AUTHENTICATION & JWT (DAY 2)

### **Task 2.1: Create DTOs**

```csharp
// 4_Domain/DTOs/Auth/
public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class RegisterRequest
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}

public class LoginResponse
{
    public int UserId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public string Token { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

### **Task 2.2: Create Exception Classes**

```csharp
// 4_Domain/Exceptions/
public class AppValidationException : Exception
{
    public string Code { get; set; }
    
    public AppValidationException(string message, string code = "VALIDATION_ERROR")
        : base(message)
    {
        Code = code;
    }
}

public class NotFoundException : Exception
{
    public string Code { get; set; }
    
    public NotFoundException(string message, string code = "NOT_FOUND")
        : base(message)
    {
        Code = code;
    }
}

public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}
```

### **Task 2.3: Create JWT Settings & Token Service**

```csharp
// 4_Domain/Settings/JwtSettings.cs
public class JwtSettings
{
    public string SecretKey { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public int ExpirationMinutes { get; set; }
}

// 2_Application/Interfaces/IJwtTokenService.cs
public interface IJwtTokenService
{
    string GenerateToken(User user);
}

// 2_Application/Services/JwtTokenService.cs
public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;
    
    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]));
        
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                int.Parse(_configuration["Jwt:ExpirationMinutes"])),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
```

### **Task 2.4: Create Repositories**

Implement `IUserRepository` and `UserRepository` in `3_Infrastructure/Repositories/`:

- `GetByIdAsync(int id)`
- `GetByEmailAsync(string email)`
- `GetAllAsync()`
- `AddAsync(User user)`
- `UpdateAsync(User user)`
- `DeleteAsync(int id)`

### **Task 2.5: Create AuthService & AuthController**

Implement authentication login & register with:
- Password hashing
- Token generation
- Proper error handling

---

## ✅ PHASE 3: VALIDATION & ERROR HANDLING (DAY 3)

### **Task 3.1: Create Validators**

```csharp
// RegisterRequestValidator
public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name required")
            .Length(2, 100).WithMessage("Name 2-100 chars");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email required")
            .EmailAddress().WithMessage("Valid email");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password required")
            .MinimumLength(6).WithMessage("Min 6 chars")
            .Matches(@"[A-Z]").WithMessage("Uppercase")
            .Matches(@"[a-z]").WithMessage("Lowercase")
            .Matches(@"[0-9]").WithMessage("Number");
    }
}

// Similar validators for other DTOs
```

### **Task 3.2: Create Global Exception Handler Middleware**

```csharp
// 1_Presentation/Middlewares/GlobalExceptionHandlerMiddleware.cs
public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, 
        ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse
        {
            Message = exception.Message,
            Path = context.Request.Path,
            Timestamp = DateTime.Now
        };

        if (exception is AppValidationException validationEx)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            response.Code = validationEx.Code;
        }
        else if (exception is NotFoundException notFoundEx)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            response.Code = notFoundEx.Code;
        }
        else if (exception is UnauthorizedException)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        }

        return context.Response.WriteAsJsonAsync(response);
    }
}
```

---

## 📝 PHASE 4: SERVICES & CONTROLLERS (DAY 4-5)

### **Task 4.1: Create Services**

Implement:
- `IPostService` / `PostService`
- `ICommentService` / `CommentService`
- `ICategoryService` / `CategoryService`

Each service should have:
- CRUD operations
- Proper validation
- Logging
- Error handling

### **Task 4.2: Create Controllers**

Create controllers for:
- `PostsController`
- `CommentsController`
- `CategoriesController`

With proper:
- API versioning: `[ApiVersion("1.0")]`
- Authorization: `[Authorize]`, `[Authorize(Roles="Admin")]`
- XML comments
- Response types: `[ProducesResponseType(...)]`

---

## 🧪 PHASE 5: TESTING (DAY 6)

### **Task 5.1: Unit Tests**

Write tests for:
- Service methods (using Moq)
- Validators (FluentValidation)
- Repository queries (in-memory DB)

Target: 30+ unit tests

### **Task 5.2: Integration Tests**

Write tests for:
- Full request/response flow
- Authentication flows
- Authorization checks
- Database interactions

Target: 20+ integration tests

---

## 📚 PHASE 6: API DOCUMENTATION & OPTIMIZATION (DAY 7)

### **Task 6.1: Configure Swagger**

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Blog Management API",
        Version = "v1.0"
    });
    
    // Add security scheme
    // Add parameters documentation
});

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Blog API v1");
    c.RoutePrefix = string.Empty;
});
```

### **Task 6.2: Add XML Comments to All Endpoints**

```csharp
/// <summary>
/// Create new blog post
/// </summary>
/// <param name="request">Post details</param>
/// <returns>Created post</returns>
/// <response code="201">Post created</response>
/// <response code="401">Unauthorized</response>
[HttpPost]
[Authorize]
[ProducesResponseType(typeof(PostDto), StatusCodes.Status201Created)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public async Task<IActionResult> Create([FromBody] CreatePostDto request)
{
    // Implementation
}
```

### **Task 6.3: Implement Caching**

Add caching for:
- User data
- Posts list
- Categories

### **Task 6.4: Database Optimization**

- Add indexes where needed
- Optimize queries (no N+1)
- Use AsNoTracking() for read-only queries

---

## 📋 FINAL CHECKLIST

Before submission, verify:

```
✅ Project compiles without errors
✅ All 50+ tests passing
✅ Swagger UI accessible
✅ All endpoints documented
✅ Authentication/Authorization working
✅ Validation comprehensive
✅ Error handling implemented
✅ Logging configured
✅ Caching implemented
✅ Database optimized
✅ README.md complete
✅ Code follows SOLID principles
```

---

## 🎯 NEXT STEPS

1. **Read requirements carefully**
2. **Follow this guide step-by-step**
3. **Commit after each phase**
4. **When done, send me the code for review**
5. **I'll check, ask interview questions, and give score**

---

**Ready to start?** Let me know when you have the project setup! 🚀

I'll be here to review, answer questions, and give feedback! 💪
