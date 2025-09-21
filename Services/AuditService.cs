using FinalBank.Context;
using FinalBank.Models;
using Microsoft.EntityFrameworkCore;
using FinalBank.Services.Abstract;

namespace FinalBank.Services
{
    public class AuditService : IAuditService
    {
        private readonly BankDbContext _context;

        public AuditService(BankDbContext context)
        {
            _context = context;
        }

        public async Task LogAction(string action, string tableName, int userId, string oldValues = null, string newValues = null)
        {
            var auditLog = new AuditLog
            {
                Action = action,
                TableName = tableName,
                UserId = userId,
                OldValues = oldValues,
                NewValues = newValues,
                ActionDate = DateTime.Now
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAuditLogs()
        {
            return await _context.AuditLogs
                .OrderByDescending(a => a.ActionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAuditLogsByUser(int userId)
        {
            return await _context.AuditLogs
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.ActionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAuditLogsByDateRange(DateTime startDate, DateTime endDate)
        {
            return await _context.AuditLogs
                .Where(a => a.ActionDate >= startDate && a.ActionDate <= endDate)
                .OrderByDescending(a => a.ActionDate)
                .ToListAsync();
        }

        public async Task ClearOldLogs(int daysToKeep)
        {
            var cutoffDate = DateTime.Now.AddDays(-daysToKeep);
            var oldLogs = await _context.AuditLogs
                .Where(a => a.ActionDate < cutoffDate)
                .ToListAsync();

            _context.AuditLogs.RemoveRange(oldLogs);
            await _context.SaveChangesAsync();
        }
    }
}