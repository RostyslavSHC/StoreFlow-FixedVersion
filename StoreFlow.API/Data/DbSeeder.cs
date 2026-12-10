using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Entities;

namespace StoreFlow.API.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context, IServiceProvider services)
        {
            await context.Database.MigrateAsync();

            await SeedSecurityAndCustomersAsync(context, services);
            await SeedCatalogAndInventoryAsync(context);
            await SeedDealsAndCouponsAsync(context);
            await SeedOrdersAndActiveCartsAsync(context);
        }

        private static async Task SeedSecurityAndCustomersAsync(AppDbContext context, IServiceProvider services)
        {
            var roleMgr = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = services.GetRequiredService<UserManager<IdentityUser>>();

            foreach (var role in new[] { "Admin", "User", "Cashier", "Manager" })
            {
                if (!await roleMgr.RoleExistsAsync(role))
                    await roleMgr.CreateAsync(new IdentityRole(role));
            }

            var adminUser = await EnsureUserAsync(userMgr, "admin@pos.local", "Admin123!", "Admin");
            var stdUser = await EnsureUserAsync(userMgr, "user@pos.local", "User123!", "User");
            var testUser = await EnsureUserAsync(userMgr, "user@test.com", "User123!", "User");
            await EnsureUserAsync(userMgr, "cashier@pos.local", "Cashier123!", "Cashier");
            await EnsureUserAsync(userMgr, "cashier2@pos.local", "Cashier123!", "Cashier");
            await EnsureUserAsync(userMgr, "manager@pos.local", "Manager123!", "Manager");

            if (!await context.Customers.AnyAsync())
            {
                context.Customers.AddRange(
                    new CustomerEntity { UserId = adminUser.Id, FirstName = "Admin", LastName = "Manager", Email = "admin@pos.local", Phone = "905-555-0100", Address = "100 Main St N, Brampton, ON", LoyaltyPoints = 500 },
                    new CustomerEntity { UserId = stdUser.Id, FirstName = "Alex", LastName = "Mercer", Email = "user@pos.local", Phone = "905-555-0142", Address = "42 Queen St W, Brampton, ON", LoyaltyPoints = 240 },
                    new CustomerEntity { UserId = testUser.Id, FirstName = "Taylor", LastName = "Brooks", Email = "user@test.com", Phone = "905-555-0188", Address = "88 Hurontario St, Brampton, ON", LoyaltyPoints = 110 },
                    new CustomerEntity { UserId = null, FirstName = "Jordan", LastName = "Lee", Email = "jordan.lee@example.com", Phone = "647-555-0344", Address = "77 Bloor St E, Toronto, ON", LoyaltyPoints = 620 },
                    new CustomerEntity { UserId = null, FirstName = "Maya", LastName = "Patel", Email = "maya.patel@example.com", Phone = "416-555-0219", Address = "15 Steeles Ave W, Brampton, ON", LoyaltyPoints = 310 },
                    new CustomerEntity { UserId = null, FirstName = "Walk-In", LastName = "Guest", Email = "walkin@pos.local", Phone = "905-555-0199", Address = "In-Store Counter", LoyaltyPoints = 0 }
                );
                await context.SaveChangesAsync();
            }
        }

        private static async Task<IdentityUser> EnsureUserAsync(UserManager<IdentityUser> um, string email, string password, string role)
        {
            var user = await um.FindByEmailAsync(email);
            if (user == null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                await um.CreateAsync(user, password);
            }
            if (!await um.IsInRoleAsync(user, role))
                await um.AddToRoleAsync(user, role);
            return user;
        }

        private static async Task SeedCatalogAndInventoryAsync(AppDbContext context)
        {
            if (await context.Categories.AnyAsync()) return;

            var catalogData = new Dictionary<string, Dictionary<string, (string Name, decimal Price, decimal Rating, int Reviews, string Desc)[]>>
            {
                ["Consumer Electronics"] = new()
                {
                    ["Headphones"] = new[]
                    {
                        ("Sony WH-1000XM5 Wireless Noise-Canceling Headphones", 349.99m, 4.9m, 1420, "Industry-leading active noise cancellation with 30-hour battery life and multipoint Bluetooth."),
                        ("Bose QuietComfort Ultra Earbuds", 279.99m, 4.7m, 860, "Spatial audio wireless earbuds with custom acoustic calibration.")
                    },
                    ["TVs & Video"] = new[]
                    {
                        ("LG C4 55-Inch 4K Smart OLED TV", 1299.99m, 4.8m, 640, "Self-lit OLED evo pixels, Dolby Vision, and 120Hz gaming support."),
                        ("Apple TV 4K (128GB Wi-Fi + Ethernet)", 179.99m, 4.9m, 1120, "A15 Bionic streaming media player with HDR10+ and Dolby Atmos.")
                    },
                    ["Home Audio"] = new[]
                    {
                        ("Sonos Beam (Gen 2) Compact Smart Soundbar", 499.99m, 4.7m, 530, "Panoramic Dolby Atmos soundbar with voice control and AirPlay 2."),
                        ("JBL Charge 5 Portable Waterproof Speaker", 149.99m, 4.8m, 1890, "Bold JBL Original Pro Sound with 20 hours of playtime and built-in powerbank.")
                    },
                    ["Cameras & Drones"] = new[]
                    {
                        ("Sony Alpha a7 IV Mirrorless Full-Frame Camera", 2499.99m, 4.9m, 710, "33MP full-frame Exmor R sensor with 4K 60p video and real-time Eye AF."),
                        ("DJI Mini 4 Pro Fly More Combo Drone", 1099.99m, 4.8m, 940, "Under 249g foldable 4K HDR camera drone with omnidirectional obstacle sensing.")
                    }
                },
                ["Home & Kitchen"] = new()
                {
                    ["Kitchen & Dining"] = new[]
                    {
                        ("Breville Barista Express Espresso Machine", 699.99m, 4.8m, 2310, "All-in-one stainless steel espresso maker with integrated conical burr grinder."),
                        ("Le Creuset Enameled Cast Iron Dutch Oven (5.5 Qt)", 389.99m, 4.9m, 975, "Heirloom French cast iron cookware with superior heat retention.")
                    },
                    ["Small Home Appliances"] = new[]
                    {
                        ("Ninja Foodi DualZone 8-Quart Air Fryer", 179.99m, 4.8m, 3140, "2 independent baskets with Smart Finish and Match Cook technology."),
                        ("KitchenAid Artisan Series 5-Quart Stand Mixer", 449.99m, 4.9m, 2850, "Iconic tilt-head metal stand mixer with 10 speeds and flat beater, dough hook, and whip.")
                    },
                    ["Vacuums & Floor Care"] = new[]
                    {
                        ("Dyson V15 Detect Cordless Stick Vacuum", 749.99m, 4.7m, 1180, "Laser illumination reveals microscopic dust with piezo sensor suction adjustment."),
                        ("Roborock Qrevo S Robot Vacuum & Mop", 599.99m, 4.6m, 490, "Self-washing dual spinning mops and 7000Pa HyperForce suction.")
                    }
                },
                ["Personal Computers"] = new()
                {
                    ["Laptops"] = new[]
                    {
                        ("Apple MacBook Air 15-Inch (M3 Chip, 16GB RAM, 512GB SSD)", 1499.99m, 4.9m, 780, "Ultra-thin Liquid Retina laptop with up to 18 hours of battery life."),
                        ("Dell XPS 13 OLED Ultrabook (Core Ultra 7, 16GB, 1TB)", 1349.99m, 4.6m, 410, "CNC machined aluminum chassis with InfinityEdge 3K touch display.")
                    },
                    ["Monitors"] = new[]
                    {
                        ("Dell UltraSharp 27-Inch 4K USB-C Hub Monitor", 579.99m, 4.8m, 620, "IPS Black panel with 90W USB-C power delivery and daisy-chaining."),
                        ("ASUS ROG Swift 27-Inch 240Hz OLED Gaming Monitor", 849.99m, 4.7m, 355, "0.03ms response time QHD OLED panel with G-SYNC compatibility.")
                    },
                    ["External Drives & Storage"] = new[]
                    {
                        ("Samsung T7 Shield 2TB Portable NVMe SSD", 159.99m, 4.8m, 2410, "Rugged IP65 water- and dust-resistant external SSD up to 1,050 MB/s."),
                        ("WD My Cloud Home 4TB Personal Cloud Storage", 199.99m, 4.3m, 510, "Centralized home backup and remote file access.")
                    }
                },
                ["Video Games"] = new()
                {
                    ["Consoles"] = new[]
                    {
                        ("PlayStation 5 Slim Console (Disc Edition)", 499.99m, 4.9m, 3420, "1TB ultra-high-speed SSD with DualSense haptic wireless controller."),
                        ("Nintendo Switch OLED Model (White)", 349.99m, 4.9m, 4120, "Vibrant 7-inch OLED screen with wide adjustable stand and wired LAN dock.")
                    },
                    ["Gaming Accessories"] = new[]
                    {
                        ("Xbox Wireless Controller (Carbon Black)", 59.99m, 4.7m, 2980, "Textured grip, hybrid D-pad, and Bluetooth support for console and PC."),
                        ("SteelSeries Arctis Nova Pro Wireless Headset", 329.99m, 4.7m, 690, "Active noise cancellation with hot-swappable dual battery system.")
                    }
                },
                ["Sports & Outdoors"] = new()
                {
                    ["Exercise & Fitness"] = new[]
                    {
                        ("Bowflex SelectTech 552 Adjustable Dumbbells (Pair)", 429.99m, 4.8m, 1950, "Adjusts from 5 to 52.5 lbs in 2.5-lb increments with a turn of the dial."),
                        ("Garmin Forerunner 265 GPS Running Smartwatch", 449.99m, 4.8m, 830, "AMOLED touchscreen training watch with HRV status and race readiness.")
                    },
                    ["Camping & Hiking"] = new[]
                    {
                        ("YETI Tundra 45 Hard Cooler (Navy)", 325.00m, 4.9m, 1640, "Rotomolded bear-resistant construction with PermaFrost insulation."),
                        ("Coleman Sundome 4-Person Camping Tent", 89.99m, 4.6m, 2230, "WeatherTec welded floors and inverted seams with 10-minute setup.")
                    }
                },
                ["Clothing, Shoes & Jewelry"] = new()
                {
                    ["Athletic Shoes"] = new[]
                    {
                        ("Nike Air Zoom Pegasus 41 Running Shoes", 139.99m, 4.7m, 920, "Dual Air Zoom units with ReactX foam midsole for everyday road running."),
                        ("Adidas Ultraboost Light Sneakers", 159.99m, 4.6m, 740, "Lightweight BOOST cushioning with Primeknit+ breathable upper.")
                    },
                    ["Watches"] = new[]
                    {
                        ("Seiko 5 Sports Automatic Stainless Steel Watch", 275.00m, 4.8m, 610, "24-jewel automatic movement with exhibition caseback and 100m water resistance."),
                        ("Casio G-Shock GA2100 CasiOak Carbon Core Watch", 99.99m, 4.8m, 1480, "Shock-resistant octagonal resin bezel with 200m water resistance.")
                    }
                },
                ["Beauty"] = new()
                {
                    ["Skincare"] = new[]
                    {
                        ("La Roche-Posay Toleriane Double Repair Face Moisturizer", 24.99m, 4.8m, 3190, "Ceramide-3 and niacinamide daily hydration for sensitive skin."),
                        ("CeraVe Hydrating Facial Cleanser (16 oz)", 17.99m, 4.8m, 4520, "Gentle non-foaming cleanser with hyaluronic acid and 3 essential ceramides.")
                    },
                    ["Hair Care"] = new[]
                    {
                        ("Dyson Supersonic Hair Dryer (Iron/Fuchsia)", 429.99m, 4.8m, 1730, "Intelligent heat control prevents extreme heat damage for fast drying."),
                        ("Olaplex No. 3 Hair Perfector Repairing Treatment", 30.00m, 4.7m, 2890, "At-home bond-building treatment that strengthens damaged hair.")
                    }
                },
                ["Books"] = new()
                {
                    ["Nonfiction"] = new[]
                    {
                        ("Atomic Habits by James Clear (Hardcover)", 21.99m, 4.9m, 8920, "Proven framework for building good habits and breaking bad ones."),
                        ("The Pragmatic Programmer (20th Anniversary Edition)", 44.99m, 4.9m, 1340, "Essential software craftsmanship guide for modern developers.")
                    },
                    ["Fiction"] = new[]
                    {
                        ("Dune Deluxe Hardcover Edition by Frank Herbert", 34.99m, 4.8m, 3410, "Iconic sci-fi masterpiece with stained edges and custom endpapers."),
                        ("Project Hail Mary by Andy Weir (Hardcover)", 24.99m, 4.9m, 5120, "Interstellar survival thriller from the author of The Martian.")
                    }
                },
                ["Toys & Games"] = new()
                {
                    ["Building Toys"] = new[]
                    {
                        ("LEGO Star Wars Millennium Falcon Collector Set", 169.99m, 4.9m, 1870, "1,351-piece detailed starship model with 7 minifigures."),
                        ("LEGO Icons Botanical Wildflower Bouquet Set", 59.99m, 4.9m, 2340, "939-piece customizable artificial floral display.")
                    },
                    ["Board Games"] = new[]
                    {
                        ("Catan: The Board Game (5th Edition)", 44.99m, 4.8m, 4120, "Award-winning strategy game of trading, building, and settling."),
                        ("Ticket to Ride Europe Board Game", 49.99m, 4.8m, 2650, "Cross-continent railway adventure strategy game for 2-5 players.")
                    }
                },
                ["Tools & Home Improvement"] = new()
                {
                    ["Power & Hand Tools"] = new[]
                    {
                        ("DEWALT 20V MAX Cordless Drill & Impact Driver Combo Kit", 199.99m, 4.8m, 3290, "Compact brushless 2-tool kit with two 20V batteries, charger, and bag."),
                        ("Bosch Blaze 165-Foot Laser Distance Measure", 89.99m, 4.7m, 1140, "Backlit color display with real-time area, volume, and indirect measuring.")
                    },
                    ["Safety & Security"] = new[]
                    {
                        ("Ring Battery Doorbell Pro (Head-to-Toe HD+ Video)", 229.99m, 4.6m, 1490, "3D Motion Detection, Bird's Eye View, and two-way audio."),
                        ("Schlage Encode Smart Wi-Fi Deadbolt Lock", 279.99m, 4.7m, 1820, "Keyless touchscreen deadbolt with built-in Wi-Fi and voice assistant support.")
                    }
                }
            };

            int skuCounter = 1000;
            foreach (var dept in catalogData)
            {
                var cat = new CategoryEntity
                {
                    Name = dept.Key,
                    Description = $"Shop {dept.Key} bestsellers, top-rated gear, and daily deals",
                    IsActive = true
                };
                context.Categories.Add(cat);
                await context.SaveChangesAsync();

                foreach (var subEntry in dept.Value)
                {
                    var sub = new SubCategoryEntity
                    {
                        Name = subEntry.Key,
                        Description = $"{subEntry.Key} in {dept.Key}",
                        CategoryId = cat.CategoryId,
                        IsActive = true
                    };
                    context.SubCategories.Add(sub);
                    await context.SaveChangesAsync();

                    foreach (var item in subEntry.Value)
                    {
                        skuCounter++;
                        var prod = new ProductEntity
                        {
                            Sku = $"SKU-{skuCounter}",
                            Name = item.Name,
                            Description = item.Desc,
                            Price = item.Price,
                            Rating = item.Rating,
                            ReviewCount = item.Reviews,
                            IsActive = true,
                            CategoryId = cat.CategoryId,
                            SubCategoryId = sub.SubCategoryId
                        };
                        context.Products.Add(prod);
                        await context.SaveChangesAsync();

                        int seq = skuCounter - 1000;
                        bool isLowStock = seq <= 4;
                        bool isLastUnit = seq == 5;

                        context.Inventory.Add(new InventoryEntity
                        {
                            ProductId = prod.ProductId,
                            OnHand = isLastUnit ? 1 : (isLowStock ? 4 : 35),
                            OnHold = isLowStock ? 1 : 0,
                            ReorderLevel = isLowStock ? 12 : 10,
                            LastUpdated = DateTime.UtcNow
                        });
                    }
                    await context.SaveChangesAsync();
                }
            }
        }

        private static async Task SeedDealsAndCouponsAsync(AppDbContext context)
        {
            if (await context.Deals.AnyAsync()) return;

            var catElec = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Consumer Electronics") ?? await context.Categories.FirstAsync();
            var catHome = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Home & Kitchen") ?? await context.Categories.Skip(1).FirstAsync();
            var sonyProd = await context.Products.FirstOrDefaultAsync(p => p.Name.Contains("Sony WH-1000XM5")) ?? await context.Products.FirstAsync();
            var breville = await context.Products.FirstOrDefaultAsync(p => p.Name.Contains("Breville Barista")) ?? await context.Products.Skip(1).FirstAsync();

            context.Deals.AddRange(
                new DealEntity
                {
                    Title = "Flash Deal: Sony WH-1000XM5 Headphones",
                    Subtitle = "25% off our #1 flagship noise-canceling headphones while supplies last.",
                    BadgeText = "FLASH DEAL",
                    DiscountPercent = 25m,
                    BannerTheme = "danger",
                    IsSeasonal = false,
                    ShowOnHome = true,
                    DisplayOrder = 1,
                    IsActive = true,
                    ProductId = sonyProd.ProductId
                },
                new DealEntity
                {
                    Title = "Consumer Electronics Tech Event",
                    Subtitle = "Save 20% across headphones, OLED TVs, and home audio.",
                    BadgeText = "TECH EVENT",
                    DiscountPercent = 20m,
                    BannerTheme = "primary",
                    IsSeasonal = false,
                    ShowOnHome = true,
                    DisplayOrder = 2,
                    IsActive = true,
                    CategoryId = catElec.CategoryId
                },
                new DealEntity
                {
                    Title = "Seasonal Home & Kitchen Event",
                    Subtitle = "15% off espresso machines, air fryers, stand mixers, and floor care.",
                    BadgeText = "SEASONAL",
                    DiscountPercent = 15m,
                    BannerTheme = "warning",
                    IsSeasonal = true,
                    ShowOnHome = true,
                    DisplayOrder = 3,
                    IsActive = true,
                    CategoryId = catHome.CategoryId
                },
                new DealEntity
                {
                    Title = "Storewide Appreciation Event",
                    Subtitle = "10% off every department across the entire store.",
                    BadgeText = "STOREWIDE",
                    DiscountPercent = 10m,
                    BannerTheme = "success",
                    IsSeasonal = false,
                    ShowOnHome = true,
                    DisplayOrder = 4,
                    IsActive = true
                }
            );

            context.Coupons.AddRange(
                new CouponEntity
                {
                    Code = "SAVE15",
                    Description = "15% off eligible items storewide",
                    DiscountType = "Percent",
                    DiscountValue = 15m,
                    ExpiresAt = DateTime.UtcNow.AddMonths(3),
                    IsActive = true
                },
                new CouponEntity
                {
                    Code = "TECH20",
                    Description = $"20% off {catElec.Name} products",
                    DiscountType = "Percent",
                    DiscountValue = 20m,
                    CategoryId = catElec.CategoryId,
                    ExpiresAt = DateTime.UtcNow.AddMonths(3),
                    IsActive = true
                },
                new CouponEntity
                {
                    Code = "ESPRESSO50",
                    Description = $" off {breville.Name}",
                    DiscountType = "Fixed",
                    DiscountValue = 50m,
                    ProductId = breville.ProductId,
                    ExpiresAt = DateTime.UtcNow.AddMonths(3),
                    IsActive = true
                }
            );
            await context.SaveChangesAsync();
        }

        private static async Task SeedOrdersAndActiveCartsAsync(AppDbContext context)
        {
            if (await context.Orders.AnyAsync()) return;

            var customers = await context.Customers.OrderBy(c => c.CustomerId).ToListAsync();
            var products = await context.Products.OrderBy(p => p.ProductId).Take(12).ToListAsync();
            if (customers.Count == 0 || products.Count < 8) return;

            var c1 = customers.FirstOrDefault(c => c.Email == "user@pos.local") ?? customers[0];
            var c2 = customers.FirstOrDefault(c => c.Email == "user@test.com") ?? customers[0];
            var walkIn = customers.FirstOrDefault(c => c.Email == "walkin@pos.local") ?? customers.Last();

            var orderSpecs = new[]
            {
                (Customer: c1,     Number: "ORD-2026-1001", Status: "Delivered", DaysAgo: 10, Items: new[] { (Prod: products[0], Qty: 1, Disc: 0m,  Code: (string?)null), (Prod: products[6], Qty: 1, Disc: 50m, Code: (string?)"ESPRESSO50") }),
                (Customer: c1,     Number: "ORD-2026-1002", Status: "Shipped",   DaysAgo: 4,  Items: new[] { (Prod: products[2], Qty: 1, Disc: 0m,  Code: (string?)null) }),
                (Customer: c2,     Number: "ORD-2026-1003", Status: "Packaging", DaysAgo: 2,  Items: new[] { (Prod: products[4], Qty: 2, Disc: 0m,  Code: (string?)null) }),
                (Customer: c2,     Number: "ORD-2026-1004", Status: "Pending",   DaysAgo: 1,  Items: new[] { (Prod: products[1], Qty: 1, Disc: 0m,  Code: (string?)null), (Prod: products[3], Qty: 1, Disc: 0m, Code: (string?)null) }),
                (Customer: walkIn, Number: "POS-2026-1005", Status: "Delivered", DaysAgo: 0,  Items: new[] { (Prod: products[5], Qty: 2, Disc: 15m, Code: (string?)"SAVE15") })
            };

            foreach (var spec in orderSpecs)
            {
                decimal subTotal = spec.Items.Sum(i => (i.Prod.Price * i.Qty) - i.Disc);
                decimal tax = Math.Round(subTotal * 0.13m, 2);
                var order = new OrderEntity
                {
                    OrderNumber = spec.Number,
                    CustomerId = spec.Customer.CustomerId,
                    OrderDate = DateTime.UtcNow.AddDays(-spec.DaysAgo),
                    SubTotal = subTotal,
                    TaxAmount = tax,
                    TotalAmount = subTotal + tax,
                    Status = spec.Status
                };
                context.Orders.Add(order);
                await context.SaveChangesAsync();

                foreach (var item in spec.Items)
                {
                    context.OrderItems.Add(new OrderItemEntity
                    {
                        OrderId = order.OrderId,
                        ProductId = item.Prod.ProductId,
                        Quantity = item.Qty,
                        UnitPrice = item.Prod.Price,
                        CouponCode = item.Code,
                        DiscountAmount = item.Disc
                    });
                }
                await context.SaveChangesAsync();
            }

            // Starter cart for user@pos.local (includes Sony headphones on 25% Flash Deal + Breville Espresso eligible for ESPRESSO50)
            var cart = new ShoppingCartEntity
            {
                CustomerId = c1.CustomerId,
                CreatedAt = DateTime.UtcNow
            };
            context.ShoppingCarts.Add(cart);
            await context.SaveChangesAsync();

            context.ShoppingCartItems.AddRange(
    new ShoppingCartItemEntity
    {
        ShoppingCartId = cart.ShoppingCartId,
        ProductId = products[0].ProductId,
        Quantity = 1,
        UnitPrice = products[0].Price,
        DiscountAmount = Math.Round(products[0].Price * 0.25m, 2),
        CouponCode = "DEAL:25% OFF"
    },
    new ShoppingCartItemEntity
    {
        ShoppingCartId = cart.ShoppingCartId,
        ProductId = products[6].ProductId,
        Quantity = 1,
        UnitPrice = products[6].Price,
        DiscountAmount = Math.Round(products[6].Price * 0.15m, 2),
        CouponCode = "DEAL:15% OFF"
    }
);

            await context.SaveChangesAsync();
        }
    }
}
