# 📚 BLOG MANAGEMENT SYSTEM API
## Practical Training Project - Full Requirements

**Project Level:** Intermediate  
**Time Estimate:** 5-7 days  
**Difficulty:** Medium-Hard  
**Topics Covered:** All Weeks 1-4 concepts

---

## 🎯 PROJECT OVERVIEW

Build a **Blog Management System API** with professional architecture, comprehensive testing, and production-ready features.

### **Key Features:**

1. **User Management**
   - Register, Login, Profile management
   - Role-based access (User, Moderator, Admin)
   - JWT authentication

2. **Blog Posts**
   - Create, Read, Update, Delete posts
   - Publish/Draft status
   - Author information
   - Timestamps

3. **Comments**
   - Comment on posts
   - Reply to comments (nested)
   - Approve/Reject (Moderator)
   - Delete comments

4. **Categories**
   - Blog post categories
   - Category management (Admin)
   - Filter posts by category

5. **API Features**
   - Comprehensive API documentation (Swagger)
   - API versioning (v1, v2)
   - Input validation (FluentValidation)
   - Error handling with custom exceptions
   - Structured logging (Serilog)
   - Caching strategy
   - Database optimization

---

## 📐 PROJECT STRUCTURE

```
BlogManagementAPI/
├── 1_Presentation/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── UsersController.cs
│   │   ├── PostsController.cs
│   │   ├── CommentsController.cs
│   │   └── CategoriesController.cs
│   └── Middlewares/
│       └── GlobalExceptionHandlerMiddleware.cs
│
├── 2_Application/
│   ├── Services/
│   │   ├── AuthService.cs
│   │   ├── UserService.cs
│   │   ├── PostService.cs
│   │   ├── CommentService.cs
│   │   ├── CategoryService.cs
│   │   └── JwtTokenService.cs
│   ├── Validators/
│   │   ├── RegisterRequestValidator.cs
│   │   ├── LoginRequestValidator.cs
│   │   ├── CreatePostValidator.cs
│   │   ├── CreateCommentValidator.cs
│   │   └── CreateCategoryValidator.cs
│   └── Interfaces/
│       ├── IAuthService.cs
│       ├── IUserService.cs
│       ├── IPostService.cs
│       ├── ICommentService.cs
│       ├── ICategoryService.cs
│       └── IJwtTokenService.cs
│
├── 3_Infrastructure/
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   └── Migrations/
│   └── Repositories/
│       ├── IUserRepository.cs
│       ├── UserRepository.cs
│       ├── IPostRepository.cs
│       ├── PostRepository.cs
│       ├── ICommentRepository.cs
│       ├── CommentRepository.cs
│       ├── ICategoryRepository.cs
│       └── CategoryRepository.cs
│
├── 4_Domain/
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── Post.cs
│   │   ├── Comment.cs
│   │   └── Category.cs
│   ├── DTOs/
│   │   ├── Auth/ (LoginRequest, RegisterRequest, LoginResponse)
│   │   ├── User/ (UserDto, UpdateUserDto)
│   │   ├── Post/ (CreatePostDto, UpdatePostDto, PostDto)
│   │   ├── Comment/ (CreateCommentDto, CommentDto)
│   │   ├── Category/ (CreateCategoryDto, CategoryDto)
│   │   └── ErrorResponse.cs
│   ├── Exceptions/
│   │   ├── AppException.cs
│   │   ├── AppValidationException.cs
│   │   ├── NotFoundException.cs
│   │   └── UnauthorizedException.cs
│   └── Settings/
│       └── JwtSettings.cs
│
├── BlogManagementAPI.Tests/
│   ├── Unit/
│   │   ├── Services/
│   │   ├── Repositories/
│   │   └── Validators/
│   └── Integration/
│       ├── Controllers/
│       └── IntegrationTestBase.cs
│
├── Program.cs
├── appsettings.json
└── README.md
```

---

## 📊 ENTITIES & RELATIONSHIPS

