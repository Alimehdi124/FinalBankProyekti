using FinalBank.Context;
using FinalBank.Models;
using FinalBank.Services.Abstract;
using Microsoft.EntityFrameworkCore;
namespace FinalBank.Services
{
    public class AccountService : IAccountService
    {
        private readonly BankDbContext _context;
        private readonly IAuditService _auditService;

        public AccountService(BankDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<Account> CreateAccount(Account account)
        {
            account.AccountNumber = GenerateAccountNumber();
            account.OpeningDate = DateTime.Now;
            account.IsActive = true;

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            await _auditService.LogAction("Create", "Accounts", account.UserId, null,
                $"AccountNumber: {account.AccountNumber}, Balance: {account.Balance}");

            return account;
        }

        public async Task<Account> GetAccountById(int id)
        {
            return await _context.Accounts
                .Include(a => a.User)
                .Include(a => a.Branch)
                .FirstOrDefaultAsync(a => a.AccountId == id);
        }

        public async Task<Account> GetAccountByNumber(string accountNumber)
        {
            return await _context.Accounts
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
        }

        public async Task<IEnumerable<Account>> GetAllAccounts()
        {
            return await _context.Accounts
                .Include(a => a.User)
                .Include(a => a.Branch)
                .ToListAsync();
        }

        public async Task<IEnumerable<Account>> GetUserAccounts(int userId)
        {
            return await _context.Accounts
                .Include(a => a.Branch)
                .Where(a => a.UserId == userId)
                .ToListAsync();
        }

        public async Task<bool> UpdateAccount(Account account)
        {
            _context.Accounts.Update(account);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Update", "Accounts", account.UserId,
                    "Account updated", $"AccountNumber: {account.AccountNumber}");
            }

            return result;
        }

        public async Task<bool> DeleteAccount(int id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account == null) return false;

            _context.Accounts.Remove(account);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Delete", "Accounts", account.UserId,
                    $"AccountNumber: {account.AccountNumber}", null);
            }

            return result;
        }

        public async Task<bool> Deposit(int accountId, decimal amount)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null) return false;

            account.Balance += amount;

            var transaction = new Transaction
            {
                Amount = amount,
                TransactionDate = DateTime.Now,
                TransactionType = "Deposit",
                Description = $"Deposit to account {account.AccountNumber}",
                Status = "Completed",
                FromAccountId = accountId
            };

            _context.Transactions.Add(transaction);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Deposit", "Accounts", account.UserId,
                    $"Old Balance: {account.Balance - amount}", $"New Balance: {account.Balance}");
            }

            return result;
        }

        public async Task<bool> Withdraw(int accountId, decimal amount)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null || account.Balance < amount) return false;

            account.Balance -= amount;

            var transaction = new Transaction
            {
                Amount = amount,
                TransactionDate = DateTime.Now,
                TransactionType = "Withdrawal",
                Description = $"Withdrawal from account {account.AccountNumber}",
                Status = "Completed",
                FromAccountId = accountId
            };

            _context.Transactions.Add(transaction);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Withdraw", "Accounts", account.UserId,
                    $"Old Balance: {account.Balance + amount}", $"New Balance: {account.Balance}");
            }

            return result;
        }

        public async Task<bool> Transfer(int fromAccountId, int toAccountId, decimal amount)
        {
            var fromAccount = await _context.Accounts.FindAsync(fromAccountId);
            var toAccount = await _context.Accounts.FindAsync(toAccountId);

            if (fromAccount == null || toAccount == null || fromAccount.Balance < amount)
                return false;

            fromAccount.Balance -= amount;
            toAccount.Balance += amount;

            var transaction = new Transaction
            {
                Amount = amount,
                TransactionDate = DateTime.Now,
                TransactionType = "Transfer",
                Description = $"Transfer from {fromAccount.AccountNumber} to {toAccount.AccountNumber}",
                Status = "Completed",
                FromAccountId = fromAccountId,
                ToAccountId = toAccountId
            };

            _context.Transactions.Add(transaction);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Transfer", "Accounts", fromAccount.UserId,
                    $"From: {fromAccount.AccountNumber}, To: {toAccount.AccountNumber}, Amount: {amount}");
            }

            return result;
        }

        public async Task<decimal> GetAccountBalance(int accountId)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            return account?.Balance ?? 0;
        }

        public async Task<bool> BlockAccount(int accountId)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null) return false;

            account.IsActive = false;
            _context.Accounts.Update(account);

            await _auditService.LogAction("Block", "Accounts", account.UserId,
                "Account was active", "Account blocked");

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> UnblockAccount(int accountId)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null) return false;

            account.IsActive = true;
            _context.Accounts.Update(account);

            await _auditService.LogAction("Unblock", "Accounts", account.UserId,
                "Account was blocked", "Account unblocked");

            return await _context.SaveChangesAsync() > 0;
        }

        private string GenerateAccountNumber()
        {
            var random = new Random();
            return $"AZ{random.Next(10000000, 99999999)}";
        }
    }
}