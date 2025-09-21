using FinalBank.Context;
using FinalBank.Models;
using Microsoft.EntityFrameworkCore;
using FinalBank.Services.Abstract;
namespace FinalBank.Services
{
    public class CardService : ICardService
    {
        private readonly BankDbContext _context;
        private readonly IAuditService _auditService;
        private readonly IEmailService _emailService;

        public CardService(BankDbContext context, IAuditService auditService, IEmailService emailService)
        {
            _context = context;
            _auditService = auditService;
            _emailService = emailService;
        }

        public async Task<Card> CreateCard(Card card)
        {
            var user = await _context.Users.FindAsync(card.UserId);
            if (user == null)
                throw new Exception("User not found");

            var account = await _context.Accounts.FindAsync(card.AccountId);
            if (account == null)
                throw new Exception("Account not found");

            card.CardNumber = GenerateCardNumber();
            card.ExpiryDate = DateTime.Now.AddYears(3);
            card.IsActive = true;
            card.CVV = GenerateCVV();
            card.DailyLimit = 1000;

            _context.Cards.Add(card);
            await _context.SaveChangesAsync();

            await _auditService.LogAction("Create", "Cards", card.UserId,
                null, $"CardNumber: {card.CardNumber}, Type: {card.CardType}");

            await _emailService.SendOTPEmail(user.Email,
                $"Yeni kartınız yaradıldı: {card.CardNumber}");

            return card;
        }

        public async Task<Card> GetCardById(int id)
        {
            return await _context.Cards
                .Include(c => c.User)
                .Include(c => c.Account)
                .FirstOrDefaultAsync(c => c.CardId == id);
        }

        public async Task<Card> GetCardByNumber(string cardNumber)
        {
            return await _context.Cards
                .Include(c => c.User)
                .Include(c => c.Account)
                .FirstOrDefaultAsync(c => c.CardNumber == cardNumber);
        }

        public async Task<IEnumerable<Card>> GetAllCards()
        {
            return await _context.Cards
                .Include(c => c.User)
                .Include(c => c.Account)
                .OrderByDescending(c => c.ExpiryDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Card>> GetUserCards(int userId)
        {
            return await _context.Cards
                .Include(c => c.Account)
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.ExpiryDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Card>> GetAccountCards(int accountId)
        {
            return await _context.Cards
                .Include(c => c.User)
                .Where(c => c.AccountId == accountId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Card>> GetActiveCards()
        {
            return await _context.Cards
                .Include(c => c.User)
                .Where(c => c.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Card>> GetBlockedCards()
        {
            return await _context.Cards
                .Include(c => c.User)
                .Where(c => !c.IsActive)
                .ToListAsync();
        }

        public async Task<bool> UpdateCard(Card card)
        {
            _context.Cards.Update(card);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Update", "Cards", card.UserId,
                    "Card updated", $"CardID: {card.CardId}");
            }

            return result;
        }

        public async Task<bool> DeleteCard(int id)
        {
            var card = await _context.Cards.FindAsync(id);
            if (card == null) return false;

            _context.Cards.Remove(card);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Delete", "Cards", card.UserId,
                    $"CardNumber: {card.CardNumber}", null);
            }

            return result;
        }

        public async Task<bool> BlockCard(int cardId)
        {
            var card = await _context.Cards
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CardId == cardId);

            if (card == null) return false;

            card.IsActive = false;
            _context.Cards.Update(card);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Block", "Cards", card.UserId,
                    "Card was active", $"Card {card.CardNumber} blocked");

                await _emailService.SendOTPEmail(card.User.Email,
                    $"Kartınız bloklanıb: {card.CardNumber}");
            }

            return result;
        }

        public async Task<bool> UnblockCard(int cardId)
        {
            var card = await _context.Cards
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CardId == cardId);

            if (card == null) return false;

            card.IsActive = true;
            _context.Cards.Update(card);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Unblock", "Cards", card.UserId,
                    "Card was blocked", $"Card {card.CardNumber} unblocked");

