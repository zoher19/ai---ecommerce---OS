using DataLayerPerfume;
using DataLayerPerfume.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BusinessLayerPerfume
{
  
    public class UserDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public enUserRole UserRole { get; set; }

        public UserDto(int userId, string fullName, string email, string? phoneNumber, enUserRole role)
        {
            UserId = userId;
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;
            UserRole = role;
        }
    }
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserDto>> GetAll()
        {
            var users = await _context.Users
                .OrderBy(u => u.UserId)
                .ToListAsync();

            return users.Select(u => GetUserDto(u)).ToList();
        }

        public async Task<UserDto?> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            return GetUserDto(user);
        }

        public async Task<UserDto?> Register(string fullName, string email, string? phoneNumber, string password)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            if (!IsValidEmail(email) || !IsValidPassword(password))
                return null;

            var emailExists = await _context.Users.AnyAsync(u => u.Email == email);
            if (emailExists)
                return null;

            var hasher = new PasswordHasher<User>();

            var newUser = new User
            {
                FullName = fullName,
                Email = email,
                PhoneNumber = phoneNumber,
                Role = enUserRole.Customer
            };

            newUser.PasswordHash = hasher.HashPassword(newUser, password);

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            var newCart = new Cart { UserId = newUser.UserId };
            _context.Carts.Add(newCart);
            await _context.SaveChangesAsync();

            return GetUserDto(newUser);
        }

        public async Task<UserDto?> Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return null;

            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);

            if (result == PasswordVerificationResult.Failed)
                return null;

            return GetUserDto(user);
        }

        private UserDto GetUserDto(User user)
        {
            return new UserDto(user.UserId, user.FullName, user.Email, user.PhoneNumber, user.Role);
        }

        private bool IsValidEmail(string email)
        {
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private bool IsValidPassword(string password)
        {
            return password.Length >= 6;   
        }

        public async Task<UserDto?> UpdateProfile(int userId, string fullName, string? phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return null;

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return null;

            user.FullName = fullName;
            user.PhoneNumber = phoneNumber;

            await _context.SaveChangesAsync();

            return GetUserDto(user);
        }

        public async Task<bool> ChangePassword(int userId, string currentPassword, string newPassword)
        {
            if (!IsValidPassword(newPassword))
                return false;

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            var hasher = new PasswordHasher<User>();
            var verifyResult = hasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword);

            if (verifyResult == PasswordVerificationResult.Failed)
                return false;

            user.PasswordHash = hasher.HashPassword(user, newPassword);
            await _context.SaveChangesAsync();

            return true;
        }
    
    }

}

