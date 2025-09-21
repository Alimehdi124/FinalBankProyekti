using FinalBank.Context;
using FinalBank.Models;
using FinalBank.Services.Abstract;
using BankManagementSystem.Utilities;
using Microsoft.EntityFrameworkCore;

namespace FinalBank.Services
{
    public class UserService : IUserService
    {
        private readonly BankDbContext _context;
        private readonly IEmailService _emailService;

        public UserService(BankDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<User> Register(User user, string password)
        {
            if (await _context.Users.AnyAsync(u => u.Username == user.Username))
                throw new Exception("İstifadəçi adı artıq mövcuddur");

            if (await _context.Users.AnyAsync(u => u.Email == user.Email))
                throw new Exception("E-poçt ünvanı artıq mövcuddur");

            user.PasswordHash = PasswordHasher.HashPassword(password);
            user.OTP = PasswordHasher.GenerateOTP();
            user.OTPExpiry = DateTime.Now.AddMinutes(30);
            user.IsEmailVerified = false;
            user.RegistrationDate = DateTime.Now;
            user.LastLoginDate = DateTime.Now;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _emailService.SendOTPEmail(user.Email, user.OTP);
            await _emailService.SendWelcomeEmail(user.Email, user.Name);

            return user;
        }

        public async Task<User> Login(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null || !PasswordHasher.VerifyPassword(password, user.PasswordHash))
                throw new Exception("Invalid username or password");

            if (!user.IsEmailVerified)
                throw new Exception("Email not verified");

            user.LastLoginDate = DateTime.Now;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<bool> ForgotPassword(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return true;

            user.OTP = PasswordHasher.GenerateOTP();
            user.OTPExpiry = DateTime.Now.AddMinutes(30);

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            await _emailService.SendOTPEmail(user.Email, user.OTP);

            return true;
        }

        public async Task<bool> ResetPassword(string email, string otp, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || user.OTP != otp || user.OTPExpiry < DateTime.Now)
                return false;

            user.PasswordHash = PasswordHasher.HashPassword(newPassword);
            user.OTP = null;
            user.OTPExpiry = null;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            await _emailService.SendPasswordChangedEmail(user.Email);

            return true;
        }

        public async Task<bool> VerifyEmail(string email, string otp)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || user.OTP != otp || user.OTPExpiry < DateTime.Now)
                return false;

            user.IsEmailVerified = true;
            user.OTP = null;
            user.OTPExpiry = null;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<User> GetUserById(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> GetUserByEmail(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> GetUserByUsername(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<bool> UpdateUser(User user)
        {
            _context.Users.Update(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ChangePassword(int userId, string currentPassword, string newPassword)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null || !PasswordHasher.VerifyPassword(currentPassword, user.PasswordHash))
                return false;

            user.PasswordHash = PasswordHasher.HashPassword(newPassword);
            _context.Users.Update(user);

            await _emailService.SendPasswordChangedEmail(user.Email);

            return await _context.SaveChangesAsync() > 0;
        }
    }
}