using FinalBank.Models;
namespace FinalBank.Services.Abstract
{
    public interface IAuditService
    {
        Task LogAction(string action, string tableName, int userId, string? oldValues = null, string? newValues = null);
        Task<IEnumerable<AuditLog>> GetAuditLogs();
        Task<IEnumerable<AuditLog>> GetAuditLogsByUser(int userId);
        Task<IEnumerable<AuditLog>> GetAuditLogsByDateRange(DateTime startDate, DateTime endDate);
        Task ClearOldLogs(int daysToKeep);
    }
}