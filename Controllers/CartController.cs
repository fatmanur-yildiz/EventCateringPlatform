using System.Text;
using System.Text.Json;
using Catering.Mvc.Data;
using Catering.Mvc.Models;
using Catering.Mvc.Models.ViewModels;
using Catering.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catering.Mvc.Controllers
{
    [Authorize(Roles = "User")]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILoggingService _loggingService;
        private readonly IEmailService _emailService;

        private const string CartSessionKey = "EatopiaCart";
        private const string AgreementAcceptedSessionKey = "EatopiaAgreementAccepted";
        private const string AgreementAcceptedAtSessionKey = "EatopiaAgreementAcceptedAt";

        public CartController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILoggingService loggingService,
            IEmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _loggingService = loggingService;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(AddToCartViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Details", "Menu", new { id = model.MenuItemId });
            }

            var menuItem = await _context.MenuItems
                .Include(m => m.CustomizationGroups)
                    .ThenInclude(g => g.Options)
                .FirstOrDefaultAsync(m => m.Id == model.MenuItemId);

            if (menuItem == null)
            {
                return NotFound();
            }

            var selectedOptionIds = model.SelectedOptionIds
                .Distinct()
                .OrderBy(id => id)
                .ToList();

            var selectedOptions = await _context.CustomizationOptions
                .Include(o => o.CustomizationGroup)
                .Where(o => selectedOptionIds.Contains(o.Id))
                .ToListAsync();

            var selectedCustomizations = selectedOptions.Select(option =>
            {
                int optionQuantity = 1;

                if (option.CustomizationGroup?.GroupType == "Addition")
                {
                    if (model.OptionQuantities.TryGetValue(option.Id, out int requestedQuantity))
                    {
                        optionQuantity = requestedQuantity;
                    }

                    if (optionQuantity < 1)
                    {
                        optionQuantity = 1;
                    }

                    if (option.CustomizationGroup.MaxSelection > 0 &&
                        optionQuantity > option.CustomizationGroup.MaxSelection)
                    {
                        optionQuantity = option.CustomizationGroup.MaxSelection;
                    }
                }

                return new CartCustomizationViewModel
                {
                    CustomizationGroupId = option.CustomizationGroupId,
                    GroupName = option.CustomizationGroup?.GroupName ?? string.Empty,
                    GroupType = option.CustomizationGroup?.GroupType ?? string.Empty,
                    CustomizationOptionId = option.Id,
                    OptionName = option.OptionName,
                    AdditionalPrice = option.AdditionalPrice,
                    Quantity = optionQuantity
                };
            }).ToList();

            var cart = GetCart();

            string selectedSignature = string.Join("|", selectedCustomizations
                .OrderBy(c => c.CustomizationOptionId)
                .Select(c => $"{c.CustomizationOptionId}:{c.Quantity}"));

            var existingItem = cart.Items.FirstOrDefault(item =>
            {
                string itemSignature = string.Join("|", item.SelectedCustomizations
                    .OrderBy(c => c.CustomizationOptionId)
                    .Select(c => $"{c.CustomizationOptionId}:{c.Quantity}"));

                return item.MenuItemId == menuItem.Id && itemSignature == selectedSignature;
            });

            if (existingItem != null)
            {
                existingItem.Quantity += model.Quantity;
            }
            else
            {
                var cartItem = new CartItemViewModel
                {
                    CartItemId = Guid.NewGuid().ToString(),
                    MenuItemId = menuItem.Id,
                    MenuItemName = menuItem.Name,
                    MenuItemImagePath = menuItem.ImagePath,
                    BasePrice = menuItem.Price,
                    Quantity = model.Quantity,
                    SelectedCustomizations = selectedCustomizations
                };

                cart.Items.Enqueue(cartItem);
            }

            SaveCart(cart);
            ClearAgreementApproval();

            TempData["CartSuccess"] = $"{menuItem.Name} added to your event cart.";

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(string cartItemId, int quantity)
        {
            var cart = GetCart();

            var item = cart.Items.FirstOrDefault(i => i.CartItemId == cartItemId);

            if (item == null)
            {
                return NotFound();
            }

            if (quantity <= 0)
            {
                cart.Items = new Queue<CartItemViewModel>(
                    cart.Items.Where(i => i.CartItemId != cartItemId)
                );
            }
            else
            {
                item.Quantity = quantity;
            }

            SaveCart(cart);
            ClearAgreementApproval();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(string cartItemId)
        {
            var cart = GetCart();

            cart.Items = new Queue<CartItemViewModel>(
                cart.Items.Where(i => i.CartItemId != cartItemId)
            );

            SaveCart(cart);
            ClearAgreementApproval();

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartSessionKey);
            ClearAgreementApproval();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Agreement()
        {
            var cart = GetCart();

            if (cart.IsEmpty)
            {
                TempData["CartSuccess"] = "Your event cart is empty. Please add a package before agreement approval.";
                return RedirectToAction("Index");
            }

            var model = new AgreementViewModel
            {
                Cart = cart
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agreement(AgreementViewModel model)
        {
            var cart = GetCart();

            if (cart.IsEmpty)
            {
                TempData["CartSuccess"] = "Your event cart is empty. Please add a package before agreement approval.";
                return RedirectToAction("Index");
            }

            model.Cart = cart;

            if (!model.IsAccepted)
            {
                ModelState.AddModelError(string.Empty, "You must read and approve the catering agreement before payment.");
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var acceptedAt = DateTime.Now;

            HttpContext.Session.SetString(AgreementAcceptedSessionKey, "true");
            HttpContext.Session.SetString(AgreementAcceptedAtSessionKey, acceptedAt.ToString("O"));

            await _loggingService.LogAsync(
                logType: "Agreement",
                message: "Catering agreement was approved before payment.",
                userId: user.Id,
                userEmail: user.Email,
                relatedEntityType: "Agreement");

            return RedirectToAction("Checkout");
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var cart = GetCart();

            if (cart.IsEmpty)
            {
                TempData["CartSuccess"] = "Your event cart is empty. Please add items before checkout.";
                return RedirectToAction("Index");
            }

            if (!IsAgreementAccepted())
            {
                return RedirectToAction("Agreement");
            }

            var model = new PaymentViewModel
            {
                Cart = cart
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(PaymentViewModel model)
        {
            var cart = GetCart();

            if (cart.IsEmpty)
            {
                TempData["CartSuccess"] = "Your event cart is empty. Please add items before checkout.";
                return RedirectToAction("Index");
            }

            if (!IsAgreementAccepted())
            {
                return RedirectToAction("Agreement");
            }

            model.Cart = cart;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var agreementAcceptedAt = GetAgreementAcceptedAt();
            var approvalCode = $"AGR-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

            var order = new Order
            {
                UserId = user.Id,
                TotalPrice = cart.GrandTotal,
                Status = "Completed",
                CreatedAt = DateTime.Now,
                AgreementAccepted = true,
                AgreementAcceptedAt = agreementAcceptedAt,
                AgreementApprovalCode = approvalCode,
                IsDeleted = false,
                DeletedAt = null
            };

            foreach (var cartItem in cart.Items)
            {
                var orderItem = new OrderItem
                {
                    MenuItemId = cartItem.MenuItemId,
                    MenuItemName = cartItem.MenuItemName,
                    MenuItemImagePath = cartItem.MenuItemImagePath,
                    BasePrice = cartItem.BasePrice,
                    Quantity = cartItem.Quantity,
                    UnitTotal = cartItem.UnitTotal,
                    LineTotal = cartItem.LineTotal,
                    IsDeleted = false,
                    DeletedAt = null
                };

                foreach (var customization in cartItem.SelectedCustomizations)
                {
                    var orderCustomization = new OrderItemCustomization
                    {
                        CustomizationGroupId = customization.CustomizationGroupId,
                        CustomizationOptionId = customization.CustomizationOptionId,
                        GroupName = customization.GroupName,
                        GroupType = customization.GroupType,
                        OptionName = customization.OptionName,
                        AdditionalPrice = customization.AdditionalPrice,
                        Quantity = customization.Quantity,
                        IsDeleted = false,
                        DeletedAt = null
                    };

                    orderItem.SelectedCustomizations.Add(orderCustomization);
                }

                order.OrderItems.Add(orderItem);
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            await _loggingService.LogAsync(
                logType: "Order",
                message: $"Order #{order.Id} was created successfully.",
                userId: user.Id,
                userEmail: user.Email,
                relatedEntityType: "Order",
                relatedEntityId: order.Id);

            await _loggingService.LogAsync(
                logType: "Payment",
                message: $"Simulated payment completed successfully for Order #{order.Id}.",
                userId: user.Id,
                userEmail: user.Email,
                relatedEntityType: "Order",
                relatedEntityId: order.Id);

            await _loggingService.LogAsync(
                logType: "Agreement",
                message: $"Agreement approval code {order.AgreementApprovalCode} was stored for Order #{order.Id}.",
                userId: user.Id,
                userEmail: user.Email,
                relatedEntityType: "Order",
                relatedEntityId: order.Id);

            try
            {
                var savedOrder = await _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.SelectedCustomizations)
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.MenuItem)
                            .ThenInclude(m => m.User)
                                .ThenInclude(u => u.CatererProfile)
                    .FirstOrDefaultAsync(o => o.Id == order.Id);

                if (savedOrder != null)
                {
                    var userEmailAddress = savedOrder.User?.Email ?? user.Email;

                    if (!string.IsNullOrWhiteSpace(userEmailAddress))
                    {
                        var userEmailBody = BuildUserOrderEmailBody(savedOrder);

                        await _emailService.SendEmailAsync(
                            userEmailAddress,
                            $"Eatopia Events - Order #{savedOrder.Id} Confirmation",
                            userEmailBody);

                        await _loggingService.LogAsync(
                            logType: "Email",
                            message: $"Order confirmation email was sent to user for Order #{savedOrder.Id}.",
                            userId: user.Id,
                            userEmail: user.Email,
                            relatedEntityType: "Order",
                            relatedEntityId: savedOrder.Id);
                    }

                    var catererGroups = savedOrder.OrderItems
                        .Where(oi => oi.MenuItem?.User != null)
                        .GroupBy(oi => oi.MenuItem!.User!);

                    foreach (var catererGroup in catererGroups)
                    {
                        var catererUser = catererGroup.Key;
                        var catererEmail = catererUser.CatererProfile?.ContactEmail;

                        if (string.IsNullOrWhiteSpace(catererEmail))
                        {
                            catererEmail = catererUser.Email;
                        }

                        if (!string.IsNullOrWhiteSpace(catererEmail))
                        {
                            var catererEmailBody = BuildCatererOrderEmailBody(savedOrder, catererGroup.ToList());

                            await _emailService.SendEmailAsync(
                                catererEmail,
                                $"Eatopia Events - New Catering Order #{savedOrder.Id}",
                                catererEmailBody);

                            await _loggingService.LogAsync(
                                logType: "Email",
                                message: $"New order email was sent to caterer for Order #{savedOrder.Id}.",
                                userId: user.Id,
                                userEmail: user.Email,
                                relatedEntityType: "Order",
                                relatedEntityId: savedOrder.Id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await _loggingService.LogAsync(
                    logType: "Email",
                    message: $"Email sending failed for Order #{order.Id}. Error: {ex.Message}",
                    userId: user.Id,
                    userEmail: user.Email,
                    relatedEntityType: "Order",
                    relatedEntityId: order.Id);
            }

            HttpContext.Session.Remove(CartSessionKey);
            ClearAgreementApproval();

            return RedirectToAction("OrderCompleted", new { id = order.Id });
        }

        [HttpGet]
        public async Task<IActionResult> OrderCompleted(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.SelectedCustomizations)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == user.Id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpGet]
        public async Task<IActionResult> MyOrders()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.SelectedCustomizations)
                .Where(o => o.UserId == user.Id)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        private string BuildUserOrderEmailBody(Order order)
        {
            var body = new StringBuilder();

            body.AppendLine("<h2>Eatopia Events - Order Confirmation</h2>");
            body.AppendLine($"<p><strong>Order ID:</strong> #{order.Id}</p>");
            body.AppendLine($"<p><strong>Status:</strong> {order.Status}</p>");
            body.AppendLine($"<p><strong>Purchase Time:</strong> {order.CreatedAt:dd.MM.yyyy HH:mm}</p>");
            body.AppendLine($"<p><strong>Total Price:</strong> {order.TotalPrice:0.00} TL</p>");

            if (order.AgreementAccepted)
            {
                body.AppendLine($"<p><strong>Agreement Code:</strong> {order.AgreementApprovalCode}</p>");

                if (order.AgreementAcceptedAt.HasValue)
                {
                    body.AppendLine($"<p><strong>Agreement Accepted At:</strong> {order.AgreementAcceptedAt.Value:dd.MM.yyyy HH:mm}</p>");
                }
            }

            body.AppendLine("<hr />");
            body.AppendLine("<h3>Selected Catering Packages</h3>");

            foreach (var item in order.OrderItems)
            {
                body.AppendLine("<div style='margin-bottom:18px;'>");
                body.AppendLine($"<p><strong>Package:</strong> {item.MenuItemName}</p>");
                body.AppendLine($"<p><strong>Guest Count:</strong> {item.Quantity}</p>");
                body.AppendLine($"<p><strong>Base Price Per Guest:</strong> {item.BasePrice:0.00} TL</p>");
                body.AppendLine($"<p><strong>Unit Total Per Guest:</strong> {item.UnitTotal:0.00} TL</p>");
                body.AppendLine($"<p><strong>Package Total:</strong> {item.LineTotal:0.00} TL</p>");

                var catererName = item.MenuItem?.User?.CatererProfile?.CompanyName
                    ?? item.MenuItem?.User?.Email
                    ?? "Unknown Caterer";

                body.AppendLine($"<p><strong>Caterer:</strong> {catererName}</p>");

                if (item.SelectedCustomizations.Any())
                {
                    body.AppendLine("<p><strong>Selected Options:</strong></p>");
                    body.AppendLine("<ul>");

                    foreach (var customization in item.SelectedCustomizations)
                    {
                        var optionText = $"{customization.GroupName}: {customization.OptionName}";

                        if (customization.GroupType == "Addition" && customization.Quantity > 1)
                        {
                            optionText += $" x {customization.Quantity}";
                        }

                        if (customization.AdditionalPrice > 0)
                        {
                            optionText += $" (+{customization.AdditionalPrice * customization.Quantity:0.00} TL / guest)";
                        }

                        body.AppendLine($"<li>{optionText}</li>");
                    }

                    body.AppendLine("</ul>");
                }

                body.AppendLine("</div>");
                body.AppendLine("<hr />");
            }

            body.AppendLine("<p>This email was generated automatically after simulated payment completion.</p>");
            body.AppendLine("<p>No real card transaction was processed.</p>");

            return body.ToString();
        }

        private string BuildCatererOrderEmailBody(Order order, List<OrderItem> catererItems)
        {
            var body = new StringBuilder();

            body.AppendLine("<h2>Eatopia Events - New Catering Order</h2>");
            body.AppendLine($"<p><strong>Order ID:</strong> #{order.Id}</p>");
            body.AppendLine($"<p><strong>Customer:</strong> {order.User?.Email}</p>");
            body.AppendLine($"<p><strong>Purchase Time:</strong> {order.CreatedAt:dd.MM.yyyy HH:mm}</p>");
            body.AppendLine($"<p><strong>Order Status:</strong> {order.Status}</p>");

            if (order.AgreementAccepted)
            {
                body.AppendLine($"<p><strong>Agreement Code:</strong> {order.AgreementApprovalCode}</p>");
            }

            body.AppendLine("<hr />");
            body.AppendLine("<h3>Your Catering Packages in This Order</h3>");

            foreach (var item in catererItems)
            {
                body.AppendLine("<div style='margin-bottom:18px;'>");
                body.AppendLine($"<p><strong>Package:</strong> {item.MenuItemName}</p>");
                body.AppendLine($"<p><strong>Guest Count:</strong> {item.Quantity}</p>");
                body.AppendLine($"<p><strong>Base Price Per Guest:</strong> {item.BasePrice:0.00} TL</p>");
                body.AppendLine($"<p><strong>Unit Total Per Guest:</strong> {item.UnitTotal:0.00} TL</p>");
                body.AppendLine($"<p><strong>Package Total:</strong> {item.LineTotal:0.00} TL</p>");

                if (item.SelectedCustomizations.Any())
                {
                    body.AppendLine("<p><strong>Selected Options:</strong></p>");
                    body.AppendLine("<ul>");

                    foreach (var customization in item.SelectedCustomizations)
                    {
                        var optionText = $"{customization.GroupName}: {customization.OptionName}";

                        if (customization.GroupType == "Addition" && customization.Quantity > 1)
                        {
                            optionText += $" x {customization.Quantity}";
                        }

                        if (customization.AdditionalPrice > 0)
                        {
                            optionText += $" (+{customization.AdditionalPrice * customization.Quantity:0.00} TL / guest)";
                        }

                        body.AppendLine($"<li>{optionText}</li>");
                    }

                    body.AppendLine("</ul>");
                }

                body.AppendLine("</div>");
                body.AppendLine("<hr />");
            }

            body.AppendLine("<p>Please review this order and prepare the catering service according to the selected package and options.</p>");

            return body.ToString();
        }

        private CartViewModel GetCart()
        {
            var cartJson = HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(cartJson))
            {
                return new CartViewModel();
            }

            var cart = JsonSerializer.Deserialize<CartViewModel>(cartJson);

            return cart ?? new CartViewModel();
        }

        private void SaveCart(CartViewModel cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);

            HttpContext.Session.SetString(CartSessionKey, cartJson);
        }

        private bool IsAgreementAccepted()
        {
            return HttpContext.Session.GetString(AgreementAcceptedSessionKey) == "true";
        }

        private DateTime? GetAgreementAcceptedAt()
        {
            var value = HttpContext.Session.GetString(AgreementAcceptedAtSessionKey);

            if (DateTime.TryParse(value, out DateTime acceptedAt))
            {
                return acceptedAt;
            }

            return DateTime.Now;
        }

        private void ClearAgreementApproval()
        {
            HttpContext.Session.Remove(AgreementAcceptedSessionKey);
            HttpContext.Session.Remove(AgreementAcceptedAtSessionKey);
        }
    }
}