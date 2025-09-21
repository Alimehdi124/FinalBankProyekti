namespace FinalBank.Services.Abstract
{
    public interface IEmailService
    {
        Task SendOTPEmail(string email, string otp);
        Task SendWelcomeEmail(string email, string name);
        Task SendPasswordChangedEmail(string email);
        Task SendTransactionAlert(string email, string transactionDetails);
        Task SendLoanApprovalEmail(string email, string loanDetails);
        Task SendAccountCreatedEmail(string email, string accountNumber, string accountType);
        Task SendTransferConfirmation(string email, string fromAccount, string toAccount, decimal amount);
    }
}