### **User Entity**
```csharp
public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public string Role { get; set; } // User, Moderator, Admin
    public DateTime CreatedAt { get; set; }
    
    // Navigation
    public ICollection<Post> Posts { get; set; }
    public ICollection<Comment> Comments { get; set; }
}
```

### **Post Entity**
```csharp
public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string Status { get; set; } // Draft, Published
    public int AuthorId { get; set; }
    public int CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation
    public User Author { get; set; }
    public Category Category { get; set; }
    public ICollection<Comment> Comments { get; set; }
}
```

### **Comment Entity**
```csharp
public class Comment
{
    public int Id { get; set; }
    public string Content { get; set; }
    public int PostId { get; set; }
    public int AuthorId { get; set; }
    public int? ParentCommentId { get; set; } // For nested comments
    public string Status { get; set; } // Pending, Approved, Rejected
    public DateTime CreatedAt { get; set; }
    
    // Navigation
    public Post Post { get; set; }
    public User Author { get; set; }
    public Comment ParentComment { get; set; }
    public ICollection<Comment> Replies { get; set; }
}
```

### **Category Entity**
```csharp
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    // Navigation
    public ICollection<Post> Posts { get; set; }
}
```

---

## 🎯 KEY REQUIREMENTS

### **Architecture**
- ✅ 4-layer architecture (Presentation, Application, Infrastructure, Domain)
- ✅ Repository pattern for data access
- ✅ Dependency injection in Program.cs
- ✅ Clean separation of concerns

### **Authentication & Authorization**
- ✅ JWT token generation & validation
- ✅ User registration & login
- ✅ Role-based access control:
  - User: Can create posts, comment
  - Moderator: Can approve/reject comments
  - Admin: Can manage users, delete posts/comments
- ✅ Secure password hashing (BCrypt)

### **Validation**
- ✅ FluentValidation for all inputs
- ✅ Validators for: Register, Login, CreatePost, CreateComment, CreateCategory
- ✅ Custom validation rules
- ✅ Detailed error messages

### **Error Handling**
- ✅ Custom exception classes
- ✅ Global exception handler middleware
- ✅ Proper HTTP status codes
- ✅ Structured error responses

### **Logging**
- ✅ Serilog configuration
- ✅ Structured logging in services
- ✅ File & console logging
- ✅ Different log levels (Info, Warning, Error)

### **Database**
- ✅ Entity Framework Core with SQL Server
- ✅ Proper migrations
- ✅ Database relationships
- ✅ Indexes on frequently queried columns
- ✅ Query optimization (no N+1)

### **Caching**
- ✅ IMemoryCache for frequently accessed data
- ✅ Cache-Aside pattern
- ✅ Cache invalidation on updates
- ✅ Appropriate TTL values

### **Testing**
- ✅ Unit tests for services (using Moq)
- ✅ Unit tests for repositories (using in-memory DB)
- ✅ Integration tests for controllers
- ✅ Validator tests
- ✅ Target: 50+ tests
- ✅ AAA pattern for all tests

### **API Documentation**
- ✅ Swagger/OpenAPI configuration
- ✅ XML comments on all endpoints
- ✅ Response type documentation
- ✅ Error code documentation
- ✅ Professional API description

### **API Versioning**
- ✅ Implement v1.0 endpoints
- ✅ Version in URL: /api/v1/...
- ✅ Ready for v2.0 in future
- ✅ Support multiple versions

### **Best Practices**
- ✅ SOLID principles
- ✅ Design patterns (Factory, Decorator, Repository)
- ✅ Async/await throughout
- ✅ Proper naming conventions
- ✅ Code comments where needed
- ✅ README.md with usage guide

---

## 📋 ENDPOINT SPECIFICATIONS

### **Authentication**
```
POST   /api/v1/auth/register
POST   /api/v1/auth/login
```

