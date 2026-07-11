using BlogManagementAPI.Application.Interfaces;
using BlogManagementAPI.Domain.DTOs.Auth;
using BlogManagementAPI.Domain.Entities;
using BlogManagementAPI.Domain.Exceptions;
using BlogManagementAPI.Infrastructure.Interfaces;
using FluentValidation;
using System.Text;
using ValidationException = BlogManagementAPI.Domain.Exceptions.ValidationException;

namespace BlogManagementAPI.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repository;
        private readonly IJwtTokenService _tokenService;
        private readonly ILogger<AuthService> _logger;
        private readonly IValidator<LoginRequest> _loginValidator;
        private readonly IValidator<RegisterRequest> _registerValidator;
        public AuthService(
            IUserRepository repository,
            IJwtTokenService tokenService,
            ILogger<AuthService> logger,
            IValidator<LoginRequest> loginValidator,
            IValidator<RegisterRequest> registerValidator)
        {
            _repository = repository;
            _tokenService = tokenService;
            _logger = logger;
            _loginValidator = loginValidator;
            _registerValidator = registerValidator;
        }


        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            _logger.LogInformation("AuthService: Login attempt for email {Email}", request.Email);
            // VALIDATE using FluentValidation
            var validationResult = await _loginValidator.ValidateAsync(request);
            //↑ Validate request

            if (!validationResult.IsValid)
            {
                var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                //↑ Get error messages

                _logger.LogWarning("AuthService: Validation failed for {Email}: {Errors}",
                    request.Email, errors);

                throw new ValidationException(errors, "VALIDATION_ERROR");
            }
            // 1. Find user by email
            var user = await _repository.GetUserByEmailAsync(request.Email);

            if (user == null)
            {
                _logger.LogWarning("AuthService: User not found {Email}", request.Email);
                throw new NotFoundException($"User not found", "USER_NOT_FOUND");
            }

            // 2. Verify password
            if (!VerifyPassword(request.Password, user.PasswordHash))
            {
                _logger.LogWarning("AuthService: Invalid password for {Email}", request.Email);
                throw new ValidationException("Invalid password", "INVALID_PASSWORD");
            }

            // 3. Generate JWT token
            var token = _tokenService.GenerateToken(user);

            _logger.LogInformation("AuthService: Login successful for {Email}", request.Email);

            return new LoginResponse
            {
                UserId = user.Id,
                Email = user.Email,
                Name = user.Name,
                Role = user.Role,
                Token = token
            };
        }

        public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
        {
            _logger.LogInformation("AuthService: Register attempt for email {Email}", request.Email);

            // 1. Validate input
            // VALIDATE using FluentValidation
            var validationResult = await _registerValidator.ValidateAsync(request);
            //↑ Comprehensive validation!

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors
                    .Select(e => $"{e.PropertyName}: {e.ErrorMessage}")
                    .ToList();
                //↑ Detailed error messages

                _logger.LogWarning("AuthService: Validation failed: {Errors}",
                    string.Join("; ", errors));

                throw new ValidationException(
                    string.Join(", ", errors),
                    "VALIDATION_ERROR");
            }

            // 2. Check if user exists
            var existing = await _repository.GetUserByEmailAsync(request.Email);
            if (existing != null)
            {
                _logger.LogWarning("AuthService: Email already registered {Email}", request.Email);
                throw new ValidationException("Email already registered", "EMAIL_EXISTS");
            }

            // 3. Create user with hashed password
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = HashPassword(request.Password),
                Role = "User"
            };

            // 4. Save user
            await _repository.AddUserAsync(user);

            // 5. Generate token
            var token = _tokenService.GenerateToken(user);

            _logger.LogInformation("AuthService: Registration successful for {Email}", request.Email);

            return new LoginResponse
            {
                UserId = user.Id,
                Email = user.Email,
                Name = user.Name,
                Role = user.Role,
                Token = token
            };
        }

        // Utility: Hash password (use BCrypt or similar in production!)
        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hash;
        }
    }
}
