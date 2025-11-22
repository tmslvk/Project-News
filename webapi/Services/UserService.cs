using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Runtime.ExceptionServices;
using webapi.DTO;
using webapi.Model;

namespace webapi.Services
{
    public class UserService
    {
        ApplicationContext db;
        private readonly IMemoryCache _memoryCache;

        public UserService(ApplicationContext context, IMemoryCache memoryCache)
        {
            this.db = context;
            this._memoryCache = memoryCache;
        }

        public async Task<User> Add(UserRegDTO userDTO)
        {
            var passwordError = ValidatePassword(userDTO.Password);
            if (passwordError != null)
                throw new Exception(passwordError);

            var user = new User()
            {
                Lastname = userDTO.Lastname,
                Firstname = userDTO.Firstname,
                Email = userDTO.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(userDTO.Password),
                Username = userDTO.Username
            };
            await db.AddAsync(user);
            await db.SaveChangesAsync();

            return user;
        }

        public async Task<User?> Login(UserLogDTO loginDto)
        {
            User? user = await db.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email || u.Username == loginDto.Username);
            if (user == null)
            {
                return null;
            }
            bool verified = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password);
            if (!verified)
            {
                return null;
            }
            db.Entry(user);
            return user;
        }

        public async Task<User?> GetOne(int id)
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user != null)
                db.Entry(user);
            return user;
        }
        public async Task<User?> GetByUsername(string username)
        {
            return await db.Users.FirstOrDefaultAsync(u=>u.Username == username);
        }

        public async Task<bool> CheckUsername(string username)
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username);
            return user != null;
        }
        public async Task<bool> CheckEmail(string email)
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
            return user != null;
        }

        public async Task<(bool success, string? error)> ChangePassword(int id, ChangePasswordDTO request)
        {
            var user = GetOne(id).Result;
            if (user == null) 
                return (false, "User not found");

            bool isMatch = BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.Password);
            if (!isMatch) 
                return (false, "Current password is incorrect");

            var validationError = ValidatePassword(request.NewPassword);
            if(validationError != null)
                return (false, validationError);

            user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            await db.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool success, string? error)> ChangeUsername(int id, ChangeUsernameDTO request)
        {
            var user = GetOne(id).Result;
            if (user == null)
                return (false, "User not found");

            var validationError = ValidateUsername(request.NewUsername);
            if(validationError != null) 
                return (false, validationError);

            user.Username = request.NewUsername;

            await db.SaveChangesAsync();
            return (true, null);
        }

        private string? ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Password is required";

            if (password.Length < 8)
                return "Password must be at least 8 characters long";

            if (!password.Any(char.IsUpper))
                return "Password must contain at least one uppercase letter";

            if (!password.Any(char.IsLower))
                return "Password must contain at least one lowercase letter";

            if (!password.Any(char.IsDigit))
                return "Password must contain at least one digit";

            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                return "Password must contain at least one special character";

            return null;
        }


        private string? ValidateUsername(string username)
        {
            if (username.Length < 3)
                return "Username must be at least 3 characters long";
            if (username.Length > 20)
                return "Username length must be below 20 characters long";
            return null;
        }
    }
}
