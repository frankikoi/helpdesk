//using EPICS.Server.Domain.Enums;
//using EPICS.Server.Domain.Model;
//using Microsoft.AspNetCore.Identity;

//public static class DataSeeder
//{
//    public static async Task SeedAync(IServiceProvider serviceProvider)
//    {
//        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
//        var userManager = serviceProvider.GetRequiredService<UserManager<User>>();


//        foreach (var role in RoleConstants.All)
//        {
//            if (!await roleManager.RoleExistsAsync(role))
//            {
//                await roleManager.CreateAsync(new IdentityRole(role));
//            }
//        }

//        // Seed an admin user
//        var adminEmail = "admin@mufg.com";
//        var adminUser = await userManager.FindByEmailAsync(adminEmail);

//        if (adminUser == null)
//        {
//            var newAdmin = new User
//            {
//                UserName = "SystemAdmin",
//                Email = adminEmail,
//            };

//            var result = await userManager.CreateAsync(newAdmin, "Manila12#");

//            if (result.Succeeded)
//            {
//                await userManager.AddToRoleAsync(newAdmin, "SuperUser");
//                Console.WriteLine("✅ Admin user created and assigned to Admin role.");
//            }
//            else
//            {
//                Console.WriteLine("❌ Failed to create admin user:");
//                foreach (var error in result.Errors)
//                {
//                    Console.WriteLine($"- {error.Code}: {error.Description}");
//                }
//            }

//        }

//        // Seed an user
//        var userEmail = "user@mufg.com";
//        var userUser = await userManager.FindByEmailAsync(userEmail);

//        if (userUser == null)
//        {
//            var newUser = new User
//            {
//                UserName = "SystemUser",
//                Email = userEmail,
//            };

//            var result = await userManager.CreateAsync(newUser, "Manila12#");

//            if (result.Succeeded)
//            {
//                await userManager.AddToRoleAsync(newUser, "User");
//                Console.WriteLine("✅ User created and assigned to user role.");
//            }
//            else
//            {
//                Console.WriteLine("❌ Failed to create user:");
//                foreach (var error in result.Errors)
//                {
//                    Console.WriteLine($"- {error.Code}: {error.Description}");
//                }
//            }

//        }

//        //Seed an OPS (Viewer)
//        var opsEmail = "ops@mufg.com";
//        var opsUser = await userManager.FindByEmailAsync(opsEmail);
//        if (opsUser == null)
//        {
//            var newOps = new User
//            {
//                Email = opsEmail,
//            };

//            var result = await userManager.CreateAsync(newOps, "Manila12#");
//            if (result.Succeeded)
//            {
//                await userManager.AddToRoleAsync(newOps, "Ops");
//                Console.WriteLine("Ops created and assigned to Ops role");
//            }
//            else
//            {
//                Console.WriteLine("Failed to create Ops:");
//                foreach (var error in result.Errors)
//                {
//                    Console.WriteLine($"-{error.Code}: {error.Description}");
//                }
//            }

//        }
//    }
//}