### **Users**
```
GET    /api/v1/users/{id}          [Authorize]
PUT    /api/v1/users/{id}          [Authorize]
DELETE /api/v1/users/{id}          [Authorize(Roles="Admin")]
GET    /api/v1/users               [Authorize(Roles="Admin")]
```

### **Posts**
```
GET    /api/v1/posts               (Public)
GET    /api/v1/posts/{id}          (Public)
POST   /api/v1/posts               [Authorize]
PUT    /api/v1/posts/{id}          [Authorize] (own post or Admin)
DELETE /api/v1/posts/{id}          [Authorize(Roles="Admin")]
GET    /api/v1/posts/category/{categoryId}  (Public)
GET    /api/v1/posts/author/{authorId}      (Public)
```

### **Comments**
```
GET    /api/v1/posts/{postId}/comments      (Public)
POST   /api/v1/posts/{postId}/comments      [Authorize]
PUT    /api/v1/comments/{id}                [Authorize] (own comment or Moderator)
DELETE /api/v1/comments/{id}                [Authorize(Roles="Moderator,Admin")]
PATCH  /api/v1/comments/{id}/approve       [Authorize(Roles="Moderator,Admin")]
PATCH  /api/v1/comments/{id}/reject        [Authorize(Roles="Moderator,Admin")]
```

### **Categories**
```
GET    /api/v1/categories          (Public)
GET    /api/v1/categories/{id}     (Public)
POST   /api/v1/categories          [Authorize(Roles="Admin")]
PUT    /api/v1/categories/{id}     [Authorize(Roles="Admin")]
DELETE /api/v1/categories/{id}     [Authorize(Roles="Admin")]
```

---

## 🧪 TESTING REQUIREMENTS

### **Unit Tests (30+)**
- Service methods
- Repository queries
- Validator rules
- Custom exception handling

### **Integration Tests (20+)**
- Full request/response flow
- Authentication flows
- Authorization checks
- Database interactions

### **Test Coverage**
- Happy path (success cases)
- Error cases (validation, not found, unauthorized)
- Edge cases (empty lists, null values)
- Role-based access scenarios

---

## 📦 TECHNOLOGY STACK

- **.NET 8**
- **Entity Framework Core** (SQL Server)
- **JWT Authentication**
- **FluentValidation**
- **Serilog** (Logging)
- **xUnit** (Testing)
- **Moq** (Mocking)
- **Swagger/OpenAPI** (Documentation)
- **In-Memory Cache**

---

## 📅 IMPLEMENTATION TIMELINE

```
Day 1-2: Project setup, entities, migrations, repositories
Day 3-4: Services, validators, authentication
Day 5: Controllers, API documentation
Day 6: Testing (unit + integration)
Day 7: Optimization, caching, versioning, README
```

---

## ✅ DELIVERY CHECKLIST

Before submission:
- ☐ All endpoints working
- ☐ 50+ tests passing
- ☐ Swagger UI accessible
- ☐ All validations working
- ☐ Authentication/Authorization working
- ☐ Database optimized (no N+1)
- ☐ Caching implemented
- ☐ Logging configured
- ☐ Error handling comprehensive
- ☐ README.md complete
- ☐ No compiler errors/warnings
- ☐ Code follows SOLID principles

---

## 🎯 GRADING RUBRIC

| Category | Points | Notes |
|----------|--------|-------|
| Architecture (4-layer) | 20 | Proper separation, DI, clean code |
| Authentication & Authorization | 15 | JWT, roles, secure |
| Validation (FluentValidation) | 10 | Comprehensive, custom rules |
| Error Handling | 10 | Global handler, custom exceptions |
| Database & Optimization | 10 | Relationships, indexes, no N+1 |
| Logging & Caching | 10 | Serilog, cache strategy |
| Testing | 15 | 50+ tests, good coverage |
| API Documentation | 10 | Swagger, versioning, comments |

**Total: 100 points**

---

**Ready to start?** I'll provide step-by-step guide in next message! 🚀
