using FinalBank.Context;
using FinalBank.Models;
using FinalBank.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace FinalBank.Services
{
    public class LoanService : ILoanService
    {
        private readonly BankDbContext _context;
        private readonly IAuditService _auditService;
        private readonly IEmailService _emailService;

        public LoanService(BankDbContext context, IAuditService auditService, IEmailService emailService)
        {
            _context = context;
            _auditService = auditService;
            _emailService = emailService;
        }

        public async Task<Loan> CreateLoan(Loan loan)
        {
            var user = await _context.Users.FindAsync(loan.UserId);
            if (user == null)
                throw new Exception("User not found");

            var account = await _context.Accounts.FindAsync(loan.AccountId);
            if (account == null)
                throw new Exception("Account not found");

            loan.StartDate = DateTime.Now;
            loan.Status = "Pending";
            loan.RemainingBalance = loan.LoanAmount;
            loan.InterestRate = CalculateInterestRate(loan.LoanType, loan.LoanAmount, loan.TermMonths);

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();

            await _auditService.LogAction("Create", "Loans", loan.UserId, 
                null, $"LoanType: {loan.LoanType}, Amount: {loan.LoanAmount:C}");

            return loan;
        }

        public async Task<Loan> GetLoanById(int id)
        {
            return await _context.Loans
                .Include(l => l.User)
                .Include(l => l.Account)
                .FirstOrDefaultAsync(l => l.LoanId == id);
        }

        public async Task<IEnumerable<Loan>> GetAllLoans()
        {
            return await _context.Loans
                .Include(l => l.User)
                .Include(l => l.Account)
                .OrderByDescending(l => l.StartDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetUserLoans(int userId)
        {
            return await _context.Loans
                .Include(l => l.Account)
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.StartDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetActiveLoans()
        {
            return await _context.Loans
                .Include(l => l.User)
                .Where(l => l.Status == "Active" && l.RemainingBalance > 0)
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetPendingLoans()
        {
            return await _context.Loans
                .Include(l => l.User)
                .Where(l => l.Status == "Pending")
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetApprovedLoans()
        {
            return await _context.Loans
                .Include(l => l.User)
                .Where(l => l.Status == "Approved" || l.Status == "Active")
                .ToListAsync();
        }

        public async Task<IEnumerable<Loan>> GetRejectedLoans()
        {
            return await _context.Loans
                .Include(l => l.User)
                .Where(l => l.Status == "Rejected")
                .ToListAsync();
        }

        public async Task<bool> UpdateLoan(Loan loan)
        {
            _context.Loans.Update(loan);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Update", "Loans", loan.UserId, 
                    "Loan updated", $"LoanID: {loan.LoanId}");
            }

            return result;
        }

        public async Task<bool> DeleteLoan(int id)
        {
            var loan = await _context.Loans.FindAsync(id);
            if (loan == null) return false;

            _context.Loans.Remove(loan);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Delete", "Loans", loan.UserId, 
                    $"LoanID: {loan.LoanId}, Amount: {loan.LoanAmount:C}", null);
            }

            return result;
        }

        public async Task<bool> ApproveLoan(int loanId, int approvedByUserId)
        {
            var loan = await _context.Loans
                .Include(l => l.User)
                .Include(l => l.Account)
                .FirstOrDefaultAsync(l => l.LoanId == loanId);

            if (loan == null) return false;

            loan.Status = "Active";
            loan.ApprovalDate = DateTime.Now;
            loan.ApprovedByUserId = approvedByUserId;

            loan.Account.Balance += loan.LoanAmount;

            _context.Loans.Update(loan);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Approve", "Loans", approvedByUserId, 
                    "Loan was pending", $"LoanID: {loan.LoanId} approved");

                var loanDetails = $@"
Loan Amount: {loan.LoanAmount:C}
Interest Rate: {loan.InterestRate}%
Term: {loan.TermMonths} months
Monthly Payment: {CalculateMonthlyPayment(loan.LoanAmount, loan.InterestRate, loan.TermMonths):C}";

                await _emailService.SendLoanApprovalEmail(loan.User.Email, loanDetails);
            }

            return result;
        }

        public async Task<bool> RejectLoan(int loanId, int rejectedByUserId, string rejectionReason)
        {
            var loan = await _context.Loans
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.LoanId == loanId);

            if (loan == null) return false;

            loan.Status = "Rejected";
            loan.RejectionDate = DateTime.Now;
            loan.RejectedByUserId = rejectedByUserId;
            loan.RejectionReason = rejectionReason;

            _context.Loans.Update(loan);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Reject", "Loans", rejectedByUserId, 
                    "Loan was pending", $"LoanID: {loan.LoanId} rejected: {rejectionReason}");
            }

            return result;
        }

        public async Task<bool> MakeLoanPayment(int loanId, decimal amount)
        {
            var loan = await _context.Loans
                .Include(l => l.Account)
                .FirstOrDefaultAsync(l => l.LoanId == loanId);

            if (loan == null || amount <= 0) return false;

            if (loan.Account.Balance < amount)
                return false;

            decimal monthlyInterest = loan.RemainingBalance * (loan.InterestRate / 100) / 12;
            decimal principalPayment = amount - monthlyInterest;

            if (principalPayment < 0)
            {
                loan.RemainingBalance -= (amount - monthlyInterest);
            }
            else
            {
                loan.RemainingBalance -= principalPayment;
            }

            loan.Account.Balance -= amount;

            var transaction = new Transaction
            {
                Amount = amount,
                TransactionDate = DateTime.Now,
                TransactionType = "Loan Payment",
                Description = $"Loan payment for Loan ID: {loan.LoanId}",
                Status = "Completed",
                FromAccountId = loan.AccountId
            };

            _context.Transactions.Add(transaction);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Payment", "Loans", loan.UserId, 
                    $"Old Balance: {loan.RemainingBalance + amount:C}", 
                    $"New Balance: {loan.RemainingBalance:C}");
            }

            return result;
        }

        public async Task<decimal> CalculateMonthlyPayment(decimal loanAmount, decimal interestRate, int termMonths)
        {
            if (interestRate == 0)
                return loanAmount / termMonths;

            decimal monthlyRate = interestRate / 100 / 12;
            decimal factor = (decimal)Math.Pow(1 + (double)monthlyRate, termMonths);
            return loanAmount * monthlyRate * factor / (factor - 1);
        }

        public async Task<decimal> CalculateTotalInterest(decimal loanAmount, decimal interestRate, int termMonths)
        {
            decimal monthlyPayment = await CalculateMonthlyPayment(loanAmount, interestRate, termMonths);
            return (monthlyPayment * termMonths) - loanAmount;
        }

        public async Task<decimal> GetRemainingBalance(int loanId)
        {
            var loan = await _context.Loans.FindAsync(loanId);
            return loan?.RemainingBalance ?? 0;
        }

        public async Task<bool> CheckLoanEligibility(int userId, decimal requestedAmount)
        {
            var user = await _context.Users
                .Include(u => u.Accounts)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return false;

            decimal totalBalance = user.Accounts.Sum(a => a.Balance);
            decimal maxEligibleAmount = totalBalance * 3;

            return requestedAmount <= maxEligibleAmount;
        }

        public async Task<decimal> GetMaximumEligibleAmount(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Accounts)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return 0;

            decimal totalBalance = user.Accounts.Sum(a => a.Balance);
            return totalBalance * 3;
        }

        private decimal CalculateInterestRate(string loanType, decimal loanAmount, int termMonths)
        {
            decimal baseRate = loanType.ToLower() switch
            {
                "mortgage" => 4.5m,
                "auto" => 6.0m,
                "personal" => 8.0m,
                "business" => 7.5m,
                _ => 10.0m
            };

            if (loanAmount > 50000) baseRate -= 1.0m;
            else if (loanAmount > 20000) baseRate -= 0.5m;

            if (termMonths > 60) baseRate += 1.0m;
            else if (termMonths > 36) baseRate += 0.5m;

            return Math.Max(baseRate, 3.0m);
        }
    }
}