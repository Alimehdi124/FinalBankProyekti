using FinalBank.Models;

namespace FinalBank.Services.Abstract
{
    public interface IAccountService
    {
        Task<Account> CreateAccount(Account account);
        Task<Account> GetAccountById(int id);
        Task<Account> GetAccountByNumber(string accountNumber);
        Task<IEnumerable<Account>> GetAllAccounts();
        Task<IEnumerable<Account>> GetUserAccounts(int userId);
        Task<bool> UpdateAccount(Account account);
        Task<bool> DeleteAccount(int id);
        Task<bool> Deposit(int accountId, decimal amount);
        Task<bool> Withdraw(int accountId, decimal amount);
        Task<bool> Transfer(int fromAccountId, int toAccountId, decimal amount);
        Task<decimal> GetAccountBalance(int accountId);
        Task<bool> BlockAccount(int accountId);
        Task<bool> UnblockAccount(int accountId);
    }
}