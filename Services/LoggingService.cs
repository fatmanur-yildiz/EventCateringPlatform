using Catering.Mvc.Data;
using Catering.Mvc.Models;

namespace Catering.Mvc.Services
{
    public class LoggingService : ILoggingService
    {
        private readonly ApplicationDbContext _context;

        public LoggingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(
            string logType,
            string message,
            string? userId = null,
            string? userEmail = null,
            string? relatedEntityType = null,
            int? relatedEntityId = null)
        {
            var log = new SystemLog
            {
                LogType = logType,
                Message = message,
                UserId = userId,
                UserEmail = userEmail,
                RelatedEntityType = relatedEntityType,
                RelatedEntityId = relatedEntityId,
                CreatedAt = DateTime.Now,
                IsDeleted = false,
                DeletedAt = null
            };

            _context.SystemLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}