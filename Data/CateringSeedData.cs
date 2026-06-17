using Catering.Mvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Catering.Mvc.Data
{
    public static class CateringSeedData
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "Admin", "Caretaker", "User" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await SeedAdminAsync(userManager);
            await SeedUsersAsync(userManager);
            await SeedCaterersAsync(context, userManager);
        }

        private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "admin@eatopiaevents.com";
            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);

            if (existingAdmin == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Eatopia Events Admin"
                };

                var result = await userManager.CreateAsync(admin, "Demo123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }

        private static async Task SeedUsersAsync(UserManager<ApplicationUser> userManager)
        {
            var users = new List<(string Email, string FullName)>
            {
                ("customer1@eatopiaevents.com", "Fatma Nur Yıldız"),
                ("customer2@eatopiaevents.com", "Demo Customer")
            };

            foreach (var item in users)
            {
                var existingUser = await userManager.FindByEmailAsync(item.Email);

                if (existingUser == null)
                {
                    var user = new ApplicationUser
                    {
                        UserName = item.Email,
                        Email = item.Email,
                        EmailConfirmed = true,
                        FullName = item.FullName
                    };

                    var result = await userManager.CreateAsync(user, "Demo123!");

                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, "User");
                    }
                }
            }
        }

        private static async Task SeedCaterersAsync(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
           var caterers = new List<CatererSeedItem>
{
    // Altındağ
    new("altindag.royal@eatopiaevents.com", "Altındağ Royal Catering", "Altındağ", "Ulus Mah. Anafartalar Cad. No:15 Altındağ / Ankara", "0312 200 10 01", 39.9450, 32.8600),
    new("altindag.banquet@eatopiaevents.com", "Altındağ Banquet House", "Altındağ", "Hacı Bayram Mah. No:28 Altındağ / Ankara", "0312 200 10 02", 39.9475, 32.8635),

    // Ayaş
    new("ayas.event@eatopiaevents.com", "Ayaş Garden Catering", "Ayaş", "Hacıveli Mah. No:12 Ayaş / Ankara", "0312 200 10 03", 40.0170, 32.3320),
    new("ayas.sofra@eatopiaevents.com", "Ayaş Sofra Events", "Ayaş", "Emine Tevfika Ayaşlı Mah. No:9 Ayaş / Ankara", "0312 200 10 04", 40.0190, 32.3350),

    // Bala
    new("bala.catering@eatopiaevents.com", "Bala Event Catering", "Bala", "Beynam Mah. No:18 Bala / Ankara", "0312 200 10 05", 39.5550, 33.1230),
    new("bala.organization@eatopiaevents.com", "Bala Organization Kitchen", "Bala", "Merkez Mah. No:21 Bala / Ankara", "0312 200 10 06", 39.5600, 33.1250),

    // Beypazarı
    new("beypazari.traditional@eatopiaevents.com", "Beypazarı Traditional Catering", "Beypazarı", "Ayvaşık Mah. No:8 Beypazarı / Ankara", "0312 200 10 07", 40.1680, 31.9210),
    new("beypazari.davet@eatopiaevents.com", "Beypazarı Davet Sofrası", "Beypazarı", "Kurtuluş Mah. No:17 Beypazarı / Ankara", "0312 200 10 08", 40.1700, 31.9230),

    // Çamlıdere
    new("camlidere.nature@eatopiaevents.com", "Çamlıdere Nature Catering", "Çamlıdere", "Yayalar Mah. No:5 Çamlıdere / Ankara", "0312 200 10 09", 40.4900, 32.4750),
    new("camlidere.event@eatopiaevents.com", "Çamlıdere Event House", "Çamlıdere", "Körler Mah. No:11 Çamlıdere / Ankara", "0312 200 10 10", 40.4920, 32.4780),

    // Çankaya
    new("cankaya.elite@eatopiaevents.com", "Çankaya Elite Catering", "Çankaya", "Kızılay Mah. Atatürk Bulvarı No:12 Çankaya / Ankara", "0312 200 10 11", 39.9208, 32.8541),
    new("cankaya.gold@eatopiaevents.com", "Çankaya Gold Events", "Çankaya", "Bahçelievler Mah. 7. Cadde No:45 Çankaya / Ankara", "0312 200 10 12", 39.9320, 32.8300),

    // Çubuk
    new("cubuk.wedding@eatopiaevents.com", "Çubuk Wedding Catering", "Çubuk", "Yıldırım Beyazıt Mah. No:14 Çubuk / Ankara", "0312 200 10 13", 40.2380, 33.0320),
    new("cubuk.organization@eatopiaevents.com", "Çubuk Organization Catering", "Çubuk", "Cumhuriyet Mah. No:19 Çubuk / Ankara", "0312 200 10 14", 40.2400, 33.0350),

    // Elmadağ
    new("elmadag.event@eatopiaevents.com", "Elmadağ Event Catering", "Elmadağ", "İsmetpaşa Mah. No:10 Elmadağ / Ankara", "0312 200 10 15", 39.9200, 33.2300),
    new("elmadag.sofra@eatopiaevents.com", "Elmadağ Sofra Catering", "Elmadağ", "Hasanoğlan Mah. No:16 Elmadağ / Ankara", "0312 200 10 16", 39.9250, 33.2350),

    // Etimesgut
    new("etimesgut.prestige@eatopiaevents.com", "Etimesgut Prestige Catering", "Etimesgut", "Eryaman Mah. No:40 Etimesgut / Ankara", "0312 200 10 17", 39.9700, 32.6500),
    new("etimesgut.event@eatopiaevents.com", "Etimesgut Event Kitchen", "Etimesgut", "Bağlıca Mah. No:24 Etimesgut / Ankara", "0312 200 10 18", 39.9050, 32.6400),

    // Evren
    new("evren.catering@eatopiaevents.com", "Evren Lake Catering", "Evren", "Yeni Mah. No:6 Evren / Ankara", "0312 200 10 19", 39.0200, 33.8060),
    new("evren.organization@eatopiaevents.com", "Evren Organization Catering", "Evren", "Şereflikoçhisar Yolu No:13 Evren / Ankara", "0312 200 10 20", 39.0250, 33.8100),

    // Gölbaşı
    new("golbasi.lake@eatopiaevents.com", "Gölbaşı Lake Catering", "Gölbaşı", "Bahçelievler Mah. No:9 Gölbaşı / Ankara", "0312 200 10 21", 39.7900, 32.8000),
    new("golbasi.garden@eatopiaevents.com", "Gölbaşı Garden Events", "Gölbaşı", "İncek Mah. No:22 Gölbaşı / Ankara", "0312 200 10 22", 39.8200, 32.7400),

    // Güdül
    new("gudul.event@eatopiaevents.com", "Güdül Event Catering", "Güdül", "Aşağı Mah. No:7 Güdül / Ankara", "0312 200 10 23", 40.2100, 32.2450),
    new("gudul.sofra@eatopiaevents.com", "Güdül Sofra Events", "Güdül", "Yeni Mah. No:14 Güdül / Ankara", "0312 200 10 24", 40.2150, 32.2500),

    // Haymana
    new("haymana.thermal@eatopiaevents.com", "Haymana Thermal Catering", "Haymana", "Medrese Mah. No:19 Haymana / Ankara", "0312 200 10 25", 39.4350, 32.4970),
    new("haymana.event@eatopiaevents.com", "Haymana Event House", "Haymana", "Çaldağ Mah. No:25 Haymana / Ankara", "0312 200 10 26", 39.4380, 32.5000),

    // Kahramankazan
    new("kazan.catering@eatopiaevents.com", "Kahramankazan Catering House", "Kahramankazan", "Atatürk Mah. No:28 Kahramankazan / Ankara", "0312 200 10 27", 40.2050, 32.6800),
    new("kazan.organization@eatopiaevents.com", "Kahramankazan Organization Catering", "Kahramankazan", "Fatih Mah. No:18 Kahramankazan / Ankara", "0312 200 10 28", 40.2080, 32.6840),

    // Kalecik
    new("kalecik.event@eatopiaevents.com", "Kalecik Vineyard Catering", "Kalecik", "Halit Cevri Aslangil Mah. No:5 Kalecik / Ankara", "0312 200 10 29", 40.1000, 33.4100),
    new("kalecik.davet@eatopiaevents.com", "Kalecik Davet Catering", "Kalecik", "Yeni Mah. No:11 Kalecik / Ankara", "0312 200 10 30", 40.1050, 33.4150),

    // Keçiören
    new("kecioren.org@eatopiaevents.com", "Keçiören Organization Catering", "Keçiören", "Aşağı Eğlence Mah. No:26 Keçiören / Ankara", "0312 200 10 31", 39.9850, 32.8650),
    new("kecioren.event@eatopiaevents.com", "Keçiören Event Kitchen", "Keçiören", "Etlik Mah. No:31 Keçiören / Ankara", "0312 200 10 32", 39.9700, 32.8550),

    // Kızılcahamam
    new("kizilcahamam.nature@eatopiaevents.com", "Kızılcahamam Nature Catering", "Kızılcahamam", "Yenice Mah. No:9 Kızılcahamam / Ankara", "0312 200 10 33", 40.4700, 32.6500),
    new("kizilcahamam.event@eatopiaevents.com", "Kızılcahamam Event Catering", "Kızılcahamam", "Karşıyaka Mah. No:12 Kızılcahamam / Ankara", "0312 200 10 34", 40.4720, 32.6530),

    // Mamak
    new("mamak.sofra@eatopiaevents.com", "Mamak Sofra Catering", "Mamak", "Misket Mah. No:31 Mamak / Ankara", "0312 200 10 35", 39.9300, 32.9150),
    new("mamak.event@eatopiaevents.com", "Mamak Event Catering", "Mamak", "Akdere Mah. No:20 Mamak / Ankara", "0312 200 10 36", 39.9250, 32.9000),

    // Nallıhan
    new("nallihan.event@eatopiaevents.com", "Nallıhan Event Catering", "Nallıhan", "Nasuhpaşa Mah. No:10 Nallıhan / Ankara", "0312 200 10 37", 40.1850, 31.3500),
    new("nallihan.sofra@eatopiaevents.com", "Nallıhan Sofra Catering", "Nallıhan", "Aliağa Mah. No:15 Nallıhan / Ankara", "0312 200 10 38", 40.1880, 31.3550),

    // Polatlı
    new("polatli.organization@eatopiaevents.com", "Polatlı Organization Catering", "Polatlı", "Cumhuriyet Mah. No:35 Polatlı / Ankara", "0312 200 10 39", 39.5840, 32.1470),
    new("polatli.event@eatopiaevents.com", "Polatlı Event Kitchen", "Polatlı", "Zafer Mah. No:18 Polatlı / Ankara", "0312 200 10 40", 39.5880, 32.1500),

    // Pursaklar
    new("pursaklar.garden@eatopiaevents.com", "Pursaklar Garden Catering", "Pursaklar", "Merkez Mah. No:17 Pursaklar / Ankara", "0312 200 10 41", 40.0400, 32.8950),
    new("pursaklar.event@eatopiaevents.com", "Pursaklar Event Catering", "Pursaklar", "Saray Mah. No:23 Pursaklar / Ankara", "0312 200 10 42", 40.0450, 32.9000),

    // Sincan
    new("sincan.event@eatopiaevents.com", "Sincan Event Catering", "Sincan", "Atatürk Mah. No:22 Sincan / Ankara", "0312 200 10 43", 39.9600, 32.5800),
    new("sincan.prestige@eatopiaevents.com", "Sincan Prestige Catering", "Sincan", "Törekent Mah. No:29 Sincan / Ankara", "0312 200 10 44", 39.9650, 32.5850),

    // Şereflikoçhisar
    new("sereflikochisar.catering@eatopiaevents.com", "Şereflikoçhisar Catering", "Şereflikoçhisar", "İstiklal Mah. No:21 Şereflikoçhisar / Ankara", "0312 200 10 45", 38.9400, 33.5400),
    new("sereflikochisar.event@eatopiaevents.com", "Şereflikoçhisar Event Catering", "Şereflikoçhisar", "Yeni Mah. No:16 Şereflikoçhisar / Ankara", "0312 200 10 46", 38.9450, 33.5450),

    // Yenimahalle
    new("yenimahalle.event@eatopiaevents.com", "Yenimahalle Event Kitchen", "Yenimahalle", "Ragıp Tüzün Cad. No:18 Yenimahalle / Ankara", "0312 200 10 47", 39.9700, 32.8100),
    new("yenimahalle.north@eatopiaevents.com", "Yenimahalle North Catering", "Yenimahalle", "Macun Mah. 202. Cad. No:13 Yenimahalle / Ankara", "0312 200 10 48", 39.9800, 32.7800),

    // Akyurt
    new("akyurt.event@eatopiaevents.com", "Akyurt Event Catering", "Akyurt", "Beyazıt Mah. No:11 Akyurt / Ankara", "0312 200 10 49", 40.1350, 33.0850),
    new("akyurt.organization@eatopiaevents.com", "Akyurt Organization Catering", "Akyurt", "Yıldırım Mah. No:19 Akyurt / Ankara", "0312 200 10 50", 40.1380, 33.0880)
};

            foreach (var caterer in caterers)
            {
                var existingUser = await userManager.FindByEmailAsync(caterer.Email);

                ApplicationUser user;

                if (existingUser == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = caterer.Email,
                        Email = caterer.Email,
                        EmailConfirmed = true,
                        FullName = caterer.CompanyName
                    };

                    var result = await userManager.CreateAsync(user, "Demo123!");

                    if (!result.Succeeded)
                    {
                        continue;
                    }

                    await userManager.AddToRoleAsync(user, "Caretaker");
                }
                else
                {
                    user = existingUser;
                }

                var existingProfile = await context.CatererProfiles
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(cp => cp.UserId == user.Id);

                if (existingProfile == null)
                {
                    var profile = new CatererProfile
                    {
                        UserId = user.Id,
                        CompanyName = caterer.CompanyName,
                        District = caterer.District,
                        Address = caterer.Address,
                        PhoneNumber = caterer.Phone,
                        ContactEmail = caterer.Email,
                        Description = $"{caterer.CompanyName} provides professional event catering services for weddings, special invitations, conferences and corporate organizations in {caterer.District}, Ankara.",
                        Latitude = caterer.Latitude,
                        Longitude = caterer.Longitude,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = null,
                        IsDeleted = false,
                        DeletedAt = null
                    };

                    context.CatererProfiles.Add(profile);
                    await context.SaveChangesAsync();
                }

                var hasActivePackages = await context.MenuItems
                    .AnyAsync(m => m.UserId == user.Id && !m.IsDeleted);

                if (!hasActivePackages)
                {
                    var packages = CreatePackagesForCaterer(
                        user.Id,
                        caterer.CompanyName,
                        caterer.District);

                    context.MenuItems.AddRange(packages);
                    await context.SaveChangesAsync();
                }
            }
        }

        private static List<MenuItem> CreatePackagesForCaterer(
            string userId,
            string companyName,
            string district)
        {
            var templates = GetPackageTemplates();

            var startIndex = GetStableIndex(companyName + district, templates.Count);

            var selectedTemplates = new List<PackageTemplate>
            {
                templates[startIndex],
                templates[(startIndex + 5) % templates.Count]
            };

            if (district == "Çankaya" || district == "Yenimahalle")
            {
                selectedTemplates.Add(templates[(startIndex + 9) % templates.Count]);
            }

            return selectedTemplates.Select(template => new MenuItem
            {
                UserId = userId,
                Name = template.Name,
                EventType = template.EventType,
                PackageCategory = template.EventType,
                Price = template.Price,
                MinimumGuestCount = template.MinimumGuestCount,
                MaximumGuestCount = template.MaximumGuestCount,
                Description = $"{companyName} offers {template.Description} This package is available for events in {district} and nearby districts.",
                ServiceDetails = template.ServiceDetails,
                ImagePath = GetPackageImagePath(template.EventType),
                ImageFileName = GetPackageImageFileName(template.EventType),
                IsDeleted = false,
                DeletedAt = null,
                CustomizationGroups = CreateGroupsByEventType(template.EventType)
            }).ToList();
        }

        private static List<PackageTemplate> GetPackageTemplates()
        {
            return new List<PackageTemplate>
            {
                new(
                    "Wedding Catering",
                    "Elegant Wedding Catering Package",
                    "Special Events",
                    520,
                    100,
                    900,
                    "an elegant wedding catering service with refined menu options, stylish presentation and professional event staff.",
                    "Includes wedding buffet or plated service, main dish options, dessert service, beverage service, table presentation, service staff and post-event cleanup."
                ),
                new(
                    "Engagement Events",
                    "Romantic Engagement Reception Package",
                    "Special Events",
                    390,
                    50,
                    400,
                    "a stylish engagement reception package designed for family gatherings and elegant celebration evenings.",
                    "Includes cocktail bites, dessert table, beverage service, table presentation, delivery and service support."
                ),
                new(
                    "Cocktail Receptions",
                    "Modern Cocktail Reception Package",
                    "Special Events",
                    340,
                    60,
                    500,
                    "a modern cocktail reception menu with elegant finger foods, cold appetizers and beverage service.",
                    "Includes canapés, mini snacks, cold appetizers, beverage setup, standing service and presentation tables."
                ),
                new(
                    "Gala Dinners",
                    "Premium Gala Dinner Package",
                    "Special Events",
                    680,
                    80,
                    700,
                    "a premium gala dinner experience for formal events, elegant evening organizations and high-level invitations.",
                    "Includes plated dinner service, premium dessert options, beverage service, table setup and professional service staff."
                ),
                new(
                    "Graduation Events",
                    "Graduation Celebration Package",
                    "Special Events",
                    310,
                    50,
                    600,
                    "a lively graduation catering package with practical and celebratory menu options for school and university events.",
                    "Includes buffet setup, snacks, desserts, soft drinks, service support and celebration presentation."
                ),
                new(
                    "Private Celebrations",
                    "Private Celebration Catering Package",
                    "Special Events",
                    360,
                    30,
                    250,
                    "warm and stylish catering options for birthdays, family gatherings, private dinners and garden celebrations.",
                    "Includes selected menu options, dessert service, beverage support, table presentation and delivery."
                ),
                new(
                    "Conference Catering",
                    "Conference Catering Package",
                    "Business & Organizations",
                    330,
                    50,
                    800,
                    "a professional conference catering solution with lunch and break-time service options for business events.",
                    "Includes lunch buffet, coffee break setup, water service, delivery and standard service materials."
                ),
                new(
                    "Corporate Lunch",
                    "Corporate Lunch Package",
                    "Business & Organizations",
                    290,
                    30,
                    500,
                    "corporate lunch menus for offices, business teams, company meetings and workplace organizations.",
                    "Includes main dish alternatives, salad, dessert, beverage service and delivery to the event location."
                ),
                new(
                    "Coffee Break Service",
                    "Coffee Break Service Package",
                    "Business & Organizations",
                    180,
                    20,
                    400,
                    "coffee break service with hot beverages, pastries, mini sandwiches and practical snack options.",
                    "Includes tea, coffee, cookies, mini sandwiches, pastries, water service and presentation table setup."
                ),
                new(
                    "Business Meetings",
                    "Business Meeting Catering Package",
                    "Business & Organizations",
                    240,
                    10,
                    120,
                    "compact and professional catering options for business meetings, executive gatherings and client presentations.",
                    "Includes light snacks, lunch plates, hot beverages, water service and meeting-room friendly presentation."
                ),
                new(
                    "Seminar Catering",
                    "Seminar Catering Package",
                    "Business & Organizations",
                    260,
                    30,
                    350,
                    "practical seminar catering with coffee break, light lunch and professional event support.",
                    "Includes coffee break service, lunch options, water service, delivery and seminar venue setup."
                ),
                new(
                    "On-site Event Service",
                    "On-site Event Service Package",
                    "Business & Organizations",
                    450,
                    80,
                    1000,
                    "on-site catering support with professional service staff for large-scale organizations and outdoor events.",
                    "Includes on-site setup, service staff, buffet support, equipment coordination and post-event cleanup."
                )
            };
        }

        private static string GetPackageImagePath(string eventType)
        {
            return eventType switch
            {
                "Wedding Catering" => "/images/packages/wedding.jpg",
                "Engagement Events" => "/images/packages/engagement.jpg",
                "Cocktail Receptions" => "/images/packages/cocktail.jpg",
                "Gala Dinners" => "/images/packages/gala.jpg",
                "Graduation Events" => "/images/packages/graduation.jpg",
                "Private Celebrations" => "/images/packages/private-celebration.jpg",

                "Conference Catering" => "/images/packages/conference.jpg",
                "Corporate Lunch" => "/images/packages/corporate-lunch.jpg",
                "Coffee Break Service" => "/images/packages/coffee-break.jpg",
                "Business Meetings" => "/images/packages/business-meeting.jpg",
                "Seminar Catering" => "/images/packages/seminar.jpg",
                "On-site Event Service" => "/images/packages/onsite-service.jpg",

                _ => "/images/packages/default-catering.jpg"
            };
        }

        private static string GetPackageImageFileName(string eventType)
        {
            var imagePath = GetPackageImagePath(eventType);
            return imagePath.Split('/').Last();
        }

        private static int GetStableIndex(string text, int count)
        {
            var total = 0;

            foreach (var character in text)
            {
                total += character;
            }

            return Math.Abs(total) % count;
        }

        private static List<CustomizationGroup> CreateGroupsByEventType(string eventType)
        {
            return eventType switch
            {
                "Wedding Catering" => CreateSpecialEventGroups(),
                "Engagement Events" => CreateSpecialEventGroups(),
                "Cocktail Receptions" => CreateCocktailGroups(),
                "Gala Dinners" => CreatePremiumDinnerGroups(),
                "Graduation Events" => CreateSpecialEventGroups(),
                "Private Celebrations" => CreateSpecialEventGroups(),

                "Conference Catering" => CreateBusinessEventGroups(),
                "Corporate Lunch" => CreateCorporateLunchGroups(),
                "Coffee Break Service" => CreateCoffeeBreakGroups(),
                "Business Meetings" => CreateBusinessEventGroups(),
                "Seminar Catering" => CreateBusinessEventGroups(),
                "On-site Event Service" => CreateOnSiteServiceGroups(),

                _ => CreateSpecialEventGroups()
            };
        }

        private static List<CustomizationGroup> CreateSpecialEventGroups()
        {
            return new List<CustomizationGroup>
            {
                new CustomizationGroup
                {
                    GroupName = "Main Dish",
                    GroupType = "MultiSelect",
                    MinSelection = 1,
                    MaxSelection = 3,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Beef Menu", AdditionalPrice = 85, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Chicken Menu", AdditionalPrice = 60, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Vegetarian Menu", AdditionalPrice = 45, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                },
                new CustomizationGroup
                {
                    GroupName = "Dessert",
                    GroupType = "MultiSelect",
                    MinSelection = 1,
                    MaxSelection = 3,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Baklava", AdditionalPrice = 60, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Celebration Cake", AdditionalPrice = 80, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Fruit Plate", AdditionalPrice = 40, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                },
                new CustomizationGroup
                {
                    GroupName = "Beverage",
                    GroupType = "MultiSelect",
                    MinSelection = 1,
                    MaxSelection = 3,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Soft Drinks", AdditionalPrice = 25, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Fresh Lemonade", AdditionalPrice = 30, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Tea and Coffee Service", AdditionalPrice = 20, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                }
            };
        }

        private static List<CustomizationGroup> CreateCocktailGroups()
        {
            return new List<CustomizationGroup>
            {
                new CustomizationGroup
                {
                    GroupName = "Cocktail Bites",
                    GroupType = "MultiSelect",
                    MinSelection = 2,
                    MaxSelection = 5,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Mini Sandwiches", AdditionalPrice = 35, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Canapés", AdditionalPrice = 45, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Cheese Platter", AdditionalPrice = 50, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                },
                new CustomizationGroup
                {
                    GroupName = "Beverage",
                    GroupType = "MultiSelect",
                    MinSelection = 1,
                    MaxSelection = 3,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Soft Drinks", AdditionalPrice = 25, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Mocktail Service", AdditionalPrice = 55, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Tea and Coffee", AdditionalPrice = 20, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                }
            };
        }

        private static List<CustomizationGroup> CreatePremiumDinnerGroups()
        {
            return new List<CustomizationGroup>
            {
                new CustomizationGroup
                {
                    GroupName = "Dinner Menu",
                    GroupType = "SingleSelect",
                    MinSelection = 1,
                    MaxSelection = 1,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Beef Tenderloin Menu", AdditionalPrice = 130, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Chicken Supreme Menu", AdditionalPrice = 90, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Vegetarian Fine Dining Menu", AdditionalPrice = 70, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                },
                new CustomizationGroup
                {
                    GroupName = "Dessert Service",
                    GroupType = "MultiSelect",
                    MinSelection = 1,
                    MaxSelection = 2,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Chocolate Souffle", AdditionalPrice = 55, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Cheesecake Selection", AdditionalPrice = 45, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                }
            };
        }

        private static List<CustomizationGroup> CreateBusinessEventGroups()
        {
            return new List<CustomizationGroup>
            {
                new CustomizationGroup
                {
                    GroupName = "Lunch Option",
                    GroupType = "SingleSelect",
                    MinSelection = 1,
                    MaxSelection = 1,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Grilled Chicken Plate", AdditionalPrice = 45, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Meatball Plate", AdditionalPrice = 55, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Vegetarian Lunch Plate", AdditionalPrice = 30, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                },
                new CustomizationGroup
                {
                    GroupName = "Coffee Break",
                    GroupType = "MultiSelect",
                    MinSelection = 0,
                    MaxSelection = 3,
                    IsRequired = false,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Cookies", AdditionalPrice = 20, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Mini Sandwiches", AdditionalPrice = 35, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Tea and Coffee", AdditionalPrice = 25, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                }
            };
        }

        private static List<CustomizationGroup> CreateCorporateLunchGroups()
        {
            return new List<CustomizationGroup>
            {
                new CustomizationGroup
                {
                    GroupName = "Main Meal",
                    GroupType = "SingleSelect",
                    MinSelection = 1,
                    MaxSelection = 1,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Chicken Lunch Menu", AdditionalPrice = 40, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Beef Lunch Menu", AdditionalPrice = 65, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Vegetarian Lunch Menu", AdditionalPrice = 30, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                },
                new CustomizationGroup
                {
                    GroupName = "Side Service",
                    GroupType = "MultiSelect",
                    MinSelection = 0,
                    MaxSelection = 3,
                    IsRequired = false,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Salad Bar", AdditionalPrice = 25, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Dessert Plate", AdditionalPrice = 35, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Soft Drinks", AdditionalPrice = 20, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                }
            };
        }

        private static List<CustomizationGroup> CreateCoffeeBreakGroups()
        {
            return new List<CustomizationGroup>
            {
                new CustomizationGroup
                {
                    GroupName = "Snack Selection",
                    GroupType = "MultiSelect",
                    MinSelection = 2,
                    MaxSelection = 5,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Cookies", AdditionalPrice = 15, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Mini Sandwiches", AdditionalPrice = 30, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Muffins", AdditionalPrice = 25, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Fruit Cups", AdditionalPrice = 28, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                },
                new CustomizationGroup
                {
                    GroupName = "Hot Beverage",
                    GroupType = "MultiSelect",
                    MinSelection = 1,
                    MaxSelection = 2,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Tea Service", AdditionalPrice = 10, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Coffee Service", AdditionalPrice = 15, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                }
            };
        }

        private static List<CustomizationGroup> CreateOnSiteServiceGroups()
        {
            return new List<CustomizationGroup>
            {
                new CustomizationGroup
                {
                    GroupName = "Service Staff",
                    GroupType = "SingleSelect",
                    MinSelection = 1,
                    MaxSelection = 1,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Standard Service Team", AdditionalPrice = 80, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Extended Service Team", AdditionalPrice = 140, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                },
                new CustomizationGroup
                {
                    GroupName = "Setup Type",
                    GroupType = "SingleSelect",
                    MinSelection = 1,
                    MaxSelection = 1,
                    IsRequired = true,
                    IsDeleted = false,
                    DeletedAt = null,
                    Options = new List<CustomizationOption>
                    {
                        new CustomizationOption { OptionName = "Buffet Setup", AdditionalPrice = 50, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null },
                        new CustomizationOption { OptionName = "Plated Service Setup", AdditionalPrice = 80, IsDefaultSelected = false, IsDeleted = false, DeletedAt = null }
                    }
                }
            };
        }

        private record PackageTemplate(
            string EventType,
            string Name,
            string PackageCategory,
            decimal Price,
            int MinimumGuestCount,
            int MaximumGuestCount,
            string Description,
            string ServiceDetails);

        private record CatererSeedItem(
            string Email,
            string CompanyName,
            string District,
            string Address,
            string Phone,
            double Latitude,
            double Longitude);
    }
}