                await _emailService.SendOTPEmail(card.User.Email,
                    $"Kartınız aktivləşdirildi: {card.CardNumber}");
            }

            return result;
        }

        public async Task<bool> ChangeCardPin(int cardId, string newPin)
        {
            var card = await _context.Cards.FindAsync(cardId);
            if (card == null) return false;

            card.CVV = newPin;
            _context.Cards.Update(card);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("ChangePIN", "Cards", card.UserId,
                    "PIN changed", $"CardID: {card.CardId}");
            }

            return result;
        }

        public async Task<bool> ValidateCard(string cardNumber, string cvv, DateTime expiryDate)
        {
            var card = await _context.Cards
                .FirstOrDefaultAsync(c => c.CardNumber == cardNumber &&
                                        c.CVV == cvv &&
                                        c.ExpiryDate > DateTime.Now &&
                                        c.IsActive);

            return card != null;
        }

        public async Task<bool> ProcessCardPayment(string cardNumber, decimal amount, string merchant)
        {
            var card = await _context.Cards
                .Include(c => c.Account)
                .FirstOrDefaultAsync(c => c.CardNumber == cardNumber);

            if (card == null || !card.IsActive || card.ExpiryDate < DateTime.Now)
                return false;

            if (!await ValidateDailyLimit(card.CardId, amount))
                return false;

            if (card.Account.Balance < amount)
                return false;

            card.Account.Balance -= amount;

            var transaction = new Transaction
            {
                Amount = amount,
                TransactionDate = DateTime.Now,
                TransactionType = "Card Payment",
                Description = $"Card payment to {merchant}",
                Status = "Completed",
                FromAccountId = card.AccountId
            };

            _context.Transactions.Add(transaction);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("CardPayment", "Cards", card.UserId,
                    $"Old Balance: {card.Account.Balance + amount:C}",
                    $"New Balance: {card.Account.Balance:C}");

                await _emailService.SendTransactionAlert(card.User.Email,
                    $"Kart ödənişi: {amount:C} - {merchant}");
            }

            return result;
        }

        public async Task<decimal> GetCardBalance(string cardNumber)
        {
            var card = await _context.Cards
                .Include(c => c.Account)
                .FirstOrDefaultAsync(c => c.CardNumber == cardNumber);

            return card?.Account?.Balance ?? 0;
        }

        public async Task<bool> SetCardDailyLimit(int cardId, decimal dailyLimit)
        {
            var card = await _context.Cards.FindAsync(cardId);
            if (card == null) return false;

            card.DailyLimit = dailyLimit;
            _context.Cards.Update(card);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ValidateDailyLimit(int cardId, decimal amount)
        {
            var card = await _context.Cards.FindAsync(cardId);
            if (card == null) return false;

            return amount <= card.DailyLimit;
        }

        public async Task<bool> ReportCardLost(int cardId)
        {
            var card = await _context.Cards
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CardId == cardId);

            if (card == null) return false;

            card.IsActive = false;
            _context.Cards.Update(card);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("ReportLost", "Cards", card.UserId,
                    "Card reported lost", $"Card {card.CardNumber}");

                await _emailService.SendOTPEmail(card.User.Email,
                    $"Kartınız itirildiyi kimi qeyd edildi: {card.CardNumber}");
            }

            return result;
        }

        public async Task<bool> ReportCardStolen(int cardId)
        {
            var card = await _context.Cards
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CardId == cardId);

            if (card == null) return false;

            card.IsActive = false;
            _context.Cards.Update(card);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("ReportStolen", "Cards", card.UserId,
                    "Card reported stolen", $"Card {card.CardNumber}");
                await _emailService.SendOTPEmail(card.User.Email,
                    $"Kartınız oğurlandığı kimi qeyd edildi: {card.CardNumber}. Zəhmət olmasa dərhal bankla əlaqə saxlayın.");
            }

            return result;
        }

        private string GenerateCardNumber()
        {
            var random = new Random();
            string prefix = "4";
            string cardNumber = prefix;

            for (int i = 0; i < 15; i++)
            {
                cardNumber += random.Next(0, 10).ToString();
            }

            return cardNumber;
        }

        private string GenerateCVV()
        {
            var random = new Random();
            return random.Next(100, 1000).ToString();
        }

        public async Task<bool> ReplaceCard(int cardId)
        {
            var oldCard = await _context.Cards
                .Include(c => c.User)
                .Include(c => c.Account)
                .FirstOrDefaultAsync(c => c.CardId == cardId);

            if (oldCard == null) return false;

            var newCard = new Card
            {
                UserId = oldCard.UserId,
                AccountId = oldCard.AccountId,
                CardHolderName = oldCard.CardHolderName,
                CardType = oldCard.CardType,
                IsActive = true,
                DailyLimit = oldCard.DailyLimit
            };

            newCard.CardNumber = GenerateCardNumber();
            newCard.ExpiryDate = DateTime.Now.AddYears(3);
            newCard.CVV = GenerateCVV();

            oldCard.IsActive = false;

            _context.Cards.Add(newCard);
            _context.Cards.Update(oldCard);

            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("Replace", "Cards", oldCard.UserId,
                    $"Old Card: {oldCard.CardNumber}", $"New Card: {newCard.CardNumber}");

                await _emailService.SendOTPEmail(oldCard.User.Email,
                    $"Yeni kartınız yaradıldı: {newCard.CardNumber}. Köhnə kart: {oldCard.CardNumber} deaktiv edildi.");
            }

            return result;
        }

        public async Task<bool> UpdateCardHolderName(int cardId, string newHolderName)
        {
            var card = await _context.Cards.FindAsync(cardId);
            if (card == null) return false;

            string oldName = card.CardHolderName;
            card.CardHolderName = newHolderName;

            _context.Cards.Update(card);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("UpdateName", "Cards", card.UserId,
                    $"Old Name: {oldName}", $"New Name: {newHolderName}");
            }

            return result;
        }

        public async Task<bool> ExtendCardValidity(int cardId, int additionalYears)
        {
            var card = await _context.Cards.FindAsync(cardId);
            if (card == null) return false;

            DateTime oldExpiry = card.ExpiryDate;
            card.ExpiryDate = card.ExpiryDate.AddYears(additionalYears);

            _context.Cards.Update(card);
            var result = await _context.SaveChangesAsync() > 0;

            if (result)
            {
                await _auditService.LogAction("ExtendValidity", "Cards", card.UserId,
                    $"Old Expiry: {oldExpiry:yyyy-MM}", $"New Expiry: {card.ExpiryDate:yyyy-MM}");
            }

            return result;
        }

        public async Task<decimal> GetTotalSpentToday(int cardId)
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var transactions = await _context.Transactions
                .Where(t => t.FromAccount.Cards.Any(c => c.CardId == cardId) &&
                           t.TransactionDate >= today &&
                           t.TransactionDate < tomorrow &&
                           t.TransactionType == "Card Payment")
                .ToListAsync();

            return transactions.Sum(t => t.Amount);
        }

        public async Task<IEnumerable<Transaction>> GetCardTransactions(int cardId, DateTime startDate, DateTime endDate)
        {
            return await _context.Transactions
                .Where(t => t.FromAccount.Cards.Any(c => c.CardId == cardId) &&
                           t.TransactionDate >= startDate &&
                           t.TransactionDate <= endDate)
                .OrderByDescending(t => t.TransactionDate)
                .ToListAsync();
        }

        public async Task<bool> SetCardInternationalUsage(int cardId, bool allowInternational)
        {
            var card = await _context.Cards.FindAsync(cardId);
            if (card == null) return false;

            await _auditService.LogAction("InternationalUsage", "Cards", card.UserId,
                $"International usage: {!allowInternational}",
                $"International usage: {allowInternational}");

            return true;
        }

        public async Task<bool> SetCardContactlessEnabled(int cardId, bool enableContactless)
        {
            var card = await _context.Cards.FindAsync(cardId);
            if (card == null) return false;

            await _auditService.LogAction("Contactless", "Cards", card.UserId,
                $"Contactless: {!enableContactless}",
                $"Contactless: {enableContactless}");

            return true;
        }

        public async Task<bool> SetCardOnlineTransactions(int cardId, bool allowOnline)
        {
            var card = await _context.Cards.FindAsync(cardId);
            if (card == null) return false;

            await _auditService.LogAction("OnlineTransactions", "Cards", card.UserId,
                $"Online transactions: {!allowOnline}",
                $"Online transactions: {allowOnline}");

            return true;
        }
    }
}
        
