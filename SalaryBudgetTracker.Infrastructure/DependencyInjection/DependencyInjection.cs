using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalaryBudgetTracker.Infrastructure.Persistence.Context;

namespace SalaryBudgetTracker.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddIdentity<SalaryBudgetTracker.Domain.Entities.ApplicationUser, Microsoft.AspNetCore.Identity.IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddScoped<SalaryBudgetTracker.Application.Interfaces.IAuthService, SalaryBudgetTracker.Application.Services.AuthService>();
        services.AddScoped<SalaryBudgetTracker.Application.Interfaces.IDashboardDataProvider, SalaryBudgetTracker.Infrastructure.Services.DashboardDataProvider>();
        services.AddScoped<SalaryBudgetTracker.Application.Interfaces.IDashboardService, SalaryBudgetTracker.Application.Services.DashboardService>();

        return services;
    }
}