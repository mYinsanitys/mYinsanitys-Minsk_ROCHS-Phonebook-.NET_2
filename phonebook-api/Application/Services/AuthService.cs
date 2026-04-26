using BCrypt.Net;
using phonebook_api.Application.DTOs.Auth;
using phonebook_api.Application.Exceptions;
using phonebook_api.Application.Interfaces;
using phonebook_api.Domain.Entities;

namespace phonebook_api.Application.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IJwtService _jwtService;

        public AuthService(IUserRepository userRepo, IJwtService jwtService)
        {
            _userRepo = userRepo;
            _jwtService = jwtService;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var usernameExists = await _userRepo.GetByUsernameAsync(request.Username);
            if (usernameExists != null)
                throw new BadRequestException("Такой пользователь уже зарегистрирован");

            var emailExists = await _userRepo.GetByEmailAsync(request.Email);
            if (emailExists != null)
                throw new BadRequestException("Такая почта уже зарегистрирована");

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Enabled = true,
                RoleId = 2
            };

            await _userRepo.CreateAsync(user);

            return new AuthResponse
            {
                Token = null,
                Username = user.Username,
                Email = user.Email,
                Role = "USER"
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepo.GetByUsernameAsync(request.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                throw new BadRequestException("Неверное имя пользователя или пароль");

            if (!user.Enabled)
                throw new ForbiddenException("Пользователь отключен");

            var roleName = user.Role?.Name ?? "USER";
            var token = _jwtService.GenerateToken(user.Id, user.Username, roleName);

            return new AuthResponse
            {
                Token = token,
                Username = user.Username,
                Email = user.Email,
                Role = roleName
            };
        }
    }
}

/*
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using phonebook_api.Application.DTOs.Auth;
using phonebook_api.Infrastructure.Data;
using phonebook_api.Domain.Entities;

namespace phonebook_api.Application.Services

{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthService(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var usernameExists = await _context.Users.AnyAsync(u => u.Username == request.Username);
            if (usernameExists)
                throw new InvalidOperationException("Такой пользователь уже зарегистрирован");

            var emailExists = await _context.Users.AnyAsync(u => u.Email == request.Email);
            if (emailExists)
                throw new InvalidOperationException("Такая почта уже зарегистрирована");

            var userRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "USER");
            if (userRole == null)
                throw new InvalidOperationException("Роль USER не найдена в БД");

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Enabled = true,
                RoleId = userRole.Id
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new AuthResponse
            {
                Token = null,
                Username = user.Username,
                Email = user.Email,
                Role = userRole.Name
            };
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                throw new InvalidOperationException("Неверное имя пользователя или пароль");

            var roleName = user.Role?.Name ?? "USER";
            var token = _jwtService.GenerateToken(user.Username, roleName);

            return new AuthResponse
            {
                Token = token,
                Username = user.Username,
                Email = user.Email,
                Role = roleName
            };
        }
    }
}
*/