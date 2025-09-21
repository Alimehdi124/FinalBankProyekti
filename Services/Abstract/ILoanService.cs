using FinalBank.Models;
namespace FinalBank.Services.Abstract
{
    public interface ILoanService
    {
        Task<Loan> CreateLoan(Loan loan);
        Task<Loan> GetLoanById(int id);
        Task<IEnumerable<Loan>> GetAllLoans();
        Task<IEnumerable<Loan>> GetUserLoans(int userId);
        Task<IEnumerable<Loan>> GetActiveLoans();
        Task<IEnumerable<Loan>> GetPendingLoans();
        Task<IEnumerable<Loan>> GetApprovedLoans();
        Task<IEnumerable<Loan>> GetRejectedLoans();
        Task<bool> UpdateLoan(Loan loan);
        Task<bool> DeleteLoan(int id);
        Task<bool> ApproveLoan(int loanId, int approvedByUserId);
        Task<bool> RejectLoan(int loanId, int rejectedByUserId, string rejectionReason);
        Task<bool> MakeLoanPayment(int loanId, decimal amount);
        Task<decimal> CalculateMonthlyPayment(decimal loanAmount, decimal interestRate, int termMonths);
        Task<decimal> CalculateTotalInterest(decimal loanAmount, decimal interestRate, int termMonths);
        Task<decimal> GetRemainingBalance(int loanId);
        Task<bool> CheckLoanEligibility(int userId, decimal requestedAmount);
        Task<decimal> GetMaximumEligibleAmount(int userId);
    }
}