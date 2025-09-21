using FinalBank.Models;
namespace FinalBank.Services.Abstract
{
    public interface ITransactionService
    {
        Task<Transaction> GetTransactionById(int id);
        Task<IEnumerable<Transaction>> GetAllTransactions();
        Task<IEnumerable<Transaction>> GetAccountTransactions(int accountId);
        Task<IEnumerable<Transaction>> GetUserTransactions(int userId);
        Task<IEnumerable<Transaction>> GetTransactionsByDateRange(int accountId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<Transaction>> GetTransactionsByType(int accountId, string transactionType);
        Task<decimal> GetTotalDeposits(int accountId, DateTime startDate, DateTime endDate);
        Task<decimal> GetTotalWithdrawals(int accountId, DateTime startDate, DateTime endDate);
    }
}