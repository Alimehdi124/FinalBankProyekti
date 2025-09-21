using FinalBank.Models;
namespace FinalBank.Services.Abstract
{
    public interface ICardService
    {
        Task<Card> CreateCard(Card card);
        Task<Card> GetCardById(int id);
        Task<Card> GetCardByNumber(string cardNumber);
        Task<IEnumerable<Card>> GetAllCards();
        Task<IEnumerable<Card>> GetUserCards(int userId);
        Task<IEnumerable<Card>> GetAccountCards(int accountId);
        Task<IEnumerable<Card>> GetActiveCards();
        Task<IEnumerable<Card>> GetBlockedCards();
        Task<bool> UpdateCard(Card card);
        Task<bool> DeleteCard(int id);
        Task<bool> BlockCard(int cardId);
        Task<bool> UnblockCard(int cardId);
        Task<bool> ChangeCardPin(int cardId, string newPin);
        Task<bool> ValidateCard(string cardNumber, string cvv, DateTime expiryDate);
        Task<bool> ProcessCardPayment(string cardNumber, decimal amount, string merchant);
        Task<decimal> GetCardBalance(string cardNumber);
        Task<bool> SetCardDailyLimit(int cardId, decimal dailyLimit);
        Task<bool> ValidateDailyLimit(int cardId, decimal amount);
        Task<bool> ReportCardLost(int cardId);
        Task<bool> ReportCardStolen(int cardId);
    }
}