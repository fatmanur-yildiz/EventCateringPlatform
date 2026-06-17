namespace Catering.Mvc.Services
{
    public interface ILoggingService
    {
        Task LogAsync(
            string logType,
            string message,
            string? userId = null,
            string? userEmail = null,
            string? relatedEntityType = null,
            int? relatedEntityId = null);
    }
}