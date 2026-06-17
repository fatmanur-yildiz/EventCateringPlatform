using Catering.Mvc.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Catering.Mvc.Services
{
    public class PdfDocumentService : IPdfDocumentService
    {
        public byte[] GenerateReceiptPdf(Order order)
        {
            var catererName = GetPrimaryCatererName(order);

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(column =>
                    {
                        column.Item().Text("EATOPIA EVENTS").FontSize(18).Bold().FontColor(Colors.Brown.Darken3);
                        column.Item().Text("Event Catering Receipt / Order Form").FontSize(13).SemiBold();
                        column.Item().Text($"Generated at: {DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(8)
                            .FontColor(Colors.Grey.Darken1);
                    });

                    page.Content().PaddingVertical(15).Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Background(Colors.Brown.Lighten4)
                            .PaddingVertical(4)
                            .PaddingHorizontal(6)
                            .Text("Order Information")
                            .SemiBold();

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(4);
                            });

                            AddRow(table, "Order ID", $"#{order.Id}");
                            AddRow(table, "Order Date", order.CreatedAt.ToString("dd.MM.yyyy HH:mm"));
                            AddRow(table, "Order Status", order.Status);
                            AddRow(table, "Customer", order.User?.FullName ?? order.User?.Email ?? "Unknown Customer");
                            AddRow(table, "Customer Email", order.User?.Email ?? "-");
                            AddRow(table, "Caterer", catererName);
                            AddRow(table, "Agreement Approved", order.AgreementAccepted ? "Yes" : "No");
                            AddRow(table, "Agreement Code", order.AgreementApprovalCode ?? "-");
                            AddRow(table, "Agreement Date", order.AgreementAcceptedAt?.ToString("dd.MM.yyyy HH:mm") ?? "-");
                        });

                        column.Item().Background(Colors.Brown.Lighten4)
                            .PaddingVertical(4)
                            .PaddingHorizontal(6)
                            .Text("Purchased Catering Packages")
                            .SemiBold();

                        foreach (var item in order.OrderItems)
                        {
                            column.Item().Border(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .Padding(10)
                                .Column(packageColumn =>
                                {
                                    packageColumn.Spacing(4);

                                    packageColumn.Item().Text(item.MenuItemName).FontSize(12).Bold();

                                    packageColumn.Item().Text($"Guest Count: {item.Quantity}");
                                    packageColumn.Item().Text($"Base Price Per Guest: {item.BasePrice:0.00} TL");
                                    packageColumn.Item().Text($"Unit Total Per Guest: {item.UnitTotal:0.00} TL");
                                    packageColumn.Item().Text($"Line Total: {item.LineTotal:0.00} TL").Bold();

                                    if (item.MenuItem != null)
                                    {
                                        packageColumn.Item().Text($"Event Type: {item.MenuItem.EventType}");
                                        packageColumn.Item().Text($"Package Category: {item.MenuItem.PackageCategory}");
                                    }

                                    if (item.SelectedCustomizations != null && item.SelectedCustomizations.Any())
                                    {
                                        packageColumn.Item().PaddingTop(5).Text("Selected Menu Options").Bold();

                                        foreach (var customization in item.SelectedCustomizations)
                                        {
                                            var quantityText = customization.Quantity > 1
                                                ? $" x {customization.Quantity}"
                                                : string.Empty;

                                            var optionTotal = customization.AdditionalPrice * customization.Quantity;

                                            packageColumn.Item().Text(
                                                $"- {customization.GroupName}: {customization.OptionName}{quantityText} (+{optionTotal:0.00} TL / guest)");
                                        }
                                    }
                                    else
                                    {
                                        packageColumn.Item().Text("Selected Menu Options: None");
                                    }
                                });
                        }

                        column.Item().AlignRight()
                            .Text($"Grand Total: {order.TotalPrice:0.00} TL")
                            .FontSize(14)
                            .Bold()
                            .FontColor(Colors.Brown.Darken3);

                        column.Item().Background(Colors.Brown.Lighten4)
                            .PaddingVertical(4)
                            .PaddingHorizontal(6)
                            .Text("Receipt Note")
                            .SemiBold();

                        column.Item().Text(
                            "This receipt/form is generated dynamically based on the completed order information, selected catering package, guest count, selected menu options, agreement approval record and total order amount.");
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Eatopia Events - Dynamic Receipt Document - Page ");
                        text.CurrentPageNumber();
                    });
                });
            }).GeneratePdf();
        }

        public byte[] GenerateAgreementPdf(Order order)
        {
            var customerName = order.User?.FullName ?? order.User?.Email ?? "Service Receiver";
            var customerEmail = order.User?.Email ?? "-";

            var primaryItem = order.OrderItems.FirstOrDefault();
            var primaryMenu = primaryItem?.MenuItem;
            var catererProfile = primaryMenu?.User?.CatererProfile;

            var catererName = catererProfile?.CompanyName
                ?? primaryMenu?.User?.Email
                ?? "Service Provider";

            var catererAddress = catererProfile?.Address ?? "-";
            var catererDistrict = catererProfile?.District ?? "-";
            var catererPhone = catererProfile?.PhoneNumber ?? "-";
            var catererEmail = catererProfile?.ContactEmail ?? primaryMenu?.User?.Email ?? "-";

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontSize(8.5f));

                    page.Header().Column(column =>
                    {
                        column.Item().Text("EVENT CATERING SERVICE PURCHASE AGREEMENT")
                            .FontSize(15)
                            .Bold()
                            .FontColor(Colors.Brown.Darken3);

                        column.Item().Text($"Order #{order.Id} - Agreement Code: {order.AgreementApprovalCode ?? "-"}")
                            .FontSize(9)
                            .FontColor(Colors.Grey.Darken1);
                    });

                    page.Content().PaddingVertical(12).Column(column =>
                    {
                        column.Spacing(8);

                        column.Item().Background(Colors.Brown.Lighten4)
                            .PaddingVertical(4)
                            .PaddingHorizontal(6)
                            .Text("Article 1 - Parties of the Agreement")
                            .SemiBold();

                        column.Item().Text(
                            $"This agreement is concluded between the Service Receiver, {customerName}, who requests an event catering service through the Eatopia Events platform, and the Service Provider, {catererName}, who carries out commercial catering activities and provides the selected catering package under the terms written below.");

                        column.Item().Text(
                            "The Service Receiver is the customer, user, company or organization that places the order. The Service Provider is the registered caterer company that owns and provides the selected catering package.");

                        column.Item().Background(Colors.Brown.Lighten4)
                            .PaddingVertical(4)
                            .PaddingHorizontal(6)
                            .Text("Article 2 - Service Receiver Information")
                            .SemiBold();

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(4);
                            });

                            AddRow(table, "Name / Trade Title", customerName);
                            AddRow(table, "Registered E-mail Address", customerEmail);
                            AddRow(table, "Notification Address", "Address or event-related address entered into the order process, if provided.");
                            AddRow(table, "Phone Number", order.User?.PhoneNumber ?? "-");
                            AddRow(table, "Order Reference", $"#{order.Id}");
                        });

                        column.Item().Background(Colors.Brown.Lighten4)
                            .PaddingVertical(4)
                            .PaddingHorizontal(6)
                            .Text("Article 3 - Service Provider Information")
                            .SemiBold();

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(4);
                            });

                            AddRow(table, "Company Name / Trade Title", catererName);
                            AddRow(table, "Address", catererAddress);
                            AddRow(table, "District", catererDistrict);
                            AddRow(table, "Phone Number", catererPhone);
                            AddRow(table, "Contact E-mail Address", catererEmail);
                        });

                        AddArticle(column, "Article 4 - Notification Addresses",
                            "The parties accept the contact addresses, e-mail addresses and phone numbers registered in the system as valid notification information. Unless an address or contact change is duly notified through the system or directly to the other party, notifications made to the latest registered address or e-mail address shall be deemed valid.\n\nWritten notifications may also be made by e-mail or other electronic communication methods, provided that the content can be recorded and associated with the relevant order.");

                        AddArticle(column, "Article 5 - Language of the Agreement",
                            "This agreement is prepared in English. The terms, service conditions, order details, payment obligations, approval records and responsibilities of the parties shall be interpreted according to this agreement text.");

                        AddArticle(column, "Article 6 - Definition of Service",
                            "The subject of this agreement is the preparation, supply and presentation of the event catering service selected by the Service Receiver from the packages offered by the Service Provider. The service may relate to weddings, conferences, concerts, corporate events, celebrations, meetings, receptions or similar collective event organizations.");

                        column.Item().Background(Colors.Brown.Lighten4)
                            .PaddingVertical(4)
                            .PaddingHorizontal(6)
                            .Text("Article 7 - Quantity, Guest Count and Menu Composition")
                            .SemiBold();

                        foreach (var item in order.OrderItems)
                        {
                            column.Item().Border(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .Padding(8)
                                .Column(packageColumn =>
                                {
                                    packageColumn.Spacing(3);

                                    packageColumn.Item().Text($"Package: {item.MenuItemName}").Bold();
                                    packageColumn.Item().Text($"Event Type: {item.MenuItem?.EventType ?? "-"}");
                                    packageColumn.Item().Text($"Guest Count: {item.Quantity}");
                                    packageColumn.Item().Text($"Price Per Guest: {item.UnitTotal:0.00} TL");
                                    packageColumn.Item().Text($"Line Total: {item.LineTotal:0.00} TL");

                                    if (item.SelectedCustomizations != null && item.SelectedCustomizations.Any())
                                    {
                                        packageColumn.Item().Text("Selected Menu Composition:").Bold();

                                        foreach (var customization in item.SelectedCustomizations)
                                        {
                                            var quantityText = customization.Quantity > 1
                                                ? $" x {customization.Quantity}"
                                                : string.Empty;

                                            packageColumn.Item().Text(
                                                $"- {customization.GroupName}: {customization.OptionName}{quantityText}");
                                        }
                                    }
                                    else
                                    {
                                        packageColumn.Item().Text("Selected Menu Composition: No additional option selected.");
                                    }
                                });
                        }

                        column.Item().Text(
                            "The package name, event type, guest count and selected menu options displayed in the order summary shall be considered the agreed service scope. Any change in guest count, package content or additional service request after approval may require additional confirmation and may change the service fee.");

                        AddArticle(column, "Article 8 - Responsibilities of the Service Provider",
                            "8.1. The Service Provider shall prepare and provide the selected catering service in accordance with the package content, guest count and selected options confirmed in the order.\n\n8.2. The Service Provider is responsible for the preparation of food and beverages under hygienic conditions and in accordance with food safety, cleanliness and reasonable quality standards.\n\n8.3. Materials, equipment, serving tools, food containers and other service items used during transportation, presentation and consumption shall be suitable for the nature of the service and shall be handled with due care.\n\n8.4. The Service Provider is responsible for the accuracy of package price, guest range, service details, company address, phone number, contact e-mail and menu information entered into the system.\n\n8.5. The Service Provider shall inform the Service Receiver within a reasonable time if any operational condition affects the preparation, delivery or presentation of the selected service.");

                        AddArticle(column, "Article 9 - Responsibilities of the Service Receiver",
                            "9.1. The Service Receiver shall review and approve the selected package, event type, guest count, selected menu options, service details and total price before continuing to payment.\n\n9.2. The Service Receiver is responsible for providing correct event information, contact information, delivery or venue address, service time and special requests when required for service preparation.\n\n9.3. The Service Receiver shall provide the Service Provider with the necessary access, infrastructure and event conditions required for the service to be performed properly.\n\n9.4. The Service Receiver shall inspect the service received and shall notify the Service Provider of any deficiency or nonconformity within a reasonable time.\n\n9.5. The Service Receiver shall pay the service fee calculated according to the selected package, guest count and selected options under the agreed payment conditions.");

                        AddArticle(column, "Article 10 - Special Terms",
                            "10.1. Catering services may be provided by delivery, on-site setup, buffet service, staff-supported service or another method specified in the package details.\n\n10.2. Special event menus, cocktail services, celebration packages, wedding packages, corporate menus and similar services may be priced according to the selected package and additional options.\n\n10.3. Any extraordinary increase in food, meat, chicken, oil, fuel, transportation, labor or similar cost items may require price revision for later changes or additional service requests, subject to mutual confirmation by the parties.\n\n10.4. The parties may not assign or transfer their rights and obligations arising from this agreement to third parties without the written or recorded approval of the other party.");

                        AddArticle(column, "Article 11 - Agreement Period",
                            "This agreement becomes effective when the Service Receiver electronically approves the agreement and continues to the payment step. The agreement remains valid for the relevant order until the catering service, payment obligations and document records related to that order are completed.");

                        AddArticle(column, "Article 12 - Service Fee, Unit Price and Price Revision",
                            $"12.1. This agreement is based on a unit price structure. The unit price is the package price per guest together with the additional price of selected options, if any.\n\n12.2. The total service fee confirmed for this order is {order.TotalPrice:0.00} TL.\n\n12.3. The package price per guest, selected option prices and total order amount shown in the order summary constitute the service fee confirmed by the Service Receiver at the time of approval.\n\n12.4. Any change requested after approval, including guest count increase, menu change, additional service request or delivery change, may be subject to additional pricing and mutual confirmation.");

                        AddArticle(column, "Article 13 - Billing and Payment",
                            "13.1. Billing and payment are based on the confirmed guest count and the selected catering package. The guest count entered by the Service Receiver forms the basis of the total service amount.\n\n13.2. The payment amount is calculated according to the package price per guest, selected options and total guest count. The Service Receiver is responsible for reviewing the total amount before completing the payment step.\n\n13.3. Receipt, order form and agreement documents may be generated according to the completed order information. These documents may be used by the Service Provider for service preparation, accounting, delivery confirmation and customer records.\n\n13.4. If bank transfer, invoice payment or another payment method is agreed between the parties, payment shall be made to the account or payment channel notified by the Service Provider.");

                        AddArticle(column, "Article 14 - Warning, Cancellation and Termination",
                            "14.1. The agreement may not be cancelled or materially changed without informing the other party. A party requesting cancellation, guest count change, menu change or service change shall notify the other party within a reasonable time before the event.\n\n14.2. If the agreement is cancelled, the parties shall mutually settle any preparation cost, outstanding payment, delivered service amount or remaining balance related to the order.\n\n14.3. If one party fails to perform its obligations, the other party may notify the deficiency and request correction within a reasonable time.");

                        AddArticle(column, "Article 15 - Dispute Resolution and Jurisdiction",
                            "In the event of any dispute concerning the validity, interpretation, performance, payment, termination or obligations arising from this agreement, the parties shall first seek resolution in good faith. If no resolution is reached, Ankara courts and enforcement offices shall be competent.");

                        column.Item().Background(Colors.Brown.Lighten4)
                            .PaddingVertical(4)
                            .PaddingHorizontal(6)
                            .Text("Electronic Approval")
                            .SemiBold();

                        column.Item().Text(
                            $"By electronically approving this agreement, the Service Receiver confirms that the selected package, event type, guest count, menu composition, selected options, price per guest, total service fee, payment conditions and responsibilities of the parties have been reviewed and accepted. Approval Date: {order.AgreementAcceptedAt?.ToString("dd.MM.yyyy HH:mm") ?? "-"}, Approval Code: {order.AgreementApprovalCode ?? "-"}.");

                        column.Item().PaddingTop(15).Row(row =>
                        {
                            row.RelativeItem().Column(left =>
                            {
                                left.Item().Text("DATE:");
                                left.Item().Text(order.AgreementAcceptedAt?.ToString("dd.MM.yyyy") ?? "-");
                                left.Item().PaddingTop(20).Text("SERVICE RECEIVER:");
                                left.Item().Text(customerName);
                            });

                            row.RelativeItem().Column(right =>
                            {
                                right.Item().Text("DATE:");
                                right.Item().Text(order.AgreementAcceptedAt?.ToString("dd.MM.yyyy") ?? "-");
                                right.Item().PaddingTop(20).Text("SERVICE PROVIDER:");
                                right.Item().Text(catererName);
                            });
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Eatopia Events - Dynamic Agreement Document - Page ");
                        text.CurrentPageNumber();
                    });
                });
            }).GeneratePdf();
        }

        private static void AddArticle(ColumnDescriptor column, string title, string body)
        {
            column.Item().Background(Colors.Brown.Lighten4)
                .PaddingVertical(4)
                .PaddingHorizontal(6)
                .Text(title)
                .SemiBold();

            column.Item().Text(body);
        }

        private static void AddRow(TableDescriptor table, string label, string value)
        {
            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(label).SemiBold();
            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(4).Text(value);
        }

        private static string GetPrimaryCatererName(Order order)
        {
            var firstItem = order.OrderItems.FirstOrDefault();

            return firstItem?.MenuItem?.User?.CatererProfile?.CompanyName
                ?? firstItem?.MenuItem?.User?.Email
                ?? "Unknown Caterer";
        }
    }
}