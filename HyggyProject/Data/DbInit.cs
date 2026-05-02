using HyggyProject.Models;
using HyggyProject.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HyggyProject.Data
{
    public static class DbInit
    {
        public static async Task InitializeAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in new[] { "Admin", "User" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await EnsureUserAsync(
                userManager,
                email: "admin@hyggy.com",
                password: "Admin123!",
                role: "Admin",
                fullName: "Hyggy Admin",
                subscribeToNews: true,
                findPastOrders: true);

            await EnsureUserAsync(
                userManager,
                email: "demo@hyggy.com",
                password: "User123!",
                role: "User",
                fullName: "Demo User",
                subscribeToNews: true,
                findPastOrders: false);
        }

        public static async Task InitializeContentAsync(ApplicationContext context)
        {
            if (!await context.Categories.AnyAsync())
            {
                await context.Categories.AddRangeAsync(
                    new Category { Name = "Kitchen", Slug = "kitchen", Description = "Tables, chairs, and kitchen storage.", Image = "/images/kitchen.png" },
                    new Category { Name = "Bedroom", Slug = "bedroom", Description = "Beds, wardrobes, and cozy essentials.", Image = "/images/bedroom.png" },
                    new Category { Name = "Living Room", Slug = "living-room", Description = "Sofas, coffee tables, and lounge furniture.", Image = "/images/muuto.png" },
                    new Category { Name = "Office", Slug = "office", Description = "Desks, task chairs, and workspace essentials.", Image = "/images/office.png" },
                    new Category { Name = "Bathroom", Slug = "bathroom", Description = "Storage and accessories for bathrooms.", Image = "/images/bathroom.png" },
                    new Category { Name = "Garden", Slug = "garden", Description = "Outdoor furniture and decor.", Image = "/images/Garden.png" }
                );

                await context.SaveChangesAsync();
            }

            await EnsureCategoryAsync(context, "Kitchen", "kitchen", "Tables, chairs, and kitchen storage.", "/images/kitchen.png");
            await EnsureCategoryAsync(context, "Bedroom", "bedroom", "Beds, wardrobes, and cozy essentials.", "/images/bedroom.png");
            await EnsureCategoryAsync(context, "Living Room", "living-room", "Sofas, coffee tables, and lounge furniture.", "/images/muuto.png");
            await EnsureCategoryAsync(context, "Office", "office", "Desks, task chairs, and workspace essentials.", "/images/office.png");
            await EnsureCategoryAsync(context, "Bathroom", "bathroom", "Storage and accessories for bathrooms.", "/images/bathroom.png");
            await EnsureCategoryAsync(context, "Garden", "garden", "Outdoor furniture and decor.", "/images/Garden.png");
            await EnsureCategoryAsync(context, "Kids", "kids", "Furniture and decor for children's rooms.", "/images/bedroom.png");
            await EnsureCategoryAsync(context, "Dining", "dining", "Dining tables, chairs, and sets.", "/images/kitchen.png");
            await EnsureCategoryAsync(context, "Hallway", "hallway", "Storage and practical furniture for entrances.", "/images/office.png");
            await EnsureCategoryAsync(context, "Laundry", "laundry", "Laundry room storage and accessories.", "/images/bathroom.png");
            await EnsureCategoryAsync(context, "Storage", "storage", "Wardrobes, shelves, and home organization.", "/images/vitalynia.png");
            await EnsureCategoryAsync(context, "Sleep", "sleep", "Mattresses, pillows, and sleep essentials.", "/images/bedroom.png");
            await context.SaveChangesAsync();

            if (!await context.Products.AnyAsync())
            {
                var kitchen = await context.Categories.FirstAsync(x => x.Slug == "kitchen");

                await context.Products.AddRangeAsync(
                    new Product
                    {
                        Article = "3605035",
                        Name = "BISTRUP Dining Chair",
                        Slug = SlugGenerator.ToSlug("bistrup-chair"),
                        Brand = "BISTRUP",
                        Price = 60m,
                        OldPrice = 100m,
                        InStock = true,
                        HasDelivery = true,
                        ShortDescription = "A compact olive dining chair with oak accents for modern kitchens.",
                        Description = "The BISTRUP dining chair combines a soft upholstered seat, oak details, and a clean Scandinavian silhouette.",
                        PromoEndDate = new DateTime(2026, 4, 30, 23, 59, 59, DateTimeKind.Utc),
                        IsAlwaysLowPrice = false,
                        IsNew = true,
                        IsGreatDeal = true,
                        CategoryId = kitchen.Id,
                        CreatedAt = new DateTime(2026, 4, 1, 10, 0, 0, DateTimeKind.Utc),
                        UpdatedAt = new DateTime(2026, 4, 1, 10, 0, 0, DateTimeKind.Utc),
                        Images = new List<ProductImage>
                        {
                            new() { Url = "/images/muuto.png", IsMain = true, SortOrder = 0 },
                            new() { Url = "/images/office.png", IsMain = false, SortOrder = 1 },
                            new() { Url = "/images/Garden.png", IsMain = false, SortOrder = 2 }
                        },
                        Characteristics = new List<ProductCharacteristic>
                        {
                            new() { Label = "Material", Value = "Polyester, plywood, steel", SortOrder = 0 },
                            new() { Label = "Color", Value = "Olive, oak", SortOrder = 1 },
                            new() { Label = "Weight", Value = "4 kg", SortOrder = 2 }
                        },
                        Reviews = new List<Review>
                        {
                            new() { Author = "Olena", Rating = 3, Text = "Nice shape and color, but I wish the seat were a little softer.", CreatedAt = new DateTime(2026, 4, 12, 9, 30, 0, DateTimeKind.Utc) },
                            new() { Author = "Andrii", Rating = 5, Text = "Bought several for our kitchen and they look great together.", CreatedAt = new DateTime(2026, 4, 18, 14, 15, 0, DateTimeKind.Utc) }
                        }
                    },
                    new Product
                    {
                        Article = "908312",
                        Name = "BISTRUP Kitchen Sofa",
                        Slug = SlugGenerator.ToSlug("bistrup-sofa"),
                        Brand = "BISTRUP",
                        Price = 70m,
                        OldPrice = 100m,
                        InStock = true,
                        HasDelivery = false,
                        ShortDescription = "A space-saving bench sofa made for compact dining zones.",
                        Description = "The BISTRUP kitchen sofa adds extra seating without overwhelming the room and pairs well with oak dining tables.",
                        PromoEndDate = new DateTime(2026, 4, 30, 23, 59, 59, DateTimeKind.Utc),
                        IsAlwaysLowPrice = false,
                        IsNew = false,
                        IsGreatDeal = true,
                        CategoryId = kitchen.Id,
                        CreatedAt = new DateTime(2026, 4, 3, 10, 0, 0, DateTimeKind.Utc),
                        UpdatedAt = new DateTime(2026, 4, 3, 10, 0, 0, DateTimeKind.Utc),
                        Images = new List<ProductImage>
                        {
                            new() { Url = "/images/muuto.png", IsMain = true, SortOrder = 0 },
                            new() { Url = "/images/office.png", IsMain = false, SortOrder = 1 },
                            new() { Url = "/images/Garden.png", IsMain = false, SortOrder = 2 }
                        },
                        Characteristics = new List<ProductCharacteristic>
                        {
                            new() { Label = "Material", Value = "Polyester, plywood, steel", SortOrder = 0 },
                            new() { Label = "Color", Value = "Olive, oak", SortOrder = 1 },
                            new() { Label = "Weight", Value = "10 kg", SortOrder = 2 }
                        },
                        Reviews = new List<Review>
                        {
                            new() { Author = "Olena", Rating = 2, Text = "The bench looks lovely, but it arrived later than expected.", CreatedAt = new DateTime(2026, 4, 8, 11, 0, 0, DateTimeKind.Utc) },
                            new() { Author = "Andrii", Rating = 4, Text = "Comfortable enough for breakfast seating and easy to wipe clean.", CreatedAt = new DateTime(2026, 4, 20, 15, 20, 0, DateTimeKind.Utc) }
                        }
                    },
                    new Product
                    {
                        Article = "1048239",
                        Name = "VEDBO Dining Table",
                        Slug = SlugGenerator.ToSlug("vedbo-dining-table"),
                        Brand = "VEDBO",
                        Price = 250m,
                        OldPrice = 320m,
                        InStock = true,
                        HasDelivery = true,
                        ShortDescription = "A white oak dining table with a durable matte surface.",
                        Description = "VEDBO offers a clean dining surface that resists fingerprints and works well in both modern and classic kitchens.",
                        PromoEndDate = new DateTime(2026, 5, 15, 23, 59, 59, DateTimeKind.Utc),
                        IsAlwaysLowPrice = false,
                        IsNew = true,
                        IsGreatDeal = false,
                        CategoryId = kitchen.Id,
                        CreatedAt = new DateTime(2026, 4, 5, 10, 0, 0, DateTimeKind.Utc),
                        UpdatedAt = new DateTime(2026, 4, 5, 10, 0, 0, DateTimeKind.Utc),
                        Images = new List<ProductImage>
                        {
                            new() { Url = "/images/office.png", IsMain = true, SortOrder = 0 },
                            new() { Url = "/images/muuto.png", IsMain = false, SortOrder = 1 },
                            new() { Url = "/images/Garden.png", IsMain = false, SortOrder = 2 }
                        },
                        Characteristics = new List<ProductCharacteristic>
                        {
                            new() { Label = "Material", Value = "MDF, solid oak, acrylic lacquer", SortOrder = 0 },
                            new() { Label = "Color", Value = "White, natural oak", SortOrder = 1 },
                            new() { Label = "Seats", Value = "Up to 6 people", SortOrder = 2 }
                        },
                        Reviews = new List<Review>
                        {
                            new() { Author = "Mariia", Rating = 5, Text = "Looks premium, feels stable, and the matte top really helps with fingerprints.", CreatedAt = new DateTime(2026, 4, 21, 10, 45, 0, DateTimeKind.Utc) }
                        }
                    }
                );

                await context.SaveChangesAsync();
            }

            var categoriesBySlug = await context.Categories
                .AsNoTracking()
                .ToDictionaryAsync(x => x.Slug, x => x.Id);

            await EnsureProductSeedAsync(context, categoriesBySlug, new ProductSeed(
                Article: "4401201",
                Name: "NORA Bed Frame",
                Slug: "nora-bed-frame",
                Brand: "NORA",
                Price: 430m,
                OldPrice: 520m,
                InStock: true,
                HasDelivery: true,
                ShortDescription: "An upholstered bed frame with a soft headboard for calmer bedrooms.",
                Description: "NORA combines a padded headboard, sturdy wooden slats, and a neutral textile finish that fits both modern and classic bedrooms.",
                PromoEndDate: new DateTime(2026, 5, 20, 23, 59, 59, DateTimeKind.Utc),
                IsAlwaysLowPrice: false,
                IsNew: true,
                IsGreatDeal: true,
                CategorySlug: "bedroom",
                ImageUrls: new[] { "/images/bedroom.png", "/images/about_us.png" },
                Characteristics: new[]
                {
                    new ProductCharacteristicSeed("Material", "Pine, plywood, polyester"),
                    new ProductCharacteristicSeed("Size", "160 x 200 cm"),
                    new ProductCharacteristicSeed("Color", "Warm beige")
                },
                Reviews: new[]
                {
                    new ReviewSeed("Iryna", 5, "The headboard is comfortable and the frame feels very stable.")
                }));

            await EnsureProductSeedAsync(context, categoriesBySlug, new ProductSeed(
                Article: "5509912",
                Name: "LINDO Bathroom Cabinet",
                Slug: "lindo-bathroom-cabinet",
                Brand: "LINDO",
                Price: 145m,
                OldPrice: 179m,
                InStock: true,
                HasDelivery: true,
                ShortDescription: "Slim bathroom storage with oak-effect fronts and moisture-resistant shelves.",
                Description: "LINDO adds practical vertical storage for towels and cosmetics while keeping a light Scandinavian silhouette.",
                PromoEndDate: new DateTime(2026, 5, 12, 23, 59, 59, DateTimeKind.Utc),
                IsAlwaysLowPrice: false,
                IsNew: false,
                IsGreatDeal: true,
                CategorySlug: "bathroom",
                ImageUrls: new[] { "/images/bathroom.png", "/images/office.png" },
                Characteristics: new[]
                {
                    new ProductCharacteristicSeed("Material", "MDF, foil finish"),
                    new ProductCharacteristicSeed("Height", "180 cm"),
                    new ProductCharacteristicSeed("Shelves", "4 adjustable shelves")
                },
                Reviews: new[]
                {
                    new ReviewSeed("Tetiana", 4, "Easy to assemble and much better than open shelves in a small bathroom.")
                }));

            await EnsureProductSeedAsync(context, categoriesBySlug, new ProductSeed(
                Article: "6610430",
                Name: "ARILD Work Desk",
                Slug: "arild-work-desk",
                Brand: "ARILD",
                Price: 260m,
                OldPrice: 315m,
                InStock: true,
                HasDelivery: true,
                ShortDescription: "A compact desk with cable storage for home offices and study corners.",
                Description: "ARILD keeps the workspace clean with a rear cable tray, durable top, and room for a monitor plus accessories.",
                PromoEndDate: new DateTime(2026, 5, 18, 23, 59, 59, DateTimeKind.Utc),
                IsAlwaysLowPrice: false,
                IsNew: true,
                IsGreatDeal: false,
                CategorySlug: "office",
                ImageUrls: new[] { "/images/office.png", "/images/about_us.png" },
                Characteristics: new[]
                {
                    new ProductCharacteristicSeed("Material", "Steel, laminated particleboard"),
                    new ProductCharacteristicSeed("Width", "120 cm"),
                    new ProductCharacteristicSeed("Feature", "Hidden cable shelf")
                },
                Reviews: new[]
                {
                    new ReviewSeed("Dmytro", 5, "Great proportions for a small office and enough depth for dual use.")
                }));

            await EnsureProductSeedAsync(context, categoriesBySlug, new ProductSeed(
                Article: "7724108",
                Name: "FJORD Lounge Sofa",
                Slug: "fjord-lounge-sofa",
                Brand: "FJORD",
                Price: 690m,
                OldPrice: 820m,
                InStock: true,
                HasDelivery: true,
                ShortDescription: "A deep-seat sofa with textured upholstery for quiet living rooms.",
                Description: "FJORD offers generous proportions, clean lines, and a textured weave designed for relaxed everyday lounging.",
                PromoEndDate: new DateTime(2026, 5, 30, 23, 59, 59, DateTimeKind.Utc),
                IsAlwaysLowPrice: false,
                IsNew: true,
                IsGreatDeal: true,
                CategorySlug: "living-room",
                ImageUrls: new[] { "/images/vitalynia.png", "/images/muuto.png" },
                Characteristics: new[]
                {
                    new ProductCharacteristicSeed("Seats", "3"),
                    new ProductCharacteristicSeed("Fabric", "Polyester blend"),
                    new ProductCharacteristicSeed("Color", "Light sand")
                },
                Reviews: new[]
                {
                    new ReviewSeed("Maksym", 4, "Looks premium and the seat depth is excellent for evenings at home.")
                }));

            await EnsureProductSeedAsync(context, categoriesBySlug, new ProductSeed(
                Article: "8832204",
                Name: "SOLA Garden Set",
                Slug: "sola-garden-set",
                Brand: "SOLA",
                Price: 510m,
                OldPrice: 640m,
                InStock: true,
                HasDelivery: true,
                ShortDescription: "Weather-ready lounge chairs and table for patios, balconies, and terraces.",
                Description: "SOLA includes two woven chairs and a compact side table with powder-coated frames for outdoor use.",
                PromoEndDate: new DateTime(2026, 6, 15, 23, 59, 59, DateTimeKind.Utc),
                IsAlwaysLowPrice: false,
                IsNew: false,
                IsGreatDeal: true,
                CategorySlug: "garden",
                ImageUrls: new[] { "/images/Garden.png", "/images/about_us.png" },
                Characteristics: new[]
                {
                    new ProductCharacteristicSeed("Set", "2 chairs + 1 table"),
                    new ProductCharacteristicSeed("Frame", "Powder-coated steel"),
                    new ProductCharacteristicSeed("Use", "Outdoor")
                },
                Reviews: new[]
                {
                    new ReviewSeed("Oksana", 5, "Very nice balcony set, light enough to move and easy to clean.")
                }));

            await context.SaveChangesAsync();

            if (!await context.Warehouses.AnyAsync())
            {
                await context.Warehouses.AddRangeAsync(
                    new Warehouse
                    {
                        Name = "Main warehouse",
                        Address = "2A Pivnichnyi Boulevard, Ivano-Frankivsk",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Warehouse
                    {
                        Name = "Kyiv center warehouse",
                        Address = "18 Ovrutska Street, Kyiv",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                );

                await context.SaveChangesAsync();
            }

            await EnsureWarehouseAsync(context, "Main warehouse", "2A Pivnichnyi Boulevard, Ivano-Frankivsk");
            await EnsureWarehouseAsync(context, "Kyiv center warehouse", "18 Ovrutska Street, Kyiv");
            await EnsureWarehouseAsync(context, "Zhytomyr store warehouse", "5 Mykhaila Hrushevskoho Street, Zhytomyr");
            await EnsureWarehouseAsync(context, "Vinnytsia store warehouse", "12 Soborna Street, Vinnytsia");
            await EnsureWarehouseAsync(context, "Cherkasy store warehouse", "208 Shevchenka Boulevard, Cherkasy");
            await context.SaveChangesAsync();

            if (!await context.Stores.AnyAsync())
            {
                context.Stores.AddRange(
                    new StoreLocation
                    {
                        Name = "HYGGY Ivano-Frankivsk, TC Arsen",
                        City = "Ivano-Frankivsk",
                        Address = "2A Pivnichnyi Boulevard",
                        Warehouse = "Main warehouse",
                        Image = "/images/office.png",
                        Schedule = BuildSchedule("10:00", "19:00"),
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new StoreLocation
                    {
                        Name = "HYGGY Kyiv, TC Promenada",
                        City = "Kyiv",
                        Address = "18 Ovrutska Street",
                        Warehouse = "Kyiv center warehouse",
                        Image = "/images/about_us.png",
                        Schedule = new StoreSchedule
                        {
                            Mon = new ScheduleEntry { Start = "10:00", End = "20:00" },
                            Tue = new ScheduleEntry { Start = "10:00", End = "20:00" },
                            Wed = new ScheduleEntry { Start = "10:00", End = "20:00" },
                            Thu = new ScheduleEntry { Start = "10:00", End = "20:00" },
                            Fri = new ScheduleEntry { Start = "10:00", End = "20:00" },
                            Sat = new ScheduleEntry { Start = "10:00", End = "18:00" },
                            Sun = new ScheduleEntry { Start = "11:00", End = "17:00" }
                        },
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                );

                await context.SaveChangesAsync();
            }

            await EnsureStoreSeedAsync(
                context,
                "HYGGY Ivano-Frankivsk, TC Arsen",
                "Ivano-Frankivsk",
                "2A Pivnichnyi Boulevard",
                "Main warehouse",
                "/images/shops/shop-interior.png",
                BuildSchedule("10:00", "19:00"));
            await EnsureStoreSeedAsync(
                context,
                "HYGGY Kyiv, TC Promenada",
                "Kyiv",
                "18 Ovrutska Street",
                "Kyiv center warehouse",
                "/images/shops/shop-interior.png",
                new StoreSchedule
                {
                    Mon = new ScheduleEntry { Start = "10:00", End = "20:00" },
                    Tue = new ScheduleEntry { Start = "10:00", End = "20:00" },
                    Wed = new ScheduleEntry { Start = "10:00", End = "20:00" },
                    Thu = new ScheduleEntry { Start = "10:00", End = "20:00" },
                    Fri = new ScheduleEntry { Start = "10:00", End = "20:00" },
                    Sat = new ScheduleEntry { Start = "10:00", End = "18:00" },
                    Sun = new ScheduleEntry { Start = "11:00", End = "17:00" }
                });
            await EnsureStoreSeedAsync(
                context,
                "HYGGY Zhytomyr, TC Oldi",
                "Zhytomyr",
                "5 Mykhaila Hrushevskoho Street",
                "Zhytomyr store warehouse",
                "/images/shops/shop-interior.png",
                BuildSchedule("10:00", "20:00"));
            await EnsureStoreSeedAsync(
                context,
                "HYGGY Vinnytsia",
                "Vinnytsia",
                "12 Soborna Street",
                "Vinnytsia store warehouse",
                "/images/shops/shop-interior.png",
                BuildSchedule("10:00", "20:00"));
            await EnsureStoreSeedAsync(
                context,
                "HYGGY Cherkasy",
                "Cherkasy",
                "208 Shevchenka Boulevard",
                "Cherkasy store warehouse",
                "/images/shops/shop-interior.png",
                BuildSchedule("10:00", "20:00"));
            await context.SaveChangesAsync();

            if (!await context.Employees.AnyAsync())
            {
                context.Employees.AddRange(
                    new Employee
                    {
                        Name = "Ivan Hyhha",
                        Login = "ivan@hyggy.com",
                        Pin = "111",
                        Position = "Owner",
                        Store = "HYGGY Ivano-Frankivsk, TC Arsen",
                        Phone = "+380501112233",
                        LastLogin = "30 August, 15:25",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new Employee
                    {
                        Name = "Anna Melnyk",
                        Login = "anna@hyggy.com",
                        Pin = "222",
                        Position = "Store manager",
                        Store = "HYGGY Kyiv, TC Promenada",
                        Phone = "+380671234567",
                        LastLogin = "28 April, 10:10",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                );

                await context.SaveChangesAsync();
            }

            if (!await context.BlogPosts.AnyAsync())
            {
                context.BlogPosts.AddRange(
                    new BlogPost
                    {
                        Title = "How to care for solid wood furniture",
                        MainCategory = "Для дому",
                        CoverImage = "https://images.unsplash.com/photo-1604578762246-41134e37f9cc?w=800&q=80",
                        Popularity = 500,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Keywords = new List<BlogKeyword>
                        {
                            new() { Value = "wood", SortOrder = 0 },
                            new() { Value = "care", SortOrder = 1 }
                        },
                        Content = new List<BlogContentBlock>
                        {
                            new() { Type = "text", Value = "Solid wood furniture lasts longer when cleaned with soft fabrics and mild products.", SortOrder = 0 }
                        }
                    },
                    new BlogPost
                    {
                        Title = "5 ideas for a cozy garden lounge zone",
                        MainCategory = "Для саду",
                        CoverImage = "https://images.unsplash.com/photo-1533090161767-e6ffed986c88?w=800&q=80",
                        Popularity = 350,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Content = new List<BlogContentBlock>
                        {
                            new() { Type = "text", Value = "Layer textiles, add warm lights, and choose weather-ready seating to create a calm garden lounge.", SortOrder = 0 }
                        }
                    },
                    new BlogPost
                    {
                        Title = "Which mattress firmness fits your sleep style",
                        MainCategory = "Для сну",
                        CoverImage = "https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?w=800&q=80",
                        Popularity = 420,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        Content = new List<BlogContentBlock>
                        {
                            new() { Type = "text", Value = "Side sleepers often prefer softer support, while back sleepers usually need a medium or firmer feel.", SortOrder = 0 }
                        }
                    }
                );

                await context.SaveChangesAsync();
            }

            var blogSeeds = new[]
            {
                new BlogSeed(
                    "How to care for solid wood furniture",
                    "Р”Р»СЏ РґРѕРјСѓ",
                    "/images/blog-categories/home-living.png",
                    620,
                    new[] { "wood", "care", "living room" },
                    "Solid wood furniture keeps its character for years when it is protected from standing water, direct heat, and abrasive cleaning products.\n\nUse a soft dry cloth for everyday dust and a slightly damp cloth for deeper cleaning. Finish by drying the surface so the grain stays smooth."),
                new BlogSeed(
                    "Interior trends for calm homes",
                    "Р”Р»СЏ РґРѕРјСѓ",
                    "/images/blog-categories/home-bedroom.png",
                    560,
                    new[] { "interior", "trends", "home" },
                    "A calm interior starts with clear storage, balanced lighting, and furniture that fits the rhythm of the room.\n\nChoose one visual accent and let practical pieces stay quieter. The result feels designed without making everyday life harder."),
                new BlogSeed(
                    "Furniture for a compact apartment",
                    "Р”Р»СЏ РґРѕРјСѓ",
                    "/images/blog-categories/home-office.png",
                    530,
                    new[] { "small space", "storage", "apartment" },
                    "Compact rooms work best when every object has more than one job: a bench with storage, a desk with cable space, or shelves that also divide zones.\n\nKeep walking paths open and place taller storage near walls to make the center of the room feel lighter."),
                new BlogSeed(
                    "Kitchen lighting that makes evenings softer",
                    "Р”Р»СЏ РґРѕРјСѓ",
                    "/images/blog-categories/home-kitchen.png",
                    500,
                    new[] { "kitchen", "lighting", "comfort" },
                    "Layered kitchen lighting helps the room shift from cooking mode to dinner mode.\n\nUse direct light over the worktop, warmer light near the table, and small accent light where glass, ceramic, or wood can catch a gentle glow."),
                new BlogSeed(
                    "Bathroom storage without visual noise",
                    "Р”Р»СЏ РґРѕРјСѓ",
                    "/images/blog-categories/home-bathroom.png",
                    470,
                    new[] { "bathroom", "storage", "organization" },
                    "Bathrooms feel larger when daily items disappear into shallow cabinets and repeated containers.\n\nChoose moisture-resistant surfaces and leave only the objects you use every morning in sight."),
                new BlogSeed(
                    "5 ideas for a cozy garden lounge zone",
                    "Р”Р»СЏ СЃР°РґСѓ",
                    "/images/blog-categories/garden-outdoor.png",
                    610,
                    new[] { "garden", "lounge", "outdoor" },
                    "A garden lounge becomes comfortable when seating, shade, side tables, and lighting are planned together.\n\nAdd washable textiles and a weather-ready table so the space works for both coffee and long evening conversations."),
                new BlogSeed(
                    "Balcony furniture for small outdoor spaces",
                    "Р”Р»СЏ СЃР°РґСѓ",
                    "/images/blog-categories/garden-balcony.png",
                    540,
                    new[] { "balcony", "outdoor", "compact" },
                    "A balcony does not need much furniture to feel complete. A foldable table, two light chairs, and vertical planting can create a full outdoor corner.\n\nMeasure the door swing and leave enough space to move around the seating."),
                new BlogSeed(
                    "Outdoor materials that handle weather",
                    "Р”Р»СЏ СЃР°РґСѓ",
                    "/images/blog-categories/garden-care.png",
                    510,
                    new[] { "materials", "weather", "care" },
                    "Powder-coated metal, treated wood, and woven synthetic fibers are reliable outdoor choices when they are cleaned and stored correctly.\n\nCovers help, but airflow is just as important because trapped moisture can damage cushions and frames."),
                new BlogSeed(
                    "Holiday table ideas for the terrace",
                    "Р”Р»СЏ СЃР°РґСѓ",
                    "/images/blog-categories/garden-holidays.png",
                    480,
                    new[] { "holiday", "terrace", "table" },
                    "A terrace table feels special when the basics are simple and repeatable: stable seating, practical dishes, and one natural centerpiece.\n\nUse trays to move food outside quickly and lanterns to keep the table warm after sunset."),
                new BlogSeed(
                    "How to protect outdoor cushions",
                    "Р”Р»СЏ СЃР°РґСѓ",
                    "/images/blog-categories/garden-outdoor.png",
                    455,
                    new[] { "cushions", "garden", "care" },
                    "Outdoor cushions last longer when they dry fully between uses and are brushed before dirt settles into the fabric.\n\nStore them indoors during heavy rain and wash removable covers according to the fabric label."),
                new BlogSeed(
                    "Which mattress firmness fits your sleep style",
                    "Р”Р»СЏ СЃРЅСѓ",
                    "/images/blog-categories/sleep-mattress.png",
                    650,
                    new[] { "mattress", "sleep", "firmness" },
                    "Side sleepers often need a little more softness around shoulders and hips, while back sleepers usually feel better with medium support.\n\nThe right mattress keeps the spine relaxed without making the body sink too deeply."),
                new BlogSeed(
                    "How to choose a pillow height",
                    "Р”Р»СЏ СЃРЅСѓ",
                    "/images/blog-categories/sleep-pillows.png",
                    590,
                    new[] { "pillow", "sleep", "support" },
                    "Pillow height should fill the space between your head and the mattress without bending the neck up or down.\n\nIf you change mattress firmness, revisit the pillow too because the shoulder sinks differently."),
                new BlogSeed(
                    "Blankets for every season",
                    "Р”Р»СЏ СЃРЅСѓ",
                    "/images/blog-categories/sleep-blankets.png",
                    540,
                    new[] { "blanket", "season", "comfort" },
                    "A breathable blanket is easier to layer than one heavy cover used all year.\n\nChoose lighter fills for summer, warmer fills for winter, and keep a washable throw nearby for flexible evenings."),
                new BlogSeed(
                    "Sleep health and bedroom air",
                    "Р”Р»СЏ СЃРЅСѓ",
                    "/images/blog-categories/sleep-health.png",
                    500,
                    new[] { "health", "air", "bedroom" },
                    "Bedroom comfort depends on more than the bed. Fresh air, a steady temperature, and washable textiles all help sleep feel easier.\n\nKeep the room aired out and avoid storing too many dusty items close to the bed."),
                new BlogSeed(
                    "Simple mattress care habits",
                    "Р”Р»СЏ СЃРЅСѓ",
                    "/images/blog-categories/sleep-care.png",
                    470,
                    new[] { "mattress", "care", "cleaning" },
                    "Use a washable protector, rotate the mattress when the manufacturer recommends it, and let bedding air before making the bed.\n\nSmall habits prevent moisture buildup and keep the sleep surface fresher for longer.")
            };

            foreach (var blogSeed in blogSeeds)
            {
                await EnsureBlogSeedAsync(context, blogSeed);
            }

            await context.SaveChangesAsync();

            if (!await context.StockItems.AnyAsync())
            {
                var products = await context.Products
                    .Include(x => x.Category)
                    .OrderBy(x => x.Id)
                    .Take(3)
                    .ToListAsync();

                var first = products.ElementAtOrDefault(0);
                var second = products.ElementAtOrDefault(1);
                var third = products.ElementAtOrDefault(2);

                if (first != null)
                {
                    context.StockItems.Add(new StockItem
                    {
                        ProductId = first.Id,
                        Name = first.Name,
                        Category = first.Category.Name,
                        Warehouse = "Main warehouse",
                        Quantity = 25,
                        CostPrice = first.Price,
                        MinimumLimit = 2,
                        UpdatedAt = DateTime.UtcNow
                    });
                }

                if (second != null)
                {
                    context.StockItems.Add(new StockItem
                    {
                        ProductId = second.Id,
                        Name = second.Name,
                        Category = second.Category.Name,
                        Warehouse = "Main warehouse",
                        Quantity = 18,
                        CostPrice = second.Price,
                        MinimumLimit = 2,
                        UpdatedAt = DateTime.UtcNow
                    });
                }

                if (third != null)
                {
                    context.StockItems.Add(new StockItem
                    {
                        ProductId = third.Id,
                        Name = third.Name,
                        Category = third.Category.Name,
                        Warehouse = "Kyiv center warehouse",
                        Quantity = 9,
                        CostPrice = third.Price,
                        MinimumLimit = 1,
                        UpdatedAt = DateTime.UtcNow
                    });
                }

                await context.SaveChangesAsync();
            }

            if (!await context.Supplies.AnyAsync())
            {
                var product = await context.Products.OrderBy(x => x.Id).FirstAsync();

                context.Supplies.Add(new SupplyRecord
                {
                    Date = new DateTime(2026, 4, 26, 12, 41, 0, DateTimeKind.Utc),
                    Supplier = product.Brand,
                    Warehouse = "Main warehouse",
                    Comment = "Initial seeded supply",
                    Status = "Неоплачено",
                    Amount = 6720,
                    ProductName = product.Name,
                    Items = new List<SupplyItem>
                    {
                        new()
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            Packaging = "шт",
                            Quantity = 12,
                            UnitPrice = product.Price,
                            AmountWithoutTax = 12 * product.Price,
                            Tax = 0,
                            TotalAmount = 12 * product.Price
                        }
                    }
                });

                await context.SaveChangesAsync();
            }

            if (!await context.Transfers.AnyAsync())
            {
                var products = await context.Products.OrderBy(x => x.Id).Take(2).ToListAsync();
                if (products.Count >= 2)
                {
                    context.Transfers.Add(new TransferRecord
                    {
                        Date = new DateTime(2026, 4, 26, 14, 20, 0, DateTimeKind.Utc),
                        WarehouseFrom = "Main warehouse",
                        WarehouseTo = "Kyiv center warehouse",
                        Comment = string.Empty,
                        Employee = "Ivan Hyhha",
                        Amount = products[0].Price * 4 + products[1].Price * 3,
                        ProductName = $"{products[0].Name}, {products[1].Name}",
                        Items = new List<TransferItem>
                        {
                            new()
                            {
                                ProductId = products[0].Id,
                                ProductName = products[0].Name,
                                Packing = "шт",
                                Quantity = 4,
                                UnitPrice = products[0].Price,
                                LineAmount = products[0].Price * 4
                            },
                            new()
                            {
                                ProductId = products[1].Id,
                                ProductName = products[1].Name,
                                Packing = "упаковка",
                                Quantity = 3,
                                UnitPrice = products[1].Price,
                                LineAmount = products[1].Price * 3
                            }
                        }
                    });

                    await context.SaveChangesAsync();
                }
            }

            if (!await context.WriteOffs.AnyAsync())
            {
                var product = await context.Products.OrderBy(x => x.Id).FirstAsync();

                context.WriteOffs.Add(new WriteOffRecord
                {
                    Date = new DateTime(2026, 4, 25, 22, 37, 0, DateTimeKind.Utc),
                    Warehouse = "Main warehouse",
                    Reason = "Брак",
                    Comment = "Seeded write-off example",
                    Employee = "Ivan Hyhha",
                    Amount = product.Price * 2,
                    ProductName = product.Name,
                    Items = new List<WriteOffItem>
                    {
                        new()
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            Packing = "шт",
                            Quantity = 2,
                            Details = "Damaged during storage",
                            UnitPrice = product.Price,
                            LineAmount = product.Price * 2
                        }
                    }
                });

                await context.SaveChangesAsync();
            }

            if (!await context.Orders.AnyAsync())
            {
                var demoUser = await context.Users.FirstOrDefaultAsync(x => x.Email == "demo@hyggy.com");
                var firstProduct = await context.Products
                    .Include(x => x.Category)
                    .Include(x => x.Images)
                    .OrderBy(x => x.Id)
                    .FirstAsync();

                context.Orders.Add(new Order
                {
                    UserId = demoUser?.Id,
                    Status = "Completed",
                    TotalAmount = firstProduct.Price * 2,
                    CreatedAt = new DateTime(2026, 4, 24, 12, 15, 0, DateTimeKind.Utc),
                    UpdatedAt = new DateTime(2026, 4, 24, 12, 15, 0, DateTimeKind.Utc),
                    Details = new OrderDetails
                    {
                        Address = new OrderAddress
                        {
                            FirstName = "Demo",
                            LastName = "User",
                            City = "Kyiv",
                            Street = "Khreshchatyk Street",
                            Building = "1A",
                            Email = demoUser?.Email,
                            Phone = "+380991112233"
                        },
                        Delivery = new OrderDelivery
                        {
                            Type = "nova-poshta-courier",
                            Branch = string.Empty
                        },
                        Payment = new OrderPayment
                        {
                            Method = "card",
                            CardLast4 = "4242",
                            Expiry = "12/28"
                        },
                        ClientOrderId = "HYG-1001"
                    },
                    Items = new List<OrderItem>
                    {
                        new()
                        {
                            ProductId = firstProduct.Id,
                            ProductName = firstProduct.Name,
                            Brand = firstProduct.Brand,
                            Category = firstProduct.Category.Slug,
                            Image = firstProduct.Images.OrderByDescending(x => x.IsMain).ThenBy(x => x.SortOrder).Select(x => x.Url).FirstOrDefault(),
                            Warehouse = "Main warehouse",
                            Quantity = 2,
                            UnitPrice = firstProduct.Price,
                            LineAmount = firstProduct.Price * 2,
                            CostPrice = firstProduct.Price
                        }
                    }
                });

                await context.SaveChangesAsync();
            }
        }

        private static StoreSchedule BuildSchedule(string start, string end)
        {
            return new StoreSchedule
            {
                Mon = new ScheduleEntry { Start = start, End = end },
                Tue = new ScheduleEntry { Start = start, End = end },
                Wed = new ScheduleEntry { Start = start, End = end },
                Thu = new ScheduleEntry { Start = start, End = end },
                Fri = new ScheduleEntry { Start = start, End = end },
                Sat = new ScheduleEntry { Start = start, End = end },
                Sun = new ScheduleEntry { Start = start, End = end }
            };
        }

        private static async Task EnsureWarehouseAsync(
            ApplicationContext context,
            string name,
            string address)
        {
            var warehouse = await context.Warehouses.FirstOrDefaultAsync(x => x.Name == name);
            if (warehouse == null)
            {
                await context.Warehouses.AddAsync(new Warehouse
                {
                    Name = name,
                    Address = address,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });

                return;
            }

            warehouse.Address = address;
            warehouse.UpdatedAt = DateTime.UtcNow;
        }

        private static async Task EnsureStoreSeedAsync(
            ApplicationContext context,
            string name,
            string city,
            string address,
            string warehouse,
            string image,
            StoreSchedule schedule)
        {
            var store = await context.Stores.FirstOrDefaultAsync(x => x.Name == name);
            if (store == null)
            {
                await context.Stores.AddAsync(new StoreLocation
                {
                    Name = name,
                    City = city,
                    Address = address,
                    Warehouse = warehouse,
                    Image = image,
                    Schedule = schedule,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });

                return;
            }

            store.City = city;
            store.Address = address;
            store.Warehouse = warehouse;
            store.Image = image;
            store.Schedule = schedule;
            store.UpdatedAt = DateTime.UtcNow;
        }

        private static async Task EnsureCategoryAsync(
            ApplicationContext context,
            string name,
            string slug,
            string description,
            string image)
        {
            var category = await context.Categories.FirstOrDefaultAsync(x => x.Slug == slug);
            if (category == null)
            {
                await context.Categories.AddAsync(new Category
                {
                    Name = name,
                    Slug = slug,
                    Description = description,
                    Image = image
                });

                return;
            }

            category.Name = name;
            category.Description = description;
            category.Image = image;
        }

        private static async Task EnsureProductSeedAsync(
            ApplicationContext context,
            IReadOnlyDictionary<string, int> categoriesBySlug,
            ProductSeed seed)
        {
            if (!categoriesBySlug.TryGetValue(seed.CategorySlug, out var categoryId))
            {
                return;
            }

            var exists = await context.Products.AnyAsync(x => x.Slug == seed.Slug || x.Article == seed.Article);
            if (exists)
            {
                return;
            }

            await context.Products.AddAsync(new Product
            {
                Article = seed.Article,
                Name = seed.Name,
                Slug = seed.Slug,
                Brand = seed.Brand,
                Price = seed.Price,
                OldPrice = seed.OldPrice,
                InStock = seed.InStock,
                HasDelivery = seed.HasDelivery,
                ShortDescription = seed.ShortDescription,
                Description = seed.Description,
                PromoEndDate = seed.PromoEndDate,
                IsAlwaysLowPrice = seed.IsAlwaysLowPrice,
                IsNew = seed.IsNew,
                IsGreatDeal = seed.IsGreatDeal,
                CategoryId = categoryId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Images = seed.ImageUrls
                    .Select((url, index) => new ProductImage
                    {
                        Url = url,
                        IsMain = index == 0,
                        SortOrder = index
                    })
                    .ToList(),
                Characteristics = seed.Characteristics
                    .Select((item, index) => new ProductCharacteristic
                    {
                        Label = item.Label,
                        Value = item.Value,
                        SortOrder = index
                    })
                    .ToList(),
                Reviews = seed.Reviews
                    .Select(review => new Review
                    {
                        Author = review.Author,
                        Rating = review.Rating,
                        Text = review.Text,
                        CreatedAt = DateTime.UtcNow
                    })
                    .ToList()
            });
        }

        private static async Task EnsureBlogSeedAsync(ApplicationContext context, BlogSeed seed)
        {
            var blog = await context.BlogPosts
                .Include(x => x.Keywords)
                .Include(x => x.Content)
                    .ThenInclude(x => x.Images)
                .FirstOrDefaultAsync(x => x.Title == seed.Title);

            if (blog == null)
            {
                blog = new BlogPost
                {
                    Title = seed.Title,
                    CreatedAt = DateTime.UtcNow
                };

                await context.BlogPosts.AddAsync(blog);
            }
            else
            {
                var alreadyPrepared = !string.IsNullOrWhiteSpace(blog.CoverImage)
                    && !blog.CoverImage.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                    && blog.Content.Any(x => x.Type == "gallery")
                    && blog.Keywords.Any();

                if (alreadyPrepared)
                {
                    return;
                }

                context.BlogKeywords.RemoveRange(blog.Keywords);
                context.BlogContentBlocks.RemoveRange(blog.Content);
                blog.Keywords.Clear();
                blog.Content.Clear();
            }

            blog.MainCategory = seed.MainCategory;
            blog.CoverImage = seed.CoverImage;
            blog.Popularity = seed.Popularity;
            blog.UpdatedAt = DateTime.UtcNow;

            blog.Keywords = seed.Keywords
                .Select((keyword, index) => new BlogKeyword
                {
                    Value = keyword,
                    SortOrder = index
                })
                .ToList();

            blog.Content = new List<BlogContentBlock>
            {
                new()
                {
                    Type = "text",
                    Value = seed.Body,
                    SortOrder = 0
                },
                new()
                {
                    Type = "gallery",
                    SortOrder = 1,
                    Images = new List<BlogContentImage>
                    {
                        new()
                        {
                            Url = seed.CoverImage,
                            SortOrder = 0
                        }
                    }
                }
            };
        }

        private static async Task EnsureUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string role,
            string fullName,
            bool subscribeToNews,
            bool findPastOrders)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user != null)
            {
                user.EmailConfirmed = true;
                user.FullName = fullName;
                user.SubscribeToNews = subscribeToNews;
                user.FindPastOrders = findPastOrders;

                if (!await userManager.IsInRoleAsync(user, role))
                {
                    await userManager.AddToRoleAsync(user, role);
                }

                if (!await userManager.CheckPasswordAsync(user, password))
                {
                    var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
                    await userManager.ResetPasswordAsync(user, resetToken, password);
                }

                await userManager.UpdateAsync(user);
                return;
            }

            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName,
                SubscribeToNews = subscribeToNews,
                FindPastOrders = findPastOrders,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }

        private sealed record ProductSeed(
            string Article,
            string Name,
            string Slug,
            string Brand,
            decimal Price,
            decimal? OldPrice,
            bool InStock,
            bool HasDelivery,
            string ShortDescription,
            string Description,
            DateTime? PromoEndDate,
            bool IsAlwaysLowPrice,
            bool IsNew,
            bool IsGreatDeal,
            string CategorySlug,
            IReadOnlyList<string> ImageUrls,
            IReadOnlyList<ProductCharacteristicSeed> Characteristics,
            IReadOnlyList<ReviewSeed> Reviews);

        private sealed record ProductCharacteristicSeed(string Label, string Value);

        private sealed record ReviewSeed(string Author, int Rating, string Text);

        private sealed record BlogSeed(
            string Title,
            string MainCategory,
            string CoverImage,
            int Popularity,
            IReadOnlyList<string> Keywords,
            string Body);
    }
}
