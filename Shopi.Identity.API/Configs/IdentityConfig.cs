using Microsoft.AspNetCore.Identity;
using Shopi.Identity.API.Security;
using Shopi.Identity.Infrastructure.Data;

namespace Shopi.Identity.API.Configs;

public static class IdentityConfig
{
    public static void AddIdentityConfiguration(this IServiceCollection services)
    {
        services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredUniqueChars = 4;

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppIdentityDbContext>()
            .AddDefaultTokenProviders();

        // Replace default PBKDF2 hasher with BCrypt (cost factor 12)
        services.AddScoped<IPasswordHasher<IdentityUser>, BcryptPasswordHasher<IdentityUser>>();

        services.AddAuthorizationBuilder()
            .AddPolicy("ElevatedRights", policy => policy.RequireRole("Administrator"))
            .AddPolicy("CustomerRights", policy => policy.RequireRole("Customer", "Administrator"));

    }
    
    public static async Task InitializeRoles(IApplicationBuilder app)
    {
        var scope = app.ApplicationServices.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = { "Administrator", "Customer" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}