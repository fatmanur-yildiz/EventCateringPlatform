using Catering.Mvc.Data;
using Catering.Mvc.Models;
using Catering.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Mvc.Controllers
{
    [Authorize]
    public class DocumentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IPdfDocumentService _pdfDocumentService;
        private readonly ILoggingService _loggingService;

        public DocumentController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IPdfDocumentService pdfDocumentService,
            ILoggingService loggingService)
        {
            _context = context;
            _userManager = userManager;
            _pdfDocumentService = pdfDocumentService;
            _loggingService = loggingService;
        }

        public async Task<IActionResult> ReceiptPdf(int id)
        {
            var order = await GetOrderWithDetailsAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            if (!await CanAccessOrderAsync(order))
            {
                return Forbid();
            }

            var pdfBytes = _pdfDocumentService.GenerateReceiptPdf(order);

            await _loggingService.LogAsync(
                logType: "Document",
                message: $"Receipt PDF was generated for Order #{order.Id}.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "Order",
                relatedEntityId: order.Id);

            return File(
                pdfBytes,
                "application/pdf",
                $"Receipt_Order_{order.Id}.pdf");
        }

        public async Task<IActionResult> AgreementPdf(int id)
        {
            var order = await GetOrderWithDetailsAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            if (!await CanAccessOrderAsync(order))
            {
                return Forbid();
            }

            var pdfBytes = _pdfDocumentService.GenerateAgreementPdf(order);

            await _loggingService.LogAsync(
                logType: "Document",
                message: $"Agreement PDF was generated for Order #{order.Id}.",
                userEmail: User.Identity?.Name,
                relatedEntityType: "Order",
                relatedEntityId: order.Id);

            return File(
                pdfBytes,
                "application/pdf",
                $"Agreement_Order_{order.Id}.pdf");
        }

        private async Task<Order?> GetOrderWithDetailsAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.SelectedCustomizations)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.MenuItem)
                        .ThenInclude(m => m.User)
                            .ThenInclude(u => u.CatererProfile)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        private async Task<bool> CanAccessOrderAsync(Order order)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return false;
            }

            if (User.IsInRole("Admin"))
            {
                return true;
            }

            if (User.IsInRole("User") && order.UserId == currentUser.Id)
            {
                return true;
            }

            if (User.IsInRole("Caretaker"))
            {
                return order.OrderItems.Any(oi =>
                    oi.MenuItem != null &&
                    oi.MenuItem.UserId == currentUser.Id);
            }

            return false;
        }
    }
}