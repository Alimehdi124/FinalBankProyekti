using FinalBank.Models;
namespace FinalBank.Services.Abstract
{
    public interface IUserService
    {
        Task<User> Register(User user, string password);
        Task<User> Login(string username, string password);
        Task<bool> ForgotPassword(string email);
        Task<bool> ResetPassword(string email, string otp, string newPassword);
        Task<bool> VerifyEmail(string email, string otp);
        Task<User> GetUserById(int id);
        Task<User> GetUserByEmail(string email);
        Task<User> GetUserByUsername(string username);
        Task<IEnumerable<User>> GetAllUsers();
        Task<bool> UpdateUser(User user);
        Task<bool> DeleteUser(int id);
        Task<bool> ChangePassword(int userId, string currentPassword, string newPassword);
    }
}